// Dll : Assembly-CSharp.dll
// Namespace: 
internal class WolfTrapManager // TypeDefIndex: 184
{

	// Fields
	private Dictionary<int, LevelWolfTrap> m_WolfTrapMap; // 0x10
	private List<int> m_LocalPlayerInRescureTrapIDs; // 0x18

	// Methods

	// RVA: 0x1558F28 Offset: 0x1558F28 VA: 0x1558F28
	public void AddTrap(JINPIPAODCF trapInfo) { }

	// RVA: 0x15591E8 Offset: 0x15591E8 VA: 0x15591E8
	public void RemoveTrap(int trapID) { }

	// RVA: 0x1559634 Offset: 0x1559634 VA: 0x1559634
	public void SyncTrapCatchInfo(IAFNJHKOPHH catchInfo) { }

	// RVA: 0x155933C Offset: 0x155933C VA: 0x155933C
	public LevelWolfTrap GetTrap(int trapID) { }

	// RVA: 0x15593B8 Offset: 0x15593B8 VA: 0x15593B8
	public void LocalPlayerEnterOrExitTrapRescureTrigger(bool isEnter, int trapID) { }

	// RVA: 0x1559788 Offset: 0x1559788 VA: 0x1559788
	public void .ctor() { }
}
