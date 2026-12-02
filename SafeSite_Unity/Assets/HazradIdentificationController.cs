using UnityEngine;

public class HazardIdentificationController : MonoBehaviour
{
    [SerializeField] private GameObject[] teleportNodes;

    private int hazardsCompleted = 0;
    private ScenarioState currentState;

    public enum ScenarioState
    {
        Intro,
        Accident,
        CorrectWay,
        Complete
    }

    private void Start()
    {
        SetState(ScenarioState.CorrectWay);
    }

    private void SetState(ScenarioState state)
    {
        currentState = state;

        switch (state)
        {
            case ScenarioState.Intro:
                break;

            case ScenarioState.Accident:
                break;

            case ScenarioState.CorrectWay:
                BeginCorrectWay();
                break;

            case ScenarioState.Complete:
                Debug.Log("All hazards identified");
                break;
        }
    }

    private void BeginCorrectWay()
    {
        hazardsCompleted = 0;

        if (teleportNodes.Length > 0)
            teleportNodes[0].SetActive(true);
    }

    public void HazardSelected()
    {
        Debug.Log("Hazard Selected");

        hazardsCompleted++;

        int nextTeleportIndex = hazardsCompleted;

        if (nextTeleportIndex < teleportNodes.Length)
        {
            teleportNodes[nextTeleportIndex].SetActive(true);
        }
        else
        {
            SetState(ScenarioState.Complete);
        }
    }
}