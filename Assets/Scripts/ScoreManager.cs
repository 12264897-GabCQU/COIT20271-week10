using UnityEngine;
using TMPro;

public class ScoreManager: MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private float scoreTickInterval = 0.1f;
    [SerializeField] private int scorePerTick = 1;

    private int score = 0;
    private float scoreTimer = 0f;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            scoreTimer += Time.deltaTime;

            while (scoreTimer >= scoreTickInterval)
            {
                score += scorePerTick;
                scoreTimer -= scoreTickInterval;
                scoreText.text = $"Score: {score}";
            }
        }
        else
        {
            scoreTimer = 0f;
        }
    }
}