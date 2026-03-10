using System.Collections.Generic;
using UnityEngine;

public class MenuButton : MonoBehaviour
{
	public enum ButtonType
	{
		Push,
		Toggle,
		Set
	}

	public ButtonType buttontype = ButtonType.Push;

	private bool flag = true;

	public bool isActivated = false;

	public bool isActivatedOnce = false;

	public GameObject linkedobject;

	public GameObject linkedProperty;

	public List<GameObject> otherbuttons = new List<GameObject>();

	public int actorID;

	public void AddButtonList(List<GameObject> buttonlist)
	{
		otherbuttons = buttonlist;
	}

	private void Awake()
	{
		BoxCollider val = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)val).isTrigger = true;
		((Component)this).gameObject.layer = 18;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (IsGorillaHandCollider(other))
		{
			switch (buttontype)
			{
			case ButtonType.Push:
				PushButton(_state: true);
				break;
			case ButtonType.Toggle:
				ToggleButton();
				break;
			case ButtonType.Set:
				SetButton(_bool: true);
				break;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (IsGorillaHandCollider(other) && buttontype == ButtonType.Push)
		{
			PushButton(_state: false);
		}
	}

	private bool IsGorillaHandCollider(Collider collider)
	{
		return ((Component)collider).gameObject.layer == LayerMask.NameToLayer("Gorilla Hand") && ((Object)((Component)collider).gameObject).name != "GorillaHandClimber";
	}

	private void ButtonPressed()
	{
		if (isActivatedOnce)
		{
			Debug.Log((object)"isActivatedOnce is false");
			isActivatedOnce = false;
		}
		if (isActivated)
		{
			if (flag)
			{
				Debug.Log((object)"isActivatedOnce is true");
				isActivatedOnce = true;
				GameObject gameObject = ((Component)((Component)this).gameObject.transform.GetChild(0)).gameObject;
				if ((Object)(object)gameObject != (Object)null)
				{
				}
				flag = false;
			}
		}
		else
		{
			flag = true;
		}
	}

	public void PushButton(bool _state)
	{
		ActivateButton(_state);
	}

	public void SetButton(bool _bool)
	{
		if (_bool)
		{
			ActivateButton(_state: true);
			DeactivateOtherButtons();
		}
		else
		{
			ActivateButton(_state: false);
		}
	}

	public void DeactivateOtherButtons()
	{
		foreach (GameObject otherbutton in otherbuttons)
		{
			if (!((Object)(object)otherbutton == (Object)(object)((Component)this).gameObject))
			{
				otherbutton.GetComponent<MenuButton>().SetButton(_bool: false);
			}
		}
	}

	public void ToggleButton()
	{
		Debug.Log((object)"button is toggled!!");
		ActivateButton(!isActivated);
	}

	public void ActivateButton(bool _state)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		isActivated = _state;
		if ((Object)(object)linkedobject != (Object)null)
		{
			setlinkedObjectChildsState(_state);
		}
		if ((Object)(object)linkedProperty != (Object)null)
		{
			linkedProperty.GetComponent<MonkeMocapTrackers>().selected = _state;
		}
		if (isActivated)
		{
			((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.red;
		}
		else
		{
			((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.white;
		}
		ButtonPressed();
	}

	private void setlinkedObjectChildsState(bool _state)
	{
		for (int i = 0; i < linkedobject.transform.childCount; i++)
		{
			((Component)linkedobject.transform.GetChild(i)).gameObject.SetActive(_state);
		}
	}
}
