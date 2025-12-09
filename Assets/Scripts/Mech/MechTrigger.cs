using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MechTrigger : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clip;

    public GameObject commScreen;

    public bool hasBeenCalled = false;

    CheckKey checkKey;
    TakeTask takeTask;

    private void Start()
    {
        checkKey = FindObjectOfType<CheckKey>();
        takeTask = FindObjectOfType<TakeTask>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(checkKey.hasKey == true)
            {
                checkKey.KeyStatus();
            }

            if (checkKey.hasKey == false)
            {
                checkKey.KeyStatus();
            }

            if(!hasBeenCalled)
            {
                if(takeTask.isDone == true)
                {
                    PlayOnce();
                }
            }
        }
    }

    void PlayOnce()
    {
        commScreen.SetActive(true);
        audioSource.clip = clip;
        audioSource.PlayOneShot(clip);
        hasBeenCalled = true;
        StartCoroutine(StopAudioCoroutine());
    }

    IEnumerator StopAudioCoroutine()
    {
        yield return new WaitForSeconds(clip.length);
        commScreen.SetActive(false);
    }

    private void OnTriggerExit(Collider other)
    {
        checkKey.keyStatusObj.SetActive(false);
        checkKey.activateMechObj.SetActive(false);
    }
}
