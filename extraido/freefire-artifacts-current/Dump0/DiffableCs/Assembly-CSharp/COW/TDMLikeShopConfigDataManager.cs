// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TDMLikeShopConfigDataManager // TypeDefIndex: 11928
{

	// Fields
	private bool hasSyncWithServer; // 0x10
	private Dictionary<uint, List<TDMLikeShopConfigData>> m_TDMLikeShopDataDic; // 0x18
	private Dictionary<uint, TDMLikeShopConfigData> m_TDMLikeShopDataExpandDic; // 0x20

	// Methods

	// RVA: 0x50CFBFC Offset: 0x50CFBFC VA: 0x50CFBFC
	public void LoadTDMLikeShopData() { }

	// RVA: 0x50D00D0 Offset: 0x50D00D0 VA: 0x50D00D0
	public void OnServerSyncTDMLikeShop(List<DBAJFGHCPPE> tdmShopItems) { }

	// RVA: 0x50D06B0 Offset: 0x50D06B0 VA: 0x50D06B0
	public List<uint> GetTDMShopFilterList() { }

	// RVA: 0x50D0784 Offset: 0x50D0784 VA: 0x50D0784
	public TDMLikeShopConfigData GetTDMShopDataByIndex(uint index) { }

	// RVA: 0x50D0840 Offset: 0x50D0840 VA: 0x50D0840
	public uint GetMainItemDataIDByIndexId(uint indexId) { }

	// RVA: 0x50D0AD0 Offset: 0x50D0AD0 VA: 0x50D0AD0
	public List<TDMLikeShopConfigData> GetTDMShopItemListByFilter(uint filter) { }

	// RVA: 0x50D0B8C Offset: 0x50D0B8C VA: 0x50D0B8C
	public void OnCleanUp() { }

	// RVA: 0x50D0024 Offset: 0x50D0024 VA: 0x50D0024
	private ResourceID GetShopConfigRes() { }

	// RVA: 0x50D0C14 Offset: 0x50D0C14 VA: 0x50D0C14
	public ResourceID GetTDMLikeConfigName(uint map_id, uint mode_id) { }

	// RVA: 0x50D0E04 Offset: 0x50D0E04 VA: 0x50D0E04
	public void .ctor() { }
}
