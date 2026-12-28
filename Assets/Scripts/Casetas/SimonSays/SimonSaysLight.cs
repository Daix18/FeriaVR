using UnityEngine;

public class SimonSaysLight : MonoBehaviour
{
    Material material;

    public Color lightColor;

    AudioSource sound;

    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material;
        sound = GetComponent<AudioSource>();
    }

    public async Awaitable TurnOn(float duration, bool playSound = true)
    {
        material.SetColor("_EmissionColor", lightColor);
        if (playSound)
            sound.Play();
        await Awaitable.WaitForSecondsAsync(duration);
        material.SetColor("_EmissionColor", Color.black);
    }
}
