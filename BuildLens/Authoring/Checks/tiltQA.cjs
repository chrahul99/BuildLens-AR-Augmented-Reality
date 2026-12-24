const {chromium}=require("playwright"),path=require("node:path"),fs=require("node:fs"),http=require('node:http')
const assert=require('node:assert/strict')
const output=process.env.BUILD_LENS_TESTS||'work'
fs.mkdirSync(output,{recursive:true})
const base=path.resolve(process.argv[2]||'outputs/WebGL')
const server=http.createServer((req,res)=>{
 let file=path.join(base,req.url==='/'?'index.html':req.url)
 if(!file.startsWith(base+'/')||!fs.existsSync(file)||fs.statSync(file).isDirectory())return res.writeHead(404).end()
 res.setHeader('Content-Type',({'.js':'text/javascript','.html':'text/html','.wasm':'application/wasm','.css':'text/css','.png':'image/png','.jpg':'image/jpeg'})[path.extname(file)]||'application/octet-stream')
 res.setHeader("Content-Length",fs.statSync(file).size)
 fs.createReadStream(file).pipe(res)
})
server.listen(0,'127.0.0.1',async()=>{
 let b
 const errors=[];let rates=[]
 try{
 b=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader']})
 let p=await b.newPage({viewport:{width:1320,height:830}})
 p.setDefaultTimeout(40000)
 p.on('console',m=>{let s=m.text();if(/Exception:|GL_INVALID|RuntimeError/.test(s))errors.push(s);if(s.length>0)console.log(s.slice(0,400))})
 p.on('pageerror',e=>errors.push(e.message))
 await p.addInitScript(()=>{window.rates=[];let e;Object.defineProperty(window,'buildLensEvent',{get(){return (...a)=>{if(String(a).startsWith('fps|'))window.rates.push(Number(a[0].split('|')[1]));return e(...a)}},set(v){e=v}})})
 const snap=async n=>{await p.waitForTimeout(1100);await p.screenshot({path:path.join(output,n)+'.png'});console.log('SHOT',n)}
 const tap=async t=>p.getByText(t,{exact:true}).first().click()
 const click=async id=>p.click('#'+id)
 const range=async(i,v)=>p.locator('aside input[type=range]').nth(i).evaluate((e,v)=>{e.value=v;e.dispatchEvent(new Event('input'))},v)
 await p.addInitScript(()=>{
  navigator.mediaDevices.getUserMedia=async()=>{
   const img=new Image;img.src='target.png';await img.decode()
   const c=document.createElement('canvas');c.width=960;c.height=720
   const ctx=c.getContext('2d');window.phase=1
   setInterval(()=>{
    ctx.fillStyle='#776D5F';ctx.fillRect(0,0,c.width,c.height)
    if(!window.phase)return
    ctx.save();ctx.translate(window.phase===1?480:401,360)
    ctx.rotate(window.phase===1?0:-.23)
    if(window.phase===1){ctx.drawImage(img,-385, -272,770,544)}else{
     // Project the sheet at 34 degrees with a 45 degree vertical FOV.
     for(let i=0;i<840;i++){
       let y=(i-420)*544/840,k=869/(869-y*.559)
       ctx.drawImage(img,0,i,1188,1,-385*k,y*k*.829,770*k,1.6)
     }
    };ctx.restore()
   },45)
   return window.source=c.captureStream(22)
  }
 })
 await p.goto('http://127.0.0.1:'+server.address().port)
 await click('launchAR')
 const state=async s=>p.waitForFunction(s=>document.getElementById('status').textContent===s,s,{timeout:30000})
 await state('Tracked')
 await click('Floors'); await tap('Skip');await click('close')
 await snap('ar2')
 await p.evaluate(()=>window.phase=0)
 await state('Scanning');await snap('loss2')
 await p.evaluate(()=>window.phase=2)
 await state('Tracked');await snap('oblique')
 await click('mode');await state('3D view')
 assert.equal(await p.evaluate(()=>window.source.getTracks()[0].readyState),'ended')
 console.log('FPS two-second windows',await p.evaluate(()=>window.rates))
 assert.deepEqual(errors,[])
 console.log('SUCCESS')
 }catch(e){console.error(e);process.exitCode=1}finally{if(b)await b.close();server.close()}
})
