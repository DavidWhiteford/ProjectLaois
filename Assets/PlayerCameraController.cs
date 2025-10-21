using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class PlayerCameraController : MonoBehaviour
    {
        public float aimSpeed = 50.0f;
        public float aimReturnSpeed = 80.0f;
        public float mouseMoveDistance = 1.0f;
        public float followSpeed = 5.0f;
        public float maxDistanceFromPlayer = 2f;
        private Vector3? mouseMoveTarget = null;

        private bool inMouseFollowMode = false;
        public float mouseFollowThreshold = 0.1f;

        Camera cam;

        void Start()
        {
            cam = GetComponent<Camera>();
            SetCurrentEquippedWeapon(GlobalHelpers.WeaponCategories.SingleProjectileWithHighRateOfFire);
        }

        void Update()
        {
            bool blockFollow = Input.GetKey(KeyCode.I);
            bool rightMouseDown = Input.GetMouseButtonDown(1);
            bool rightMouseHeld = Input.GetMouseButton(1);

            if (rightMouseDown)
            {
                mouseMoveTarget = GetMouseTarget();
                inMouseFollowMode = false;
            }

            if (rightMouseHeld && mouseMoveTarget.HasValue && !inMouseFollowMode)
            {
                transform.position = Vector3.MoveTowards(transform.position, mouseMoveTarget.Value, Time.deltaTime * aimSpeed);

                float distance = Vector3.Distance(transform.position, mouseMoveTarget.Value);
                if (distance < mouseFollowThreshold)
                {
                    inMouseFollowMode = true;
                }
            }
            else if (inMouseFollowMode)
            {
                float dist = Vector3.Distance(GameReferences.GameReferencesInstance.Player.transform.position, transform.position);
                Vector3 liveTarget = GetClampedMouseTarget();

                if (liveTarget.x != 0 && liveTarget.y != 0)
                {
                    transform.position = Vector3.Lerp(transform.position, liveTarget, Time.deltaTime * aimSpeed);
                }

                if (Input.GetMouseButtonUp(1))
                {
                    inMouseFollowMode = false;
                }
            }
            else if (!rightMouseDown && !rightMouseHeld)
            {
                inMouseFollowMode = false;
                mouseMoveTarget = null;
                float dist = Vector2.Distance(transform.position, GameReferences.GameReferencesInstance.Player.transform.position);
                if (dist > 0.1f)
                {
                    Vector3 playerPos = new Vector3(GameReferences.GameReferencesInstance.Player.transform.position.x, 
                        GameReferences.GameReferencesInstance.Player.transform.position.y, -10);

                    transform.position = Vector3.MoveTowards(transform.position, playerPos, 
                        Time.deltaTime * aimReturnSpeed);
                }
                else if (!blockFollow && GameReferences.GameReferencesInstance.Player.transform != null && dist < 0.1f)
                {
                    FollowPlayer();
                }
            }

        }

        void FollowPlayer()
        {
            Vector3 targetPos = new Vector3(GameReferences.GameReferencesInstance.Player.transform.position.x, 
                GameReferences.GameReferencesInstance.Player.transform.position.y, -10);
            transform.position = new Vector3(GameReferences.GameReferencesInstance.Player.transform.transform.position.x, 
                GameReferences.GameReferencesInstance.Player.transform.transform.position.y, -10);
        }

        Vector3 GetClampedMouseTarget()
        {
            // Get mouse position in world
            Vector3 mouseScreenPos = Input.mousePosition;
            mouseScreenPos.z = 10f; // camera-to-world distance

            Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0f;

            // Clamp relative to player
            Vector3 offsetFromPlayer = mouseWorldPos - GameReferences.GameReferencesInstance.Player.transform.position;

            // Limit how far the camera can move from the player
            float maxX = maxDistanceFromPlayer; // max x distance
            float maxY = maxDistanceFromPlayer / 2; // max y distance

            offsetFromPlayer.x = Mathf.Clamp(offsetFromPlayer.x, -maxX, maxX);
            offsetFromPlayer.y = Mathf.Clamp(offsetFromPlayer.y, -maxY, maxY);

            // Final clamped target position
            Vector3 clampedTarget = GameReferences.GameReferencesInstance.Player.transform.position + offsetFromPlayer;

            return new Vector3(clampedTarget.x, clampedTarget.y, -10f);
        }

        Vector3 GetMouseTarget()
        {
            // Get mouse position in world
            Vector3 mouseScreenPos = Input.mousePosition;
            mouseScreenPos.z = 10f; // camera-to-world distance

            Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0f;

            // Clamp to max distance from player
            Vector3 player2DPos = new Vector3(GameReferences.GameReferencesInstance.Player.transform.position.x, 
                GameReferences.GameReferencesInstance.Player.transform.position.y, 0f);

            return new Vector3(mouseWorldPos.x, mouseWorldPos.y, -10f);
        }


        public void SetCurrentEquippedWeapon(GlobalHelpers.WeaponCategories weaponCat)
        {
            switch (weaponCat)
            {
                case GlobalHelpers.WeaponCategories.None:
                    maxDistanceFromPlayer = 0f;
                    break;
                case GlobalHelpers.WeaponCategories.ScatterProjectile:
                    maxDistanceFromPlayer = 4f;
                    break;
                case GlobalHelpers.WeaponCategories.SingleGrenadeProjectile:
                    maxDistanceFromPlayer = 6f;
                    break;
                case GlobalHelpers.WeaponCategories.SingleProjectileWithHighRateOfFire:
                    maxDistanceFromPlayer = 8f;
                    break;
                case GlobalHelpers.WeaponCategories.SingleProjectileWithLowRateOfFire:
                    maxDistanceFromPlayer = 2f;
                    break;
                case GlobalHelpers.WeaponCategories.SingleProjectileWithMediumRateOfFire:
                    maxDistanceFromPlayer = 6f;
                    break;
                case GlobalHelpers.WeaponCategories.SingleRocketProjectile:
                    maxDistanceFromPlayer = 8f;
                    break;
            }
        }

    }
}

