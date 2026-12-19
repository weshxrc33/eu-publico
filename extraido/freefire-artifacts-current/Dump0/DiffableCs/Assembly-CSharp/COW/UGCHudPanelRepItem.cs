// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudPanelRepItem // TypeDefIndex: 14010
{

	// Fields
	public const int PROP_ID_ALPHA = -265000;
	public const int PROP_ID_BGFILL = -265001;
	public const int PROP_ID_BGNAME = -265002;
	public const int PROP_ID_BGCOLOR = -265003;
	public const int PROP_ID_BGSIZEDELTA = -265004;
	public const int PROP_ID_BGALPHA = -265005;
	public const int PROP_ID_CLIPPINGTYPE = -265006;
	public const int PROP_ID_MASKNAME = -265007;
	public const int PROP_ID_SOFTNESS = -265008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAlphaChangeEvent; // 0x18
	public Action<bool> OnBgFillChangeEvent; // 0x20
	public Action<string> OnBgNameChangeEvent; // 0x28
	public Action<int> OnBgColorChangeEvent; // 0x30
	public Action<Vector2> OnBgSizeDeltaChangeEvent; // 0x38
	public Action<float> OnBgAlphaChangeEvent; // 0x40
	public Action<int> OnClippingTypeChangeEvent; // 0x48
	public Action<string> OnMaskNameChangeEvent; // 0x50
	public Action<Vector2> OnSoftnessChangeEvent; // 0x58
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <BgFill>k__BackingField; // 0x64
	[CompilerGenerated]
	private string <BgName>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <BgColor>k__BackingField; // 0x70
	[CompilerGenerated]
	private Vector2 <BgSizeDelta>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <BgAlpha>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <ClippingType>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <MaskName>k__BackingField; // 0x88
	[CompilerGenerated]
	private Vector2 <Softness>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public float Alpha { get; set; }
	public bool BgFill { get; set; }
	public string BgName { get; set; }
	public int BgColor { get; set; }
	public Vector2 BgSizeDelta { get; set; }
	public float BgAlpha { get; set; }
	public int ClippingType { get; set; }
	public string MaskName { get; set; }
	public Vector2 Softness { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7130DEC Offset: 0x7130DEC VA: 0x7130DEC
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x7130DF4 Offset: 0x7130DF4 VA: 0x7130DF4
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x7130DFC Offset: 0x7130DFC VA: 0x7130DFC
	public bool get_BgFill() { }

	[CompilerGenerated]
	// RVA: 0x7130E04 Offset: 0x7130E04 VA: 0x7130E04
	private void set_BgFill(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7130E0C Offset: 0x7130E0C VA: 0x7130E0C
	public string get_BgName() { }

	[CompilerGenerated]
	// RVA: 0x7130E14 Offset: 0x7130E14 VA: 0x7130E14
	private void set_BgName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7130E1C Offset: 0x7130E1C VA: 0x7130E1C
	public int get_BgColor() { }

	[CompilerGenerated]
	// RVA: 0x7130E24 Offset: 0x7130E24 VA: 0x7130E24
	private void set_BgColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x7130E2C Offset: 0x7130E2C VA: 0x7130E2C
	public Vector2 get_BgSizeDelta() { }

	[CompilerGenerated]
	// RVA: 0x7130E34 Offset: 0x7130E34 VA: 0x7130E34
	private void set_BgSizeDelta(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x7130E3C Offset: 0x7130E3C VA: 0x7130E3C
	public float get_BgAlpha() { }

	[CompilerGenerated]
	// RVA: 0x7130E44 Offset: 0x7130E44 VA: 0x7130E44
	private void set_BgAlpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x7130E4C Offset: 0x7130E4C VA: 0x7130E4C
	public int get_ClippingType() { }

	[CompilerGenerated]
	// RVA: 0x7130E54 Offset: 0x7130E54 VA: 0x7130E54
	private void set_ClippingType(int value) { }

	[CompilerGenerated]
	// RVA: 0x7130E5C Offset: 0x7130E5C VA: 0x7130E5C
	public string get_MaskName() { }

	[CompilerGenerated]
	// RVA: 0x7130E64 Offset: 0x7130E64 VA: 0x7130E64
	private void set_MaskName(string value) { }

	[CompilerGenerated]
	// RVA: 0x7130E6C Offset: 0x7130E6C VA: 0x7130E6C
	public Vector2 get_Softness() { }

	[CompilerGenerated]
	// RVA: 0x7130E74 Offset: 0x7130E74 VA: 0x7130E74
	private void set_Softness(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x7130E7C Offset: 0x7130E7C VA: 0x7130E7C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7130E84 Offset: 0x7130E84 VA: 0x7130E84
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7130E8C Offset: 0x7130E8C VA: 0x7130E8C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7131138 Offset: 0x7131138 VA: 0x7131138
	public void OnDestroy() { }

	// RVA: 0x71312B0 Offset: 0x71312B0 VA: 0x71312B0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
