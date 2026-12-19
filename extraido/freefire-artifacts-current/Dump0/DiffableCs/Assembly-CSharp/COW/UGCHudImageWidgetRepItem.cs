// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudImageWidgetRepItem // TypeDefIndex: 14005
{

	// Fields
	public const int PROP_ID_COLOR = -39000;
	public const int PROP_ID_SPRITENAME = -39001;
	public const int PROP_ID_ALPHA = -39002;
	public const int PROP_ID_SPRITEFLIP = -39003;
	public const int PROP_ID_SPRITETYPE = -39004;
	public const int PROP_ID_CENTERINVISIBLE = -39005;
	public const int PROP_ID_FILLDIR = -39006;
	public const int PROP_ID_FILLAMOUNT = -39007;
	public const int PROP_ID_INVERTFILL = -39008;
	public const int PROP_ID_GRADIENT = -39009;
	public const int PROP_ID_GRADIENTTOP = -39010;
	public const int PROP_ID_GRADIENTBOTTOM = -39011;
	public const int PROP_ID_GRADIENTTOPALPHA = -39012;
	public const int PROP_ID_GRADIENTBOTTOMALPHA = -39013;
	public const int PROP_ID_ISAPPLYANIMATION = -39014;
	public const int PROP_ID_ATLASID = -39015;
	public const int PROP_ID_FRAMERATE = -39016;
	public const int PROP_ID_LOOP = -39017;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnColorChangeEvent; // 0x18
	public Action<string> OnSpriteNameChangeEvent; // 0x20
	public Action<float> OnAlphaChangeEvent; // 0x28
	public Action<int> OnSpriteFlipChangeEvent; // 0x30
	public Action<int> OnSpriteTypeChangeEvent; // 0x38
	public Action<bool> OnCenterInvisibleChangeEvent; // 0x40
	public Action<int> OnFillDirChangeEvent; // 0x48
	public Action<float> OnFillAmountChangeEvent; // 0x50
	public Action<bool> OnInvertFillChangeEvent; // 0x58
	public Action<int> OnGradientChangeEvent; // 0x60
	public Action<int> OnGradientTopChangeEvent; // 0x68
	public Action<int> OnGradientBottomChangeEvent; // 0x70
	public Action<float> OnGradientTopAlphaChangeEvent; // 0x78
	public Action<float> OnGradientBottomAlphaChangeEvent; // 0x80
	public Action<bool> OnIsApplyAnimationChangeEvent; // 0x88
	public Action<string> OnAtlasIDChangeEvent; // 0x90
	public Action<int> OnFrameRateChangeEvent; // 0x98
	public Action<bool> OnLoopChangeEvent; // 0xA0
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0xA8
	[CompilerGenerated]
	private string <SpriteName>k__BackingField; // 0xB0
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0xB8
	[CompilerGenerated]
	private int <SpriteFlip>k__BackingField; // 0xBC
	[CompilerGenerated]
	private int <SpriteType>k__BackingField; // 0xC0
	[CompilerGenerated]
	private bool <CenterInvisible>k__BackingField; // 0xC4
	[CompilerGenerated]
	private int <FillDir>k__BackingField; // 0xC8
	[CompilerGenerated]
	private float <FillAmount>k__BackingField; // 0xCC
	[CompilerGenerated]
	private bool <InvertFill>k__BackingField; // 0xD0
	[CompilerGenerated]
	private int <Gradient>k__BackingField; // 0xD4
	[CompilerGenerated]
	private int <GradientTop>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <GradientBottom>k__BackingField; // 0xDC
	[CompilerGenerated]
	private float <GradientTopAlpha>k__BackingField; // 0xE0
	[CompilerGenerated]
	private float <GradientBottomAlpha>k__BackingField; // 0xE4
	[CompilerGenerated]
	private bool <IsApplyAnimation>k__BackingField; // 0xE8
	[CompilerGenerated]
	private string <AtlasID>k__BackingField; // 0xF0
	[CompilerGenerated]
	private int <FrameRate>k__BackingField; // 0xF8
	[CompilerGenerated]
	private bool <Loop>k__BackingField; // 0xFC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x100

	// Properties
	public int Color { get; set; }
	public string SpriteName { get; set; }
	public float Alpha { get; set; }
	public int SpriteFlip { get; set; }
	public int SpriteType { get; set; }
	public bool CenterInvisible { get; set; }
	public int FillDir { get; set; }
	public float FillAmount { get; set; }
	public bool InvertFill { get; set; }
	public int Gradient { get; set; }
	public int GradientTop { get; set; }
	public int GradientBottom { get; set; }
	public float GradientTopAlpha { get; set; }
	public float GradientBottomAlpha { get; set; }
	public bool IsApplyAnimation { get; set; }
	public string AtlasID { get; set; }
	public int FrameRate { get; set; }
	public bool Loop { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712D8CC Offset: 0x712D8CC VA: 0x712D8CC
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x712D8D4 Offset: 0x712D8D4 VA: 0x712D8D4
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D8DC Offset: 0x712D8DC VA: 0x712D8DC
	public string get_SpriteName() { }

	[CompilerGenerated]
	// RVA: 0x712D8E4 Offset: 0x712D8E4 VA: 0x712D8E4
	private void set_SpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x712D8EC Offset: 0x712D8EC VA: 0x712D8EC
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x712D8F4 Offset: 0x712D8F4 VA: 0x712D8F4
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712D8FC Offset: 0x712D8FC VA: 0x712D8FC
	public int get_SpriteFlip() { }

	[CompilerGenerated]
	// RVA: 0x712D904 Offset: 0x712D904 VA: 0x712D904
	private void set_SpriteFlip(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D90C Offset: 0x712D90C VA: 0x712D90C
	public int get_SpriteType() { }

	[CompilerGenerated]
	// RVA: 0x712D914 Offset: 0x712D914 VA: 0x712D914
	private void set_SpriteType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D91C Offset: 0x712D91C VA: 0x712D91C
	public bool get_CenterInvisible() { }

	[CompilerGenerated]
	// RVA: 0x712D924 Offset: 0x712D924 VA: 0x712D924
	private void set_CenterInvisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712D92C Offset: 0x712D92C VA: 0x712D92C
	public int get_FillDir() { }

	[CompilerGenerated]
	// RVA: 0x712D934 Offset: 0x712D934 VA: 0x712D934
	private void set_FillDir(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D93C Offset: 0x712D93C VA: 0x712D93C
	public float get_FillAmount() { }

	[CompilerGenerated]
	// RVA: 0x712D944 Offset: 0x712D944 VA: 0x712D944
	private void set_FillAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x712D94C Offset: 0x712D94C VA: 0x712D94C
	public bool get_InvertFill() { }

	[CompilerGenerated]
	// RVA: 0x712D954 Offset: 0x712D954 VA: 0x712D954
	private void set_InvertFill(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712D95C Offset: 0x712D95C VA: 0x712D95C
	public int get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x712D964 Offset: 0x712D964 VA: 0x712D964
	private void set_Gradient(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D96C Offset: 0x712D96C VA: 0x712D96C
	public int get_GradientTop() { }

	[CompilerGenerated]
	// RVA: 0x712D974 Offset: 0x712D974 VA: 0x712D974
	private void set_GradientTop(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D97C Offset: 0x712D97C VA: 0x712D97C
	public int get_GradientBottom() { }

	[CompilerGenerated]
	// RVA: 0x712D984 Offset: 0x712D984 VA: 0x712D984
	private void set_GradientBottom(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D98C Offset: 0x712D98C VA: 0x712D98C
	public float get_GradientTopAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712D994 Offset: 0x712D994 VA: 0x712D994
	private void set_GradientTopAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712D99C Offset: 0x712D99C VA: 0x712D99C
	public float get_GradientBottomAlpha() { }

	[CompilerGenerated]
	// RVA: 0x712D9A4 Offset: 0x712D9A4 VA: 0x712D9A4
	private void set_GradientBottomAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712D9AC Offset: 0x712D9AC VA: 0x712D9AC
	public bool get_IsApplyAnimation() { }

	[CompilerGenerated]
	// RVA: 0x712D9B4 Offset: 0x712D9B4 VA: 0x712D9B4
	private void set_IsApplyAnimation(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712D9BC Offset: 0x712D9BC VA: 0x712D9BC
	public string get_AtlasID() { }

	[CompilerGenerated]
	// RVA: 0x712D9C4 Offset: 0x712D9C4 VA: 0x712D9C4
	private void set_AtlasID(string value) { }

	[CompilerGenerated]
	// RVA: 0x712D9CC Offset: 0x712D9CC VA: 0x712D9CC
	public int get_FrameRate() { }

	[CompilerGenerated]
	// RVA: 0x712D9D4 Offset: 0x712D9D4 VA: 0x712D9D4
	private void set_FrameRate(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D9DC Offset: 0x712D9DC VA: 0x712D9DC
	public bool get_Loop() { }

	[CompilerGenerated]
	// RVA: 0x712D9E4 Offset: 0x712D9E4 VA: 0x712D9E4
	private void set_Loop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712D9EC Offset: 0x712D9EC VA: 0x712D9EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712D9F4 Offset: 0x712D9F4 VA: 0x712D9F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712DA00 Offset: 0x712DA00 VA: 0x712DA00
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712DDE0 Offset: 0x712DDE0 VA: 0x712DDE0
	public void OnDestroy() { }

	// RVA: 0x712DFE8 Offset: 0x712DFE8 VA: 0x712DFE8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
