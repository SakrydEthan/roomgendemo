using UnityEngine;
using UnityEditor;

public class RandomRoomObjectGroupGO : RoomObjectGO {
    public float chance = 50f;

    //create list of all children
    public virtual RoomObject CreateRoomObjectSO() {
        GameObject go = PrefabUtility.GetPrefabParent(gameObject) as GameObject;
        RoomObjectData data = CreateData();
        RoomObject obj = ScriptableObject.CreateInstance<RoomObject>();
        obj.data = data;
        
        return obj;
    }
}