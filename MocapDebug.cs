using UnityEngine;

public class MocapDebug
{
	public static void Log(string message)
	{
		Debug.Log((object)("{MocapDebug}[" + message + "]"));
	}
}
