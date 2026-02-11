using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public enum GoalSide { Left, Right }
    public GoalSide side;

    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        if (side == GoalSide.Left)
            gameManager.ScoreRight();
        else
            gameManager.ScoreLeft();
    }
}
