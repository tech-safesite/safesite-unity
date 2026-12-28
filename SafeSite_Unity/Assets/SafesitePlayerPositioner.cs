using UnityEngine;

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
            playerRig.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);

            MatchRotation(target);

            Vector3 offset =
                target.position - centerEyeAnchor.position;

            offset.y = target.position.y - playerRig.position.y;

            playerRig.position += offset;
        }

        public void MoveToEyePose(Transform target)
        {
            Quaternion rotationOffset =
                target.rotation *
                Quaternion.Inverse(centerEyeAnchor.rotation);

            playerRig.rotation =
                rotationOffset * playerRig.rotation;

            playerRig.position +=
                target.position - centerEyeAnchor.position;
        }

        private void MatchRotation(Transform target)
        {
            float rotationDifference = Mathf.DeltaAngle(
                centerEyeAnchor.eulerAngles.y,
                target.eulerAngles.y);

            playerRig.RotateAround(
                centerEyeAnchor.position,
                Vector3.up,
                rotationDifference);
        }
    }
}