// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProgressSkillButtonHudRepItem // TypeDefIndex: 14094
{

	// Fields
	public const int PROP_ID_ICON = -260000;
	public const int PROP_ID_COLOR = -260001;
	public const int PROP_ID_VALUE = -260002;
	public const int PROP_ID_SPEED = -260003;
	public const int PROP_ID_EFFECTACTIVE = -260004;
	public const int PROP_ID_NORMALIZEDPOSITION = -260005;
	public const int PROP_ID_INITIALVALUE = -260006;
	public const int PROP_ID_EFFECTCOLOR = -260007;
	public const int PROP_ID_SCALE = -260008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnIconChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<float> OnValueChangeEvent; // 0x28
	public Action<float> OnSpeedChangeEvent; // 0x30
	public Action<bool> OnEffectActiveChangeEvent; // 0x38
	public Action<Vector3> OnNormalizedPositionChangeEvent; // 0x40
	public Action<float> OnInitialValueChangeEvent; // 0x48
	public Action<int> OnEffectColorChangeEvent; // 0x50
	public Action<float> OnScaleChangeEvent; // 0x58
	[CompilerGenerated]
	private string <Icon>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <Value>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <Speed>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <EffectActive>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector3 <NormalizedPosition>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <InitialValue>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <EffectColor>k__BackingField; // 0x88
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x8C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public string Icon { get; set; }
	public int Color { get; set; }
	public float Value { get; set; }
	public float Speed { get; set; }
	public bool EffectActive { get; set; }
	public Vector3 NormalizedPosition { get; set; }
	public float InitialValue { get; set; }
	public int EffectColor { get; set; }
	public float Scale { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7796AFC Offset: 0x7796AFC VA: 0x7796AFC
	public string get_Icon() { }

	[CompilerGenerated]
	// RVA: 0x7796B04 Offset: 0x7796B04 VA: 0x7796B04
	private void set_Icon(string value) { }

	[CompilerGenerated]
	// RVA: 0x7796B0C Offset: 0x7796B0C VA: 0x7796B0C
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7796B14 Offset: 0x7796B14 VA: 0x7796B14
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7796B1C Offset: 0x7796B1C VA: 0x7796B1C
	public float get_Value() { }

	[CompilerGenerated]
	// RVA: 0x7796B24 Offset: 0x7796B24 VA: 0x7796B24
	private void set_Value(float value) { }

	[CompilerGenerated]
	// RVA: 0x7796B2C Offset: 0x7796B2C VA: 0x7796B2C
	public float get_Speed() { }

	[CompilerGenerated]
	// RVA: 0x7796B34 Offset: 0x7796B34 VA: 0x7796B34
	private void set_Speed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7796B3C Offset: 0x7796B3C VA: 0x7796B3C
	public bool get_EffectActive() { }

	[CompilerGenerated]
	// RVA: 0x7796B44 Offset: 0x7796B44 VA: 0x7796B44
	private void set_EffectActive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7796B4C Offset: 0x7796B4C VA: 0x7796B4C
	public Vector3 get_NormalizedPosition() { }

	[CompilerGenerated]
	// RVA: 0x7796B58 Offset: 0x7796B58 VA: 0x7796B58
	private void set_NormalizedPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7796B64 Offset: 0x7796B64 VA: 0x7796B64
	public float get_InitialValue() { }

	[CompilerGenerated]
	// RVA: 0x7796B6C Offset: 0x7796B6C VA: 0x7796B6C
	private void set_InitialValue(float value) { }

	[CompilerGenerated]
	// RVA: 0x7796B74 Offset: 0x7796B74 VA: 0x7796B74
	public int get_EffectColor() { }

	[CompilerGenerated]
	// RVA: 0x7796B7C Offset: 0x7796B7C VA: 0x7796B7C
	private void set_EffectColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x7796B84 Offset: 0x7796B84 VA: 0x7796B84
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x7796B8C Offset: 0x7796B8C VA: 0x7796B8C
	private void set_Scale(float value) { }

	[CompilerGenerated]
	// RVA: 0x7796B94 Offset: 0x7796B94 VA: 0x7796B94
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7796B9C Offset: 0x7796B9C VA: 0x7796B9C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7796BA4 Offset: 0x7796BA4 VA: 0x7796BA4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7796E44 Offset: 0x7796E44 VA: 0x7796E44
	public void OnDestroy() { }

	// RVA: 0x7796FBC Offset: 0x7796FBC VA: 0x7796FBC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
