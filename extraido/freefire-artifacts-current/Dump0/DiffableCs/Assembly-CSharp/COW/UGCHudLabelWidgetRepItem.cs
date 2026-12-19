// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudLabelWidgetRepItem // TypeDefIndex: 14008
{

	// Fields
	public const int PROP_ID_COLOR = -40000;
	public const int PROP_ID_TEXT = -40001;
	public const int PROP_ID_ALPHA = -40002;
	public const int PROP_ID_LOCKEY = -40003;
	public const int PROP_ID_FONTSIZE = -40004;
	public const int PROP_ID_ALIGNMENT = -40005;
	public const int PROP_ID_ALIGNMENTVERTICAL = -40006;
	public const int PROP_ID_ISBOLD = -40007;
	public const int PROP_ID_ISITALIC = -40008;
	public const int PROP_ID_ISUNDERLINE = -40009;
	public const int PROP_ID_LINESPACING = -40010;
	public const int PROP_ID_OVERFLOW = -40011;
	public const int PROP_ID_FONTTYPE = -40012;
	public const int PROP_ID_ISAPPLYSHADOW = -40013;
	public const int PROP_ID_SHADOWCOLOR = -40014;
	public const int PROP_ID_SHADOWOFFSET = -40015;
	public const int PROP_ID_SHADOWALPHA = -40016;
	public const int PROP_ID_ISAPPLYOUTLINE = -40017;
	public const int PROP_ID_OUTLINECOLOR = -40018;
	public const int PROP_ID_OUTLINEALPHA = -40019;
	public const int PROP_ID_OUTLINEOFFSET = -40020;
	public const int PROP_ID_GRADIENT = -40021;
	public const int PROP_ID_GRADIENTTOP = -40022;
	public const int PROP_ID_GRADIENTBOTTOM = -40023;
	public const int PROP_ID_GRADIENTTOPALPHA = -40024;
	public const int PROP_ID_GRADIENTBOTTOMALPHA = -40025;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnColorChangeEvent; // 0x18
	public Action<string> OnTextChangeEvent; // 0x20
	public Action<float> OnAlphaChangeEvent; // 0x28
	public Action<string> OnLocKeyChangeEvent; // 0x30
	public Action<int> OnFontSizeChangeEvent; // 0x38
	public Action<int> OnAlignmentChangeEvent; // 0x40
	public Action<int> OnAlignmentVerticalChangeEvent; // 0x48
	public Action<bool> OnIsBoldChangeEvent; // 0x50
	public Action<bool> OnIsItalicChangeEvent; // 0x58
	public Action<bool> OnIsUnderlineChangeEvent; // 0x60
	public Action<float> OnLineSpacingChangeEvent; // 0x68
	public Action<int> OnOverflowChangeEvent; // 0x70
	public Action<string> OnFontTypeChangeEvent; // 0x78
	public Action<bool> OnIsApplyShadowChangeEvent; // 0x80
	public Action<int> OnShadowColorChangeEvent; // 0x88
	public Action<Vector2> OnShadowOffsetChangeEvent; // 0x90
	public Action<float> OnShadowAlphaChangeEvent; // 0x98
	public Action<bool> OnIsApplyOutlineChangeEvent; // 0xA0
	public Action<int> OnOutlineColorChangeEvent; // 0xA8
	public Action<float> OnOutlineAlphaChangeEvent; // 0xB0
	public Action<float> OnOutlineOffsetChangeEvent; // 0xB8
	public Action<int> OnGradientChangeEvent; // 0xC0
	public Action<int> OnGradientTopChangeEvent; // 0xC8
	public Action<int> OnGradientBottomChangeEvent; // 0xD0
	public Action<float> OnGradientTopAlphaChangeEvent; // 0xD8
	public Action<float> OnGradientBottomAlphaChangeEvent; // 0xE0
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0xF0
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0xF8
	[CompilerGenerated]
	private string <LocKey>k__BackingField; // 0x100
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0x108
	[CompilerGenerated]
	private int <Alignment>k__BackingField; // 0x10C
	[CompilerGenerated]
	private int <AlignmentVertical>k__BackingField; // 0x110
	[CompilerGenerated]
	private bool <IsBold>k__BackingField; // 0x114
	[CompilerGenerated]
	private bool <IsItalic>k__BackingField; // 0x115
	[CompilerGenerated]
	private bool <IsUnderline>k__BackingField; // 0x116
	[CompilerGenerated]
	private float <LineSpacing>k__BackingField; // 0x118
	[CompilerGenerated]
	private int <Overflow>k__BackingField; // 0x11C
	[CompilerGenerated]
	private string <FontType>k__BackingField; // 0x120
	[CompilerGenerated]
	private bool <IsApplyShadow>k__BackingField; // 0x128
	[CompilerGenerated]
	private int <ShadowColor>k__BackingField; // 0x12C
	[CompilerGenerated]
	private Vector2 <ShadowOffset>k__BackingField; // 0x130
	[CompilerGenerated]
	private float <ShadowAlpha>k__BackingField; // 0x138
	[CompilerGenerated]
	private bool <IsApplyOutline>k__BackingField; // 0x13C
	[CompilerGenerated]
	private int <OutlineColor>k__BackingField; // 0x140
	[CompilerGenerated]
	private float <OutlineAlpha>k__BackingField; // 0x144
	[CompilerGenerated]
	private float <OutlineOffset>k__BackingField; // 0x148
	[CompilerGenerated]
	private int <Gradient>k__BackingField; // 0x14C
	[CompilerGenerated]
	private int <GradientTop>k__BackingField; // 0x150
	[CompilerGenerated]
	private int <GradientBottom>k__BackingField; // 0x154
	[CompilerGenerated]
	private float <GradientTopAlpha>k__BackingField; // 0x158
	[CompilerGenerated]
	private float <GradientBottomAlpha>k__BackingField; // 0x15C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x160

	// Properties
	public int Color { get; set; }
	public string Text { get; set; }
	public float Alpha { get; set; }
	public string LocKey { get; set; }
	public int FontSize { get; set; }
	public int Alignment { get; set; }
	public int AlignmentVertical { get; set; }
	public bool IsBold { get; set; }
	public bool IsItalic { get; set; }
	public bool IsUnderline { get; set; }
	public float LineSpacing { get; set; }
	public int Overflow { get; set; }
	public string FontType { get; set; }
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
	// RVA: 0x712F714 Offset: 0x712F714 VA: 0x712F714
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x712F71C Offset: 0x712F71C VA: 0x712F71C
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F724 Offset: 0x712F724 VA: 0x712F724
	public string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x712F72C Offset: 0x712F72C VA: 0x712F72C
	private void set_Text(string value) { }

	[CompilerGenerated]
	// RVA: 0x712F734 Offset: 0x712F734 VA: 0x712F734
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x712F73C Offset: 0x712F73C VA: 0x712F73C
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F744 Offset: 0x712F744 VA: 0x712F744
	public string get_LocKey() { }

	[CompilerGenerated]
	// RVA: 0x712F74C Offset: 0x712F74C VA: 0x712F74C
	private void set_LocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x712F758 Offset: 0x712F758 VA: 0x712F758
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x712F760 Offset: 0x712F760 VA: 0x712F760
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F768 Offset: 0x712F768 VA: 0x712F768
	public int get_Alignment() { }

	[CompilerGenerated]
	// RVA: 0x712F770 Offset: 0x712F770 VA: 0x712F770
	private void set_Alignment(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F778 Offset: 0x712F778 VA: 0x712F778
	public int get_AlignmentVertical() { }

	[CompilerGenerated]
	// RVA: 0x712F780 Offset: 0x712F780 VA: 0x712F780
	private void set_AlignmentVertical(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F788 Offset: 0x712F788 VA: 0x712F788
	public bool get_IsBold() { }

	[CompilerGenerated]
	// RVA: 0x712F790 Offset: 0x712F790 VA: 0x712F790
	private void set_IsBold(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712F798 Offset: 0x712F798 VA: 0x712F798
	public bool get_IsItalic() { }

	[CompilerGenerated]
	// RVA: 0x712F7A0 Offset: 0x712F7A0 VA: 0x712F7A0
	private void set_IsItalic(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712F7A8 Offset: 0x712F7A8 VA: 0x712F7A8
	public bool get_IsUnderline() { }

	[CompilerGenerated]
	// RVA: 0x712F7B0 Offset: 0x712F7B0 VA: 0x712F7B0
	private void set_IsUnderline(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712F7B8 Offset: 0x712F7B8 VA: 0x712F7B8
	public float get_LineSpacing() { }

	[CompilerGenerated]
	// RVA: 0x712F7C0 Offset: 0x712F7C0 VA: 0x712F7C0
	private void set_LineSpacing(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F7C8 Offset: 0x712F7C8 VA: 0x712F7C8
	public int get_Overflow() { }

	[CompilerGenerated]
	// RVA: 0x712F7D0 Offset: 0x712F7D0 VA: 0x712F7D0
	private void set_Overflow(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F7D8 Offset: 0x712F7D8 VA: 0x712F7D8
	public string get_FontType() { }

	[CompilerGenerated]
	// RVA: 0x712F7E0 Offset: 0x712F7E0 VA: 0x712F7E0
	private void set_FontType(string value) { }

	[CompilerGenerated]
	// RVA: 0x712F7EC Offset: 0x712F7EC VA: 0x712F7EC
	public bool get_IsApplyShadow() { }

	[CompilerGenerated]
	// RVA: 0x712F7F4 Offset: 0x712F7F4 VA: 0x712F7F4
	private void set_IsApplyShadow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712F7FC Offset: 0x712F7FC VA: 0x712F7FC
	public int get_ShadowColor() { }

	[CompilerGenerated]
	// RVA: 0x712F804 Offset: 0x712F804 VA: 0x712F804
	private void set_ShadowColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F80C Offset: 0x712F80C VA: 0x712F80C
	public Vector2 get_ShadowOffset() { }

	[CompilerGenerated]
	// RVA: 0x712F818 Offset: 0x712F818 VA: 0x712F818
	private void set_ShadowOffset(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712F824 Offset: 0x712F824 VA: 0x712F824
	public float get_ShadowAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712F82C Offset: 0x712F82C VA: 0x712F82C
	private void set_ShadowAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F834 Offset: 0x712F834 VA: 0x712F834
	public bool get_IsApplyOutline() { }

	[CompilerGenerated]
	// RVA: 0x712F83C Offset: 0x712F83C VA: 0x712F83C
	private void set_IsApplyOutline(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712F844 Offset: 0x712F844 VA: 0x712F844
	public int get_OutlineColor() { }

	[CompilerGenerated]
	// RVA: 0x712F84C Offset: 0x712F84C VA: 0x712F84C
	private void set_OutlineColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F854 Offset: 0x712F854 VA: 0x712F854
	public float get_OutlineAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712F85C Offset: 0x712F85C VA: 0x712F85C
	private void set_OutlineAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F864 Offset: 0x712F864 VA: 0x712F864
	public float get_OutlineOffset() { }

	[CompilerGenerated]
	// RVA: 0x712F86C Offset: 0x712F86C VA: 0x712F86C
	private void set_OutlineOffset(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F874 Offset: 0x712F874 VA: 0x712F874
	public int get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x712F87C Offset: 0x712F87C VA: 0x712F87C
	private void set_Gradient(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F884 Offset: 0x712F884 VA: 0x712F884
	public int get_GradientTop() { }

	[CompilerGenerated]
	// RVA: 0x712F88C Offset: 0x712F88C VA: 0x712F88C
	private void set_GradientTop(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F894 Offset: 0x712F894 VA: 0x712F894
	public int get_GradientBottom() { }

	[CompilerGenerated]
	// RVA: 0x712F89C Offset: 0x712F89C VA: 0x712F89C
	private void set_GradientBottom(int value) { }

	[CompilerGenerated]
	// RVA: 0x712F8A4 Offset: 0x712F8A4 VA: 0x712F8A4
	public float get_GradientTopAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712F8AC Offset: 0x712F8AC VA: 0x712F8AC
	private void set_GradientTopAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F8B4 Offset: 0x712F8B4 VA: 0x712F8B4
	public float get_GradientBottomAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712F8BC Offset: 0x712F8BC VA: 0x712F8BC
	private void set_GradientBottomAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712F8C4 Offset: 0x712F8C4 VA: 0x712F8C4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712F8CC Offset: 0x712F8CC VA: 0x712F8CC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712F8D8 Offset: 0x712F8D8 VA: 0x712F8D8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712FDE4 Offset: 0x712FDE4 VA: 0x712FDE4
	public void OnDestroy() { }

	// RVA: 0x713006C Offset: 0x713006C VA: 0x713006C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
