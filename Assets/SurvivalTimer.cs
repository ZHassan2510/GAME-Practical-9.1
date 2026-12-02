using UnityEngine;
using TMPro;
public class SurvivalTimer : MonoBehaviour
{

    public TMP_Text timerText;
    public TMP_Text highScoreText;
    private float highScore = 0f;
    private float ongoingTime = 0f;

    void Start()
    {
        highScore = PlayerPrefs.GetFloat("HighScore",0f);
        UpdateHighScoreUI();
    }

    void Update()
    {
        ongoingTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(ongoingTime / 60f);
        //diveds the ongoing total by 60 to get minutes.


        int seconds = Mathf.FloorToInt(ongoingTime % 60f);
        //uses modulo to get left over seconds after dividing by 60

        timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);

        //does a nicer format for the time.

        if(ongoingTime > highScore)
        {
            highScore = ongoingTime;
            PlayerPrefs.SetFloat("HighScore", highScore);
            UpdateHighScoreUI();
        }

    }

    void UpdateHighScoreUI()
    {
        int minutes = Mathf.FloorToInt(highScore / 60f);
        int seconds = Mathf.FloorToInt(highScore % 60f);
        highScoreText.text = string.Format ( "Best: {0:00}:{1:00}", minutes,seconds);
    }
}
