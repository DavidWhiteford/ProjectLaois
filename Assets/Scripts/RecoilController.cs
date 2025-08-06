using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class RecoilController : MonoBehaviour
    {
        GlobalHelpers.WeaponCategories weaponCat;
        [SerializeField] float autoRecoilAmount = 0.1f;
        [SerializeField] float semiAutoRecoilAmount = 0.05f;
        [SerializeField] float shotgunRecoilAmount = 0.15f;
        Transform fireTransform;

        private Vector3 originalPos;
        public Quaternion originalRoatation; 
        private float recoilSpeed = 5.0f;

        public float recoilAmount = 5f; // Max recoil angle in degrees
        public float recoilRecoverySpeed = 5f; // Speed of returning to original aim
        public float recoilX = 0f;
        public float recoilY = 0f;
        public float fireRate = 0.1f; // Automatic fire rate

        [SerializeField] private float cameraRecoilAmountX = 2f; // How much the camera moves up
        [SerializeField] private float cameraRecoilAmountY = 1f; // How much the camera moves sideways
        [SerializeField] private float cameraRecoilRecoverySpeed = 3f;

        ToolbarManager toolbarManager = null;

        public void SetWeaponType(GlobalHelpers.WeaponCategories weaponCat)
        {
            this.weaponCat = weaponCat;
        }
    
        private void Awake()
        {
            toolbarManager = GameObject.FindGameObjectWithTag("Player").GetComponent<ToolbarManager>();
            // Subscribe to the event
            if (toolbarManager != null)
            {
                toolbarManager.OnSelectedSlotChanged += SetWeaponType;
            }
        }

        private void OnDestroy()
        {
            // Always unsubscribe to prevent memory leaks
            if (toolbarManager != null)
            {
                toolbarManager.OnSelectedSlotChanged -= SetWeaponType;
            }
        }

        // Start is called before the first frame update
        void Start()
        {
            fireTransform = GameObject.FindGameObjectWithTag("ShootPos").transform;
            //weaponType = GlobalHelpers.WeaponType.SingleProjectileWithHighRateOfFire;
        }

        private void SetWeaponType()
        {
            Debug.Log("Inside the Event handler");
            weaponCat = toolbarManager.GetWeaponCategory();
        }

        private void Update()
        {
            // Recoil reset logic: gradually move the gun back to its original position
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalPos, recoilSpeed * Time.deltaTime);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRoatation, recoilSpeed * Time.deltaTime);
            recoilX = Mathf.Lerp(recoilX, 0, cameraRecoilRecoverySpeed * Time.deltaTime);
            recoilY = Mathf.Lerp(recoilY, 0, cameraRecoilRecoverySpeed * Time.deltaTime);
        }

        
        public void ApplyRecoil()
        {
            Vector3 recoilDirection = (transform.position - fireTransform.position).normalized;
            switch (weaponCat)
            {
                case GlobalHelpers.WeaponCategories.ScatterProjectile:
                    ApplyHighRateOfFireRecoil(recoilDirection, shotgunRecoilAmount);
                    break;
                case GlobalHelpers.WeaponCategories.SingleProjectileWithLowRateOfFire:
                    ApplyHighRateOfFireRecoil(recoilDirection, autoRecoilAmount);
                    break;
                case GlobalHelpers.WeaponCategories.SingleProjectileWithHighRateOfFire:
                    ApplyHighRateOfFireRecoil(recoilDirection, semiAutoRecoilAmount);
                    break;

            }
        }

        void ApplyHighRateOfFireRecoil(Vector3 recoilDir, float recoilAmount)
        {
            transform.Translate(-recoilDir * recoilAmount, Space.Self);
        }

        public void InitializeRecoil()
        {
            originalPos = transform.localPosition;
            originalRoatation = transform.localRotation;
        }
    }
    
}
