using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreCounter : MonoBehaviour {
    [Header("Dynamic")]

    public int score = 0;
    public TMP_Text uiText;
    private TMP_Text scoreText;
    void Start() {
        scoreText = GetComponent<TMP_Text>();

        if (uiText == null) {
            Debug.LogError("uiText is not assigned");
        }
    }

    void Update() {
        if (uiText == null) return;
        scoreText.text = score.ToString("#,0");
    }
}
