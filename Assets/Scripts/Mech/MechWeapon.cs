using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using VSX.UniversalVehicleCombat;

public class MechWeapon : MonoBehaviour
{
    [SerializeField] Animator anim;
    RigidbodyCharacterController rbCharacterController;

    EnemyHealth enemyHealth;
    TankHealth tankHealth;

    public Transform vfxHitGreen;
    public Transform vfxHitRed;
    public LayerMask aimColliderLayerMask = new LayerMask();

    private int layerIndex = 0;

    public int damage;
    public int maxAmmo;
    public int curentAmmo;
    public float reloadTIme = 1;
    public bool isReloading = false;
    public bool canShoot = true;
    public bool aimCamera = false;
    public TMP_Text ammoCount;

    public float rayRange;
    public float fireRate;
    private float nextTimeToFire = 0;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        anim = GetComponent<Animator>();
        rbCharacterController = FindObjectOfType<RigidbodyCharacterController>();

        curentAmmo = maxAmmo;
    }

    void Update()
    {
        MechShooting();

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

        Destroy(GameObject.Find("FX_Fireball_Shooting_01(Clone)"), 1.5f);
    }

    IEnumerator ReloadWeapon()
    {
        isReloading = true;
        Debug.Log("Reloading...");
        //gunSound.clip = gunReloadSound;
        //gunSound.Play();
        
        yield return new WaitForSeconds(reloadTIme);
        curentAmmo = maxAmmo;
        isReloading = false;
        //gunSound.Stop();
        canShoot = true;
    }

    void MechShooting()
    {
        Vector2 screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2);
        Ray ray = Camera.main.ScreenPointToRay(screenCenterPoint);
        Transform hitTransform = null;

        if (Physics.Raycast(ray, out RaycastHit hit, rayRange, aimColliderLayerMask))
        {
            hitTransform = hit.transform;
            enemyHealth = hit.transform.GetComponent<EnemyHealth>();
            tankHealth = hit.transform.GetComponent<TankHealth>();  
        }

        if (Input.GetButton("Fire2"))
        {
            aimCamera = true;
            layerIndex = 1;
            anim.SetLayerWeight(1, Mathf.Lerp(anim.GetLayerWeight(1), layerIndex, Time.deltaTime * 10f));
        }
        else
        {
            aimCamera = false;
            layerIndex = 0;
            anim.SetLayerWeight(1, Mathf.Lerp(anim.GetLayerWeight(1), layerIndex, Time.deltaTime * 10f));
        }
        anim.SetFloat("Speed", rbCharacterController.MovementInputs.magnitude);

        if(aimCamera == true)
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
                if (canShoot)
                {
                    if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
                    {
                        curentAmmo--;
                        nextTimeToFire = Time.time + 1 / fireRate;
                        anim.SetTrigger("isShooting");
                        if (hitTransform != null)
                        {
                            if (enemyHealth != null)
                            {
                                Instantiate(vfxHitGreen, hit.point, Quaternion.identity);
                                enemyHealth.Damage(damage);
                                
                            }
                            else if (tankHealth != null)
                            {
                                Instantiate(vfxHitGreen, hit.point, Quaternion.identity);
                                tankHealth.Damage(damage);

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
