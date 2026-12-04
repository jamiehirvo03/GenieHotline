using UnityEngine;
using AK;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        AudioManager.GetInstance().AudioEvent("Stop_Ambience_Switch", AudioManager.GetInstance().gameObject);

        AudioManager.GetInstance().SetSwitch("MusicTypes", "MainMenu");
        AudioManager.GetInstance().AudioEvent("Start_Music_Switch", AudioManager.GetInstance().gameObject);
    }

    // menu buttons
    public void StartGame()
    {
        SceneLoader.ChangeScene(SceneLoader.Scene.Gameplay);
    }
    public void Options()
    {
        // open options menu

    }

    public void Credits()
    {
        // open credits menu

    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
