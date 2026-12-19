// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTextEntityRepItem // TypeDefIndex: 14133
{

	// Fields
	public const int PROP_ID_TEXTKEY = -244000;
	public const int PROP_ID_COLOR = -244001;
	public const int PROP_ID_FOLLOWTARGET = -244002;
	public const int PROP_ID_IGNOREDEPTH = -244003;
	public const int PROP_ID_ISBILLBOARD = -244004;
	public const int PROP_ID_ALWAYSINSCREEN = -244005;
	public const int PROP_ID_FONTSTYLE = -244006;
	public const int PROP_ID_FONTTYPE = -244007;
	public const int PROP_ID_FONTSIZE = -244008;
	public const int PROP_ID_OFFSET = -244009;
	public const int PROP_ID_VISIBLEPLAYERS = -244010;
	public const int PROP_ID_DEPTH = -244011;
	public const int PROP_ID_WIDTH = -244012;
	public const int PROP_ID_HEIGHT = -244013;
	public const int PROP_ID_FONDOVERFLOWMOD = -244014;
	public const int PROP_ID_ALIGNMENT = -244015;
	public const int PROP_ID_ALIGNMENTVERTICAL = -244016;
	public const int PROP_ID_LINESPACING = -244017;
	public const int PROP_ID_ISAPPLYSHADOW = -244018;
	public const int PROP_ID_SHADOWCOLOR = -244019;
	public const int PROP_ID_SHADOWOFFSET = -244020;
	public const int PROP_ID_SHADOWALPHA = -244021;
	public const int PROP_ID_ISAPPLYOUTLINE = -244022;
	public const int PROP_ID_OUTLINECOLOR = -244023;
	public const int PROP_ID_OUTLINEALPHA = -244024;
	public const int PROP_ID_OUTLINEOFFSET = -244025;
	public const int PROP_ID_GRADIENT = -244026;
	public const int PROP_ID_GRADIENTTOP = -244027;
	public const int PROP_ID_GRADIENTBOTTOM = -244028;
	public const int PROP_ID_GRADIENTTOPALPHA = -244029;
	public const int PROP_ID_GRADIENTBOTTOMALPHA = -244030;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTextKeyChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<string> OnFollowTargetChangeEvent; // 0x28
	public Action<bool> OnIgnoreDepthChangeEvent; // 0x30
	public Action<bool> OnIsBillboardChangeEvent; // 0x38
	public Action<bool> OnAlwaysInScreenChangeEvent; // 0x40
	public Action<int> OnFontStyleChangeEvent; // 0x48
	public Action<string> OnFontTypeChangeEvent; // 0x50
	public Action<int> OnFontSizeChangeEvent; // 0x58
	public Action<Vector3> OnOffsetChangeEvent; // 0x60
	public Action<List<object>> OnVisiblePlayersChangeEvent; // 0x68
	public Action<int> OnDepthChangeEvent; // 0x70
	public Action<int> OnWidthChangeEvent; // 0x78
	public Action<int> OnHeightChangeEvent; // 0x80
	public Action<int> OnFondOverFlowModChangeEvent; // 0x88
	public Action<int> OnAlignmentChangeEvent; // 0x90
	public Action<int> OnAlignmentVerticalChangeEvent; // 0x98
	public Action<float> OnLineSpacingChangeEvent; // 0xA0
	public Action<bool> OnIsApplyShadowChangeEvent; // 0xA8
	public Action<int> OnShadowColorChangeEvent; // 0xB0
	public Action<Vector2> OnShadowOffsetChangeEvent; // 0xB8
	public Action<float> OnShadowAlphaChangeEvent; // 0xC0
	public Action<bool> OnIsApplyOutlineChangeEvent; // 0xC8
	public Action<int> OnOutlineColorChangeEvent; // 0xD0
	public Action<float> OnOutlineAlphaChangeEvent; // 0xD8
	public Action<float> OnOutlineOffsetChangeEvent; // 0xE0
	public Action<int> OnGradientChangeEvent; // 0xE8
	public Action<int> OnGradientTopChangeEvent; // 0xF0
	public Action<int> OnGradientBottomChangeEvent; // 0xF8
	public Action<float> OnGradientTopAlphaChangeEvent; // 0x100
	public Action<float> OnGradientBottomAlphaChangeEvent; // 0x108
	[CompilerGenerated]
	private string <TextKey>k__BackingField; // 0x110
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x118
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x120
	[CompilerGenerated]
	private bool <IgnoreDepth>k__BackingField; // 0x128
	[CompilerGenerated]
	private bool <IsBillboard>k__BackingField; // 0x129
	[CompilerGenerated]
	private bool <AlwaysInScreen>k__BackingField; // 0x12A
	[CompilerGenerated]
	private int <FontStyle>k__BackingField; // 0x12C
	[CompilerGenerated]
	private string <FontType>k__BackingField; // 0x130
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0x138
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x13C
	[CompilerGenerated]
	private List<object> <VisiblePlayers>k__BackingField; // 0x148
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0x150
	[CompilerGenerated]
	private int <Width>k__BackingField; // 0x154
	[CompilerGenerated]
	private int <Height>k__BackingField; // 0x158
	[CompilerGenerated]
	private int <FondOverFlowMod>k__BackingField; // 0x15C
	[CompilerGenerated]
	private int <Alignment>k__BackingField; // 0x160
	[CompilerGenerated]
	private int <AlignmentVertical>k__BackingField; // 0x164
	[CompilerGenerated]
	private float <LineSpacing>k__BackingField; // 0x168
	[CompilerGenerated]
	private bool <IsApplyShadow>k__BackingField; // 0x16C
	[CompilerGenerated]
	private int <ShadowColor>k__BackingField; // 0x170
	[CompilerGenerated]
	private Vector2 <ShadowOffset>k__BackingField; // 0x174
	[CompilerGenerated]
	private float <ShadowAlpha>k__BackingField; // 0x17C
	[CompilerGenerated]
	private bool <IsApplyOutline>k__BackingField; // 0x180
	[CompilerGenerated]
	private int <OutlineColor>k__BackingField; // 0x184
	[CompilerGenerated]
	private float <OutlineAlpha>k__BackingField; // 0x188
	[CompilerGenerated]
	private float <OutlineOffset>k__BackingField; // 0x18C
	[CompilerGenerated]
	private int <Gradient>k__BackingField; // 0x190
	[CompilerGenerated]
	private int <GradientTop>k__BackingField; // 0x194
	[CompilerGenerated]
	private int <GradientBottom>k__BackingField; // 0x198
	[CompilerGenerated]
	private float <GradientTopAlpha>k__BackingField; // 0x19C
	[CompilerGenerated]
	private float <GradientBottomAlpha>k__BackingField; // 0x1A0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x1A8

	// Properties
	public string TextKey { get; set; }
	public int Color { get; set; }
	public string FollowTarget { get; set; }
	public bool IgnoreDepth { get; set; }
	public bool IsBillboard { get; set; }
	public bool AlwaysInScreen { get; set; }
	public int FontStyle { get; set; }
	public string FontType { get; set; }
	public int FontSize { get; set; }
	public Vector3 Offset { get; set; }
	public List<object> VisiblePlayers { get; set; }
	public int Depth { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public int FondOverFlowMod { get; set; }
	public int Alignment { get; set; }
	public int AlignmentVertical { get; set; }
	public float LineSpacing { get; set; }
	public bool IsApplyShadow { get; set; }
	public int ShadowColor { get; set; }
	public Vector2 ShadowOffset { get; set; }
	public float ShadowAlpha { get; set; }
	public bool IsApplyOutline { get; set; }
	public int OutlineColor { get; set; }
	public float OutlineAlpha { get; set; }
	public float OutlineOffset { get; set; }
	public int Gradient { get; set; }
	public int GradientTop { get; set; }
	public int GradientBottom { get; set; }
	public float GradientTopAlpha { get; set; }
	public float GradientBottomAlpha { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A5564 Offset: 0x77A5564 VA: 0x77A5564
	public string get_TextKey() { }

	[CompilerGenerated]
	// RVA: 0x77A556C Offset: 0x77A556C VA: 0x77A556C
	private void set_TextKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A5578 Offset: 0x77A5578 VA: 0x77A5578
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x77A5580 Offset: 0x77A5580 VA: 0x77A5580
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5588 Offset: 0x77A5588 VA: 0x77A5588
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x77A5590 Offset: 0x77A5590 VA: 0x77A5590
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A559C Offset: 0x77A559C VA: 0x77A559C
	public bool get_IgnoreDepth() { }

	[CompilerGenerated]
	// RVA: 0x77A55A4 Offset: 0x77A55A4 VA: 0x77A55A4
	private void set_IgnoreDepth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A55AC Offset: 0x77A55AC VA: 0x77A55AC
	public bool get_IsBillboard() { }

	[CompilerGenerated]
	// RVA: 0x77A55B4 Offset: 0x77A55B4 VA: 0x77A55B4
	private void set_IsBillboard(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A55BC Offset: 0x77A55BC VA: 0x77A55BC
	public bool get_AlwaysInScreen() { }

	[CompilerGenerated]
	// RVA: 0x77A55C4 Offset: 0x77A55C4 VA: 0x77A55C4
	private void set_AlwaysInScreen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A55CC Offset: 0x77A55CC VA: 0x77A55CC
	public int get_FontStyle() { }

	[CompilerGenerated]
	// RVA: 0x77A55D4 Offset: 0x77A55D4 VA: 0x77A55D4
	private void set_FontStyle(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A55DC Offset: 0x77A55DC VA: 0x77A55DC
	public string get_FontType() { }

	[CompilerGenerated]
	// RVA: 0x77A55E4 Offset: 0x77A55E4 VA: 0x77A55E4
	private void set_FontType(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A55F0 Offset: 0x77A55F0 VA: 0x77A55F0
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x77A55F8 Offset: 0x77A55F8 VA: 0x77A55F8
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5600 Offset: 0x77A5600 VA: 0x77A5600
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x77A5610 Offset: 0x77A5610 VA: 0x77A5610
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A5620 Offset: 0x77A5620 VA: 0x77A5620
	public List<object> get_VisiblePlayers() { }

	[CompilerGenerated]
	// RVA: 0x77A5628 Offset: 0x77A5628 VA: 0x77A5628
	private void set_VisiblePlayers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77A5634 Offset: 0x77A5634 VA: 0x77A5634
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x77A563C Offset: 0x77A563C VA: 0x77A563C
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5644 Offset: 0x77A5644 VA: 0x77A5644
	public int get_Width() { }

	[CompilerGenerated]
	// RVA: 0x77A564C Offset: 0x77A564C VA: 0x77A564C
	private void set_Width(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5654 Offset: 0x77A5654 VA: 0x77A5654
	public int get_Height() { }

	[CompilerGenerated]
	// RVA: 0x77A565C Offset: 0x77A565C VA: 0x77A565C
	private void set_Height(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5664 Offset: 0x77A5664 VA: 0x77A5664
	public int get_FondOverFlowMod() { }

	[CompilerGenerated]
	// RVA: 0x77A566C Offset: 0x77A566C VA: 0x77A566C
	private void set_FondOverFlowMod(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5674 Offset: 0x77A5674 VA: 0x77A5674
	public int get_Alignment() { }

	[CompilerGenerated]
	// RVA: 0x77A567C Offset: 0x77A567C VA: 0x77A567C
	private void set_Alignment(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5684 Offset: 0x77A5684 VA: 0x77A5684
	public int get_AlignmentVertical() { }

	[CompilerGenerated]
	// RVA: 0x77A568C Offset: 0x77A568C VA: 0x77A568C
	private void set_AlignmentVertical(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A5694 Offset: 0x77A5694 VA: 0x77A5694
	public float get_LineSpacing() { }

	[CompilerGenerated]
	// RVA: 0x77A569C Offset: 0x77A569C VA: 0x77A569C
	private void set_LineSpacing(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A56A4 Offset: 0x77A56A4 VA: 0x77A56A4
	public bool get_IsApplyShadow() { }

	[CompilerGenerated]
	// RVA: 0x77A56AC Offset: 0x77A56AC VA: 0x77A56AC
	private void set_IsApplyShadow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A56B4 Offset: 0x77A56B4 VA: 0x77A56B4
	public int get_ShadowColor() { }

	[CompilerGenerated]
	// RVA: 0x77A56BC Offset: 0x77A56BC VA: 0x77A56BC
	private void set_ShadowColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A56C4 Offset: 0x77A56C4 VA: 0x77A56C4
	public Vector2 get_ShadowOffset() { }

	[CompilerGenerated]
	// RVA: 0x77A56D0 Offset: 0x77A56D0 VA: 0x77A56D0
	private void set_ShadowOffset(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x77A56DC Offset: 0x77A56DC VA: 0x77A56DC
	public float get_ShadowAlpha() { }

	[CompilerGenerated]
	// RVA: 0x77A56E4 Offset: 0x77A56E4 VA: 0x77A56E4
	private void set_ShadowAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A56EC Offset: 0x77A56EC VA: 0x77A56EC
	public bool get_IsApplyOutline() { }

	[CompilerGenerated]
	// RVA: 0x77A56F4 Offset: 0x77A56F4 VA: 0x77A56F4
	private void set_IsApplyOutline(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A56FC Offset: 0x77A56FC VA: 0x77A56FC
	public int get_OutlineColor() { }

	[CompilerGenerated]
	// RVA: 0x77A5704 Offset: 0x77A5704 VA: 0x77A5704
	private void set_OutlineColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A570C Offset: 0x77A570C VA: 0x77A570C
	public float get_OutlineAlpha() { }

	[CompilerGenerated]
	// RVA: 0x77A5714 Offset: 0x77A5714 VA: 0x77A5714
	private void set_OutlineAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A571C Offset: 0x77A571C VA: 0x77A571C
	public float get_OutlineOffset() { }

	[CompilerGenerated]
	// RVA: 0x77A5724 Offset: 0x77A5724 VA: 0x77A5724
	private void set_OutlineOffset(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A572C Offset: 0x77A572C VA: 0x77A572C
	public int get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x77A5734 Offset: 0x77A5734 VA: 0x77A5734
	private void set_Gradient(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A573C Offset: 0x77A573C VA: 0x77A573C
	public int get_GradientTop() { }

	[CompilerGenerated]
	// RVA: 0x77A5744 Offset: 0x77A5744 VA: 0x77A5744
	private void set_GradientTop(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A574C Offset: 0x77A574C VA: 0x77A574C
	public int get_GradientBottom() { }

	[CompilerGenerated]
	// RVA: 0x77A5754 Offset: 0x77A5754 VA: 0x77A5754
	private void set_GradientBottom(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A575C Offset: 0x77A575C VA: 0x77A575C
	public float get_GradientTopAlpha() { }

	[CompilerGenerated]
	// RVA: 0x77A5764 Offset: 0x77A5764 VA: 0x77A5764
	private void set_GradientTopAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A576C Offset: 0x77A576C VA: 0x77A576C
	public float get_GradientBottomAlpha() { }

	[CompilerGenerated]
	// RVA: 0x77A5774 Offset: 0x77A5774 VA: 0x77A5774
	private void set_GradientBottomAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A577C Offset: 0x77A577C VA: 0x77A577C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A5784 Offset: 0x77A5784 VA: 0x77A5784
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A5790 Offset: 0x77A5790 VA: 0x77A5790
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A5D6C Offset: 0x77A5D6C VA: 0x77A5D6C
	public void OnDestroy() { }

	// RVA: 0x77A6044 Offset: 0x77A6044 VA: 0x77A6044
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
