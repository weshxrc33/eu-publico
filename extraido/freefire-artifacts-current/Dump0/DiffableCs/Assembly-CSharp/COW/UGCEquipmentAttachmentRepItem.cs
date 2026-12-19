// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEquipmentAttachmentRepItem // TypeDefIndex: 13974
{

	// Fields
	public const int PROP_ID_DAMAGERATIOLIMB = -339000;
	public const int PROP_ID_DAMAGERATIOHEAD = -339001;
	public const int PROP_ID_MAXDURABILITYRATIO = -339002;
	public const int PROP_ID_EXTRAHPRATIO = -339003;
	public const int PROP_ID_DAMAGEREDUCTIONFACTOREXPLODE = -339004;
	public const int PROP_ID_EXTRABAGCAPACITY = -339005;
	public const int PROP_ID_REPLACEMENTPRIORITY = -339006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnDamageRatioLimbChangeEvent; // 0x18
	public Action<float> OnDamageRatioHeadChangeEvent; // 0x20
	public Action<float> OnMaxDurabilityRatioChangeEvent; // 0x28
	public Action<float> OnExtraHpRatioChangeEvent; // 0x30
	public Action<int> OnDamageReductionFactorExplodeChangeEvent; // 0x38
	public Action<int> OnExtraBagCapacityChangeEvent; // 0x40
	public Action<int> OnReplacementPriorityChangeEvent; // 0x48
	[CompilerGenerated]
	private float <DamageRatioLimb>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <DamageRatioHead>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <MaxDurabilityRatio>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <ExtraHpRatio>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <DamageReductionFactorExplode>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <ExtraBagCapacity>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <ReplacementPriority>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public float DamageRatioLimb { get; set; }
	public float DamageRatioHead { get; set; }
	public float MaxDurabilityRatio { get; set; }
	public float ExtraHpRatio { get; set; }
	public int DamageReductionFactorExplode { get; set; }
	public int ExtraBagCapacity { get; set; }
	public int ReplacementPriority { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCB04C Offset: 0x6FCB04C VA: 0x6FCB04C
	public float get_DamageRatioLimb() { }

	[CompilerGenerated]
	// RVA: 0x6FCB054 Offset: 0x6FCB054 VA: 0x6FCB054
	private void set_DamageRatioLimb(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB05C Offset: 0x6FCB05C VA: 0x6FCB05C
	public float get_DamageRatioHead() { }

	[CompilerGenerated]
	// RVA: 0x6FCB064 Offset: 0x6FCB064 VA: 0x6FCB064
	private void set_DamageRatioHead(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB06C Offset: 0x6FCB06C VA: 0x6FCB06C
	public float get_MaxDurabilityRatio() { }

	[CompilerGenerated]
	// RVA: 0x6FCB074 Offset: 0x6FCB074 VA: 0x6FCB074
	private void set_MaxDurabilityRatio(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB07C Offset: 0x6FCB07C VA: 0x6FCB07C
	public float get_ExtraHpRatio() { }

	[CompilerGenerated]
	// RVA: 0x6FCB084 Offset: 0x6FCB084 VA: 0x6FCB084
	private void set_ExtraHpRatio(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB08C Offset: 0x6FCB08C VA: 0x6FCB08C
	public int get_DamageReductionFactorExplode() { }

	[CompilerGenerated]
	// RVA: 0x6FCB094 Offset: 0x6FCB094 VA: 0x6FCB094
	private void set_DamageReductionFactorExplode(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB09C Offset: 0x6FCB09C VA: 0x6FCB09C
	public int get_ExtraBagCapacity() { }

	[CompilerGenerated]
	// RVA: 0x6FCB0A4 Offset: 0x6FCB0A4 VA: 0x6FCB0A4
	private void set_ExtraBagCapacity(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB0AC Offset: 0x6FCB0AC VA: 0x6FCB0AC
	public int get_ReplacementPriority() { }

	[CompilerGenerated]
	// RVA: 0x6FCB0B4 Offset: 0x6FCB0B4 VA: 0x6FCB0B4
	private void set_ReplacementPriority(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCB0BC Offset: 0x6FCB0BC VA: 0x6FCB0BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCB0C4 Offset: 0x6FCB0C4 VA: 0x6FCB0C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCB0CC Offset: 0x6FCB0CC VA: 0x6FCB0CC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCB310 Offset: 0x6FCB310 VA: 0x6FCB310
	public void OnDestroy() { }

	// RVA: 0x6FCB468 Offset: 0x6FCB468 VA: 0x6FCB468
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
