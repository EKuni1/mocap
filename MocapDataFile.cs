using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public static class MocapDataFile
{
	public static string rootPath;

	private static string mocapDataPath;

	private static string fileGroupFolder;

	private static string[] filepaths = new string[10];

	public static Dictionary<string, List<string>> mocapDataStorage = new Dictionary<string, List<string>>();

	public static List<PlayerMocapData> playerMocapDataList = new List<PlayerMocapData>();

	public static uint mocapFrameCount = 0u;

	public static int mocapKeyCount = 0;

	public static bool storingFlag = false;

	public static uint TotalListSamples = 0u;

	private static List<GameObject> mocapPlayerList = new List<GameObject>();

	public static float recordingFrameRate = 30f;

	public static float recordRateTimer = 0f;

	public static float totalsamples = 0f;

	public static int sampleindex = 0;

	public static int mocapdataIndex = 1;

	public static string mocapdataName;

	public static string savingGroupFolder;

	private static Thread savingThread;

	public static bool isSaving = false;

	public static string currentLobbyString = "";

	public static string randomstring;

	private static void Start()
	{
		createDataFolder();
	}

	public static void createDataFolder()
	{
		rootPath = Directory.GetCurrentDirectory();
		mocapDataPath = Path.Combine(rootPath, "BepInEx", "Plugins", "MonkeMocap", "MocapData");
		if (Directory.Exists(mocapDataPath))
		{
			Debug.Log((object)"MocapData already folder exists");
			return;
		}
		Directory.CreateDirectory(mocapDataPath);
		Debug.Log((object)("Created new MocapData folder: " + mocapDataPath));
	}

	public static void StoreMocapDataList()
	{
		refreshPlayerList();
		foreach (GameObject mocapPlayer in mocapPlayerList)
		{
			if (mocapPlayer.activeSelf)
			{
				StorePlayerMocapData(mocapPlayer);
			}
		}
	}

	public static void StorePlayerMocapData(GameObject player)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log((object)"Storing PlayerMocapData...");
		MonkeMocapTrackers component = player.GetComponent<MonkeMocapTrackers>();
		if ((Object)(object)component == (Object)null)
		{
			Debug.LogError((object)"MonkeMocaptrackers component is missing");
			return;
		}
		if (!component.selected)
		{
			Debug.LogError((object)"player selected is false");
			return;
		}
		string text = component.sampleRate.ToString();
		string name = component.getName();
		string text2 = ((object)component.getColor()/*cast due to .constrained prefix*/).ToString();
		string text3 = component.actorID.ToString();
		string text4 = text3 + "_" + name;
		bool flag = false;
		int index = 0;
		for (int i = 0; i < playerMocapDataList.Count; i++)
		{
			if (playerMocapDataList[i].name == text4)
			{
				index = i;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			PlayerMocapData item = new PlayerMocapData(text4, component.sampleRate, component.getColor(), component.trackers.Count, mocapFrameCount);
			playerMocapDataList.Add(item);
			index = playerMocapDataList.Count - 1;
		}
		if (!sampleRateInterval(player))
		{
			return;
		}
		for (int j = 0; j < component.trackers.Count; j++)
		{
			playerMocapDataList[index].mocapobjects[j].Locations.Add(component.trackers[j].transform.position);
			playerMocapDataList[index].mocapobjects[j].Rotations.Add(component.trackers[j].transform.rotation);
		}
		if (component.isPlayer)
		{
			VRRig component2 = player.gameObject.GetComponent<VRRig>();
			for (int k = 0; k < component.fingerBones.Count; k++)
			{
				if (k == 0)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.leftIndex.triggerValue);
				}
				if (k == 1)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.leftMiddle.gripValue);
				}
				if (k == 2)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.leftThumb.secondaryButtonPress ? 1f : 0f);
				}
				if (k == 3)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.rightIndex.triggerValue);
				}
				if (k == 4)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.rightMiddle.gripValue);
				}
				if (k == 5)
				{
					playerMocapDataList[index].fingerValues[k].values.Add(component2.rightThumb.secondaryButtonPress ? 1f : 0f);
				}
			}
			mocapFrameCount++;
		}
		playerMocapDataList[index].skinIndex.values.Add(component.skinIndex);
		TotalListSamples++;
	}

	private static void refreshPlayerList()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		mocapPlayerList.Clear();
		for (int i = 0; i < PhotonNetwork.PlayerList.Length; i++)
		{
			VRRig val = GorillaGameManager.instance.FindPlayerVRRig(PhotonNetwork.PlayerList[i]);
			MonkeMocapTrackers monkeMocapTrackers = ((Component)val).gameObject.GetComponent<MonkeMocapTrackers>();
			if ((Object)(object)monkeMocapTrackers == (Object)null)
			{
				Debug.Log((object)"added monkemocaptrackers to rig");
				monkeMocapTrackers = ((Component)val).gameObject.AddComponent<MonkeMocapTrackers>();
			}
			if (PhotonNetwork.PlayerList[i] == PhotonNetwork.LocalPlayer)
			{
				monkeMocapTrackers.isPlayer = true;
			}
			else
			{
				monkeMocapTrackers.isPlayer = false;
			}
			((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().nametag = PhotonNetwork.PlayerList[i].NickName.ToUpper();
			((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().color = val.playerColor;
			((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().actorID = PhotonNetwork.PlayerList[i].ActorNumber;
			if ((Object)(object)((Renderer)val.mainSkin).material.mainTexture != (Object)null)
			{
				if (((Object)((Renderer)val.mainSkin).material.mainTexture).name == "lavasmall")
				{
					monkeMocapTrackers.skinIndex = 1;
				}
				else
				{
					monkeMocapTrackers.skinIndex = 0;
				}
			}
			else
			{
				monkeMocapTrackers.skinIndex = 0;
			}
			monkeMocapTrackers.selected = true;
			mocapPlayerList.Add(((Component)val).gameObject);
		}
	}

	private static void updatePlayermmt(Player player)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		VRRig val = GorillaGameManager.instance.FindPlayerVRRig(player);
		MonkeMocapTrackers component = ((Component)val).gameObject.GetComponent<MonkeMocapTrackers>();
		((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().nametag = player.NickName.ToUpper();
		((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().color = val.playerColor;
		((Component)val).gameObject.GetComponent<MonkeMocapTrackers>().actorID = player.ActorNumber;
		component.selected = true;
		mocapPlayerList.Add(((Component)val).gameObject);
	}

	public static void storeMocapData(GameObject _player)
	{
		MonkeMocapTrackers component = _player.GetComponent<MonkeMocapTrackers>();
		if ((Object)(object)component == (Object)null)
		{
			Debug.LogError((object)"MonkeMocaptrackers component is missing");
			return;
		}
		if (!component.selected)
		{
			Debug.LogError((object)"player selected is false");
			return;
		}
		string text = component.sampleRate.ToString();
		string name = component.getName();
		string item = ((object)Unsafe.As<Color, Color>(ref component.color)/*cast due to .constrained prefix*/).ToString();
		string text2 = component.actorID.ToString();
		string key = text2 + "_" + name;
		if (!mocapDataStorage.ContainsKey(key))
		{
			mocapDataStorage[key] = new List<string>();
			List<string> list = new List<string>();
			list.Add("2.0.0");
			list.Add(recordingFrameRate.ToString());
			list.Add(name);
			list.Add(item);
			string item2 = string.Join("$", list);
			mocapDataStorage[key].Add(item2);
			mocapKeyCount++;
		}
		string item3 = string.Join("$", _player.GetComponent<MonkeMocapTrackers>().getTrackingData());
		if (sampleRateInterval(_player))
		{
			mocapDataStorage[key].Add(item3);
		}
	}

	private static bool sampleRateInterval(GameObject _player)
	{
		MonkeMocapTrackers component = _player.GetComponent<MonkeMocapTrackers>();
		float sampleRate = component.sampleRate;
		component.sampleRateTimer += Time.deltaTime;
		float num = 1f / sampleRate;
		if (component.sampleRateTimer >= num)
		{
			component.sampleRateTimer = 0f;
			return true;
		}
		return false;
	}

	private static bool sampleRateIntervalGlobal()
	{
		float num = recordingFrameRate;
		recordRateTimer += Time.deltaTime;
		float num2 = 1f / num;
		if (recordRateTimer >= num2)
		{
			recordRateTimer = 0f;
			return true;
		}
		return false;
	}

	public static int getMocapDataNum()
	{
		return mocapDataStorage.Count;
	}

	public static void savePlayerMocapDataFiles()
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		Console.WriteLine("Saving MocapData...");
		Directory.CreateDirectory(fileGroupFolder);
		savingGroupFolder = fileGroupFolder;
		for (int i = 0; i < playerMocapDataList.Count; i++)
		{
			mocapdataIndex = i + 1;
			PlayerMocapData playerMocapData = playerMocapDataList[i];
			string path = Path.Combine(path2: (mocapdataName = playerMocapData.name) + ".txt", path1: savingGroupFolder);
			if (!File.Exists(path))
			{
				string text = string.Join("$", "2.0", playerMocapData.framerate, playerMocapData.name, ((object)Unsafe.As<Color, Color>(ref playerMocapData.color)/*cast due to .constrained prefix*/).ToString(), playerMocapData.startFrame.ToString());
				File.AppendAllText(path, text + "\n");
			}
			MocapObject mocapObject = playerMocapData.mocapobjects[0];
			totalsamples = mocapObject.Locations.Count;
			for (int j = 0; j < mocapObject.Locations.Count; j++)
			{
				sampleindex = j;
				List<string> list = new List<string>();
				foreach (MocapObject mocapobject in playerMocapData.mocapobjects)
				{
					Vector3 val = mocapobject.Locations[j];
					string text2 = ((Vector3)(ref val)).ToString("F3");
					Quaternion val2 = mocapobject.Rotations[j];
					list.Add(text2 + "~" + ((Quaternion)(ref val2)).ToString("F3"));
				}
				if (playerMocapData.fingerValues[0].values.Count > 0)
				{
					foreach (MocapFloat fingerValue in playerMocapData.fingerValues)
					{
						list.Add(fingerValue.values[j].ToString("F1"));
					}
				}
				list.Add(playerMocapData.skinIndex.values[j].ToString("F0"));
				string text3 = string.Join("$", list);
				File.AppendAllText(path, text3 + "\n");
			}
		}
		mocapFrameCount = 0u;
		Debug.Log((object)"Saving Mocap data Finished");
		TotalListSamples = 0u;
		playerMocapDataList.Clear();
	}

	private static void saveMocapDataFiles()
	{
		Directory.CreateDirectory(fileGroupFolder);
		savingGroupFolder = fileGroupFolder;
		Console.WriteLine("Saving MocapData...");
		mocapdataIndex = 1;
		foreach (KeyValuePair<string, List<string>> item in mocapDataStorage)
		{
			mocapdataName = item.Key;
			sampleindex = 0;
			totalsamples = item.Value.Count;
			bool flag = false;
			string path = Path.Combine(savingGroupFolder, item.Key + ".txt");
			if (Directory.Exists(path))
			{
				flag = true;
			}
			foreach (string item2 in item.Value)
			{
				if (flag)
				{
					flag = false;
					continue;
				}
				File.AppendAllText(path, item2 + "\n");
				sampleindex++;
			}
			mocapdataIndex++;
		}
		mocapDataStorage.Clear();
		sampleindex = 0;
		totalsamples = 0f;
		Console.WriteLine("MocapData Saved");
	}

	public static void saveMocapData()
	{
		if (!isSaving)
		{
			savingThread = new Thread(SaveMocapDataThreaded);
			savingThread.Start();
		}
	}

	private static void SaveMocapDataThreaded()
	{
		isSaving = true;
		savePlayerMocapDataFiles();
		isSaving = false;
		mocapKeyCount = 0;
		savingThread.Abort();
	}

	public static void mocapSaveAbort()
	{
		if (savingThread.IsAlive)
		{
			savingThread.Abort();
			isSaving = false;
		}
	}

	public static void newFileGroupFolder(string _foldername)
	{
		randomstring = random_string();
		currentLobbyString = _foldername;
		createDataFolder();
		fileGroupFolder = Path.Combine(mocapDataPath, "MocapRoom{" + _foldername + "}{" + randomstring + "}");
		if (!Directory.Exists(fileGroupFolder))
		{
			Debug.Log((object)("New Mocap folder directory called: '" + _foldername + "' created"));
			Debug.Log((object)("New folder path: " + fileGroupFolder));
		}
	}

	public static void recordAllMocapData(List<GameObject> players)
	{
		if (players.Count == 0)
		{
			Debug.LogError((object)"MocapDataFile.recordAllMocapData: players list has 0 elements");
		}
		for (int i = 0; i < players.Count; i++)
		{
			if (!((Object)(object)players[i] == (Object)null) && players[i].GetComponent<MonkeMocapTrackers>().selected)
			{
				createMocapFile(players[i]);
			}
		}
	}

	private static void createMocapFile(GameObject player)
	{
		string path = Path.Combine(fileGroupFolder, player.GetComponent<MonkeMocapTrackers>().nametag + ".txt");
		if (!File.Exists(path))
		{
			List<string> list = new List<string>();
			list.Add("2.0.0");
			list.Add(player.GetComponent<MonkeMocapTrackers>().nametag);
			list.Add(((object)Unsafe.As<Color, Color>(ref player.GetComponent<MonkeMocapTrackers>().color)/*cast due to .constrained prefix*/).ToString());
			string text = string.Join("$", list);
			File.WriteAllText(path, text + "\n");
		}
		string text2 = string.Join("$", player.GetComponent<MonkeMocapTrackers>().getTrackingData()) + "\n";
		File.AppendAllText(path, text2);
		Debug.Log((object)text2);
	}

	private static string random_string()
	{
		string text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
		char[] array = new char[5];
		Random random = new Random();
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = text[random.Next(text.Length)];
		}
		return new string(array);
	}
}
