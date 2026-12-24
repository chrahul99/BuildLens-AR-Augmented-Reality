mergeInto(LibraryManager.library,{
 BL_Event:function(ptr){ if(window.buildLensEvent)window.buildLensEvent(UTF8ToString(ptr)); },
 BL_Size:function(){
   var v=document.getElementById("feed");
   return v&&v.readyState>=2&&v.srcObject ? (v.videoWidth<<16)|v.videoHeight : 0;
 },
 BL_Frame:function(id){
   var gl=GLctx, v=document.getElementById("feed"), prev=gl.getParameter(gl.TEXTURE_BINDING_2D);
   gl.bindTexture(gl.TEXTURE_2D,GL.textures[id]);
   gl.texSubImage2D(gl.TEXTURE_2D,0,0,0,gl.RGBA,gl.UNSIGNED_BYTE,v);
   gl.bindTexture(gl.TEXTURE_2D,prev);
 }
});
