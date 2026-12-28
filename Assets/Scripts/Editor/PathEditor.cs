using Galaxy.Game.Ship;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Path))]
public class PathEditor : Editor
{
    private const float BezierLineWidth = 2f;

    private const string PathObjectName = "Path";

    private const string PathPointNamePrefix = "Path Point ";

    private const string ScenePointLabelPrefix = "Point ";

    private const string PointsPropertyName = "_points";

    private const string TargetPointPropertyName = "_targetPont";

    private const string CreatePathPointUndoName = "Create Path Point";

    private const string ParentPathPointUndoName = "Parent Path Point";

    private const string CreatePathUndoName = "Create Path";

    private const string MovePathPointUndoName = "Move Path Point";

    private const string MovePathControlPointUndoName = "Move Path Control Point";

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Path path = (Path)target;
        EditorGUILayout.Space();
        if (path.PointPrefab == null)
        {
            EditorGUILayout.HelpBox("Сначала назначьте префаб точки в поле Point Prefab.", MessageType.Warning);
        }

        EditorGUI.BeginDisabledGroup(path.PointPrefab == null);
        if (GUILayout.Button("Создать точку маршрута на месте предыдущей"))
        {
            CreatePoint(path);
        }
        EditorGUI.EndDisabledGroup();
    }

    private static void CreatePoint(Path path)
    {
        SerializedObject serializedPath = new SerializedObject(path);
        serializedPath.Update();
        SerializedProperty points = serializedPath.FindProperty(PointsPropertyName);
        
        if (points == null || !points.isArray)
        {
            Debug.LogError("Не удалось найти список точек маршрута.", path);
            return;
        }

        PathPoint previousPoint = points.arraySize > 0
            ? points.GetArrayElementAtIndex(points.arraySize - 1).objectReferenceValue as PathPoint
            : null;
        Vector3 position = previousPoint != null
            ? previousPoint.transform.position
            : path.transform.position;

        PathPoint point = PrefabUtility.InstantiatePrefab(path.PointPrefab, path.transform) as PathPoint;
        
        GameObject pointObject = point.gameObject;
        
        if (pointObject == null)
        {
            Debug.LogError("Не удалось создать точку из назначенного префаба. Убедитесь, что назначен prefab asset.", path);
            return;
        }

        PathPoint newPoint = pointObject.GetComponentInChildren<PathPoint>();
        
        if (newPoint == null)
        {
            Undo.DestroyObjectImmediate(pointObject);
            Debug.LogError("В назначенном префабе не найден компонент PathPoint.", path);
            return;
        }

        pointObject.name = $"{PathPointNamePrefix}{points.arraySize + 1}";
        Undo.RegisterCreatedObjectUndo(pointObject, CreatePathPointUndoName);
        Undo.SetTransformParent(pointObject.transform, path.transform, ParentPathPointUndoName);
        pointObject.transform.position = position;

        serializedPath.Update();
        points = serializedPath.FindProperty(PointsPropertyName);
        points.arraySize++;
        points.GetArrayElementAtIndex(points.arraySize - 1).objectReferenceValue = newPoint;
        serializedPath.ApplyModifiedProperties();

        if (previousPoint != null)
        {
            SerializedObject serializedPreviousPoint = new SerializedObject(previousPoint);
            serializedPreviousPoint.Update();
            SerializedProperty targetPoint = serializedPreviousPoint.FindProperty(TargetPointPropertyName);
            if (targetPoint != null)
            {
                targetPoint.objectReferenceValue = newPoint;
                serializedPreviousPoint.ApplyModifiedProperties();
            }
        }

        Selection.activeGameObject = pointObject;
    }

    [MenuItem("GameObject/Path/Create Path", false, 10)]
    private static void CreatePath()
    {
        GameObject pathObject = new GameObject(PathObjectName);
        Undo.RegisterCreatedObjectUndo(pathObject, CreatePathUndoName);
        Undo.AddComponent<Path>(pathObject);
        Selection.activeGameObject = pathObject;
    }

    private void OnSceneGUI()
    {
        Path path = (Path)target;
        for (int index = 0; index < path.PointCount; index++)
        {
            PathPoint point = path.GetPoint(index);
            if (point == null)
            {
                continue;
            }

            EditorGUI.BeginChangeCheck();
            Vector3 movedPosition = Handles.PositionHandle(point.transform.position, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(point.transform, MovePathPointUndoName);
                point.transform.position = movedPosition;
                EditorUtility.SetDirty(point.transform);
            }

            Handles.Label(point.transform.position, $"{ScenePointLabelPrefix}{index + 1}");
        }

        for (int index = 0; index < path.PointCount; index++)
        {
            PathPoint startPoint = path.GetPoint(index);
            if (startPoint == null)
            {
                continue;
            }

            PathPoint endPoint = startPoint.TargetPont;
            if (endPoint == null)
            {
                continue;
            }

            Vector3 startPosition = startPoint.transform.position;
            Vector3 endPosition = endPoint.transform.position;
            Vector3 outgoing = startPoint.GetOutgoingControlPoint(endPoint);
            Vector3 incoming = endPoint.GetIncomingControlPoint(startPosition);

            Handles.DrawLine(startPosition, outgoing);
            Handles.DrawLine(endPosition, incoming);
            Handles.DrawBezier(startPosition, endPosition, outgoing, incoming, Color.cyan, null, BezierLineWidth);

            EditorGUI.BeginChangeCheck();
            Vector3 movedOutgoing = Handles.PositionHandle(outgoing, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(startPoint, MovePathControlPointUndoName);
                startPoint.SetOutgoingControlPoint(movedOutgoing);
                EditorUtility.SetDirty(startPoint);
            }

            EditorGUI.BeginChangeCheck();
            Vector3 movedIncoming = Handles.PositionHandle(incoming, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(endPoint, MovePathControlPointUndoName);
                endPoint.SetIncomingControlPoint(movedIncoming);
                EditorUtility.SetDirty(endPoint);
            }
        }
    }
}
