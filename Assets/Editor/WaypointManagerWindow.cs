using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class WaypointManagerWindow : EditorWindow
{
    [MenuItem("Window/Waypoints Editor Tools")]
    public static void ShowWindow()
    {
        GetWindow<WaypointManagerWindow>("Waypoints Editor Tools");
    }

    public Transform waypointOrgin;
    private void OnGUI()
    {
        SerializedObject obj = new SerializedObject(this);
        EditorGUILayout.PropertyField(obj.FindProperty("waypointOrgin"));
        if (waypointOrgin == null)
        {
            EditorGUILayout.HelpBox("Please assign a Waypoint origin transform", MessageType.Warning);

        }
        else
        {
            EditorGUILayout.BeginVertical("box");
            CreateButtons();
            EditorGUILayout.EndVertical();
        }
        obj.ApplyModifiedProperties();

    }
    void CreateButtons()
    {
        if (GUILayout.Button("Create Waypoint"))
        {
            CreateWaypoint();
        }
    }
    void CreateWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint " + waypointOrgin.childCount, typeof(Waypoint));
        waypointObject.transform.SetParent(waypointOrgin, false);
        Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
        if (waypointOrgin.childCount > 1)
        {
            waypoint.previousWaypoint = waypointOrgin.GetChild(waypointOrgin.childCount - 2).GetComponent<Waypoint>();
            waypoint.previousWaypoint.nextWaypoint = waypoint;

            waypoint.transform.position = waypoint.previousWaypoint.transform.position;
            waypoint.transform.forward = waypoint.previousWaypoint.transform.forward;

        }
        Selection.activeGameObject = waypoint.gameObject;

    }
}
