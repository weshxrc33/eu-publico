// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMiniMapBitRepItem // TypeDefIndex: 14049
{

	// Fields
	public const int PROP_ID_TARGET = -278000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetChangeEvent; // 0x18
	[CompilerGenerated]
	private string <Target>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string Target { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7256160 Offset: 0x7256160 VA: 0x7256160
	public string get_Target() { }

	[CompilerGenerated]
	// RVA: 0x7256168 Offset: 0x7256168 VA: 0x7256168
	private void set_Target(string value) { }

	[CompilerGenerated]
	// RVA: 0x7256170 Offset: 0x7256170 VA: 0x7256170
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7256178 Offset: 0x7256178 VA: 0x7256178
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7256180 Offset: 0x7256180 VA: 0x7256180
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72562FC Offset: 0x72562FC VA: 0x72562FC
	public void OnDestroy() { }

	// RVA: 0x72563F4 Offset: 0x72563F4 VA: 0x72563F4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
