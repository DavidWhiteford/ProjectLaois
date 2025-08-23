using System.Collections;
using System.Collections.Generic;
using Microsoft.Cci;
using UnityEngine;

namespace Laois
{
    public class EnemySimpleAnimationController : MonoBehaviour
    {
        public float stretchAmount = 1.3f;
        public float squishAmount = 0.7f;
        public float stretchDuration = 0.1f;
        public float squishDuration = 0.1f;
        public float recoverDuration = 0.2f;

        private Vector3 originalScale;
        private bool isAnimating;

        public bool isLeft = false;
        bool inCave = false;

        private Rigidbody2D rigidbody2D;

        public bool GetIsLeft()
        {
            return isLeft;
        }

        public bool GetInCave()
        {
            return inCave;
        }

        void Start()
        {
            originalScale = transform.localScale;
            rigidbody2D = GetComponent<Rigidbody2D>();
        }

        public void OnJump()
        {
            if (!isAnimating)
            {
                StartCoroutine(AnimateSquashAndStretch(
                    new Vector3(originalScale.x * 0.8f, originalScale.y * stretchAmount, originalScale.z),
                    stretchDuration
                ));

                FlipSprite();
            }
        }

        public void OnLand()
        {
            if (!isAnimating)
            {
                StartCoroutine(AnimateSquashAndStretch(
                    new Vector3(originalScale.x * 1.2f, originalScale.y * squishAmount, originalScale.z),
                    squishDuration
                ));

                FlipSprite();
            }
        }

        private IEnumerator AnimateSquashAndStretch(Vector3 targetScale, float deformDuration)
        {
            isAnimating = true;
            float elapsed = 0;

            // Deform (squish or stretch)
            while (elapsed < deformDuration)
            {
                transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / deformDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localScale = targetScale;

            // Recover back to normal
            elapsed = 0;
            while (elapsed < recoverDuration)
            {
                transform.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / recoverDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localScale = originalScale;
            isAnimating = false;
        }

        public void FlipSprite()
        {
            float flipThreshold = 0.1f;

            if (rigidbody2D.velocity.x > flipThreshold && isLeft)
            {
                Flip();
            }
            else if (rigidbody2D.velocity.x < -flipThreshold && !isLeft)
            {
                Flip();
            }
        }

        void Flip()
        {
            isLeft = !isLeft;

            Vector3 currentPlayerRotation = transform.eulerAngles;
            currentPlayerRotation.y += 180.0f;
            transform.eulerAngles = currentPlayerRotation;
        }
    }
}
