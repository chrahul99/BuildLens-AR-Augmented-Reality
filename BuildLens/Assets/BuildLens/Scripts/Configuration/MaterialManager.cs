using UnityEngine;
using System;
using System.Collections.Generic;
namespace BuildLens {
[Serializable] public class FinishSet {public string[] choices; public string[] colors;}
public class MaterialManager {
 public FinishSet state;
 public Stack<string> undo=new(),redo=new();
 public string Snapshot()=>JsonUtility.ToJson(state);
 public void Reset(Surface[] parts){
  if(state!=null)Push();
  state=new(){choices=Array.ConvertAll(parts,x=>x.finish),colors=new string[parts.Length]};
 }
 public void Push(){undo.Push(Snapshot());redo.Clear();}
 public void Restore(string data){
  var s=JsonUtility.FromJson<FinishSet>(data);
  if(s.choices.Length==state.choices.Length)state=s;
 }
 public void History(bool back){
  var a=back?undo:redo;var b=back?redo:undo;
  if(a.Count==0)return;
  b.Push(Snapshot());Restore(a.Pop());
 }
 public int Apply(Surface[] parts,string slot,int room,string finish,string tint){
  int count=0;
  for(int i=0;i<parts.Length;i++){
   if(parts[i].Slot!=slot||room>=0&&parts[i].room!=room)continue;
   if(count++==0)Push();
   if(finish!="")state.choices[i]=finish;
   state.colors[i]=tint;
  }
  return count;
 }
}
}
