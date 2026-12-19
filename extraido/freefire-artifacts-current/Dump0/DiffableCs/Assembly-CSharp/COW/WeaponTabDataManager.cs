// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class WeaponTabDataManager : SingletonModule<WeaponTabDataManager> // TypeDefIndex: 12055
{

	// Fields
	private List<WeaponTabData> m_WeaponTabDataList; // 0x18
	private Dictionary<uint, WeaponTabData> m_DictTypeToWeaponTab; // 0x20

	// Properties
	public List<WeaponTabData> WeaponTabDataList { get; }

	// Methods

	// RVA: 0x51A3BAC Offset: 0x51A3BAC VA: 0x51A3BAC
	public List<WeaponTabData> get_WeaponTabDataList() { }

	// RVA: 0x51A3C04 Offset: 0x51A3C04 VA: 0x51A3C04 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x51A3F4C Offset: 0x51A3F4C VA: 0x51A3F4C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51A3EB4 Offset: 0x51A3EB4 VA: 0x51A3EB4
	public uint GetKeyByWeaponType(uint type, uint subType, uint subSubType) { }

	// RVA: 0x51A4018 Offset: 0x51A4018 VA: 0x51A4018
	public WeaponTabData FindWeaponTabData(uint type, uint subtype, uint subsubtype) { }

	// RVA: 0x51A4170 Offset: 0x51A4170 VA: 0x51A4170
	public WeaponTabData FindWeaponTabDataByPopType(uint popType) { }

	// RVA: 0x51A42A4 Offset: 0x51A42A4 VA: 0x51A42A4
	public List<WeaponTabData> FindWeaponTabsByPopType(uint popType) { }

	// RVA: 0x51A4558 Offset: 0x51A4558 VA: 0x51A4558
	public List<uint> GetIDList() { }

	// RVA: 0x51A484C Offset: 0x51A484C VA: 0x51A484C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 12054
{

	// Fields
	public uint popType; // 0x10

	// Methods

	// RVA: 0x51A429C Offset: 0x51A429C VA: 0x51A429C
	public void .ctor() { }

	// RVA: 0x51A48F4 Offset: 0x51A48F4 VA: 0x51A48F4
	internal bool <FindWeaponTabDataByPopType>b__0(WeaponTabData data) { }
}
