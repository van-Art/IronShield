using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using TMPro;

public class AimSystem : MonoBehaviour
{
    [SerializeField] Animator anim;
    PlayerController controller;
    EnemyHealth enemyHealth;

    [Header("Cinemachine")]
    public CinemachineVirtualCamera aimVirtualCamera;
    [Space]

    [Header("Weapon")]
    public GameObject playerAnim;
    public GameObject pistol;
    public GameObject hiddenPistol;
    public ParticleSystem gunShotEffect;
    [Space]

    [Header("Aim")]
    public Transform vfxHitGreen;
    public Transform vfxHitRed;
    public LayerMask aimColliderLayerMask = new LayerMask();
    public float rayRange;
    public float normalSensitivity;
    public float aimSensitivity;
    public bool aimCamera = false;
    [Space]

    [Header("Guns Audio")]
    public AudioClip[] gunReloadSound;
    public AudioClip[] gunShotSound;
    public AudioSource gunSound;

    [Space]

    [Header("Shooting")]
    public int damage;
    public int maxAmmo;
    public int curentAmmo;
    public float reloadTIme = 1;
    public bool isReloading = false;
    public bool canShoot = true;
    public TMP_Text ammoCount;

    public float fireRate;
    private float nextTimeToFire = 0;

    private int layerIndex = 0;
    GameObject particleSystemObject;

    void Start()
    {
        gunSound = GetComponent<AudioSource>();

        controller = GetComponent<PlayerController>();
        pistol = GameObject.FindGameObjectWithTag("Pistol");
        hiddenPistol = GameObject.FindGameObjectWithTag("HiddenPistol");

        pistol.SetActive(false);

        WeaponStats();
        curentAmmo = maxAmmo;
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        playerAnim = GameObject.FindObjectOfType<GameObject>();
        if (playerAnim.layer == LayerMask.NameToLayer("PlayerAnimator"))
        {
            anim = FindObjectOfType<Animator>();
            Debug.Log(anim);
        }
        particleSystemObject = GameObject.FindGameObjectWithTag("Gunshot");        
        AimCamera_Shooting();

        ammoCount.text = " " + curentAmmo;

        if (curentAmmo <= 0)
        {
            curentAmmo = 0;
            canShoot = false;
        }

        if (isReloading)
        {
            return;
        }
    }

    void ShootSoundEffect()
    {
        Transform MechPilotSecondFirst = transform.Find("MechPilot_Male(Clone)");
        if (MechPilotSecondFirst != null)
        {
            GameObject childObject = MechPilotSecondFirst.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunShotSound[0];
            }
        }

