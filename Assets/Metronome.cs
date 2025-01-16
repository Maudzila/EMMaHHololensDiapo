using System.Collections;
using UnityEngine;

public class Metronome : MonoBehaviour
{
    public AudioClip metronomeSound; // Le son du métronome
    public float bpm = 100f;         // Battements par minute
    private AudioSource audioSource; // Source audio pour jouer le son

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = metronomeSound;
        StartCoroutine(PlayMetronome());
    }

    private IEnumerator PlayMetronome()
    {
        float interval = 60f / bpm; // Intervalle entre les battements en secondes
        while (true)
        {
            audioSource.Play();
            yield return new WaitForSeconds(interval);
        }
    }
}


