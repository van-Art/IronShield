using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeTask : MonoBehaviour
{
    TakeItem itemScript;
    Transform hitTransform;
    RaycastHit hit;

    public AudioSource audioSource;
    public AudioClip clip;

    public LayerMask ColliderLayerMask = new LayerMask();
    public GameObject questionEffect;
    public GameObject activateCompText;
    public GameObject commScreen;

    public float rayRange;

    bool isButton = true;

    public bool isDone;
    void Start()
    {
        itemScript = FindObjectOfType<TakeItem>();
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        RaycastHit hit;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (Physics.Raycast(ray, out hit, rayRange, ColliderLayerMask))
            {
                audioSource.clip = clip;

                questionEffect.SetActive(false);
                activateCompText.SetActive(false);
                commScreen.SetActive(true);
                audioSource.Play();
                hit.transform.gameObject.layer = 0;
                StartCoroutine(StopAudioCoroutine());

                isButton = false;
                isDone = false;
            }
        }

        if(isButton)
        {
            if (Physics.Raycast(ray, out hit, rayRange, ColliderLayerMask))
            {
                if ((ColliderLayerMask.value & (1 << hit.collider.gameObject.layer)) > 0)
                {
                    if (activateCompText != null)
                        activateCompText.SetActive(true);
                }
                else
                {
                    if (activateCompText != null)
                        activateCompText.SetActive(false);
                }
            }
            else
            {
                if (activateCompText != null)
                    activateCompText.SetActive(false);
            }
        }
    }

    IEnumerator StopAudioCoroutine()
    {
        yield return new WaitForSeconds(clip.length);
        isDone = true;
        commScreen.SetActive(false);
        itemScript.questionEffect.SetActive(true);
    }
}
