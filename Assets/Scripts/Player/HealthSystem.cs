using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    public Animator anim;
    public static HealthSystem instance;

    public float maxHealth;
    public float health;
    public GameObject mechCanvas;
    [SerializeField] private Image healthBar;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        anim = FindObjectOfType<Animator>();
        maxHealth = 100;
        health = maxHealth;
        healthBar.fillAmount = health / maxHealth;
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Mech_Winter_Level")
        {
            if(gameObject.CompareTag("Mech"))
            {
                mechCanvas = GameObject.FindWithTag("MechCanvas");
            }
        }
    }

    public void Healing()
    {
        if (health < 100)
        {
            health += 10;
            healthBar.fillAmount = health / maxHealth;
        }
        if (health >= 100)
        {
            health = 100;
        }
    }
    public void TakeDamage(int damageValue)
    {
        health -= damageValue;
        if(gameObject.CompareTag("Player"))
        {
            anim.SetTrigger("TakeDamage");
            if (health <= 0)
            {
                health = 0;
                anim.SetTrigger("Death");
                GameOver();
            }
        }
        if (gameObject.CompareTag("Mech"))
        {
            if (health <= 0)
            {
                GameOver();
                Destroy(mechCanvas);
            }
        }
        healthBar.fillAmount = health / maxHealth;
    }
    public void GameOver()
    {
        //this.gameObject.layer = 0;
        UIManager.instance.GameOverScreen.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
    }
}
