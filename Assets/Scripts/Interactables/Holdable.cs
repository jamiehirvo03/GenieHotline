using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Holdable : MonoBehaviour, IHoldable
{
    // HELD OBJECT MOVEMENT
    [SerializeField] private bool isHeld = false;

    private Vector3 grabOriginPos;
    private Vector3 followPos;
    private Vector3 placementPos;

    public bool isLerping = false;
    public float holdHeight; // height above the surface you're hovering over
    //[SerializeField] private bool isRotatedWhenHeld;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private Vector3 defaultOrientation;
    [SerializeField] private Vector3 heldOrientation;

    [SerializeField] private LayerMask objectFollowingLayers; // layers to be detected for moving the held object
    private Vector3 velocity = Vector3.zero; // has to be zero for smoothdamp as object always starts with no motion
    private float followTime = 0.0001f;
    private bool canFollow = true;
    private bool canFollowHeightOnly = false;

    // PLACEMENT VALIDITY CHECKING
    [SerializeField] private List<Transform> objectBoundaries = new List<Transform>();
    [SerializeField] private GameObject boundariesParent;
    [SerializeField] private LayerMask placementValidityMask;
    private GameObject lowestValidObject;
    private GameObject highestDocument;

    // INVALID PLACEMENT FLASHING
    public GameObject meshObject;
    private Renderer objectRenderer;
    private Color originalColor;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    private bool isFlashingDone = true;

    public bool GetHeldStatus()
    {
        return isHeld;
    }

    public void SetHeldStatus(bool status)
    {
        isHeld = status;
    }

    private void Awake()
    {
        objectRenderer = meshObject.GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        originalColor = objectRenderer.material.color;
    }

    private void Update()
    {
        if (isHeld && canFollow)
        {
            DragObject();
        }
    }

    public void Grab()
    {
        if (isFlashingDone)
        {
            isHeld = true;

            // communicate with the interaction manager so that it stops looking for new things to hover while object is held
            InteractionManager.GetInstance().PickUpItem(gameObject);

            // if stationery item is grabbed, call event that enabled pencil detectors for documents
            if (gameObject.CompareTag("Stationery"))
            {
                EventManager.GetInstance().EnterDrawingMode();
            }
            
            // store position of the object before the grab incase the player tries to place it somewhere they can't (only used for holdclick controls)
            grabOriginPos = transform.position;

            Vector3 heightAdjustedPos = new Vector3(transform.position.x, transform.position.y + holdHeight, transform.position.z);

            // raise object to hold height
            LerpObjectTransform(heightAdjustedPos, heldOrientation, 0.05f, false); // using StartCoroutine(LerpObjectTransform(heightAdjustedPos)); makes the object flicker when picked up

            // rotate object to held orientation
            RotateObject(heldOrientation);

            // rotate boundary points parent gameObject to compensate for tilt of held object
            boundariesParent.transform.localRotation = Quaternion.Euler(-heldOrientation.x, -heldOrientation.y, -heldOrientation.z);
        }
    }

    public IEnumerator LerpObjectTransform(Vector3 targetPosition, Vector3 targetRotation, float transformTime, bool isItemBeingReleased)
    {
        //Debug.Log($"Lerping object to position = {targetPosition}");

        isLerping = true;

        Vector3 startPosition = transform.position;

        float elapsedTime = 0f;

        while (elapsedTime < transformTime)
        {
            elapsedTime += Time.deltaTime;
            float lerpTime = elapsedTime / transformTime;

            transform.position = Vector3.Lerp(startPosition, targetPosition, lerpTime);

            yield return null;
        }
        // everything below this will happen once lerp is complete

        transform.position = targetPosition; // snap position to target to fix weird numbers

        // clear current placementPos as it is no longer needed
        placementPos = Vector3.zero;

        if (isItemBeingReleased)
        {
            // communicate with interaction manager when item released so it can begin searching for hovers again
            InteractionManager.GetInstance().PutDownItem();
        }

        isLerping = false;
    }

    private void RotateObject(Vector3 targetRotation)
    {
        gameObject.transform.rotation = Quaternion.Euler(targetRotation);
    }

    public void Release()
    {
        if (isFlashingDone)
        {
            CheckPlacementValidity();

            //Debug.Log($"PlacementPos is {placementPos}");
            if (placementPos != Vector3.zero)
            {
                if (isLerping)
                {
                    StopAllCoroutines();
                }

                StartCoroutine(LerpObjectTransform(placementPos, defaultOrientation, 0.1f, true));

                RotateObject(defaultOrientation);

                // always disable drawing mode when object is released just in case the released object was stationery
                EventManager.GetInstance().ExitDrawingMode();

                isHeld = false;
            }
        }
        else
        {
            Debug.Log("Blinking not done, try again shortly");
        }
    }

    private void CheckPlacementValidity()
    {
        if (objectBoundaries.Count > 0)
        {
            int validPoints = 0; // number of boundary points that are above a valid location
            int documentPoints = 0; // number of boundary points that are above a document

            foreach (Transform currentBoundary in objectBoundaries)
            {
                // raycast down towards the desk from each boundary point
                if (Physics.Raycast(currentBoundary.position, Vector3.down, out RaycastHit hit, Mathf.Infinity, placementValidityMask))
                {
                    Debug.DrawLine(currentBoundary.position, hit.point, Color.green, 2);

                    // if a ray hits the desk
                    if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Desk"))
                    {
                        validPoints++;

                        if (lowestValidObject != null)
                        {
                            if (hit.collider.transform.position.y < lowestValidObject.transform.position.y)
                            {
                                lowestValidObject = hit.collider.gameObject;
                            }
                        }
                        else
                        {
                            lowestValidObject = hit.collider.gameObject;
                        }
                        
                    }
                    else if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Interactable"))
                    {
                        // if a ray hits a document
                        if (hit.collider.gameObject.CompareTag("Document"))
                        {
                            validPoints++;
                            documentPoints++;

                            if (lowestValidObject != null)
                            {
                                if (hit.collider.transform.position.y < lowestValidObject.transform.position.y)
                                {
                                    lowestValidObject = hit.collider.gameObject;
                                }
                            }
                            else
                            {
                                lowestValidObject = hit.collider.gameObject;
                            }

                            // if this hit document is on a higher y level than the current highest, overwrite it
                            if (highestDocument != null)
                            {
                                if (hit.collider.transform.position.y > highestDocument.transform.position.y)
                                {
                                    highestDocument = hit.collider.gameObject;
                                }
                            }
                            else
                            {
                                highestDocument = hit.collider.gameObject;
                            }                            
                        }

                        //if (hit.collider.gameObject.CompareTag("Stationery") | hit.collider.gameObject.CompareTag("Key") | hit.collider.gameObject.CompareTag("Equipment"))
                        //{
                        //    validPoints++;

                        //    if (lowestValidObject != null)
                        //    {
                        //        if (hit.collider.transform.position.y < lowestValidObject.transform.position.y)
                        //        {
                        //            lowestValidObject = hit.collider.gameObject;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        lowestValidObject = hit.collider.gameObject;
                        //    }  
                        //}
                    }
                }
            }

            // if all of this objects boundary points are above a valid spot
            if (validPoints == objectBoundaries.Count)
            {
                if (lowestValidObject != null)
                {
                    //Debug.Log($"Lowest Valid Object: {lowestValidObject.name} (y = {lowestValidObject.GetComponent<Collider>().ClosestPoint(transform.position).y})");
                }

                if (highestDocument != null)
                {
                    //Debug.Log($"Highest Document: {highestDocument.name} (y = {highestDocument.transform.position.y})");
                }
                
                //Debug.Log("All points are valid, object being placed");

                placementPos = new Vector3(transform.position.x, 5, transform.position.z);

                // if atleast one boundary point's ray hit a document
                if (documentPoints > 0)
                {
                    // raise the y level of this placement
                    placementPos = new Vector3(transform.position.x, highestDocument.transform.position.y + 0.005f, transform.position.z);
                }
            }
            // if placement invalid
            else
            {
                //Debug.Log($"{this.gameObject.name} only has {validPoints}/{objectBoundaries.Count} valid boundary checks, it cannot be placed here");
                
                Flash();
                AudioManager.GetInstance().AudioEvent("Play_Object_InvalidPlacement", AudioManager.GetInstance().gameObject);
            }
        }
        else
        {
            //Debug.Log($"{this.gameObject.name} has no assigned boundaries");
        }
    }

    public void ReturnHeldObject() // KEEP PUBLIC SO IT CAN BE CALLED FROM 'OUT OF BOUNDS' COLLIDERS
    {
        isHeld = false;

        gameObject.transform.position = grabOriginPos;

        Flash();
    }

    private void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(DoFlash());
    }

    private IEnumerator DoFlash()
    {
        objectRenderer.material.color = flashColor;
        
        yield return new WaitForSeconds(flashDuration);

        objectRenderer.material.color = originalColor;
    }

    public void SetFollowStatus(bool status, bool heightOnly)
    {
        canFollow = status;
        canFollowHeightOnly = heightOnly;
    }

    private void DragObject()
    {
        Ray ray = Camera.main.ScreenPointToRay(InputManager.GetInstance().GetMousePos());

        //raycast to a position on the desk to find the location the held object should hover over
        if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, objectFollowingLayers))
        {
            Debug.DrawLine(Camera.main.transform.position, hit.point, Color.green);
            Debug.DrawRay(hit.point, hit.normal * 2f, Color.red);

            followPos = hit.point;

            if (!canFollowHeightOnly)
            {
                Vector3 hoverAdjusted = new Vector3(followPos.x, followPos.y + holdHeight, followPos.z);

                transform.position = Vector3.SmoothDamp(transform.position, hoverAdjusted, ref velocity, followTime);
            }
            else
            {
                Vector3 heightTarget = new Vector3(transform.position.x, followPos.y + holdHeight, transform.position.z);

                transform.position = Vector3.SmoothDamp(transform.position, heightTarget, ref velocity, followTime);
            }
        }
    }
}
