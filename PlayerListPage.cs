using System;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

public class PlayerListPage : MonoBehaviour
{
	private GameObject TabButton;

	private GameObject offlineRig;

	public GameObject[] buttons = (GameObject[])(object)new GameObject[10];

	public static List<GameObject> OnlinePlayerRigs = new List<GameObject>();

	public static bool debugButton = false;

	public bool isPrivate = false;

	public static bool ReadyToRecord = false;

	public PlayerListPage(GameObject _tabbutton, GameObject _buttongroup, List<GameObject> _otherbuttons)
	{
		TabButton = _tabbutton;
		AssignButton(TabButton, MenuButton.ButtonType.Set);
		TabButton.GetComponent<MenuButton>().otherbuttons = _otherbuttons;
		for (int i = 0; i < _buttongroup.transform.childCount; i++)
		{
			buttons[i] = ((Component)_buttongroup.transform.GetChild(i)).gameObject;
			AssignButton(buttons[i], MenuButton.ButtonType.Toggle);
		}
		offlineRig = GameObject.Find("Player Objects/Local VRRig/Local Gorilla Player").gameObject;
		offlineRig.AddComponent<MonkeMocapTrackers>();
		refreshPlayerList();
	}

	private void AssignButton(GameObject _button, MenuButton.ButtonType _type)
	{
		MenuButton menuButton = _button.AddComponent<MenuButton>();
		menuButton.buttontype = _type;
	}

	public void Update()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		refreshPlayerList();
		if (!((ButtonControl)Keyboard.current.anyKey).wasPressedThisFrame)
		{
			return;
		}
		Enumerator<KeyControl> enumerator = Keyboard.current.allKeys.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyControl current = enumerator.Current;
				if (!((ButtonControl)current).isPressed)
				{
					continue;
				}
				for (int i = 0; i < buttons.Length; i++)
				{
					if (((object)current.keyCode/*cast due to .constrained prefix*/).ToString().Contains(i.ToString()) && ((object)current.keyCode/*cast due to .constrained prefix*/).ToString().Contains("Numpad"))
					{
						Debug.Log((object)("Pressed key: " + ((object)current.keyCode/*cast due to .constrained prefix*/).ToString()));
						buttons[i].GetComponent<MenuButton>().ToggleButton();
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private void refreshPlayerList()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		ReadyToRecord = false;
		OnlinePlayerRigs.Clear();
		MonkeMocapTrackers component = offlineRig.GetComponent<MonkeMocapTrackers>();
		string name = component.getName();
		buttons[0].SetActive(true);
		buttons[0].GetComponent<MenuButton>().linkedProperty = offlineRig;
		((TMP_Text)((Component)buttons[0].transform.GetChild(0)).gameObject.GetComponent<TextMeshPro>()).text = name;
		component.sampleRate = 30f;
		component.nametag = name + "_" + PhotonNetwork.LocalPlayer.ActorNumber;
		component.color = component.getColor();
		component.actorID = PhotonNetwork.LocalPlayer.ActorNumber;
		OnlinePlayerRigs.Add(offlineRig);
		if (!PhotonNetwork.InRoom)
		{
			for (int i = 1; i < buttons.Length; i++)
			{
				buttons[i].SetActive(false);
			}
			ReadyToRecord = true;
			return;
		}
		for (int j = 0; j < PhotonNetwork.PlayerList.Length; j++)
		{
			if (PhotonNetwork.PlayerList[j] != PhotonNetwork.LocalPlayer)
			{
				VRRig val = GorillaGameManager.instance.FindPlayerVRRig(PhotonNetwork.PlayerList[j]);
				string text = PhotonNetwork.PlayerList[j].NickName.ToUpper();
				MonkeMocapTrackers component2 = ((Component)val).gameObject.GetComponent<MonkeMocapTrackers>();
				((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().nametag = text + "_" + PhotonNetwork.PlayerList[j].ActorNumber;
				((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().color = ((Renderer)val.mainSkin).material.color;
				((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().actorID = PhotonNetwork.PlayerList[j].ActorNumber;
				((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().sampleRate = 30f;
				OnlinePlayerRigs.Add(((Component)val).gameObject);
			}
		}
		for (int k = 0; k < buttons.Length; k++)
		{
			if (k != 0)
			{
				if (k < PhotonNetwork.PlayerList.Length)
				{
					buttons[k].SetActive(true);
				}
				else
				{
					buttons[k].SetActive(false);
				}
			}
		}
		for (int l = 1; l < OnlinePlayerRigs.Count; l++)
		{
			MonkeMocapTrackers component3 = OnlinePlayerRigs[l].GetComponent<MonkeMocapTrackers>();
			((TMP_Text)((Component)buttons[l].transform.GetChild(0)).gameObject.GetComponent<TextMeshPro>()).text = component3.nametag;
			buttons[l].GetComponent<MenuButton>().linkedProperty = OnlinePlayerRigs[l].gameObject;
			buttons[l].GetComponent<MenuButton>().actorID = PhotonNetwork.PlayerList[l].ActorNumber;
		}
		ReadyToRecord = true;
		int num = PhotonNetwork.PlayerList.Length;
	}
}
