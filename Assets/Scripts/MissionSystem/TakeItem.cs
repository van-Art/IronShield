using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TakeItem : MonoBehaviour
{
    public ChangeScene loadScene;
    DontDestroy dontDestroyScript;
    TakeTask takeTask;
    CheckKey checkKey;

    Transform hitTransform;
    RaycastHit hit;

    public AudioSource audioSource;
    public AudioClip clip;

    public LayerMask ColliderLayerMask = new LayerMask();
    public GameObject takeKeyText;
    public GameObject questionEffect;
    public GameObject commScreen;
    public Image controlPanelImg;

    public float rayRange;
    void Start()
    {
        questionEffect.SetActive(false);

        takeTask = GetComponent<TakeTask>();
        checkKey = FindObjectOfType<CheckKey>();
        dontDestroyScript = FindObjectOfType<DontDestroy>();
    }
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        RaycastHit hit;

        if(takeTask != null)
        {
            if (takeTask.isDone && questionEffect.activeSelf)
            {
                if (Physics.Raycast(ray, out hit, rayRange, ColliderLayerMask))
                {
                    if (Input.GetKeyDown(KeyCode.F))
                    {
                        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Key"))
                        {
                            audioSource.clip = clip;
                            audioSource.Play();
                            Destroy(hit.collider.gameObject);
                            checkKey.hasKey = true;
                            controlPanelImg.gameObject.SetActive(true);
                            questionEffect.SetActive(false);
                            takeKeyText.SetActive(false);
                            commScreen.SetActive(true);
                            StartCoroutine(StopAudioCoroutine());
                        }
                    }
                }
            }
        }

        if (questionEffect.activeSelf)
        {
            if (Physics.Raycast(ray, out hit, rayRange, ColliderLayerMask))
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Key"))
                {
                    if (takeKeyText != null)
                        takeKeyText.SetActive(true);
                }
                else
                {
                    if (takeKeyText != null)
                        takeKeyText.SetActive(false);
                }
            }
            else
            {
                if (takeKeyText != null)
                    takeKeyText.SetActive(false);
            }
        }

        if (checkKey.hasKey == true && checkKey.activateMechObj.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                TakeItem takeItem = GetComponent<TakeItem>();
                Destroy(takeItem);
                Destroy(takeTask);

                checkKey.activateMechObj.SetActive(false);
                controlPanelImg.gameObject.SetActive(false);
                checkKey.hasKey = false;
                dontDestroyScript.Dont_Destroy();
                loadScene.LoadScene(loadScene.levelToLoad);
            }
        }
    }

    IEnumerator StopAudioCoroutine()
    {
        yield return new WaitForSeconds(clip.length);
        commScreen.SetActive(false);
    }
}
