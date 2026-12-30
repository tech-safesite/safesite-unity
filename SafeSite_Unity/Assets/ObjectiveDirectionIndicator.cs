using UnityEngine;

namespace SafeSite.Core.UI
{
    public class ObjectiveDirectionIndicator : MonoBehaviour
    {
        public static ObjectiveDirectionIndicator Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Transform centerEyeAnchor;
        [SerializeField] private Transform objective;
        [SerializeField] private GameObject leftArrow;
        [SerializeField] private GameObject rightArrow;

        [Header("Canvas Follow")]
        [SerializeField] private float rotationSmoothTime = 0.12f;

        private float currentYaw;
        private float yawVelocity;

        [Header("Fading In / Out")]
        [SerializeField] private CanvasGroup leftArrowGroup;
        [SerializeField] private CanvasGroup rightArrowGroup;
        [SerializeField] private float fadeDuration = 0.25f;

        [Header("Settings")]
        [SerializeField] private float viewAngle = 35f;
        [SerializeField] private bool guidanceEnabled = false;

        [SerializeField] private float canvasDistance = 1.5f;
        [SerializeField] private float verticalOffset = -0.15f;

        [Header("Arrow Animation")]
        [SerializeField] private float movementAmount = 15f;
        [SerializeField] private float animationDuration = 1.2f;

        private RectTransform leftArrowRect;
        private RectTransform rightArrowRect;

        private Vector2 leftStartPosition;
        private Vector2 rightStartPosition;


        private void Awake()
        {
            Instance = this;

            leftArrowGroup.alpha = 0f;
            rightArrowGroup.alpha = 0f;

            leftArrowRect = leftArrowGroup.GetComponent<RectTransform>();
            rightArrowRect = rightArrowGroup.GetComponent<RectTransform>();

            leftStartPosition = leftArrowRect.anchoredPosition;
            rightStartPosition = rightArrowRect.anchoredPosition;

            currentYaw = centerEyeAnchor.eulerAngles.y;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
        private void Update()
        {
            if (!guidanceEnabled || objective == null)
            {
                SetArrows(false, false);
                return;
            }

            Vector3 direction = objective.position - centerEyeAnchor.position;direction.y = 0f;Vector3 forward = centerEyeAnchor.forward;forward.y = 0f;

            float angle = Vector3.SignedAngle(forward.normalized,direction.normalized,Vector3.up);

            float threshold = leftArrow.activeSelf || rightArrow.activeSelf? 25f: 40f;

            if (Mathf.Abs(angle) <= threshold)
            {
                SetArrows(false, false);
            }
            else
            {
                SetArrows(angle < 0f, angle > 0f);
            }

            if (Mathf.Abs(angle) <= viewAngle)
            {
                SetArrows(false, false);
            }
            else if (angle < 0f)
            {
                SetArrows(true, false);
            }
            else
            {
                SetArrows(false, true);
            }
        }

        private void LateUpdate()
        {
            currentYaw = Mathf.SmoothDampAngle(
                currentYaw,
                centerEyeAnchor.eulerAngles.y,
                ref yawVelocity,
                rotationSmoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime);

            Quaternion yawRotation = Quaternion.Euler(0f, currentYaw, 0f);

            transform.position = centerEyeAnchor.position+ yawRotation * Vector3.forward * canvasDistance+ Vector3.up * verticalOffset;

            transform.rotation = yawRotation;

            AnimateArrows();
        }

        private void SetArrows(bool left, bool right)
        {
            float fadeSpeed = Time.unscaledDeltaTime /Mathf.Max(0.01f, fadeDuration);

            leftArrowGroup.alpha = Mathf.MoveTowards(leftArrowGroup.alpha,left ? 1f : 0f,fadeSpeed);

            rightArrowGroup.alpha = Mathf.MoveTowards(rightArrowGroup.alpha,right ? 1f : 0f,fadeSpeed);
        }

        public void SetObjective(Transform target)
        {
            objective = target;
            guidanceEnabled = true;
        }

        public void ShowIndicator()
        {
            guidanceEnabled = true;
        }

        public void HideIndicator()
        {
            guidanceEnabled = false;
            SetArrows(false, false);
        }

        public void ClearObjective()
        {
            objective = null;
            HideIndicator();
        }

        private void AnimateArrows()
        {
            float wave = (Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f /Mathf.Max(0.01f, animationDuration)) + 1f) * 0.5f;

            float offset = wave * movementAmount;
            leftArrowRect.anchoredPosition =
                leftStartPosition + Vector2.left * offset;

            rightArrowRect.anchoredPosition =
                rightStartPosition + Vector2.right * offset;
        }
    }

}