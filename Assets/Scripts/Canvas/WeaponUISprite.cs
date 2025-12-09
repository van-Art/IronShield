using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUISprite : MonoBehaviour
{
    public Image currenWeapon;

    public Sprite[] weaponIcons;
    void Start()
    {

    }
    void Update()
    {
        Pilot_Change();
    }

    void Pilot_Change()
    {
        GameObject MechPilotSecondFirst = GameObject.Find("MechPilot_Male(Clone)");
        if (MechPilotSecondFirst != null)
        {
            currenWeapon.sprite = weaponIcons[0];
        }

        GameObject MechPilotSecond = GameObject.Find("MechPilot_Male_2(Clone)");
        if (MechPilotSecond != null)
        {
            currenWeapon.sprite = weaponIcons[1];
        }

        GameObject MechPilotThird = GameObject.Find("MechPilot_Male_3(Clone)");
        if (MechPilotThird != null)
        {
            currenWeapon.sprite = weaponIcons[2];
        }
    }
}
