// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCollectionCustom : UIBaseModel // TypeDefIndex: 25710
{

	// Fields
	public const uint PropID_ChangeCustomDataSuccess = 2;
	public const uint PropID_GetCustomDataSuccess = 4;
	private Dictionary<ulong, Dictionary<uint, string>> m_CollectionCustomDictByAccount; // 0x20
	private Dictionary<ulong, string> m_CollectionCustomNickNameDictByAccount; // 0x28
	public Dictionary<uint, CollectionCustomDesc> m_CollectionCustomDescs; // 0x30
	public const int DefaultJerseyNumber = 9;
	public bool m_IsCustomDataReady; // 0x38
	private bool m_IsPendingGetCustomData; // 0x39
	private Dictionary<uint, RenderTexture> m_CollectionCustomRenderTextureDict; // 0x40
	private Dictionary<uint, RenderTexture> m_CollectionCustomRenderTextureDictForSharer; // 0x48
	private Dictionary<uint, bool> m_CollectionCustomRenderTextureDirtyDict; // 0x50
	private GameObject m_JerseyNumberCustomGO; // 0x58
	private CaptureCustomToMaterial m_JerseyNumberCustomComponent; // 0x60
	public const int FirstPlayerY = 200;
	private const int OtherPlayerStartY = 400;
	private const int PlayerYStep = 200;
	private const int MaxYStep = 2400;
	private const string LocalLootBoxCustomDataPrefsKeyFormat = "{0}_CUSTOMITEM_{1}";
	private const string LocalLootBoxCustomLogPrefsKeyFormat = "{0}_CUSTOMITEM_LOG_{1}";
	private int m_NextAvailableY; // 0x68
	public bool UseSharerRenderTexture; // 0x6C
	public bool LocalAvatarNameOrNumberDirty; // 0x6D
	public Dictionary<uint, CustomSortIDDesc> m_CollectionCustomSortIDDescDict; // 0x70

	// Methods

	// RVA: 0x479E428 Offset: 0x479E428 VA: 0x479E428 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x479E488 Offset: 0x479E488 VA: 0x479E488
	public void ProcessCollectionCustomDesc(List<CollectionCustomDesc> datas) { }

	// RVA: 0x479E6A8 Offset: 0x479E6A8 VA: 0x479E6A8
	public void ProcessCollectionCustomSortIDDesc(List<CustomSortIDDesc> datas) { }

	// RVA: 0x479E8AC Offset: 0x479E8AC VA: 0x479E8AC
	public CustomSortIDDesc GetCollectionCustomSortIDDesc(uint itemSortId) { }

	// RVA: 0x479E970 Offset: 0x479E970 VA: 0x479E970
	public bool IsItemCanCustom(uint itemId) { }

	// RVA: 0x479EA28 Offset: 0x479EA28 VA: 0x479EA28
	public string GetJerseyNumberSpriteName(int number) { }

	// RVA: 0x479ECC0 Offset: 0x479ECC0 VA: 0x479ECC0
	public CollectionCustomDesc GetCollectionCustomDesc(uint itemId) { }

	// RVA: 0x479EDA0 Offset: 0x479EDA0 VA: 0x479EDA0
	public CollectionCustomType GetCollectionCustomType(uint itemId) { }

	// RVA: 0x479EE44 Offset: 0x479EE44 VA: 0x479EE44
	public List<uint> GetCollectionCustomTypes(uint itemId) { }

	// RVA: 0x479F000 Offset: 0x479F000 VA: 0x479F000
	public Dictionary<uint, string> GetSelfCollectionCustomData() { }

	[IDTag(0)]
	// RVA: 0x479F2D4 Offset: 0x479F2D4 VA: 0x479F2D4
	public void SetCustomData(ulong accountID, string nickName, List<AccountCollectionCustomItemInfo> customDataList) { }

	[IDTag(1)]
	// RVA: 0x479F9A4 Offset: 0x479F9A4 VA: 0x479F9A4
	public void SetCustomData(ulong accountID, string nickName, List<AccountCollectionCustomItemInfo> customDataList) { }

	// RVA: 0x479F7B4 Offset: 0x479F7B4 VA: 0x479F7B4
	public void SetCollectionCustomData(ulong accountId, uint collectionId, string data) { }

	// RVA: 0x479FBC0 Offset: 0x479FBC0 VA: 0x479FBC0
	public string GetCollectionCustomData(ulong accountId = 0, uint collectionId = 0) { }

	// RVA: 0x479F4A8 Offset: 0x479F4A8 VA: 0x479F4A8
	public void SetCollectionCustomNickName(ulong accountId, string nickName, bool changeName = false) { }

	// RVA: 0x479FE68 Offset: 0x479FE68 VA: 0x479FE68
	public string GetCollectionCustomNickName(ulong accountId = 0) { }

	// RVA: 0x479FFA0 Offset: 0x479FFA0 VA: 0x479FFA0
	public string ConvertInfoToString(ItemCollectionCustomInfo info) { }

	// RVA: 0x47A0158 Offset: 0x47A0158 VA: 0x47A0158
	public ItemCollectionCustomInfo ConvertStringToInfo(string data) { }

	// RVA: 0x47A031C Offset: 0x47A031C VA: 0x47A031C
	public void ClearCollectionCustomData() { }

	// RVA: 0x47A0624 Offset: 0x47A0624 VA: 0x47A0624
	public void ClearAllRenderTexture() { }

	// RVA: 0x47A0BCC Offset: 0x47A0BCC VA: 0x47A0BCC
	public void ClearSharerRenderTexture() { }

	// RVA: 0x47A0DD0 Offset: 0x47A0DD0 VA: 0x47A0DD0
	public void SetRenderTexture(uint collectionId, RenderTexture texture, bool isForSharer = false) { }

	// RVA: 0x47A0ED4 Offset: 0x47A0ED4 VA: 0x47A0ED4
	public RenderTexture GetRenderTexture(uint collectionId, bool isForSharer = false) { }

	// RVA: 0x479FDBC Offset: 0x479FDBC VA: 0x479FDBC
	public void SetRenderTextureDirty(uint collectionId, bool isDirty) { }

	// RVA: 0x47A0FB0 Offset: 0x47A0FB0 VA: 0x47A0FB0
	public bool IsRenderTextureDirty(uint collectionId) { }

	// RVA: 0x47A0964 Offset: 0x47A0964 VA: 0x47A0964
	public void ClearRenderTexture(uint collectionId, bool isForSharer = false) { }

	// RVA: 0x479F0E4 Offset: 0x479F0E4 VA: 0x479F0E4
	public void GetAccountCollectionCustomItems() { }

	// RVA: 0x47A1070 Offset: 0x47A1070 VA: 0x47A1070
	public void RequestChangeCustomData(uint collectionId, int source, List<ItemCollectionCustomLog> customContent, ItemCollectionCustomInfo info, bool showTips = true) { }

	// RVA: 0x47A1430 Offset: 0x47A1430 VA: 0x47A1430
	public string GetLocalLootBoxCustomData(uint collectionId) { }

	// RVA: 0x47A1680 Offset: 0x47A1680 VA: 0x47A1680
	public void SaveLocalLootBoxCustomData(uint collectionId, string customData, List<ItemCollectionCustomLog> customContent) { }

	// RVA: 0x47A1A98 Offset: 0x47A1A98 VA: 0x47A1A98
	public void TryUploadLocalLootBoxCustomData(uint itemId, int source) { }

	// RVA: 0x47A1F40 Offset: 0x47A1F40 VA: 0x47A1F40
	private List<ItemCollectionCustomLog> BuildLootBoxCustomContentFromInfo(uint itemId, ItemCollectionCustomInfo info) { }

	// RVA: 0x47A2328 Offset: 0x47A2328 VA: 0x47A2328
	private bool IsLootBoxCustomInfoDefault(uint itemId, ItemCollectionCustomInfo info) { }

	// RVA: 0x47A2204 Offset: 0x47A2204 VA: 0x47A2204
	private string BuildSortIdListLogContent(uint[] sortIdOrder) { }

	// RVA: 0x47A18D8 Offset: 0x47A18D8 VA: 0x47A18D8
	private string ConvertCustomContentToString(List<ItemCollectionCustomLog> customContent) { }

	// RVA: 0x47A1CEC Offset: 0x47A1CEC VA: 0x47A1CEC
	private List<ItemCollectionCustomLog> GetLocalLootBoxCustomLog(uint collectionId) { }

	// RVA: 0x47A2434 Offset: 0x47A2434 VA: 0x47A2434
	private void ClearLocalLootBoxCustomData(uint collectionId) { }

	// RVA: 0x47A1C0C Offset: 0x47A1C0C VA: 0x47A1C0C
	private bool IsLootBoxItem(uint itemId) { }

	// RVA: 0x47A1548 Offset: 0x47A1548 VA: 0x47A1548
	private string GetLocalLootBoxCustomDataKey(uint collectionId) { }

	// RVA: 0x47A17A0 Offset: 0x47A17A0 VA: 0x47A17A0
	private string GetLocalLootBoxCustomLogKey(uint collectionId) { }

	// RVA: 0x47A2514 Offset: 0x47A2514 VA: 0x47A2514
	public Vector3 GetAvailablePosition() { }

	// RVA: 0x47A2590 Offset: 0x47A2590 VA: 0x47A2590
	public void RefreshJerseyNumberSelf(string name, int jerseyNumber, uint clothId, UIStatedAvatar avatar, ref bool isProcessCustomData, bool isForSharer = false) { }

	// RVA: 0x47A2980 Offset: 0x47A2980 VA: 0x47A2980 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47A29F8 Offset: 0x47A29F8 VA: 0x47A29F8
	public void OnInventoryNewItemsNtf(InventoryChangeMessage message) { }

	// RVA: 0x47A2C40 Offset: 0x47A2C40 VA: 0x47A2C40
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47A2E8C Offset: 0x47A2E8C VA: 0x47A2E8C
	private void <GetAccountCollectionCustomItems>b__49_0(HttpErrorCode err, object res) { }

	// RVA: 0x47A330C Offset: 0x47A330C VA: 0x47A330C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 25709
{

	// Fields
	public bool showTips; // 0x10
	public UIModelCollectionCustom <>4__this; // 0x18
	public uint collectionId; // 0x20
	public string customInfo; // 0x28

	// Methods

	// RVA: 0x47A1428 Offset: 0x47A1428 VA: 0x47A1428
	public void .ctor() { }

	// RVA: 0x47A3314 Offset: 0x47A3314 VA: 0x47A3314
	internal void <RequestChangeCustomData>b__0(HttpErrorCode err, object res) { }
}
