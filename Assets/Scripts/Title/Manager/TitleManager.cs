using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UniRx;

namespace Title
{
    public class TitleManager : MonoBehaviour
    {
        public enum Mode
        {
            NONE,
            PAUSE,
            START,
        }
        public Mode mode { get; private set; }
        private Action<Mode> modeChangeAction;

        private void Start()
        {
            this.mode = Mode.NONE;
            if (modeChangeAction != null) modeChangeAction(mode);
        }

        public void OnSubmit(InputAction.CallbackContext context)
        {
            if (context.phase != InputActionPhase.Started) return;

            if (mode == Mode.NONE)
            {
                GameStart();
            }
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.phase != InputActionPhase.Started) return;

            if (mode == Mode.NONE)
            {
                Pause();
            }
            else if (mode == Mode.PAUSE)
            {
                Back();
            }
        }

        private void ChangeMode(Mode mode)
        {
            if (this.mode == mode) return;

            this.mode = mode;
            if (modeChangeAction != null) modeChangeAction(mode);
        }

        public void Pause()
        {
            if (mode != Mode.NONE) return;
            ChangeMode(Mode.PAUSE);
            AudioManager.I.PlaySE("ボタン");
        }

        public void GameStart()
        {
            Debug.Log("start");

            StartCoroutine(enumerator());
            IEnumerator enumerator()
            {
                ChangeMode(Mode.START);
                AudioManager.I.PlaySE("スタート");

                yield return new WaitForSeconds(1.0f);

                SceneLoader sceneLoader = FindAnyObjectByType<SceneLoader>();
                sceneLoader.LoadMainScene();
            }
        }

        public void Back()
        {
            ChangeMode(Mode.NONE);
            AudioManager.I.PlaySE("キャンセル");
        }

        public void AddModeChangeAction(Action<Mode> action)
        {
            modeChangeAction += action;
        }
    }
}