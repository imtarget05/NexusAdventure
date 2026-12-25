using System.Collections.Generic;
using NexusAdventure.Core;
using UnityEngine;

namespace NexusAdventure.Runtime
{
    // Original obstacle course; primitive geometry and procedural motion.
    public sealed class ExpeditionController:MonoBehaviour
    {
        public LevelConfig config;
        CharacterController player;
        ExpeditionState state;
        Transform cameraRig,gate,hazard;
        Vector3[] checkpoints={new Vector3(0,1,0),new Vector3(0,1,9)};
        readonly List<Transform> crystals=new List<Transform>();
        readonly List<Material> materials=new List<Material>();
        float vertical;
        float elapsed;
        bool initialized;
        bool paused;
        Vector3 touchMove;
        bool touchJumpRequested;
        Material floor,orange,blue,green,purple;
        void Start()
        {
            if(!config||!config.Valid){Debug.LogError("Adventure level configuration invalid");enabled=false;return;}
            state=new ExpeditionState(3,checkpoints.Length-1);
            floor=Mat(new Color(.17f,.31f,.39f));orange=Mat(new Color(.95f,.35f,.15f));blue=Mat(new Color(.12f,.65f,.95f));
            green=Mat(new Color(.2f,.7f,.4f));purple=Mat(new Color(.7f,.25f,.95f));
            Box("Start deck",new Vector3(0,-.35f,0),new Vector3(8,.7f,6),floor);
            Box("Stepping island A",new Vector3(-1.5f,-.25f,4.8f),new Vector3(4,.5f,2.1f),floor);
            Box("Stepping island B",new Vector3(1.2f,-.25f,7.2f),new Vector3(4,.5f,2.1f),floor);
            Box("Checkpoint deck",new Vector3(0,-.35f,11),new Vector3(8,.7f,6),floor);
            Box("Final deck",new Vector3(0,-.35f,18),new Vector3(8,.7f,6),floor);
            Box("Bridge",new Vector3(0,-.25f,14.5f),new Vector3(2,.5f,2),floor);
            Box("Checkpoint",new Vector3(0,.1f,9),new Vector3(1.8f,.2f,1.8f),green);
            gate=Box("Locked gate",new Vector3(0,1.4f,17),new Vector3(8,2.8f,.35f),purple).transform;
            hazard=Box("Moving obstacle",new Vector3(0,.55f,12),new Vector3(1.3f,1.1f,1.2f),orange).transform;
            DisableCollider(hazard.gameObject); // collision resolved by deterministic distance test below
            AddCrystal(new Vector3(-1.5f,.65f,4.8f));AddCrystal(new Vector3(1.2f,.65f,7.2f));AddCrystal(new Vector3(2.8f,.65f,11.5f));
            Box("Exit",new Vector3(0,.08f,19.5f),new Vector3(2,.16f,2),green);
            var actor=GameObject.CreatePrimitive(PrimitiveType.Capsule);actor.name="Explorer";actor.transform.SetParent(transform);
            DisableCollider(actor);actor.GetComponent<Renderer>().sharedMaterial=blue;
            player=actor.AddComponent<CharacterController>();player.height=2;player.radius=.45f;actor.transform.position=checkpoints[0];
            var cam=new GameObject("Main Camera");cam.transform.SetParent(transform);cam.tag="MainCamera";cam.AddComponent<Camera>();cameraRig=cam.transform;
            var light=new GameObject("Sun");light.transform.SetParent(transform);light.AddComponent<Light>().type=LightType.Directional;light.transform.rotation=Quaternion.Euler(45,-30,0);
            initialized=true;
        }
        Material Mat(Color color)
        {
            var shader=Shader.Find("Standard")??Shader.Find("Universal Render Pipeline/Lit");
            if(!shader)throw new System.InvalidOperationException("Compatible shader missing");
            var m=new Material(shader);m.color=color;materials.Add(m);return m;
        }
        GameObject Box(string name,Vector3 position,Vector3 scale,Material material)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(transform);
            o.transform.position=position;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=material;return o;
        }
        void DisableCollider(GameObject obj)
        {var collider=obj.GetComponent<Collider>();if(collider){collider.enabled=false;Destroy(collider);}}
        void AddCrystal(Vector3 p)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name="Crystal "+crystals.Count;
            o.transform.SetParent(transform);o.transform.position=p;o.transform.localScale=new Vector3(.55f,.85f,.55f);
            o.GetComponent<Renderer>().sharedMaterial=blue;DisableCollider(o);crystals.Add(o.transform);
        }
        void Update()
        {
            if(!initialized)return;
            if(KeyboardControls.RestartPressed()){Restart();return;}
            if(paused||state.Complete){touchMove=Vector3.zero;touchJumpRequested=false;return;}
            elapsed+=Time.deltaTime;
            var move=KeyboardControls.Movement()+touchMove;
            if(move.sqrMagnitude>1f)move.Normalize();
            if(player.isGrounded&&vertical<0)vertical=-2;
            if((KeyboardControls.ActionPressed()||touchJumpRequested)&&player.isGrounded)vertical=config.jumpSpeed;
            touchJumpRequested=false;
            touchMove=Vector3.zero;
            vertical-=config.gravity*Time.deltaTime;
            player.Move((move*config.moveSpeed+Vector3.up*vertical)*Time.deltaTime);
            var p=player.transform.position;
            if(p.y < -4){Respawn();return;}
            if((p-checkpoints[1]).sqrMagnitude<2.5f)state.ReachCheckpoint(1);
            hazard.position=new Vector3(Mathf.Sin(Time.time*config.hazardSpeed)*3,.55f,12);
            if((p-hazard.position).sqrMagnitude<1.25f){Respawn();return;}
            for(int i=0;i<crystals.Count;i++)
            {
                var c=crystals[i];if(!c.gameObject.activeSelf)continue;
                c.Rotate(0,90*Time.deltaTime,60*Time.deltaTime);
                if((c.position-p).sqrMagnitude<config.interactDistance*config.interactDistance&&state.Collect(i))c.gameObject.SetActive(false);
            }
            gate.gameObject.SetActive(!state.GateOpen);
            if((p-new Vector3(0,1,19.5f)).sqrMagnitude<2)state.Finish();
        }
        void LateUpdate()
        {
            if(!initialized)return;
            var focus=player.transform.position;
            cameraRig.position=Vector3.Lerp(cameraRig.position,focus+new Vector3(0,12,-10),1-Mathf.Exp(-8*Time.deltaTime));
            cameraRig.LookAt(focus+Vector3.forward*2);
        }
        void Restart()
        {state=new ExpeditionState(crystals.Count,checkpoints.Length-1);elapsed=0;paused=false;touchMove=Vector3.zero;touchJumpRequested=false;foreach(var c in crystals)c.gameObject.SetActive(true);gate.gameObject.SetActive(true);MoveToCheckpoint();}
        void MoveToCheckpoint()
        {player.enabled=false;player.transform.position=checkpoints[state.Checkpoint];player.enabled=true;vertical=0;}
        void Respawn()
        {
            state.Fall();MoveToCheckpoint();
        }
        void OnGUI()
        {
            if(!initialized)return;
            float w=Mathf.Min(375f,Screen.width-32f);
            GUILayout.BeginArea(new Rect(16,16,w,205),GUI.skin.box);
            GUILayout.Label("NEXUS ADVENTURE | Crystal Causeway");
            GUILayout.Label("WASD / Touch D-Pad: move | Space / Jump | R: restart");
            GUILayout.Label("Crystals: "+state.Collected+" / "+state.Goal+" | Falls: "+state.Falls);
            GUILayout.Label("Checkpoint: "+state.Checkpoint+" | Time: "+elapsed.ToString("F1")+"s");
            GUILayout.Label(paused?"PAUSED":state.Complete?"EXPEDITION COMPLETE":state.GateOpen?"Gate unlocked — reach exit":"Collect all crystals and reach exit");
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(paused?"Resume":"Pause"))paused=!paused;
            if(GUILayout.Button(state.Complete?"Play Again":"Restart"))Restart();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            // Mobile touch D-pad (bottom-left) and Jump button (bottom-right)
            float btn=Mathf.Clamp(Screen.height*0.09f,48f,72f);
            float padX=24f,padY=Screen.height-(btn*3f)-24f;
            if(GUI.RepeatButton(new Rect(padX+btn,padY,btn,btn),"▲"))touchMove+=Vector3.forward;
            if(GUI.RepeatButton(new Rect(padX,padY+btn,btn,btn),"◄"))touchMove+=Vector3.left;
            if(GUI.RepeatButton(new Rect(padX+btn*2f,padY+btn,btn,btn),"►"))touchMove+=Vector3.right;
            if(GUI.RepeatButton(new Rect(padX+btn,padY+btn*2f,btn,btn),"▼"))touchMove+=Vector3.back;
            if(GUI.Button(new Rect(Screen.width-btn*1.9f-24f,Screen.height-btn*1.5f-24f,btn*1.9f,btn*1.5f),"JUMP"))touchJumpRequested=true;
        }
        void OnDestroy(){foreach(var m in materials)if(m)Destroy(m);}
    }
}
