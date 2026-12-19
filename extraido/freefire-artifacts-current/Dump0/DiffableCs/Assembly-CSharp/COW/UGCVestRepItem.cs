// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCVestRepItem // TypeDefIndex: 14162
{

	// Fields
	public const int PROP_ID_LEVEL = -156000;
	public const int PROP_ID_DURABILITYMAX = -156001;
	public const int PROP_ID_DURABILITY = -156002;
	public const int PROP_ID_DAMAGEREDUCTIONFACTOR = -156003;
	public const int PROP_ID_DAMAGEREDUCTIONFACTOREXPLODE = -156004;
	public const int PROP_ID_COSTDURABILITY = -156005;
	public const int PROP_ID_CANDESTROY = -156006;
	public const int PROP_ID_OWNER = -156007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDurabilityMaxChangeEvent; // 0x18
	public Action<int> OnDamageReductionFactorChangeEvent; // 0x20
	public Action<int> OnDamageReductionFactorExplodeChangeEvent; // 0x28
	public Action<bool> OnCostDurabilityChangeEvent; // 0x30
	public Action<bool> OnCanDestroyChangeEvent; // 0x38
	[CompilerGenerated]
	private int <DurabilityMax>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <DamageReductionFactor>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <DamageReductionFactorExplode>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <CostDurability>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <CanDestroy>k__BackingField; // 0x4D
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public int DurabilityMax { get; set; }
	public int DamageReductionFactor { get; set; }
	public int DamageReductionFactorExplode { get; set; }
	public bool CostDurability { get; set; }
	public bool CanDestroy { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B2398 Offset: 0x77B2398 VA: 0x77B2398
	public int get_DurabilityMax() { }

	[CompilerGenerated]
	// RVA: 0x77B23A0 Offset: 0x77B23A0 VA: 0x77B23A0
	private void set_DurabilityMax(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B23A8 Offset: 0x77B23A8 VA: 0x77B23A8
	public int get_DamageReductionFactor() { }

	[CompilerGenerated]
	// RVA: 0x77B23B0 Offset: 0x77B23B0 VA: 0x77B23B0
	private void set_DamageReductionFactor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B23B8 Offset: 0x77B23B8 VA: 0x77B23B8
	public int get_DamageReductionFactorExplode() { }

	[CompilerGenerated]
	// RVA: 0x77B23C0 Offset: 0x77B23C0 VA: 0x77B23C0
	private void set_DamageReductionFactorExplode(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B23C8 Offset: 0x77B23C8 VA: 0x77B23C8
	public bool get_CostDurability() { }

	[CompilerGenerated]
	// RVA: 0x77B23D0 Offset: 0x77B23D0 VA: 0x77B23D0
	private void set_CostDurability(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B23D8 Offset: 0x77B23D8 VA: 0x77B23D8
	public bool get_CanDestroy() { }

	[CompilerGenerated]
	// RVA: 0x77B23E0 Offset: 0x77B23E0 VA: 0x77B23E0
	private void set_CanDestroy(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B23E8 Offset: 0x77B23E8 VA: 0x77B23E8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B23F0 Offset: 0x77B23F0 VA: 0x77B23F0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B23F8 Offset: 0x77B23F8 VA: 0x77B23F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B25F8 Offset: 0x77B25F8 VA: 0x77B25F8
	public void OnDestroy() { }

	// RVA: 0x77B2730 Offset: 0x77B2730 VA: 0x77B2730
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
