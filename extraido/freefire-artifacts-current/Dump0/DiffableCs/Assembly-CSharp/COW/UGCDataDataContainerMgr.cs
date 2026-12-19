// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCDataDataContainerMgr // TypeDefIndex: 25092
{

	// Fields
	private UGCEntityDataStore m_DataStore; // 0x10
	private Dictionary<uint, UGCDataContainerInfo> m_DataDataContainerCache; // 0x18
	private Dictionary<string, List<uint>> m_EntityLinkDataContainer; // 0x20
	private Queue<uint> m_WaitDelDataDataContainer; // 0x28

	// Methods

	// RVA: 0x45A0F6C Offset: 0x45A0F6C VA: 0x45A0F6C
	public void .ctor(UGCEntityDataStore dataStore) { }

	// RVA: 0x45A10BC Offset: 0x45A10BC VA: 0x45A10BC
	public void Destroy() { }

	// RVA: 0x45A1134 Offset: 0x45A1134 VA: 0x45A1134
	public object CreateDataContainerCache(uint id, JOJOBHEKGJC syncRepData) { }

	// RVA: 0x45A1328 Offset: 0x45A1328 VA: 0x45A1328
	public object GetDataContainerCache(uint id) { }

	// RVA: 0x45A1444 Offset: 0x45A1444 VA: 0x45A1444
	public object UpdataDataContainerCache(uint id, JOJOBHEKGJC syncRepData) { }

	// RVA: 0x45A16D4 Offset: 0x45A16D4 VA: 0x45A16D4
	public void AddEntityLink(string entityID, long propID, uint dataContainerID) { }

	// RVA: 0x45A19A0 Offset: 0x45A19A0 VA: 0x45A19A0
	public void RemoveEntityLink(string entityID, long propID, object dataContainer) { }

	// RVA: 0x45A1D1C Offset: 0x45A1D1C VA: 0x45A1D1C
	public void RemoveEntityLinkAll(string entityID) { }

	// RVA: 0x45A1FCC Offset: 0x45A1FCC VA: 0x45A1FCC
	public void DataContainerSyncEnd() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 25091
{

	// Fields
	public uint dataContainerID; // 0x10

	// Methods

	// RVA: 0x45A1998 Offset: 0x45A1998 VA: 0x45A1998
	public void .ctor() { }

	// RVA: 0x45A2110 Offset: 0x45A2110 VA: 0x45A2110
	internal bool <AddEntityLink>b__0(uint n) { }
}
