// Dll : mscorlib.dll
// Namespace: System
internal sealed class LocalDataStoreMgr // TypeDefIndex: 40133
{

	// Fields
	private const int InitialSlotTableSize = 64;
	private const int SlotTableDoubleThreshold = 512;
	private const int LargeSlotTableSizeIncrease = 128;
	private bool[] m_SlotInfoTable; // 0x10
	private int m_FirstAvailableSlot; // 0x18
	private List<LocalDataStore> m_ManagedLocalDataStores; // 0x20
	private Dictionary<string, LocalDataStoreSlot> m_KeyToSlotMap; // 0x28
	private long m_CookieGenerator; // 0x30

	// Methods

	// RVA: 0x8B9E8A0 Offset: 0x8B9E8A0 VA: 0x8B9E8A0
	public LocalDataStoreHolder CreateLocalDataStore() { }

	// RVA: 0x8B9DDC0 Offset: 0x8B9DDC0 VA: 0x8B9DDC0
	public void DeleteLocalDataStore(LocalDataStore store) { }

	// RVA: 0x8B9EAF8 Offset: 0x8B9EAF8 VA: 0x8B9EAF8
	public LocalDataStoreSlot AllocateDataSlot() { }

	// RVA: 0x8B9ED84 Offset: 0x8B9ED84 VA: 0x8B9ED84
	public LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	// RVA: 0x8B9EEC8 Offset: 0x8B9EEC8 VA: 0x8B9EEC8
	public LocalDataStoreSlot GetNamedDataSlot(string name) { }

	// RVA: 0x8B9F008 Offset: 0x8B9F008 VA: 0x8B9F008
	public void FreeNamedDataSlot(string name) { }

	// RVA: 0x8B9E67C Offset: 0x8B9E67C VA: 0x8B9E67C
	internal void FreeDataSlot(int slot, long cookie) { }

	// RVA: 0x8B9E00C Offset: 0x8B9E00C VA: 0x8B9E00C
	public void ValidateSlot(LocalDataStoreSlot slot) { }

	// RVA: 0x8B9E4F4 Offset: 0x8B9E4F4 VA: 0x8B9E4F4
	internal int GetSlotTableLength() { }

	// RVA: 0x8B9F134 Offset: 0x8B9F134 VA: 0x8B9F134
	public void .ctor() { }
}
