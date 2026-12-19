// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxSoccerRepItem // TypeDefIndex: 14044
{

	// Fields
	public const int PROP_ID_LOOTSOCCER = -142000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootSoccerChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootSoccer>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootSoccer { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7254AD4 Offset: 0x7254AD4 VA: 0x7254AD4
	public int get_LootSoccer() { }

	[CompilerGenerated]
	// RVA: 0x7254ADC Offset: 0x7254ADC VA: 0x7254ADC
	private void set_LootSoccer(int value) { }

	[CompilerGenerated]
	// RVA: 0x7254AE4 Offset: 0x7254AE4 VA: 0x7254AE4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7254AEC Offset: 0x7254AEC VA: 0x7254AEC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7254AF4 Offset: 0x7254AF4 VA: 0x7254AF4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7254C54 Offset: 0x7254C54 VA: 0x7254C54
	public void OnDestroy() { }

	// RVA: 0x7254D4C Offset: 0x7254D4C VA: 0x7254D4C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
