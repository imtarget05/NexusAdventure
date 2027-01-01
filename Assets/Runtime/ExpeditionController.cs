using NexusAdventure.Core;
using System.Linq;
using UnityEngine;

namespace NexusAdventure.Runtime
{
    [RequireComponent(typeof(ExpeditionHud))]
    public sealed class ExpeditionController : MonoBehaviour
    {
        public LevelConfig config;

        ExpeditionState state;
        ExpeditionCourse course;
        Vector3[] checkpoints;
        float verticalSpeed;
        float elapsedSeconds;
        float hazardTime;
        Vector3 touchMovement;
        bool touchJumpRequested;
        bool initialized;

        public ExpeditionPhase Phase { get; private set; }
        public bool IsReady => initialized;
        public bool CanContinue { get; private set; }
        public int Collected => state == null ? 0 : state.Collected;
        public int Goal => state == null ? 0 : state.Goal;
        public int Falls => state == null ? 0 : state.Falls;
        public int Checkpoint => state == null ? 0 : state.Checkpoint;
        public bool GateOpen => state != null && state.GateOpen;
        public float ElapsedSeconds => elapsedSeconds;

        void Start()
        {
            if (!config || !config.Valid)
            {
                Debug.LogError("Adventure level configuration invalid");
                enabled = false;
                return;
            }

            course = ExpeditionCourse.Build(transform);
            checkpoints = course.Checkpoints;
            state = new ExpeditionState(course.Crystals.Count, checkpoints.Length - 1);
            CanContinue = ExpeditionSaveStore.TryLoad(state, out _);
            state = new ExpeditionState(course.Crystals.Count, checkpoints.Length - 1);
            course.Player.transform.position = checkpoints[0];
            course.CameraRig.position = checkpoints[0] + new Vector3(0, 12, -10);
            Phase = ExpeditionPhase.MainMenu;
            initialized = true;
        }

