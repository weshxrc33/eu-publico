// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableLookAtRepItem // TypeDefIndex: 14073
{

	// Fields
	public const int PROP_ID_SELFENTITY = -213000;
	public const int PROP_ID_TARGETENTITY = -213001;
	public const int PROP_ID_OFFSET = -213002;
	public const int PROP_ID_COORDINATETYPE = -213003;
	public const int PROP_ID_FORCESYNCVALUE = -213004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSelfEntityChangeEvent; // 0x18
	public Action<string> OnTargetEntityChangeEvent; // 0x20
	public Action<Vector3> OnOffsetChangeEvent; // 0x28
	public Action<int> OnCoordinateTypeChangeEvent; // 0x30
	public Action<Vector3> OnForceSyncValueChangeEvent; // 0x38
	[CompilerGenerated]
	private string <SelfEntity>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <CoordinateType>k__BackingField; // 0x5C
	[CompilerGenerated]
	private Vector3 <ForceSyncValue>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public string SelfEntity { get; set; }
	public string TargetEntity { get; set; }
	public Vector3 Offset { get; set; }
	public int CoordinateType { get; set; }
	public Vector3 ForceSyncValue { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777AEE4 Offset: 0x777AEE4 VA: 0x777AEE4
	public string get_SelfEntity() { }

	[CompilerGenerated]
	// RVA: 0x777AEEC Offset: 0x777AEEC VA: 0x777AEEC
	private void set_SelfEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777AEF4 Offset: 0x777AEF4 VA: 0x777AEF4
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x777AEFC Offset: 0x777AEFC VA: 0x777AEFC
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777AF04 Offset: 0x777AF04 VA: 0x777AF04
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x777AF10 Offset: 0x777AF10 VA: 0x777AF10
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777AF1C Offset: 0x777AF1C VA: 0x777AF1C
	public int get_CoordinateType() { }

	[CompilerGenerated]
	// RVA: 0x777AF24 Offset: 0x777AF24 VA: 0x777AF24
	private void set_CoordinateType(int value) { }

	[CompilerGenerated]
	// RVA: 0x777AF2C Offset: 0x777AF2C VA: 0x777AF2C
	public Vector3 get_ForceSyncValue() { }

	[CompilerGenerated]
	// RVA: 0x777AF38 Offset: 0x777AF38 VA: 0x777AF38
	private void set_ForceSyncValue(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777AF44 Offset: 0x777AF44 VA: 0x777AF44
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777AF4C Offset: 0x777AF4C VA: 0x777AF4C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777AF54 Offset: 0x777AF54 VA: 0x777AF54
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777B178 Offset: 0x777B178 VA: 0x777B178
	public void OnDestroy() { }

	// RVA: 0x777B2B0 Offset: 0x777B2B0 VA: 0x777B2B0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
