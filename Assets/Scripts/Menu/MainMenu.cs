using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public Animator anim1;
    public Animator anim2;
    public Animator[] titleAnim;

    public GameObject[] title;
    public GameObject skipButtonObj;

    public AudioSource audioSource1;
    public AudioSource audioSource2;

    public float fadeDuration;
    public float volume;
    public float volumeSecond;

    private float initialVolume;
    private float initialSecondVolume;

    private bool isTransitioning = false;

    public GameObject[] cameras;
    public GameObject[] canvases;

    void Start()
    {
        skipButtonObj.SetActive(false);

        anim1.enabled = false;

        anim2.enabled = false;

        titleAnim[0].enabled = false;
        titleAnim[1].enabled = false;
        titleAnim[2].enabled = false;
        titleAnim[3].enabled = false;
        titleAnim[4].enabled = false;

        title[0].SetActive(false);
        title[1].SetActive(false);
        title[2].SetActive(false);
        title[3].SetActive(false);
        title[4].SetActive(false);

        audioSource1.volume = volume;
        audioSource2.volume = 0f;

        initialVolume = volume;
        initialSecondVolume = volumeSecond;

        cameras[0].SetActive(true);
        canvases[0].SetActive(true);

        cameras[1].SetActive(false);
        canvases[1].SetActive(false);
        StartCoroutine(Transition());
    }

    void Update()
    {
        if(skipButtonObj.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !isTransitioning)
            {
                AllStopCoroutine();
                TurnOffTurnOn();
                isTransitioning = true;
            }
        }

        Invoke("SkipButton", 15f);

        if(audioSource2.volume == volumeSecond)
        {
            StopAllCoroutines();

            titleAnim[0].enabled = true;
            titleAnim[1].enabled = true;
            titleAnim[2].enabled = true;
            titleAnim[3].enabled = true;
            titleAnim[4].enabled = true;

            title[0].SetActive(true);
            title[1].SetActive(true);
            title[2].SetActive(true);
            title[3].SetActive(true);
            title[4].SetActive(true);
        }
    }

    void SkipButton()
    {
        skipButtonObj.SetActive(true);
    }

    void AllStopCoroutine()
    {
        StopCoroutine(Transition());
        StartCoroutine(FadeOutVolume(audioSource1));
    }

    void TurnOffTurnOn()
    {
        cameras[0].SetActive(false);
        canvases[0].SetActive(false);


        cameras[1].SetActive(true);
        canvases[1].SetActive(true);
    }
    IEnumerator Transition()
    {
        anim1.enabled = true;
        yield return new WaitForSeconds(anim1.GetCurrentAnimatorStateInfo(0).length);
        yield return FadeOutVolume(audioSource1);
        TurnOffTurnOn();
    }

    IEnumerator FadeOutVolume(AudioSource audioSource)
    {
        float elapsedTime = 0f;
        float startVolume = audioSource.volume;

        while (elapsedTime < fadeDuration)
        {
            float newVolume = Mathf.Lerp(startVolume, 0f, elapsedTime / fadeDuration);
            audioSource.volume = newVolume;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
        

        StartCoroutine(FadeInVolume(audioSource2));
    }

    IEnumerator FadeInVolume(AudioSource audioSource)
    {
        float elapsedTime = 0f;
        float targetVolume = initialSecondVolume;

        while (elapsedTime < fadeDuration)
        {
            float newVolume = Mathf.Lerp(0f, targetVolume, elapsedTime / fadeDuration);
            audioSource.volume = newVolume;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        audioSource.Play();
        anim1.enabled = false;
        audioSource.volume = targetVolume;
        anim2.enabled = true;
    }
}
