using NUnit.Framework;
using NexusAdventure.Core;
public class ExpeditionTests
{
    [Test]public void DuplicateCrystalDoesNotIncrement(){var s=new ExpeditionState(3);Assert.IsTrue(s.Collect(0));Assert.IsFalse(s.Collect(0));Assert.AreEqual(1,s.Collected);}
    [Test]public void InvalidCrystalRejected(){var s=new ExpeditionState(3);Assert.IsFalse(s.Collect(-1));Assert.IsFalse(s.Collect(3));}
    [Test]public void GateRequiresAllCrystals(){var s=new ExpeditionState(3);s.Collect(0);s.Collect(1);Assert.IsFalse(s.GateOpen);s.Collect(2);Assert.IsTrue(s.GateOpen);}
    [Test]public void FinishBlockedBeforeGate(){var s=new ExpeditionState(1);Assert.IsFalse(s.Finish());s.Collect(0);Assert.IsTrue(s.Finish());Assert.IsFalse(s.Finish());}
    [Test]public void CheckpointCannotRegress(){var s=new ExpeditionState(1);Assert.IsTrue(s.ReachCheckpoint(1));Assert.IsFalse(s.ReachCheckpoint(0));Assert.AreEqual(1,s.Checkpoint);}
    [Test]public void FallRetainsCollectibles(){var s=new ExpeditionState(3);s.Collect(0);s.ReachCheckpoint(1);s.Fall();Assert.AreEqual(1,s.Collected);Assert.AreEqual(1,s.Checkpoint);Assert.AreEqual(1,s.Falls);}
    [Test]public void CompleteIsTerminal(){var s=new ExpeditionState(1);s.Collect(0);s.Finish();s.Fall();Assert.AreEqual(0,s.Falls);Assert.IsFalse(s.ReachCheckpoint(1));}
}
