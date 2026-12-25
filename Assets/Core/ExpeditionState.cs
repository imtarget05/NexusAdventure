using System;
using System.Collections.Generic;
namespace NexusAdventure.Core
{
    public sealed class ExpeditionState
    {
        readonly HashSet<int> crystals=new HashSet<int>();
        public int Goal{get;}
        public int LastCheckpoint{get;}
        public int Collected=>crystals.Count;
        public int Checkpoint{get;private set;}
        public int Falls{get;private set;}
        public bool GateOpen=>Collected>=Goal;
        public bool Complete{get;private set;}
        public ExpeditionState(int goal,int lastCheckpoint=1){if(goal<=0)throw new ArgumentOutOfRangeException(nameof(goal));if(lastCheckpoint<0)throw new ArgumentOutOfRangeException(nameof(lastCheckpoint));Goal=goal;LastCheckpoint=lastCheckpoint;}
        public bool Collect(int id)=>!Complete&&id>=0&&id<Goal&&crystals.Add(id);
        public bool ReachCheckpoint(int id){if(Complete||id<=Checkpoint||id>LastCheckpoint)return false;Checkpoint=id;return true;}
        public void Fall(){if(!Complete)Falls++;}
        public bool Finish(){if(Complete||!GateOpen)return false;Complete=true;return true;}
    }
}
