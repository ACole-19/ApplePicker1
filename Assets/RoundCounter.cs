using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoundCounter : MonoBehaviour
{
    [Header("Dynamic")]

    public int round = 1;
    private TMP_Text uiText;
    void Start()
    {
        uiText = GetComponent<TMP_Text>();
        UpdateRound();
    }

    public void NextRound()
    {
        ++round;
        UpdateRound();
    }

    private void UpdateRound()
    {
        uiText.text = "Round: " + round.ToString("#,0");
    }
}

