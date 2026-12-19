// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class IPPrivilegeTagDataManager : SingletonModule<IPPrivilegeTagDataManager> // TypeDefIndex: 24517
{

	// Fields
	private CSVAsyncDataMap<uint, IPPrivilegeTagData> m_dictIdToIpPrivilegeTagData; // 0x18

	// Methods

	// RVA: 0x442AF1C Offset: 0x442AF1C VA: 0x442AF1C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x442AF78 Offset: 0x442AF78 VA: 0x442AF78
	public void LoadCSVData() { }

	// RVA: 0x442B078 Offset: 0x442B078 VA: 0x442B078 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x442B108 Offset: 0x442B108 VA: 0x442B108
	public IPPrivilegeTagData FindIpPrivilegeTagDataById(uint id) { }

	// RVA: 0x442B1CC Offset: 0x442B1CC VA: 0x442B1CC
	public void .ctor() { }
}
