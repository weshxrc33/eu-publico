// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxConsumableItemRepItem // TypeDefIndex: 14040
{

	// Fields
	public const int PROP_ID_LOOTCONSUMABLEITEM = -136000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootConsumableItemChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootConsumableItem>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootConsumableItem { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7253CDC Offset: 0x7253CDC VA: 0x7253CDC
	public int get_LootConsumableItem() { }

	[CompilerGenerated]
	// RVA: 0x7253CE4 Offset: 0x7253CE4 VA: 0x7253CE4
	private void set_LootConsumableItem(int value) { }

	[CompilerGenerated]
	// RVA: 0x7253CEC Offset: 0x7253CEC VA: 0x7253CEC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7253CF4 Offset: 0x7253CF4 VA: 0x7253CF4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7253CFC Offset: 0x7253CFC VA: 0x7253CFC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7253E5C Offset: 0x7253E5C VA: 0x7253E5C
	public void OnDestroy() { }

	// RVA: 0x7253F54 Offset: 0x7253F54 VA: 0x7253F54
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
