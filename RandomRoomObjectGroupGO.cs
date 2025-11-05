using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class RandomRoomObjectGroupGO : RoomObjectGO {

    //create list of all children
    public override RoomObject CreateRoomObjectSO() {
        RandomRoomObjectGroup group = ScriptableObject.CreateInstance<RandomRoomObjectGroup>();
        List<RandomElement> elements = new List<RandomElement>();
        foreach(Transform _transform in GetComponentsInChildren<Transform>()) {
            if(_transform != transform) {
                GameObject go = _transform.gameObject;
                GameObject prefab = PrefabUtility.GetPrefabParent(go) as GameObject;
                RoomObjectData data = new RoomObjectData(prefab, go.transform.position, 
                go.transform.eulerAngles, go.transform.localScale);
                    
                elements.Add(new RandomElement(data, 1f));
                Debug.Log($"Adding {prefab.name} to random object group");
            }
        }
        group.randomObjects = elements;
        return group as RandomRoomObjectGroup;
    }
}