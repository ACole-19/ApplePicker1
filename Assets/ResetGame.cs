using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetGame : MonoBehaviour
{
    public void OnResetButton()
    {
        Debug.Log("Button clicked!");
        SceneManager.LoadScene(1);
    }

}
