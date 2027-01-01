using UnityEngine;
using TMPro;

public class WireGame : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField] private int numOfLives;
    [SerializeField] private float timeOfPlay;
    [SerializeField] private float shockDuration;

    [Header("Texts")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text livesText;

    public bool isPlaying => state == State.Playing;

    public bool isShocking => timeSinceLastDeath < shockDuration;

    enum State {Waiting, Playing, Finished};

    State state = State.Waiting;

    float timeSinceLastDeath;

    void Update()
    {
        if (state == State.Playing)
        {
            timeSinceLastDeath += Time.deltaTime;
            timeOfPlay += Time.deltaTime;
        }
        timeText.SetText("Time: " +  timeOfPlay.ToString("F1"));
        livesText.SetText("Lifes: " + numOfLives);
    }

    public void StartGame()
    {
        if (state == State.Playing)
            return;
        else
        {
            numOfLives = 3;
            timeOfPlay = 0f;
            timeSinceLastDeath = 0f;
            state = State.Playing;
        }
    }

    public void FinishGame()
    {
        if (state == State.Playing)
        {
            state = State.Finished;
            Debug.Log("Tiempo de Juego: " + timeOfPlay);
            Debug.Log("Numero de vidas: " + numOfLives);
        }
    }

    public void CancelGame()
    {
        state = State.Waiting;
    }

    public bool RegisterTouch()
    {
        if (state != State.Playing)
            return false;

        if (timeSinceLastDeath > 1.0f)
        {
            numOfLives--;
            timeSinceLastDeath = 0f;
            if (numOfLives <= 0)
            {
                numOfLives = 0;
                FinishGame();
            }
            return true;
        }
        return false;
    }
}
