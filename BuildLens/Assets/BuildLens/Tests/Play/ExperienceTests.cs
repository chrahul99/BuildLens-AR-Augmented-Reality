using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using System.Collections;
using System.Linq;
namespace BuildLens.Tests {
public class ExperienceTests {
 [UnityTest]public IEnumerator HouseRespondsToCommands(){
  yield return SceneManager.LoadSceneAsync("Courtyard");
  yield return null;
  var b=Object.FindAnyObjectByType<BuildingManager>();
  var p=b.parts.First(s=>s.category=="Roof");
  Assert.IsTrue(p.gameObject.activeInHierarchy);
  b.ui.Command("floor|1|0|0|0");
  b.Refresh(1);
  Assert.IsFalse(p.gameObject.activeInHierarchy);
  b.ui.Command("floor|1|1|1|2");
  b.floors.spread=2;b.Refresh(1);Assert.AreEqual(4,p.transform.localPosition.y);
  var m=b.materials;
  var before=m.Snapshot();b.ui.Command("paint|ExteriorWalls|-1|Brick|");
  Assert.IsTrue(m.state.choices.Contains("Brick"));
  b.ui.Command("undo");Assert.AreEqual(before,m.Snapshot());
  b.ui.Command("redo");Assert.IsTrue(m.state.choices.Contains("Brick"));
  b.ui.Command("time|scrub|0.4");b.Refresh(1);
  Assert.IsFalse(p.gameObject.activeSelf);
  b.ui.Command("time|skip");b.ui.Command("walk|1");yield return null;
  Assert.IsTrue(b.walk.active);Assert.AreEqual(1.61f,b.cam.transform.position.y,.01f);
 }
 [UnityTest]public IEnumerator ProfilesAtSection(){
  yield return SceneManager.LoadSceneAsync("Courtyard");yield return null;
  var b=Object.FindAnyObjectByType<BuildingManager>();
  b.ui.Command("cut|0|0|1");
  yield return null;yield return null;
  var cap=b.root.Find("Section profiles").GetComponent<MeshFilter>();
  Assert.Greater(cap.sharedMesh.vertexCount,6);
  b.ui.Command("cut|0|0|0");yield return null;
  Assert.IsFalse(cap.GetComponent<MeshRenderer>().enabled);
 }
 [UnityTest]public IEnumerator ModelSpaceDimensions(){
  yield return SceneManager.LoadSceneAsync("Courtyard");yield return null;
  var b=Object.FindAnyObjectByType<BuildingManager>();
  var p=b.parts.First(s=>s.category=="Flooring");
  b.user.localScale=Vector3.one*.12f;b.user.localRotation=Quaternion.Euler(20,51,25);
  b.measure.Point(p,p.transform.TransformPoint(Vector3.zero));
  b.measure.Point(p,p.transform.TransformPoint(new Vector3(3,0,4)));
  Assert.AreEqual(5,Vector3.Distance(b.measure.a,b.measure.b),.001f);
 }
}
}
