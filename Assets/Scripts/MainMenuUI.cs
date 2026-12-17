using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
  
    public void OnCameraClick()
    {
        SceneManager.LoadScene("CameraScene");
    }

    public void OnOptionClick()
    {
        print("Now you can change options");
        return;
    }

    public void OnTheaterClick()
    {
        SceneManager.LoadScene("TheaterScene");
    }
}
