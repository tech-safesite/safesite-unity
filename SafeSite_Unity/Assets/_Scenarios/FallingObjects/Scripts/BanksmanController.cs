using UnityEngine;

namespace SafeSite.Scenarios.FallingObjects
{

    public class BanksmanController : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        [SerializeField]
        private bool handWaveReceived = false;

        [SerializeField]
        private Animator animator;

        [SerializeField]
        private GameObject highlightObject;

        public void HighlightBanksman(bool highlighted)
        {
            highlightObject.SetActive(highlighted);
        }

        public void TurnTowardPlayerAndWave()
        {
            animator.SetTrigger("BanksmanTurn");
            HighlightBanksman(false);
        }

        public void BanksmanWait()
        {
            animator.SetTrigger("BanksmanWait");
            HighlightBanksman(false);
        }

        public void HandWaveReceived()
        {
            handWaveReceived = true;
        }

        public bool GetHandWave()
        {
            return handWaveReceived;
        }

        public void ReturnToTalking()
        {
            animator.SetTrigger("BackToTalking");
        }
    }



}
