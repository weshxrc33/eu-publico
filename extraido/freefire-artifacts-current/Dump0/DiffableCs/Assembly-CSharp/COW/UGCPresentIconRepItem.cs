// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPresentIconRepItem // TypeDefIndex: 14087
{

	// Fields
	public const int PROP_ID_ICONTYPE = -35000;
	public const int PROP_ID_COLOR = -35001;
	public const int PROP_ID_SCALE = -35002;
	public const int PROP_ID_OFFSET = -35003;
	public const int PROP_ID_FOLLOWTARGET = -35004;
	public const int PROP_ID_IGNOREDEPTH = -35005;
	public const int PROP_ID_ALWAYSINSCREEN = -35006;
	public const int PROP_ID_ISBILLBOARD = -35007;
	public const int PROP_ID_ROTATOR = -35008;
	public const int PROP_ID_SCALEVECTOR = -35009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnIconTypeChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<float> OnScaleChangeEvent; // 0x28
	public Action<Vector3> OnOffsetChangeEvent; // 0x30
	public Action<string> OnFollowTargetChangeEvent; // 0x38
	public Action<bool> OnIgnoreDepthChangeEvent; // 0x40
	public Action<bool> OnAlwaysInScreenChangeEvent; // 0x48
	public Action<bool> OnIsBillboardChangeEvent; // 0x50
	public Action<Vector3> OnRotatorChangeEvent; // 0x58
	public Action<Vector3> OnScaleVectorChangeEvent; // 0x60
	[CompilerGenerated]
	private string <IconType>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <IgnoreDepth>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <AlwaysInScreen>k__BackingField; // 0x91
	[CompilerGenerated]
	private bool <IsBillboard>k__BackingField; // 0x92
	[CompilerGenerated]
	private Vector3 <Rotator>k__BackingField; // 0x94
	[CompilerGenerated]
	private Vector3 <ScaleVector>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB0

	// Properties
	public string IconType { get; set; }
	public int Color { get; set; }
	public float Scale { get; set; }
	public Vector3 Offset { get; set; }
	public string FollowTarget { get; set; }
	public bool IgnoreDepth { get; set; }
	public bool AlwaysInScreen { get; set; }
	public bool IsBillboard { get; set; }
	public Vector3 Rotator { get; set; }
	public Vector3 ScaleVector { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7793BE8 Offset: 0x7793BE8 VA: 0x7793BE8
	public string get_IconType() { }

	[CompilerGenerated]
	// RVA: 0x7793BF0 Offset: 0x7793BF0 VA: 0x7793BF0
	private void set_IconType(string value) { }

	[CompilerGenerated]
	// RVA: 0x7793BF8 Offset: 0x7793BF8 VA: 0x7793BF8
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7793C00 Offset: 0x7793C00 VA: 0x7793C00
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7793C08 Offset: 0x7793C08 VA: 0x7793C08
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x7793C10 Offset: 0x7793C10 VA: 0x7793C10
	private void set_Scale(float value) { }

	[CompilerGenerated]
	// RVA: 0x7793C18 Offset: 0x7793C18 VA: 0x7793C18
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7793C24 Offset: 0x7793C24 VA: 0x7793C24
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7793C30 Offset: 0x7793C30 VA: 0x7793C30
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x7793C38 Offset: 0x7793C38 VA: 0x7793C38
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x7793C40 Offset: 0x7793C40 VA: 0x7793C40
	public bool get_IgnoreDepth() { }

	[CompilerGenerated]
	// RVA: 0x7793C48 Offset: 0x7793C48 VA: 0x7793C48
	private void set_IgnoreDepth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7793C50 Offset: 0x7793C50 VA: 0x7793C50
	public bool get_AlwaysInScreen() { }

	[CompilerGenerated]
	// RVA: 0x7793C58 Offset: 0x7793C58 VA: 0x7793C58
	private void set_AlwaysInScreen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7793C60 Offset: 0x7793C60 VA: 0x7793C60
	public bool get_IsBillboard() { }

	[CompilerGenerated]
	// RVA: 0x7793C68 Offset: 0x7793C68 VA: 0x7793C68
	private void set_IsBillboard(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7793C70 Offset: 0x7793C70 VA: 0x7793C70
	public Vector3 get_Rotator() { }

	[CompilerGenerated]
	// RVA: 0x7793C7C Offset: 0x7793C7C VA: 0x7793C7C
	private void set_Rotator(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7793C88 Offset: 0x7793C88 VA: 0x7793C88
	public Vector3 get_ScaleVector() { }

	[CompilerGenerated]
	// RVA: 0x7793C94 Offset: 0x7793C94 VA: 0x7793C94
	private void set_ScaleVector(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7793CA0 Offset: 0x7793CA0 VA: 0x7793CA0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7793CA8 Offset: 0x7793CA8 VA: 0x7793CA8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7793CB0 Offset: 0x7793CB0 VA: 0x7793CB0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7793F80 Offset: 0x7793F80 VA: 0x7793F80
	public void OnDestroy() { }

	// RVA: 0x7794108 Offset: 0x7794108 VA: 0x7794108
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
