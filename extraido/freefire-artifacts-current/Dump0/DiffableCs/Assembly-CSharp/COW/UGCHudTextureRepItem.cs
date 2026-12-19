// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudTextureRepItem // TypeDefIndex: 14014
{

	// Fields
	public const int PROP_ID_TEXTURENAME = -316000;
	public const int PROP_ID_SHADERNAME = -316001;
	public const int PROP_ID_UVRECTXY = -316002;
	public const int PROP_ID_UVRECTWH = -316003;
	public const int PROP_ID_FILLTYPE = -316004;
	public const int PROP_ID_BORDERLR = -316005;
	public const int PROP_ID_BORDERTB = -316006;
	public const int PROP_ID_CENTERINVISIBLE = -316007;
	public const int PROP_ID_FILLDIR = -316008;
	public const int PROP_ID_FILLAMOUNT = -316009;
	public const int PROP_ID_INVERTFILL = -316010;
	public const int PROP_ID_FLIP = -316011;
	public const int PROP_ID_COLOR = -316012;
	public const int PROP_ID_GRADIENT = -316013;
	public const int PROP_ID_GRADIENTTOP = -316014;
	public const int PROP_ID_GRADIENTBOTTOM = -316015;
	public const int PROP_ID_ALPHA = -316016;
	public const int PROP_ID_GRADIENTTOPALPHA = -316017;
	public const int PROP_ID_GRADIENTBOTTOMALPHA = -316018;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTextureNameChangeEvent; // 0x18
	public Action<string> OnShaderNameChangeEvent; // 0x20
	public Action<Vector2> OnUVRectXYChangeEvent; // 0x28
	public Action<Vector2> OnUVRectWHChangeEvent; // 0x30
	public Action<int> OnFillTypeChangeEvent; // 0x38
	public Action<Vector2> OnBorderLRChangeEvent; // 0x40
	public Action<Vector2> OnBorderTBChangeEvent; // 0x48
	public Action<bool> OnCenterInvisibleChangeEvent; // 0x50
	public Action<int> OnFillDirChangeEvent; // 0x58
	public Action<float> OnFillAmountChangeEvent; // 0x60
	public Action<bool> OnInvertFillChangeEvent; // 0x68
	public Action<int> OnFlipChangeEvent; // 0x70
	public Action<int> OnColorChangeEvent; // 0x78
	public Action<int> OnGradientChangeEvent; // 0x80
	public Action<int> OnGradientTopChangeEvent; // 0x88
	public Action<int> OnGradientBottomChangeEvent; // 0x90
	public Action<float> OnAlphaChangeEvent; // 0x98
	public Action<float> OnGradientTopAlphaChangeEvent; // 0xA0
	public Action<float> OnGradientBottomAlphaChangeEvent; // 0xA8
	[CompilerGenerated]
	private string <TextureName>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <ShaderName>k__BackingField; // 0xB8
	[CompilerGenerated]
	private Vector2 <UVRectXY>k__BackingField; // 0xC0
	[CompilerGenerated]
	private Vector2 <UVRectWH>k__BackingField; // 0xC8
	[CompilerGenerated]
	private int <FillType>k__BackingField; // 0xD0
	[CompilerGenerated]
	private Vector2 <BorderLR>k__BackingField; // 0xD4
	[CompilerGenerated]
	private Vector2 <BorderTB>k__BackingField; // 0xDC
	[CompilerGenerated]
	private bool <CenterInvisible>k__BackingField; // 0xE4
	[CompilerGenerated]
	private int <FillDir>k__BackingField; // 0xE8
	[CompilerGenerated]
	private float <FillAmount>k__BackingField; // 0xEC
	[CompilerGenerated]
	private bool <InvertFill>k__BackingField; // 0xF0
	[CompilerGenerated]
	private int <Flip>k__BackingField; // 0xF4
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <Gradient>k__BackingField; // 0xFC
	[CompilerGenerated]
	private int <GradientTop>k__BackingField; // 0x100
	[CompilerGenerated]
	private int <GradientBottom>k__BackingField; // 0x104
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x108
	[CompilerGenerated]
	private float <GradientTopAlpha>k__BackingField; // 0x10C
	[CompilerGenerated]
	private float <GradientBottomAlpha>k__BackingField; // 0x110
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x118

	// Properties
	public string TextureName { get; set; }
	public string ShaderName { get; set; }
	public Vector2 UVRectXY { get; set; }
	public Vector2 UVRectWH { get; set; }
	public int FillType { get; set; }
	public Vector2 BorderLR { get; set; }
	public Vector2 BorderTB { get; set; }
	public bool CenterInvisible { get; set; }
	public int FillDir { get; set; }
	public float FillAmount { get; set; }
	public bool InvertFill { get; set; }
	public int Flip { get; set; }
	public int Color { get; set; }
	public int Gradient { get; set; }
	public int GradientTop { get; set; }
	public int GradientBottom { get; set; }
	public float Alpha { get; set; }
	public float GradientTopAlpha { get; set; }
	public float GradientBottomAlpha { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724B2E0 Offset: 0x724B2E0 VA: 0x724B2E0
	public string get_TextureName() { }

	[CompilerGenerated]
	// RVA: 0x724B2E8 Offset: 0x724B2E8 VA: 0x724B2E8
	private void set_TextureName(string value) { }

	[CompilerGenerated]
	// RVA: 0x724B2F0 Offset: 0x724B2F0 VA: 0x724B2F0
	public string get_ShaderName() { }

	[CompilerGenerated]
	// RVA: 0x724B2F8 Offset: 0x724B2F8 VA: 0x724B2F8
	private void set_ShaderName(string value) { }

	[CompilerGenerated]
	// RVA: 0x724B300 Offset: 0x724B300 VA: 0x724B300
	public Vector2 get_UVRectXY() { }

	[CompilerGenerated]
	// RVA: 0x724B308 Offset: 0x724B308 VA: 0x724B308
	private void set_UVRectXY(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724B310 Offset: 0x724B310 VA: 0x724B310
	public Vector2 get_UVRectWH() { }

	[CompilerGenerated]
	// RVA: 0x724B318 Offset: 0x724B318 VA: 0x724B318
	private void set_UVRectWH(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724B320 Offset: 0x724B320 VA: 0x724B320
	public int get_FillType() { }

	[CompilerGenerated]
	// RVA: 0x724B328 Offset: 0x724B328 VA: 0x724B328
	private void set_FillType(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B330 Offset: 0x724B330 VA: 0x724B330
	public Vector2 get_BorderLR() { }

	[CompilerGenerated]
	// RVA: 0x724B338 Offset: 0x724B338 VA: 0x724B338
	private void set_BorderLR(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724B340 Offset: 0x724B340 VA: 0x724B340
	public Vector2 get_BorderTB() { }

	[CompilerGenerated]
	// RVA: 0x724B348 Offset: 0x724B348 VA: 0x724B348
	private void set_BorderTB(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724B350 Offset: 0x724B350 VA: 0x724B350
	public bool get_CenterInvisible() { }

	[CompilerGenerated]
	// RVA: 0x724B358 Offset: 0x724B358 VA: 0x724B358
	private void set_CenterInvisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724B360 Offset: 0x724B360 VA: 0x724B360
	public int get_FillDir() { }

	[CompilerGenerated]
	// RVA: 0x724B368 Offset: 0x724B368 VA: 0x724B368
	private void set_FillDir(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B370 Offset: 0x724B370 VA: 0x724B370
	public float get_FillAmount() { }

	[CompilerGenerated]
	// RVA: 0x724B378 Offset: 0x724B378 VA: 0x724B378
	private void set_FillAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x724B380 Offset: 0x724B380 VA: 0x724B380
	public bool get_InvertFill() { }

	[CompilerGenerated]
	// RVA: 0x724B388 Offset: 0x724B388 VA: 0x724B388
	private void set_InvertFill(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724B390 Offset: 0x724B390 VA: 0x724B390
	public int get_Flip() { }

	[CompilerGenerated]
	// RVA: 0x724B398 Offset: 0x724B398 VA: 0x724B398
	private void set_Flip(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B3A0 Offset: 0x724B3A0 VA: 0x724B3A0
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x724B3A8 Offset: 0x724B3A8 VA: 0x724B3A8
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B3B0 Offset: 0x724B3B0 VA: 0x724B3B0
	public int get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x724B3B8 Offset: 0x724B3B8 VA: 0x724B3B8
	private void set_Gradient(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B3C0 Offset: 0x724B3C0 VA: 0x724B3C0
	public int get_GradientTop() { }

	[CompilerGenerated]
	// RVA: 0x724B3C8 Offset: 0x724B3C8 VA: 0x724B3C8
	private void set_GradientTop(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B3D0 Offset: 0x724B3D0 VA: 0x724B3D0
	public int get_GradientBottom() { }

	[CompilerGenerated]
	// RVA: 0x724B3D8 Offset: 0x724B3D8 VA: 0x724B3D8
	private void set_GradientBottom(int value) { }

	[CompilerGenerated]
	// RVA: 0x724B3E0 Offset: 0x724B3E0 VA: 0x724B3E0
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x724B3E8 Offset: 0x724B3E8 VA: 0x724B3E8
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724B3F0 Offset: 0x724B3F0 VA: 0x724B3F0
	public float get_GradientTopAlpha() { }

	[CompilerGenerated]
	// RVA: 0x724B3F8 Offset: 0x724B3F8 VA: 0x724B3F8
	private void set_GradientTopAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724B400 Offset: 0x724B400 VA: 0x724B400
	public float get_GradientBottomAlpha() { }

	[CompilerGenerated]
	// RVA: 0x724B408 Offset: 0x724B408 VA: 0x724B408
	private void set_GradientBottomAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724B410 Offset: 0x724B410 VA: 0x724B410
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724B418 Offset: 0x724B418 VA: 0x724B418
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724B424 Offset: 0x724B424 VA: 0x724B424
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724B834 Offset: 0x724B834 VA: 0x724B834
	public void OnDestroy() { }

	// RVA: 0x724BA4C Offset: 0x724BA4C VA: 0x724BA4C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
