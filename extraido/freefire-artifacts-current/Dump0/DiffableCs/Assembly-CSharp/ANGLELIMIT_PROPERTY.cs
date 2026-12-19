// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ANGLELIMIT_PROPERTY // TypeDefIndex: 596
{

	// Fields
	public string BaseAxis_1; // 0x10
	public string BaseAxis_1_Parent; // 0x18
	public Quaternion BaseAxis_1_quaternion; // 0x20
	[Tooltip("2nd Axis ... If 2nd Axis is set, the posture will be a combination of both the first axis and the second axis as basic axis.")]
	public string BaseAxis_2; // 0x30
	public string BaseAxis_2_Parent; // 0x38
	public Quaternion BaseAxis_2_quaternion; // 0x40
	[Range(0, 1)]
	public float BaseAxisTwoSettingsRate; // 0x50
	public float BoneBlendRate; // 0x54
	public bool PivotLimitUseFlag; // 0x58
	public float PivotLimitRotOffset; // 0x5C
	public bool DBG_PivotLimitDispFlag; // 0x60
	[Range(-89, 0)]
	public float Y_AngleMin; // 0x64
	[Range(0, 89)]
	public float Y_AngleMax; // 0x68
	[Range(-89, 0)]
	public float Z_AngleMin; // 0x6C
	[Range(0, 89)]
	public float Z_AngleMax; // 0x70

	// Methods

	// RVA: 0x54E5F20 Offset: 0x54E5F20 VA: 0x54E5F20
	public void .ctor() { }
}
