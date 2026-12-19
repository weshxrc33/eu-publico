// Dll : mscorlib.dll
// Namespace: System
internal sealed class LocalDataStore // TypeDefIndex: 40131
{

	// Fields
	private LocalDataStoreElement[] m_DataTable; // 0x10
	private LocalDataStoreMgr m_Manager; // 0x18

	// Methods

	// RVA: 0x8B9DD30 Offset: 0x8B9DD30 VA: 0x8B9DD30
	public void .ctor(LocalDataStoreMgr mgr, int InitialCapacity) { }

	// RVA: 0x8B9DCC8 Offset: 0x8B9DCC8 VA: 0x8B9DCC8
	internal void Dispose() { }

	// RVA: 0x8B9DEEC Offset: 0x8B9DEEC VA: 0x8B9DEEC
	public object GetData(LocalDataStoreSlot slot) { }

	// RVA: 0x8B9E07C Offset: 0x8B9E07C VA: 0x8B9E07C
	public void SetData(LocalDataStoreSlot slot, object data) { }

	// RVA: 0x8B9E49C Offset: 0x8B9E49C VA: 0x8B9E49C
	internal void FreeData(int slot, long cookie) { }

	// RVA: 0x8B9E1AC Offset: 0x8B9E1AC VA: 0x8B9E1AC
	private LocalDataStoreElement PopulateElement(LocalDataStoreSlot slot) { }
}
