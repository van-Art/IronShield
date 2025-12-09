using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    AudioSource audioSource;
    public AudioClip clip;

    public GameObject commScreen;

    bool isPlay;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isPlay = true;
        if (isPlay)
        {
            Invoke("PlayNPC", 2f);
        }
    }

    void PlayNPC()
    {
        commScreen.SetActive(true);
        audioSource.clip = clip;
        audioSource.Play();
        StartCoroutine(StopAudioCoroutine());
    }

    IEnumerator StopAudioCoroutine()
    {
        yield return new WaitForSeconds(clip.length);
        isPlay = false;
        commScreen.SetActive(false);
    }
}
