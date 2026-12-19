// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLootItemBoxProjectileRepItem // TypeDefIndex: 14041
{

	// Fields
	public const int PROP_ID_LOOTPROJECTILE = -137000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLootProjectileChangeEvent; // 0x18
	[CompilerGenerated]
	private int <LootProjectile>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int LootProjectile { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x725405C Offset: 0x725405C VA: 0x725405C
	public int get_LootProjectile() { }

	[CompilerGenerated]
	// RVA: 0x7254064 Offset: 0x7254064 VA: 0x7254064
	private void set_LootProjectile(int value) { }

	[CompilerGenerated]
	// RVA: 0x725406C Offset: 0x725406C VA: 0x725406C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7254074 Offset: 0x7254074 VA: 0x7254074
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725407C Offset: 0x725407C VA: 0x725407C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72541DC Offset: 0x72541DC VA: 0x72541DC
	public void OnDestroy() { }

	// RVA: 0x72542D4 Offset: 0x72542D4 VA: 0x72542D4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
