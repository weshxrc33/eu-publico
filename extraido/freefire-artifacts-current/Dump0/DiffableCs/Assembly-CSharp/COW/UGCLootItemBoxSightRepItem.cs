// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxSightRepItem // TypeDefIndex: 14043
{

	// Fields
	public const int PROP_ID_LOOTSIGHT = -138000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootSightChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootSight>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootSight { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7254754 Offset: 0x7254754 VA: 0x7254754
	public int get_LootSight() { }

	[CompilerGenerated]
	// RVA: 0x725475C Offset: 0x725475C VA: 0x725475C
	private void set_LootSight(int value) { }

	[CompilerGenerated]
	// RVA: 0x7254764 Offset: 0x7254764 VA: 0x7254764
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x725476C Offset: 0x725476C VA: 0x725476C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7254774 Offset: 0x7254774 VA: 0x7254774
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72548D4 Offset: 0x72548D4 VA: 0x72548D4
	public void OnDestroy() { }

	// RVA: 0x72549CC Offset: 0x72549CC VA: 0x72549CC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
