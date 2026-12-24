const {chromium}=require('playwright'), fs=require('node:fs'),path=require('node:path')
const base=path.resolve(process.argv[2])
;(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader']})
 try{
 const p=await b.newPage()
 p.on('console',m=>console.log(m.text().slice(0,200)))
 p.on('pageerror',m=>console.error(m))
 await p.route('http://localhost:5009/**',r=>{
   let f=new URL(r.request().url()).pathname.slice(1)
   return r.fulfill(f?{path:path.join(base,path.basename(f))}:{body:'<html></html>',contentType:'text/html'})
 })
 await p.goto('http://localhost:5009/')
 const result=await p.evaluate(async()=>{
 const {Compiler}=await import('./mindar-image.prod.js')
 const img=new Image();img.src='target.png';await img.decode()
 const c=new Compiler();const [t]=await c.compileImageTargets([img],v=>{if(Math.round(v)%20===0)console.log(v)})
 console.log('tracking points',...t.trackingData.map(x=>x.points.length))
 const blob=new Blob([c.exportData()])
 return await new Promise(resolve=>{const fr=new FileReader;fr.onload=()=>resolve(fr.result.split(',')[1]);fr.readAsDataURL(blob)})
 })
 fs.writeFileSync(path.join(base,'house.mind'),Buffer.from(result,'base64'))
 }finally{await b.close()}
})()
