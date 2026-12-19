// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDistanceVisibilityRepItem // TypeDefIndex: 13967
{

	// Fields
	public const int PROP_ID_DISTANCESOURCE = -490000;
	public const int PROP_ID_CUSTOMSOURCEENTITY = -490001;
	public const int PROP_ID_DISTANCESPACE = -490002;
	public const int PROP_ID_FADESTARTDISTANCE = -490003;
	public const int PROP_ID_FADEENDDISTANCE = -490004;
	public const int PROP_ID_FADECURVE = -490005;
	public const int PROP_ID_HIDETHRESHOLD = -490006;
	public const int PROP_ID_SCALECURVE = -490007;
	public const int PROP_ID_SCREENSIZECLAMP = -490008;
	public const int PROP_ID_MINSCREENSIZE = -490009;
	public const int PROP_ID_MAXSCREENSIZE = -490010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDistanceSourceChangeEvent; // 0x18
	public Action<string> OnCustomSourceEntityChangeEvent; // 0x20
	public Action<int> OnDistanceSpaceChangeEvent; // 0x28
	public Action<float> OnFadeStartDistanceChangeEvent; // 0x30
	public Action<float> OnFadeEndDistanceChangeEvent; // 0x38
	public Action<List<object>> OnFadeCurveChangeEvent; // 0x40
	public Action<float> OnHideThresholdChangeEvent; // 0x48
	public Action<List<object>> OnScaleCurveChangeEvent; // 0x50
	public Action<bool> OnScreenSizeClampChangeEvent; // 0x58
	public Action<Vector2> OnMinScreenSizeChangeEvent; // 0x60
	public Action<Vector2> OnMaxScreenSizeChangeEvent; // 0x68
	[CompilerGenerated]
	private int <DistanceSource>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <CustomSourceEntity>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <DistanceSpace>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <FadeStartDistance>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <FadeEndDistance>k__BackingField; // 0x88
	[CompilerGenerated]
	private List<object> <FadeCurve>k__BackingField; // 0x90
	[CompilerGenerated]
	private float <HideThreshold>k__BackingField; // 0x98
	[CompilerGenerated]
	private List<object> <ScaleCurve>k__BackingField; // 0xA0
	[CompilerGenerated]
	private bool <ScreenSizeClamp>k__BackingField; // 0xA8
	[CompilerGenerated]
	private Vector2 <MinScreenSize>k__BackingField; // 0xAC
	[CompilerGenerated]
	private Vector2 <MaxScreenSize>k__BackingField; // 0xB4
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xC0

	// Properties
	public int DistanceSource { get; set; }
	public string CustomSourceEntity { get; set; }
	public int DistanceSpace { get; set; }
	public float FadeStartDistance { get; set; }
	public float FadeEndDistance { get; set; }
	public List<object> FadeCurve { get; set; }
	public float HideThreshold { get; set; }
	public List<object> ScaleCurve { get; set; }
	public bool ScreenSizeClamp { get; set; }
	public Vector2 MinScreenSize { get; set; }
	public Vector2 MaxScreenSize { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC899C Offset: 0x6FC899C VA: 0x6FC899C
	public int get_DistanceSource() { }

	[CompilerGenerated]
	// RVA: 0x6FC89A4 Offset: 0x6FC89A4 VA: 0x6FC89A4
	private void set_DistanceSource(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89AC Offset: 0x6FC89AC VA: 0x6FC89AC
	public string get_CustomSourceEntity() { }

	[CompilerGenerated]
	// RVA: 0x6FC89B4 Offset: 0x6FC89B4 VA: 0x6FC89B4
	private void set_CustomSourceEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89BC Offset: 0x6FC89BC VA: 0x6FC89BC
	public int get_DistanceSpace() { }

	[CompilerGenerated]
	// RVA: 0x6FC89C4 Offset: 0x6FC89C4 VA: 0x6FC89C4
	private void set_DistanceSpace(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89CC Offset: 0x6FC89CC VA: 0x6FC89CC
	public float get_FadeStartDistance() { }

	[CompilerGenerated]
	// RVA: 0x6FC89D4 Offset: 0x6FC89D4 VA: 0x6FC89D4
	private void set_FadeStartDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89DC Offset: 0x6FC89DC VA: 0x6FC89DC
	public float get_FadeEndDistance() { }

	[CompilerGenerated]
	// RVA: 0x6FC89E4 Offset: 0x6FC89E4 VA: 0x6FC89E4
	private void set_FadeEndDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89EC Offset: 0x6FC89EC VA: 0x6FC89EC
	public List<object> get_FadeCurve() { }

	[CompilerGenerated]
	// RVA: 0x6FC89F4 Offset: 0x6FC89F4 VA: 0x6FC89F4
	private void set_FadeCurve(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC89FC Offset: 0x6FC89FC VA: 0x6FC89FC
	public float get_HideThreshold() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A04 Offset: 0x6FC8A04 VA: 0x6FC8A04
	private void set_HideThreshold(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8A0C Offset: 0x6FC8A0C VA: 0x6FC8A0C
	public List<object> get_ScaleCurve() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A14 Offset: 0x6FC8A14 VA: 0x6FC8A14
	private void set_ScaleCurve(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8A1C Offset: 0x6FC8A1C VA: 0x6FC8A1C
	public bool get_ScreenSizeClamp() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A24 Offset: 0x6FC8A24 VA: 0x6FC8A24
	private void set_ScreenSizeClamp(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8A2C Offset: 0x6FC8A2C VA: 0x6FC8A2C
	public Vector2 get_MinScreenSize() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A34 Offset: 0x6FC8A34 VA: 0x6FC8A34
	private void set_MinScreenSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8A3C Offset: 0x6FC8A3C VA: 0x6FC8A3C
	public Vector2 get_MaxScreenSize() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A44 Offset: 0x6FC8A44 VA: 0x6FC8A44
	private void set_MaxScreenSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8A4C Offset: 0x6FC8A4C VA: 0x6FC8A4C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC8A54 Offset: 0x6FC8A54 VA: 0x6FC8A54
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC8A5C Offset: 0x6FC8A5C VA: 0x6FC8A5C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC8D60 Offset: 0x6FC8D60 VA: 0x6FC8D60
	public void OnDestroy() { }

	// RVA: 0x6FC8EF8 Offset: 0x6FC8EF8 VA: 0x6FC8EF8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
