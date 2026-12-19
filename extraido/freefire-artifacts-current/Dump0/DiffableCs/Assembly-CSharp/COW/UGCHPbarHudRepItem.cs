// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHPbarHudRepItem // TypeDefIndex: 13998
{

	// Fields
	public const int PROP_ID_OPENSTATE = -126000;
	public const int PROP_ID_OBJECTNAME = -126001;
	public const int PROP_ID_CURRENTVALUE = -126002;
	public const int PROP_ID_MAXVALUE = -126003;
	public const int PROP_ID_OFFSET = -126004;
	public const int PROP_ID_LENGTH = -126005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnObjectNameChangeEvent; // 0x20
	public Action<int> OnCurrentValueChangeEvent; // 0x28
	public Action<int> OnMaxValueChangeEvent; // 0x30
	public Action<Vector3> OnOffsetChangeEvent; // 0x38
	public Action<int> OnLengthChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <ObjectName>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <CurrentValue>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <MaxValue>k__BackingField; // 0x5C
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x6C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public bool OpenState { get; set; }
	public string ObjectName { get; set; }
	public int CurrentValue { get; set; }
	public int MaxValue { get; set; }
	public Vector3 Offset { get; set; }
	public int Length { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712A7D4 Offset: 0x712A7D4 VA: 0x712A7D4
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x712A7DC Offset: 0x712A7DC VA: 0x712A7DC
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712A7E4 Offset: 0x712A7E4 VA: 0x712A7E4
	public string get_ObjectName() { }

	[CompilerGenerated]
	// RVA: 0x712A7EC Offset: 0x712A7EC VA: 0x712A7EC
	private void set_ObjectName(string value) { }

	[CompilerGenerated]
	// RVA: 0x712A7F4 Offset: 0x712A7F4 VA: 0x712A7F4
	public int get_CurrentValue() { }

	[CompilerGenerated]
	// RVA: 0x712A7FC Offset: 0x712A7FC VA: 0x712A7FC
	private void set_CurrentValue(int value) { }

	[CompilerGenerated]
	// RVA: 0x712A804 Offset: 0x712A804 VA: 0x712A804
	public int get_MaxValue() { }

	[CompilerGenerated]
	// RVA: 0x712A80C Offset: 0x712A80C VA: 0x712A80C
	private void set_MaxValue(int value) { }

	[CompilerGenerated]
	// RVA: 0x712A814 Offset: 0x712A814 VA: 0x712A814
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x712A820 Offset: 0x712A820 VA: 0x712A820
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712A82C Offset: 0x712A82C VA: 0x712A82C
	public int get_Length() { }

	[CompilerGenerated]
	// RVA: 0x712A834 Offset: 0x712A834 VA: 0x712A834
	private void set_Length(int value) { }

	[CompilerGenerated]
	// RVA: 0x712A83C Offset: 0x712A83C VA: 0x712A83C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712A844 Offset: 0x712A844 VA: 0x712A844
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712A84C Offset: 0x712A84C VA: 0x712A84C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712AA80 Offset: 0x712AA80 VA: 0x712AA80
	public void OnDestroy() { }

	// RVA: 0x712ABC8 Offset: 0x712ABC8 VA: 0x712ABC8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
