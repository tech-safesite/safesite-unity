using System.Collections;
using UnityEngine;
using SafeSite.Core.Machinery;

public class ExcavatorMovement : MonoBehaviour
{
    [SerializeField] private ExcavatorController excavator;
    [SerializeField] private Transform driveRoot;

    [Header("Drive Path")]
    [SerializeField] private Transform driveStartPoint;
    [SerializeField] private Transform driveEndPoint;

    [Header("Drive Settings")]
    [SerializeField] private float driveDuration = 5f;
    [SerializeField]
    private AnimationCurve driveCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [ContextMenu("Test Drive")]
    public void TestDrive()
    {
        StartCoroutine(Drive());
    }

    public IEnumerator Drive()
    {
        driveRoot.SetPositionAndRotation(
            driveStartPoint.position,
            driveStartPoint.rotation);

        excavator.StartDrive();

        float elapsed = 0f;
        Vector3 previousPosition = driveRoot.position;

        while (elapsed < driveDuration)
        {
            elapsed += Time.deltaTime;

            float t = driveCurve.Evaluate(
                Mathf.Clamp01(elapsed / driveDuration));

            driveRoot.position = Vector3.Lerp(
                driveStartPoint.position,
                driveEndPoint.position, t);

            driveRoot.rotation = Quaternion.Slerp(
                driveStartPoint.rotation,
                driveEndPoint.rotation, t);

            float distance = Vector3.Distance(
                previousPosition, driveRoot.position);

            excavator.UpdateWheelRotation(
                distance / Time.deltaTime);

            previousPosition = driveRoot.position;

            yield return null;
        }

        driveRoot.SetPositionAndRotation(
            driveEndPoint.position,
            driveEndPoint.rotation);

        excavator.StartWorking();
    }

    [ContextMenu("Reset Excavator")]
    public void ResetExcavator()
    {
        StopAllCoroutines();

        excavator.ResetExcavator();

        driveRoot.SetPositionAndRotation(
            driveStartPoint.position,
            driveStartPoint.rotation);
    }

    private void OnDrawGizmos()
    {
        if (driveStartPoint == null || driveEndPoint == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(driveStartPoint.position, 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(driveEndPoint.position, 0.5f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            driveStartPoint.position,
            driveEndPoint.position);
    }
}