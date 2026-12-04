using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Stationery : MonoBehaviour, IInteractable
{
    private string primaryAction = "Pick Up";
    private string secondaryAction = "";

    [SerializeField] private float deskSurfaceHeight = 5;
    [SerializeField] private float holdHeight;
    [SerializeField] private float defaultHoldHeight;

    [SerializeField] private GameObject tipOrigin;
    [SerializeField] private float tipOffset;

    [SerializeField] private bool inDrawingRange = false;
    public bool isDrawing = false;

    public enum StationeryType
    {
        pencil,
        eraser,
        stamp
    }
    public StationeryType selectedType;

    public string GetPrimaryAction()
    {
        return primaryAction;
    }

    public string GetSecondaryAction()
    {
        return secondaryAction;
    }

    public void PrimaryInteract()
    {
        // HOLDING CONTROLS
        switch (selectedType)
        {
            case StationeryType.pencil or StationeryType.eraser:
                if (GetComponent<IHoldable>().GetHeldStatus())
                {
                    if (!inDrawingRange)
                    {
                        GetComponent<IHoldable>().Release();
                        AudioManager.GetInstance().AudioEvent("Play_Object_PutDown", gameObject);
                    }
                }
                else
                {
                    GetComponent<IHoldable>().Grab();
                    AudioManager.GetInstance().AudioEvent("Play_Object_PickUp", gameObject);
                }
                    break;

            case StationeryType.stamp:
                if (GetComponent<IHoldable>().GetHeldStatus())
                {
                    if (inDrawingRange)
                    {
                        StartCoroutine(StampMotion());
                        AudioManager.GetInstance().AudioEvent("Play_Stamp_Press", gameObject);
                    }
                    else
                    {
                        GetComponent<IHoldable>().Release();
                        AudioManager.GetInstance().AudioEvent("Play_Object_PutDown", gameObject);
                    }
                }
                else
                {
                    GetComponent<IHoldable>().Grab();
                    AudioManager.GetInstance().AudioEvent("Play_Object_PickUp", gameObject);
                }
                break;
        }
    }

    public void SecondaryInteract()
    {
        Debug.Log("no secondary actions for stationery!");
    }

    private void Start()
    {
        defaultHoldHeight = GetComponent<Holdable>().holdHeight;
    }

    private void Update()
    {
        if (inDrawingRange)
        {
            if (!isDrawing)
            {
                //if (InputManager.GetInstance().GetPrimaryInteractHeld())
                //{
                //    StartDrawing();
                //}

                
            }
            // if already drawing
            else
            {
                // if primary interact is no longer held while 'is drawing' is true
                //if (!InputManager.GetInstance().GetPrimaryInteractHeld())
                //{
                //    StopDrawing();
                //}
            }
        }
        else
        {
            if (isDrawing)
            {
                StopDrawing();
            }
        }

        UpdateActionLabels();
    }

    private void UpdateActionLabels()
    {
        switch (selectedType)
        {
            case StationeryType.pencil:
                if (GetComponent<IHoldable>().GetHeldStatus())
                {
                    if (inDrawingRange)
                    {
                        if (primaryAction != "Draw (Hold)") primaryAction = "Draw (Hold)";
                    }
                    else
                    {
                        if (primaryAction != "Put Down") primaryAction = "Put Down";
                    }
                }
                else
                {
                    if (primaryAction != "Pick Up") primaryAction = "Pick Up";
                }
                    break;

            case StationeryType.eraser:
                if (GetComponent<IHoldable>().GetHeldStatus())
                {
                    if (inDrawingRange)
                    {
                        if (primaryAction != "Erase (Hold)") primaryAction = "Erase (Hold)";
                    }
                    else
                    {
                        if (primaryAction != "Put Down") primaryAction = "Put Down";
                    }
                }
                else
                {
                    if (primaryAction != "Pick Up") primaryAction = "Pick Up";
                }
                break;

            case StationeryType.stamp:
                if (GetComponent<IHoldable>().GetHeldStatus())
                {
                    if (inDrawingRange)
                    {
                        if (primaryAction != "Stamp") primaryAction = "Stamp";
                    }
                    else
                    {
                        if (primaryAction != "Put Down") primaryAction = "Put Down";
                    }
                }
                else
                {
                    if (primaryAction != "Pick Up") primaryAction = "Pick Up";
                }
                break;
        }
    }

    public void ToggleInDrawingRange(bool status)
    {
        Debug.Log($"In drawing range: {status}");
        inDrawingRange = status;
        
        if (selectedType != StationeryType.stamp)
        {
            if (status)
            {
                EventManager.GetInstance().onStartDrawing += StartDrawing;
                EventManager.GetInstance().onStopDrawing += StopDrawing;
            }
            else
            {
                EventManager.GetInstance().onStartDrawing -= StartDrawing;
                EventManager.GetInstance().onStopDrawing -= StopDrawing;
            }
        }
    }

    private void StartDrawing()
    {
        if (selectedType == StationeryType.pencil)
        {
            AudioManager.GetInstance().AudioEvent("Start_SFX_Drawing", gameObject);
        }
        else if (selectedType == StationeryType.eraser)
        {
            AudioManager.GetInstance().AudioEvent("Start_SFX_Erasing", gameObject);
        }

            Ray ray = new Ray(tipOrigin.transform.position, tipOrigin.transform.forward);
        Debug.DrawRay(tipOrigin.transform.position, tipOrigin.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, defaultHoldHeight))
        {
            Debug.Log($"Start Drawing at {hit.point}");

            //Debug.Log($"Current Drawing Height: {adjustedPos.y}");

            StartCoroutine(LerpHoldHeight(((hit.point.y - deskSurfaceHeight) + tipOffset), 0.1f, true, false));

            isDrawing = true;
        }
    }

    private void StopDrawing()
    {
        if (selectedType == StationeryType.pencil)
        {
            AudioManager.GetInstance().AudioEvent("Stop_SFX_Drawing", gameObject);
        }
        else if (selectedType == StationeryType.eraser)
        {
            AudioManager.GetInstance().AudioEvent("Stop_SFX_Erasing", gameObject);
        }

        isDrawing = false;

        Debug.Log("Stop Drawing");

        //StartCoroutine(GetComponent<IHoldable>().LerpObjectTransform(adjustedPos, transform.rotation.eulerAngles, 0.1f, false));

        StartCoroutine(LerpHoldHeight((defaultHoldHeight), 0.1f, true, false));

        ToggleInDrawingRange(false);
    }

    private IEnumerator StampMotion()
    {
        float targetHeight;

        Ray ray = new Ray(gameObject.transform.position, tipOrigin.transform.forward);

        if (Physics.Raycast(ray , out RaycastHit hit, defaultHoldHeight))
        {
            targetHeight = hit.point.y - deskSurfaceHeight;
        }
        else
        {
            targetHeight = 0.05f;
        }

        yield return StartCoroutine(LerpHoldHeight((targetHeight), 1f, true, true));

        yield return new WaitForSeconds(0.1f);

        yield return StartCoroutine(LerpHoldHeight(defaultHoldHeight, 1f, true, false));

        yield return new WaitForSeconds(0.1f);

        GetComponent<IHoldable>().SetFollowStatus(true, false);
    }

    private IEnumerator LerpHoldHeight(float targetHeight, float time, bool canFollowDuringLerp, bool lerpHeightOnly)
    {
        Debug.Log($"Lerping to hold height of {targetHeight} in {time} seconds");

        GetComponent<IHoldable>().SetFollowStatus(canFollowDuringLerp, lerpHeightOnly);

        float startHeight = GetComponent<Holdable>().holdHeight;

        float elapsedTime = 0;
        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;

            GetComponent<Holdable>().holdHeight = Mathf.Lerp(startHeight, targetHeight, elapsedTime / time);
        }
        GetComponent<Holdable>().holdHeight = targetHeight;

        yield return null;
    }
}
