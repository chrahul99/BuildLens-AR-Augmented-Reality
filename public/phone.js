import qrcode from './qrcode.js'

// Encode only the installed site's root. Never include URL parameters or sign-in links.
export function phoneLink(button){
 const dialog=document.createElement('dialog')
 dialog.id='phoneLink'
 dialog.setAttribute('aria-labelledby','phoneHeading')
 dialog.innerHTML='<div class="panelTitle"><h2 id="phoneHeading">Open on phone</h2><button aria-label="Close">×</button></div><div class="qrBody"></div>'
 document.body.append(dialog)
 dialog.querySelector('button').onclick=()=>dialog.close()
 dialog.addEventListener('click',e=>{if(e.target===dialog)dialog.close()})
 const body=dialog.querySelector('.qrBody')
 const url=new URL('/',location.href)
 const isLocal=/^(localhost|127\.0\.0\.1|\[::1\])$/.test(url.hostname)
 if(isLocal||url.protocol!=='https:'){
  body.innerHTML='<p>Phone access needs an HTTPS address. Open your deployed site to generate its QR code.</p>'
 }else{
  const qr=qrcode(0,'M')
  qr.addData(url.href);qr.make()
  const n=qr.getModuleCount(),scale=16
  const canvas=document.createElement('canvas')
  canvas.width=canvas.height=(n+8)*scale
  canvas.role='img';canvas.setAttribute('aria-label','QR code for '+url.host)
  const c=canvas.getContext('2d')
  c.fillStyle='white';c.fillRect(0,0,canvas.width,canvas.height)
  c.fillStyle='#101010'
  for(let row=0;row<n;row++)for(let col=0;col<n;col++){
   if(qr.isDark(row,col))c.fillRect((col+4)*scale,(row+4)*scale,scale,scale)
  }
  body.append(canvas)
  const host=document.createElement('strong');host.textContent=url.host;body.append(host)
  const hint=document.createElement('p')
  hint.textContent='Scan with your phone camera. Open BuildLens, tap Launch AR and point at the printed plan.'
  body.append(hint)
  const a=document.createElement('a');a.href=canvas.toDataURL('image/png')
  a.download='BuildLens-QR.png';a.textContent='Download QR code';body.append(a)
 }
 button.onclick=()=>dialog.showModal()
}
