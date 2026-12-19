// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHelmetRepItem // TypeDefIndex: 13995
{

	// Fields
	public const int PROP_ID_LEVEL = -155000;
	public const int PROP_ID_DURABILITYMAX = -155001;
	public const int PROP_ID_DURABILITY = -155002;
	public const int PROP_ID_DAMAGEREDUCTIONFACTOR = -155003;
	public const int PROP_ID_DAMAGEREDUCTIONFACTOREXPLODE = -155004;
	public const int PROP_ID_COSTDURABILITY = -155005;
	public const int PROP_ID_CANDESTROY = -155006;
	public const int PROP_ID_OWNER = -155007;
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
	// RVA: 0x71297D0 Offset: 0x71297D0 VA: 0x71297D0
	public int get_DurabilityMax() { }

	[CompilerGenerated]
	// RVA: 0x71297D8 Offset: 0x71297D8 VA: 0x71297D8
	private void set_DurabilityMax(int value) { }

	[CompilerGenerated]
	// RVA: 0x71297E0 Offset: 0x71297E0 VA: 0x71297E0
	public int get_DamageReductionFactor() { }

	[CompilerGenerated]
	// RVA: 0x71297E8 Offset: 0x71297E8 VA: 0x71297E8
	private void set_DamageReductionFactor(int value) { }

	[CompilerGenerated]
	// RVA: 0x71297F0 Offset: 0x71297F0 VA: 0x71297F0
	public int get_DamageReductionFactorExplode() { }

	[CompilerGenerated]
	// RVA: 0x71297F8 Offset: 0x71297F8 VA: 0x71297F8
	private void set_DamageReductionFactorExplode(int value) { }

	[CompilerGenerated]
	// RVA: 0x7129800 Offset: 0x7129800 VA: 0x7129800
	public bool get_CostDurability() { }

	[CompilerGenerated]
	// RVA: 0x7129808 Offset: 0x7129808 VA: 0x7129808
	private void set_CostDurability(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7129810 Offset: 0x7129810 VA: 0x7129810
	public bool get_CanDestroy() { }

	[CompilerGenerated]
	// RVA: 0x7129818 Offset: 0x7129818 VA: 0x7129818
	private void set_CanDestroy(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7129820 Offset: 0x7129820 VA: 0x7129820
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7129828 Offset: 0x7129828 VA: 0x7129828
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7129830 Offset: 0x7129830 VA: 0x7129830
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7129A30 Offset: 0x7129A30 VA: 0x7129A30
	public void OnDestroy() { }

	// RVA: 0x7129B68 Offset: 0x7129B68 VA: 0x7129B68
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
