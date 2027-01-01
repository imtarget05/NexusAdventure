using UnityEngine;

namespace NexusAdventure.Runtime
{
    [RequireComponent(typeof(ExpeditionController))]
    public sealed class ExpeditionHud : MonoBehaviour
    {
        ExpeditionController controller;
        GUIStyle panelStyle;
        GUIStyle buttonStyle;
        GUIStyle titleStyle;
        GUIStyle headingStyle;
        Texture2D panelTexture;
        Texture2D buttonTexture;
        Texture2D buttonHoverTexture;
        bool stylesInitialized;

        void Awake()
        {
            controller = GetComponent<ExpeditionController>();
        }

        void InitializeStyles()
        {
            if (stylesInitialized) return;
            panelTexture = Texture(new Color(.035f, .075f, .09f, .94f));
            buttonTexture = Texture(new Color(.12f, .28f, .31f, 1));
            buttonHoverTexture = Texture(new Color(.16f, .48f, .49f, 1));

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(22, 22, 18, 18),
                border = new RectOffset(12, 12, 12, 12)
            };
            panelStyle.normal.background = panelTexture;

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                fixedHeight = 46,
                margin = new RectOffset(0, 0, 5, 5)
            };
            buttonStyle.normal.background = buttonTexture;
            buttonStyle.hover.background = buttonHoverTexture;
            buttonStyle.active.background = buttonHoverTexture;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.textColor = Color.white;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            titleStyle.normal.textColor = new Color(.45f, .88f, .82f);

            headingStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 27,
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            headingStyle.normal.textColor = Color.white;
            stylesInitialized = true;
        }

        void OnGUI()
        {
            if (!controller || !controller.IsReady) return;
            InitializeStyles();

            switch (controller.Phase)
            {
                case ExpeditionPhase.MainMenu:
                    DrawMainMenu();
                    break;
                case ExpeditionPhase.Playing:
                    DrawPlayHud();
                    DrawTouchControls();
                    break;
                case ExpeditionPhase.Paused:
                    DrawPlayHud();
                    DrawOverlay("PAUSED", "Your expedition is safe. Resume when ready.", DrawPauseActions);
                    break;
                case ExpeditionPhase.Complete:
                    DrawPlayHud();
                    DrawOverlay("CAUSEWAY CLEARED", "Three crystals recovered. Time: " + controller.ElapsedSeconds.ToString("F1") + "s", DrawCompleteActions);
                    break;
            }
        }

        void DrawMainMenu()
        {
            var width = Mathf.Min(460, Screen.width - 32);
            var height = controller.CanContinue ? 360 : 310;
            var rect = new Rect((Screen.width - width) * .5f, (Screen.height - height) * .5f, width, height);
            GUILayout.BeginArea(rect, panelStyle);
            GUILayout.Label("NEXUS ADVENTURE  /  FIELD NOTE 01", titleStyle);
            GUILayout.Space(10);
            GUILayout.Label("CRYSTAL\nCAUSEWAY", headingStyle);
            GUILayout.Space(8);
            GUILayout.Label("Cross the broken causeway. Recover every crystal. Reach the beacon.", GUI.skin.label);
            GUILayout.Space(16);
            if (controller.CanContinue && GUILayout.Button("CONTINUE EXPEDITION", buttonStyle))
                controller.ContinueExpedition();
            if (GUILayout.Button(controller.CanContinue ? "START A NEW RUN" : "BEGIN EXPEDITION", buttonStyle))
                controller.StartNewExpedition();
            GUILayout.Space(5);
            GUILayout.Label("WASD move  ·  SPACE jump  ·  R restart", GUI.skin.label);
            GUILayout.EndArea();
        }

        void DrawPlayHud()
        {
            var width = Mathf.Min(420, Screen.width - 32);
            GUILayout.BeginArea(new Rect(16, 16, width, 134), panelStyle);
            GUILayout.Label("CRYSTAL CAUSEWAY  /  EXPEDITION 01", titleStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("CRYSTALS  " + controller.Collected + " / " + controller.Goal);
            GUILayout.FlexibleSpace();
            GUILayout.Label("FALLS  " + controller.Falls);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("CHECKPOINT  " + (controller.Checkpoint + 1));
            GUILayout.FlexibleSpace();
            GUILayout.Label(controller.GateOpen ? "GATE OPEN" : "GATE SEALED");
            GUILayout.EndHorizontal();
            GUILayout.Label(controller.GateOpen ? "Beacon ahead — keep moving." : "Recover the remaining crystals to open the gate.");
            GUILayout.EndArea();

            var actionWidth = 116;
            if (GUI.Button(new Rect(Screen.width - actionWidth - 16, 16, actionWidth, 46), "PAUSE", buttonStyle))
                controller.PauseExpedition();
        }

        void DrawTouchControls()
        {
            var button = Mathf.Clamp(Screen.height * .09f, 46, 68);
            var left = 18f;
            var bottom = Screen.height - button * 3 - 22;
            if (GUI.RepeatButton(new Rect(left + button, bottom, button, button), "W", buttonStyle))
                controller.AddTouchMovement(Vector3.forward);
            if (GUI.RepeatButton(new Rect(left, bottom + button, button, button), "A", buttonStyle))
                controller.AddTouchMovement(Vector3.left);
            if (GUI.RepeatButton(new Rect(left + button * 2, bottom + button, button, button), "D", buttonStyle))
                controller.AddTouchMovement(Vector3.right);
            if (GUI.RepeatButton(new Rect(left + button, bottom + button * 2, button, button), "S", buttonStyle))
                controller.AddTouchMovement(Vector3.back);

            var jumpWidth = button * 1.8f;
            if (GUI.Button(new Rect(Screen.width - jumpWidth - 22, Screen.height - button * 1.45f - 22, jumpWidth, button * 1.45f), "JUMP", buttonStyle))
                controller.RequestTouchJump();
        }

        void DrawOverlay(string heading, string description, System.Action drawActions)
        {
            var width = Mathf.Min(440, Screen.width - 32);
            var rect = new Rect((Screen.width - width) * .5f, (Screen.height - 310) * .5f, width, 310);
            GUILayout.BeginArea(rect, panelStyle);
            GUILayout.Label(heading, titleStyle);
            GUILayout.Space(12);
            GUILayout.Label(description, headingStyle);
            GUILayout.Space(18);
            drawActions();
            GUILayout.EndArea();
        }

        void DrawPauseActions()
        {
            if (GUILayout.Button("RESUME", buttonStyle)) controller.ResumeExpedition();
            if (GUILayout.Button("SAVE & RETURN TO MENU", buttonStyle)) controller.SaveAndReturnToMenu();
            if (GUILayout.Button("RESTART RUN", buttonStyle)) controller.StartNewExpedition();
        }

        void DrawCompleteActions()
        {
            if (GUILayout.Button("PLAY AGAIN", buttonStyle)) controller.StartNewExpedition();
            if (GUILayout.Button("RETURN TO MENU", buttonStyle)) controller.SaveAndReturnToMenu();
        }

        static Texture2D Texture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        void OnDestroy()
        {
            if (panelTexture) Destroy(panelTexture);
            if (buttonTexture) Destroy(buttonTexture);
            if (buttonHoverTexture) Destroy(buttonHoverTexture);
        }
    }
}
