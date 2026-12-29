using UnityEngine;
using System.Collections;
using SafeSite.Core.UI;
namespace SafeSite.Core.XR
{
    public class SafesitePlayerPositioner : MonoBehaviour
    {
        public static SafesitePlayerPositioner Instance { get; private set; }

        [SerializeField] private Transform playerRig;
        [SerializeField] private Transform centerEyeAnchor;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void MoveToEyePosition(Transform target)
        {
            MatchRotation(target);

            playerRig.position +=
                target.position - centerEyeAnchor.position;
        }

        public void MoveToStandingPosition(Transform target)
        {
            // Restore upright rig rotation.
            playerRig.rotation = Quaternion.identity;

            // Match the player's horizontal viewing direction.
            MatchRotation(target);

            // Compensate for physical headset offset.
            Vector3 offset = target.position - centerEyeAnchor.position;

            playerRig.position += new Vector3( offset.x, 0f, offset.z);

            // Explicitly restore floor height.
            Vector3 position = playerRig.position;
            position.y = target.position.y;
            playerRig.position = position;

            Debug.Log(
    $"Target Y: {target.position.y} | " +
    $"Rig Y: {playerRig.position.y} | " +
    $"Eye Y: {centerEyeAnchor.position.y}");
        }

        public void MoveToEyePose(Transform target)
        {
            Quaternion rotationOffset = target.rotation * Quaternion.Inverse(centerEyeAnchor.rotation);

            playerRig.rotation = rotationOffset * playerRig.rotation;

            playerRig.position += target.position - centerEyeAnchor.position;
        }

        public IEnumerator TeleportWithFade(Transform target, float fadeDuration = 0.5f)
        {
            ScreenFadeController.Instance.FadeToBlack(fadeDuration);

            yield return new WaitForSeconds(fadeDuration + 0.1f);

            MoveToStandingPosition(target);

            yield return null;

            ScreenFadeController.Instance.FadeOutOfBlack(fadeDuration);

            yield return new WaitForSeconds(fadeDuration);
        }

        public IEnumerator MoveToEyePoseRoutine(Transform target)
        {
            Quaternion rotationOffset =
                target.rotation * Quaternion.Inverse(centerEyeAnchor.rotation);

            playerRig.rotation =
                rotationOffset * playerRig.rotation;

            // Allow tracking to update after rotation.
            yield return null;

            // Position the headset after tracking updates.
            playerRig.position += target.position - centerEyeAnchor.position;

            Debug.Log($"Target Y: {target.position.y} | " +
                      $"Eye Y: {centerEyeAnchor.position.y}");
        }

        private void MatchRotation(Transform target)
        {
            float rotationDifference = Mathf.DeltaAngle( centerEyeAnchor.eulerAngles.y, target.eulerAngles.y);

            playerRig.RotateAround( centerEyeAnchor.position, Vector3.up, rotationDifference);
        }

        public void ResetRigRotation()
        {
            playerRig.rotation = Quaternion.identity;
        }
    }


}