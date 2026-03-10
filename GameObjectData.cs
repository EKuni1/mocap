using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameObjectData : MonoBehaviour
{
	private class ObjectData
	{
		public Vector3 position;

		public Vector3 rotation;
	}

	public void SaveGameObjectData(GameObject obj1, GameObject obj2, GameObject obj3, GameObject obj4)
	{
		List<ObjectData> list = new List<ObjectData>();
		list.Add(GetObjectData(obj1));
		list.Add(GetObjectData(obj2));
		list.Add(GetObjectData(obj3));
		list.Add(GetObjectData(obj4));
		string text = Path.Combine(Application.persistentDataPath, "objectData.json");
		Debug.Log((object)("Object data saved to: " + text));
	}

	private ObjectData GetObjectData(GameObject obj)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ObjectData objectData = new ObjectData();
		objectData.position = obj.transform.position;
		Quaternion rotation = obj.transform.rotation;
		objectData.rotation = ((Quaternion)(ref rotation)).eulerAngles;
		return objectData;
	}
}
