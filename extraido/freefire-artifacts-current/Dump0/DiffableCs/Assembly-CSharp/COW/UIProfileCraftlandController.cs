// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCraftlandController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23098
{

	// Fields
	private UIProfileCraftlandView m_View; // 0xB0
	private UIPopMenuSmallControler m_SortPopMenu; // 0xB8
	private UIPopMenuSmallControler m_ModelPopMenu; // 0xC0
	private Dictionary<int, string> m_SortKeys; // 0xC8
	private List<PopMenuData> m_FilterModeData; // 0xD0
	private List<PopMenuData> m_SortPopMenuData; // 0xD8
	private List<UIUGCProfileCraftlandMapController> m_CachedMapItemList; // 0xE0
	private string m_filterByGameMode; // 0xE8
	private UIProfileCraftlandController.ESortType m_SortType; // 0xF0
	private ulong m_AccountId; // 0xF8
	private WorkshopAuthorInfo m_WorkshopAuthorInfo; // 0x100
	private bool m_IsUserSelf; // 0x108
	private ulong m_UserAccountId; // 0x110
	private bool m_NeedRequestSlotInfo; // 0x118
	public const int MAX_DESC_LINE = 3;
	public const int CONTENT_HEIGHT = 462;
	public const int CONTENT_Y = 136;
	private UIModelProfile m_Model; // 0x120
	private UIModelUser m_ModelUser; // 0x128
	private UIModelSceneEdit m_ModelSceneEdit; // 0x130
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0x138
	private UIModelRole m_ModelRole; // 0x140
	private UIModelProfileCustom m_ModelProfileCustom; // 0x148
	private UIProfileCustomCollectionSocialMediaItemController m_SocialMediaItemCtrl; // 0x150
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0x158
	private List<string> m_PinModeMapShareCodeList; // 0x160
	private List<string> m_PinModeMapShareCodeBackupList; // 0x168
	private string m_CurrentBio; // 0x170
	private string m_PendingBioSubmit; // 0x178
	private uint PrivilegeRole; // 0x180
	private Color COLOR_ADD; // 0x184
	private Color COLOR_REDUCE; // 0x194

	// Methods

	// RVA: 0x3DFA3CC Offset: 0x3DFA3CC VA: 0x3DFA3CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3DFA478 Offset: 0x3DFA478 VA: 0x3DFA478 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3DFB06C Offset: 0x3DFB06C VA: 0x3DFB06C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3DFB25C Offset: 0x3DFB25C VA: 0x3DFB25C Slot: 39
	public override void Show() { }

	// RVA: 0x3DFB2C0 Offset: 0x3DFB2C0 VA: 0x3DFB2C0 Slot: 40
	public override void Hide() { }

	// RVA: 0x3DFB334 Offset: 0x3DFB334 VA: 0x3DFB334 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3DFB3A8 Offset: 0x3DFB3A8 VA: 0x3DFB3A8
	public void SetViewData(ulong accountId) { }

	// RVA: 0x3DFB650 Offset: 0x3DFB650 VA: 0x3DFB650
	private void RefreshLayout() { }

	// RVA: 0x3DFC2FC Offset: 0x3DFC2FC VA: 0x3DFC2FC
	private void OnShowCreatorLevelProfile() { }

	// RVA: 0x3DFC564 Offset: 0x3DFC564 VA: 0x3DFC564
	private void OnUnFollowBtnClick() { }

	// RVA: 0x3DFC5D4 Offset: 0x3DFC5D4 VA: 0x3DFC5D4
	private void OnFollowBtnClick() { }

	// RVA: 0x3DFC694 Offset: 0x3DFC694 VA: 0x3DFC694
	private void RefreshFollowButtons() { }

	// RVA: 0x3DFC800 Offset: 0x3DFC800 VA: 0x3DFC800
	private void OnVipIconBtnClick() { }

	// RVA: 0x3DFCA58 Offset: 0x3DFCA58 VA: 0x3DFCA58
	private void OnPrivilegeBtnClick() { }

	// RVA: 0x3DFCCB0 Offset: 0x3DFCCB0 VA: 0x3DFCCB0
	private void OnInputFieldBioSubmit() { }

	// RVA: 0x3DFCF30 Offset: 0x3DFCF30 VA: 0x3DFCF30
	private void OnBtnSettingClick() { }

	// RVA: 0x3DFD034 Offset: 0x3DFD034 VA: 0x3DFD034
	private void OnBtnSaveClick() { }

	// RVA: 0x3DFD3E0 Offset: 0x3DFD3E0 VA: 0x3DFD3E0
	private void OnBtnExitClick() { }

	// RVA: 0x3DFADEC Offset: 0x3DFADEC VA: 0x3DFADEC
	private void RefreshPinMode(bool isPinMode) { }

	// RVA: 0x3DFD508 Offset: 0x3DFD508 VA: 0x3DFD508
	private void OnAllowDisclosureBtnClick() { }

	// RVA: 0x3DFD628 Offset: 0x3DFD628 VA: 0x3DFD628
	private void OnAllowDisclosureHelpBtnClicked() { }

	// RVA: 0x3DFD854 Offset: 0x3DFD854 VA: 0x3DFD854
	private EWorkshop.AuthorTag GetAuthorTag() { }

	// RVA: 0x3DFB7E0 Offset: 0x3DFB7E0 VA: 0x3DFB7E0
	private void SetAuthorInfo(WorkshopAuthorInfo authorInfo) { }

	// RVA: 0x3DFD8F0 Offset: 0x3DFD8F0 VA: 0x3DFD8F0
	private void RefreshCreatorStats(WorkshopAuthorInfo authorInfo) { }

	// RVA: 0x3DFDE74 Offset: 0x3DFDE74 VA: 0x3DFDE74
	private WorkShopCreatorLevel GetDisplayWorkshopCreatorInfo(WorkshopAuthorInfo authorInfo) { }

	// RVA: 0x3DFEFB4 Offset: 0x3DFEFB4 VA: 0x3DFEFB4
	private void RefreshStatsIncrement(ulong authorId) { }

	// RVA: 0x3DFF3B0 Offset: 0x3DFF3B0 VA: 0x3DFF3B0
	private string FormatDelta(int delta, UISprite bgScprite) { }

	// RVA: 0x3DFDC48 Offset: 0x3DFDC48 VA: 0x3DFDC48
	private void RefreshKolContent() { }

	// RVA: 0x3DFE0EC Offset: 0x3DFE0EC VA: 0x3DFE0EC
	private void InitSortPopMenuData() { }

	// RVA: 0x3DFDFD8 Offset: 0x3DFDFD8 VA: 0x3DFDFD8
	private string GetModeName(SceneEditSlotInfo info) { }

	// RVA: 0x3DFF750 Offset: 0x3DFF750 VA: 0x3DFF750
	private void LogUGCNavigate(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x3DFF8AC Offset: 0x3DFF8AC VA: 0x3DFF8AC
	public void SetCraftlandData(List<UISceneEditRecommendationItemInfo> data) { }

	// RVA: 0x3DFFD6C Offset: 0x3DFFD6C VA: 0x3DFFD6C
	private void OnToggleChangeCallback() { }

	// RVA: 0x3DFFFE8 Offset: 0x3DFFFE8 VA: 0x3DFFFE8
	private void SetSortPopMenuData() { }

	// RVA: 0x3E0006C Offset: 0x3E0006C VA: 0x3E0006C
	private void SetPopMenuData() { }

	// RVA: 0x3E000F0 Offset: 0x3E000F0 VA: 0x3E000F0
	private void OnSortFilterByType(object type) { }

	// RVA: 0x3E001C0 Offset: 0x3E001C0 VA: 0x3E001C0
	private void OnFilterByGameMode(object mode) { }

	// RVA: 0x3DFD0C0 Offset: 0x3DFD0C0 VA: 0x3DFD0C0
	private void RefreshView(string filter, UIProfileCraftlandController.ESortType sortType) { }

	// RVA: 0x3E002A4 Offset: 0x3E002A4 VA: 0x3E002A4
	private int OnSortByUpdateTime(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }

	// RVA: 0x3E00568 Offset: 0x3E00568 VA: 0x3E00568
	private int OnSortByPlayCount(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }

	// RVA: 0x3E003EC Offset: 0x3E003EC VA: 0x3E003EC
	private int CompareByPinOrder(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }

	// RVA: 0x3DFE6E0 Offset: 0x3DFE6E0 VA: 0x3DFE6E0
	private void RefreshSocialMedia() { }

	// RVA: 0x3E006D4 Offset: 0x3E006D4 VA: 0x3E006D4
	private void CreateSocialMediaItem(ProfileCustomSocialMediaData data) { }

	// RVA: 0x3E00A20 Offset: 0x3E00A20 VA: 0x3E00A20
	private void OnSocialMediaBtnClick() { }

	// RVA: 0x3E00C84 Offset: 0x3E00C84 VA: 0x3E00C84
	private void SetDisplaySocialMediaType(GalleryShow.SocialMediaType type) { }

	// RVA: 0x3E00CF8 Offset: 0x3E00CF8 VA: 0x3E00CF8
	private void OnEmptyButtonClick() { }

	// RVA: 0x3E00DF0 Offset: 0x3E00DF0 VA: 0x3E00DF0
	public void RefreshUserName() { }

	// RVA: 0x3E00EDC Offset: 0x3E00EDC VA: 0x3E00EDC
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3E010B0 Offset: 0x3E010B0 VA: 0x3E010B0
	private void OnWorkshopPersonalInfoUpdate() { }

	// RVA: 0x3E01168 Offset: 0x3E01168 VA: 0x3E01168 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E015F4 Offset: 0x3E015F4 VA: 0x3E015F4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E016E4 Offset: 0x3E016E4 VA: 0x3E016E4
	public void .ctor() { }

	// RVA: 0x3E01968 Offset: 0x3E01968 VA: 0x3E01968
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E01970 Offset: 0x3E01970 VA: 0x3E01970
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3E01978 Offset: 0x3E01978 VA: 0x3E01978
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3E01980 Offset: 0x3E01980 VA: 0x3E01980
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3E01988 Offset: 0x3E01988 VA: 0x3E01988
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESortType // TypeDefIndex: 23096
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCraftlandController.ESortType ByUpdate = 0;
	public const UIProfileCraftlandController.ESortType ByPlayCount = 1;
	public const UIProfileCraftlandController.ESortType End = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 23097
{

	// Fields
	public UGCCreatorLabelConfig authorLabelConfig; // 0x10

	// Methods

	// RVA: 0x3DFF748 Offset: 0x3DFF748 VA: 0x3DFF748
	public void .ctor() { }

	// RVA: 0x3E01990 Offset: 0x3E01990 VA: 0x3E01990
	internal void <RefreshKolContent>b__0() { }
}
