using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(Time.timeSinceLevelLoad + " Секунд.");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
