// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTitleBannerHudRepItem // TypeDefIndex: 14138
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1043000;
	public const int PROP_ID_LOCSWITCH = -1043001;
	public const int PROP_ID_LOCALPOSITION = -1043002;
	public const int PROP_ID_FONTSIZE = -1043003;
	public const int PROP_ID_COLOR = -1043004;
	public const int PROP_ID_LABELKEY = -1043005;
	public const int PROP_ID_LABELPARAMS = -1043006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<Vector3> OnLocalPositionChangeEvent; // 0x28
	public Action<int> OnFontSizeChangeEvent; // 0x30
	public Action<int> OnColorChangeEvent; // 0x38
	public Action<string> OnLabelKeyChangeEvent; // 0x40
	public Action<List<object>> OnLabelParamsChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x51
	[CompilerGenerated]
	private Vector3 <LocalPosition>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x64
	[CompilerGenerated]
	private string <LabelKey>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <LabelParams>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public Vector3 LocalPosition { get; set; }
	public int FontSize { get; set; }
	public int Color { get; set; }
	public string LabelKey { get; set; }
	public List<object> LabelParams { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A7D98 Offset: 0x77A7D98 VA: 0x77A7D98
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77A7DA0 Offset: 0x77A7DA0 VA: 0x77A7DA0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A7DA8 Offset: 0x77A7DA8 VA: 0x77A7DA8
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A7DB0 Offset: 0x77A7DB0 VA: 0x77A7DB0
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A7DB8 Offset: 0x77A7DB8 VA: 0x77A7DB8
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A7DC4 Offset: 0x77A7DC4 VA: 0x77A7DC4
	private void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A7DD0 Offset: 0x77A7DD0 VA: 0x77A7DD0
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x77A7DD8 Offset: 0x77A7DD8 VA: 0x77A7DD8
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A7DE0 Offset: 0x77A7DE0 VA: 0x77A7DE0
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x77A7DE8 Offset: 0x77A7DE8 VA: 0x77A7DE8
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A7DF0 Offset: 0x77A7DF0 VA: 0x77A7DF0
	public string get_LabelKey() { }

	[CompilerGenerated]
	// RVA: 0x77A7DF8 Offset: 0x77A7DF8 VA: 0x77A7DF8
	private void set_LabelKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A7E00 Offset: 0x77A7E00 VA: 0x77A7E00
	public List<object> get_LabelParams() { }

	[CompilerGenerated]
	// RVA: 0x77A7E08 Offset: 0x77A7E08 VA: 0x77A7E08
	private void set_LabelParams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A7E10 Offset: 0x77A7E10 VA: 0x77A7E10
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A7E18 Offset: 0x77A7E18 VA: 0x77A7E18
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A7E20 Offset: 0x77A7E20 VA: 0x77A7E20
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A8094 Offset: 0x77A8094 VA: 0x77A8094
	public void OnDestroy() { }

	// RVA: 0x77A81EC Offset: 0x77A81EC VA: 0x77A81EC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
