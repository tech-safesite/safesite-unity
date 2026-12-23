using UnityEngine;
using UnityEngine.Events;

public class PodiumChainController : MonoBehaviour
{
    [SerializeField] private float openAngle = 65f;
    [SerializeField] private float closedAngle = 5f;

    public UnityEvent onChainOpened;
    public UnityEvent onChainClosed;

    public bool IsOpen { get; private set; }

    private Quaternion closedRotation;

    private void Awake()
    {
        closedRotation = transform.localRotation;
    }

    private void Update()
    {

        float angle = Quaternion.Angle(
            closedRotation, transform.localRotation);

        if (IsOpen && angle >= openAngle)
        {
            IsOpen = false;
            onChainClosed.Invoke();
            Debug.Log("Chain Closed");
        }
        else if (!IsOpen && angle <= closedAngle)
        {
            IsOpen = true;
            onChainOpened.Invoke();
            Debug.Log("Chain Opened");
        }
    }
}
    