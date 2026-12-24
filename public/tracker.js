// Provider boundary. Publish a column-major GL pose, target pixels and cropped vertical FOV.
export class PaperTracker {
 constructor(video,send,error){
  this.video=video;this.send=send;this.error=error;this.token=0
  this.onResize=()=>{if(this.running&&(this.video.videoWidth!==this.w||this.video.videoHeight!==this.h))this.start().catch(error)}
  video.addEventListener('resize',this.onResize)
 }
 stop(){
  this.token++;this.running=false
  if(this.controller){
   this.controller.dispose()
   this.controller.worker?.terminate()
   this.controller=null
  }
  this.stream?.getTracks().forEach(t=>t.stop())
  this.stream=null;this.video.pause();this.video.srcObject=null
 }
 async start(){
  this.stop()
  const token=this.token, v=this.video
  if(!navigator.mediaDevices?.getUserMedia)throw Error('Camera access requires HTTPS or localhost.')
  const stream=await navigator.mediaDevices.getUserMedia({audio:false,video:{facingMode:{ideal:'environment'},width:{ideal:960},height:{ideal:720}}})
  if(token!==this.token){stream.getTracks().forEach(t=>t.stop());return}
  this.stream=stream;v.srcObject=stream
  await v.play()
  const [{Controller},bytes]=await Promise.all([import('./mindar-image.prod.js'),fetch('house.mind').then(r=>{if(!r.ok)throw Error('Tracking file missing');return r.arrayBuffer()})])
  if(token!==this.token)return
  this.w=v.width=v.videoWidth;this.h=v.height=v.videoHeight
  const controller=this.controller=new Controller({inputWidth:this.w,inputHeight:this.h,maxTrack:1,warmupTolerance:2,missTolerance:5,
   onUpdate:({type,worldMatrix:m})=>{
    if(token!==this.token||type!=='updateMatrix')return
    if(!m){this.send('lost');return}
    const scale=Math.max(innerWidth/this.w,innerHeight/this.h)
    const fov=360/Math.PI*Math.atan(innerHeight/(scale*this.h*controller.getProjectionMatrix()[5]))
    this.send([...m,...dimensions[0],fov].join(','))
   }})
  const {dimensions}=controller.addImageTargetsFromBuffer(bytes)
  this.running=true
  controller.processVideo(v)
 }
}
