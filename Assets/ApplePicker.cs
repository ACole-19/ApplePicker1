using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class ApplePicker : MonoBehaviour {
    [Header("Inscribed")]

    public GameObject basketPrefab;
    public int numBaskets = 4;
    public float basketBottomY = -8f;
    public float basketSpacingY = 1f;
    public List<GameObject> basketList;
    public RoundCounter roundCounter;
    public void StartGame()
    {
        SceneManager.LoadScene("StartScreen");
    }
void Start() {
        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; ++i) {
            GameObject tBasketGO = Instantiate<GameObject>(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (basketSpacingY * i);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }
    }

    public void AppleMissed() {
        GameObject[] appleArray = GameObject.FindGameObjectsWithTag("Apple");
        foreach (GameObject tempGO in appleArray) {
            Destroy (tempGO);
        }

        int basketIndex = basketList.Count - 1;
        GameObject basketGO = basketList[basketIndex];
        basketList.RemoveAt(basketIndex);
        Destroy(basketGO);

        if (roundCounter != null)
        {
            roundCounter.NextRound();
        }

        if (basketList.Count == 0) {
            SceneManager.LoadScene("GameOverScene");
        }
    }

}
