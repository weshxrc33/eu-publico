// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDoubleJumpShoesRepItem // TypeDefIndex: 13968
{

	// Fields
	public const int PROP_ID_MAXJUMPHEIGHT = -204000;
	public const int PROP_ID_DAMAGEREDUCE = -204001;
	public const int PROP_ID_ENERGYRECOVERY = -204002;
	public const int PROP_ID_JUMPCONSUME = -204003;
	public const int PROP_ID_MAXENERGY = -204004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnMaxJumpHeightChangeEvent; // 0x18
	public Action<float> OnDamageReduceChangeEvent; // 0x20
	public Action<int> OnEnergyRecoveryChangeEvent; // 0x28
	public Action<int> OnJumpConsumeChangeEvent; // 0x30
	public Action<int> OnMaxEnergyChangeEvent; // 0x38
	[CompilerGenerated]
	private float <MaxJumpHeight>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <DamageReduce>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <EnergyRecovery>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <JumpConsume>k__BackingField; // 0x4C
	[CompilerGenerated]
	private int <MaxEnergy>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public float MaxJumpHeight { get; set; }
	public float DamageReduce { get; set; }
	public int EnergyRecovery { get; set; }
	public int JumpConsume { get; set; }
	public int MaxEnergy { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC9204 Offset: 0x6FC9204 VA: 0x6FC9204
	public float get_MaxJumpHeight() { }

	[CompilerGenerated]
	// RVA: 0x6FC920C Offset: 0x6FC920C VA: 0x6FC920C
	private void set_MaxJumpHeight(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9214 Offset: 0x6FC9214 VA: 0x6FC9214
	public float get_DamageReduce() { }

	[CompilerGenerated]
	// RVA: 0x6FC921C Offset: 0x6FC921C VA: 0x6FC921C
	private void set_DamageReduce(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9224 Offset: 0x6FC9224 VA: 0x6FC9224
	public int get_EnergyRecovery() { }

	[CompilerGenerated]
	// RVA: 0x6FC922C Offset: 0x6FC922C VA: 0x6FC922C
	private void set_EnergyRecovery(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9234 Offset: 0x6FC9234 VA: 0x6FC9234
	public int get_JumpConsume() { }

	[CompilerGenerated]
	// RVA: 0x6FC923C Offset: 0x6FC923C VA: 0x6FC923C
	private void set_JumpConsume(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9244 Offset: 0x6FC9244 VA: 0x6FC9244
	public int get_MaxEnergy() { }

	[CompilerGenerated]
	// RVA: 0x6FC924C Offset: 0x6FC924C VA: 0x6FC924C
	private void set_MaxEnergy(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC9254 Offset: 0x6FC9254 VA: 0x6FC9254
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC925C Offset: 0x6FC925C VA: 0x6FC925C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC9264 Offset: 0x6FC9264 VA: 0x6FC9264
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC9460 Offset: 0x6FC9460 VA: 0x6FC9460
	public void OnDestroy() { }

	// RVA: 0x6FC9598 Offset: 0x6FC9598 VA: 0x6FC9598
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
