using UnityEngine;

public class StationeryDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Stationery"))
        {
            other.gameObject.GetComponent<Stationery>().ToggleInDrawingRange(true);
        }
    }

    // TESTING THE MECHANIC WITHOUT AUTO-STOPPING DRAW AS IT CAN DISRUPT FLOW OF PENCIL/ERASER IF EVEN SLIGHTLY OUTSIDE THE DETECTOR TRIGGER

    // ALTERNATIVE FIX IS MAKING THE SIZE OF THE STATIONERY DETECTOR SLIGHTLY BIGGER THAN THE PAPER TO ALLOW THE PLAYER SOME BUFFER ROOM

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Stationery"))
        {
            if (other.gameObject.name == "ApprovedStamp" | other.gameObject.name == "DeniedStamp")
                other.gameObject.GetComponentInParent<Stationery>().ToggleInDrawingRange(false);
        }
    }
}
