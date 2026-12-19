// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCScoreBarHudRepItem // TypeDefIndex: 14106
{

	// Fields
	public const int PROP_ID_LEFTCOLOR = -242000;
	public const int PROP_ID_RIGHTCOLOR = -242001;
	public const int PROP_ID_LEFTEFFECTACTIVE = -242002;
	public const int PROP_ID_RIGHTEFFECTACTIVE = -242003;
	public const int PROP_ID_CENTRALLINEACTIVE = -242004;
	public const int PROP_ID_VALUE = -242005;
	public const int PROP_ID_SPEED = -242006;
	public const int PROP_ID_NORMALIZEDPOSITION = -242007;
	public const int PROP_ID_CENTRALLINEPOS = -242008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLeftColorChangeEvent; // 0x18
	public Action<int> OnRightColorChangeEvent; // 0x20
	public Action<bool> OnLeftEffectActiveChangeEvent; // 0x28
	public Action<bool> OnRightEffectActiveChangeEvent; // 0x30
	public Action<bool> OnCentralLineActiveChangeEvent; // 0x38
	public Action<float> OnValueChangeEvent; // 0x40
	public Action<float> OnSpeedChangeEvent; // 0x48
	public Action<Vector3> OnNormalizedPositionChangeEvent; // 0x50
	public Action<float> OnCentralLinePosChangeEvent; // 0x58
	[CompilerGenerated]
	private int <LeftColor>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <RightColor>k__BackingField; // 0x64
	[CompilerGenerated]
	private bool <LeftEffectActive>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <RightEffectActive>k__BackingField; // 0x69
	[CompilerGenerated]
	private bool <CentralLineActive>k__BackingField; // 0x6A
	[CompilerGenerated]
	private float <Value>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x70
	[CompilerGenerated]
	private Vector3 <NormalizedPosition>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <CentralLinePos>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public int LeftColor { get; set; }
	public int RightColor { get; set; }
	public bool LeftEffectActive { get; set; }
	public bool RightEffectActive { get; set; }
	public bool CentralLineActive { get; set; }
	public float Value { get; set; }
	public float Speed { get; set; }
	public Vector3 NormalizedPosition { get; set; }
	public float CentralLinePos { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779B388 Offset: 0x779B388 VA: 0x779B388
	public int get_LeftColor() { }

	[CompilerGenerated]
	// RVA: 0x779B390 Offset: 0x779B390 VA: 0x779B390
	private void set_LeftColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779B398 Offset: 0x779B398 VA: 0x779B398
	public int get_RightColor() { }

	[CompilerGenerated]
	// RVA: 0x779B3A0 Offset: 0x779B3A0 VA: 0x779B3A0
	private void set_RightColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779B3A8 Offset: 0x779B3A8 VA: 0x779B3A8
	public bool get_LeftEffectActive() { }

	[CompilerGenerated]
	// RVA: 0x779B3B0 Offset: 0x779B3B0 VA: 0x779B3B0
	private void set_LeftEffectActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779B3B8 Offset: 0x779B3B8 VA: 0x779B3B8
	public bool get_RightEffectActive() { }

	[CompilerGenerated]
	// RVA: 0x779B3C0 Offset: 0x779B3C0 VA: 0x779B3C0
	private void set_RightEffectActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779B3C8 Offset: 0x779B3C8 VA: 0x779B3C8
	public bool get_CentralLineActive() { }

	[CompilerGenerated]
	// RVA: 0x779B3D0 Offset: 0x779B3D0 VA: 0x779B3D0
	private void set_CentralLineActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779B3D8 Offset: 0x779B3D8 VA: 0x779B3D8
	public float get_Value() { }

	[CompilerGenerated]
	// RVA: 0x779B3E0 Offset: 0x779B3E0 VA: 0x779B3E0
	private void set_Value(float value) { }

	[CompilerGenerated]
	// RVA: 0x779B3E8 Offset: 0x779B3E8 VA: 0x779B3E8
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x779B3F0 Offset: 0x779B3F0 VA: 0x779B3F0
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x779B3F8 Offset: 0x779B3F8 VA: 0x779B3F8
	public Vector3 get_NormalizedPosition() { }

	[CompilerGenerated]
	// RVA: 0x779B404 Offset: 0x779B404 VA: 0x779B404
	private void set_NormalizedPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779B410 Offset: 0x779B410 VA: 0x779B410
	public float get_CentralLinePos() { }

	[CompilerGenerated]
	// RVA: 0x779B418 Offset: 0x779B418 VA: 0x779B418
	private void set_CentralLinePos(float value) { }

	[CompilerGenerated]
	// RVA: 0x779B420 Offset: 0x779B420 VA: 0x779B420
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779B428 Offset: 0x779B428 VA: 0x779B428
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779B430 Offset: 0x779B430 VA: 0x779B430
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779B6C0 Offset: 0x779B6C0 VA: 0x779B6C0
	public void OnDestroy() { }

	// RVA: 0x779B838 Offset: 0x779B838 VA: 0x779B838
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
