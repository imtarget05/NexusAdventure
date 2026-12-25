using System.Collections;
using NUnit.Framework;
using NexusAdventure.Runtime;
using UnityEngine;
using UnityEngine.TestTools;
public class ExpeditionSmokeTests
{
    [UnityTest]
    public IEnumerator SceneBootstrapsOriginalCourse()
    {
        var root=new GameObject("Adventure test root");
        var config=ScriptableObject.CreateInstance<LevelConfig>();
        try
        {
            root.AddComponent<ExpeditionController>().config=config;
            yield return null;
            var actor=root.transform.Find("Explorer");
            Assert.IsNotNull(actor);
            Assert.IsNotNull(actor.GetComponent<CharacterController>());
            Assert.IsNotNull(root.transform.Find("Checkpoint"));
            Assert.IsTrue(root.transform.Find("Locked gate").gameObject.activeSelf);
            Assert.IsNotNull(root.transform.Find("Crystal 0"));
            Assert.IsNotNull(root.transform.Find("Crystal 1"));
            Assert.IsNotNull(root.transform.Find("Crystal 2"));
            Assert.IsNotNull(root.transform.Find("Main Camera").GetComponent<Camera>());
        }
        finally{Object.Destroy(root);Object.Destroy(config);}
        yield return null;
    }
}
