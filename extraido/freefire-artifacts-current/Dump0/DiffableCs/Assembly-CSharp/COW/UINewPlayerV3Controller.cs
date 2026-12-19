// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3Controller : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18097
{

	// Fields
	private UIStandardTopTabController m_TabCtrl; // 0x150
	private List<StandardTopTabItemViewData> m_TabDataList; // 0x158
	private UINewPlayerV3View m_View; // 0x160
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0x168
	private UICountDownController m_CountDownCtrl; // 0x170
	private UINewPlayerSurveyController m_SurveyCtrl; // 0x178
	private UINewPlayerV3MissionController m_MissionCtrl; // 0x180
	private UINewPlayerV3SubTabMainController m_SubTabCtrl; // 0x188
	private UINewPlayerV3SignEntranceController m_SignEntranceBubbleCtrl; // 0x190
	private UINewPlayerV3GrowPathController m_GrowPathCtrl; // 0x198
	private UINewPlayerV3ExploreCampController m_ExploreCampCtrl; // 0x1A0
	private UINewPlayerV3LimitTaskBtnController m_LimitTaskBtnCtrl; // 0x1A8
	private FrontEndPreviewComponent m_FrontEndPreviewComponentNewBie; // 0x1B0
	private FrontEndPreviewComponent_NewPlayerGrowPath m_FrontEndPreviewComponentGrowPath; // 0x1B8
	public int CurDay; // 0x1C0
	private NewPlayerTab m_DefaultSelectTab; // 0x1C4
	public NewPlayerTab CurTabType; // 0x1C8
	private float m_HideSignBubbleTime; // 0x1CC

	// Methods

	// RVA: 0x262D94C Offset: 0x262D94C VA: 0x262D94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x262D9F8 Offset: 0x262D9F8 VA: 0x262D9F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x262E2EC Offset: 0x262E2EC VA: 0x262E2EC
	private void Update() { }

	// RVA: 0x262E400 Offset: 0x262E400 VA: 0x262E400 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x262E464 Offset: 0x262E464 VA: 0x262E464 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x262E4C8 Offset: 0x262E4C8 VA: 0x262E4C8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x262E52C Offset: 0x262E52C VA: 0x262E52C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x262DE70 Offset: 0x262DE70 VA: 0x262DE70
	private void InitTabs() { }

	// RVA: 0x262E170 Offset: 0x262E170 VA: 0x262E170
	private void InitUIView() { }

	// RVA: 0x262E930 Offset: 0x262E930 VA: 0x262E930
	private StandardTopTabItemViewData CreatTab(NewPlayerTab newPlayerTab) { }

	// RVA: 0x262E858 Offset: 0x262E858 VA: 0x262E858
	private void SetTopTabsVisibility(bool isShow) { }

	// RVA: 0x262EC34 Offset: 0x262EC34 VA: 0x262EC34
	private void RefreshCountDown() { }

	// RVA: 0x262EF40 Offset: 0x262EF40 VA: 0x262EF40
	private void RefreshGameBuffCon() { }

	// RVA: 0x262F014 Offset: 0x262F014 VA: 0x262F014
	private void RefreshSurvey() { }

	// RVA: 0x262F2E4 Offset: 0x262F2E4 VA: 0x262F2E4
	private void RefreshIAPBundle() { }

	// RVA: 0x262F3D0 Offset: 0x262F3D0 VA: 0x262F3D0
	private void RefreshSubTab() { }

	// RVA: 0x262F67C Offset: 0x262F67C VA: 0x262F67C
	private void RefreshMission(int day) { }

	// RVA: 0x262F894 Offset: 0x262F894 VA: 0x262F894
	private void RefreshLevelLimitLabel() { }

	// RVA: 0x262FAF8 Offset: 0x262FAF8 VA: 0x262FAF8
	private void RefrehGrowPathCon() { }

	// RVA: 0x262FD18 Offset: 0x262FD18 VA: 0x262FD18
	private void RefreshLimitTaskBtn() { }

	// RVA: 0x2630134 Offset: 0x2630134 VA: 0x2630134
	private void RefreshLimitTaskUI() { }

	// RVA: 0x262FFB8 Offset: 0x262FFB8 VA: 0x262FFB8
	private void RecreateAndRepositionMission() { }

	// RVA: 0x2630440 Offset: 0x2630440 VA: 0x2630440
	private void GotoBigRewardDay(int day) { }

	// RVA: 0x26304B4 Offset: 0x26304B4 VA: 0x26304B4
	private void AutoShowSignEntranceBubble() { }

	// RVA: 0x2630690 Offset: 0x2630690 VA: 0x2630690
	private void RefreshSignEntranceBubble(bool isShow) { }

	// RVA: 0x263093C Offset: 0x263093C VA: 0x263093C
	private void AutoOpenDailyRewardPopWnd() { }

	// RVA: 0x2630604 Offset: 0x2630604 VA: 0x2630604
	private bool IsShowSignBubble() { }

	// RVA: 0x2630C60 Offset: 0x2630C60 VA: 0x2630C60
	private NewPlayerTab GetGotoTab() { }

	// RVA: 0x2630DF0 Offset: 0x2630DF0 VA: 0x2630DF0
	private void OnTabSelected(NewPlayerTab newPlayerTab) { }

	// RVA: 0x263176C Offset: 0x263176C VA: 0x263176C
	private void OnSubTabClick(int day) { }

	// RVA: 0x2631180 Offset: 0x2631180 VA: 0x2631180
	private void SelectMain(NewPlayerTab newPlayerTab) { }

	// RVA: 0x2631308 Offset: 0x2631308 VA: 0x2631308
	private void SelectGrowPath(NewPlayerTab newPlayerTab) { }

	// RVA: 0x2631460 Offset: 0x2631460 VA: 0x2631460
	private void SelectExploreCamp(NewPlayerTab newPlayerTab) { }

	// RVA: 0x262E6C4 Offset: 0x262E6C4 VA: 0x262E6C4
	private void GotoDefaultTab() { }

	// RVA: 0x26317EC Offset: 0x26317EC VA: 0x26317EC
	private void PlayAnim() { }

	// RVA: 0x2631888 Offset: 0x2631888 VA: 0x2631888
	private void ShowUIView(NewPlayerTab newPlayerTab) { }

	// RVA: 0x2631ADC Offset: 0x2631ADC VA: 0x2631ADC
	private void SetTitleName(NewPlayerTab newPlayerTab) { }

	// RVA: 0x2632744 Offset: 0x2632744 VA: 0x2632744
	private void OnBtnGameBufClick() { }

	// RVA: 0x2632928 Offset: 0x2632928 VA: 0x2632928
	private void OnHelpBtnClick() { }

	// RVA: 0x2632B54 Offset: 0x2632B54 VA: 0x2632B54
	private void OnSignEntranceButtonClick() { }

	// RVA: 0x2632DD0 Offset: 0x2632DD0 VA: 0x2632DD0
	private void OnBtnNewBieOfferStoreClick() { }

	// RVA: 0x2632F9C Offset: 0x2632F9C VA: 0x2632F9C
	private void OnBtnNewBieTrainClick() { }

	// RVA: 0x2633194 Offset: 0x2633194 VA: 0x2633194 Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x263019C Offset: 0x263019C VA: 0x263019C
	private void ShowDailyBigRewardPreview() { }

	// RVA: 0x26332E4 Offset: 0x26332E4 VA: 0x26332E4
	public void ShowPreviewGrowPath(AwardDesc awardItemInfo, EInventory.AwardType awardType, string previewCDNUrl) { }

	// RVA: 0x263107C Offset: 0x263107C VA: 0x263107C
	private void SwitchPreviewType(NewPlayerTab tabType) { }

	// RVA: 0x2633580 Offset: 0x2633580 VA: 0x2633580 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2633608 Offset: 0x2633608 VA: 0x2633608 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2633668 Offset: 0x2633668 VA: 0x2633668 Slot: 108
	protected override bool DelayPreview() { }

	// RVA: 0x26336C8 Offset: 0x26336C8 VA: 0x26336C8 Slot: 109
	protected override float DelayPreviewTime() { }

	// RVA: 0x2633770 Offset: 0x2633770 VA: 0x2633770 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26338B4 Offset: 0x26338B4 VA: 0x26338B4 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2633940 Offset: 0x2633940 VA: 0x2633940
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26339D8 Offset: 0x26339D8 VA: 0x26339D8
	private void <CreatTab>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x26339E0 Offset: 0x26339E0 VA: 0x26339E0
	private void <CreatTab>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x26339E8 Offset: 0x26339E8 VA: 0x26339E8
	private void <CreatTab>b__27_2() { }

	[CompilerGenerated]
	// RVA: 0x26339F0 Offset: 0x26339F0 VA: 0x26339F0
	private void <RefreshCountDown>b__29_0() { }

	// RVA: 0x2633A88 Offset: 0x2633A88 VA: 0x2633A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2633A90 Offset: 0x2633A90 VA: 0x2633A90
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2633A98 Offset: 0x2633A98 VA: 0x2633A98
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2633AA0 Offset: 0x2633AA0 VA: 0x2633AA0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2633AA8 Offset: 0x2633AA8 VA: 0x2633AA8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2633AB0 Offset: 0x2633AB0 VA: 0x2633AB0
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x2633AB8 Offset: 0x2633AB8 VA: 0x2633AB8
	public bool <>iFixBaseProxy_DelayPreview() { }

	// RVA: 0x2633AC0 Offset: 0x2633AC0 VA: 0x2633AC0
	public float <>iFixBaseProxy_DelayPreviewTime() { }
}
