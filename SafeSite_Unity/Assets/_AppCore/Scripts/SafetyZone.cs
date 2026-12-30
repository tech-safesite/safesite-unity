using System.Collections;
using UnityEngine;

namespace SafeSite.Core.Machinery
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SafetyZone : MonoBehaviour
    {
        public enum SafetyZoneType
        {
            BlindSpot,
            ExclusionZone,
            SafeZone
        }

        [Header("Zone Configuration")]
        [SerializeField] private SafetyZoneType zoneType;
        [SerializeField] private float innerRadius = 0f;
        [SerializeField] private float outerRadius = 5f;
        [SerializeField] private float height = 0.02f;
        [SerializeField] private int segments = 64;
        [SerializeField] private float arcAngle = 360f;
        [SerializeField] private float startAngle = 0f;

        [Header("Visual")]
        [SerializeField] private bool useCustomMesh;
        [SerializeField] private Mesh customMesh;
        [SerializeField] private Material zoneMaterial;
        [SerializeField] private Color zoneColor = Color.white;
        [SerializeField] private float opacity = 0.3f;
        [SerializeField] private bool visibleOnStart;

        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private MaterialPropertyBlock propertyBlock;
        private Mesh generatedMesh;

        private float currentAlpha;

        private void Awake()
        {
            meshFilter = GetComponent<MeshFilter>();
            meshRenderer = GetComponent<MeshRenderer>();

            propertyBlock = new MaterialPropertyBlock();

            if (zoneMaterial != null)
                meshRenderer.sharedMaterial = zoneMaterial;

            if (useCustomMesh && customMesh != null)
                meshFilter.sharedMesh = customMesh;
            else
                GenerateZoneMesh();

            if (visibleOnStart)
                ShowZone();
            else
                HideZone();
        }

        #region Visibility

        [ContextMenu("Test - Show Zone")]
        public void ShowZone()
        {
            meshRenderer.enabled = true;
            SetAlpha(1f);
        }

        [ContextMenu("Test - Hide Zone")]
        public void HideZone()
        {
            SetAlpha(0f);
            meshRenderer.enabled = false;
        }

        public void SetAlpha(float alpha)
        {
            currentAlpha = Mathf.Clamp01(alpha);

            Color color = zoneColor;
            color.a = opacity * currentAlpha;

            meshRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor("_BaseColor", color);
            meshRenderer.SetPropertyBlock(propertyBlock);
        }

        public IEnumerator FadeIn(float duration)
        {
            meshRenderer.enabled = true;

            yield return FadeRoutine(1f, duration);
        }

        public IEnumerator FadeOut(float duration)
        {
            yield return FadeRoutine(0f, duration);

            meshRenderer.enabled = false;
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration)
        {
            float startAlpha = currentAlpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;

                SetAlpha(Mathf.Lerp(
                    startAlpha,
                    targetAlpha,
                    elapsed / duration));

                yield return null;
            }

            SetAlpha(targetAlpha);
        }

        #endregion

        #region Mesh Generation

        private void GenerateZoneMesh()
        {
            int segmentCount = Mathf.Max(3, segments);

            generatedMesh = new Mesh();
            generatedMesh.name = $"SafetyZone_{zoneType}";

            int vertexCount = (segmentCount + 1) * 2;

            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];
            int[] triangles = new int[segmentCount * 6];

            float angleStep = arcAngle / segmentCount;

            for (int i = 0; i <= segmentCount; i++)
            {
                float angle =
                    (startAngle + i * angleStep) * Mathf.Deg2Rad;

                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);

                vertices[i * 2] = new Vector3(
                    cos * innerRadius,
                    height,
                    sin * innerRadius);

                vertices[i * 2 + 1] = new Vector3(
                    cos * outerRadius,
                    height,
                    sin * outerRadius);

                uvs[i * 2] = new Vector2(
                    (float)i / segmentCount, 0f);

                uvs[i * 2 + 1] = new Vector2(
                    (float)i / segmentCount, 1f);
            }

            for (int i = 0; i < segmentCount; i++)
            {
                int index = i * 6;
                int vertex = i * 2;

                triangles[index] = vertex;
                triangles[index + 1] = vertex + 2;
                triangles[index + 2] = vertex + 1;

                triangles[index + 3] = vertex + 1;
                triangles[index + 4] = vertex + 2;
                triangles[index + 5] = vertex + 3;
            }

            generatedMesh.vertices = vertices;
            generatedMesh.uv = uvs;
            generatedMesh.triangles = triangles;

            generatedMesh.RecalculateNormals();
            generatedMesh.RecalculateBounds();

            meshFilter.sharedMesh = generatedMesh;
        }

        private void OnDestroy()
        {
            if (generatedMesh != null)
                Destroy(generatedMesh);
        }

        #endregion

        #region Gizmos

        private void OnDrawGizmos()
        {
            Gizmos.color = zoneColor;

            int gizmoSegments = 64;

            for (int i = 0; i < gizmoSegments; i++)
            {
                float angleA = startAngle +
                    arcAngle * i / gizmoSegments;

                float angleB = startAngle +
                    arcAngle * (i + 1) / gizmoSegments;

                Gizmos.DrawLine(
                    GetZonePoint(angleA, outerRadius),
                    GetZonePoint(angleB, outerRadius));

                if (innerRadius > 0f)
                {
                    Gizmos.DrawLine(
                        GetZonePoint(angleA, innerRadius),
                        GetZonePoint(angleB, innerRadius));
                }
            }

            if (arcAngle < 360f)
            {
                Gizmos.DrawLine(
                    GetZonePoint(startAngle, innerRadius),
                    GetZonePoint(startAngle, outerRadius));

                Gizmos.DrawLine(
                    GetZonePoint(startAngle + arcAngle, innerRadius),
                    GetZonePoint(startAngle + arcAngle, outerRadius));
            }
        }

        private Vector3 GetZonePoint(float angle, float radius)
        {
            float radians = angle * Mathf.Deg2Rad;

            return transform.TransformPoint(new Vector3(
                Mathf.Cos(radians) * radius,
                height,
                Mathf.Sin(radians) * radius));
        }

        #endregion
    }
}