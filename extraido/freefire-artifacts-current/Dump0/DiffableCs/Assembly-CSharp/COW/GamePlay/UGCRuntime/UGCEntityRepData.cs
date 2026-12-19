// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCEntityRepData : IUGCObjectPoolItem // TypeDefIndex: 38217
{

	// Fields
	[CompilerGenerated]
	private string <EntityID>k__BackingField; // 0x10
	[CompilerGenerated]
	private Dictionary<long, UGCEntityRepDataItem> <RepItem>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <ArchTypeID>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <SyncSubLevelID>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <Attribute>k__BackingField; // 0x2C
	[CompilerGenerated]
	private bool <IsRemote>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsEnableClientModify>k__BackingField; // 0x31

	// Properties
	public string EntityID { get; set; }
	public Dictionary<long, UGCEntityRepDataItem> RepItem { get; set; }
	public string ArchTypeID { get; set; }
	public int SyncSubLevelID { get; set; }
	public uint Attribute { get; set; }
	public bool IsRemote { get; set; }
	public bool IsEnableClientModify { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6ED6478 Offset: 0x6ED6478 VA: 0x6ED6478
	public string get_EntityID() { }

	[CompilerGenerated]
	// RVA: 0x6ED6480 Offset: 0x6ED6480 VA: 0x6ED6480
	public void set_EntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6ED6488 Offset: 0x6ED6488 VA: 0x6ED6488
	public Dictionary<long, UGCEntityRepDataItem> get_RepItem() { }

	[CompilerGenerated]
	// RVA: 0x6ED6490 Offset: 0x6ED6490 VA: 0x6ED6490
	public void set_RepItem(Dictionary<long, UGCEntityRepDataItem> value) { }

	[CompilerGenerated]
	// RVA: 0x6ED6498 Offset: 0x6ED6498 VA: 0x6ED6498
	public string get_ArchTypeID() { }

	[CompilerGenerated]
	// RVA: 0x6ED64A0 Offset: 0x6ED64A0 VA: 0x6ED64A0
	public void set_ArchTypeID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6ED64A8 Offset: 0x6ED64A8 VA: 0x6ED64A8
	public int get_SyncSubLevelID() { }

	[CompilerGenerated]
	// RVA: 0x6ED64B0 Offset: 0x6ED64B0 VA: 0x6ED64B0
	public void set_SyncSubLevelID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6ED64B8 Offset: 0x6ED64B8 VA: 0x6ED64B8
	public uint get_Attribute() { }

	[CompilerGenerated]
	// RVA: 0x6ED64C0 Offset: 0x6ED64C0 VA: 0x6ED64C0
	public void set_Attribute(uint value) { }

	[CompilerGenerated]
	// RVA: 0x6ED64C8 Offset: 0x6ED64C8 VA: 0x6ED64C8
	public bool get_IsRemote() { }

	[CompilerGenerated]
	// RVA: 0x6ED64D0 Offset: 0x6ED64D0 VA: 0x6ED64D0
	public void set_IsRemote(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6ED64D8 Offset: 0x6ED64D8 VA: 0x6ED64D8
	public bool get_IsEnableClientModify() { }

	[CompilerGenerated]
	// RVA: 0x6ED64E0 Offset: 0x6ED64E0 VA: 0x6ED64E0
	public void set_IsEnableClientModify(bool value) { }

	// RVA: 0x6ED64E8 Offset: 0x6ED64E8 VA: 0x6ED64E8
	public void .ctor() { }

	// RVA: 0x6ED6574 Offset: 0x6ED6574 VA: 0x6ED6574
	public UGCEntityRepData Create(UGCRuntime runtime, string entityID, string archTypeID, int syncSubLevelID, List<UGCComponentProp> entityDefData, bool isRemote) { }

	// RVA: 0x6ED6A84 Offset: 0x6ED6A84 VA: 0x6ED6A84
	public bool HasAttribute(HINNLBGCGLN keyword) { }

	// RVA: 0x6ED6AF4 Offset: 0x6ED6AF4 VA: 0x6ED6AF4 Slot: 4
	public void Reset() { }
}
