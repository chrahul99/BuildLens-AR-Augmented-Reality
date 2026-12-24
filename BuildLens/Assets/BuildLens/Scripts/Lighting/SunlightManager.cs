using UnityEngine;
using System;
namespace BuildLens {
public class SunlightManager {
 public float hour=15,lat=34,lon=-118,north,utc=-8;
 public int doy=172;
 public bool shadows=true,lamps;
 Vector3 ray;
 // NOAA fractional year approximation, longitude east, clock offset in hours.
 public static Vector3 Sun(int day,float hour,float lat,float lon,float utc,float north){
  double g=Math.PI*2/365*(day-1+(hour-12)/24);
  double eq=229.18*(.000075+.001868*Math.Cos(g)-.032077*Math.Sin(g)-.014615*Math.Cos(2*g)-.040849*Math.Sin(2*g));
  double d=.006918-.399912*Math.Cos(g)+.070257*Math.Sin(g)-.006758*Math.Cos(2*g)+.000907*Math.Sin(2*g)-.002697*Math.Cos(3*g)+.00148*Math.Sin(3*g);
  double h=(hour*15+eq/4+lon-utc*15-180)*Math.PI/180;
  double p=lat*Math.PI/180;
  return Quaternion.Euler(0,north,0)*new Vector3((float)(-Math.Cos(d)*Math.Sin(h)),(float)(Math.Sin(p)*Math.Sin(d)+Math.Cos(p)*Math.Cos(d)*Math.Cos(h)),(float)(Math.Cos(p)*Math.Sin(d)-Math.Sin(p)*Math.Cos(d)*Math.Cos(h)));
 }
 public float Horizon(bool dawn){
  for(int i=1;i<288;i++){
   float h=i/12f;
   if((Sun(doy,h,lat,lon,utc,0).y>=0)==dawn&&(Sun(doy,h-1/12f,lat,lon,utc,0).y>=0)!=dawn)return h;
  }
  return -1;
 }
 public float Tick(Light light,Transform root,float t){
  var target=Sun(doy,hour,lat,lon,utc,north);
  ray=ray==Vector3.zero?target:Vector3.Slerp(ray,target,t);
  float day=Mathf.InverseLerp(-.15f,.32f,ray.y);
  light.transform.rotation=Quaternion.LookRotation(-root.TransformDirection(ray),root.forward);
  light.intensity=.64f*Mathf.Clamp01(ray.y*5);
  light.color=Color.Lerp(new Color(1,.53f,.22f),new Color(1,.965f,.91f),day);
  light.shadows=shadows&&ray.y>0?LightShadows.Hard:LightShadows.None;
  Shader.SetGlobalFloat("_Inside",lamps?1:0);Shader.SetGlobalFloat("_Day",day);
  return day;
 }
}
}
