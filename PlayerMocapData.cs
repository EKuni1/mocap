using System.Collections.Generic;
using UnityEngine;

public class PlayerMocapData
{
	public string name;

	public float framerate;

	public Color color;

	public List<string> cosmetics;

	public List<MocapObject> mocapobjects;

	public List<MocapFloat> fingerValues;

	public MocapFloat skinIndex;

	public uint startFrame = 0u;

	public PlayerMocapData(string _name, float _framerate, Color _color, int boneCount, uint _startFrame)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		startFrame = _startFrame;
		name = _name;
		framerate = _framerate;
		color = _color;
		mocapobjects = new List<MocapObject>();
		for (int i = 0; i < boneCount; i++)
		{
			mocapobjects.Add(new MocapObject());
		}
		fingerValues = new List<MocapFloat>();
		for (int j = 0; j < 6; j++)
		{
			fingerValues.Add(new MocapFloat());
		}
		skinIndex = new MocapFloat();
	}
}
