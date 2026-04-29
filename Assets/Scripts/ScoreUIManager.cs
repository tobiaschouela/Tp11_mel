using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUIManager : MonoBehaviour
{
    public TextMeshProUGUI txtScore;
    public int score = 0;
    public int winScore = 3; // cantidad necesaria para ganar

    void Start()
    {
        txtScore.text = score.ToString();
    }

    public void AddPointAndUpdateScore()
    {
        score++;

        if(score >= winScore)
        {
            txtScore.text = "¡Ganaste!";
        }
        else
        {
            txtScore.text = score.ToString();
        }
    }
}