        Transform MechPilotSecond = transform.Find("MechPilot_Male_2(Clone)");
        if (MechPilotSecond != null)
        {
            GameObject childObject = MechPilotSecond.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunShotSound[1];
            }
        }

        Transform MechPilotThird = transform.Find("MechPilot_Male_3(Clone)");
        if (MechPilotThird != null)
        {
            GameObject childObject = MechPilotThird.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunShotSound[2];
            }
        }
    }

    void ReloadSoundEffect()
    {
        Transform MechPilotSecondFirst = transform.Find("MechPilot_Male(Clone)");
        if (MechPilotSecondFirst != null)
        {
            GameObject childObject = MechPilotSecondFirst.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunReloadSound[0];
            }
        }

        Transform MechPilotSecond = transform.Find("MechPilot_Male_2(Clone)");
        if (MechPilotSecond != null)
        {
            GameObject childObject = MechPilotSecond.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunReloadSound[1];
            }
        }

        Transform MechPilotThird = transform.Find("MechPilot_Male_3(Clone)");
        if (MechPilotThird != null)
        {
            GameObject childObject = MechPilotThird.gameObject;
            if (childObject != null)
            {
                gunSound.clip = gunReloadSound[1];
            }
        }
    }

    IEnumerator ReloadWeapon()
    {
        isReloading = true;

        ReloadSoundEffect();

        gunSound.Play();
        anim.SetTrigger("Reload");

        yield return new WaitForSeconds(reloadTIme);
        curentAmmo = maxAmmo;
        isReloading = false;
        gunSound.Stop();
        canShoot = true;
    }

    void WeaponStats()
    {
        Transform MechPilotSecondFirst = transform.Find("MechPilot_Male(Clone)");
        if (MechPilotSecondFirst != null)
        {
            GameObject childObject = MechPilotSecondFirst.gameObject;
            if (childObject != null)
            {
                fireRate = 2f;
                maxAmmo = 15;
                damage = 10;
            }
        }

        Transform MechPilotSecond = transform.Find("MechPilot_Male_2(Clone)");
        if (MechPilotSecond != null)
        {
            GameObject childObject = MechPilotSecond.gameObject;
            if (childObject != null)
            {
                fireRate = 5;
                maxAmmo = 36;
                damage = 30;
            }
        }

        Transform MechPilotThird = transform.Find("MechPilot_Male_3(Clone)");
        if (MechPilotThird != null)
        {
            GameObject childObject = MechPilotThird.gameObject;
            if (childObject != null)
            {
                fireRate = 1;
                maxAmmo = 24;
                damage = 35;
            }
        }
    }
    void AimCamera_Shooting()
    {
        Vector3 mouseWorldPosition = Vector3.zero;

        Vector2 screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2);
        Ray ray = Camera.main.ScreenPointToRay(screenCenterPoint);
        Transform hitTransform = null;

        if (Physics.Raycast(ray, out RaycastHit hit, rayRange, aimColliderLayerMask))
        {
            mouseWorldPosition = hit.point;
            hitTransform = hit.transform;

            enemyHealth = hit.transform.GetComponent<EnemyHealth>();
        }
        if (Input.GetButton("Fire2"))
        {
            aimCamera = true;

            aimVirtualCamera.gameObject.SetActive(true);
            controller.SetSensitivity(aimSensitivity);
            controller.SetRotateOnMove(false);
            layerIndex = 1;
            anim.SetLayerWeight(1, Mathf.Lerp(anim.GetLayerWeight(1), layerIndex, Time.deltaTime * 10f));

            pistol.SetActive(true);
            hiddenPistol.SetActive(false);

            Vector3 worldAimTarget = mouseWorldPosition;
            worldAimTarget.y = transform.position.y;
            Vector3 aimDirection = (worldAimTarget - transform.position).normalized;

            transform.forward = Vector3.Lerp(transform.forward, aimDirection, Time.deltaTime * 20);
        }
        else
        {
            aimCamera = false;

            aimVirtualCamera.gameObject.SetActive(false);
            controller.SetSensitivity(normalSensitivity);
            controller.SetRotateOnMove(true);
            layerIndex = 0;
            anim.SetLayerWeight(1, Mathf.Lerp(anim.GetLayerWeight(1), layerIndex, Time.deltaTime * 10f));

            if (pistol != null)
            {
                pistol.SetActive(false);
            }
            hiddenPistol.SetActive(true);
        }

        if (aimCamera)
        {
            if (curentAmmo <= 0 || curentAmmo < maxAmmo)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    StartCoroutine(ReloadWeapon());
                    return;
                }
            }

            if (layerIndex == 1)
            {
                if(canShoot)
                {
                    if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
                    {
                        ShootSoundEffect();
                        gunSound.Play();

                        curentAmmo--;
                        if (particleSystemObject != null)
                        {
                            gunShotEffect = particleSystemObject.GetComponent<ParticleSystem>();
                        }
                        if (gunShotEffect != null)
                        {
                            gunShotEffect.Play();
                        }

                        nextTimeToFire = Time.time + 1 / fireRate;
                        anim.SetTrigger("isShooting");
                        if (hitTransform != null)
                        {
                            if (enemyHealth != null)
                            {
                                Instantiate(vfxHitGreen, hit.point, Quaternion.identity);
                                enemyHealth.Damage(damage);
                                
                            }
                            else
                            {
                                Instantiate(vfxHitRed, hit.point, Quaternion.identity);
                            }
                        }
                    }
                }

            }
        }
    }
}
