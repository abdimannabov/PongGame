using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public BallController ball;
    public TMP_Text leftScoreText;
    public TMP_Text rightScoreText;

    [Header("Win Condition")]
    public int winScore = 7;

    private int leftScore = 0;
    private int rightScore = 0;
    private bool gameOver = false;

    private void Start()
    {
        UpdateUI();
    }

    public void ScoreLeft()
    {
        if (gameOver) return;

        leftScore++;
        UpdateUI();
        CheckWin();
        ball.ResetBall();
    }

    public void ScoreRight()
    {
        if (gameOver) return;

        rightScore++;
        UpdateUI();
        CheckWin();
        ball.ResetBall();
    }

    private void CheckWin()
    {
        if (leftScore >= winScore || rightScore >= winScore)
        {
            gameOver = true;
            // Stop the ball completely
            CancelInvoke();
            ball.CancelInvoke();
        }
    }

    private void UpdateUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    private void Update()
    {
        // Restart
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            leftScore = 0;
            rightScore = 0;
            gameOver = false;
            UpdateUI();
            ball.ResetBall();
        }
    }
}
