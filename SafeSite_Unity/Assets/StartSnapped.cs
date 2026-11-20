using Oculus.Interaction;
using UnityEngine;

public class StartSnapped : MonoBehaviour
{
    [SerializeField] private SnapInteractor snapInteractor;
    [SerializeField] private SnapInteractable startSocket;

    private void OnEnable()
    {
        ConnectTimeOut();

        Debug.Log("StartSnapped from " + snapInteractor.name + " running Awake ()");

    }

    public void SnapNow()
    {
        snapInteractor.InjectOptionalTimeOutInteractable(startSocket);
        snapInteractor.InjectOptionaTimeOut(0.01f);

        Debug.Log("Snap Now Called  from " + snapInteractor.name + " running SnapNow ()");
    }

    public void DisconnectTimeOut()
    {
        snapInteractor.InjectOptionalTimeOutInteractable(null);
        snapInteractor.GetComponentInParent<Rigidbody>().angularVelocity = Vector3.zero;
        snapInteractor.GetComponentInParent<Rigidbody>().linearVelocity = Vector3.zero;
    }
    public void ConnectTimeOut()
    {
        snapInteractor.InjectOptionalTimeOutInteractable(startSocket);
        snapInteractor.InjectOptionaTimeOut(0.01f);
    }
}