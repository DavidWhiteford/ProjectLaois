using System.Collections;
using System.Collections.Generic;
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

        void Start()
        {
            originalScale = transform.localScale;
        }

        public void OnJump()
        {
            if (!isAnimating)
                StartCoroutine(AnimateSquashAndStretch(
                    new Vector3(originalScale.x * 0.8f, originalScale.y * stretchAmount, originalScale.z),
                    stretchDuration
                ));
        }

        public void OnLand()
        {
            if (!isAnimating)
                StartCoroutine(AnimateSquashAndStretch(
                    new Vector3(originalScale.x * 1.2f, originalScale.y * squishAmount, originalScale.z),
                    squishDuration
                ));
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
    }
}
