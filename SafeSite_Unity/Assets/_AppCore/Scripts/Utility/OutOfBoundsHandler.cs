using UnityEngine;
using System.Collections;
using SafeSite.Core.XR;

namespace SafeSite.Core.Scenarios
{
    public class OutOfBoundsHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Collider playerCollider;
        [SerializeField] private Transform recoveryPoint;

        [Header("Settings")]
        [SerializeField] private float fadeDuration = 0.5f;
        [SerializeField] private bool monitoringEnabled = true;

        private bool recovering;

        private void OnTriggerExit(Collider other)
        {
            if (!monitoringEnabled || recovering)
                return;

            if (other != playerCollider)
            {
                return;
            }
            StartCoroutine(RecoverPlayer());
        }

        private IEnumerator RecoverPlayer()
        {
            recovering = true;

            yield return SafesitePlayerPositioner.Instance.TeleportWithFade(recoveryPoint, fadeDuration);

            recovering = false;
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

                // Transparent green volume
                Gizmos.color = new Color(0f, 1f, 0f, 0.08f);
                Gizmos.DrawCube(box.center, box.size);

                // Boundary outline
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(box.center, box.size);

                Gizmos.matrix = previousMatrix;
            }

            // Recovery position and direction
            if (recoveryPoint != null)
            {
                Gizmos.color = Color.cyan;

                Gizmos.DrawWireSphere(recoveryPoint.position, 0.25f);

                Gizmos.DrawRay(
                    recoveryPoint.position,
                    recoveryPoint.forward * 1.5f);
            }
        }
    }
}