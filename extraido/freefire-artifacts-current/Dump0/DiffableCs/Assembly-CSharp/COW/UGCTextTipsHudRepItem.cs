// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTextTipsHudRepItem // TypeDefIndex: 14134
{

	// Fields
	public const int PROP_ID_OPENSTATE = -158000;
	public const int PROP_ID_LOCSWITCH = -158001;
	public const int PROP_ID_EUIANCHOR = -158002;
	public const int PROP_ID_LOCALPOSITION = -158003;
	public const int PROP_ID_FONTSIZE = -158004;
	public const int PROP_ID_COLOR = -158005;
	public const int PROP_ID_LABELKEY = -158006;
	public const int PROP_ID_LABELPARAMS = -158007;
	public const int PROP_ID_TWEENERENABLED = -158008;
	public const int PROP_ID_DURATION = -158009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<int> OnEUIAnchorChangeEvent; // 0x28
	public Action<Vector3> OnLocalPositionChangeEvent; // 0x30
	public Action<int> OnFontSizeChangeEvent; // 0x38
	public Action<int> OnColorChangeEvent; // 0x40
	public Action<string> OnLabelKeyChangeEvent; // 0x48
	public Action<List<object>> OnLabelParamsChangeEvent; // 0x50
	public Action<bool> OnTweenerEnabledChangeEvent; // 0x58
	public Action<float> OnDurationChangeEvent; // 0x60
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x69
	[CompilerGenerated]
	private int <EUIAnchor>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Vector3 <LocalPosition>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <LabelKey>k__BackingField; // 0x88
	[CompilerGenerated]
	private List<object> <LabelParams>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <TweenerEnabled>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <Duration>k__BackingField; // 0x9C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public int EUIAnchor { get; set; }
	public Vector3 LocalPosition { get; set; }
	public int FontSize { get; set; }
	public int Color { get; set; }
	public string LabelKey { get; set; }
	public List<object> LabelParams { get; set; }
	public bool TweenerEnabled { get; set; }
	public float Duration { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A6634 Offset: 0x77A6634 VA: 0x77A6634
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77A663C Offset: 0x77A663C VA: 0x77A663C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A6644 Offset: 0x77A6644 VA: 0x77A6644
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A664C Offset: 0x77A664C VA: 0x77A664C
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A6654 Offset: 0x77A6654 VA: 0x77A6654
	public int get_EUIAnchor() { }

	[CompilerGenerated]
	// RVA: 0x77A665C Offset: 0x77A665C VA: 0x77A665C
	private void set_EUIAnchor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A6664 Offset: 0x77A6664 VA: 0x77A6664
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A6670 Offset: 0x77A6670 VA: 0x77A6670
	private void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A667C Offset: 0x77A667C VA: 0x77A667C
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x77A6684 Offset: 0x77A6684 VA: 0x77A6684
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A668C Offset: 0x77A668C VA: 0x77A668C
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x77A6694 Offset: 0x77A6694 VA: 0x77A6694
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A669C Offset: 0x77A669C VA: 0x77A669C
	public string get_LabelKey() { }

	[CompilerGenerated]
	// RVA: 0x77A66A4 Offset: 0x77A66A4 VA: 0x77A66A4
	private void set_LabelKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A66AC Offset: 0x77A66AC VA: 0x77A66AC
	public List<object> get_LabelParams() { }

	[CompilerGenerated]
	// RVA: 0x77A66B4 Offset: 0x77A66B4 VA: 0x77A66B4
	private void set_LabelParams(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A66BC Offset: 0x77A66BC VA: 0x77A66BC
	public bool get_TweenerEnabled() { }

	[CompilerGenerated]
	// RVA: 0x77A66C4 Offset: 0x77A66C4 VA: 0x77A66C4
	private void set_TweenerEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A66CC Offset: 0x77A66CC VA: 0x77A66CC
	public float get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x77A66D4 Offset: 0x77A66D4 VA: 0x77A66D4
	private void set_Duration(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A66DC Offset: 0x77A66DC VA: 0x77A66DC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A66E4 Offset: 0x77A66E4 VA: 0x77A66E4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A66EC Offset: 0x77A66EC VA: 0x77A66EC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A69C0 Offset: 0x77A69C0 VA: 0x77A69C0
	public void OnDestroy() { }

	// RVA: 0x77A6B48 Offset: 0x77A6B48 VA: 0x77A6B48
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
