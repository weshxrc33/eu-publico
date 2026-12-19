// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayablePosFollowRepItem // TypeDefIndex: 14074
{

	// Fields
	public const int PROP_ID_SELFENTITY = -212000;
	public const int PROP_ID_TARGETENTITY = -212001;
	public const int PROP_ID_OFFSET = -212002;
	public const int PROP_ID_COORDINATETYPE = -212003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSelfEntityChangeEvent; // 0x18
	public Action<string> OnTargetEntityChangeEvent; // 0x20
	public Action<Vector3> OnOffsetChangeEvent; // 0x28
	public Action<int> OnCoordinateTypeChangeEvent; // 0x30
	[CompilerGenerated]
	private string <SelfEntity>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x40
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <CoordinateType>k__BackingField; // 0x54
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public string SelfEntity { get; set; }
	public string TargetEntity { get; set; }
	public Vector3 Offset { get; set; }
	public int CoordinateType { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777B4A8 Offset: 0x777B4A8 VA: 0x777B4A8
	public string get_SelfEntity() { }

	[CompilerGenerated]
	// RVA: 0x777B4B0 Offset: 0x777B4B0 VA: 0x777B4B0
	private void set_SelfEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777B4B8 Offset: 0x777B4B8 VA: 0x777B4B8
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x777B4C0 Offset: 0x777B4C0 VA: 0x777B4C0
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777B4C8 Offset: 0x777B4C8 VA: 0x777B4C8
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x777B4D4 Offset: 0x777B4D4 VA: 0x777B4D4
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777B4E0 Offset: 0x777B4E0 VA: 0x777B4E0
	public int get_CoordinateType() { }

	[CompilerGenerated]
	// RVA: 0x777B4E8 Offset: 0x777B4E8 VA: 0x777B4E8
	private void set_CoordinateType(int value) { }

	[CompilerGenerated]
	// RVA: 0x777B4F0 Offset: 0x777B4F0 VA: 0x777B4F0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777B4F8 Offset: 0x777B4F8 VA: 0x777B4F8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777B500 Offset: 0x777B500 VA: 0x777B500
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777B6FC Offset: 0x777B6FC VA: 0x777B6FC
	public void OnDestroy() { }

	// RVA: 0x777B824 Offset: 0x777B824 VA: 0x777B824
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
