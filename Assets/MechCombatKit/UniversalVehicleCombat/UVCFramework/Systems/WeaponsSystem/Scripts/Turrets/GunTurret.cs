using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VSX.UniversalVehicleCombat
{
    /// <summary>
    /// Controls a gun turret with fire control parameters.
    /// </summary>
    public class GunTurret : Turret
    {
        [Header("Gun Turret")]

        [Tooltip("The minimum time between firing bursts.")]
        [SerializeField]
        protected float minFiringInterval = 0.5f;

        [Tooltip("The maximum time between firing bursts.")]
        [SerializeField]
        protected float maxFiringInterval = 2;

        [Tooltip("The minimum length of the firing burst.")]
        [SerializeField]
        protected float minFiringPeriod = 1;

        [Tooltip("The maximum length of the firing burst.")]
        [SerializeField]
        protected float maxFiringPeriod = 2;

        [Tooltip("The maximum angle to target where the turret will fire.")]
        [SerializeField]
        protected float minFiringAngle = 5;

        [Tooltip("The minimum time that the turret spends in passive mode between engagements (not tracking or firing at the target).")]
        [SerializeField]
        protected float minStandbyPeriod = 2;

        [Tooltip("The maximumtime that the turret spends in passive mode between engagements (not tracking or firing at the target).")]
        [SerializeField]
        protected float maxStandbyPeriod = 2;

        protected float firingStateStartTime;
        protected bool firing = false;
        protected float nextFiringStatePeriod;

        protected enum FiringStage
        {
            None,
            Acquiring,
            Firing,
            Standby
        }
        protected FiringStage firingStage;
        protected float nextStageTime;
        protected float stageStartTime;


        protected override void Reset()
        {
            base.Reset();

            // Get gimbal controller
            weapon = GetComponentInChildren<Weapon>();
            if (weapon == null)
            {
                weapon = gameObject.AddComponent<GunWeapon>();
            }
        }


        protected override void TurretControlUpdate()
        {
            base.TurretControlUpdate();

            
            // If no target, return to idle
            if (target == null)
            {
                if (firing) StopFiring();

                // Return the turret to center
                if (noTargetReturnToCenter) gimbalController.ResetGimbal(false);
            }
            else
            {
                // Track the target
                TrackTarget();

                // Fire
                UpdateFiring();
            }
            

            UpdateFiring();
            
        }
       

        protected virtual void SetFiringStage(FiringStage stage)
        {
            if (firingStage == stage) return;

            stageStartTime = Time.time;

            switch (stage)
            {
                case FiringStage.None:

                    weapon.Triggerable.StopTriggering();
                    break;

                case FiringStage.Acquiring:

                    StopFiring();
                    break;

                case FiringStage.Firing:

                    nextStageTime = Random.Range(minFiringPeriod, maxFiringPeriod);
                    StartFiring();
                    break;

                case FiringStage.Standby:

                    nextStageTime = Random.Range(minStandbyPeriod, maxStandbyPeriod);
                    StopFiring();
                    break;

            }

            firingStage = stage;
        }


        protected virtual void UpdateFiring()
        {
            switch (firingStage)
            {
                case FiringStage.None:

                    if (target != null) SetFiringStage(FiringStage.Acquiring);

                    break;

                case FiringStage.Acquiring:

                    if (target == null)
                    {
                        SetFiringStage(FiringStage.None);
                    }
                    else
                    {
                        TrackTarget();

                        if (firingAngle < minFiringAngle) SetFiringStage(FiringStage.Firing);
                    }
                    
                    break;

                case FiringStage.Firing:

                    if (Time.time - stageStartTime > nextStageTime) 
                    {
                        SetFiringStage(FiringStage.Standby);
                    }
                    
                    break;

                case FiringStage.Standby:

                    if (target == null)
                    {
                        SetFiringStage(FiringStage.None);
                    }
                    else
                    {
                        if (Time.time - stageStartTime > nextStageTime)
                        {
                            SetFiringStage(FiringStage.Acquiring);
                        }
                    }

                    break;
            }
        }


        // Start firing the turret
        protected virtual void StartFiring()
        {
            firing = true;
            nextFiringStatePeriod = Random.Range(minFiringPeriod, maxFiringPeriod);
            firingStateStartTime = Time.time;
            weapon.Triggerable.StartTriggering();
        }


        // Stop firing the turret
        protected virtual void StopFiring()
        {
            firing = false;
            nextFiringStatePeriod = Random.Range(minFiringInterval, maxFiringInterval);
            firingStateStartTime = Time.time;
            weapon.Triggerable.StopTriggering();
        }
    }
}

