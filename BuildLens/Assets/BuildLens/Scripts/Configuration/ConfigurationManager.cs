using UnityEngine;
namespace BuildLens {
public static class ConfigurationManager {
 const string key="BuildLens.House01.finishes.1";
 public static void Save(MaterialManager m){PlayerPrefs.SetString(key,m.Snapshot());PlayerPrefs.Save();}
 public static bool Load(MaterialManager m){
  if(!PlayerPrefs.HasKey(key))return false;
  m.Push();m.Restore(PlayerPrefs.GetString(key));return true;
 }
}
}
