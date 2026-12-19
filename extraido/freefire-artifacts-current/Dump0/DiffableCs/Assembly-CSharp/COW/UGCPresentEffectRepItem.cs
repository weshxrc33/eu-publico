// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPresentEffectRepItem // TypeDefIndex: 14086
{

	// Fields
	public const int PROP_ID_EFFECTTYPE = -37000;
	public const int PROP_ID_COLOR = -37001;
	public const int PROP_ID_PRESENTEFFECTSCALE = -37002;
	public const int PROP_ID_OFFSET = -37003;
	public const int PROP_ID_FOLLOWTARGET = -37004;
	public const int PROP_ID_ROTATOR = -37005;
	public const int PROP_ID_SCALEVECTOR = -37006;
	public const int PROP_ID_PLAYSPEED = -37007;
	public const int PROP_ID_SHOWTEXTURE = -37008;
	public const int PROP_ID_DIFFUSEALPHA = -37009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnEffectTypeChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<float> OnPresentEffectScaleChangeEvent; // 0x28
	public Action<Vector3> OnOffsetChangeEvent; // 0x30
	public Action<string> OnFollowTargetChangeEvent; // 0x38
	public Action<Vector3> OnRotatorChangeEvent; // 0x40
	public Action<Vector3> OnScaleVectorChangeEvent; // 0x48
	public Action<int> OnPlaySpeedChangeEvent; // 0x50
	public Action<string> OnShowTextureChangeEvent; // 0x58
	[CompilerGenerated]
	private string <EffectType>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <PresentEffectScale>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x80
	[CompilerGenerated]
	private Vector3 <Rotator>k__BackingField; // 0x88
	[CompilerGenerated]
	private Vector3 <ScaleVector>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <PlaySpeed>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <ShowTexture>k__BackingField; // 0xA8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB0

	// Properties
	public string EffectType { get; set; }
	public int Color { get; set; }
	public float PresentEffectScale { get; set; }
	public Vector3 Offset { get; set; }
	public string FollowTarget { get; set; }
	public Vector3 Rotator { get; set; }
	public Vector3 ScaleVector { get; set; }
	public int PlaySpeed { get; set; }
	public string ShowTexture { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779341C Offset: 0x779341C VA: 0x779341C
	public string get_EffectType() { }

	[CompilerGenerated]
	// RVA: 0x7793424 Offset: 0x7793424 VA: 0x7793424
	private void set_EffectType(string value) { }

	[CompilerGenerated]
	// RVA: 0x779342C Offset: 0x779342C VA: 0x779342C
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7793434 Offset: 0x7793434 VA: 0x7793434
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x779343C Offset: 0x779343C VA: 0x779343C
	public float get_PresentEffectScale() { }

	[CompilerGenerated]
	// RVA: 0x7793444 Offset: 0x7793444 VA: 0x7793444
	private void set_PresentEffectScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x779344C Offset: 0x779344C VA: 0x779344C
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x7793458 Offset: 0x7793458 VA: 0x7793458
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7793464 Offset: 0x7793464 VA: 0x7793464
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x779346C Offset: 0x779346C VA: 0x779346C
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x7793474 Offset: 0x7793474 VA: 0x7793474
	public Vector3 get_Rotator() { }

	[CompilerGenerated]
	// RVA: 0x7793480 Offset: 0x7793480 VA: 0x7793480
	private void set_Rotator(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779348C Offset: 0x779348C VA: 0x779348C
	public Vector3 get_ScaleVector() { }

	[CompilerGenerated]
	// RVA: 0x7793498 Offset: 0x7793498 VA: 0x7793498
	private void set_ScaleVector(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77934A4 Offset: 0x77934A4 VA: 0x77934A4
	public int get_PlaySpeed() { }

	[CompilerGenerated]
	// RVA: 0x77934AC Offset: 0x77934AC VA: 0x77934AC
	private void set_PlaySpeed(int value) { }

	[CompilerGenerated]
	// RVA: 0x77934B4 Offset: 0x77934B4 VA: 0x77934B4
	public string get_ShowTexture() { }

	[CompilerGenerated]
	// RVA: 0x77934BC Offset: 0x77934BC VA: 0x77934BC
	private void set_ShowTexture(string value) { }

	[CompilerGenerated]
	// RVA: 0x77934C4 Offset: 0x77934C4 VA: 0x77934C4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77934CC Offset: 0x77934CC VA: 0x77934CC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77934D4 Offset: 0x77934D4 VA: 0x77934D4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779379C Offset: 0x779379C VA: 0x779379C
	public void OnDestroy() { }

	// RVA: 0x7793914 Offset: 0x7793914 VA: 0x7793914
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
