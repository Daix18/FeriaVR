using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine;
using TMPro;

public class WireGame : MonoBehaviour
{
    [Header("Lives & Time")]
    [SerializeField] private int numOfLives;
    [SerializeField] private float timeOfPlay;

    [Header("Texts")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text livesText;

    enum State {Waiting, Playing, Finished};

    float timeSinceLastDeath = 0.1f  ;

    State state = State.Waiting;

    void Update()
    {
        if (state == State.Playing)
        {
            timeSinceLastDeath += Time.deltaTime;
            timeOfPlay += Time.deltaTime;
            timeText.SetText("Time: " +  timeOfPlay.ToString("F1"));
            livesText.SetText("Vidas: " + numOfLives);
        }
    }

    public void StartGame()
    {
        if (state == State.Playing)
            return;
        else
        {
            numOfLives = 3;
            timeOfPlay = 0f;
            timeSinceLastDeath = 1f;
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

    public void RegisterTouch()
    {
        if (state != State.Playing)
            return;

        if (timeSinceLastDeath > 1.0f)
        {
            numOfLives--;
            timeSinceLastDeath = 0.0f;
            if (numOfLives <= 0)
            {
                Debug.Log("Fin de la partida");
                FinishGame();
                numOfLives = 0;
            }
        }
    }
}
