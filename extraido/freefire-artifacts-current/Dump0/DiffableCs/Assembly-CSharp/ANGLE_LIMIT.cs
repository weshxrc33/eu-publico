// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ANGLE_LIMIT // TypeDefIndex: 586
{

	// Fields
	public Transform BaseAxis_1; // 0x10
	[Tooltip("基軸２つ目...２つ目の基軸を設定すると、１つ目と２つ目の両方を合成した姿勢を基軸にする。
2nd Axis ... If 2nd Axis is set, the posture will be a combination of both the first axis and the second axis as basic axis.")]
	public Transform BaseAxis_2; // 0x18
	[Range(0, 1)]
	public float BaseAxisTwoSettingsRate; // 0x20
	public float BoneBlendRate; // 0x24
	public bool PivotLimitUseFlag; // 0x28
	public float PivotLimitRotOffset; // 0x2C
	public bool DBG_PivotLimitDispFlag; // 0x30
	[Range(-89, 0)]
	public float Y_AngleMin; // 0x34
	[Range(0, 89)]
	public float Y_AngleMax; // 0x38
	[Range(-89, 0)]
	public float Z_AngleMin; // 0x3C
	[Range(0, 89)]
	public float Z_AngleMax; // 0x40
	public HangManager.LANGUAGE_TYPE LanguageType; // 0x44

	// Methods

	// RVA: 0x4B29FA4 Offset: 0x4B29FA4 VA: 0x4B29FA4
	public void .ctor() { }
}
