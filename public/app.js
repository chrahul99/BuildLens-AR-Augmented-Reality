import {phoneLink} from './phone.js'
import {loadPlayer} from './mobile.js'
import {PaperTracker} from './tracker.js'
const $=id=>document.getElementById(id)
const paths={
 Floors:'M2 7 12 2l10 5-10 5z M2 12l10 5 10-5M2 17l10 5 10-5',
 Materials:'M4 3h6v15a3 3 0 0 1-6 0z M10 8l5-5 5 5-10 10 M14 15h8v6H7 M7 17v.4',
 Section:'M4 18V5h16v13h-9 M2 22 22 2M4 13h6 M15 13h5',
 Sunlight:'M17 12a5 5 0 1 0-10 0 5 5 0 1 0 10 0M12 1v3m0 16v3M1 12h3m16 0h3M4 4l2 2m12 12 2 2M4 20l2-2M18 6l2-2',
 Measure:'M2 16 16 2l6 6L8 22zM6 12l3 3M9 9l2 2M12 6l3 3',
 Walkthrough:'M15 4a2 2 0 1 0-4 0 2 2 0 1 0 4 0M5 13l2-4 5-2 4 5 4 1M12 7l-2 7 5 3 1 5M10 14l-2 5-4 3',
 More:'M3 12h2m6 0h2m6 0h2',
 Settings:'M3 6h5m4 0h9M3 12h11m4 0h3M3 18h3m4 0h11M8 4h4v4H8zM14 10h4v4h-4zM6 16h4v4H6z',
 Close:'M5 5l14 14M19 5 5 19',Reset:'M3 12a9 9 0 1 1 3 7M3 4v8h8',
 AR:'M3 9V3h6M15 3h6v6M21 15v6h-6M9 21H3v-6M7 12l5-3 5 3-5 3z',
 Box:'M3 7l9-5 9 5v10l-9 5-9-5zM3 7l9 5 9-5M12 12v10',
 Arrow:'M4 12h16m-6-6 6 6-6 6',Download:'M12 2v14m-5-5 5 5 5-5M4 17v4h16v-4'}
