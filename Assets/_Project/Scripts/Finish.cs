using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{


    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private MonoBehaviour _playerController;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(Time.timeSinceLevelLoad + " Секунд.");
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            _panel.SetActive(true);
            Time.timeScale = 0f;                    
            _playerController.enabled = false;      
            Cursor.lockState = CursorLockMode.None; 
            _text.text = "Время прохождения: " + Time.timeSinceLevelLoad.ToString("0") + " Секунд";

        }
    }

}
