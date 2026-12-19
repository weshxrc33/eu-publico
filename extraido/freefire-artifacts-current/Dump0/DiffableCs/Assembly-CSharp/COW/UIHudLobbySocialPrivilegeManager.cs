// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudLobbySocialPrivilegeManager // TypeDefIndex: 17427
{

	// Fields
	private Dictionary<uint, KFGEHOPGHBN> m_PlayerPrivilegeMapping; // 0x10

	// Methods

	// RVA: 0x224DC84 Offset: 0x224DC84 VA: 0x224DC84
	public void BuildPrivilegeTable(ref Dictionary<uint, int> itemCountTables) { }

	// RVA: 0x2247C48 Offset: 0x2247C48 VA: 0x2247C48
	public void SyncPrivilegeItemFromLocalPlayer() { }

	// RVA: 0x225349C Offset: 0x225349C VA: 0x225349C
	private void SetPrivilegeItems(List<KFGEHOPGHBN> privilegeItemInfos) { }

	// RVA: 0x224DAF8 Offset: 0x224DAF8 VA: 0x224DAF8
	public bool TryGetSlotItemForPlayer(LobbySocialPropType slot, out LGDPEFPFOBK item) { }

	[IDTag(1)]
	// RVA: 0x224AF40 Offset: 0x224AF40 VA: 0x224AF40
	public bool IsPrivilegeItem(uint ItemDataID) { }

	[IDTag(0)]
	// RVA: 0x224ACC4 Offset: 0x224ACC4 VA: 0x224ACC4
	public bool IsPrivilegeItem(LGDPEFPFOBK item) { }

	// RVA: 0x224B354 Offset: 0x224B354 VA: 0x224B354
	public bool IsAvailablePrivilegeItem(LGDPEFPFOBK item) { }

	// RVA: 0x22536E8 Offset: 0x22536E8 VA: 0x22536E8
	public KFGEHOPGHBN TryGetPrivilegeItem(uint dataId) { }

	// RVA: 0x2253358 Offset: 0x2253358 VA: 0x2253358
	public bool IsPrivilegeItemAvailable(uint dataId) { }

	// RVA: 0x22504A8 Offset: 0x22504A8 VA: 0x22504A8
	public int GetExpireRemainingSecondsFromWarehouseByDataId(uint dataId) { }

	// RVA: 0x224E898 Offset: 0x224E898 VA: 0x224E898
	public bool IsPrivilegeItemExpired(uint dataId) { }

	// RVA: 0x2250438 Offset: 0x2250438 VA: 0x2250438
	public ulong GetExpireEndUnixFromWarehouseForCountdown(uint dataId) { }

	// RVA: 0x2252B98 Offset: 0x2252B98 VA: 0x2252B98
	public void .ctor() { }
}