const icon=n=>'<svg viewBox="0 0 24 24" aria-hidden="true"><path d="'+paths[n]+'"/></svg>'
const logo='<span class="brand"><svg viewBox="0 0 34 34"><path fill="#e10600" stroke="none" d="M1 10 17 1l16 9-6 3.5L17 8 7 13.5v8L17 27l10-5.5-4.9-2.8-5.1 3-6-3.5 11-6.4 11 6.4v7L17 34 1 25Z"/></svg>BuildLens</span>'
const tabs=Object.keys(paths).slice(0,7)
const print='<a class="print" href="House-01.pdf" download>'+icon('Download')+'Printable floor plan</a>'
$('app').innerHTML=`
<div id="launch">
 <header>${logo}<small>ARCHITECTURE &nbsp; / &nbsp; 01</small></header>
 <img src="cover.png" alt="Courtyard House with a cantilevered balcony and pool">
 <section><small><i></i> COURTYARD HOUSE</small>
 <h1>See Beyond<br>the Blueprint<span>.</span></h1>
 <div class="actions"><button id="launchAR" class="primary">${icon('AR')}Launch AR</button><button id="launch3D">${icon('Box')}Explore in 3D</button></div>
 <div id="loader"><div></div></div><p id="loading">Preparing the house…</p>
 </section>
 <footer>${print}<button id="phoneButton"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h3v3h4v4m-7-1h2M6 6h1m10 0h1M6 17h1"/></svg>Open on phone</button></footer>
</div>
<main hidden>
 <header><button id="home" title="Home">${logo}</button>
 <div class="tools"><span id="status">3D view</span><button id="mode">Launch AR</button><button id="align" title="Reset alignment">${icon('Reset')}</button><button id="settings" title="Settings">${icon('Settings')}</button></div></header>
 <div id="tip" hidden><span class="rotateHint">Turn your phone sideways. </span>Frame the full sheet in good light. ${print}</div>
 <aside hidden><div class="panelTitle"><h2 id="title"></h2><button id="close" aria-label="Close">${icon('Close')}</button></div><div id="controls"></div></aside>
 <div id="stick" hidden><div></div></div><button id="leave" hidden>Exit walkthrough</button>
 <nav>${tabs.map(t=>`<button id="${t}">${icon(t)}${t}</button>`).join('')}</nav>
</main><output id="toast" hidden></output>`
phoneLink($('phoneButton'))
const main=document.querySelector('main'),panel=document.querySelector('aside'),canvas=$('unity')
let unity,plan,tab='',mode='3d',walking=false,room=-1,slot='ExteriorWalls',scope='All rooms',feet=false,frameRate=0,percent=100,distance='Choose point A',selected='',ratio=Math.min(devicePixelRatio,1.6),adaptive=true,wait='',back=0,forward=0
let notifyTimer
const toast=t=>{clearTimeout(notifyTimer);$('toast').textContent=t;$('toast').hidden=false;notifyTimer=setTimeout(()=>$('toast').hidden=true,2700)}
const send=(...a)=>unity?.SendMessage('BuildLens','Command',a.join('|'))
const resize=()=>{canvas.width=Math.round(innerWidth*ratio);canvas.height=Math.round(innerHeight*ratio)}
function layoutPanel(){
 const shown=!panel.hidden&&!walking&&mode==='3d'
 const sheet=innerWidth<=820&&innerHeight>=innerWidth
 send('frame',shown&&!sheet?-Math.min(.42,(panel.offsetWidth+14)/innerWidth):0,shown&&sheet?Math.min(.51,(panel.offsetHeight+56)/innerHeight):0)
}
resize();addEventListener('resize',()=>{resize();layoutPanel()})
new ResizeObserver(layoutPanel).observe(panel)
let slow=0
window.buildLensEvent=event=>{
 const [kind,a,b,c,d,e]=event.split('|')
 if(kind==='layout')plan=JSON.parse(a)
 if(kind==='toast')toast(a)
 if(kind==='fps'){
  frameRate=Number(a)
  if($('fps'))$('fps').textContent=a+' FPS'
  if(adaptive&&main.hidden===false){
   slow=frameRate<26?slow+1:0
   if(slow>=2&&ratio>.79){ratio=Math.max(.78,ratio*.85);resize();slow=0}
  }
 }
 if(kind==='hour'){sun.hour=Number(a);updateSun();draw()}
 if(kind==='state'){
  percent=Number(a);distance=b;back=+d;forward=+e
  $('status').textContent=c;$('tip').hidden=c!=='Scanning'||main.hidden
  if($('progress')){$('progress').value=a;$('percent').textContent=a+'%'}
  if($('dist'))$('dist').textContent=b
  if($('undo')){$('undo').disabled=!back;$('redo').disabled=!forward}
 }
 if(kind==='pick'||kind==='inspect'){
  room=Number(b);slot=c;selected=a
  if(kind==='inspect')open('Inspect')
  else {toast((plan.rooms[room]?.name||'House')+' · '+pretty(c));if(tab)draw()}
 }
}
const fail=err=>{if(mode==='ar'){change('3d');toast(err.name==='NotAllowedError'?'Camera access denied. You can explore in 3D.':err.message)}}
const tracker=new PaperTracker($('feed'),p=>unity?.SendMessage('BuildLens','Pose',p),fail)
function change(m){
 if(!unity||!plan){wait=m;$('loading').textContent='Opening '+(m==='ar'?'AR':'3D')+'…';return}
 wait='';mode=m;walking=false;main.hidden=false;$('launch').hidden=true
 tracker.stop();open('');walkUI();send('mode',m)
 $('mode').textContent=m==='ar'?'Explore in 3D':'Launch AR'
 $('tip').hidden=m!=='ar'
 if(m==='ar')tracker.start().catch(fail)
 canvas.focus()
}
$('launch3D').onclick=()=>change('3d');$('launchAR').onclick=()=>change('ar')
$('mode').onclick=()=>change(mode==='ar'?'3d':'ar')
$('align').onclick=()=>{ortho=false;send('view','reset')}
$('home').onclick=()=>{change('3d');main.hidden=true;$('launch').hidden=false}
addEventListener('pagehide',()=>tracker.stop())
document.addEventListener('visibilitychange',()=>{if(document.hidden&&mode==='ar')change('3d')})
function open(t){
 tab=t;panel.hidden=!t;main.classList.toggle('editing',!!t)
 send('measure',+(t==='Measure'))
 tabs.forEach(n=>$(n).classList.toggle('active',n===t))
 if(t)draw();layoutPanel()
}
for(const t of [...tabs,'Settings'])$(t==='Settings'?'settings':t).onclick=()=>open(tab===t?'':t)
$('close').onclick=()=>open('')
addEventListener('keydown',e=>{if(e.key==='Escape')walking?$('leave').click():open('')})
const pretty=s=>s.replace(/([a-z])([A-Z])/g,'$1 $2')
const floors={Ground:true,First:true,Roof:true,Separation:0}
const groups=['ExteriorWalls','InteriorWalls','Roof','Flooring','Ceiling','Furniture','Doors','Windows','Staircase','Electrical','Plumbing','Landscaping','SwimmingPool','ExteriorLighting','Foundation']
const defaults=()=>Object.fromEntries(groups.map(x=>[x,['Electrical','Plumbing'].includes(x)?0:100]))
let opacity=defaults(),group='ExteriorWalls',isolated='',highlight='',xray=false,wire=false
let cuts=[{at:0},{at:3},{at:0}],ortho=false,speed=2
const sun={hour:15,date:'2026-06-21',lat:34,lon:-118,utc:-8,north:0,shadows:true,lamps:false}
const timeline=['Foundation','Ground floor','Openings','Interiors','Staircase','First floor','Roof','Landscape']
function floorState(){
 send('floor',+floors.Ground,+floors.First,+floors.Roof,floors.Separation)
}
function setFloor(g,f,r,gap=0){
 Object.assign(floors,{Ground:g,First:f,Roof:r,Separation:gap});floorState();draw()
}
function updateSun(){
 let day=1+Math.round((Date.parse(sun.date)-Date.parse(sun.date.slice(0,4)+'-01-01'))/86400000)
 send('sun',sun.hour,day,sun.lat,sun.lon,sun.utc,sun.north,+sun.shadows,+sun.lamps)
}
function walkUI(){
 $('stick').hidden=$('leave').hidden=!walking
 $('mode').hidden=$('align').hidden=$('settings').hidden=walking
 main.classList.toggle('walking',walking)
}
$('leave').onclick=()=>{walking=false;send('exit');walkUI();open('')}
function resetParts(){
 send('restore');room=-1;opacity=defaults();isolated=highlight='';xray=wire=false
 setFloor(true,true,true)
}
function resetCuts(){cuts=[{at:0},{at:3},{at:0}];cuts.forEach((p,i)=>send('cut',i,p.at,0))}
const rooms=()=>plan.rooms.map((r,i)=>[i,(r.f?'01':'00')+'   /   '+r.name])
function draw(){
 $('title').textContent=tab
 const el=$('controls');el.replaceChildren()
 function add(tag,html,cls='',parent=el){
  const e=document.createElement(tag);e.className=cls;e.innerHTML=html;parent.append(e);return e
 }
 const title=t=>add('h3',t),note=t=>add('p',t)
 const btn=(label,run,active=false,parent=el)=>{let b=add('button',label,active?'chosen':'',parent);b.onclick=run;return b}
 const row=()=>add('div','','row')
 function list(items,run,current){
  const w=row()
  for(const k of items)btn(k,()=>run(k),k===current,w)
 }
 function check(name,v,run){
  const l=add('label',name+'<input type="checkbox" '+(v?'checked':'')+'>')
  l.lastChild.onchange=e=>run(e.target.checked)
 }
 function range(name,v,min,max,step,run,format=n=>n,id=''){
  const l=add('label',name+'<b id="'+(id?'percent':'')+'">'+format(v)+'</b>')
  const e=add('input','');e.type='range';Object.assign(e,{min,max,step,value:v,id})
  e.oninput=()=>{l.lastChild.textContent=format(+e.value);run(+e.value)}
 }
 function choice(name,items,value,run){
  const l=add('label',name)
  const select=add('select','','',l)
  for(const x of items){
   let [v,t]=Array.isArray(x)?x:[x,pretty(x)]
   select.add(new Option(t,v,false,String(v)===String(value)))
  }
  select.onchange=()=>run(select.value)
 }
 const chooseRoom=()=>choice('Room',[[-1,'Entire house'],...rooms()],room,v=>{room=+v;send('room',room);draw()})
 const units=n=>(n*(feet?3.28084:1)).toFixed(2)+(feet?' ft':' m')
 const area=n=>(n*(feet?10.76391:1)).toFixed(1)+(feet?' ft²':' m²')
 function stats(){
  let r=plan.rooms[room]
  if(r){
   title(r.name)
   add('div',units(r.X-r.x)+' × '+units(r.Z-r.z)+'<br>'+area((r.X-r.x)*(r.Z-r.z))+' &nbsp; · &nbsp; '+(r.name==='Balcony'?'Outside':units(r.h)+' high'),'stats')
  }
  title('House · gross internal slabs')
  add('div',area(plan.area)+' &nbsp; · &nbsp; '+units(plan.height)+' high','stats')
 }
 function time(){
  title('Construction')
  range('Assembly',percent,0,100,1,n=>send('time','scrub',n/100),n=>n+'%','progress')
  list(['Play','Pause','Reverse','Replay','Skip'],v=>send('time',v.toLowerCase()))
 }
 if(tab==='Floors'){
  list(['All','Ground only','First only'],v=>setFloor(v!=='First only',v!=='Ground only',v==='All'))
  for(const k of ['Ground','First','Roof'])check(k+(k==='Roof'?'':' floor'),floors[k],v=>{floors[k]=v;floorState()})
  range('Explode floors',floors.Separation,0,6,.1,n=>{floors.Separation=n;floorState()},n=>n.toFixed(1)+' m')
  chooseRoom()
  if(mode==='3d'){
   list(['Plan','Front','Perspective'],v=>{
    if(v==='Plan')setFloor(!plan.rooms[room]?.f,!!plan.rooms[room]?.f,false)
    send('view',v==='Plan'?'top':v.toLowerCase());ortho=v!=='Perspective'
   })
  }else btn('Reset alignment',()=>send('view','reset'))
  time()
 }
 if(tab==='Inspect'){title(pretty(selected));stats();btn('Edit finish',()=>open('Materials'));btn('Measure',()=>open('Measure'))}
 if(tab==='Materials'){
  choice('Surface',[...new Set(['ExteriorWalls','InteriorWalls','Panels','Flooring','Roof','Frames','Kitchen','Bedroom','Bathroom','Furniture','Windows','Doors',slot])],slot,v=>slot=v)
  choice('Apply to',['All rooms','One room'],scope,v=>{scope=v;if(room<0&&scope==='One room')room=1;draw()})
  if(scope==='One room'&&room<0)room=1
  if(scope==='One room')choice('Room',rooms(),room,v=>{room=+v;send('room',room)})
  const paint=(f,c='')=>send('paint',slot,scope==='One room'?room:-1,f,c)
  let grid=add('div','','samples')
  for(let [k,v] of Object.entries({Concrete:'White concrete',Cement:'Exposed',Metal:'Black metal',Oak:'Oak',Walnut:'Walnut',Marble:'Marble',Tile:'Ceramic',Brick:'Brick',Glass:'Glass'}))
   btn('<img src="'+k+'.jpg">'+v,()=>paint(k),false,grid)
  let l=add('label','Custom colour<input type="color" value="#bd8654">');l.lastChild.onchange=e=>paint('',e.target.value)
  let w=row()
  for(const k of ['Undo','Redo','Reset']){let b=btn(k,()=>send(k.toLowerCase()),false,w);b.id=k.toLowerCase();b.disabled=k==='Undo'?!back:k==='Redo'?!forward:false}
  list(['Save finishes','Load saved'],k=>send(k.startsWith('Save')?'save':'load'))
  note('Tap a surface to pick its finish group. Changes affect that group within the chosen scope.')
 }
 if(tab==='Section'){
  cuts.forEach((p,i)=>{
   const update=()=>send('cut',i,p.at,p.on?(p.flip?-1:1):0)
   const label='XYZ'[i]+' axis'
   check(label,p.on,v=>{p.on=v;update();draw()})
   if(p.on){
    range('Position',p.at,[-12,-1,-11][i],[12,20,10][i],.05,v=>{p.at=v;update()},v=>v.toFixed(2)+' m')
    check('Invert '+label,p.flip,v=>{p.flip=v;update()})
   }
  })
  btn('Reset section',()=>{resetCuts();draw()})
 }
 if(tab==='Sunlight'){
  list(['Sunrise','Morning','Afternoon','Sunset','Night'],v=>{
   if(v==='Sunrise'||v==='Sunset')send('horizon',+(v==='Sunrise'))
   else{sun.hour={Morning:9,Afternoon:15,Night:22}[v];updateSun();draw()}
  })
  range('Clock time',sun.hour,0,23.99,.01,n=>{sun.hour=n;updateSun()},n=>String(Math.floor(n)).padStart(2,'0')+':'+String(Math.floor(n%1*60)).padStart(2,'0'))
  for(const [k,name,min,max] of [['date','Date'],['lat','Latitude',-90,90],['lon','Longitude',-180,180],['utc','UTC offset',-12,14]]){
   const l=add('label',name+'<input type="'+(k==='date'?'date':'number')+'">')
   const e=l.lastChild;e.value=sun[k]
   if(k!=='date')Object.assign(e,{min,max,step:'any'})
   e.onchange=()=>{if(e.value&&e.validity.valid){sun[k]=k==='date'?e.value:+e.value;updateSun()}else e.value=sun[k]}
  }
  range('North clockwise',sun.north,0,360,1,v=>{sun.north=v;updateSun()},v=>v+'°')
  check('Shadows',sun.shadows,v=>{sun.shadows=v;updateSun()})
  check('Interior lights',sun.lamps,v=>{sun.lamps=v;updateSun()})
  check('Roof',floors.Roof,v=>{floors.Roof=v;floorState()})
  note('Daylight visualization only. Set the UTC offset for the date, including daylight saving.')
 }
 if(tab==='Measure'){
  add('div',distance,'stats').id='dist';note('Tap two visible points on the model.')
  list(['Metres','Feet','Clear'],v=>{if(v==='Clear')send('clear');else{feet=v==='Feet';send('unit',+feet);draw()}},feet?'Feet':'Metres')
  chooseRoom();stats()
 }
 if(tab==='Walkthrough'){
  if(room<0)room=1
  choice('Start in',rooms(),room,v=>{room=+v;if(walking)send('room',room)})
  range('Speed',speed,.5,4,.1,v=>{speed=v;send('speed',v)},n=>n.toFixed(1)+' m/s')
  btn(walking?'Go to room':'Enter room',()=>{
   const target=room;resetParts();resetCuts();room=target;walking=true;send('walk',room);walkUI();open('');canvas.focus()
  },true)
  note('Drag to look around. Move with WASD or the joystick. Approach the stairs from the entry.')
 }
 if(tab==='More'){
  check('X-ray',xray,v=>{xray=v;send('style',+xray,+wire)})
  check('Wireframe',wire,v=>{wire=v;send('style',+xray,+wire)})
  title('Components')
  choice('Group',groups,group,v=>{group=v;draw()})
  range('Opacity',opacity[group],0,100,1,v=>{opacity[group]=v;send('opacity',group,v/100)},v=>v+'%')
  let w=row()
  btn('Highlight',()=>{highlight=highlight===group?'':group;send('highlight',highlight);draw()},highlight===group,w)
  btn('Isolate',()=>{isolated=isolated===group?'':group;send('isolate',isolated);draw()},isolated===group,w)
  btn('Restore all components',resetParts)
  time()
 }
 if(tab==='Settings'){
  if(mode==='3d')check('Orthographic',ortho,v=>{ortho=v;send('ortho',+v)})
  check('Adaptive resolution',adaptive,v=>{adaptive=v;if(!v){ratio=Math.min(1.6,devicePixelRatio);resize()}})
  add('label','Rendering <b id="fps">'+frameRate+' FPS</b>')
  btn('Reset view and alignment',()=>{send('view','reset');ortho=false;draw()})
  add('div',print)
  note('Drag to rotate. Pinch or scroll to zoom. Pan with two fingers or the right mouse button. Double-tap to reset. Hold to inspect.')
 }
}


