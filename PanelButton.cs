using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelButton : MonoBehaviour
{
	public enum ButtonType
	{
		Press,
		Toggle,
		Set
	}

	public ButtonType buttontype = ButtonType.Press;

	private bool flag = true;

	public bool isActivated = false;

	public bool isActivatedOnce = false;

	public GameObject linkedobject;

	public GameObject linkedProperty;

	public int stateAmount = 1;

	public int stateIndex = 1;

	public float delay = 0f;

	public bool isLocked = false;

	public List<GameObject> otherbuttons = new List<GameObject>();

	public int actorID;

	public float pressDelay = 1f;

	public bool canPress = true;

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
		if (IsGorillaHandCollider(other) && !isLocked && canPress)
		{
			((MonoBehaviour)this).StartCoroutine(StartPressDelay());
			switch (buttontype)
			{
			case ButtonType.Press:
				PressButton(_state: true);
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
		if (IsGorillaHandCollider(other) && !isLocked && buttontype == ButtonType.Press)
		{
			PressButton(_state: false);
		}
	}

	private IEnumerator StartPressDelay()
	{
		canPress = false;
		Transform transform = ((Component)this).gameObject.transform;
		transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
		GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(66, false, 0.1f);
		GorillaTagger.Instance.StartVibration(false, 0.3f, 0.001f);
		yield return (object)new WaitForSeconds(pressDelay);
		Transform transform2 = ((Component)this).gameObject.transform;
		transform2.localScale -= new Vector3(0.1f, 0.1f, 0.1f);
		canPress = true;
	}

	public void StopDelay()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!canPress)
		{
			((MonoBehaviour)this).StopCoroutine(StartPressDelay());
			Transform transform = ((Component)this).gameObject.transform;
			transform.localScale -= new Vector3(0.1f, 0.1f, 0.1f);
			canPress = true;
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
			isActivatedOnce = false;
		}
		if (isActivated)
		{
			if (flag)
			{
				isActivatedOnce = true;
				flag = false;
			}
		}
		else
		{
			flag = true;
		}
	}

	public void PressButton(bool _state)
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
		ActivateButton(!isActivated);
	}

	public void SetLock(bool state)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (isLocked != state)
		{
			isLocked = state;
			if (isLocked)
			{
				((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.gray;
				((Component)this).gameObject.GetComponent<Renderer>().material.SetColor("_emission_color", Color.gray);
			}
			else
			{
				((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.white;
				((Component)this).gameObject.GetComponent<Renderer>().material.SetColor("_emission_color", Color.white);
			}
		}
	}

	public void ActivateButton(bool _state)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		isActivated = _state;
		if ((Object)(object)linkedobject != (Object)null)
		{
			linkedobject.SetActive(_state);
			setlinkedObjectChildsState(_state);
		}
		if ((Object)(object)linkedProperty != (Object)null)
		{
			linkedProperty.GetComponent<MonkeMocapTrackers>().selected = _state;
		}
		if (isActivated)
		{
			((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.red;
			((Component)this).gameObject.GetComponent<Renderer>().material.SetColor("_emission_color", Color.red);
		}
		else
		{
			((Component)this).gameObject.GetComponent<Renderer>().material.color = Color.white;
			((Component)this).gameObject.GetComponent<Renderer>().material.SetColor("_emission_color", Color.white);
		}
		ButtonPressed();
		if (_state && stateAmount >= 2)
		{
			if (stateIndex >= stateAmount)
			{
				stateIndex = 1;
			}
			else
			{
				stateIndex++;
			}
		}
	}

	private void setlinkedObjectChildsState(bool _state)
	{
		for (int i = 0; i < linkedobject.transform.childCount; i++)
		{
			((Component)linkedobject.transform.GetChild(i)).gameObject.SetActive(_state);
		}
	}
}
