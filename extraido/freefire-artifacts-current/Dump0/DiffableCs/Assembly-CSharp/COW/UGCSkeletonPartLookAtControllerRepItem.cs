// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkeletonPartLookAtControllerRepItem // TypeDefIndex: 14113
{

	// Fields
	public const int PROP_ID_CONTROLBONE = -448000;
	public const int PROP_ID_LOOKAT = -448001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnControlBoneChangeEvent; // 0x18
	public Action<string> OnLookAtChangeEvent; // 0x20
	[CompilerGenerated]
	private string <ControlBone>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <LookAt>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string ControlBone { get; set; }
	public string LookAt { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779DCD4 Offset: 0x779DCD4 VA: 0x779DCD4
	public string get_ControlBone() { }

	[CompilerGenerated]
	// RVA: 0x779DCDC Offset: 0x779DCDC VA: 0x779DCDC
	private void set_ControlBone(string value) { }

	[CompilerGenerated]
	// RVA: 0x779DCE4 Offset: 0x779DCE4 VA: 0x779DCE4
	public string get_LookAt() { }

	[CompilerGenerated]
	// RVA: 0x779DCEC Offset: 0x779DCEC VA: 0x779DCEC
	private void set_LookAt(string value) { }

	[CompilerGenerated]
	// RVA: 0x779DCF4 Offset: 0x779DCF4 VA: 0x779DCF4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779DCFC Offset: 0x779DCFC VA: 0x779DCFC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779DD04 Offset: 0x779DD04 VA: 0x779DD04
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779DEC0 Offset: 0x779DEC0 VA: 0x779DEC0
	public void OnDestroy() { }

	// RVA: 0x779DFC8 Offset: 0x779DFC8 VA: 0x779DFC8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
