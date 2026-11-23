using UnityEngine;

public class SpeedUpZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<FirstPersonController>().ChangeSpeed(1);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<FirstPersonController>().ChangeSpeed(0);
        }
    }
}
