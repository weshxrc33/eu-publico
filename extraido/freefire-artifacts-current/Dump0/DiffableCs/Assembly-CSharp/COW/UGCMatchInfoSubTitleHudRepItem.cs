// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMatchInfoSubTitleHudRepItem // TypeDefIndex: 14046
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1022000;
	public const int PROP_ID_LOCSWITCH = -1022001;
	public const int PROP_ID_TEXTKEY = -1022002;
	public const int PROP_ID_TEXTKEY_PARAMS = -1022003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnTextKeyChangeEvent; // 0x28
	public Action<List<object>> OnTextKey_ParamsChangeEvent; // 0x30
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x39
	[CompilerGenerated]
	private string <TextKey>k__BackingField; // 0x40
	[CompilerGenerated]
	private List<object> <TextKey_Params>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string TextKey { get; set; }
	public List<object> TextKey_Params { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72552BC Offset: 0x72552BC VA: 0x72552BC
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x72552C4 Offset: 0x72552C4 VA: 0x72552C4
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72552CC Offset: 0x72552CC VA: 0x72552CC
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x72552D4 Offset: 0x72552D4 VA: 0x72552D4
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72552DC Offset: 0x72552DC VA: 0x72552DC
	public string get_TextKey() { }

	[CompilerGenerated]
	// RVA: 0x72552E4 Offset: 0x72552E4 VA: 0x72552E4
	private void set_TextKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x72552EC Offset: 0x72552EC VA: 0x72552EC
	public List<object> get_TextKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x72552F4 Offset: 0x72552F4 VA: 0x72552F4
	private void set_TextKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72552FC Offset: 0x72552FC VA: 0x72552FC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7255304 Offset: 0x7255304 VA: 0x7255304
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725530C Offset: 0x725530C VA: 0x725530C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7255510 Offset: 0x7255510 VA: 0x7255510
	public void OnDestroy() { }

	// RVA: 0x7255638 Offset: 0x7255638 VA: 0x7255638
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
