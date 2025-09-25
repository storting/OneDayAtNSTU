using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    public AudioClip[] sounds;

    private AudioSource audioSource => GetComponent<AudioSource>();

    public void PlaySound(AudioClip clip, float volume = 1f, float p1 = 0.85f, float p2 = 1.2f)
    {
        audioSource.pitch = Random.Range(p1, p2);
        audioSource.PlayOneShot(clip, volume);
    }
    public void PlaySoundUnder(AudioClip clip,Transform pos, float volume = 1f, float p1 = 0.85f, float p2 = 1.2f)
    {
        audioSource.pitch = Random.Range(p1, p2);
        AudioSource.PlayClipAtPoint(clip, new Vector3(pos.transform.position.x, pos.transform.position.y), volume);
    }
    public void StopSound(AudioClip clip)
    {
        audioSource.Stop();
    }
}
