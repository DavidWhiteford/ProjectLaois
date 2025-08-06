using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Laois
{
    public class AdsController : MonoBehaviour
    {
        //Camera playerCamera;  // Reference to the player's camera
        //Transform playerTransform; // Reference to the player's transform
        //Player player;
        //public float rotationSpeed = 10f; // Speed of rotation to smooth the aiming

        //public float minRotationAngle = -90f; // Minimum angle (clamp to -90 degrees)
        //public float maxRotationAngle = 90f;  // Maximum angle (clamp to 90 degrees)
        //public bool isAiming = false;

        //private void Start()
        //{
        //    player = GameReferences.Instance.Player.GetComponent<Player>();
        //    playerTransform = GameObject.FindGameObjectWithTag("GunMount").transform;
        //    playerCamera = GameObject.FindGameObjectWithTag("PlayerCam").GetComponent<Camera>();
        //}


        //void Update()
        //{
        //    if (Input.GetMouseButtonDown(1))
        //    {
        //        isAiming = true;
        //    }
        //    else if (Input.GetMouseButtonUp(1))
        //    {
        //        isAiming = false;
        //    }

        //    GunRotationWithClamp();
        //}

        //void GunRotationWithClamp()
        //{
        //    Vector3 mousePosition = Input.mousePosition;
        //    mousePosition.z = 10f;
        //    Vector3 worldMousePosition = playerCamera.ScreenToWorldPoint(mousePosition);
        //    Vector3 directionToMouse = (worldMousePosition - playerTransform.position).normalized;

        //    float angle = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
        //    Vector2 playerFaceDirection = playerTransform.localScale.x > 0? Vector2.right: Vector2.left;
        //    float clampAngle = ClampGunAngle(angle);
        //    transform.rotation = Quaternion.Euler(0,0,angle);

        //    Vector3 adsLocalScale = new Vector3(0.4f,0.4f,0.4f);
        //    if (angle > 90 || angle < -90)
        //    {
        //        adsLocalScale.y = -0.4f;
        //    }
        //    else
        //    {
        //        adsLocalScale.y = +0.4f;
        //    }
        //    transform.localScale = adsLocalScale;
        //}

        //float ClampGunAngle(float inputAngle)
        //{
        //    if (player.GetAbsoluteSingleMovement() == GlobalHelpers.AbsoluteSingleMovement.Right) // Facing Right
        //    {
        //        if (inputAngle >= -60f && inputAngle <= 60f) return inputAngle;
        //        return Mathf.Clamp(inputAngle, -60f, 60f);
        //    }
        //    else if (player.GetAbsoluteSingleMovement() == GlobalHelpers.AbsoluteSingleMovement.Left) // Facing Left
        //    {
        //        if (inputAngle >= 120f || inputAngle <= -120f) return inputAngle;
        //        return Mathf.Clamp(inputAngle, 120f, 180f) == 180f ? -180f : Mathf.Clamp(inputAngle, -180f, -120f);
        //    }
        //    else if (player.GetAbsoluteSingleMovement() == GlobalHelpers.AbsoluteSingleMovement.Up) // Facing Up
        //    {
        //        if (inputAngle >= 60f && inputAngle <= 120f) return inputAngle;
        //        return Mathf.Clamp(inputAngle, 60f, 120f);
        //    }
        //    else // Default to right-facing clamping
        //    {
        //        return Mathf.Clamp(inputAngle, -60f, 60f);
        //    }
        //}
    }
}
