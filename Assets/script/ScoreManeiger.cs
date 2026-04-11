using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManeiger : MonoBehaviour
{
    public GameManeiger gameManager;
    public static ScoreManeiger Instance;
    public TextMeshProUGUI scoreText;
    

    int score = 0;


    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        scoreText.text = score.ToString() + "POINTS";

    }

    private void Update()
    {
        if (scoreText)
        {
            scoreText.text = gameManager.score.ToString() + " points";
        }

    }

    public void AddPoint()
    {
        score++;
        scoreText.text = score.ToString() + "POINTS";
    }

}
