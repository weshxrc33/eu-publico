// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal sealed class UGCLevelObjectLoadRequests // TypeDefIndex: 33450
{

	// Fields
	private readonly Dictionary<string, UGCLevelObjectLoadRequests.Request> m_requests; // 0x10
	private readonly Dictionary<EJFKEKKNFBP, int> m_subLevelRequestCounts; // 0x18
	private readonly Action<uint> m_cancelLoad; // 0x20
	private readonly Action<string> m_removeEntity; // 0x28

	// Methods

	// RVA: 0x5957D34 Offset: 0x5957D34 VA: 0x5957D34
	public void .ctor(Action<uint> cancelLoad, Action<string> removeEntity) { }

	// RVA: 0x5957E44 Offset: 0x5957E44 VA: 0x5957E44
	public UGCLevelObjectLoadRequests.Request Begin(string entityID, uint ticket, EJFKEKKNFBP subLevel) { }

	// RVA: 0x5958114 Offset: 0x5958114 VA: 0x5958114
	public bool Complete(UGCLevelObjectLoadRequests.Request request) { }

	// RVA: 0x5958324 Offset: 0x5958324 VA: 0x5958324
	private void OnSubLevelUnloading(EJFKEKKNFBP subLevel) { }

	[IDTag(1)]
	// RVA: 0x595803C Offset: 0x595803C VA: 0x595803C
	public void Cancel(string entityID) { }

	[IDTag(0)]
	// RVA: 0x59587E0 Offset: 0x59587E0 VA: 0x59587E0
	public void Cancel(UGCLevelObjectLoadRequests.Request request) { }

	// RVA: 0x595887C Offset: 0x595887C VA: 0x595887C
	public void CancelAll() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class Request // TypeDefIndex: 33449
{

	// Fields
	public string EntityID; // 0x10
	public uint Ticket; // 0x18
	public EJFKEKKNFBP SubLevel; // 0x20

	// Methods

	// RVA: 0x595810C Offset: 0x595810C VA: 0x595810C
	public void .ctor() { }
}
