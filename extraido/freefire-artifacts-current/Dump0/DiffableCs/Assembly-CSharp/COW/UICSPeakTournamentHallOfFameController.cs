// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentHallOfFameController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17246
{

	// Fields
	private UICSPeakTournamentHallOfFameView m_View; // 0x128
	private UILadderLeaderBoardItemController m_SelfRankUI; // 0x130
	private bool m_LeaderBoardExpand; // 0x138
	private List<ulong> m_CurrentTop3AccountIds; // 0x140
	private List<LeaderBoardInfo> m_LeaderBoardDatas; // 0x148
	private bool m_HasRefreshExpandLeaderBoard; // 0x150
	private const float SCROLL_BUTTON_OFFSET_Y = 40;
	private GameObject m_GlaiveObj; // 0x158
	private UIMaleAvatar m_FirstPlaceAvatar; // 0x160
	private UIMaleAvatar m_SecondPlaceAvatar; // 0x168
	private UIMaleAvatar m_ThirdPlaceAvatar; // 0x170
	private UIBaseProfileInfoController m_FirstProfileInfoController; // 0x178
	private UIBaseProfileInfoController m_SecondProfileInfoController; // 0x180
	private UIBaseProfileInfoController m_ThirdProfileInfoController; // 0x188
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x190
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x198
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x1A0
	public LeaderBoardInfo m_SelectedInfo; // 0x1A8
	private uint m_CurrentTabSeasonID; // 0x1B0
	private uint m_LastSeasonID; // 0x1B4
	private AutoPopup m_AutoPopup; // 0x1B8
	private UICSPeakTournamentHallOfFameTabController m_TabCtrl; // 0x1C0
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x1C8
	public int LastSelectIndex; // 0x1D0
	private GameObject m_GoMixCamera; // 0x1D8

	// Methods

	// RVA: 0x21665F4 Offset: 0x21665F4 VA: 0x21665F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x21666A8 Offset: 0x21666A8 VA: 0x21666A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2167294 Offset: 0x2167294 VA: 0x2167294 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2167454 Offset: 0x2167454 VA: 0x2167454 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2167794 Offset: 0x2167794 VA: 0x2167794 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21677F8 Offset: 0x21677F8 VA: 0x21677F8
	private void SetPreviewVisible(int place, bool visible) { }

	// RVA: 0x2167A6C Offset: 0x2167A6C VA: 0x2167A6C
	private void InitCamera() { }

	// RVA: 0x2167EF8 Offset: 0x2167EF8 VA: 0x2167EF8
	private void SetCameraFovAccordingToResolution(Camera camera) { }

	// RVA: 0x2168030 Offset: 0x2168030 VA: 0x2168030
	private void InitKingsglaive() { }

	// RVA: 0x216829C Offset: 0x216829C VA: 0x216829C
	private void TryShowPreviewAvatar() { }

	// RVA: 0x2168564 Offset: 0x2168564 VA: 0x2168564
	public void ShowLoading(int place, bool show) { }

	// RVA: 0x2168754 Offset: 0x2168754 VA: 0x2168754
	private bool ShowAvatar(int place, ulong accountID) { }

	// RVA: 0x2169B94 Offset: 0x2169B94 VA: 0x2169B94
	private void OnFirstCheckBtnClick() { }

	// RVA: 0x2169D1C Offset: 0x2169D1C VA: 0x2169D1C
	private void OnSecondCheckBtnClick() { }

	// RVA: 0x2169EA4 Offset: 0x2169EA4 VA: 0x2169EA4
	private void OnThirdCheckBtnClick() { }

	// RVA: 0x216A02C Offset: 0x216A02C VA: 0x216A02C
	private void ApplyFresnelMaterial(UMAData umaData) { }

	// RVA: 0x216A3B0 Offset: 0x216A3B0 VA: 0x216A3B0
	public void SetSelectInfo(LeaderBoardInfo info) { }

	// RVA: 0x216A420 Offset: 0x216A420 VA: 0x216A420
	public void Update() { }

	// RVA: 0x216A7E0 Offset: 0x216A7E0 VA: 0x216A7E0
	private void OnScrollBtnClick() { }

	// RVA: 0x216A8BC Offset: 0x216A8BC VA: 0x216A8BC
	public void ScrollToIndex(int index) { }

	// RVA: 0x216A9C8 Offset: 0x216A9C8 VA: 0x216A9C8
	public bool IsSelfRankUIInCurrentPage(int index) { }

	// RVA: 0x216A708 Offset: 0x216A708 VA: 0x216A708
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x216AD94 Offset: 0x216AD94 VA: 0x216AD94
	public int GetEasylistMaxCount() { }

	// RVA: 0x216AE2C Offset: 0x216AE2C VA: 0x216AE2C
	public bool IsLeaderBoardExpand() { }

	// RVA: 0x216AE8C Offset: 0x216AE8C VA: 0x216AE8C
	private void OnExpandLeaderBoardBtnClick() { }

	// RVA: 0x216B160 Offset: 0x216B160 VA: 0x216B160
	private void OnCloseLeaderBoardBtnClick() { }

	// RVA: 0x216B270 Offset: 0x216B270 VA: 0x216B270
	private void RefreshSelfRankUI() { }

	// RVA: 0x216B470 Offset: 0x216B470 VA: 0x216B470
	private void RefreshLeaderBoard() { }

	// RVA: 0x216BFF8 Offset: 0x216BFF8 VA: 0x216BFF8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x216C368 Offset: 0x216C368 VA: 0x216C368 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x216C53C Offset: 0x216C53C VA: 0x216C53C
	private void OnShareBtnClick() { }

	// RVA: 0x216C708 Offset: 0x216C708 VA: 0x216C708
	private void OnCloseBtnClick() { }

	// RVA: 0x216C7C8 Offset: 0x216C7C8 VA: 0x216C7C8
	private void OnTipsBtnClick() { }

	// RVA: 0x2166EBC Offset: 0x2166EBC VA: 0x2166EBC
	private void CreateTabs() { }

	// RVA: 0x2167370 Offset: 0x2167370 VA: 0x2167370
	private void SelectDefaultTab() { }

	// RVA: 0x216CA18 Offset: 0x216CA18 VA: 0x216CA18
	private void RequestSeasonData(uint seasonID) { }

	// RVA: 0x216CA8C Offset: 0x216CA8C VA: 0x216CA8C Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x216CBAC Offset: 0x216CBAC VA: 0x216CBAC Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x216CC1C Offset: 0x216CC1C VA: 0x216CC1C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x216CFA4 Offset: 0x216CFA4 VA: 0x216CFA4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x216D060 Offset: 0x216D060 VA: 0x216D060
	public void .ctor() { }

	// RVA: 0x216D114 Offset: 0x216D114 VA: 0x216D114
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x216D11C Offset: 0x216D11C VA: 0x216D11C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x216D124 Offset: 0x216D124 VA: 0x216D124
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x216D12C Offset: 0x216D12C VA: 0x216D12C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x216D134 Offset: 0x216D134 VA: 0x216D134
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x216D13C Offset: 0x216D13C VA: 0x216D13C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 17245
{

	// Fields
	public uint seaonID; // 0x10
	public UICSPeakTournamentHallOfFameController <>4__this; // 0x18

	// Methods

	// RVA: 0x216CA10 Offset: 0x216CA10 VA: 0x216CA10
	public void .ctor() { }

	// RVA: 0x216D144 Offset: 0x216D144 VA: 0x216D144
	internal void <CreateTabs>b__0() { }
}
