using UnityEngine;
using System;
namespace BuildLens {
[Serializable] public class Room {
 public string name;
 public int f;
 public float x,z,X,Z,sx,sz,h;
 public float Width=>X-x;
 public float Depth=>Z-z;
 public Vector3 Center=>new Vector3((x+X)/2,f*3.25f,(z+Z)/2);
 public bool Contains(Vector3 p)=>p.x>=x&&p.x<=X&&p.z>=z&&p.z<=Z;
}
[Serializable] public class Barrier { public float x,z,X,Z; public int f; }
[Serializable] public class Layout { public Room[] rooms; public Barrier[] barriers; public float area,height,width; }
[CreateAssetMenu(menuName="BuildLens/House definition")]
public class HouseDefinition:ScriptableObject {
 public Layout plan;
 public Material[] palette;
 public Material Finish(string name)=>Array.Find(palette,m=>m.name==name);
}
}
