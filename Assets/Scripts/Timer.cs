using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [Header("Timer")]
    public float countDownTimer = 5f;

    [Header("Things to stop")]
    public PlayerCarController playerCarController;
    public OpponentCar opponentCar1;
    public OpponentCar opponentCar2;
    public OpponentCar opponentCar3;
    public OpponentCar opponentCar4;

    public Text countDownText;

    private bool raceStarted = false;

    void Start()
    {
        StartCoroutine(TimeCount());
    }

    void Update()
    {
        if (!raceStarted)
        {
            // Stop movement before countdown finishes
            playerCarController.accelerationForce = 0f;
            opponentCar1.movingSpeed = 0f;
            opponentCar2.movingSpeed = 0f;
            opponentCar3.movingSpeed = 0f;
            opponentCar4.movingSpeed = 0f;
        }
        else
        {
            // Speeds only activate once countdown ends
            playerCarController.accelerationForce = 300f;
            opponentCar1.movingSpeed = 8f;
            opponentCar2.movingSpeed = 7f;
            opponentCar3.movingSpeed = 5f;
            opponentCar4.movingSpeed = 6f;
        }
    }

    IEnumerator TimeCount()
    {
        while (countDownTimer > 0)
        {
            countDownText.text = ((int)countDownTimer).ToString(); // show as whole number
            yield return new WaitForSeconds(1f);
            countDownTimer--;
        }

        countDownText.text = "GO";
        raceStarted = true; // Allow movement
        yield return new WaitForSeconds(1f);
        countDownText.gameObject.SetActive(false);
    }
}
