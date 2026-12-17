using UnityEngine;
using UnityEngine.SceneManagement;

public class TheaterUI : MonoBehaviour
{
    public void OnMapClick()
    {
        SceneManager.LoadScene("MainScene");
    }
}
