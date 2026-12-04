using TMPro;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayIndicator;

    private void OnEnable()
    {
        TimeManager.GetInstance().SetTimeScale(0, true);

        AudioManager.GetInstance().AudioEvent("Start_Music_Switch", AudioManager.GetInstance().gameObject);
        AudioManager.GetInstance().SetSwitch("MusicTypes", "PauseMenu");

        AudioManager.GetInstance().SetSwitch("AmbienceTypes", "InMenu");

        dayIndicator.text = $"Day {GameManager.GetInstance().currentDay}";

        UIManager.GetInstance().isGamePaused = true;
    }

    private void OnDisable()
    {
        TimeManager.GetInstance().SetTimeScale(1, false);

        AudioManager.GetInstance().SetSwitch("MusicTypes", "Gameplay");
        AudioManager.GetInstance().SetSwitch("AmbienceTypes","Office");




        UIManager.GetInstance().isGamePaused = false;
    }

    // pause menu buttons
    public void ResumeGame()
    {
        // tell UI Manager to hide pause menu UI
        UIManager.GetInstance().TogglePause();
    }
    public void Options()
    {
        // open options panel
    }
    public void QuitToMenu()
    {
        SceneLoader.ChangeScene(SceneLoader.Scene.MainMenu);
    }

    //public void DeclineQuit()
    //{

    //}
    //public void ConfirmQuit()
    //{

    //}
}
