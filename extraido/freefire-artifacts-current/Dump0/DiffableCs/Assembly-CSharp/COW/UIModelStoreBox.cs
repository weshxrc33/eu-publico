// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelStoreBox : UIBaseModel // TypeDefIndex: 27239
{

	// Fields
	public const uint PropID_GotTreasureBoxRes = 2;
	public const uint PropID_GotBundleRes = 4;
	public const uint PropID_GotTreasureBoxByIdsRes = 8;
	public const uint PropID_GotBundleByIdsRes = 16;
	private UIModelStoreBox.StoreBundleData m_StoreBundleData; // 0x20
	private UIModelStoreBox.StoreOptionalBundleData m_StoreOptionalBundleData; // 0x28
	private List<uint> m_StoreBundleCachedIds; // 0x30
	private bool m_IsBundleRequest; // 0x38
	private List<uint> m_StoreTreasureBoxCachedIds; // 0x40
	private bool m_IsTreasureBoxRequest; // 0x48
	private Dictionary<uint, List<TreasureBoxShowData>> m_UniqueTreasureBoxData; // 0x50
	private Dictionary<uint, List<TreasureBoxShowData>> m_StoreTreasureBoxDict; // 0x58

	// Properties
	private Dictionary<uint, List<BundleShowData>> StoreBundleDict { get; }
	public SortedDictionary<uint, List<OptionalBundleShowData>> StoreOptionalBundleDict { get; }
	private Dictionary<uint, List<TreasureBoxShowData>> StoreTreasureBoxDict { get; set; }

	// Methods

	// RVA: 0x4D4B97C Offset: 0x4D4B97C VA: 0x4D4B97C
	private Dictionary<uint, List<BundleShowData>> get_StoreBundleDict() { }

	// RVA: 0x4D4BA58 Offset: 0x4D4BA58 VA: 0x4D4BA58
	public bool TryGetValue(uint bundleID, out List<BundleShowData> bundleShowDatas) { }

	// RVA: 0x4D4BDB8 Offset: 0x4D4BDB8 VA: 0x4D4BDB8
	public bool ContainsKey(uint bundleID) { }

	// RVA: 0x4D4BF38 Offset: 0x4D4BF38 VA: 0x4D4BF38
	public SortedDictionary<uint, List<OptionalBundleShowData>> get_StoreOptionalBundleDict() { }

	// RVA: 0x4D4C014 Offset: 0x4D4C014 VA: 0x4D4C014
	private Dictionary<uint, List<TreasureBoxShowData>> get_StoreTreasureBoxDict() { }

	// RVA: 0x4D4C074 Offset: 0x4D4C074 VA: 0x4D4C074
	private void set_StoreTreasureBoxDict(Dictionary<uint, List<TreasureBoxShowData>> value) { }

	// RVA: 0x4D4C0E4 Offset: 0x4D4C0E4 VA: 0x4D4C0E4
	public bool TryGetStoreTreasureBoxValue(uint id, out List<TreasureBoxShowData> listData) { }

	// RVA: 0x4D4C28C Offset: 0x4D4C28C VA: 0x4D4C28C
	public bool ContainsStoreTreasureBox(uint id) { }

	// RVA: 0x4D4C3D4 Offset: 0x4D4C3D4 VA: 0x4D4C3D4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D4C434 Offset: 0x4D4C434 VA: 0x4D4C434
	public void AddTreasureBoxToCacheAndRequestInfo(uint id) { }

	// RVA: 0x4D4C584 Offset: 0x4D4C584 VA: 0x4D4C584
	public void CSGetTreasureBoxByIds() { }

	[IDTag(0)]
	// RVA: 0x4D4C848 Offset: 0x4D4C848 VA: 0x4D4C848
	private TreasureBoxShowData FindData(TreasureBoxShowData data) { }

	[IDTag(1)]
	// RVA: 0x4D4CA04 Offset: 0x4D4CA04 VA: 0x4D4CA04
	private TreasureBoxShowData FindData(CrateTreasureGroupDesc data) { }

	// RVA: 0x4D4CB8C Offset: 0x4D4CB8C VA: 0x4D4CB8C
	public void AddUniqueTreasureBoxData(TreasureBoxShowData data) { }

	// RVA: 0x4D4CD54 Offset: 0x4D4CD54 VA: 0x4D4CD54
	public void AddLocalTreasureBoxData(List<TreasureBoxDataBoxData> lstBox, List<TreasureBoxShowData> lstItem) { }

	// RVA: 0x4D4D194 Offset: 0x4D4D194 VA: 0x4D4D194
	public void ProcessTreasureBox(CSGetTreasureBoxRes treasureBoxRes, bool notify = true) { }

	// RVA: 0x4D4D8E4 Offset: 0x4D4D8E4 VA: 0x4D4D8E4
	public void AddBundleToCacheAndRequestInfo(uint id) { }

	// RVA: 0x4D4DCF0 Offset: 0x4D4DCF0 VA: 0x4D4DCF0
	public void AddBundleToCacheWithoutRequest(uint id) { }

	// RVA: 0x4D4DA34 Offset: 0x4D4DA34 VA: 0x4D4DA34
	public void GetBundleByIds() { }

	// RVA: 0x4D4DE30 Offset: 0x4D4DE30 VA: 0x4D4DE30
	public void ProcessBundleUpdateLocal(CSGetBundleRes bundleRes) { }

	// RVA: 0x4D4E1C8 Offset: 0x4D4E1C8 VA: 0x4D4E1C8
	public void ProcessBundle(CSGetBundleRes bundleRes, bool notify = true) { }

	// RVA: 0x4D4E9BC Offset: 0x4D4E9BC VA: 0x4D4E9BC
	public void ProcessOptionalBundle(CSGetOptionalBundleRes optionalBundleRes) { }

	// RVA: 0x4D4EC90 Offset: 0x4D4EC90 VA: 0x4D4EC90
	public void ProcessLocalBundle(List<CSVBaseData> bundleData) { }

	// RVA: 0x4D4F1CC Offset: 0x4D4F1CC VA: 0x4D4F1CC
	public void ProcessLocalOptionalBundle(List<OptionalBundleData> optionalbundleData) { }

	// RVA: 0x4D4F780 Offset: 0x4D4F780 VA: 0x4D4F780
	public void UnloadBundleData() { }

	// RVA: 0x4D4F7F0 Offset: 0x4D4F7F0 VA: 0x4D4F7F0
	public void ReloadBundleData() { }

	// RVA: 0x4D4FC9C Offset: 0x4D4FC9C VA: 0x4D4FC9C
	public List<BundleShowData> GetBundleShowDatas(uint bundleId, bool includeTailorAdvance = false) { }

	// RVA: 0x4D4FE50 Offset: 0x4D4FE50 VA: 0x4D4FE50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StoreBundleData // TypeDefIndex: 27235
{

	// Fields
	private List<BundleShowData> m_UniqueBundleShowData; // 0x10
	private Dictionary<uint, List<BundleShowData>> m_StoreBundleDic; // 0x18
	private Dictionary<uint, List<BundleShowData>> m_ServerBundleDic; // 0x20
	private readonly Dictionary<uint, Dictionary<uint, BundleUpdateLocalDesc>> m_ServerBundleUpdateLocalDic; // 0x28

	// Methods

	// RVA: 0x4D4F8C4 Offset: 0x4D4F8C4 VA: 0x4D4F8C4
	public void LoadFromServerData() { }

	// RVA: 0x4D4EEA4 Offset: 0x4D4EEA4 VA: 0x4D4EEA4
	public void UnloadData() { }

	// RVA: 0x4D50260 Offset: 0x4D50260 VA: 0x4D50260
	private BundleShowData FindData(BundleShowData data) { }

	// RVA: 0x4D4EF2C Offset: 0x4D4EF2C VA: 0x4D4EF2C
	public void AddLocalBundle(uint dataID, BundleShowData data) { }

	// RVA: 0x4D4BC04 Offset: 0x4D4BC04 VA: 0x4D4BC04
	public void AddLocalBundleChecked(uint bundleID, List<BundleShowData> bundleShowDatas) { }

	// RVA: 0x4D4E784 Offset: 0x4D4E784 VA: 0x4D4E784
	public void AddServerBundle(BundleShow bundle_show) { }

	// RVA: 0x4D4DEE8 Offset: 0x4D4DEE8 VA: 0x4D4DEE8
	public void AddServerBundleUpdateLocal(List<BundleUpdateLocalDesc> bundleUpdateLocalDescs) { }

	// RVA: 0x4D4E3E8 Offset: 0x4D4E3E8 VA: 0x4D4E3E8
	public void ReplaceBundleServer(List<BundleShow> bundleShows) { }

	// RVA: 0x4D50464 Offset: 0x4D50464 VA: 0x4D50464
	private void ReplaceBundleClient(uint bundleID, BundleShowData bundleShowData) { }

	// RVA: 0x4D505FC Offset: 0x4D505FC VA: 0x4D505FC
	private void UpdateBundleShowData(BundleShowData bundleShowData, BundleUpdateLocalDesc bundleUpdateLocalDesc) { }

	// RVA: 0x4D4BA00 Offset: 0x4D4BA00 VA: 0x4D4BA00
	public Dictionary<uint, List<BundleShowData>> GetStoreBundleDic() { }

	// RVA: 0x4D4FFE8 Offset: 0x4D4FFE8 VA: 0x4D4FFE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StoreOptionalBundleData // TypeDefIndex: 27236
{

	// Fields
	private SortedDictionary<uint, List<OptionalBundleShowData>> m_StoreOptionalBundleDic; // 0x10
	private Dictionary<uint, List<OptionalBundleShowData>> m_ServerOptionalBundleDic; // 0x18

	// Methods

	// RVA: 0x4D4FAB0 Offset: 0x4D4FAB0 VA: 0x4D4FAB0
	public void LoadFromServerData() { }

	// RVA: 0x4D4F428 Offset: 0x4D4F428 VA: 0x4D4F428
	public void UnloadData() { }

	// RVA: 0x4D4F4B8 Offset: 0x4D4F4B8 VA: 0x4D4F4B8
	public void AddLocalOptionalBundle(uint dataID, OptionalBundleShowData data) { }

	// RVA: 0x4D4EB7C Offset: 0x4D4EB7C VA: 0x4D4EB7C
	public void AddServerOptionalBundle(OptionalBundleShow bundle_show) { }

	// RVA: 0x4D4BFBC Offset: 0x4D4BFBC VA: 0x4D4BFBC
	public SortedDictionary<uint, List<OptionalBundleShowData>> GetStoreOptionalBundleDic() { }

	// RVA: 0x4D50140 Offset: 0x4D50140 VA: 0x4D50140
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 27237
{

	// Fields
	public UIModelStoreBox <>4__this; // 0x10
	public CSGetTreasureBoxByIDsReq req; // 0x18

	// Methods

	// RVA: 0x4D4C840 Offset: 0x4D4C840 VA: 0x4D4C840
	public void .ctor() { }

	// RVA: 0x4D506C4 Offset: 0x4D506C4 VA: 0x4D506C4
	internal void <CSGetTreasureBoxByIds>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 27238
{

	// Fields
	public UIModelStoreBox <>4__this; // 0x10
	public CSGetBundleByIDsReq req; // 0x18

	// Methods

	// RVA: 0x4D4DE28 Offset: 0x4D4DE28 VA: 0x4D4DE28
	public void .ctor() { }

	// RVA: 0x4D508FC Offset: 0x4D508FC VA: 0x4D508FC
	internal void <GetBundleByIds>b__0(HttpErrorCode errorCode, object res) { }
}
