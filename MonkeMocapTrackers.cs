using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonkeMocapTrackers : MonoBehaviour
{
	public bool isPlayer = false;

	public static Vector3 recenterPos = new Vector3(0f, 0f, 0f);

	public bool selected = false;

	public string nametag = "";

	public Color color = Color.white;

	public float sampleRate = 30f;

	public float sampleRateTimer;

	public string mocapid;

	public int actorID;

	public List<GameObject> trackers = new List<GameObject>();

	public List<GameObject> fingerBones = new List<GameObject>();

	public int skinIndex = 0;

	private List<GameObject> displayCubes = new List<GameObject>();

	private void OnDisable()
	{
		selected = false;
	}

	private void Awake()
	{
		sampleRateTimer = 0f;
		selected = true;
		trackers.Add(((Component)((Component)this).gameObject.transform.Find("rig/body/head")).gameObject);
		GameObject gameObject = ((Component)((Component)this).gameObject.transform.Find("rig/body/shoulder.L/upper_arm.L/forearm.L/hand.L")).gameObject;
		GameObject gameObject2 = ((Component)((Component)this).gameObject.transform.Find("rig/body/shoulder.R/upper_arm.R/forearm.R/hand.R")).gameObject;
		trackers.Add(gameObject);
		trackers.Add(gameObject2);
		trackers.Add(((Component)((Component)this).gameObject.transform.Find("rig/body")).gameObject);
		fingerBones.Add(((Component)gameObject.transform.Find("palm.01.L/f_index.01.L")).gameObject);
		fingerBones.Add(((Component)gameObject.transform.Find("palm.02.L/f_middle.01.L")).gameObject);
		fingerBones.Add(((Component)gameObject.transform.Find("palm.01.L/thumb.01.L")).gameObject);
		fingerBones.Add(((Component)gameObject2.transform.Find("palm.01.R/f_index.01.R")).gameObject);
		fingerBones.Add(((Component)gameObject2.transform.Find("palm.02.R/f_middle.01.R")).gameObject);
		fingerBones.Add(((Component)gameObject2.transform.Find("palm.01.R/thumb.01.R")).gameObject);
		foreach (GameObject tracker in trackers)
		{
			displayCubes.Add(create_display(tracker));
		}
		Debug.Log((object)(((Object)((Component)this).gameObject).name + " MonkeMocapTrackers"));
		trackersVisible(_state: false);
	}

	public void trackersVisible(bool _state)
	{
		foreach (GameObject displayCube in displayCubes)
		{
			displayCube.GetComponent<Renderer>().enabled = _state;
		}
	}

	private GameObject create_display(GameObject _newParent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.2f;
		GameObject val = GameObject.CreatePrimitive((PrimitiveType)0);
		val.transform.localScale = new Vector3(num, num, num);
		((Collider)val.GetComponent<SphereCollider>()).enabled = false;
		((Renderer)val.GetComponent<MeshRenderer>()).material.shader = Shader.Find("GorillaTag/UberShader");
		((Object)val).name = ((Object)_newParent).name + "_MonkeMocapTracker";
		val.transform.position = _newParent.transform.position;
		val.transform.SetParent(_newParent.transform, true);
		if (((Object)_newParent).name == "hand.L")
		{
			val.GetComponent<Renderer>().material.SetColor("_BaseColor", Color.op_Implicit(Vector4(Color.red)));
			return val;
		}
		if (((Object)_newParent).name == "hand.R")
		{
			val.GetComponent<Renderer>().material.SetColor("_BaseColor", Color.op_Implicit(Vector4(Color.blue)));
			return val;
		}
		return val;
	}

	private Vector4 Vector4(Color c)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector4 result = default(Vector4);
		((Vector4)(ref result))._002Ector(c.r, c.g, c.b, c.a);
		return result;
	}

	public List<string> getTrackingData()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (GameObject tracker in trackers)
		{
			Vector3 val = tracker.transform.position - recenterPos;
			string text = ((Vector3)(ref val)).ToString("F3");
			Quaternion rotation = tracker.transform.rotation;
			list.Add(text + "~" + ((Quaternion)(ref rotation)).ToString("F3"));
		}
		return list;
	}

	public List<string> getControllerInputData()
	{
		List<string> list = new List<string>();
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).leftControllerIndexFloat.ToString("F2"));
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).rightControllerIndexFloat.ToString("F2"));
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).leftControllerGripFloat.ToString("F2"));
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).rightControllerGripFloat.ToString("F2"));
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).leftControllerPrimaryButton ? "1" : "0");
		list.Add(((ControllerInputPoller)ControllerInputPoller.instance).rightControllerPrimaryButton ? "1" : "0");
		return list;
	}

	public List<string> getfingerData()
	{
		return new List<string>();
	}

	public string getName()
	{
		if (nametag != "")
		{
			return nametag;
		}
		GameObject gameObject = ((Component)((Component)this).gameObject.transform.Find("rig/NameTagAnchor/NameTagCanvas/Text")).gameObject;
		if ((Object)(object)gameObject == (Object)null)
		{
			gameObject = ((Component)((Component)this).gameObject.transform.Find("rig/body/NameTagAnchor/NameTagCanvas/Text")).gameObject;
		}
		return gameObject.GetComponent<Text>().text;
	}

	public Color getColor()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		return ((Renderer)((Component)((Component)this).gameObject.transform.Find("gorilla_new")).gameObject.GetComponent<SkinnedMeshRenderer>()).materials[0].color;
	}
}
