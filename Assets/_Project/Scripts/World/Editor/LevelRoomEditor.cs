#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace SubjectZero.World
{
    [CustomEditor(typeof(LevelRoom))]
    public class LevelRoomEditor : Editor
    {
        private readonly BoxBoundsHandle _handle = new BoxBoundsHandle();
        private bool _editing;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            bool editing = GUILayout.Toggle(_editing, "Edit Area", "Button");
            if (editing == _editing) return;

            _editing = editing;
            Tools.hidden = editing; // hide the move gizmo while resizing
            SceneView.RepaintAll();
        }

        private void OnDisable() => Tools.hidden = false;

        private void OnSceneGUI()
        {
            if (!_editing) return;

            var room = (LevelRoom)target;
            Vector3 origin = room.transform.position;
            _handle.center = origin + room.areaCenter;
            _handle.size = room.areaSize;

            EditorGUI.BeginChangeCheck();
            _handle.DrawHandle();
            if (!EditorGUI.EndChangeCheck()) return;

            Undo.RecordObject(room, "Edit Room Area");
            room.areaCenter = _handle.center - origin;
            room.areaSize = _handle.size;
        }
    }
}
#endif