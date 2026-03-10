using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Utilla;

public class MonkeMocapMenu : MonoBehaviour
{
	private uint frame;

	private HomePage homepage;

	private PlayerListPage playerpage;

	private List<GameObject> MenuPages = new List<GameObject>();

	public List<GameObject> TabButtons = new List<GameObject>();

	private List<GameObject> playerRigs = new List<GameObject>();

	private int tabs = 0;

	private bool menuflag = true;

	private bool menuactive = true;

	private void Start()
	{
		MocapDataFile.createDataFolder();
		MenuPages.Add(GameObject.Find("MocapToolsPage"));
		MenuPages.Add(GameObject.Find("PlayerListPage"));
		TabButtons.Add(GameObject.Find("HomeTabButton"));
		TabButtons.Add(GameObject.Find("PlayerListTabButton"));
		homepage = new HomePage(TabButtons[0], GameObject.Find("MocapToolsButtons"), TabButtons);
		playerpage = new PlayerListPage(TabButtons[1], GameObject.Find("PlayerListButtons"), TabButtons);
		foreach (GameObject tabButton in TabButtons)
		{
			MenuButton menuButton = tabButton.AddComponent<MenuButton>();
			menuButton.AddButtonList(TabButtons);
			menuButton.buttontype = MenuButton.ButtonType.Set;
		}
		for (int i = 0; i < TabButtons.Count; i++)
		{
			TabButtons[i].GetComponent<MenuButton>().linkedobject = MenuPages[i];
		}
		TabButtons[0].GetComponent<MenuButton>().DeactivateOtherButtons();
		GameObject gameObject = GameObject.Find("Player Objects/RigCache/Rig Parent").gameObject;
		if ((Object)(object)gameObject == (Object)null)
		{
			Debug.Log((object)"RigParent is null");
		}
		for (int j = 0; j < gameObject.transform.childCount; j++)
		{
			GameObject gameObject2 = ((Component)gameObject.transform.GetChild(j)).gameObject;
			if ((Object)(object)gameObject2 == (Object)null)
			{
				Debug.LogError((object)("OnlinePlayerObject '" + j + "' is null"));
			}
			gameObject2.AddComponent<MonkeMocapTrackers>();
			playerRigs.Add(gameObject2);
		}
		Events.RoomJoined += RoomJoined;
		Events.RoomLeft += RoomLeft;
	}

	private void RoomJoined(object sender, RoomJoinedArgs e)
	{
		Debug.Log((object)$"Private room: {e.isPrivate}, Gamemode: {e.Gamemode}");
		playerpage.isPrivate = e.isPrivate;
	}

	private void RoomLeft(object sender, RoomJoinedArgs e)
	{
		Debug.Log((object)$"Private room: {e.isPrivate}, Gamemode: {e.Gamemode}");
	}

	private void AssignButton(GameObject _button, MenuButton.ButtonType _type)
	{
		MenuButton menuButton = _button.AddComponent<MenuButton>();
		menuButton.buttontype = _type;
	}

	private void Update()
	{
		homepage.Update();
		playerpage.Update();
		if (((ButtonControl)Keyboard.current.tabKey).wasPressedThisFrame)
		{
			if (tabs == 0)
			{
				TabButtons[0].GetComponent<MenuButton>().SetButton(_bool: true);
				tabs = 1;
			}
			else
			{
				TabButtons[1].GetComponent<MenuButton>().SetButton(_bool: true);
				tabs = 0;
			}
		}
		if (((ControllerInputPoller)ControllerInputPoller.instance).leftControllerSecondaryButton)
		{
			if (menuflag)
			{
				menuactive = !menuactive;
				((Component)((Component)this).gameObject.transform.GetChild(0)).gameObject.SetActive(menuactive);
				menuflag = false;
			}
		}
		else
		{
			menuflag = true;
		}
	}
}
