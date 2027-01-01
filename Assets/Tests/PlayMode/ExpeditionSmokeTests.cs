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

    [UnityTest]
    public IEnumerator MenuCanSaveAndContinueAPlayingRun()
    {
        PlayerPrefs.DeleteKey("nexus-adventure.progress.v1");
        var root = new GameObject("Adventure menu test root");
        var config = ScriptableObject.CreateInstance<LevelConfig>();
        try
        {
            var controller = root.AddComponent<ExpeditionController>();
            controller.config = config;
            yield return null;

            Assert.AreEqual(ExpeditionPhase.MainMenu, controller.Phase);
            controller.StartNewExpedition();
            Assert.AreEqual(ExpeditionPhase.Playing, controller.Phase);
            controller.PauseExpedition();
            controller.SaveAndReturnToMenu();
            Assert.AreEqual(ExpeditionPhase.MainMenu, controller.Phase);
            Assert.IsTrue(controller.CanContinue);

            controller.ContinueExpedition();
            Assert.AreEqual(ExpeditionPhase.Playing, controller.Phase);
        }
        finally
        {
            PlayerPrefs.DeleteKey("nexus-adventure.progress.v1");
            Object.Destroy(root);
            Object.Destroy(config);
        }
        yield return null;
    }

    [UnityTest]
    public IEnumerator FullRunKeepsProgressAfterFallAndCompletes()
    {
        PlayerPrefs.DeleteKey("nexus-adventure.progress.v1");
        var root = new GameObject("Adventure full run test root");
        var config = ScriptableObject.CreateInstance<LevelConfig>();
        config.hazardSpeed = .1f;
        try
        {
            var controller = root.AddComponent<ExpeditionController>();
            controller.config = config;
            yield return null;

            controller.StartNewExpedition();
            var player = root.transform.Find("Explorer").GetComponent<CharacterController>();
            MovePlayer(player, root.transform.Find("Crystal 0").position);
            for (var frame = 0; frame < 3 && controller.Collected < 1; frame++)
                yield return null;
            Assert.AreEqual(1, controller.Collected);

            MovePlayer(player, new Vector3(0, 1, 9));
            yield return null;
            Assert.AreEqual(1, controller.Checkpoint);

            MovePlayer(player, new Vector3(0, -5, 0));
            yield return null;
            Assert.AreEqual(1, controller.Falls);
            Assert.AreEqual(1, controller.Collected);
            Assert.AreEqual(1, controller.Checkpoint);

            for (var crystal = 1; crystal < controller.Goal; crystal++)
            {
                MovePlayer(player, root.transform.Find("Crystal " + crystal).position);
                for (var frame = 0; frame < 3 && controller.Collected <= crystal; frame++)
                    yield return null;
                Assert.AreEqual(crystal + 1, controller.Collected);
            }

            Assert.IsTrue(controller.GateOpen);
            Assert.IsFalse(root.transform.Find("Locked gate").gameObject.activeSelf);
            MovePlayer(player, new Vector3(0, 1, 19.5f));
            yield return null;
            Assert.AreEqual(ExpeditionPhase.Complete, controller.Phase);
        }
        finally
        {
            PlayerPrefs.DeleteKey("nexus-adventure.progress.v1");
            Object.Destroy(root);
            Object.Destroy(config);
        }
        yield return null;
    }

    static void MovePlayer(CharacterController player, Vector3 position)
    {
        player.enabled = false;
        player.transform.position = position;
        player.enabled = true;
    }
}
