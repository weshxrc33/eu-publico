// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxArmorRepItem // TypeDefIndex: 14039
{

	// Fields
	public const int PROP_ID_LOOTARMOR = -139000;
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
	// RVA: 0x725395C Offset: 0x725395C VA: 0x725395C
	public int get_LootArmor() { }

	[CompilerGenerated]
	// RVA: 0x7253964 Offset: 0x7253964 VA: 0x7253964
	private void set_LootArmor(int value) { }

	[CompilerGenerated]
	// RVA: 0x725396C Offset: 0x725396C VA: 0x725396C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7253974 Offset: 0x7253974 VA: 0x7253974
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725397C Offset: 0x725397C VA: 0x725397C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7253ADC Offset: 0x7253ADC VA: 0x7253ADC
	public void OnDestroy() { }

	// RVA: 0x7253BD4 Offset: 0x7253BD4 VA: 0x7253BD4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
