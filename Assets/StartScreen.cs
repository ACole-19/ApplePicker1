using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreen : MonoBehaviour {
    public void OnPlayButton () {
        Debug.Log("Button clicked!");
        SceneManager.LoadScene(1);
    }
}
