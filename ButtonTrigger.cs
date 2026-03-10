using UnityEngine;
using UnityEngine.UI;

public class ButtonTrigger : MonoBehaviour
{
	public static GameObject button;

	public string type;

	public bool pressed = false;

	public bool flag = true;

	public bool state = false;

	public bool flag_on = false;

	public bool flag_off = false;

	public ButtonTrigger(GameObject obj, string _type)
	{
		button = obj;
		Text val = button.AddComponent<Text>();
		val.text = _type;
		button.layer = 18;
		button.AddComponent<ButtonTrigger>();
		BoxCollider val2 = button.AddComponent<BoxCollider>();
		((Collider)val2).isTrigger = true;
	}

	public static void AssignButton(GameObject obj, string _type)
	{
		button = obj;
		Text val = button.AddComponent<Text>();
		val.text = _type;
		button.layer = 18;
		button.AddComponent<ButtonTrigger>();
		BoxCollider val2 = button.AddComponent<BoxCollider>();
		((Collider)val2).isTrigger = true;
	}

	private void OnTriggerEnter(Collider collider)
	{
		if (((Component)collider).gameObject.layer != LayerMask.NameToLayer("Gorilla Hand") || !(((Object)((Component)collider).gameObject).name != "GorillaHandClimber"))
		{
			return;
		}
		string text = ((Component)this).gameObject.GetComponent<Text>().text;
		pressed = true;
		if (text == "push")
		{
			state = true;
		}
		if (text == "toggle" && flag)
		{
			flag = false;
			if (!state)
			{
				state = true;
			}
			else
			{
				state = false;
			}
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		if (((Component)collider).gameObject.layer == LayerMask.NameToLayer("Gorilla Hand"))
		{
			string text = ((Component)this).gameObject.GetComponent<Text>().text;
			pressed = false;
			flag = true;
			if (text == "push")
			{
				state = false;
			}
		}
	}

	public void key_pressed()
	{
		string text = ((Component)this).gameObject.GetComponent<Text>().text;
		pressed = true;
		if (text == "push")
		{
			state = true;
		}
		if (text == "toggle" && flag)
		{
			flag = false;
			if (!state)
			{
				state = true;
			}
			else
			{
				state = false;
			}
		}
	}

	public void key_released()
	{
		string text = ((Component)this).gameObject.GetComponent<Text>().text;
		pressed = false;
		flag = true;
		if (text == "push")
		{
			state = false;
		}
	}
}
