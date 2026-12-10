using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

namespace SafeSite.Scenarios.IdentifyingHazards
{
    public class HazardResultsUI : MonoBehaviour
    {
        [Header("Results Text")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text incorrectFlagsText;

        [Header("Hazard Cards")]
        [SerializeField] private HazardResultCard[] hazardCards;

        [Header("Panels")]
        [SerializeField] private GameObject overallResultsPanel;
        [SerializeField] private GameObject individualResultsPanel;

        [Header("Panels")]
        [SerializeField] private TMP_Text hazardNumberText;
        [SerializeField] private TMP_Text hazardNameText;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Image hazardImage;
        [SerializeField] private Image resultIcon;

        [SerializeField] private Sprite[] resultIconSprites; 



        public void ShowResults(HazardInteractable[] selectableObjects, int hazardsFound, int totalHazards, int inCorrectFlags)
        {
            Debug.Log($"ShowResults called: {hazardsFound}/{totalHazards}");

            scoreText.text = $"You found {hazardsFound} out of {totalHazards}";

            incorrectFlagsText.text = $"You flagged {inCorrectFlags} things that weren't hazards";

            int cardIndex = 0;

            foreach (HazardResultCard card in hazardCards)
            {
                card.gameObject.SetActive(false);
            }

            foreach (HazardInteractable hazardInteractable in selectableObjects)
            {
                if (!hazardInteractable.IsHazard || hazardInteractable.IsPracticeObject)
                    continue;

                if(cardIndex >= hazardCards.Length)
                {
                    break;
                }

                hazardCards[cardIndex].gameObject.SetActive(true);

                Debug.Log($"BEFORE: {cardIndex}");

                hazardCards[cardIndex].SetResult(hazardInteractable.HazardName, hazardInteractable.HazardImage, hazardInteractable.IsFlagged);

                Debug.Log($"AFTER: {cardIndex}");

                cardIndex++;
            }

        }

        public void ShowOverallResults()
        {
            individualResultsPanel.SetActive(false);
            overallResultsPanel.SetActive(true);
        }

        public void ShowIndividualHazard (HazardInteractable hazard, int hazardNumber, int totalHazards)
        {
            overallResultsPanel.SetActive(false);
            individualResultsPanel.SetActive(true);

            hazardNumberText.text = $"HAZARD {hazardNumber} / {totalHazards}";

            hazardNameText.text = hazard.HazardName;

            hazardImage.sprite = hazard.HazardImage;

            resultText.text = hazard.IsFlagged ? "You got this right. " : "You missed this.";

            resultIcon.sprite = hazard.IsFlagged ? resultIconSprites[0] : resultIconSprites[1];
        }
    }
}