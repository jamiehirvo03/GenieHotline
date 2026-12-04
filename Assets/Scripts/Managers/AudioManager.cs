using UnityEngine;
using AK;
using Unity.VisualScripting;
using JetBrains.Annotations;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogWarning("Found more than one AudioManager in the scene.");

            Destroy(gameObject);
            return;
        }

        instance = this;

        // MAKE SURE TO UNPARENT THE AUDIO MANAGER SO DON'T DESTROY ON LOAD WORKS
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public static AudioManager GetInstance()
    {
        return instance;
    }

    public void AudioEvent(string audioName, GameObject sourceObject)
    {
        AkUnitySoundEngine.PostEvent(audioName, sourceObject);
    }

    public void SetSwitch(string switchName, string switchValue)
    {
        AkUnitySoundEngine.SetSwitch($"{switchName}", $"{switchValue}", gameObject);
    }

    public void StopAllAudio()
    {
        AkUnitySoundEngine.StopAll(gameObject);
    }

    public void UIButtonClick()
    {
        AudioEvent("Play_UI_ButtonClick", gameObject);
    }
}
