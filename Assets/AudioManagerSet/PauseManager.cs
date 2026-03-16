using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UniRx;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [SerializeField] Slider BGMSlider;
    [SerializeField] Slider SESlider;
    [SerializeField] Slider MouseSlider;
    private bool isOpen;

    private void Start()
    {
        BGMSlider.value = AudioManager.I.BGMVolume;
        SESlider.value = AudioManager.I.SEVolume;
        MouseSlider.value = SystemManager.I.MouseSensitivity;

        BGMSlider.OnValueChangedAsObservable()
                 .Subscribe(x => WhenBGMValueChanged(x))
                 .AddTo(this.gameObject);

        SESlider.OnValueChangedAsObservable()
                 .Subscribe(x => WhenSEValueChanged(x))
                 .AddTo(this.gameObject);

        MouseSlider.OnValueChangedAsObservable()
                   .Subscribe(x => WhenMouseSliderChanged(x))
                   .AddTo(this.gameObject);

        PauseWindow pauseWindow = FindAnyObjectByType<PauseWindow>();
        pauseWindow.Hide();
    }

    void WhenBGMValueChanged(float x)
    {
        if (AudioManager.I.BGMVolume == x) return;

        AudioManager.I.BGMVolume = x;
        x /= 5;
        x = Mathf.Clamp(Mathf.Log10(x) * 20f, -80f, 0f);
        AudioManager.I.ChangeBGMValue(x);
    }

    void WhenSEValueChanged(float x)
    {
        if (AudioManager.I.SEVolume == x) return;
        AudioManager.I.SEVolume = x;
        x /= 5;
        x = Mathf.Clamp(Mathf.Log10(x) * 20f, -80f, 0f);
        AudioManager.I.ChangeSEValue(x);
        AudioManager.I.PlaySE("ドア");
    }

    void WhenMouseSliderChanged(float x)
    {
        SystemManager.I.ChangeMouseSensitivity(x);
    }


    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Started) return;

        PlayerInputMapSwitch playerInputMapSwitch = FindAnyObjectByType<PlayerInputMapSwitch>();
        playerInputMapSwitch.SwitchToUI();

        Time.timeScale = 0;
        PauseWindow pauseWindow = FindAnyObjectByType<PauseWindow>();
        pauseWindow.Show();
        isOpen = true;
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Started) return;
        Close();
    }

    public void Close()
    {
        if (!isOpen) return;
        PlayerInputMapSwitch playerInputMapSwitch = FindAnyObjectByType<PlayerInputMapSwitch>();
        playerInputMapSwitch.SwitchToPlayer();

        Time.timeScale = 1;
        PauseWindow pauseWindow = FindAnyObjectByType<PauseWindow>();
        pauseWindow.Hide();
        isOpen = false;
    }
}
