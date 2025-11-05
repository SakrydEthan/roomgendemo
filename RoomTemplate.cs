using UnityEngine;
using System.Collections;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName="RoomTemplate", menuName="Create Room Template", order=1)]
public class RoomTemplate : ScriptableObject {
    [SerializeReference] public List<RoomObject> objects = new List<RoomObject>();

    #if UNITY_EDITOR
    [ContextMenu("Add Room Object")]
    private void AddRoomObject()
    {
        RoomObject obj = ScriptableObject.CreateInstance<RoomObject>();
        obj.name = $"Room Object {objects.Count+1}";
        obj.parentTemplate = this;
        objects.Add(obj);

        AssetDatabase.AddObjectToAsset(obj, this);
        AssetDatabase.SaveAssets();
        
        EditorUtility.SetDirty(obj);
    }

    public void AddRoomObject(RoomObjectData data)
    {
        RoomObject obj = ScriptableObject.CreateInstance<RoomObject>();
        obj.name = $"Room Object {objects.Count+1}";
        obj.parentTemplate = this;
        obj.data = data;
        objects.Add(obj);

        AssetDatabase.AddObjectToAsset(obj, this);
        AssetDatabase.SaveAssets();
        
        EditorUtility.SetDirty(obj);
    }

    public void AddRoomObject(RoomObject room) {
        room.name = $"Room Object {objects.Count+1}";
        room.parentTemplate = this;
        objects.Add(room);

        AssetDatabase.AddObjectToAsset(room, this);
        AssetDatabase.SaveAssets();
        
        EditorUtility.SetDirty(room);
    }
    #endif
}