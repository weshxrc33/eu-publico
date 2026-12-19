// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreview2DItemController : UIBaseController // TypeDefIndex: 24189
{

	// Fields
	private UIFrontEndPreview2DItemView m_View; // 0xB0
	public bool left; // 0xB8
	private UIFrontEndSpecialItemCdnPreviewController m_SpecialCdnPreviewCtrl; // 0xC0
	private UIModelStoreBox m_ModelStoreBox; // 0xC8
	private UIModelCollection m_ModelCollection; // 0xD0
	private CSSharedItemData m_Data; // 0xD8
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xE0
	private UILoadingPlayerInfoController m_BattleCardCtrl; // 0xE8
	private UILoadingCardController m_LoadingCardCtrl; // 0xF0
	private UIInGameBattleBoardController m_MVPInfoBoardCtrl; // 0xF8
	private ResourceID m_MVPInfoBoardResID; // 0x100
	private UIBaseProfileInfoController m_BaseProfileInfoCtrl; // 0x108
	private UIMallBannerItemController m_MallBannerItemCtrl; // 0x110
	private TextureIconCDNResource m_PhotoFrameCDNRes; // 0x118

	// Methods

	// RVA: 0x42E983C Offset: 0x42E983C VA: 0x42E983C
	public static ResourceID GetResourceID() { }

	// RVA: 0x42E98E8 Offset: 0x42E98E8 VA: 0x42E98E8
	public void SetAnchorInspector(UIWidget item, GameObject go, int left, int right, int bottom, int top, float leftOri = 0, float rightOri = 1, float bottomOri = 0, float topOri = 1) { }

	// RVA: 0x42E9B88 Offset: 0x42E9B88 VA: 0x42E9B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42EA038 Offset: 0x42EA038 VA: 0x42EA038 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x42E9FC0 Offset: 0x42E9FC0 VA: 0x42E9FC0
	private void HideMVPInfoBoardPreview() { }

	// RVA: 0x42EA0AC Offset: 0x42EA0AC VA: 0x42EA0AC
	private void ReleaseMVPInfoBoardPreview() { }

	// RVA: 0x42EA2E8 Offset: 0x42EA2E8 VA: 0x42EA2E8
	private void ShowMVPInfoBoardPreview(CSSharedItemData info) { }

	// RVA: 0x42EA800 Offset: 0x42EA800 VA: 0x42EA800
	public void SetLeftAnchor(int biasLeft = 0, int biasRight = 0, int biasTop = 0, int biasBottom = 0) { }

	// RVA: 0x42EA8E4 Offset: 0x42EA8E4 VA: 0x42EA8E4
	public void SetRightAnchor() { }

	// RVA: 0x42EA944 Offset: 0x42EA944 VA: 0x42EA944
	public void SetCommonDepth(int depth) { }

	// RVA: 0x42EA9B8 Offset: 0x42EA9B8 VA: 0x42EA9B8
	public void SetFrontEndPreviewComponent(FrontEndPreviewComponent component) { }

	// RVA: 0x42EAA20 Offset: 0x42EAA20 VA: 0x42EAA20
	private bool IsPhotoFramePreviewSupported() { }

	// RVA: 0x42EAA98 Offset: 0x42EAA98 VA: 0x42EAA98
	public void SetUIdata(CSSharedItemData info) { }

	// RVA: 0x42EBC90 Offset: 0x42EBC90 VA: 0x42EBC90
	private bool TryShowRankCallsignPreview(CSSharedItemData info) { }

	// RVA: 0x42ED1D4 Offset: 0x42ED1D4 VA: 0x42ED1D4
	private bool IsUpgradableCallsignRewardPreview() { }

	// RVA: 0x42ED254 Offset: 0x42ED254 VA: 0x42ED254
	public void RefreshRankCallsignBanner(uint bannerItemId) { }

	// RVA: 0x42ED4D0 Offset: 0x42ED4D0 VA: 0x42ED4D0
	public void RefreshRankCallsignSet(uint headPicItemId) { }

	// RVA: 0x42ED794 Offset: 0x42ED794 VA: 0x42ED794
	private static HeadPicData ResolveRankCallsignHeadPicData(uint headPicItemId) { }

	// RVA: 0x42ED940 Offset: 0x42ED940 VA: 0x42ED940
	public void SetCSPeakBundleUIData(List<uint> itemList, CSSharedItemData bundle) { }

	// RVA: 0x42EDE50 Offset: 0x42EDE50 VA: 0x42EDE50
	public void ChangeBattleCardUIState() { }

	// RVA: 0x42EDF28 Offset: 0x42EDF28 VA: 0x42EDF28
	public bool GetBattleCardUIState() { }

	// RVA: 0x42EE000 Offset: 0x42EE000 VA: 0x42EE000
	public void SetSpecialCdnWidgetSize(Vector2 size) { }

	// RVA: 0x42EE0B8 Offset: 0x42EE0B8 VA: 0x42EE0B8
	public void SetSpecialCdnItemData(BaseItemInfo data, bool needSetDepth = true) { }

	// RVA: 0x42EE3BC Offset: 0x42EE3BC VA: 0x42EE3BC
	public void SetSpecialUIdata(BaseItemInfo data) { }

	// RVA: 0x42EE48C Offset: 0x42EE48C VA: 0x42EE48C
	private void SetSPSpriteWithInfo(BaseItemInfo itemInfo, UISprite iconSprite, bool isBigIcon = false) { }

	// RVA: 0x42EE800 Offset: 0x42EE800 VA: 0x42EE800
	public void SetUIItemViewIconPos(Vector3 tr) { }

	// RVA: 0x42EE8A4 Offset: 0x42EE8A4 VA: 0x42EE8A4
	public void SetUIBannerViewPos(Vector3 tr) { }

	// RVA: 0x42EE948 Offset: 0x42EE948 VA: 0x42EE948
	public void SetUIHeadPicViewPos(Vector3 tr) { }

	// RVA: 0x42EE9EC Offset: 0x42EE9EC VA: 0x42EE9EC
	public void SetSpecialItemCdnViewPos(Vector3 pos) { }

	// RVA: 0x42EEA9C Offset: 0x42EEA9C VA: 0x42EEA9C
	public void SetQuickMessageViewPos(Vector3 pos) { }

	// RVA: 0x42EEB4C Offset: 0x42EEB4C VA: 0x42EEB4C
	public void SetBattleCardViewPos(Vector3 pos) { }

	// RVA: 0x42EC82C Offset: 0x42EC82C VA: 0x42EC82C
	private void SetSpriteWithInfo(CSSharedItemData itemInfo, UISprite iconSprite, bool isBigIcon = false) { }

	// RVA: 0x42EEC0C Offset: 0x42EEC0C VA: 0x42EEC0C
	private void OnGetDetailBtnClick() { }

	// RVA: 0x42EC464 Offset: 0x42EC464 VA: 0x42EC464
	private void SetPhotoFrame(CSSharedItemData info) { }

	// RVA: 0x42EEDDC Offset: 0x42EEDDC VA: 0x42EEDDC
	private void SetPhotoFrameByResourceID(UINetworkTextureExt textureExt, ResourceID res) { }

	// RVA: 0x42EF1F8 Offset: 0x42EF1F8 VA: 0x42EF1F8
	private void SetPhotoFrameByUrl(UINetworkTextureExt textureExt, string cdnUrl) { }

	// RVA: 0x42EA204 Offset: 0x42EA204 VA: 0x42EA204
	private void UnRegisterCDNUrl() { }

	// RVA: 0x42EBF44 Offset: 0x42EBF44 VA: 0x42EBF44
	private Color[] ParseColorSet(string colorStr) { }

	// RVA: 0x42EC1F8 Offset: 0x42EC1F8 VA: 0x42EC1F8
	private Color ParseColor(string colorStr) { }

	// RVA: 0x42EC0E8 Offset: 0x42EC0E8 VA: 0x42EC0E8
	private string GetCDNLink(int itemIdsCount, string item_cdn_link, string bundle_cdn_link) { }

	// RVA: 0x42EC358 Offset: 0x42EC358 VA: 0x42EC358
	private string GetDefaultCDNLink(bool isSingleItem) { }

	// RVA: 0x42EBE78 Offset: 0x42EBE78 VA: 0x42EBE78
	private Vector3 GetQuickMessagePreviewScale() { }

	// RVA: 0x42EF3CC Offset: 0x42EF3CC VA: 0x42EF3CC
	public void .ctor() { }

	// RVA: 0x42EF4A8 Offset: 0x42EF4A8 VA: 0x42EF4A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42EF4B0 Offset: 0x42EF4B0 VA: 0x42EF4B0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 24186
{

	// Fields
	public UISprite iconSprite; // 0x10
	public UIFrontEndPreview2DItemController <>4__this; // 0x18
	public ResourceID resid2; // 0x20
	public bool isGemOrCoin; // 0x24
	public CSSharedItemData itemInfo; // 0x28

	// Methods

	// RVA: 0x42EEBFC Offset: 0x42EEBFC VA: 0x42EEBFC
	public void .ctor() { }

	// RVA: 0x42EF4B8 Offset: 0x42EF4B8 VA: 0x42EF4B8
	internal void <SetSpriteWithInfo>b__0(bool downloadSuccess) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_1 // TypeDefIndex: 24187
{

	// Fields
	public string name; // 0x10
	public UIAtlas itemAtlas; // 0x18
	public UIFrontEndPreview2DItemController.<>c__DisplayClass45_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x42EEC04 Offset: 0x42EEC04 VA: 0x42EEC04
	public void .ctor() { }

	// RVA: 0x42EF634 Offset: 0x42EF634 VA: 0x42EF634
	internal void <SetSpriteWithInfo>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 24188
{

	// Fields
	public UITexture targetTexture; // 0x10
	public UIFrontEndPreview2DItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x42EF3C4 Offset: 0x42EF3C4 VA: 0x42EF3C4
	public void .ctor() { }

	// RVA: 0x42EF8D0 Offset: 0x42EF8D0 VA: 0x42EF8D0
	internal void <SetPhotoFrameByResourceID>b__0(bool result) { }
}
