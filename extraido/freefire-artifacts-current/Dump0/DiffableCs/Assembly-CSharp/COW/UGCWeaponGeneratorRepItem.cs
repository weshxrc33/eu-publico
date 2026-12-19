// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWeaponGeneratorRepItem // TypeDefIndex: 14168
{

	// Fields
	public const int PROP_ID_WEAPONTYPE = -176000;
	public const int PROP_ID_WEAPONSUBTYPE = -176001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnWeaponTypeChangeEvent; // 0x18
	public Action<int> OnWeaponSubTypeChangeEvent; // 0x20
	[CompilerGenerated]
	private int <WeaponType>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <WeaponSubType>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public int WeaponType { get; set; }
	public int WeaponSubType { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B3D2C Offset: 0x77B3D2C VA: 0x77B3D2C
	public int get_WeaponType() { }

	[CompilerGenerated]
	// RVA: 0x77B3D34 Offset: 0x77B3D34 VA: 0x77B3D34
	private void set_WeaponType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B3D3C Offset: 0x77B3D3C VA: 0x77B3D3C
	public int get_WeaponSubType() { }

	[CompilerGenerated]
	// RVA: 0x77B3D44 Offset: 0x77B3D44 VA: 0x77B3D44
	private void set_WeaponSubType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B3D4C Offset: 0x77B3D4C VA: 0x77B3D4C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B3D54 Offset: 0x77B3D54 VA: 0x77B3D54
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B3D5C Offset: 0x77B3D5C VA: 0x77B3D5C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B3EEC Offset: 0x77B3EEC VA: 0x77B3EEC
	public void OnDestroy() { }

	// RVA: 0x77B3FF4 Offset: 0x77B3FF4 VA: 0x77B3FF4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
