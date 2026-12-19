// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudInputWidgetRepItem // TypeDefIndex: 14006
{

	// Fields
	public const int PROP_ID_DEFAULTTEXT = -42000;
	public const int PROP_ID_ACTIVETEXT = -42001;
	public const int PROP_ID_FONTSIZE = -42002;
	public const int PROP_ID_ALIGNMENT = -42003;
	public const int PROP_ID_ALIGNMENTVERTICAL = -42004;
	public const int PROP_ID_ISBOLD = -42005;
	public const int PROP_ID_ISITALIC = -42006;
	public const int PROP_ID_ISUNDERLINE = -42007;
	public const int PROP_ID_LINESPACING = -42008;
	public const int PROP_ID_WORDWRAP = -42009;
	public const int PROP_ID_MAXLENGTH = -42010;
	public const int PROP_ID_TRANSITIONTYPE = -42011;
	public const int PROP_ID_LABELCOLOR = -42012;
	public const int PROP_ID_NORMALCOLOR = -42013;
	public const int PROP_ID_PRESSEDCOLOR = -42014;
	public const int PROP_ID_DISABLECOLOR = -42015;
	public const int PROP_ID_LOCKEY = -42016;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnDefaultTextChangeEvent; // 0x18
	public Action<string> OnActiveTextChangeEvent; // 0x20
	public Action<int> OnFontSizeChangeEvent; // 0x28
	public Action<int> OnAlignmentChangeEvent; // 0x30
	public Action<int> OnAlignmentVerticalChangeEvent; // 0x38
	public Action<bool> OnIsBoldChangeEvent; // 0x40
	public Action<bool> OnIsItalicChangeEvent; // 0x48
	public Action<bool> OnIsUnderlineChangeEvent; // 0x50
	public Action<float> OnLineSpacingChangeEvent; // 0x58
	public Action<int> OnWordWrapChangeEvent; // 0x60
	public Action<int> OnMaxLengthChangeEvent; // 0x68
	public Action<int> OnTransitionTypeChangeEvent; // 0x70
	public Action<int> OnLabelColorChangeEvent; // 0x78
	public Action<int> OnNormalColorChangeEvent; // 0x80
	public Action<int> OnPressedColorChangeEvent; // 0x88
	public Action<int> OnDisableColorChangeEvent; // 0x90
	public Action<string> OnLocKeyChangeEvent; // 0x98
	[CompilerGenerated]
	private string <DefaultText>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <ActiveText>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <FontSize>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <Alignment>k__BackingField; // 0xB4
	[CompilerGenerated]
	private int <AlignmentVertical>k__BackingField; // 0xB8
	[CompilerGenerated]
	private bool <IsBold>k__BackingField; // 0xBC
	[CompilerGenerated]
	private bool <IsItalic>k__BackingField; // 0xBD
	[CompilerGenerated]
	private bool <IsUnderline>k__BackingField; // 0xBE
	[CompilerGenerated]
	private float <LineSpacing>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <WordWrap>k__BackingField; // 0xC4
	[CompilerGenerated]
	private int <MaxLength>k__BackingField; // 0xC8
	[CompilerGenerated]
	private int <TransitionType>k__BackingField; // 0xCC
	[CompilerGenerated]
	private int <LabelColor>k__BackingField; // 0xD0
	[CompilerGenerated]
	private int <NormalColor>k__BackingField; // 0xD4
	[CompilerGenerated]
	private int <PressedColor>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <DisableColor>k__BackingField; // 0xDC
	[CompilerGenerated]
	private string <LocKey>k__BackingField; // 0xE0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xE8

	// Properties
	public string DefaultText { get; set; }
	public string ActiveText { get; set; }
	public int FontSize { get; set; }
	public int Alignment { get; set; }
	public int AlignmentVertical { get; set; }
	public bool IsBold { get; set; }
	public bool IsItalic { get; set; }
	public bool IsUnderline { get; set; }
	public float LineSpacing { get; set; }
	public int WordWrap { get; set; }
	public int MaxLength { get; set; }
	public int TransitionType { get; set; }
	public int LabelColor { get; set; }
	public int NormalColor { get; set; }
	public int PressedColor { get; set; }
	public int DisableColor { get; set; }
	public string LocKey { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712E3AC Offset: 0x712E3AC VA: 0x712E3AC
	public string get_DefaultText() { }

	[CompilerGenerated]
	// RVA: 0x712E3B4 Offset: 0x712E3B4 VA: 0x712E3B4
	private void set_DefaultText(string value) { }

	[CompilerGenerated]
	// RVA: 0x712E3BC Offset: 0x712E3BC VA: 0x712E3BC
	public string get_ActiveText() { }

	[CompilerGenerated]
	// RVA: 0x712E3C4 Offset: 0x712E3C4 VA: 0x712E3C4
	private void set_ActiveText(string value) { }

	[CompilerGenerated]
	// RVA: 0x712E3CC Offset: 0x712E3CC VA: 0x712E3CC
	public int get_FontSize() { }

	[CompilerGenerated]
	// RVA: 0x712E3D4 Offset: 0x712E3D4 VA: 0x712E3D4
	private void set_FontSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E3DC Offset: 0x712E3DC VA: 0x712E3DC
	public int get_Alignment() { }

	[CompilerGenerated]
	// RVA: 0x712E3E4 Offset: 0x712E3E4 VA: 0x712E3E4
	private void set_Alignment(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E3EC Offset: 0x712E3EC VA: 0x712E3EC
	public int get_AlignmentVertical() { }

	[CompilerGenerated]
	// RVA: 0x712E3F4 Offset: 0x712E3F4 VA: 0x712E3F4
	private void set_AlignmentVertical(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E3FC Offset: 0x712E3FC VA: 0x712E3FC
	public bool get_IsBold() { }

	[CompilerGenerated]
	// RVA: 0x712E404 Offset: 0x712E404 VA: 0x712E404
	private void set_IsBold(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712E40C Offset: 0x712E40C VA: 0x712E40C
	public bool get_IsItalic() { }

	[CompilerGenerated]
	// RVA: 0x712E414 Offset: 0x712E414 VA: 0x712E414
	private void set_IsItalic(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712E41C Offset: 0x712E41C VA: 0x712E41C
	public bool get_IsUnderline() { }

	[CompilerGenerated]
	// RVA: 0x712E424 Offset: 0x712E424 VA: 0x712E424
	private void set_IsUnderline(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712E42C Offset: 0x712E42C VA: 0x712E42C
	public float get_LineSpacing() { }

	[CompilerGenerated]
	// RVA: 0x712E434 Offset: 0x712E434 VA: 0x712E434
	private void set_LineSpacing(float value) { }

	[CompilerGenerated]
	// RVA: 0x712E43C Offset: 0x712E43C VA: 0x712E43C
	public int get_WordWrap() { }

	[CompilerGenerated]
	// RVA: 0x712E444 Offset: 0x712E444 VA: 0x712E444
	private void set_WordWrap(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E44C Offset: 0x712E44C VA: 0x712E44C
	public int get_MaxLength() { }

	[CompilerGenerated]
	// RVA: 0x712E454 Offset: 0x712E454 VA: 0x712E454
	private void set_MaxLength(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E45C Offset: 0x712E45C VA: 0x712E45C
	public int get_TransitionType() { }

	[CompilerGenerated]
	// RVA: 0x712E464 Offset: 0x712E464 VA: 0x712E464
	private void set_TransitionType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E46C Offset: 0x712E46C VA: 0x712E46C
	public int get_LabelColor() { }

	[CompilerGenerated]
	// RVA: 0x712E474 Offset: 0x712E474 VA: 0x712E474
	private void set_LabelColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E47C Offset: 0x712E47C VA: 0x712E47C
	public int get_NormalColor() { }

	[CompilerGenerated]
	// RVA: 0x712E484 Offset: 0x712E484 VA: 0x712E484
	private void set_NormalColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E48C Offset: 0x712E48C VA: 0x712E48C
	public int get_PressedColor() { }

	[CompilerGenerated]
	// RVA: 0x712E494 Offset: 0x712E494 VA: 0x712E494
	private void set_PressedColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E49C Offset: 0x712E49C VA: 0x712E49C
	public int get_DisableColor() { }

	[CompilerGenerated]
	// RVA: 0x712E4A4 Offset: 0x712E4A4 VA: 0x712E4A4
	private void set_DisableColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712E4AC Offset: 0x712E4AC VA: 0x712E4AC
	public string get_LocKey() { }

	[CompilerGenerated]
	// RVA: 0x712E4B4 Offset: 0x712E4B4 VA: 0x712E4B4
	private void set_LocKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x712E4BC Offset: 0x712E4BC VA: 0x712E4BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712E4C4 Offset: 0x712E4C4 VA: 0x712E4C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712E4CC Offset: 0x712E4CC VA: 0x712E4CC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712E8A8 Offset: 0x712E8A8 VA: 0x712E8A8
	public void OnDestroy() { }

	// RVA: 0x712EAA0 Offset: 0x712EAA0 VA: 0x712EAA0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
