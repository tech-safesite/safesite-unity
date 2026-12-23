using Oculus.Interaction;
using Oculus.Interaction.Locomotion;
using SafeSite.Core.Audio;
using SafeSite.Core.Scenarios;
using SafeSite.Core.UI;
using SafeSite.Core.Voiceover;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class WorkingAtHeightScenarioController : MonoBehaviour
{
    [Header("Voiceover Dataset")]
    [SerializeField]
    private VoiceoverData workingAtHeightVoiceoverData;

    [SerializeField]
    private Transform playerRig;
    [SerializeField]
    private GameObject rigLocomotor;

    [SerializeField]
    private Transform startingTransform;

    [SerializeField]
    private Transform ladderChoiceStartingTransform;

    [SerializeField]
    private Transform podiumStartingTransform;

    [SerializeField]
    private GameObject podiumTeleportNode;

    [SerializeField]
    private Transform rigRoot;

    [Header("Teleportation Nodes")]
    [SerializeField]
    GameObject[] teleportNodes;

    [SerializeField]
    private GameObject []podiumTeleportNodes;

    [Header("Ladders")]

    [SerializeField]
    GameObject[] ladders;

    [SerializeField]
    private GameObject podiumGrabbable;

    [SerializeField]
    private GameObject podiumPlacementPreview;

    [SerializeField]
    RayInteractable[] selectionLaddersRayInteractors;

    [Header("Accident Objects")]
    [SerializeField]
    private GameObject [] nails;

    [SerializeField]
    private GameObject ladderChoicesRoot;

    [SerializeField]
    private Animator accidentLadderAnimator;

    [SerializeField]
    private Rigidbody hammerRB;
    [SerializeField]
    private Grabbable hammerGrabComponent;

    [SerializeField]
    private GameObject slowMotionAudioGroup;
    [SerializeField]
    private GameObject accidentAudioGroup;

    [SerializeField]
    private float slowMotionTimescale = 0.05f;

    [SerializeField]
    private float slowmotionTime = 3f;
    [SerializeField]
    private float postSlowMotionDelayBeforeBlack = 6f;

    // Progress Flags
    private bool ladderTeleportNodeHit = false;
    private bool ladderPickedUp = false;
    private bool ladderPlaced = false;
    private int nailsCompleted = 0;
    private bool choiceRoomReached;
    private bool correctLadderSelected;
    private bool podiumTopReached = false;
    private bool podiumGateClosed = true;
    private bool podiumPickedUp = false;
    private bool podiumPlaced = false;
    private bool podiumExitReached = false;

    private ScenarioState currentState;
    public enum ScenarioState
    {
        Intro,
        LadderSetup,
        WorkingAtHeight,
        Accident,
        CorrectWayStart,
        LadderChoice,
        PodiumWork
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VoiceoverHandler.Instance.SetVoiceOverData(workingAtHeightVoiceoverData);

        SetState(ScenarioState.Intro);

        ResetAllNails();
        SetLadderRayInteractablesActive(false); // Function for scene defaults?
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SetState (ScenarioState state)
    {
        currentState = state;
        switch (state) 
        {
            case ScenarioState.Intro:
                StartCoroutine(BeginIntroSequence());
                break;

            case ScenarioState.LadderSetup:
                StartCoroutine(LadderSetupSequence());
                break;

            case ScenarioState.WorkingAtHeight:
                StartCoroutine(WorkingAtHeightSequence());
                break;

            case ScenarioState.Accident:
                StartCoroutine(BeginAccidentSequence());
                break;
            case ScenarioState.CorrectWayStart:
                StartCoroutine(BeginCorrectWayStart());
                break;
            case ScenarioState.PodiumWork:
                StartCoroutine(BeginPodiumWorkSequence());
                break;
        }
    }

    private IEnumerator BeginIntroSequence()
    {
        ResetPlayerToStart();
        ScreenFadeController.Instance.FadeOutOfBlack(3); // 
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_intro");
        teleportNodes[0].SetActive(true);

        TriggerLadderSetupSequence();
    }

    private IEnumerator LadderSetupSequence()
    {
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_teleport");

        yield return new WaitUntil(() => ladderTeleportNodeHit);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_pick_up_ladder");
        teleportNodes[0].SetActive(true);

        yield return new WaitUntil(() => ladderPickedUp);
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_let_go");

        yield return new WaitUntil(() => ladderPlaced);
        yield return new WaitForSeconds(.5f); // allow ladder to snap
        SwapToScriptedLadder();

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_teleport_up_ladder");

        teleportNodes[0].SetActive(false);
        teleportNodes[1].SetActive(true);
    }

    private IEnumerator WorkingAtHeightSequence()
    {
        teleportNodes[1].SetActive(false); // Temp until climbing decided 

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_take_hammer_out");

        yield return VoiceoverHandler.Instance.PlayAndWait("pick_up_hammer");
        //yield return VoiceoverHandler.Instance.PlayAndWait("ladder_fingers_touch");
        nails[0].SetActive(true);

        yield return new WaitUntil(() => (nailsCompleted == 1));
        nails[1].SetActive(true);

        yield return new WaitUntil(() => (nailsCompleted ==2));
        nails[2].SetActive(true);

        yield return new WaitUntil(() => (nailsCompleted == 3));
        SetState(ScenarioState.Accident);

    }

    private IEnumerator BeginAccidentSequence()
    {
        yield return null;

        // MoveOVRRig As child of Ladder Animation 
        playerRig.transform.transform.parent = ladders[1].transform;
        rigLocomotor.gameObject.SetActive(false);

        Time.timeScale = slowMotionTimescale;
        accidentLadderAnimator.SetTrigger("LadderFall");

        DropHammerForAccident();
        slowMotionAudioGroup.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(slowmotionTime);

        Time.timeScale = 1;

        yield return new WaitForSecondsRealtime(postSlowMotionDelayBeforeBlack);
        ScreenFadeController.Instance.FadeToBlack(0.2f);

        // Impact audio / crash 
        accidentAudioGroup.SetActive(true);

        playerRig.transform.transform.parent = null;
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_accident_shout");


        yield return new  WaitForSeconds(2.5f);
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_broken_back");

        ResetPlayerToLadderChoiceStart();
        ResetHammer();
        rigLocomotor.gameObject.SetActive(true);

        yield return new WaitForSeconds(0.1f);

        ScreenFadeController.Instance.FadeOutOfBlack(1f);

        SetState(ScenarioState.CorrectWayStart);
    }

    private IEnumerator BeginCorrectWayStart ()
    {
        ResetAllNails();
        ladders[0].SetActive(false);
        ladders[1].SetActive(false);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_correct_way_intro");

        teleportNodes[2].SetActive(true);
        teleportNodes[3].SetActive(true);

        yield return new WaitUntil(() => choiceRoomReached);

        SetLadderRayInteractablesActive(true);

        teleportNodes[2].SetActive(false);
        teleportNodes[3].SetActive(false);

        ladderChoicesRoot.SetActive(true);

        yield return new WaitUntil(() => correctLadderSelected);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_correct_choice");
        SetLadderRayInteractablesActive(false);

        SetState(ScenarioState.PodiumWork);
    }

    private IEnumerator BeginPodiumWorkSequence()
    {
        ScreenFadeController.Instance.FadeToBlack(.3f);
        yield return new WaitForSeconds(1);
        ResetPlayerToPodiumStart();
        ScreenFadeController.Instance.FadeOutOfBlack(.3f);
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_teleport_onto_podium");

//        ResetPlayerToPodiumStart();

        ladderChoicesRoot.SetActive(false);

        podiumGrabbable.SetActive(true);
        podiumGrabbable.GetComponent<Grabbable>().enabled = false;

        podiumTeleportNode.SetActive(true);

        ScreenFadeController.Instance.FadeOutOfBlack(.5f);

        // Climb podium
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_teleport_onto_podium");
        podiumTeleportNodes[0].SetActive(true);

        yield return new WaitUntil(() => podiumTopReached);

        podiumTeleportNodes[0].SetActive(false);

       // podiumTeleportNode.SetActive(false);

        // Close gate
        yield return VoiceoverHandler.Instance.PlayAndWait(
            "ladder_close_gate"
        );

        yield return new WaitUntil(() => podiumGateClosed);

        // First two nails
        nails[0].SetActive(true);

        yield return new WaitUntil(() => nailsCompleted >= 1);

        nails[1].SetActive(true);

        yield return new WaitUntil(() => nailsCompleted >= 2);

        // Explain why we're moving podium
        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_reposition_intro" );

        // Show ground teleport + new podium position
        podiumTeleportNodes[1].SetActive(true);
        podiumPlacementPreview.SetActive(true);

        yield return new WaitUntil(() => podiumExitReached);
        podiumGrabbable.GetComponent<Grabbable>().enabled = true ;


        podiumTeleportNodes[1].SetActive(false);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_move_podium");

        yield return new WaitUntil(() => podiumPlaced);

        yield return new WaitForSeconds(.1f);
        podiumPlacementPreview.SetActive(false);
        podiumGrabbable.GetComponent<Grabbable>().enabled = false;


        // Get back onto podium
        podiumTopReached = false;

       // podiumGateClosed = false;

        podiumTeleportNodes[2].SetActive(true);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_teleport_onto_podium");

        yield return new WaitUntil(() => podiumTopReached);

        podiumTeleportNode.SetActive(false);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_close_gate_again");

        yield return new WaitUntil(() => podiumGateClosed);

        nails[3].SetActive(true);

        yield return new WaitUntil(() => nailsCompleted >= 3);

        Debug.Log("Sequence Complete");
        yield return new WaitForSeconds(1);

        StartCoroutine(CompleteScenarioSequence());
    }

    private IEnumerator CompleteScenarioSequence()
    {
        ScreenFadeController.Instance.FadeToBlack(.3f);

        yield return new WaitForSeconds(.5f);

        ResetPlayerToStart();

        yield return null;

        ScreenFadeController.Instance.FadeOutOfBlack(1f);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_correct_complete");
        yield return new WaitForSeconds(.5f);

        yield return VoiceoverHandler.Instance.PlayAndWait("ladder_safety_message");
        yield return new WaitForSeconds(.5f);

        // yield return VoiceoverHandler.Instance.PlayAndWait("ladder_until_it_does");

        BackToMenu();
    }

    [ContextMenu("Test - Return to Main Menu")]
    public void BackToMenu()
    {
        // temp until bootstrap persisant 
        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
        // TrainingScenarioLoader.Instance.UnloadScenario();
    }

    private void SwapToScriptedLadder() // less confusing to just use seperate named GOs?
    {
        ladders[1].transform.SetPositionAndRotation(ladders[0].transform.position, ladders[0].transform.rotation);
        ladders[0].SetActive(false);
        ladders[1].SetActive(true);
    }

    private void DropHammerForAccident()
    {
        hammerGrabComponent.enabled = false;

        FindAnyObjectByType<StartSnapped>().DisconnectTimeOut();
        hammerRB.isKinematic = false;
        hammerRB.useGravity = true;
    }

    private void ResetHammer ()
    {
 //       FindAnyObjectByType<SnapInteractable>().enabled = true; // TEMP

        hammerRB.linearVelocity = Vector3.zero;
        hammerRB.angularVelocity = Vector3.zero;

        hammerRB.useGravity = false;
        hammerRB.isKinematic = true;

        hammerGrabComponent.enabled = true;

        FindAnyObjectByType<StartSnapped>().ConnectTimeOut();
    }

    private void ResetPlayerToStart()
    {
        rigRoot.SetPositionAndRotation(
            startingTransform.position,
            startingTransform.rotation
        );
    }

    private void ResetPlayerToPodiumStart()
    {
        rigRoot.SetPositionAndRotation(
            podiumStartingTransform.position,
            podiumStartingTransform.rotation
        );
    }

    private void ResetPlayerToLadderChoiceStart()
    {
        rigRoot.SetPositionAndRotation(
            ladderChoiceStartingTransform.position,
            ladderChoiceStartingTransform.rotation
        );
    }


    private void ResetAllNails()
    {
        foreach (GameObject nail in nails)
        {
            nail.GetComponent<NailHitController>().ResetNail();
            nail.SetActive(false);
        }

        nailsCompleted = 0;
    }

    public void ChoiceRoomReached()
    {
        choiceRoomReached = true;
    }

    public void SelectWrongLadder()
    {
        VoiceoverHandler.Instance.PlayVoiceOver("ladder_wrong_choice");
        // Play Buzzer Audio
    }

    public void SelectPodiumLadder()
    {
        correctLadderSelected = true;
    }

    private void SetLadderRayInteractablesActive(bool active)
    {
        foreach(RayInteractable rays in selectionLaddersRayInteractors)
        {
            rays.enabled = active;
        }
    }

    // EXTERNAL / PUBLIC  TRIGGERS 

    public void TriggerIntroSequence ()
    {
        SetState(ScenarioState.Intro);
    }

    public void TriggerLadderSetupSequence()
    {
        SetState(ScenarioState.LadderSetup);
    }

    public void TriggerWorkingAtHeightSequence()
    {
        SetState(ScenarioState.WorkingAtHeight);
    }

    public void TriggerAccidentSequence()
    {
        SetState(ScenarioState.Accident);
    }

    public void LadderTeleportNodeReached()
    {
        ladderTeleportNodeHit = true;
    }




    public void LadderPlaced()
    {
        ladderPlaced = true;
    }

    public void LadderPickup()
    {
        ladderPickedUp = true;
    }

    public void NailComplete()
    {
        nailsCompleted++;
    }

    public void PodiumTopReached()
    {
        podiumTopReached = true;
    }

    public void PodiumGateClosed()
    {
        podiumGateClosed = true;
    }

    public void PodiumPickedUp()
    {
        podiumPickedUp = true;
    }

    public void PodiumPlaced()
    {
        podiumPlaced = true;
    }

    public void PodiumExitReached()
    {
        podiumExitReached = true;
    }

}
