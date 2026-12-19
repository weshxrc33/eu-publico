// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class SceneEditResourceShopManager // TypeDefIndex: 32839
{

	// Fields
	public readonly string LoadingReason; // 0x10
	public readonly int LoadingDepth; // 0x18
	private const int UPLOAD_DAILY_LIMIT_ERROR_CODE = 2031;
	private const int UPLOAD_LOCK_ERROR_CODE = 2036;
	public Dictionary<ulong, UGCResourceShopMetaData> ShopDictionary; // 0x20
	public Dictionary<ulong, UGCResourceShopMetaData> UploadDictionary; // 0x28
	public Dictionary<string, ResourceShopRecommendationData> RecommendationDictionary; // 0x30
	public List<ulong> OwnedList; // 0x38
	public Dictionary<ulong, ShopAuthorInfo> AuthorInfoDictionary; // 0x40
	public HashSet<ulong> LikeHashSet; // 0x48
	private Dictionary<int, List<UGCAssetsStoreType>> m_SubTypeDictionary; // 0x50
	private List<ResourceShopRecommendationData> m_RecommendationList; // 0x58
	private Dictionary<int, UGCRSP_UploadData> UploadingDictionary; // 0x60
	private Dictionary<ulong, byte[]> UploadingDataDictionary; // 0x68
	public Dictionary<int, ShopStatusData> ShopStatusConfig; // 0x70
	private UIModelSceneEdit m_ModelSceneEdit; // 0x78
	public UGCRSP_PersonalLimitResInner PersonalLimit; // 0x80

	// Properties
	public Dictionary<int, List<UGCAssetsStoreType>> SubTypeDictionary { get; }

	// Methods

	// RVA: 0x5758634 Offset: 0x5758634 VA: 0x5758634
	public Dictionary<int, List<UGCAssetsStoreType>> get_SubTypeDictionary() { }

	// RVA: 0x5758CF8 Offset: 0x5758CF8 VA: 0x5758CF8
	public void .ctor() { }

	// RVA: 0x575991C Offset: 0x575991C VA: 0x575991C
	public bool IsUploading(ulong resourceId) { }

	// RVA: 0x5759AFC Offset: 0x5759AFC VA: 0x5759AFC
	public static string GetRecommendationKey(uint typeId, uint eventId) { }

	// RVA: 0x5759BE4 Offset: 0x5759BE4 VA: 0x5759BE4
	public List<ResourceShopRecommendationData> GetRecommendationList() { }

	// RVA: 0x5759C44 Offset: 0x5759C44 VA: 0x5759C44
	private ulong GetUploadUnlockTime() { }

	// RVA: 0x5759CBC Offset: 0x5759CBC VA: 0x5759CBC
	public bool IsUploadLocked() { }

	// RVA: 0x5759DD8 Offset: 0x5759DD8 VA: 0x5759DD8
	public bool TryShowUploadBanToast() { }

	// RVA: 0x5759E9C Offset: 0x5759E9C VA: 0x5759E9C
	private void ShowUploadBanToast(ulong uploadUnlockTime) { }

	// RVA: 0x575A2F8 Offset: 0x575A2F8 VA: 0x575A2F8
	public int GetUploadTaskId(ulong resourceId) { }

	// RVA: 0x575A4C8 Offset: 0x575A4C8 VA: 0x575A4C8
	public void HandleResourceStoreNickNameResponse(object res) { }

	// RVA: 0x575A774 Offset: 0x575A774 VA: 0x575A774
	public void HandleResourceStoreNotify(UGCRSP_Notify data) { }

	// RVA: 0x575AA24 Offset: 0x575AA24 VA: 0x575AA24
	public void HandleResourceStoreResponse(object resObj, object reqObj, object[] extra) { }

	// RVA: 0x575F960 Offset: 0x575F960 VA: 0x575F960
	public void RequestUploadTemplate(IGADFDKGMEI data, string name, string desc, int bPublic, int editState, int mainCategory, int subCategory, string path, Action callback) { }

	// RVA: 0x575B0CC Offset: 0x575B0CC VA: 0x575B0CC
	private void HandleUploadUrlRes(UGCRSP_UploadRes res, object[] extra) { }

	// RVA: 0x576083C Offset: 0x576083C VA: 0x576083C
	private void RequestUploadSuccess(int taskId) { }

	// RVA: 0x575BC40 Offset: 0x575BC40 VA: 0x575BC40
	private void HandleUploadSuccessRes(UGCRSP_UploadSuccessRes res) { }

	// RVA: 0x5760A08 Offset: 0x5760A08 VA: 0x5760A08
	private void RequestUploadFailure(int taskId) { }

	// RVA: 0x5760C30 Offset: 0x5760C30 VA: 0x5760C30
	public void RequestDetail(string code, Action callback) { }

	// RVA: 0x575C0E8 Offset: 0x575C0E8 VA: 0x575C0E8
	private void HandleDetailRes(UGCRSP_DetailRes res, object[] extra) { }

	// RVA: 0x575A940 Offset: 0x575A940 VA: 0x575A940
	public void RequestUploadDetail(ulong resourceId) { }

	// RVA: 0x575C368 Offset: 0x575C368 VA: 0x575C368
	private void HandleUploadDetailRes(UGCRSP_DetailRes res) { }

	// RVA: 0x5759680 Offset: 0x5759680 VA: 0x5759680
	public void RequestUploadList() { }

	// RVA: 0x575BEF4 Offset: 0x575BEF4 VA: 0x575BEF4
	private void HandleUploadListRes(UGCRSP_ResourceListRes res) { }

	// RVA: 0x5759840 Offset: 0x5759840 VA: 0x5759840
	public void RequestLikeList() { }

	// RVA: 0x575E218 Offset: 0x575E218 VA: 0x575E218
	private void HandleLikeListRes(UGCRSP_LikeListRes res) { }

	// RVA: 0x5760E44 Offset: 0x5760E44 VA: 0x5760E44
	public void RequestLikeOrCancel(ulong resourceId, bool bLike) { }

	// RVA: 0x575E450 Offset: 0x575E450 VA: 0x575E450
	private void HandleLikeRes(UGCRSP_OptionRes res, object reqObj) { }

	// RVA: 0x575E828 Offset: 0x575E828 VA: 0x575E828
	private void HandleCancelLikeRes(UGCRSP_OptionRes res, object reqObj) { }

	// RVA: 0x5760FB4 Offset: 0x5760FB4 VA: 0x5760FB4
	public void RequestSearch3D(int page, int size, string searchKey) { }

	// RVA: 0x575EC00 Offset: 0x575EC00 VA: 0x575EC00
	private void HandleSearch3DRes(UGCRSP_ResourceListRes res) { }

	// RVA: 0x57594C8 Offset: 0x57594C8 VA: 0x57594C8
	private void RequestPersonalLimit() { }

	// RVA: 0x575EE40 Offset: 0x575EE40 VA: 0x575EE40
	private void HandlePersonalLimitRes(UGCRSP_PersonalLimitRes res, object reqObj) { }

	// RVA: 0x57595A4 Offset: 0x57595A4 VA: 0x57595A4
	private void RequestRecommendedMenu() { }

	// RVA: 0x575EED8 Offset: 0x575EED8 VA: 0x575EED8
	private void HandleRecommendedMenuRes(UGCRSP_RecommendedMenuRes res) { }

	// RVA: 0x57610CC Offset: 0x57610CC VA: 0x57610CC
	private void RequestRecommendedList(uint typeId, uint eventId) { }

	// RVA: 0x575F3F8 Offset: 0x575F3F8 VA: 0x575F3F8
	private void HandleRecommendedListRes(UGCRSP_RecommendedListRes res, object reqObj) { }

	// RVA: 0x5759760 Offset: 0x5759760 VA: 0x5759760
	public void RequestOwnedList() { }

	// RVA: 0x575C4C4 Offset: 0x575C4C4 VA: 0x575C4C4
	private void HandleOwnedListRes(UGCRSP_ResourceListRes res) { }

	// RVA: 0x5761838 Offset: 0x5761838 VA: 0x5761838
	public void RequestShopList(int page, int size, int mainCategory, int subCategory, string sortValue, string searchValue) { }

	// RVA: 0x575C7B0 Offset: 0x575C7B0 VA: 0x575C7B0
	private void HandleShopListRes(UGCRSP_ResourceListRes res, object req) { }

	// RVA: 0x5760348 Offset: 0x5760348 VA: 0x5760348
	private UGCResourceShopMetaData BuildMetaData(UGCRSP_ResourceData resourceData) { }

	// RVA: 0x5761A34 Offset: 0x5761A34 VA: 0x5761A34
	private static void TryBackfillIndexAndPackage(UGCResourceShopMetaData metaData) { }

	// RVA: 0x5761B74 Offset: 0x5761B74 VA: 0x5761B74
	public void RequestUploadOffline(ulong resourceId) { }

	// RVA: 0x575D9E0 Offset: 0x575D9E0 VA: 0x575D9E0
	private void HandleUploadOfflineRes(UGCRSP_OptionRes res, object reqObj) { }

	// RVA: 0x5761D24 Offset: 0x5761D24 VA: 0x5761D24
	public void RequestUploadDelete(ulong resourceId) { }

	// RVA: 0x575DE58 Offset: 0x575DE58 VA: 0x575DE58
	private void HandleUploadDeleteRes(UGCRSP_OptionRes res, object reqObj) { }

	// RVA: 0x5761EF8 Offset: 0x5761EF8 VA: 0x5761EF8
	public void RequestBuy(ulong resourceId, string code) { }

	// RVA: 0x575CAF4 Offset: 0x575CAF4 VA: 0x575CAF4
	private void HandleBuyRes(UGCRSP_BuyRes res, object reqObj) { }

	// RVA: 0x5762390 Offset: 0x5762390 VA: 0x5762390
	public void RequestCancelBuy(ulong resourceId) { }

	// RVA: 0x575D138 Offset: 0x575D138 VA: 0x575D138
	private void HandleCancelBuyRes(UGCRSP_BuyRes res, object reqObj) { }

	// RVA: 0x57624F0 Offset: 0x57624F0 VA: 0x57624F0
	public void RequestSearchResourceCode(string code) { }

	// RVA: 0x575D5E8 Offset: 0x575D5E8 VA: 0x575D5E8
	private void HandleSearchResourceCode(UGCRSP_SearchRes res) { }

	// RVA: 0x5762664 Offset: 0x5762664 VA: 0x5762664
	public ShopStatusData GetShopStatusConfig(ulong resourceId) { }

	// RVA: 0x57602D0 Offset: 0x57602D0 VA: 0x57602D0
	public void OpenLoadingUI() { }

	// RVA: 0x57627C4 Offset: 0x57627C4 VA: 0x57627C4
	public void CloseLoadingUI() { }

	// RVA: 0x576217C Offset: 0x576217C VA: 0x576217C
	public void DownloadResourceBytes(UGCResourceShopMetaData metaData) { }

	// RVA: 0x57611F8 Offset: 0x57611F8 VA: 0x57611F8
	private void LoadStoreAssets(UGCResourceShopMetaData metaData) { }

	// RVA: 0x57604A4 Offset: 0x57604A4 VA: 0x57604A4
	public void LoadCreatedAsset(string assetId, MFABJLNMPLP resourceType) { }

	// RVA: 0x57628A8 Offset: 0x57628A8 VA: 0x57628A8
	private bool TryGetCreatedAssetMeta(UGCAssetExplorer explorer, string assetId, MFABJLNMPLP resourceType, out UGCAssetMetadata metadata) { }

	// RVA: 0x5762A30 Offset: 0x5762A30 VA: 0x5762A30
	public bool GotoExplorer(UGCResourceShopMetaData metaData) { }

	// RVA: 0x5762F48 Offset: 0x5762F48 VA: 0x5762F48
	public bool OpenResourceShopDetail(ulong resourceId, EUGCResourceShopTab mainTab, string searchValue = "", int mainCategory = 0, int subCategory = 0, int index = 0, bool bAISearch = false) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32837
{

	// Fields
	public static readonly SceneEditResourceShopManager.<>c <>9; // 0x0
	public static Func<CSVBaseData, int> <>9__13_0; // 0x8
	public static Action <>9__74_1; // 0x10

	// Methods

	// RVA: 0x57632D0 Offset: 0x57632D0 VA: 0x57632D0
	private static void .cctor() { }

	// RVA: 0x5763334 Offset: 0x5763334 VA: 0x5763334
	public void .ctor() { }

	// RVA: 0x576333C Offset: 0x576333C VA: 0x576333C
	internal int <get_SubTypeDictionary>b__13_0(CSVBaseData item) { }

	// RVA: 0x57633C4 Offset: 0x57633C4 VA: 0x57633C4
	internal void <DownloadResourceBytes>b__74_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 32838
{

	// Fields
	public UGCResourceShopMetaData metaData; // 0x10
	public SceneEditResourceShopManager <>4__this; // 0x18

	// Methods

	// RVA: 0x57634F4 Offset: 0x57634F4 VA: 0x57634F4
	public void .ctor() { }

	// RVA: 0x57634FC Offset: 0x57634FC VA: 0x57634FC
	internal void <DownloadResourceBytes>b__0() { }
}
