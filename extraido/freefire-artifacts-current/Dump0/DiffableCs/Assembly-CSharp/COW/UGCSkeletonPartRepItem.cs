// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkeletonPartRepItem // TypeDefIndex: 14114
{

	// Fields
	public const int PROP_ID_BONESCALE = -275000;
	public const int PROP_ID_BONEPOSITION = -275001;
	public const int PROP_ID_BONEROTATION = -275002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Vector3> OnBoneScaleChangeEvent; // 0x18
	public Action<Vector3> OnBonePositionChangeEvent; // 0x20
	public Action<Vector3> OnBoneRotationChangeEvent; // 0x28
	[CompilerGenerated]
	private Vector3 <BoneScale>k__BackingField; // 0x30
	[CompilerGenerated]
	private Vector3 <BonePosition>k__BackingField; // 0x3C
	[CompilerGenerated]
	private Vector3 <BoneRotation>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public Vector3 BoneScale { get; set; }
	public Vector3 BonePosition { get; set; }
	public Vector3 BoneRotation { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779E118 Offset: 0x779E118 VA: 0x779E118
	public Vector3 get_BoneScale() { }

	[CompilerGenerated]
	// RVA: 0x779E124 Offset: 0x779E124 VA: 0x779E124
	private void set_BoneScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779E130 Offset: 0x779E130 VA: 0x779E130
	public Vector3 get_BonePosition() { }

	[CompilerGenerated]
	// RVA: 0x779E13C Offset: 0x779E13C VA: 0x779E13C
	private void set_BonePosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779E148 Offset: 0x779E148 VA: 0x779E148
	public Vector3 get_BoneRotation() { }

	[CompilerGenerated]
	// RVA: 0x779E154 Offset: 0x779E154 VA: 0x779E154
	private void set_BoneRotation(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779E160 Offset: 0x779E160 VA: 0x779E160
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779E168 Offset: 0x779E168 VA: 0x779E168
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779E170 Offset: 0x779E170 VA: 0x779E170
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779E330 Offset: 0x779E330 VA: 0x779E330
	public void OnDestroy() { }

	// RVA: 0x779E448 Offset: 0x779E448 VA: 0x779E448
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
