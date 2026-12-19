// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMiniSentryRepItem // TypeDefIndex: 14052
{

	// Fields
	public const int PROP_ID_DAMAGE = -225000;
	public const int PROP_ID_INTERVAL = -225001;
	public const int PROP_ID_HITCHANCE = -225002;
	public const int PROP_ID_RANGE = -225003;
	public const int PROP_ID_ANGLESPEED = -225004;
	public const int PROP_ID_ANGLEUP = -225005;
	public const int PROP_ID_ANGLEDOWN = -225006;
	public const int PROP_ID_HPMAX = -225007;
	public const int PROP_ID_LIFETIME = -225008;
	public const int PROP_ID_MAXCOUNT = -225009;
	public const int PROP_ID_FIREANGLE = -225010;
	public const int PROP_ID_DEFENSE = -225011;
	public const int PROP_ID_BITEARMOR = -225012;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAngleSpeedChangeEvent; // 0x18
	public Action<float> OnAngleUpChangeEvent; // 0x20
	public Action<float> OnAngleDownChangeEvent; // 0x28
	public Action<int> OnHpMaxChangeEvent; // 0x30
	[CompilerGenerated]
	private float <AngleSpeed>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <AngleUp>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <AngleDown>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <HpMax>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public float AngleSpeed { get; set; }
	public float AngleUp { get; set; }
	public float AngleDown { get; set; }
	public int HpMax { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7256F34 Offset: 0x7256F34 VA: 0x7256F34
	public float get_AngleSpeed() { }

	[CompilerGenerated]
	// RVA: 0x7256F3C Offset: 0x7256F3C VA: 0x7256F3C
	private void set_AngleSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7256F44 Offset: 0x7256F44 VA: 0x7256F44
	public float get_AngleUp() { }

	[CompilerGenerated]
	// RVA: 0x7256F4C Offset: 0x7256F4C VA: 0x7256F4C
	private void set_AngleUp(float value) { }

	[CompilerGenerated]
	// RVA: 0x7256F54 Offset: 0x7256F54 VA: 0x7256F54
	public float get_AngleDown() { }

	[CompilerGenerated]
	// RVA: 0x7256F5C Offset: 0x7256F5C VA: 0x7256F5C
	private void set_AngleDown(float value) { }

	[CompilerGenerated]
	// RVA: 0x7256F64 Offset: 0x7256F64 VA: 0x7256F64
	public int get_HpMax() { }

	[CompilerGenerated]
	// RVA: 0x7256F6C Offset: 0x7256F6C VA: 0x7256F6C
	private void set_HpMax(int value) { }

	[CompilerGenerated]
	// RVA: 0x7256F74 Offset: 0x7256F74 VA: 0x7256F74
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7256F7C Offset: 0x7256F7C VA: 0x7256F7C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7256F84 Offset: 0x7256F84 VA: 0x7256F84
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x725715C Offset: 0x725715C VA: 0x725715C
	public void OnDestroy() { }

	// RVA: 0x7257284 Offset: 0x7257284 VA: 0x7257284
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
