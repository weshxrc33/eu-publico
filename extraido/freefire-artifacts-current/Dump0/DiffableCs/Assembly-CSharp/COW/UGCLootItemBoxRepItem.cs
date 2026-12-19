// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxRepItem // TypeDefIndex: 14042
{

	// Fields
	public const int PROP_ID_LOOTWEAPON = -60000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootWeaponChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootWeapon>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootWeapon { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72543DC Offset: 0x72543DC VA: 0x72543DC
	public int get_LootWeapon() { }

	[CompilerGenerated]
	// RVA: 0x72543E4 Offset: 0x72543E4 VA: 0x72543E4
	private void set_LootWeapon(int value) { }

	[CompilerGenerated]
	// RVA: 0x72543EC Offset: 0x72543EC VA: 0x72543EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x72543F4 Offset: 0x72543F4 VA: 0x72543F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x72543FC Offset: 0x72543FC VA: 0x72543FC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7254558 Offset: 0x7254558 VA: 0x7254558
	public void OnDestroy() { }

	// RVA: 0x7254650 Offset: 0x7254650 VA: 0x7254650
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
