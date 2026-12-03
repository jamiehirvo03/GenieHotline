using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private static EventManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue Manager in the scene");
        }

        instance = this;
    }

    public static EventManager GetInstance()
    {
        return instance;
    }

    public event Action onStartDay;
    public void StartDay()
    {
        if (onStartDay != null)
        {
            onStartDay();
        }
    }

    public event Action onEnterDialogueMode;
    public void EnterDialogueMode()
    {
        if (onEnterDialogueMode != null)
        {
            onEnterDialogueMode();
        }
    }

    public event Action onExitDialogueMode;
    public void ExitDialogueMode()
    {
        if (onExitDialogueMode != null)
        {
            onExitDialogueMode();
        }
    }

    public event Action onEnterDrawingMode;
    public void EnterDrawingMode()
    {
        if (onEnterDrawingMode != null)
        {
            onEnterDrawingMode();
        }
    }

    public event Action onExitDrawingMode;
    public void ExitDrawingMode()
    {
        if (onExitDrawingMode != null)
        {
            onExitDrawingMode();
        }
    }

    public event Action onStartDrawing;
    public void StartDrawing()
    {
        if (onStartDrawing != null)
        {
            onStartDrawing();
        }
    }

    public event Action onStopDrawing;
    public void StopDrawing()
    {
        if (onStopDrawing  != null)
        {
            onStopDrawing();
        }
    }
}
