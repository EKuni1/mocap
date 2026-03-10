using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class HomePage : MonoBehaviour
{
	private GameObject tabObject;

	private GameObject TabButton;

	private GameObject playerRig;

	private List<GameObject> buttons = new List<GameObject>();

	private List<MenuButton> menuButtons = new List<MenuButton>();

	private bool hidden = false;

	private bool flagbutton1 = true;

	private bool flagbutton4 = true;

	private bool savemocapfile = false;

	public HomePage(GameObject _tabbutton, GameObject _buttongroup, List<GameObject> _otherbuttons)
	{
		TabButton = _tabbutton;
		AssignButton(TabButton, MenuButton.ButtonType.Set);
		TabButton.GetComponent<MenuButton>().otherbuttons = _otherbuttons;
		int childCount = _buttongroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			buttons.Add(((Component)_buttongroup.transform.GetChild(i)).gameObject);
		}
		AssignButton(buttons[0], MenuButton.ButtonType.Push);
		AssignButton(buttons[1], MenuButton.ButtonType.Toggle);
		AssignButton(buttons[2], MenuButton.ButtonType.Toggle);
		AssignButton(buttons[3], MenuButton.ButtonType.Toggle);
		playerRig = GameObject.Find("Player Objects/Local VRRig/Local Gorilla Player").gameObject;
	}

	public void Initialize(GameObject _tabbutton, GameObject _buttongroup, List<GameObject> _otherbuttons)
	{
		TabButton = _tabbutton;
		AssignButton(TabButton, MenuButton.ButtonType.Set);
		TabButton.GetComponent<MenuButton>().otherbuttons = _otherbuttons;
		int childCount = _buttongroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			buttons.Add(((Component)_buttongroup.transform.GetChild(i)).gameObject);
		}
		AssignButton(buttons[0], MenuButton.ButtonType.Push);
		AssignButton(buttons[1], MenuButton.ButtonType.Toggle);
		AssignButton(buttons[2], MenuButton.ButtonType.Toggle);
		AssignButton(buttons[3], MenuButton.ButtonType.Toggle);
		playerRig = GameObject.Find("Player Objects/Local VRRig/Local Gorilla Player").gameObject;
		NewMocapFolder();
	}

	private void AssignButton(GameObject _button, MenuButton.ButtonType _type)
	{
		MenuButton menuButton = _button.AddComponent<MenuButton>();
		menuButton.buttontype = _type;
		menuButtons.Add(menuButton);
	}

	public void Update()
	{
		buttonUpdate();
	}

	private void buttonUpdate()
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (menuButtons[2].isActivated)
		{
			foreach (GameObject onlinePlayerRig in PlayerListPage.OnlinePlayerRigs)
			{
				onlinePlayerRig.GetComponent<MonkeMocapTrackers>().trackersVisible(_state: true);
			}
		}
		else
		{
			foreach (GameObject onlinePlayerRig2 in PlayerListPage.OnlinePlayerRigs)
			{
				onlinePlayerRig2.GetComponent<MonkeMocapTrackers>().trackersVisible(_state: false);
			}
		}
		if (menuButtons[1].isActivatedOnce)
		{
			if (flagbutton1)
			{
				NewMocapFolder();
				Debug.Log((object)"new file button pressed");
				flagbutton1 = false;
			}
		}
		else
		{
			flagbutton1 = true;
		}
		if (menuButtons[4].isActivated)
		{
			if (flagbutton4)
			{
				setOriginToPlayer();
				flagbutton4 = false;
			}
		}
		else
		{
			if (!flagbutton4)
			{
				MonkeMocapTrackers.recenterPos = new Vector3(0f, 0f, 0f);
			}
			flagbutton4 = true;
		}
		if (menuButtons[3].isActivated)
		{
			foreach (GameObject onlinePlayerRig3 in PlayerListPage.OnlinePlayerRigs)
			{
				MocapDataFile.storeMocapData(onlinePlayerRig3);
			}
			if (!savemocapfile)
			{
				savemocapfile = true;
			}
		}
		else if (savemocapfile)
		{
			MocapDataFile.saveMocapData();
			savemocapfile = false;
		}
	}

	private void setOriginToPlayer()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		MonkeMocapTrackers.recenterPos = PlayerListPage.OnlinePlayerRigs[0].transform.Find("rig/body").position;
	}

	private void keyboardcontrols()
	{
		if (((ButtonControl)Keyboard.current.digit1Key).wasPressedThisFrame)
		{
			((Component)menuButtons[1]).GetComponent<MenuButton>().PushButton(_state: true);
		}
		else if (((ButtonControl)Keyboard.current.digit1Key).wasReleasedThisFrame)
		{
			((Component)menuButtons[1]).GetComponent<MenuButton>().PushButton(_state: false);
		}
		if (((ButtonControl)Keyboard.current.digit2Key).wasPressedThisFrame)
		{
			((Component)menuButtons[2]).GetComponent<MenuButton>().ToggleButton();
		}
		if (((ButtonControl)Keyboard.current.digit3Key).wasPressedThisFrame)
		{
			((Component)menuButtons[3]).GetComponent<MenuButton>().ToggleButton();
		}
		if (((ButtonControl)Keyboard.current.digit4Key).wasPressedThisFrame)
		{
			((Component)menuButtons[4]).GetComponent<MenuButton>().ToggleButton();
		}
	}

	private void FixedUpdate()
	{
		if (menuButtons[3].isActivated)
		{
			foreach (GameObject onlinePlayerRig in PlayerListPage.OnlinePlayerRigs)
			{
				MocapDataFile.storeMocapData(onlinePlayerRig);
			}
			if (!savemocapfile)
			{
				savemocapfile = true;
			}
		}
		else if (savemocapfile)
		{
			MocapDataFile.saveMocapData();
			savemocapfile = false;
		}
	}

	private void NewMocapFolder()
	{
		if (PhotonNetwork.CurrentRoom == null)
		{
			MocapDataFile.newFileGroupFolder("NoRoomCode");
		}
		else
		{
			MocapDataFile.newFileGroupFolder(PhotonNetwork.CurrentRoom.Name);
		}
	}

	private void ShowPage(bool _state)
	{
		if (hidden != _state)
		{
			int childCount = ((Component)this).gameObject.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				((Component)((Component)this).gameObject.transform.GetChild(i)).gameObject.SetActive(_state);
			}
		}
	}
}
