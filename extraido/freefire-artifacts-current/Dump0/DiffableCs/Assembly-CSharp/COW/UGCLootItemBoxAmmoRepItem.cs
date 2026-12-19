// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxAmmoRepItem // TypeDefIndex: 14038
{

	// Fields
	public const int PROP_ID_LOOTARMOR = -135000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootArmorChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootArmor>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootArmor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72535DC Offset: 0x72535DC VA: 0x72535DC
	public int get_LootArmor() { }

	[CompilerGenerated]
	// RVA: 0x72535E4 Offset: 0x72535E4 VA: 0x72535E4
	private void set_LootArmor(int value) { }

	[CompilerGenerated]
	// RVA: 0x72535EC Offset: 0x72535EC VA: 0x72535EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x72535F4 Offset: 0x72535F4 VA: 0x72535F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x72535FC Offset: 0x72535FC VA: 0x72535FC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x725375C Offset: 0x725375C VA: 0x725375C
	public void OnDestroy() { }

	// RVA: 0x7253854 Offset: 0x7253854 VA: 0x7253854
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
