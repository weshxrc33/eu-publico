// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudResourceShopItemDetailController : UIPopupWindowController // TypeDefIndex: 21923
{

	// Fields
	private UIHudResourceShopItemDetailView m_View; // 0xF0
	private SceneEditResourceShopManager m_Manager; // 0xF8
	private UGCResourceShopMetaData m_MetaData; // 0x100
	private List<UIWorkshopModeTagController> m_Tags; // 0x108
	private EUGCResourceShopTab m_MainTab; // 0x110
	private string m_SearchValue; // 0x118
	private int m_MainCategory; // 0x120
	private int m_SubCategory; // 0x124
	private int m_Index; // 0x128
	private bool m_IsAISearch; // 0x12C
	private int m_RecommendTypeId; // 0x130
	private int m_RecommendEventId; // 0x134
	private int m_TextureOriWidth; // 0x138
	private int m_TextureOriHeight; // 0x13C

	// Methods

	// RVA: 0x385EF44 Offset: 0x385EF44 VA: 0x385EF44
	public static ResourceID GetResourceID() { }

	// RVA: 0x385EFF0 Offset: 0x385EFF0 VA: 0x385EFF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x385F658 Offset: 0x385F658 VA: 0x385F658
	private void UpdateDetail(ulong resourceId) { }

	// RVA: 0x385FE08 Offset: 0x385FE08 VA: 0x385FE08
	private void OnLikeChanged(ulong resourceId) { }

	// RVA: 0x385FF34 Offset: 0x385FF34 VA: 0x385FF34
	public void SetData(UGCResourceShopMetaData metaData, EUGCResourceShopTab mainTab, string searchValue = "", int mainCategory = 0, int subCategory = 0, int index = 0, bool bAISearch = false, int recommendTypeId = 0, int recommendEventId = 0) { }

	// RVA: 0x38610F4 Offset: 0x38610F4 VA: 0x38610F4
	private void TryLogPurchase() { }

	// RVA: 0x385FA84 Offset: 0x385FA84 VA: 0x385FA84
	private void UpdateReviewResult() { }

	// RVA: 0x385FCEC Offset: 0x385FCEC VA: 0x385FCEC
	private void UpdateLike() { }

	// RVA: 0x3860A34 Offset: 0x3860A34 VA: 0x3860A34
	private void UpdateTags() { }

	// RVA: 0x38606F8 Offset: 0x38606F8 VA: 0x38606F8
	private void UpdateAuthorInfo() { }

	// RVA: 0x385F6F0 Offset: 0x385F6F0 VA: 0x385F6F0
	private void UpdateState() { }

	// RVA: 0x3861260 Offset: 0x3861260 VA: 0x3861260
	private void OnBtnRemoveClick() { }

	// RVA: 0x3861530 Offset: 0x3861530 VA: 0x3861530
	private void OnBtnUseClick() { }

	// RVA: 0x3861620 Offset: 0x3861620 VA: 0x3861620
	private void OnBtnAddClick() { }

	// RVA: 0x38616AC Offset: 0x38616AC VA: 0x38616AC
	private void OnBtnDownloadClick() { }

	// RVA: 0x3861860 Offset: 0x3861860 VA: 0x3861860
	private void OnBtnTakeDownClick() { }

	// RVA: 0x3861B08 Offset: 0x3861B08 VA: 0x3861B08
	private void OnBtnCodeClick() { }

	// RVA: 0x3861CDC Offset: 0x3861CDC VA: 0x3861CDC
	private void OnBtnReportClick() { }

	// RVA: 0x3861E44 Offset: 0x3861E44 VA: 0x3861E44
	private void OnBtnLikeClick() { }

	// RVA: 0x38620F0 Offset: 0x38620F0 VA: 0x38620F0
	private void OnBtnCloseClick() { }

	// RVA: 0x3862154 Offset: 0x3862154 VA: 0x3862154
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x386215C Offset: 0x386215C VA: 0x386215C
	private void <OnBtnRemoveClick>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x38621A8 Offset: 0x38621A8 VA: 0x38621A8
	private void <OnBtnTakeDownClick>b__29_0() { }

	// RVA: 0x38621D8 Offset: 0x38621D8 VA: 0x38621D8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 21922
{

	// Fields
	public UIHudResourceShopItemDetailController <>4__this; // 0x10
	public Dictionary<ulong, ShopAuthorInfo> dic; // 0x18
	public ulong accountId; // 0x20
	public ShopAuthorInfo info; // 0x28

	// Methods

	// RVA: 0x3861258 Offset: 0x3861258 VA: 0x3861258
	public void .ctor() { }

	// RVA: 0x38621E0 Offset: 0x38621E0 VA: 0x38621E0
	internal void <UpdateAuthorInfo>b__0() { }
}