        void Update()
        {
            if (!initialized) return;
            if (KeyboardControls.RestartPressed() && Phase != ExpeditionPhase.MainMenu)
            {
                StartNewExpedition();
                return;
            }
            if (KeyboardControls.PausePressed() && Phase == ExpeditionPhase.Playing)
            {
                PauseExpedition();
                return;
            }
            if (Phase != ExpeditionPhase.Playing)
            {
                touchMovement = Vector3.zero;
                touchJumpRequested = false;
                return;
            }

            elapsedSeconds += Time.deltaTime;
            var movement = KeyboardControls.Movement() + touchMovement;
            if (movement.sqrMagnitude > 1f) movement.Normalize();
            touchMovement = Vector3.zero;

            if (course.Player.isGrounded && verticalSpeed < 0) verticalSpeed = -2;
            if ((KeyboardControls.ActionPressed() || touchJumpRequested) && course.Player.isGrounded)
                verticalSpeed = config.jumpSpeed;
            touchJumpRequested = false;

            verticalSpeed -= config.gravity * Time.deltaTime;
            course.Player.Move((movement * config.moveSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);

            var position = course.Player.transform.position;
            if (position.y < -4)
            {
                Respawn();
                return;
            }

            if ((position - checkpoints[1]).sqrMagnitude < 2.5f && state.ReachCheckpoint(1))
                SaveProgress();

            hazardTime += Time.deltaTime;
            course.Hazard.position = new Vector3(Mathf.Sin(hazardTime * config.hazardSpeed) * 3, .55f, 12);
            if ((position - course.Hazard.position).sqrMagnitude < 1.25f)
            {
                Respawn();
                return;
            }

            for (var index = 0; index < course.Crystals.Count; index++)
            {
                var crystal = course.Crystals[index];
                if (!crystal.gameObject.activeSelf) continue;
                crystal.Rotate(0, 90 * Time.deltaTime, 60 * Time.deltaTime);
                var distance = config.interactDistance * config.interactDistance;
                if ((crystal.position - position).sqrMagnitude < distance && state.Collect(index))
                {
                    crystal.gameObject.SetActive(false);
                    SaveProgress();
                }
            }

            course.Gate.gameObject.SetActive(!state.GateOpen);
            if ((position - new Vector3(0, 1, 19.5f)).sqrMagnitude < 2 && state.Finish())
            {
                Phase = ExpeditionPhase.Complete;
                SaveProgress();
            }
        }

        void LateUpdate()
        {
            if (!initialized) return;
            var focus = course.Player.transform.position;
            course.CameraRig.position = Vector3.Lerp(
                course.CameraRig.position,
                focus + new Vector3(0, 12, -10),
                1 - Mathf.Exp(-8 * Time.deltaTime));
            course.CameraRig.LookAt(focus + Vector3.forward * 2);
        }

        public void StartNewExpedition()
        {
            if (!initialized) return;
            ExpeditionSaveStore.Delete();
            state = new ExpeditionState(course.Crystals.Count, checkpoints.Length - 1);
            elapsedSeconds = 0;
            hazardTime = 0;
            ResetCourse();
            Phase = ExpeditionPhase.Playing;
            CanContinue = false;
            SaveProgress();
        }

        public void ContinueExpedition()
        {
            if (!initialized || !CanContinue) return;
            state = new ExpeditionState(course.Crystals.Count, checkpoints.Length - 1);
            if (!ExpeditionSaveStore.TryLoad(state, out elapsedSeconds))
            {
                CanContinue = false;
                StartNewExpedition();
                return;
            }

            for (var index = 0; index < course.Crystals.Count; index++)
                course.Crystals[index].gameObject.SetActive(!state.GetCollectedIds().Contains(index));
            course.Gate.gameObject.SetActive(!state.GateOpen);
            MoveToCheckpoint();
            Phase = state.Complete ? ExpeditionPhase.Complete : ExpeditionPhase.Playing;
        }

        public void PauseExpedition()
        {
            if (Phase != ExpeditionPhase.Playing) return;
            SaveProgress();
            Phase = ExpeditionPhase.Paused;
        }

        public void ResumeExpedition()
        {
            if (Phase == ExpeditionPhase.Paused) Phase = ExpeditionPhase.Playing;
        }

        public void SaveAndReturnToMenu()
        {
            if (Phase == ExpeditionPhase.Playing || Phase == ExpeditionPhase.Paused || Phase == ExpeditionPhase.Complete)
                SaveProgress();
            Phase = ExpeditionPhase.MainMenu;
            CanContinue = true;
        }

        public void AddTouchMovement(Vector3 direction)
        {
            if (Phase == ExpeditionPhase.Playing) touchMovement += direction;
        }

        public void RequestTouchJump()
        {
            if (Phase == ExpeditionPhase.Playing) touchJumpRequested = true;
        }

        void ResetCourse()
        {
            foreach (var crystal in course.Crystals) crystal.gameObject.SetActive(true);
            course.Gate.gameObject.SetActive(true);
            MoveToCheckpoint();
        }

        void MoveToCheckpoint()
        {
            course.Player.enabled = false;
            course.Player.transform.position = checkpoints[state.Checkpoint];
            course.Player.enabled = true;
            verticalSpeed = 0;
        }

        void Respawn()
        {
            state.Fall();
            MoveToCheckpoint();
            SaveProgress();
        }

        void SaveProgress()
        {
            ExpeditionSaveStore.Save(state, elapsedSeconds);
            CanContinue = true;
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) SaveIfActive();
        }

        void OnApplicationQuit()
        {
            SaveIfActive();
        }

        void SaveIfActive()
        {
            if (initialized &&
                (Phase == ExpeditionPhase.Playing || Phase == ExpeditionPhase.Paused || Phase == ExpeditionPhase.Complete))
                SaveProgress();
        }

        void OnDestroy()
        {
            course?.Dispose();
        }
    }
}
