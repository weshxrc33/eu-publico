// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableRelativeFrameRepItem // TypeDefIndex: 14075
{

	// Fields
	public const int PROP_ID_TARGETENTITY = -347000;
	public const int PROP_ID_PROPID = -347001;
	public const int PROP_ID_DELTA = -347002;
	public const int PROP_ID_SWITCH = -347003;
	public const int PROP_ID_STARTTICKCOUNT = -347005;
	public const int PROP_ID_DELTAVALUE = -347006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTargetEntityChangeEvent; // 0x18
	public Action<long> OnPropIDChangeEvent; // 0x20
	public Action<List<object>> OnDeltaChangeEvent; // 0x28
	public Action<bool> OnSwitchChangeEvent; // 0x30
	public Action<int> OnStartTickCountChangeEvent; // 0x38
	public Action<object> OnDeltaValueChangeEvent; // 0x40
	[CompilerGenerated]
	private string <TargetEntity>k__BackingField; // 0x48
	[CompilerGenerated]
	private long <PropID>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <Delta>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <Switch>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <StartTickCount>k__BackingField; // 0x64
	[CompilerGenerated]
	private object <DeltaValue>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public string TargetEntity { get; set; }
	public long PropID { get; set; }
	public List<object> Delta { get; set; }
	public bool Switch { get; set; }
	public int StartTickCount { get; set; }
	public object DeltaValue { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777B9EC Offset: 0x777B9EC VA: 0x777B9EC
	public string get_TargetEntity() { }

	[CompilerGenerated]
	// RVA: 0x777B9F4 Offset: 0x777B9F4 VA: 0x777B9F4
	private void set_TargetEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777B9FC Offset: 0x777B9FC VA: 0x777B9FC
	public long get_PropID() { }

	[CompilerGenerated]
	// RVA: 0x777BA04 Offset: 0x777BA04 VA: 0x777BA04
	private void set_PropID(long value) { }

	[CompilerGenerated]
	// RVA: 0x777BA0C Offset: 0x777BA0C VA: 0x777BA0C
	public List<object> get_Delta() { }

	[CompilerGenerated]
	// RVA: 0x777BA14 Offset: 0x777BA14 VA: 0x777BA14
	private void set_Delta(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777BA1C Offset: 0x777BA1C VA: 0x777BA1C
	public bool get_Switch() { }

	[CompilerGenerated]
	// RVA: 0x777BA24 Offset: 0x777BA24 VA: 0x777BA24
	private void set_Switch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777BA2C Offset: 0x777BA2C VA: 0x777BA2C
	public int get_StartTickCount() { }

	[CompilerGenerated]
	// RVA: 0x777BA34 Offset: 0x777BA34 VA: 0x777BA34
	private void set_StartTickCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x777BA3C Offset: 0x777BA3C VA: 0x777BA3C
	public object get_DeltaValue() { }

	[CompilerGenerated]
	// RVA: 0x777BA44 Offset: 0x777BA44 VA: 0x777BA44
	private void set_DeltaValue(object value) { }

	[CompilerGenerated]
	// RVA: 0x777BA4C Offset: 0x777BA4C VA: 0x777BA4C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777BA54 Offset: 0x777BA54 VA: 0x777BA54
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777BA5C Offset: 0x777BA5C VA: 0x777BA5C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777BCBC Offset: 0x777BCBC VA: 0x777BCBC
	public void OnDestroy() { }

	// RVA: 0x777BE04 Offset: 0x777BE04 VA: 0x777BE04
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
