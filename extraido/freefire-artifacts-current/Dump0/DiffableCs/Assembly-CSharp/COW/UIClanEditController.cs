// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanEditController : UINavigationController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 20063
{

	// Fields
	private UIClanEditView m_View; // 0x128
	private EClan.EntryType m_CurApprovalType; // 0x130
	private UIClanEditController.FuntionType m_FunctionType; // 0x134
	private UIModelClan m_ModelClan; // 0x138
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x140
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x148
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x150
	private PopMenuData m_DefaultMenuData; // 0x158
	protected List<PopMenuData> m_DataList; // 0x160
	private UIPopMenuSmallControler m_SelectLevelPopMenuSmallCtrl; // 0x168
	private UIPopMenuSmallControler m_SelectBRRankPopMenuSmallCtrl; // 0x170
	private UIPopMenuSmallControler m_SelectCSRankPopMenuSmallCtrl; // 0x178
	private uint m_AreaID; // 0x180
	private uint m_LimitLevel; // 0x184
	private int m_LimitRank; // 0x188
	private int m_LimitCSRank; // 0x18C
	private bool m_UseCustomBadge; // 0x190
	private uint m_BadgeId; // 0x194
	private string m_BadgetCDN; // 0x198
	private uint m_FrameId; // 0x1A0
	private ulong m_RequestAccountId; // 0x1A8
	private List<uint> m_TagIdList; // 0x1B0
	private UIClanEditController.TokenType m_CurrentTokenType; // 0x1B8
	private const int CREATE_CLAN_NAME_LOWER_LIMIT = 3;
	private const int SLOGAN_MAX_LENGTH = 20;
	private const int ANNOUNCEMENT_MAX_LENGTH = 80;
	private const int POPMENUWIDTH = 263;
	private const string m_DefaultText = "TXT_SETTING_AIDER_ALLON";
	private const string GUIDE_SHOW_KEY = "ClanEditGuide";
	private const string CLAN_EDIT_REGION_KEY = "CLAN_EDIT_REGION_KEY_{0}";
	private const string CLAN_EIDT_BADGE_KEY = "CLAN_EIDT_BADGE_KEY_{0}";
	private const string CLAN_EDIT_TAG_KEY = "CLAN_EDIT_TAG_KEY_{0}";
	private List<UIClanTagItemController> m_TagCtrlList; // 0x1C0
	private UICountDownController m_CDController; // 0x1C8
	private UIBaseProfileInfoController m_ProfileInfoController; // 0x1D0
	private UITipsNormalController m_RegionTipsCtrl; // 0x1D8
	private UITipsNormalController m_BadgeTipsCtrl; // 0x1E0
	private UITipsNormalController m_TagTipsCtrl; // 0x1E8
	private UIClanEditTopBarGloryController m_GloryCtrl; // 0x1F0

	// Methods

	// RVA: 0x2EDD620 Offset: 0x2EDD620 VA: 0x2EDD620
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EDD6CC Offset: 0x2EDD6CC VA: 0x2EDD6CC Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EDD75C Offset: 0x2EDD75C VA: 0x2EDD75C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EDE144 Offset: 0x2EDE144 VA: 0x2EDE144 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EDEC30 Offset: 0x2EDEC30 VA: 0x2EDEC30 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2EDEF24 Offset: 0x2EDEF24 VA: 0x2EDEF24 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EDF0AC Offset: 0x2EDF0AC VA: 0x2EDF0AC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2EDF4B8 Offset: 0x2EDF4B8 VA: 0x2EDF4B8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2EDE438 Offset: 0x2EDE438 VA: 0x2EDE438
	private void InitEvent() { }

	// RVA: 0x2EDF6D4 Offset: 0x2EDF6D4 VA: 0x2EDF6D4
	public void SetFunctionType(UIClanEditController.FuntionType type) { }

	// RVA: 0x2EDFF34 Offset: 0x2EDFF34 VA: 0x2EDFF34
	private void InitView() { }

	// RVA: 0x2EDD828 Offset: 0x2EDD828 VA: 0x2EDD828
	private void UpdateView() { }

	// RVA: 0x2EE1FE4 Offset: 0x2EE1FE4 VA: 0x2EE1FE4
	private void UpdateClanIcon() { }

	// RVA: 0x2EE1754 Offset: 0x2EE1754 VA: 0x2EE1754
	private void UpdateLeaderInfo(ulong accountId) { }

	// RVA: 0x2EE22BC Offset: 0x2EE22BC VA: 0x2EE22BC
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x2EE0D24 Offset: 0x2EE0D24 VA: 0x2EE0D24
	public void UpdateRank(int rank) { }

	// RVA: 0x2EE0EB4 Offset: 0x2EE0EB4 VA: 0x2EE0EB4
	public void UpdateCSRank(int rank) { }

	// RVA: 0x2EE08EC Offset: 0x2EE08EC VA: 0x2EE08EC
	private void UpdateApprovalView(bool isApprove) { }

	// RVA: 0x2EE0AAC Offset: 0x2EE0AAC VA: 0x2EE0AAC
	private void RefreshPriceBtnState(uint coinCost, uint gemCost) { }

	// RVA: 0x2EDFD6C Offset: 0x2EDFD6C VA: 0x2EDFD6C
	private void RefreshGlory() { }

	// RVA: 0x2EE2664 Offset: 0x2EE2664 VA: 0x2EE2664
	private void RefreshTitleRedPoint() { }

	// RVA: 0x2EE2908 Offset: 0x2EE2908 VA: 0x2EE2908
	private void GenerateLevelMenuData() { }

	// RVA: 0x2EE2DA8 Offset: 0x2EE2DA8 VA: 0x2EE2DA8
	private void OnLevelSelected(object obj) { }

	// RVA: 0x2EE2E70 Offset: 0x2EE2E70 VA: 0x2EE2E70
	private void GenerateBRRankMenuData() { }

	// RVA: 0x2EE32E8 Offset: 0x2EE32E8 VA: 0x2EE32E8
	private void OnBRRankSelected(object obj) { }

	// RVA: 0x2EE33B0 Offset: 0x2EE33B0 VA: 0x2EE33B0
	private void GenerateCSRankMenuData() { }

	// RVA: 0x2EE3828 Offset: 0x2EE3828 VA: 0x2EE3828
	private void OnCSRankSelected(object obj) { }

	// RVA: 0x2EE38F0 Offset: 0x2EE38F0 VA: 0x2EE38F0
	private void OnEditNameClick() { }

	// RVA: 0x2EE3A30 Offset: 0x2EE3A30 VA: 0x2EE3A30
	private void OnAutoToggleClick() { }

	// RVA: 0x2EE3A94 Offset: 0x2EE3A94 VA: 0x2EE3A94
	private void OnApproveToggleClick() { }

	// RVA: 0x2EE3AF8 Offset: 0x2EE3AF8 VA: 0x2EE3AF8
	private void OnCoinBtnClick() { }

	// RVA: 0x2EE3E1C Offset: 0x2EE3E1C VA: 0x2EE3E1C
	private void OnGemBtnClick() { }

	// RVA: 0x2EE3C00 Offset: 0x2EE3C00 VA: 0x2EE3C00
	private void OnBtnConfirmClick() { }

	// RVA: 0x2EE3F24 Offset: 0x2EE3F24 VA: 0x2EE3F24
	private bool CheckClanInfoValid() { }

	// RVA: 0x2EDF130 Offset: 0x2EDF130 VA: 0x2EDF130
	private void OnSettingSave() { }

	// RVA: 0x2EE4238 Offset: 0x2EE4238 VA: 0x2EE4238
	private bool HasTagsChanged(List<uint> tags) { }

	// RVA: 0x2EE4398 Offset: 0x2EE4398 VA: 0x2EE4398
	private void OnClickClanWarHistoryBtn() { }

	// RVA: 0x2EE45C4 Offset: 0x2EE45C4 VA: 0x2EE45C4
	private void OnClanLogoEdit() { }

	// RVA: 0x2EE4A94 Offset: 0x2EE4A94 VA: 0x2EE4A94
	private void ResetBadgeId(uint id, int value1) { }

	// RVA: 0x2EE4DF8 Offset: 0x2EE4DF8 VA: 0x2EE4DF8
	private void OnClanRegionEdit() { }

	// RVA: 0x2EE1E84 Offset: 0x2EE1E84 VA: 0x2EE1E84
	private void SelectRegion(uint id) { }

	// RVA: 0x2EE0C48 Offset: 0x2EE0C48 VA: 0x2EE0C48
	private void SetDefaultAreaId() { }

	// RVA: 0x2EDEA64 Offset: 0x2EDEA64 VA: 0x2EDEA64
	private void InitTags() { }

	// RVA: 0x2EE53D8 Offset: 0x2EE53D8 VA: 0x2EE53D8
	private void OnClanTagEditBtnClick() { }

	// RVA: 0x2EE1038 Offset: 0x2EE1038 VA: 0x2EE1038
	public void RefreshTags(UiClanTagSlectConfirmContext ctx) { }

	// RVA: 0x2EE5898 Offset: 0x2EE5898 VA: 0x2EE5898
	private void OnClanPromotionBtnClick() { }

	// RVA: 0x2EE190C Offset: 0x2EE190C VA: 0x2EE190C
	private void RefreshPromotion() { }

	// RVA: 0x2EE0618 Offset: 0x2EE0618 VA: 0x2EE0618
	private void PrepareTopBarTokens() { }

	// RVA: 0x2EE5DD4 Offset: 0x2EE5DD4 VA: 0x2EE5DD4 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2EE5FBC Offset: 0x2EE5FBC VA: 0x2EE5FBC Slot: 79
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2EE1F74 Offset: 0x2EE1F74 VA: 0x2EE1F74
	private void UpdateRedDot() { }

	// RVA: 0x2EE519C Offset: 0x2EE519C VA: 0x2EE519C
	private void UpdateRegionRedDot() { }

	// RVA: 0x2EE4914 Offset: 0x2EE4914 VA: 0x2EE4914
	private void UpdateBadgeRedDot() { }

	// RVA: 0x2EE56B4 Offset: 0x2EE56B4 VA: 0x2EE56B4
	private void UpdateTagRedDot() { }

	// RVA: 0x2EE6294 Offset: 0x2EE6294 VA: 0x2EE6294
	public void .ctor() { }

	// RVA: 0x2EE63FC Offset: 0x2EE63FC VA: 0x2EE63FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EE6404 Offset: 0x2EE6404 VA: 0x2EE6404
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2EE640C Offset: 0x2EE640C VA: 0x2EE640C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EE6414 Offset: 0x2EE6414 VA: 0x2EE6414
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2EE641C Offset: 0x2EE641C VA: 0x2EE641C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2EE6424 Offset: 0x2EE6424 VA: 0x2EE6424
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FuntionType // TypeDefIndex: 20059
{

	// Fields
	public int value__; // 0x0
	public const UIClanEditController.FuntionType Create = 0;
	public const UIClanEditController.FuntionType Edit = 1;
	public const UIClanEditController.FuntionType Inspect = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TokenType // TypeDefIndex: 20060
{

	// Fields
	public int value__; // 0x0
	public const UIClanEditController.TokenType Gold = 1;
	public const UIClanEditController.TokenType Diamond = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20061
{

	// Fields
	public static readonly UIClanEditController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__88_0; // 0x8
	public static EventDelegate.Callback <>9__88_1; // 0x10

	// Methods

	// RVA: 0x2EE642C Offset: 0x2EE642C VA: 0x2EE642C
	private static void .cctor() { }

	// RVA: 0x2EE6490 Offset: 0x2EE6490 VA: 0x2EE6490
	public void .ctor() { }

	// RVA: 0x2EE6498 Offset: 0x2EE6498 VA: 0x2EE6498
	internal void <PrepareTopBarTokens>b__88_0() { }

	// RVA: 0x2EE64FC Offset: 0x2EE64FC VA: 0x2EE64FC
	internal void <PrepareTopBarTokens>b__88_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 20062
{

	// Fields
	public UIClanEditController <>4__this; // 0x10
	public AccountInfoBasic info; // 0x18
	public EventLogger.BriefBoxClickData clickData; // 0x20

	// Methods

	// RVA: 0x2EE6560 Offset: 0x2EE6560 VA: 0x2EE6560
	public void .ctor() { }

	// RVA: 0x2EE6568 Offset: 0x2EE6568 VA: 0x2EE6568
	internal void <OnRequestAccountInfoFinish>b__0() { }
}
