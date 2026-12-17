using UnityEditor;


namespace SafeSite.Scenarios.IdentifyingHazards

{
    [CustomEditor(typeof(HazardInteractable))]
    [CanEditMultipleObjects]


    public class HazardInteractableEditor : Editor
    {

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty isHazard = serializedObject.FindProperty(nameof(isHazard));

            DrawPropertiesExcluding(serializedObject, "hazardName", "hazardImage", "resultsVoiceoverID");

            if(isHazard.boolValue)
            {
                EditorGUILayout.Space();

                EditorGUILayout.PropertyField(serializedObject.FindProperty("hazardName"));

                EditorGUILayout.PropertyField(serializedObject.FindProperty("hazardImage"));

                EditorGUILayout.PropertyField(serializedObject.FindProperty("resultsVoiceoverID"));
            }

            serializedObject.ApplyModifiedProperties();
        }

    }
}