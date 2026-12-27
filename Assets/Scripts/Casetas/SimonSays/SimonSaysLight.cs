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

    public async Awaitable TurnOn(float duration)
    {
        material.SetColor("_EmissionColor", lightColor);
        await Awaitable.WaitForSecondsAsync(duration);
        material.SetColor("_EmissionColor", Color.black);
    }
}
