using NUnit.Framework;
using UnityEngine;
using UnityEditor;
namespace BuildLens.Tests {
public class DesignTests {
 [Test]public void PackageContainsFurnishedRoomsAndStairs(){
  var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BuildLens/Prefabs/BuildingRoot.prefab");
  Assert.IsNotNull(asset.transform.Find("GroundFloor/Furniture"));
  Assert.IsNotNull(asset.transform.Find("FirstFloor/Windows"));
  Assert.IsNotNull(asset.transform.Find("Staircase"));
  Assert.Greater(asset.GetComponentsInChildren<Surface>().Length,150);
 }
 [Test]public void RoomDimensionsAndVoids(){
  var plan=AssetDatabase.LoadAssetAtPath<HouseDefinition>("Assets/BuildLens/ScriptableObjects/House01.asset").plan;
  Assert.AreEqual(35,plan.rooms[1].Width*plan.rooms[1].Depth);
  Assert.AreEqual(6.25f,plan.rooms[1].h);
  Assert.AreEqual(320-35-1.5f*5.3f,plan.area,.001f);
  foreach(var r in plan.rooms)Assert.IsTrue(r.Contains(new Vector3(r.sx,0,r.sz)),r.name);
 }
 [Test]public void FeetAndStairPitch(){
  Assert.AreEqual(3.28084f,MeasurementManager.Units(1,true),.00001f);
  Assert.AreEqual(3.25f,WalkthroughManager.Stairs(3.85f));
  Assert.AreEqual(1.625f,WalkthroughManager.Stairs(1.2f),.0001f);
 }
 [Test]public void SunNoonAndNorth(){
  Assert.Greater(SunlightManager.Sun(80,12,0,0,0,0).y,.998f);
  Assert.Less(SunlightManager.Sun(80,0,0,0,0,0).y,-.998f);
  var ray=SunlightManager.Sun(80,6,0,0,0,90);
  Assert.Less(ray.z,-.99);
 }
 [Test]public void SectionUsesIntersection(){
  var d=new Vector3(1,-1,0);
  Assert.IsTrue(SectionCutManager.Inside(new(-2,1,334),Vector3.zero,d));
  Assert.IsFalse(SectionCutManager.Inside(new(-2,-1,0),Vector3.zero,d));
 }
 [Test]public void AnchorFromKnownTarget(){
  var ar=new ARTrackingManager();
  ar.Receive(new float[]{1,0,0,0,0,1,0,0,0,0,1,0,-594,-420,-1188,1,1188,840,45},32.67f);
  Assert.AreEqual(32.67,ar.position.z,.001);
  Assert.AreEqual(1,ar.position.y,.001);
  Assert.That(Vector3.Dot(ar.rotation*Vector3.up,Vector3.back),Is.GreaterThan(.999f));
  ar.Lose();Assert.IsFalse(ar.found);
 }
 [Test]public void StageReversal(){
  var c=new ConstructionManager();c.Control("replay");c.Tick(1.5f);
  Assert.AreEqual(1,c.Stage(0));Assert.AreEqual(0,c.Stage(1));
  c.Control("reverse");c.Tick(.75f);Assert.AreEqual(.5f,c.Stage(0));
 }
}
}
