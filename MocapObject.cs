using System.Collections.Generic;
using UnityEngine;

public class MocapObject
{
	public List<Vector3> Locations;

	public List<Quaternion> Rotations;

	public MocapObject()
	{
		Locations = new List<Vector3>();
		Rotations = new List<Quaternion>();
	}
}
