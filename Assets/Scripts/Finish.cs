using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class Finish : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Finish UI var")]
    public GameObject finishUI;
    public GameObject playerUI;
    public GameObject playerCar;
    public GameObject playerCanvas;
    [Header("Win/Lose Status")]
    public Text status;

    private void Start()
    {
        StartCoroutine(waitforthefinishUI());
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            StartCoroutine(finishZoneTimer());
            status.text = "You Win";
            status.color = Color.black;
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
        else if (other.gameObject.tag == "OpponentCar")
        {
            StartCoroutine(finishZoneTimer());
            status.text = "You Lose";
            status.color = Color.red;
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
    IEnumerator waitforthefinishUI()
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(25f);
        gameObject.GetComponent<BoxCollider>().enabled = true;
    }
    IEnumerator finishZoneTimer()
    {
        finishUI.SetActive(true);
        playerUI.SetActive(false);
        playerCar.SetActive(false);
        playerCanvas.SetActive(false);

        yield return new WaitForSeconds(5f);
        Time.timeScale = 0f;
    }
}
