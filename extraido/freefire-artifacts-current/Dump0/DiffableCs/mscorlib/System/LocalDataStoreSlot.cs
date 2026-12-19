// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
public sealed class LocalDataStoreSlot // TypeDefIndex: 40132
{

	// Fields
	private LocalDataStoreMgr m_mgr; // 0x10
	private int m_slot; // 0x18
	private long m_cookie; // 0x20

	// Properties
	internal LocalDataStoreMgr Manager { get; }
	internal int Slot { get; }
	internal long Cookie { get; }

	// Methods

	// RVA: 0x8B9E568 Offset: 0x8B9E568 VA: 0x8B9E568
	internal void .ctor(LocalDataStoreMgr mgr, int slot, long cookie) { }

	// RVA: 0x8B9E5B8 Offset: 0x8B9E5B8 VA: 0x8B9E5B8
	internal LocalDataStoreMgr get_Manager() { }

	// RVA: 0x8B9E5C0 Offset: 0x8B9E5C0 VA: 0x8B9E5C0
	internal int get_Slot() { }

	// RVA: 0x8B9E5C8 Offset: 0x8B9E5C8 VA: 0x8B9E5C8
	internal long get_Cookie() { }

	// RVA: 0x8B9E5D0 Offset: 0x8B9E5D0 VA: 0x8B9E5D0 Slot: 1
	protected override void Finalize() { }
}
