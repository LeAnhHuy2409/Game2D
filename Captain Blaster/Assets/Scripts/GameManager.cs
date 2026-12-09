using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Text gameOverText;
    public Text scoreText;
    float score = 0;
    AudioSource music;

    public void Start()
    {
        music = GetComponent<AudioSource>();
    }

    public void AddScore() {
        score++;
        scoreText.text = score.ToString();
    }
    public void GameOver() {
        music.Stop();
        gameOverText.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    public void PlayAgain()
    {
        music.Play();
        score = 0;
        scoreText.text = score.ToString();
        gameOverText.gameObject.SetActive(false);
        Time.timeScale = 1;
    }
}
