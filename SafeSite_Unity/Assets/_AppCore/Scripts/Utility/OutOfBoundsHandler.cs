using UnityEngine;
using System.Collections;
using SafeSite.Core.XR;
using SafeSite.Core.UI;

namespace SafeSite.Core.Scenarios
{
    public class OutOfBoundsHandler : MonoBehaviour
    {
        public enum RecoveryMode
        {
            FixedRecoveryPoint,
            RecenterToRigParent
        }

        [Header("Recovery Mode")]
        [SerializeField] private RecoveryMode recoveryMode;

        [Header("References")]
        [SerializeField] private Collider playerCollider;
        [SerializeField] private Transform recoveryPoint;

        [Header("Rig Recentering")]
        [SerializeField] private Transform rigParent;
        [SerializeField] private Transform trackingSpace;
        [SerializeField] private Transform centerEyeAnchor;

        [Header("Settings")]
        [SerializeField] private float fadeDuration = 0.5f;
        [SerializeField] private bool monitoringEnabled = true;

        private bool recovering;

        private void OnTriggerExit(Collider other)
        {
            if (!monitoringEnabled || recovering)
                return;

            if (other != playerCollider)
                return;

            StartCoroutine(RecoverPlayer());
        }

        private IEnumerator RecoverPlayer()
        {
            recovering = true;

            switch (recoveryMode)
            {
                case RecoveryMode.FixedRecoveryPoint:

                    yield return SafesitePlayerPositioner.Instance
                        .TeleportWithFade(recoveryPoint, fadeDuration);

                    break;

                case RecoveryMode.RecenterToRigParent:

                    ScreenFadeController.Instance
                        .FadeToBlack(fadeDuration);

                    yield return new WaitForSeconds(
                        fadeDuration + 0.1f);

                    RecenterCamera();

                    yield return null;

                    ScreenFadeController.Instance
                        .FadeOutOfBlack(fadeDuration);

                    yield return new WaitForSeconds(fadeDuration);

                    break;
            }

            recovering = false;
        }

        private void RecenterCamera()
        {
            // Align headset yaw with the rig parent.
            float yawDifference = Mathf.DeltaAngle(
                centerEyeAnchor.eulerAngles.y,
                rigParent.eulerAngles.y);

            trackingSpace.RotateAround(
                centerEyeAnchor.position,
                Vector3.up,
                yawDifference);

            // Recenter horizontally without changing floor height.
            Vector3 offset =
                rigParent.position - centerEyeAnchor.position;

            trackingSpace.position += new Vector3(
                offset.x, 0f, offset.z);
        }

        public void SetRecoveryPoint(Transform target)
        {
            recoveryPoint = target;
        }

        public void EnableMonitoring()
        {
            monitoringEnabled = true;
        }

        public void DisableMonitoring()
        {
            monitoringEnabled = false;
        }

        private void OnDrawGizmos()
        {
            BoxCollider box = GetComponent<BoxCollider>();

            if (box != null)
            {
                Matrix4x4 previousMatrix = Gizmos.matrix;

                Gizmos.matrix = transform.localToWorldMatrix;

                Gizmos.color = new Color(0f, 1f, 0f, 0.08f);
                Gizmos.DrawCube(box.center, box.size);

                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(box.center, box.size);

                Gizmos.matrix = previousMatrix;
            }

            Transform target =
                recoveryMode == RecoveryMode.RecenterToRigParent
                ? rigParent
                : recoveryPoint;

            if (target != null)
            {
                Gizmos.color = Color.cyan;

                Gizmos.DrawWireSphere(target.position, 0.25f);

                Gizmos.DrawRay(
                    target.position,
                    target.forward * 1.5f);
            }
        }
    }
}