// Only canvas-originated gestures reach Unity. Use CSS pixels for normalized coordinates.
const fingers=new Map()
let start,hold,lastTap=0,moved=false
function pair(){
 const [a,b]=fingers.values()
 return [(a[0]+b[0])/2,(a[1]+b[1])/2,Math.hypot(a[0]-b[0],a[1]-b[1])]
}
const tap=(p,long)=>send('tap',p[0]/innerWidth,p[1]/innerHeight,+long)
canvas.oncontextmenu=e=>e.preventDefault()
canvas.onpointerdown=e=>{
 canvas.focus();canvas.setPointerCapture(e.pointerId)
 let p=[e.clientX,e.clientY];fingers.set(e.pointerId,p)
 clearTimeout(hold)
 if(fingers.size===1){
  start=p;moved=false
  hold=setTimeout(()=>{if(!moved){moved=true;tap(start,true)}},580)
 }else moved=true
}
canvas.onpointermove=e=>{
 const last=fingers.get(e.pointerId);if(!last)return
 const prev=fingers.size===2&&pair(),p=[e.clientX,e.clientY]
 fingers.set(e.pointerId,p)
 if(!moved&&Math.hypot(p[0]-start[0],p[1]-start[1])<5)return
 moved=true;clearTimeout(hold)
 if(prev){
  const n=pair()
  send('drag',(n[0]-prev[0])/innerHeight,(n[1]-prev[1])/innerHeight,1,n[2]/Math.max(1,prev[2]))
 }else if(fingers.size===1)send('drag',(p[0]-last[0])/innerHeight,(p[1]-last[1])/innerHeight,+(e.buttons===2||e.shiftKey),1)
}
canvas.onpointercancel=e=>{clearTimeout(hold);fingers.delete(e.pointerId)}
canvas.onpointerup=e=>{
 clearTimeout(hold);fingers.delete(e.pointerId)
 if(!moved&&start){
  if(performance.now()-lastTap<280&&tab!=='Measure')send('view','reset')
  else tap(start,false)
  lastTap=performance.now()
 }
}
canvas.onwheel=e=>{e.preventDefault();send('drag',0,0,0,Math.exp(-Math.max(-.6,Math.min(.6,e.deltaY*.0025))))}
const stick=$('stick')
stick.onpointerdown=e=>{stick.setPointerCapture(e.pointerId);stick.onpointermove(e)}
stick.onpointermove=e=>{
 if(!stick.hasPointerCapture(e.pointerId))return
 const r=stick.getBoundingClientRect()
 let x=e.clientX-r.left-r.width/2,y=e.clientY-r.top-r.height/2
 const m=Math.max(38,Math.hypot(x,y))
 stick.firstChild.style.transform='translate('+x/m*38+'px,'+y/m*38+'px)'
 send('stick',x/m,-y/m)
}
stick.onlostpointercapture=()=>{stick.firstChild.style.transform='';send('stick',0,0)}
try{
 unity=await loadPlayer(canvas,window.buildConfig,p=>{$('loader').firstChild.style.width=(p*100)+'%'})
 const until=performance.now()+60000
 while(!plan){if(performance.now()>until)throw Error('Player did not start');await new Promise(r=>setTimeout(r,35))}
 $('loader').hidden=true;$('loading').textContent='';if(wait)change(wait)
}catch(e){$('loading').textContent='Please open in current Safari or Chrome and reload.';console.error(e)}

