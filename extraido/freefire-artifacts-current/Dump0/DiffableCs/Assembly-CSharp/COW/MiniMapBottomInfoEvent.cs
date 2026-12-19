// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MiniMapBottomInfoEvent : GEvent // TypeDefIndex: 21692
{

	// Fields
	public MiniMapBottomInfoEvent.EMiniMapBottomInfoStyle Style; // 0x10
	[CompilerGenerated]
	private ResourceID <IconRes>k__BackingField; // 0x14
	public bool IconResMakePixelPerfect; // 0x18
	[CompilerGenerated]
	private Nullable<Vector2Int> <IconSize>k__BackingField; // 0x1C
	[CompilerGenerated]
	private ResourceID <VfxRes>k__BackingField; // 0x28
	[CompilerGenerated]
	private ResourceID <WarningVfxRes>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <Info>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <ShowProgressBar>k__BackingField; // 0x38
	[CompilerGenerated]
	private Color <Color1>k__BackingField; // 0x3C
	[CompilerGenerated]
	private Color <Color2>k__BackingField; // 0x4C
	[CompilerGenerated]
	private Nullable<Color> <FrontColor>k__BackingField; // 0x5C
	[CompilerGenerated]
	private UIBasicSprite.ApplyGradient <Gradient>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <TotalTime>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <StartTime>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <ShouldTurnRed>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <RedTime>k__BackingField; // 0x80
	[CompilerGenerated]
	private Nullable<Color> <FullOverwriteNormalColor>k__BackingField; // 0x84
	[CompilerGenerated]
	private Nullable<Color> <FullOverwriteWarningColor>k__BackingField; // 0x98
	[CompilerGenerated]
	private Nullable<Color> <WarningColor1>k__BackingField; // 0xAC
	[CompilerGenerated]
	private Nullable<Color> <WarningColor2>k__BackingField; // 0xC0
	[CompilerGenerated]
	private Nullable<Color> <WarningFrontColor>k__BackingField; // 0xD4
	[CompilerGenerated]
	private Func<float> <GetProgressValue>k__BackingField; // 0xE8
	[CompilerGenerated]
	private bool <VfxFollowProgress>k__BackingField; // 0xF0

	// Properties
	public ResourceID IconRes { get; set; }
	public Nullable<Vector2Int> IconSize { get; set; }
	public ResourceID VfxRes { get; set; }
	public ResourceID WarningVfxRes { get; set; }
	public string Info { get; set; }
	public bool ShowProgressBar { get; set; }
	public Color Color1 { get; set; }
	public Color Color2 { get; set; }
	public Nullable<Color> FrontColor { get; set; }
	public UIBasicSprite.ApplyGradient Gradient { get; set; }
	public float TotalTime { get; set; }
	public float StartTime { get; set; }
	public bool ShouldTurnRed { get; set; }
	public float RedTime { get; set; }
	public Nullable<Color> FullOverwriteNormalColor { get; set; }
	public Nullable<Color> FullOverwriteWarningColor { get; set; }
	public Nullable<Color> WarningColor1 { get; set; }
	public Nullable<Color> WarningColor2 { get; set; }
	public Nullable<Color> WarningFrontColor { get; set; }
	public Func<float> GetProgressValue { get; set; }
	public bool VfxFollowProgress { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3711B8C Offset: 0x3711B8C VA: 0x3711B8C
	public ResourceID get_IconRes() { }

	[CompilerGenerated]
	// RVA: 0x3711B94 Offset: 0x3711B94 VA: 0x3711B94
	public void set_IconRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x3711B9C Offset: 0x3711B9C VA: 0x3711B9C
	public Nullable<Vector2Int> get_IconSize() { }

	[CompilerGenerated]
	// RVA: 0x3711BAC Offset: 0x3711BAC VA: 0x3711BAC
	public void set_IconSize(Nullable<Vector2Int> value) { }

	[CompilerGenerated]
	// RVA: 0x3711BB8 Offset: 0x3711BB8 VA: 0x3711BB8
	public ResourceID get_VfxRes() { }

	[CompilerGenerated]
	// RVA: 0x3711BC0 Offset: 0x3711BC0 VA: 0x3711BC0
	public void set_VfxRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x3711BC8 Offset: 0x3711BC8 VA: 0x3711BC8
	public ResourceID get_WarningVfxRes() { }

	[CompilerGenerated]
	// RVA: 0x3711BD0 Offset: 0x3711BD0 VA: 0x3711BD0
	public void set_WarningVfxRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x3711BD8 Offset: 0x3711BD8 VA: 0x3711BD8
	public string get_Info() { }

	[CompilerGenerated]
	// RVA: 0x3711BE0 Offset: 0x3711BE0 VA: 0x3711BE0
	public void set_Info(string value) { }

	[CompilerGenerated]
	// RVA: 0x3711BE8 Offset: 0x3711BE8 VA: 0x3711BE8
	public bool get_ShowProgressBar() { }

	[CompilerGenerated]
	// RVA: 0x3711BF0 Offset: 0x3711BF0 VA: 0x3711BF0
	public void set_ShowProgressBar(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3711BF8 Offset: 0x3711BF8 VA: 0x3711BF8
	public Color get_Color1() { }

	[CompilerGenerated]
	// RVA: 0x3711C04 Offset: 0x3711C04 VA: 0x3711C04
	public void set_Color1(Color value) { }

	[CompilerGenerated]
	// RVA: 0x3711C10 Offset: 0x3711C10 VA: 0x3711C10
	public Color get_Color2() { }

	[CompilerGenerated]
	// RVA: 0x3711C1C Offset: 0x3711C1C VA: 0x3711C1C
	public void set_Color2(Color value) { }

	[CompilerGenerated]
	// RVA: 0x3711C28 Offset: 0x3711C28 VA: 0x3711C28
	public Nullable<Color> get_FrontColor() { }

	[CompilerGenerated]
	// RVA: 0x3711C3C Offset: 0x3711C3C VA: 0x3711C3C
	public void set_FrontColor(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711C50 Offset: 0x3711C50 VA: 0x3711C50
	public UIBasicSprite.ApplyGradient get_Gradient() { }

	[CompilerGenerated]
	// RVA: 0x3711C58 Offset: 0x3711C58 VA: 0x3711C58
	public void set_Gradient(UIBasicSprite.ApplyGradient value) { }

	[CompilerGenerated]
	// RVA: 0x3711C60 Offset: 0x3711C60 VA: 0x3711C60
	public float get_TotalTime() { }

	[CompilerGenerated]
	// RVA: 0x3711C68 Offset: 0x3711C68 VA: 0x3711C68
	public void set_TotalTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x3711C70 Offset: 0x3711C70 VA: 0x3711C70
	public float get_StartTime() { }

	[CompilerGenerated]
	// RVA: 0x3711C78 Offset: 0x3711C78 VA: 0x3711C78
	public void set_StartTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x3711C80 Offset: 0x3711C80 VA: 0x3711C80
	public bool get_ShouldTurnRed() { }

	[CompilerGenerated]
	// RVA: 0x3711C88 Offset: 0x3711C88 VA: 0x3711C88
	public void set_ShouldTurnRed(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3711C90 Offset: 0x3711C90 VA: 0x3711C90
	public float get_RedTime() { }

	[CompilerGenerated]
	// RVA: 0x3711C98 Offset: 0x3711C98 VA: 0x3711C98
	public void set_RedTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x3711CA0 Offset: 0x3711CA0 VA: 0x3711CA0
	public Nullable<Color> get_FullOverwriteNormalColor() { }

	[CompilerGenerated]
	// RVA: 0x3711CB4 Offset: 0x3711CB4 VA: 0x3711CB4
	public void set_FullOverwriteNormalColor(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711CC8 Offset: 0x3711CC8 VA: 0x3711CC8
	public Nullable<Color> get_FullOverwriteWarningColor() { }

	[CompilerGenerated]
	// RVA: 0x3711CDC Offset: 0x3711CDC VA: 0x3711CDC
	public void set_FullOverwriteWarningColor(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711CF0 Offset: 0x3711CF0 VA: 0x3711CF0
	public Nullable<Color> get_WarningColor1() { }

	[CompilerGenerated]
	// RVA: 0x3711D04 Offset: 0x3711D04 VA: 0x3711D04
	public void set_WarningColor1(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711D18 Offset: 0x3711D18 VA: 0x3711D18
	public Nullable<Color> get_WarningColor2() { }

	[CompilerGenerated]
	// RVA: 0x3711D2C Offset: 0x3711D2C VA: 0x3711D2C
	public void set_WarningColor2(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711D40 Offset: 0x3711D40 VA: 0x3711D40
	public Nullable<Color> get_WarningFrontColor() { }

	[CompilerGenerated]
	// RVA: 0x3711D54 Offset: 0x3711D54 VA: 0x3711D54
	public void set_WarningFrontColor(Nullable<Color> value) { }

	[CompilerGenerated]
	// RVA: 0x3711D68 Offset: 0x3711D68 VA: 0x3711D68
	public Func<float> get_GetProgressValue() { }

	[CompilerGenerated]
	// RVA: 0x3711D70 Offset: 0x3711D70 VA: 0x3711D70
	public void set_GetProgressValue(Func<float> value) { }

	[CompilerGenerated]
	// RVA: 0x3711D78 Offset: 0x3711D78 VA: 0x3711D78
	public bool get_VfxFollowProgress() { }

	[CompilerGenerated]
	// RVA: 0x3711D80 Offset: 0x3711D80 VA: 0x3711D80
	public void set_VfxFollowProgress(bool value) { }

	// RVA: 0x3711D88 Offset: 0x3711D88 VA: 0x3711D88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMiniMapBottomInfoStyle // TypeDefIndex: 21691
{

	// Fields
	public int value__; // 0x0
	public const MiniMapBottomInfoEvent.EMiniMapBottomInfoStyle Default = 0;
	public const MiniMapBottomInfoEvent.EMiniMapBottomInfoStyle SafeZone = 1;
}
