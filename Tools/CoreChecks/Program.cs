using NexusAdventure.Core;
Check("collect distinct IDs",()=>{var s=new ExpeditionState(2);return s.Collect(0)&&!s.Collect(0)&&s.Collected==1;});
Check("invalid item IDs",()=>{var s=new ExpeditionState(2);return !s.Collect(-1)&&!s.Collect(2);});
Check("gate and finish",()=>{var s=new ExpeditionState(2);s.Collect(0);if(s.Finish())return false;s.Collect(1);return s.GateOpen&&s.Finish()&&!s.Finish();});
Check("checkpoint bounds",()=>{var s=new ExpeditionState(2,1);return !s.ReachCheckpoint(2)&&s.ReachCheckpoint(1)&&!s.ReachCheckpoint(0);});
Check("respawn preserves progress",()=>{var s=new ExpeditionState(2);s.Collect(0);s.ReachCheckpoint(1);s.Fall();return s.Falls==1&&s.Collected==1&&s.Checkpoint==1;});
Check("terminal state",()=>{var s=new ExpeditionState(1);s.Collect(0);s.Finish();s.Fall();return s.Falls==0&&!s.ReachCheckpoint(1);});
Check("save restore",()=>{var s=new ExpeditionState(3);return s.Restore(new[]{0,2},1,2,false)&&s.Collected==2&&s.Checkpoint==1&&s.Falls==2&&s.GetCollectedIds().SequenceEqual(new[]{0,2});});
Check("invalid restore is atomic",()=>{var s=new ExpeditionState(3);s.Collect(1);return !s.Restore(new[]{0,0},1,0,false)&&!s.Restore(new[]{0},2,0,false)&&s.Collected==1&&s.GetCollectedIds().SequenceEqual(new[]{1});});
Check("completion restore requires goal",()=>{var s=new ExpeditionState(3);return !s.Restore(new[]{0,1},1,0,true)&&s.Collected==0;});
Console.WriteLine("All core checks passed.");
static void Check(string name,Func<bool> test){if(!test())throw new InvalidOperationException("FAIL: "+name);Console.WriteLine("PASS: "+name);}
