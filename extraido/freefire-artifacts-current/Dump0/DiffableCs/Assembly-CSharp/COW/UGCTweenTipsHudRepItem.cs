// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTweenTipsHudRepItem // TypeDefIndex: 14144
{

	// Fields
	public const int PROP_ID_LOCSWITCH = -1032000;
	public const int PROP_ID_EVENTTIPSTYPE = -1032001;
	public const int PROP_ID_DESCRIPTION = -1032002;
	public const int PROP_ID_PARAMS = -1032003;
	public const int PROP_ID_OPENSTATE = -1032004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnLocSwitchChangeEvent; // 0x18
	public Action<int> OnEventTipsTypeChangeEvent; // 0x20
	public Action<string> OnDescriptionChangeEvent; // 0x28
	public Action<List<object>> OnParamsChangeEvent; // 0x30
	public Action<bool> OnOpenStateChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <EventTipsType>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <Description>k__BackingField; // 0x48
	[CompilerGenerated]
	private List<object> <Params>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool LocSwitch { get; set; }
	public int EventTipsType { get; set; }
	public string Description { get; set; }
	public List<object> Params { get; set; }
	public bool OpenState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AA6FC Offset: 0x77AA6FC VA: 0x77AA6FC
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77AA704 Offset: 0x77AA704 VA: 0x77AA704
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AA70C Offset: 0x77AA70C VA: 0x77AA70C
	public int get_EventTipsType() { }

	[CompilerGenerated]
	// RVA: 0x77AA714 Offset: 0x77AA714 VA: 0x77AA714
	private void set_EventTipsType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AA71C Offset: 0x77AA71C VA: 0x77AA71C
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x77AA724 Offset: 0x77AA724 VA: 0x77AA724
	private void set_Description(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AA72C Offset: 0x77AA72C VA: 0x77AA72C
	public List<object> get_Params() { }

	[CompilerGenerated]
	// RVA: 0x77AA734 Offset: 0x77AA734 VA: 0x77AA734
	private void set_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AA73C Offset: 0x77AA73C VA: 0x77AA73C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AA744 Offset: 0x77AA744 VA: 0x77AA744
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AA74C Offset: 0x77AA74C VA: 0x77AA74C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AA754 Offset: 0x77AA754 VA: 0x77AA754
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AA75C Offset: 0x77AA75C VA: 0x77AA75C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AA978 Offset: 0x77AA978 VA: 0x77AA978
	public void OnDestroy() { }

	// RVA: 0x77AAAB0 Offset: 0x77AAAB0 VA: 0x77AAAB0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
