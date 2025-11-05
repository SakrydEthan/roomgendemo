using UnityEngine;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class RoomTemplateGenerator : MonoBehaviour {

    public List<GameObject> roomObjects = new List<GameObject>();
    public Transform[] transforms;

    void Start() {
        roomObjects = new List<GameObject>();
        //not specifying array size causes error, but fixes error for transforms array
        transforms = new Transform[1];
    }

    #if UNITY_EDITOR
    [ContextMenu("Create Room Template")]
    public void CreateRoomTemplate() {
        roomObjects = new List<GameObject>();
        Transform[] children = transform.GetComponentsInChildren<Transform>();

        RoomTemplate template = ScriptableObject.CreateInstance<RoomTemplate>();
        int tempInd = AssetDatabase.FindAssets("t:RoomTemplate").Length;
        AssetDatabase.CreateAsset(template, $"Assets/Resources/RoomTemplate{tempInd}.asset");
        AssetDatabase.SaveAssets();
        
        foreach(Transform _transform in children) {
            if(_transform.gameObject != null && _transform != transform) {
                if(_transform.GetComponent<RandomRoomObjectGO>() != null) {
                    template.AddRoomObject(_transform.GetComponent<RandomRoomObjectGO>().CreateRoomObjectSO());
                }
                else {
                    GameObject go = PrefabUtility.GetPrefabParent(_transform.gameObject) as GameObject;
                    Debug.Log("parent prefab: "+go.name);
                    roomObjects.Add(go);

                    template.AddRoomObject(new RoomObjectData(go, _transform.position, 
                        _transform.eulerAngles, _transform.localScale));
                }
            }
            else {
                Debug.Log("null");
            }            
        }
        

        EditorUtility.SetDirty(template);
    }
    #endif
}