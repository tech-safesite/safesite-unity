using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace SafeSite.Scenarios.IdentifyingHazards
{
    public class HazardResultCard : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text hazardNameText;
        [SerializeField] private Image hazardImage;
        [SerializeField] private Image resultsImage;

        [Header("Result Sprite")]
        [SerializeField] private Sprite [] resultsIcons;


        public void SetResult(string hazardName, Sprite hazardPreviewSprite, bool wasFound)
        {
            hazardImage.sprite = hazardPreviewSprite;
            hazardNameText.text = hazardName;
            resultsImage.sprite = wasFound ? resultsIcons[1] : resultsIcons[0];
        }
    }
}