using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private static TimeManager instance;

    private bool isGamePaused = false;          // only set to true if player pauses game
                                                // by pressing the pause button, not for any other time stops (e.g. playing a cinematic)



    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one TimeManager in the scene.");
        }

        instance = this;
    }

    public static TimeManager GetInstance()
    {
        return instance;
    }

    public bool IsGamePaused()
    {
        return isGamePaused;
    }

    public void SetTimeScale(float timeScale, bool isPaused)
    {
        Time.timeScale = timeScale;

        isGamePaused = isPaused;
    }
}
