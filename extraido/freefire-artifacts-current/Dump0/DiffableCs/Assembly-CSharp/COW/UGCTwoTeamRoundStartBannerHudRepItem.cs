// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTwoTeamRoundStartBannerHudRepItem // TypeDefIndex: 14153
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1012000;
	public const int PROP_ID_LOCSWITCH = -1012001;
	public const int PROP_ID_ROUNDNUMLOCKEY = -1012002;
	public const int PROP_ID_ROUNDNUMLOCKEY_PARAMS = -1012003;
	public const int PROP_ID_DESCTEXT = -1012004;
	public const int PROP_ID_LEFTCOLOR = -1012005;
	public const int PROP_ID_RIGHTCOLOR = -1012006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnRoundNumLocKeyChangeEvent; // 0x28
	public Action<List<object>> OnRoundNumLocKey_ParamsChangeEvent; // 0x30
	public Action<string> OnDescTextChangeEvent; // 0x38
	public Action<int> OnLeftColorChangeEvent; // 0x40
	public Action<int> OnRightColorChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x51
	[CompilerGenerated]
	private string <RoundNumLocKey>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<object> <RoundNumLocKey_Params>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <DescText>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <LeftColor>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <RightColor>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string RoundNumLocKey { get; set; }
	public List<object> RoundNumLocKey_Params { get; set; }
	public string DescText { get; set; }
	public int LeftColor { get; set; }
	public int RightColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AECC0 Offset: 0x77AECC0 VA: 0x77AECC0
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AECC8 Offset: 0x77AECC8 VA: 0x77AECC8
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AECD0 Offset: 0x77AECD0 VA: 0x77AECD0
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77AECD8 Offset: 0x77AECD8 VA: 0x77AECD8
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AECE0 Offset: 0x77AECE0 VA: 0x77AECE0
	public string get_RoundNumLocKey() { }

	[CompilerGenerated]
	// RVA: 0x77AECE8 Offset: 0x77AECE8 VA: 0x77AECE8
	private void set_RoundNumLocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AECF0 Offset: 0x77AECF0 VA: 0x77AECF0
	public List<object> get_RoundNumLocKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x77AECF8 Offset: 0x77AECF8 VA: 0x77AECF8
	private void set_RoundNumLocKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AED00 Offset: 0x77AED00 VA: 0x77AED00
	public string get_DescText() { }

	[CompilerGenerated]
	// RVA: 0x77AED08 Offset: 0x77AED08 VA: 0x77AED08
	private void set_DescText(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AED10 Offset: 0x77AED10 VA: 0x77AED10
	public int get_LeftColor() { }

	[CompilerGenerated]
	// RVA: 0x77AED18 Offset: 0x77AED18 VA: 0x77AED18
	private void set_LeftColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AED20 Offset: 0x77AED20 VA: 0x77AED20
	public int get_RightColor() { }

	[CompilerGenerated]
	// RVA: 0x77AED28 Offset: 0x77AED28 VA: 0x77AED28
	private void set_RightColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AED30 Offset: 0x77AED30 VA: 0x77AED30
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AED38 Offset: 0x77AED38 VA: 0x77AED38
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AED40 Offset: 0x77AED40 VA: 0x77AED40
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AEFB4 Offset: 0x77AEFB4 VA: 0x77AEFB4
	public void OnDestroy() { }

	// RVA: 0x77AF10C Offset: 0x77AF10C VA: 0x77AF10C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
