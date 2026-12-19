// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRoundNumHudRepItem // TypeDefIndex: 14103
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1020000;
	public const int PROP_ID_LOCSWITCH = -1020001;
	public const int PROP_ID_TEXTKEY = -1020002;
	public const int PROP_ID_TEXTKEY_PARAMS = -1020003;
	public const int PROP_ID_THEMECOLOR = -1020004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<string> OnTextKeyChangeEvent; // 0x28
	public Action<List<object>> OnTextKey_ParamsChangeEvent; // 0x30
	public Action<int> OnThemeColorChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x40
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x41
	[CompilerGenerated]
	private string <TextKey>k__BackingField; // 0x48
	[CompilerGenerated]
	private List<object> <TextKey_Params>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <ThemeColor>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public string TextKey { get; set; }
	public List<object> TextKey_Params { get; set; }
	public int ThemeColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7799C9C Offset: 0x7799C9C VA: 0x7799C9C
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x7799CA4 Offset: 0x7799CA4 VA: 0x7799CA4
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7799CAC Offset: 0x7799CAC VA: 0x7799CAC
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x7799CB4 Offset: 0x7799CB4 VA: 0x7799CB4
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7799CBC Offset: 0x7799CBC VA: 0x7799CBC
	public string get_TextKey() { }

	[CompilerGenerated]
	// RVA: 0x7799CC4 Offset: 0x7799CC4 VA: 0x7799CC4
	private void set_TextKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x7799CCC Offset: 0x7799CCC VA: 0x7799CCC
	public List<object> get_TextKey_Params() { }

	[CompilerGenerated]
	// RVA: 0x7799CD4 Offset: 0x7799CD4 VA: 0x7799CD4
	private void set_TextKey_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7799CDC Offset: 0x7799CDC VA: 0x7799CDC
	public int get_ThemeColor() { }

	[CompilerGenerated]
	// RVA: 0x7799CE4 Offset: 0x7799CE4 VA: 0x7799CE4
	private void set_ThemeColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x7799CEC Offset: 0x7799CEC VA: 0x7799CEC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7799CF4 Offset: 0x7799CF4 VA: 0x7799CF4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7799CFC Offset: 0x7799CFC VA: 0x7799CFC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7799F18 Offset: 0x7799F18 VA: 0x7799F18
	public void OnDestroy() { }

	// RVA: 0x779A050 Offset: 0x779A050 VA: 0x779A050
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
