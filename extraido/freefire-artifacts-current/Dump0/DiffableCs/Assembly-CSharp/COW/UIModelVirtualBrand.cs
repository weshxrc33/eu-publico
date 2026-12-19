// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelVirtualBrand : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 27441
{

	// Fields
	private CSGetVirtualBrandDescRes m_virtualBrandDesc; // 0x20
	private CSGetVirtualBrandInfoRes m_virtualBrandInfo; // 0x28
	public const string VIRTUAL_BRAND_KEY_SET_CNT_IN_SINGLE_BRAND = "VIRTUAL_BRAND_KEY_CLOTH_CNT_IN_SINGLE_BRAND_{0}_{1}";
	public const string VIRTUAL_BRAND_KEY_BRAND_TAB_ITEM_CNT = "VIRTUAL_BRAND_KEY_BRAND_TAB_ITEM_CNT_{0}_{1}_{2}";
	private const uint DESC_READY = 1;
	private const uint INFO_READY = 2;
	private BitArrayBoolean m_CurReadyFlag; // 0x30
	private Dictionary<uint, VirtualBrandBannerData> m_dicBannerCfg; // 0x38
	private Dictionary<uint, VirtualBrandGainData> m_dicGainCfg; // 0x40
	private Dictionary<uint, VirtualBrandLogoTouch> m_dicLogoTouch; // 0x48
	private Dictionary<uint, VirtualBrandLogoDesc> m_dicLogoDesc; // 0x50
	private Dictionary<uint, HashSet<uint>> m_dicBrandContainConditionIDs; // 0x58
	private Dictionary<uint, VirtualBrandCollectionValueRewardDesc> m_dicCollectionValueRewardDesc; // 0x60
	private Dictionary<uint, HashSet<uint>> m_dicTabClothIDs; // 0x68
	private Dictionary<uint, VirtualBrandClothesDesc> m_dicClothDesc; // 0x70
	private Dictionary<uint, VirtualBrandCollectionValueDesc> m_dicCollectionValueDesc; // 0x78
	private Dictionary<uint, HashSet<uint>> m_dicSetContainItemIDs; // 0x80
	private Dictionary<uint, VirtualBrandStoryDesc> m_dicStoryDesc; // 0x88
	private Dictionary<uint, VirtualBrandInfo> m_dicVirtualBrandInfo; // 0x90
	private List<uint> m_listSortedBrandID; // 0x98
	private Dictionary<uint, List<ConditionNode>> m_dicSortedBrandContainConditionIDs; // 0xA0
	private Dictionary<uint, List<uint>> m_dicTabSortedSetID; // 0xA8
	private Dictionary<uint, uint> m_DicSetCollectionValue; // 0xB0
	private readonly Dictionary<uint, VirtualBrandTagDesc> m_DicBrandTagDesc; // 0xB8
	private Dictionary<uint, List<uint>> m_dicBrandSortedTabs; // 0xC0
	private Dictionary<uint, uint> m_dicBrandCachedCollectionValue; // 0xC8
	private Dictionary<uint, uint> m_dicSetCurrentState; // 0xD0
	private readonly Dictionary<uint, List<string>> m_dicBrandResNameList; // 0xD8
	public const uint PropID_Desc_Update = 2;
	public const uint PropID_Info_Update = 4;
	public const uint PropID_Get_Condition_Reward = 8;

	// Methods

	// RVA: 0x4DEFF10 Offset: 0x4DEFF10 VA: 0x4DEFF10 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4DEFF80 Offset: 0x4DEFF80 VA: 0x4DEFF80
	public uint GetVirtualBrandIDByBundleID(uint bundleID) { }

	// RVA: 0x4DF01BC Offset: 0x4DF01BC VA: 0x4DF01BC
	public uint GetVirtualtBrandBrandIdBySetID(uint setID) { }

	// RVA: 0x4DF02E8 Offset: 0x4DF02E8 VA: 0x4DF02E8
	public void UpdateVirtualBrandCollectionInfo(List<VirtualBrandTCP> virtualBrandTCPs) { }

	// RVA: 0x4DF06AC Offset: 0x4DF06AC VA: 0x4DF06AC
	private void UpdateCachedCollectionValue(bool force) { }

	// RVA: 0x4DF083C Offset: 0x4DF083C VA: 0x4DF083C
	public void ManualUpdateCachedCollectionValue(uint brand, uint increasement) { }

	// RVA: 0x4DF097C Offset: 0x4DF097C VA: 0x4DF097C
	private uint GetOriginalCollectionValueByBrand(uint brandID) { }

	// RVA: 0x4DF0A38 Offset: 0x4DF0A38 VA: 0x4DF0A38
	private uint GetCurrentCollectionValueByBrand(uint brandID) { }

	// RVA: 0x4DF0B14 Offset: 0x4DF0B14 VA: 0x4DF0B14
	public bool IsCollectionValueChangeByBrand(uint brandID, out uint originalValue, out uint currentValue, bool updateAfterRead) { }

	// RVA: 0x4DF0BE0 Offset: 0x4DF0BE0 VA: 0x4DF0BE0
	public bool IsCollectionValueItem(uint itemID, out uint brandID, out uint collectionValue) { }

	// RVA: 0x4DF0D44 Offset: 0x4DF0D44 VA: 0x4DF0D44
	public uint CalculateTabKey(uint brandID, BrandShowCaseTabType tab) { }

	// RVA: 0x4DF0DBC Offset: 0x4DF0DBC VA: 0x4DF0DBC
	public uint GetTabTypeByItemID(uint itemID) { }

	// RVA: 0x4DF0EA0 Offset: 0x4DF0EA0 VA: 0x4DF0EA0
	public List<uint> GetSortedTabsByBrand(uint brandID) { }

	// RVA: 0x4DF0F64 Offset: 0x4DF0F64 VA: 0x4DF0F64
	public List<uint> GetAllBundleIdsByBrandId(uint brandId) { }

	// RVA: 0x4DF14C0 Offset: 0x4DF14C0 VA: 0x4DF14C0
	public bool IsDescAndInfoReady() { }

	// RVA: 0x4DF151C Offset: 0x4DF151C VA: 0x4DF151C
	public List<uint> GetSortedBrandIDs() { }

	// RVA: 0x4DF157C Offset: 0x4DF157C VA: 0x4DF157C
	public VirtualBrandBannerData GetBannerDataByBrandID(uint brandID) { }

	// RVA: 0x4DF1638 Offset: 0x4DF1638 VA: 0x4DF1638
	public VirtualBrandLogoTouch GetEntranceDataByBrandID(uint brandID) { }

	// RVA: 0x4DF16FC Offset: 0x4DF16FC VA: 0x4DF16FC
	public VirtualBrandGainData GetGainDataByBrandID(uint brandID) { }

	// RVA: 0x4DF17C0 Offset: 0x4DF17C0 VA: 0x4DF17C0
	public List<ConditionNode> GetSortedConditionInfoByBrandID(uint brandID) { }

	// RVA: 0x4DF187C Offset: 0x4DF187C VA: 0x4DF187C
	public bool CheckIsAbleToClaimeAward(uint brandID) { }

	// RVA: 0x4DF1A38 Offset: 0x4DF1A38 VA: 0x4DF1A38
	public ConditionNode GetCurConditionNodeByBrandId(uint brandID) { }

	// RVA: 0x4DF1E00 Offset: 0x4DF1E00 VA: 0x4DF1E00
	public ConditionNode GetPrevConditionNode(ConditionNode conditionNode) { }

	// RVA: 0x4DF1F00 Offset: 0x4DF1F00 VA: 0x4DF1F00
	public VirtualBrandCollectionValueRewardDesc GetPrevConditionInfoByConditionNode(ConditionNode conditionNode) { }

	// RVA: 0x4DF13B4 Offset: 0x4DF13B4 VA: 0x4DF13B4
	public List<uint> GetSortedSetIDByBrandTab(uint brandID, BrandShowCaseTabType tab) { }

	// RVA: 0x4DF1F88 Offset: 0x4DF1F88 VA: 0x4DF1F88
	public int GetSetOwnerCountBySetID(uint setID) { }

	// RVA: 0x4DF21C0 Offset: 0x4DF21C0 VA: 0x4DF21C0
	public uint GetCollectionValueBySetId(uint setId) { }

	// RVA: 0x4DF2284 Offset: 0x4DF2284 VA: 0x4DF2284
	public bool IsNewVirtualBrandLogoBrand(uint brandID) { }

	// RVA: 0x4DF2450 Offset: 0x4DF2450 VA: 0x4DF2450
	public bool GetSetOwnerBySetID(uint setID) { }

	// RVA: 0x4DF20CC Offset: 0x4DF20CC VA: 0x4DF20CC
	private uint[] GetSetItemsBySetID(uint setID) { }

	// RVA: 0x4DF04A4 Offset: 0x4DF04A4 VA: 0x4DF04A4
	public VirtualBrandInfo GetVirtualBrandInfoByBrandID(uint id) { }

	// RVA: 0x4DF253C Offset: 0x4DF253C VA: 0x4DF253C
	public string GetVirtualBrandTagSpriteNameByBrandId(uint id) { }

	// RVA: 0x4DF2394 Offset: 0x4DF2394 VA: 0x4DF2394
	public VirtualBrandLogoDesc GetVirtualBrandLogoDescByBrandID(uint id) { }

	// RVA: 0x4DF1CFC Offset: 0x4DF1CFC VA: 0x4DF1CFC
	public VirtualBrandCollectionValueRewardDesc GetVirtualBrandConditionInfoByConditionID(uint id) { }

	// RVA: 0x4DF022C Offset: 0x4DF022C VA: 0x4DF022C
	public VirtualBrandClothesDesc GetVirtualBrandClothDescBySetID(uint id) { }

	// RVA: 0x4DF2658 Offset: 0x4DF2658 VA: 0x4DF2658
	public uint GetBundleIDBySetID(uint setID) { }

	// RVA: 0x4DF26D0 Offset: 0x4DF26D0 VA: 0x4DF26D0
	public VirtualBrandStoryDesc GetVirtualBrandStoreByBrandID(uint id) { }

	// RVA: 0x4DF2794 Offset: 0x4DF2794 VA: 0x4DF2794
	public uint GetVirtualtBrandBrandIdByItemID(uint itemID) { }

	[IDTag(1)]
	// RVA: 0x4DF285C Offset: 0x4DF285C VA: 0x4DF285C
	public bool IsWarmUpVirtualBrandLogo(uint brandID) { }

	[IDTag(0)]
	// RVA: 0x4DF2928 Offset: 0x4DF2928 VA: 0x4DF2928
	public bool IsWarmUpVirtualBrandLogo(VirtualBrandLogoDesc desc) { }

	// RVA: 0x4DF2A1C Offset: 0x4DF2A1C VA: 0x4DF2A1C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DF2A7C Offset: 0x4DF2A7C VA: 0x4DF2A7C Slot: 4
	public override void Init() { }

	// RVA: 0x4DF2CB8 Offset: 0x4DF2CB8 VA: 0x4DF2CB8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4DF2D7C Offset: 0x4DF2D7C VA: 0x4DF2D7C
	public GoPos GetVirtualBrandGoPosByBundleID(uint bundleId) { }

	// RVA: 0x4DF2E8C Offset: 0x4DF2E8C VA: 0x4DF2E8C
	private bool IsWarmUpVirtualBrandClothes(uint setID) { }

	// RVA: 0x4DF2F70 Offset: 0x4DF2F70 VA: 0x4DF2F70
	private bool IsNewVirtualBrandClothes(uint setID) { }

	// RVA: 0x4DF306C Offset: 0x4DF306C VA: 0x4DF306C
	private bool IsPurchaseableVirtualBrandClothes(uint setID) { }

	// RVA: 0x4DF3154 Offset: 0x4DF3154 VA: 0x4DF3154
	public uint GetSetStateBySetID(uint setID, bool forceUpdate = false) { }

	// RVA: 0x4DF33F0 Offset: 0x4DF33F0 VA: 0x4DF33F0
	private void UpdateSetState(HashSet<uint> hs) { }

	// RVA: 0x4DF3268 Offset: 0x4DF3268 VA: 0x4DF3268
	private uint UpdateBrandSetState(uint setID) { }

	// RVA: 0x4DF35B8 Offset: 0x4DF35B8 VA: 0x4DF35B8
	private bool IsHasItemChannelInfoBySetId(uint setID) { }

	// RVA: 0x4DF36B8 Offset: 0x4DF36B8 VA: 0x4DF36B8
	private int CompareVBSetID(uint curID, uint nextID) { }

	// RVA: 0x4DF381C Offset: 0x4DF381C VA: 0x4DF381C
	private int CompareCondition(uint curID, uint nextID) { }

	// RVA: 0x4DF3928 Offset: 0x4DF3928 VA: 0x4DF3928
	private int CompareBrandID(uint curID, uint nextID) { }

	// RVA: 0x4DF3B10 Offset: 0x4DF3B10 VA: 0x4DF3B10
	private void InitInfo() { }

	// RVA: 0x4DF3C74 Offset: 0x4DF3C74 VA: 0x4DF3C74
	private void InitDesc() { }

	// RVA: 0x4DF4B54 Offset: 0x4DF4B54 VA: 0x4DF4B54
	private void InitAndSortConditionID() { }

	// RVA: 0x4DF4F58 Offset: 0x4DF4F58 VA: 0x4DF4F58
	private void InitAndSortSetID() { }

	// RVA: 0x4DF51D0 Offset: 0x4DF51D0 VA: 0x4DF51D0
	private void InitAndSortBrandID() { }

	// RVA: 0x4DF2B48 Offset: 0x4DF2B48 VA: 0x4DF2B48
	private void InitCfg() { }

	// RVA: 0x4DF5318 Offset: 0x4DF5318 VA: 0x4DF5318
	public uint GetNextAvailableBrandID(bool next, uint brandID) { }

	// RVA: 0x4DF5498 Offset: 0x4DF5498 VA: 0x4DF5498
	private int GetNextIDIndex(bool next, int cur) { }

	// RVA: 0x4DF05A0 Offset: 0x4DF05A0 VA: 0x4DF05A0
	private void UpdateLabEntranceRedDot() { }

	// RVA: 0x4DF558C Offset: 0x4DF558C VA: 0x4DF558C
	public bool IsVirtualBrandNeedRedDot() { }

	// RVA: 0x4DF57DC Offset: 0x4DF57DC VA: 0x4DF57DC
	public bool IsBrandNeedRedDot(uint brandID) { }

	// RVA: 0x4DF5B28 Offset: 0x4DF5B28 VA: 0x4DF5B28
	public uint GetVirtualBrandSetCnt(uint brandID) { }

	// RVA: 0x4DF5E50 Offset: 0x4DF5E50 VA: 0x4DF5E50
	public void SetVirtualBrandSetCntKey(uint brandID, uint count) { }

	// RVA: 0x4DF5860 Offset: 0x4DF5860 VA: 0x4DF5860
	public bool IsVirtualBrandNewSetExistInBrand(uint brandID) { }

	// RVA: 0x4DF6020 Offset: 0x4DF6020 VA: 0x4DF6020
	public void ReSortSetId() { }

	// RVA: 0x4DF6088 Offset: 0x4DF6088 VA: 0x4DF6088
	public void SetBrandTabReaded(uint brandID, BrandShowCaseTabType tab) { }

	// RVA: 0x4DF5D20 Offset: 0x4DF5D20 VA: 0x4DF5D20
	public uint GetTabSetCnt(uint brandID, BrandShowCaseTabType tab) { }

	// RVA: 0x4DF6298 Offset: 0x4DF6298 VA: 0x4DF6298
	public void RequestVirtualBrandDesc(LoadingType loadingType = 0, uint httpOption = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DF64E8 Offset: 0x4DF64E8 VA: 0x4DF64E8
	public void RequestVirtualBrandInfo(LoadingType loadingType = 0, uint httpOption = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DF6738 Offset: 0x4DF6738 VA: 0x4DF6738
	public void RequestVirtualBrandReward(uint brandID, uint conditionID, LoadingType loadingType = 0) { }

	// RVA: 0x4DF6A3C Offset: 0x4DF6A3C VA: 0x4DF6A3C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DF6B70 Offset: 0x4DF6B70 VA: 0x4DF6B70
	public uint GetBrandAbTag(uint brandID) { }

	// RVA: 0x4DF6C40 Offset: 0x4DF6C40 VA: 0x4DF6C40
	public bool IsBrandAbReady(uint brandID) { }

	// RVA: 0x4DF6D14 Offset: 0x4DF6D14 VA: 0x4DF6D14
	public void DownloadAllBrandAb(bool skipWarmUp = true) { }

	// RVA: 0x4DF6F60 Offset: 0x4DF6F60 VA: 0x4DF6F60
	public void GetAllClothesResByBrand(uint brandID, List<ResourceID> optionalRes) { }

	// RVA: 0x4DF7360 Offset: 0x4DF7360 VA: 0x4DF7360
	private List<ResourceID> GetResNeedUnload(uint brandID) { }

	// RVA: 0x4DF77B8 Offset: 0x4DF77B8 VA: 0x4DF77B8
	private void ClearResByAbTag(uint tag) { }

	// RVA: 0x4DF79D8 Offset: 0x4DF79D8 VA: 0x4DF79D8 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4DF7B1C Offset: 0x4DF7B1C VA: 0x4DF7B1C Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4DF7BA8 Offset: 0x4DF7BA8 VA: 0x4DF7BA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4DF9FF4 Offset: 0x4DF9FF4 VA: 0x4DF9FF4
	private void <RequestVirtualBrandDesc>b__103_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x4DFA11C Offset: 0x4DFA11C VA: 0x4DFA11C
	private void <RequestVirtualBrandInfo>b__104_0(HttpErrorCode err, object res) { }

	// RVA: 0x4DFA238 Offset: 0x4DFA238 VA: 0x4DFA238
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4DFA240 Offset: 0x4DFA240 VA: 0x4DFA240
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4DFA248 Offset: 0x4DFA248 VA: 0x4DFA248
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4DFA250 Offset: 0x4DFA250 VA: 0x4DFA250
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BrandSetState // TypeDefIndex: 27437
{

	// Fields
	public int value__; // 0x0
	public const UIModelVirtualBrand.BrandSetState Error = 0;
	public const UIModelVirtualBrand.BrandSetState Normal_UnPurchaseable = 1;
	public const UIModelVirtualBrand.BrandSetState Normal_Purchaseable = 2;
	public const UIModelVirtualBrand.BrandSetState Owned = 3;
	public const UIModelVirtualBrand.BrandSetState Warmup = 4;
	public const UIModelVirtualBrand.BrandSetState New_UnPurchaseable = 5;
	public const UIModelVirtualBrand.BrandSetState New_Purchaseable = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 27438
{

	// Fields
	public uint conditionID; // 0x10
	public VirtualBrandInfo vbInfo; // 0x18
	public UIModelVirtualBrand <>4__this; // 0x20

	// Methods

	// RVA: 0x4DF6A34 Offset: 0x4DF6A34 VA: 0x4DF6A34
	public void .ctor() { }

	// RVA: 0x4DFA258 Offset: 0x4DFA258 VA: 0x4DFA258
	internal bool <RequestVirtualBrandReward>b__1(uint value) { }

	// RVA: 0x4DFA268 Offset: 0x4DFA268 VA: 0x4DFA268
	internal void <RequestVirtualBrandReward>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 27439
{

	// Fields
	public ConditionNode curNode; // 0x10

	// Methods

	// RVA: 0x4DF1A30 Offset: 0x4DF1A30 VA: 0x4DF1A30
	public void .ctor() { }

	// RVA: 0x4DFA464 Offset: 0x4DFA464 VA: 0x4DFA464
	internal bool <CheckIsAbleToClaimeAward>b__0(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 27440
{

	// Fields
	public ConditionNode conditionNode; // 0x10

	// Methods

	// RVA: 0x4DF1DB8 Offset: 0x4DF1DB8 VA: 0x4DF1DB8
	public void .ctor() { }

	// RVA: 0x4DFA488 Offset: 0x4DFA488 VA: 0x4DFA488
	internal bool <GetCurConditionNodeByBrandId>b__0(uint conditionId) { }
}
