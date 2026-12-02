using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class HazardInteractable : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] 
    private Renderer targetRenderer;

    [SerializeField]
    private Material defaultMaterial;

    [SerializeField]
    private Material hoverMaterial;

    [SerializeField]
    private Material confirmedMaterial;

    [SerializeField]
    private Material hintMaterial;

    [Header("Selection Range")]
    [SerializeField]
    private Transform playerHead;

    [SerializeField] 
    private float maxSelectionDistance = 4f;


    [Header("Hint")]
    [SerializeField] 
    private float hintDelay = 10f;

    [Header("Events")]
    public UnityEvent onHazardSelected;
    public UnityEvent onHintShown;

    [SerializeField]
    private GameObject correctVisual;


    private bool isHovered;
    private bool completed;
    private bool hintShown;
    private Coroutine hintRoutine;

    public bool IsCompleted => completed;

    private void OnEnable()
    {
        StartHintTimer();
    }

    private void OnDisable()
    {
        StopHintTimer();
    }

    private void Start()
    {
        SetMaterial(defaultMaterial);
    }

    private void StartHintTimer()
    {
        StopHintTimer();

        hintRoutine = StartCoroutine(HintTimer());
    }

    private void StopHintTimer()
    {
        if (hintRoutine != null)
        {
            StopCoroutine(hintRoutine);
            hintRoutine = null;
        }
    }

    private IEnumerator HintTimer()
    {
        yield return new WaitForSeconds(hintDelay);

        if (completed)
            yield break;

        hintShown = true;

        if (!isHovered)
            SetMaterial(hintMaterial);

        onHintShown.Invoke();
    }

    private bool IsWithinSelectionRange()
    {
        if (playerHead == null)
            return true;

        float distance = Vector3.Distance(
            playerHead.position,
            transform.position
        );

        return distance <= maxSelectionDistance;
    }

    public void HoverEnter()
    {
        if (completed || !IsWithinSelectionRange())
            return;

        isHovered = true;
        SetMaterial(hoverMaterial);
    }

    public void HoverExit()
    {
        if (completed)
            return;

        if (hintShown)
        {
            if (hintMaterial != null)
                SetMaterial(hintMaterial);
            else
                SetMaterial(hoverMaterial);

            return;
        }

        isHovered = false;
        SetMaterial(defaultMaterial);
    }

    public void SelectHazard()
    {
        if (completed || !IsWithinSelectionRange())
            return;

        completed = true;

        StopHintTimer();

        SetMaterial(confirmedMaterial);

        onHazardSelected.Invoke();
    }

    public void ResetHazard()
    {
        StopHintTimer();

        correctVisual.SetActive(false);

        completed = false;
        hintShown = false;

        SetMaterial(defaultMaterial);

        if (gameObject.activeInHierarchy)
            StartHintTimer();
    }

    private void SetMaterial(Material material)
    {
        if (targetRenderer == null || material == null)
            return;

        targetRenderer.material = material;
    }
}