using System.Collections;
using UnityEngine;

namespace Laois
{
    public class HeldItemSwing : MonoBehaviour
    {
        public Vector3 startRotationEuler = new Vector3(0, 0, 90);
        public Vector3 endRotationEuler = new Vector3(0, 0, -45);
        public Vector3 startPositionOffset = new Vector3(0, 1, 0);

        public float swingDuration = 0.25f;
        public AnimationCurve swingCurve;
        public bool useStatDrivenCurve = false;

        //public WeaponType weaponType = WeaponType.Greatsword;
        [Range(0f, 1f)] public float attackSpeed = 0.5f; // Used for stat-based curve if enabled

        private Quaternion startRotation;
        private Quaternion endRotation;
        private Vector3 startPosition;
        private Vector3 endPosition;
        private bool swinging = false;
        private bool canDamage = false;

        [SerializeField] bool isAnimatedByAnimator = false;
        Animator animator;
        SpriteRenderer spriteRenderer;

        public void SetAttackSpeed(float t_attackSpeed)
        {
            attackSpeed = Mathf.InverseLerp(1.0f, 10.0f, t_attackSpeed);
        }

        public bool GetCanDamage()
        {
            return canDamage;
        }

        public bool GetSwinging()
        {
            return swinging;
        }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            swingCurve = GenerateSwingCurveFromStats(attackSpeed);
        }

        private AnimationCurve GenerateSwingCurveFromStats(float attackSpeed)
        {
            float t = Mathf.Clamp01(attackSpeed);
            float startTangent = Mathf.Lerp(1f, 5f, t); // Fast start if high attack speed
            float endTangent = Mathf.Lerp(5f, 1f, t);   // Slow end if high attack speed

            return new AnimationCurve(
                new Keyframe(0f, 0f, startTangent, startTangent),
                new Keyframe(1f, 1f, endTangent, endTangent)
            );
        }

        public void StartSwing()
        {
            if (!swinging && !isAnimatedByAnimator)
            {
                StartCoroutine(SwingRoutine());
            }
            if (!swinging && isAnimatedByAnimator)
            {
                if(animator != null)
                {
                    if (spriteRenderer != null)
                    {
                        spriteRenderer.enabled = true;
                    }

                    animator.SetTrigger("Attack");
                    swinging = true;
                }
            }
        }

        private IEnumerator SwingRoutine()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }
            swinging = true;
            canDamage = false;

            Transform swordTrans = transform;

            startRotation = Quaternion.Euler(startRotationEuler);
            endRotation = Quaternion.Euler(endRotationEuler);

            endPosition = swordTrans.localPosition;
            startPosition = endPosition + startPositionOffset;

            float elapsed = 0f;
            while (elapsed < swingDuration)
            {
                if(swordTrans.localRotation.z > -5)
                {
                    canDamage = true; 
                }

                float tNorm = elapsed / swingDuration;
                float curveT = swingCurve.Evaluate(tNorm);

                swordTrans.localRotation = Quaternion.Lerp(startRotation, endRotation, curveT);
                swordTrans.localPosition = Vector3.Lerp(startPosition, endPosition, curveT);

                elapsed += Time.deltaTime;
                yield return null;
            }

            // Final position and rotation
            swordTrans.localRotation = endRotation;
            swordTrans.localPosition = endPosition;
            canDamage = false;
            swinging = false;

            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = false;
            }
        }

        public void AnimatorSwingStart()
        {
            if (isAnimatedByAnimator)
            {
                canDamage = true;
            }
        }

        public void AnimatorSwingStop()
        {
            if (swinging && isAnimatedByAnimator)
            {
                swinging = false;
                canDamage = false;

                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = false;
                }
            }
        }
    }
}
