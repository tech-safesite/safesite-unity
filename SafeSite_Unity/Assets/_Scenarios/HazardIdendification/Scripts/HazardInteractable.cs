using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SafeSite.Scenarios.IdentifyingHazards
{
    public class HazardInteractable : MonoBehaviour
    {
        [Header("Object Information")]
        [SerializeField] private bool isHazard;
        [SerializeField] private bool isPracticeObject;

        [Header("Visuals")]
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Material defaultMaterial;
        [SerializeField] private Material hoverMaterial;
        [SerializeField] private Material confirmedMaterial;

        [SerializeField] private GameObject correctVisual;

        [Header("Selection Range")]
        [SerializeField] private Transform playerHead;
        [SerializeField] private float maxSelectionDistance = 20f;

        [Header("Events")]
        public UnityEvent onHazardSelected;
        public UnityEvent onHazardUnselected;

        [Header("Results Information")]
        [SerializeField] private string hazardName;
        [SerializeField] private Sprite hazardImage;
        [SerializeField] private string resultsVoiceoverID;

        private bool interactionEnabled = true;

        private bool isHovered;
        [SerializeField] private bool isFlagged;

        public bool IsFlagged => isFlagged;
        public bool IsHazard => isHazard;
        public bool IsPracticeObject => isPracticeObject;
        public string HazardName => hazardName;
        public Sprite HazardImage => hazardImage;

        public string ResultVoiceoverId => resultsVoiceoverID;

        private void Start()
        {
            ResetHazard();
        }

        private bool IsWithinSelectionRange()
        {
            if (playerHead == null)
            {
                return true;
            }

            return Vector3.Distance(playerHead.position, transform.position) <= maxSelectionDistance;
        }

        public void HoverEnter()
        {
            if (!interactionEnabled)
                return;

            if (!IsWithinSelectionRange())
                return;

            isHovered = true;

            UpdateVisuals();
        }

        public void HoverExit()
        {
            isHovered = false;

            UpdateVisuals();
        }

        public void SelectHazard()
        {
            if (!interactionEnabled)
                return;

            if (!IsWithinSelectionRange())
                return;

            isFlagged = !isFlagged;

            UpdateVisuals();

            if (isFlagged)
                onHazardSelected.Invoke();
            else
                onHazardUnselected.Invoke();
        }

        public void ResetHazard()
        {
            isFlagged = false;
            isHovered = false;

            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (correctVisual != null)
                correctVisual.SetActive(isFlagged);

            if (isFlagged)
                SetMaterial(confirmedMaterial);
            else if (isHovered)
                SetMaterial(hoverMaterial);
            else
                SetMaterial(defaultMaterial);
        }

        private void SetMaterial(Material material)
        {
            if (targetRenderer == null || material == null)
                return;

            targetRenderer.sharedMaterial = material;
        }

        public void SetInteractionEnabled(bool enabled)
        {
            interactionEnabled = enabled;

            if (!enabled)
            {
                isHovered = false;
                UpdateVisuals();
            }
        }
    }


}