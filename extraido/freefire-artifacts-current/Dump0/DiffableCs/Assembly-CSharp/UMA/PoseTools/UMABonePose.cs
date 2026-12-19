// Dll : Assembly-CSharp.dll
// Namespace: UMA.PoseTools
[Serializable]
public class UMABonePose : ScriptableObject // TypeDefIndex: 1172
{

	// Fields
	public UMABonePose.PoseBone[] poses; // 0x18
	public UMABonePose[] tweenPoses; // 0x20
	public float[] tweenWeights; // 0x28

	// Methods

	// RVA: 0x1BC4604 Offset: 0x1BC4604 VA: 0x1BC4604
	private void Reset() { }

	// RVA: 0x1BC4668 Offset: 0x1BC4668 VA: 0x1BC4668
	private void OnEnable() { }

	// RVA: 0x1BC4730 Offset: 0x1BC4730 VA: 0x1BC4730
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PoseBone // TypeDefIndex: 1171
{

	// Fields
	public string bone; // 0x10
	public int hash; // 0x18
	public Vector3 position; // 0x1C
	public Quaternion rotation; // 0x28
	public Vector3 scale; // 0x38

	// Methods

	// RVA: 0x1BC4738 Offset: 0x1BC4738 VA: 0x1BC4738
	public void .ctor() { }
}
