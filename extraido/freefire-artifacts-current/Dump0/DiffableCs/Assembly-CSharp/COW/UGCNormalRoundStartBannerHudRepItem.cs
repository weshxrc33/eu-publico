// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCNormalRoundStartBannerHudRepItem // TypeDefIndex: 14060
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1013000;
	public const int PROP_ID_LOCSWITCH = -1013001;
	public const int PROP_ID_ROUNDNUMLOCKEY = -1013002;
	public const int PROP_ID_ROUNDNUMLOCKEY_PARAMS = -1013003;
	public const int PROP_ID_DESCTEXT = -1013004;
	public const int PROP_ID_THEMECOLOR = -1013005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnRoundNumLocKeyChangeEvent; // 0x28
	public Action<List<object>> OnRoundNumLocKey_ParamsChangeEvent; // 0x30
	public Action<string> OnDescTextChangeEvent; // 0x38
	public Action<int> OnThemeColorChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x49
	[CompilerGenerated]
	private string <RoundNumLocKey>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <RoundNumLocKey_Params>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <DescText>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <ThemeColor>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string RoundNumLocKey { get; set; }
	public List<object> RoundNumLocKey_Params { get; set; }
	public string DescText { get; set; }
	public int ThemeColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7776A50 Offset: 0x7776A50 VA: 0x7776A50
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7776A58 Offset: 0x7776A58 VA: 0x7776A58
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7776A60 Offset: 0x7776A60 VA: 0x7776A60
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x7776A68 Offset: 0x7776A68 VA: 0x7776A68
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7776A70 Offset: 0x7776A70 VA: 0x7776A70
	public string get_RoundNumLocKey() { }

	[CompilerGenerated]
	// RVA: 0x7776A78 Offset: 0x7776A78 VA: 0x7776A78
	private void set_RoundNumLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x7776A80 Offset: 0x7776A80 VA: 0x7776A80
	public List<object> get_RoundNumLocKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x7776A88 Offset: 0x7776A88 VA: 0x7776A88
	private void set_RoundNumLocKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7776A90 Offset: 0x7776A90 VA: 0x7776A90
	public string get_DescText() { }

	[CompilerGenerated]
	// RVA: 0x7776A98 Offset: 0x7776A98 VA: 0x7776A98
	private void set_DescText(string value) { }

	[CompilerGenerated]
	// RVA: 0x7776AA0 Offset: 0x7776AA0 VA: 0x7776AA0
	public int get_ThemeColor() { }

	[CompilerGenerated]
	// RVA: 0x7776AA8 Offset: 0x7776AA8 VA: 0x7776AA8
	private void set_ThemeColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x7776AB0 Offset: 0x7776AB0 VA: 0x7776AB0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7776AB8 Offset: 0x7776AB8 VA: 0x7776AB8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7776AC0 Offset: 0x7776AC0 VA: 0x7776AC0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7776D10 Offset: 0x7776D10 VA: 0x7776D10
	public void OnDestroy() { }

	// RVA: 0x7776E58 Offset: 0x7776E58 VA: 0x7776E58
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
