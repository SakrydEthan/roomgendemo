using UnityEngine;
using UnityEditor;

public class RoomObjectGO : MonoBehaviour {

    public virtual RoomObjectData CreateData() {
        return new RoomObjectData((GameObject)PrefabUtility.GetPrefabParent(gameObject), 
            transform.position, transform.rotation.eulerAngles, transform.localScale);
    }

    public virtual RoomObject CreateRoomObjectSO() {
        GameObject go = PrefabUtility.GetPrefabParent(gameObject) as GameObject;
        RoomObjectData data = CreateData();
        RoomObject obj = ScriptableObject.CreateInstance<RoomObject>();
        obj.data = data;

        return obj;
    }
}