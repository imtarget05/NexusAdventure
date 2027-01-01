using NUnit.Framework;
using NexusAdventure.Core;
using NexusAdventure.Runtime;
using UnityEngine;
public class ExpeditionTests
{
    [Test]public void DuplicateCrystalDoesNotIncrement(){var s=new ExpeditionState(3);Assert.IsTrue(s.Collect(0));Assert.IsFalse(s.Collect(0));Assert.AreEqual(1,s.Collected);}
    [Test]public void InvalidCrystalRejected(){var s=new ExpeditionState(3);Assert.IsFalse(s.Collect(-1));Assert.IsFalse(s.Collect(3));}
    [Test]public void GateRequiresAllCrystals(){var s=new ExpeditionState(3);s.Collect(0);s.Collect(1);Assert.IsFalse(s.GateOpen);s.Collect(2);Assert.IsTrue(s.GateOpen);}
    [Test]public void FinishBlockedBeforeGate(){var s=new ExpeditionState(1);Assert.IsFalse(s.Finish());s.Collect(0);Assert.IsTrue(s.Finish());Assert.IsFalse(s.Finish());}
    [Test]public void CheckpointCannotRegress(){var s=new ExpeditionState(1);Assert.IsTrue(s.ReachCheckpoint(1));Assert.IsFalse(s.ReachCheckpoint(0));Assert.AreEqual(1,s.Checkpoint);}
    [Test]public void FallRetainsCollectibles(){var s=new ExpeditionState(3);s.Collect(0);s.ReachCheckpoint(1);s.Fall();Assert.AreEqual(1,s.Collected);Assert.AreEqual(1,s.Checkpoint);Assert.AreEqual(1,s.Falls);}
    [Test]public void CompleteIsTerminal(){var s=new ExpeditionState(1);s.Collect(0);s.Finish();s.Fall();Assert.AreEqual(0,s.Falls);Assert.IsFalse(s.ReachCheckpoint(1));}
    [Test]public void RestoredRunKeepsUniqueProgress(){var s=new ExpeditionState(3);Assert.IsTrue(s.Restore(new[]{0,2},1,2,false));Assert.AreEqual(2,s.Collected);Assert.AreEqual(1,s.Checkpoint);Assert.AreEqual(2,s.Falls);CollectionAssert.AreEqual(new[]{0,2},s.GetCollectedIds());}
    [Test]public void InvalidRestoreDoesNotPartiallyMutateState(){var s=new ExpeditionState(3);s.Collect(1);Assert.IsFalse(s.Restore(new[]{0,0},1,0,false));Assert.AreEqual(1,s.Collected);Assert.IsFalse(s.Restore(new[]{0},3,0,false));Assert.AreEqual(1,s.Collected);}
    [Test]public void CompletionCannotRestoreWithoutAllCrystals(){var s=new ExpeditionState(3);Assert.IsFalse(s.Restore(new[]{0,1},1,0,true));Assert.AreEqual(0,s.Collected);}
    [Test]public void SaveStoreRoundTripsProgress()
    {
        ExpeditionSaveStore.Delete();
        try
        {
            var source=new ExpeditionState(3);source.Collect(0);source.ReachCheckpoint(1);source.Fall();
            ExpeditionSaveStore.Save(source,12.5f);
            var restored=new ExpeditionState(3);
            Assert.IsTrue(ExpeditionSaveStore.TryLoad(restored,out var elapsed));
            Assert.AreEqual(1,restored.Collected);Assert.AreEqual(1,restored.Checkpoint);Assert.AreEqual(1,restored.Falls);Assert.AreEqual(12.5f,elapsed);
        }
        finally{ExpeditionSaveStore.Delete();}
    }
}
