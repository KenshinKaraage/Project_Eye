using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SystemManager : MonoBehaviour
{
    public static SystemManager I;
    [SerializeField] private float defaultMouseSensitivity;
    public float MouseSensitivity { get; set; }

    private void Awake()
    {
        if (I != null)
        {
            Destroy(this.gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(this.gameObject);
        MouseSensitivity = defaultMouseSensitivity;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void ChangeMouseSensitivity(float x)
    {
        MouseSensitivity = x;
        PlayerRotation playerRotation = FindAnyObjectByType<PlayerRotation>();
        if (playerRotation != null)
        {
            playerRotation.ChangeSensitivity(x);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerRotation playerRotation = FindAnyObjectByType<PlayerRotation>();
        if (playerRotation != null)
        {
            playerRotation.ChangeSensitivity(MouseSensitivity);
        }
    }
}
