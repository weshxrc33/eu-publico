// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudButtonWidgetRepItem // TypeDefIndex: 14001
{

	// Fields
	public const int PROP_ID_SPRITENAME = -41000;
	public const int PROP_ID_COLOR = -41001;
	public const int PROP_ID_ALPHA = -41002;
	public const int PROP_ID_DISABLECOLOR = -41003;
	public const int PROP_ID_PRESSEDCOLOR = -41004;
	public const int PROP_ID_SPRITETYPE = -41005;
	public const int PROP_ID_ISFEBUTTON = -41006;
	public const int PROP_ID_PRESSEDSPRITE = -41007;
	public const int PROP_ID_PRESSEDSPRITETYPE = -41008;
	public const int PROP_ID_FLIPTYPE = -41009;
	public const int PROP_ID_CENTERINVISIBLE = -41010;
	public const int PROP_ID_FILLDIR = -41011;
	public const int PROP_ID_FILLAMOUNT = -41012;
	public const int PROP_ID_INVERTFILL = -41013;
	public const int PROP_ID_GRADIENT = -41014;
	public const int PROP_ID_GRADIENTTOP = -41015;
	public const int PROP_ID_GRADIENTBOTTOM = -41016;
	public const int PROP_ID_GRADIENTTOPALPHA = -41017;
	public const int PROP_ID_GRADIENTBOTTOMALPHA = -41018;
	public const int PROP_ID_DISABLECOLLIDER = -41019;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSpriteNameChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<float> OnAlphaChangeEvent; // 0x28
	public Action<int> OnDisableColorChangeEvent; // 0x30
	public Action<int> OnPressedColorChangeEvent; // 0x38
	public Action<int> OnSpriteTypeChangeEvent; // 0x40
	public Action<bool> OnIsFEButtonChangeEvent; // 0x48
	public Action<string> OnPressedSpriteChangeEvent; // 0x50
	public Action<int> OnPressedSpriteTypeChangeEvent; // 0x58
	public Action<int> OnFlipTypeChangeEvent; // 0x60
	public Action<bool> OnCenterInvisibleChangeEvent; // 0x68
	public Action<int> OnFillDirChangeEvent; // 0x70
	public Action<float> OnFillAmountChangeEvent; // 0x78
	public Action<bool> OnInvertFillChangeEvent; // 0x80
	public Action<int> OnGradientChangeEvent; // 0x88
	public Action<int> OnGradientTopChangeEvent; // 0x90
	public Action<int> OnGradientBottomChangeEvent; // 0x98
	public Action<float> OnGradientTopAlphaChangeEvent; // 0xA0
	public Action<float> OnGradientBottomAlphaChangeEvent; // 0xA8
	public Action<bool> OnDisableColliderChangeEvent; // 0xB0
	[CompilerGenerated]
	private string <SpriteName>k__BackingField; // 0xB8
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0xC4
	[CompilerGenerated]
	private int <DisableColor>k__BackingField; // 0xC8
	[CompilerGenerated]
	private int <PressedColor>k__BackingField; // 0xCC
	[CompilerGenerated]
	private int <SpriteType>k__BackingField; // 0xD0
	[CompilerGenerated]
	private bool <IsFEButton>k__BackingField; // 0xD4
	[CompilerGenerated]
	private string <PressedSprite>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <PressedSpriteType>k__BackingField; // 0xE0
	[CompilerGenerated]
	private int <FlipType>k__BackingField; // 0xE4
	[CompilerGenerated]
	private bool <CenterInvisible>k__BackingField; // 0xE8
	[CompilerGenerated]
	private int <FillDir>k__BackingField; // 0xEC
	[CompilerGenerated]
	private float <FillAmount>k__BackingField; // 0xF0
	[CompilerGenerated]
	private bool <InvertFill>k__BackingField; // 0xF4
	[CompilerGenerated]
	private int <Gradient>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <GradientTop>k__BackingField; // 0xFC
	[CompilerGenerated]
	private int <GradientBottom>k__BackingField; // 0x100
	[CompilerGenerated]
	private float <GradientTopAlpha>k__BackingField; // 0x104
	[CompilerGenerated]
	private float <GradientBottomAlpha>k__BackingField; // 0x108
	[CompilerGenerated]
	private bool <DisableCollider>k__BackingField; // 0x10C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x110

	// Properties
	public string SpriteName { get; set; }
	public int Color { get; set; }
	public float Alpha { get; set; }
	public int DisableColor { get; set; }
	public int PressedColor { get; set; }
	public int SpriteType { get; set; }
	public bool IsFEButton { get; set; }
	public string PressedSprite { get; set; }
	public int PressedSpriteType { get; set; }
	public int FlipType { get; set; }
	public bool CenterInvisible { get; set; }
	public int FillDir { get; set; }
	public float FillAmount { get; set; }
	public bool InvertFill { get; set; }
	public int Gradient { get; set; }
	public int GradientTop { get; set; }
	public int GradientBottom { get; set; }
	public float GradientTopAlpha { get; set; }
	public float GradientBottomAlpha { get; set; }
	public bool DisableCollider { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712BA54 Offset: 0x712BA54 VA: 0x712BA54
	public string get_SpriteName() { }

	[CompilerGenerated]
	// RVA: 0x712BA5C Offset: 0x712BA5C VA: 0x712BA5C
	private void set_SpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x712BA64 Offset: 0x712BA64 VA: 0x712BA64
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x712BA6C Offset: 0x712BA6C VA: 0x712BA6C
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BA74 Offset: 0x712BA74 VA: 0x712BA74
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x712BA7C Offset: 0x712BA7C VA: 0x712BA7C
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712BA84 Offset: 0x712BA84 VA: 0x712BA84
	public int get_DisableColor() { }

	[CompilerGenerated]
	// RVA: 0x712BA8C Offset: 0x712BA8C VA: 0x712BA8C
	private void set_DisableColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BA94 Offset: 0x712BA94 VA: 0x712BA94
	public int get_PressedColor() { }

	[CompilerGenerated]
	// RVA: 0x712BA9C Offset: 0x712BA9C VA: 0x712BA9C
	private void set_PressedColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BAA4 Offset: 0x712BAA4 VA: 0x712BAA4
	public int get_SpriteType() { }

	[CompilerGenerated]
	// RVA: 0x712BAAC Offset: 0x712BAAC VA: 0x712BAAC
	private void set_SpriteType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BAB4 Offset: 0x712BAB4 VA: 0x712BAB4
	public bool get_IsFEButton() { }

	[CompilerGenerated]
	// RVA: 0x712BABC Offset: 0x712BABC VA: 0x712BABC
	private void set_IsFEButton(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712BAC4 Offset: 0x712BAC4 VA: 0x712BAC4
	public string get_PressedSprite() { }

	[CompilerGenerated]
	// RVA: 0x712BACC Offset: 0x712BACC VA: 0x712BACC
	private void set_PressedSprite(string value) { }

	[CompilerGenerated]
	// RVA: 0x712BAD4 Offset: 0x712BAD4 VA: 0x712BAD4
	public int get_PressedSpriteType() { }

	[CompilerGenerated]
	// RVA: 0x712BADC Offset: 0x712BADC VA: 0x712BADC
	private void set_PressedSpriteType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BAE4 Offset: 0x712BAE4 VA: 0x712BAE4
	public int get_FlipType() { }

	[CompilerGenerated]
	// RVA: 0x712BAEC Offset: 0x712BAEC VA: 0x712BAEC
	private void set_FlipType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BAF4 Offset: 0x712BAF4 VA: 0x712BAF4
	public bool get_CenterInvisible() { }

	[CompilerGenerated]
	// RVA: 0x712BAFC Offset: 0x712BAFC VA: 0x712BAFC
	private void set_CenterInvisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712BB04 Offset: 0x712BB04 VA: 0x712BB04
	public int get_FillDir() { }

	[CompilerGenerated]
	// RVA: 0x712BB0C Offset: 0x712BB0C VA: 0x712BB0C
	private void set_FillDir(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BB14 Offset: 0x712BB14 VA: 0x712BB14
	public float get_FillAmount() { }

	[CompilerGenerated]
	// RVA: 0x712BB1C Offset: 0x712BB1C VA: 0x712BB1C
	private void set_FillAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x712BB24 Offset: 0x712BB24 VA: 0x712BB24
	public bool get_InvertFill() { }

	[CompilerGenerated]
	// RVA: 0x712BB2C Offset: 0x712BB2C VA: 0x712BB2C
	private void set_InvertFill(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712BB34 Offset: 0x712BB34 VA: 0x712BB34
	public int get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x712BB3C Offset: 0x712BB3C VA: 0x712BB3C
	private void set_Gradient(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BB44 Offset: 0x712BB44 VA: 0x712BB44
	public int get_GradientTop() { }

	[CompilerGenerated]
	// RVA: 0x712BB4C Offset: 0x712BB4C VA: 0x712BB4C
	private void set_GradientTop(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BB54 Offset: 0x712BB54 VA: 0x712BB54
	public int get_GradientBottom() { }

	[CompilerGenerated]
	// RVA: 0x712BB5C Offset: 0x712BB5C VA: 0x712BB5C
	private void set_GradientBottom(int value) { }

	[CompilerGenerated]
	// RVA: 0x712BB64 Offset: 0x712BB64 VA: 0x712BB64
	public float get_GradientTopAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712BB6C Offset: 0x712BB6C VA: 0x712BB6C
	private void set_GradientTopAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712BB74 Offset: 0x712BB74 VA: 0x712BB74
	public float get_GradientBottomAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712BB7C Offset: 0x712BB7C VA: 0x712BB7C
	private void set_GradientBottomAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712BB84 Offset: 0x712BB84 VA: 0x712BB84
	public bool get_DisableCollider() { }

	[CompilerGenerated]
	// RVA: 0x712BB8C Offset: 0x712BB8C VA: 0x712BB8C
	private void set_DisableCollider(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712BB94 Offset: 0x712BB94 VA: 0x712BB94
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712BB9C Offset: 0x712BB9C VA: 0x712BB9C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712BBA8 Offset: 0x712BBA8 VA: 0x712BBA8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712BFD0 Offset: 0x712BFD0 VA: 0x712BFD0
	public void OnDestroy() { }

	// RVA: 0x712C1F8 Offset: 0x712C1F8 VA: 0x712C1F8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
