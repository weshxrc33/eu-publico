// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBatchCombineRenderRepItem // TypeDefIndex: 13935
{

	// Fields
	public const int PROP_ID_RESUUID = -366000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResUUIDChangeEvent; // 0x18
	[CompilerGenerated]
	private string <ResUUID>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string ResUUID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAE5B0 Offset: 0x6EAE5B0 VA: 0x6EAE5B0
	public string get_ResUUID() { }

	[CompilerGenerated]
	// RVA: 0x6EAE5B8 Offset: 0x6EAE5B8 VA: 0x6EAE5B8
	private void set_ResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EAE5C0 Offset: 0x6EAE5C0 VA: 0x6EAE5C0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAE5C8 Offset: 0x6EAE5C8 VA: 0x6EAE5C8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAE5D0 Offset: 0x6EAE5D0 VA: 0x6EAE5D0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAE74C Offset: 0x6EAE74C VA: 0x6EAE74C
	public void OnDestroy() { }

	// RVA: 0x6EAE844 Offset: 0x6EAE844 VA: 0x6EAE844
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
