// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPasMainController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16029
{

	// Fields
	private const string NORMAL_GEM_SPRITE_NAME = "FF_UI_FlashStore_Diamond";
	private const string GUIDE_STEP1_KEY = "BooyahPassMain_Step1_Account{0}";
	private const string GUIDE_STEP2_KEY = "BooyahPassMain_Step2_Account{0}";
	private const string GUIDE_STEP3_KEY = "BooyahPassMain_Step3_Account{0}";
	private const string BOOYAHPASS_MAIN_LOG = "BooyahPassMain";
	private UIBooyahPassMainView m_View; // 0x150
	private UIModelBooyahPass m_ModelBooyahPass; // 0x158
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x160
	private UIBooyahPassUnlockedSharePopupWndController m_UnlockShareCtrl; // 0x168
	private UIBooyahPassPrivilegeWndController m_PrivilegeWndCtrl; // 0x170
	private GuideQueue m_GuideQueue; // 0x178
	private UINewDownloadInfoController m_DownloadCtrl; // 0x180
	private Vector2 SINGLEPPREWARD_SIZE; // 0x188
	private Vector2 DOUBLEPPREWARD_SIZE; // 0x190
	private Vector2 SEPARATOR_SIZE; // 0x198
	private Vector2 THREEPPREWARD_SIZE; // 0x1A0
	private Vector2 FOURPPREWARD_SIZE; // 0x1A8
	private Vector2 FIVEPPREWARD_SIZE; // 0x1B0
	private readonly Vector2 fpEpIconPos; // 0x1B8
	private readonly Vector2 bpEpIconPos; // 0x1C0
	private readonly Vector3 PrivilegeBtnTaskPos; // 0x1C8
	private readonly Vector3 missionWithoutRedPos; // 0x1D4
	private readonly Vector3 missionWithRedPos; // 0x1E0
	private readonly Vector3 m_GotoTokenOffset; // 0x1EC
	private readonly float m_BigRewardOffset; // 0x1F8
	private UITable2.Item m_DefaultRewardItem; // 0x200
	private UITable2.Item m_FPSeparator; // 0x208
	private int m_LastIndexClicked; // 0x210
	private uint m_LastClickedRewardGrade; // 0x214
	private bool m_ScrollAgain; // 0x218
	private bool m_HasInitData; // 0x219
	private bool m_IsFP; // 0x21A
	private bool m_HasDoneGuide; // 0x21B
	private uint m_CurPlayerGrade; // 0x21C
	private uint m_ScrollBgValue; // 0x220
	private bool m_ShowLevelUpEffect; // 0x224
	private bool m_hasDownloadVideo; // 0x225
	private bool m_IsBooyahPassShareExpDataProcessed; // 0x226
	private bool m_HasInitTopBarView; // 0x227
	private int m_BpDiscountSpriteWidth; // 0x228
	private int m_SaleBgWidth; // 0x22C
	private uint m_DelayCall; // 0x230
	private bool m_IsRoyalReadyExipred; // 0x234
	private NewBieGuildBasProcessor m_CurBasProcessor; // 0x238
	private GameObject m_UIFX_ExperieBar; // 0x240
	private GameObject m_UIFX_UNLock; // 0x248
	private GameObject m_UIFX_UPUnlock; // 0x250
	private GameObject m_UIFX_LVUP; // 0x258
	private GameObject m_UIFX_LV_UP; // 0x260
	private bool m_IsInitEffectPlaying; // 0x268
	private int m_CurBigRewardIndex; // 0x26C
	private int m_CurBigBaseIndex; // 0x270
	private BooyahPassBaseItemData m_CurBigBaseItem; // 0x278
	private float m_CurRightLinePosX; // 0x280
	private uint m_ScrollToGrade; // 0x284
	private uint m_ScrollToItemId; // 0x288
	private ulong m_AccountID; // 0x290
	private IEnumerator m_StartShowAllEffect; // 0x298
	private IEnumerator m_SratShowStateEffect; // 0x2A0
	private Coroutine m_StatusLevelExpChangeCoroutine; // 0x2A8
	private Vector3 PrivilegeBtnPurchasePos; // 0x2B0
	private bool m_IsForbid; // 0x2BC

	// Properties
	public int LastIndexClicked { get; }
	public bool IsBooyahPassShareExpDataProcessed { get; set; }

	// Methods

	// RVA: 0x1BB7E9C Offset: 0x1BB7E9C VA: 0x1BB7E9C
	public int get_LastIndexClicked() { }

	// RVA: 0x1BB7EF4 Offset: 0x1BB7EF4 VA: 0x1BB7EF4
	public bool get_IsBooyahPassShareExpDataProcessed() { }

	// RVA: 0x1BB7F4C Offset: 0x1BB7F4C VA: 0x1BB7F4C
	public void set_IsBooyahPassShareExpDataProcessed(bool value) { }

	// RVA: 0x1BB8058 Offset: 0x1BB8058 VA: 0x1BB8058
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BB80FC Offset: 0x1BB80FC VA: 0x1BB80FC Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1BB815C Offset: 0x1BB815C VA: 0x1BB815C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x1BB8224 Offset: 0x1BB8224 VA: 0x1BB8224 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1BB827C Offset: 0x1BB827C VA: 0x1BB827C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BB9504 Offset: 0x1BB9504 VA: 0x1BB9504 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1BB9798 Offset: 0x1BB9798 VA: 0x1BB9798
	private void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x1BB97F8 Offset: 0x1BB97F8 VA: 0x1BB97F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1BB9898 Offset: 0x1BB9898 VA: 0x1BB9898 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1BB9D20 Offset: 0x1BB9D20 VA: 0x1BB9D20 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1BB9DDC Offset: 0x1BB9DDC VA: 0x1BB9DDC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1BBB534 Offset: 0x1BBB534 VA: 0x1BBB534 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1BBB5A4 Offset: 0x1BBB5A4 VA: 0x1BBB5A4 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1BBB89C Offset: 0x1BBB89C VA: 0x1BBB89C
	private void ShowNewbieGuide() { }

	// RVA: 0x1BBB960 Offset: 0x1BBB960 VA: 0x1BBB960
	private void ShowRewardLineGuide() { }

	// RVA: 0x1BBBBC4 Offset: 0x1BBBBC4 VA: 0x1BBBBC4
	private void ShowGradeLine() { }

	// RVA: 0x1BBBE70 Offset: 0x1BBBE70 VA: 0x1BBBE70
	private void ShowMissionGuide() { }

	// RVA: 0x1BBC208 Offset: 0x1BBC208 VA: 0x1BBC208
	private void RefreshPrivilegeTable() { }

	// RVA: 0x1BB92D8 Offset: 0x1BB92D8 VA: 0x1BB92D8
	private void RequestNecessaryMessage() { }

	// RVA: 0x1BBAE94 Offset: 0x1BBAE94 VA: 0x1BBAE94
	private void InitData() { }

	// RVA: 0x1BBCC04 Offset: 0x1BBCC04 VA: 0x1BBCC04
	private void LevelUp() { }

	// RVA: 0x1BBA4EC Offset: 0x1BBA4EC VA: 0x1BBA4EC
	private void RefreshRightView() { }

	// RVA: 0x1BBA644 Offset: 0x1BBA644 VA: 0x1BBA644
	private void RefreshView() { }

	// RVA: 0x1BBA21C Offset: 0x1BBA21C VA: 0x1BBA21C
	private void OpenChildWindowByType(UINavigationUtil.UINavigationBooyahPassType type) { }

	// RVA: 0x1BBCEF4 Offset: 0x1BBCEF4 VA: 0x1BBCEF4
	private void RefreshSendPremiumPassEntrance() { }

	// RVA: 0x1BBE294 Offset: 0x1BBE294 VA: 0x1BBE294
	private void RoyalOnFinish() { }

	// RVA: 0x1BBDA34 Offset: 0x1BBDA34 VA: 0x1BBDA34
	private void RefreshTopBtn() { }

	// RVA: 0x1BBE314 Offset: 0x1BBE314 VA: 0x1BBE314
	private void ShowPurchaseTipsWnd() { }

	// RVA: 0x1BBE448 Offset: 0x1BBE448 VA: 0x1BBE448
	private void HideBackFlow() { }

	// RVA: 0x1BBD93C Offset: 0x1BBD93C VA: 0x1BBD93C
	private void RefreshSocialExperienceBtnView() { }

	// RVA: 0x1BBCF84 Offset: 0x1BBCF84 VA: 0x1BBCF84
	private void RefreshBottomBtnView() { }

	// RVA: 0x1BBE4C0 Offset: 0x1BBE4C0 VA: 0x1BBE4C0
	private void RefreshBigReward(bool force) { }

	// RVA: 0x1BBCD74 Offset: 0x1BBCD74 VA: 0x1BBCD74
	private void RefreshRewardItemList() { }

	// RVA: 0x1BBC798 Offset: 0x1BBC798 VA: 0x1BBC798
	private void InitRewardItemList() { }

	// RVA: 0x1BBF618 Offset: 0x1BBF618 VA: 0x1BBF618
	private void StartShowInitEffect(object[] data) { }

	[IteratorStateMachine]
	// RVA: 0x1BBADE8 Offset: 0x1BBADE8 VA: 0x1BBADE8
	private IEnumerator ShowInitEffect() { }

	[IteratorStateMachine]
	// RVA: 0x1BBF674 Offset: 0x1BBF674 VA: 0x1BBF674
	private IEnumerator ShowStateChangeEffect(bool canShowGradeBrushLightEffetct = true, bool showPrivilegeWnd = false) { }

	[IteratorStateMachine]
	// RVA: 0x1BBF744 Offset: 0x1BBF744 VA: 0x1BBF744
	private IEnumerator StatusLevelExpChangeProcedure() { }

	[IteratorStateMachine]
	// RVA: 0x1BBF7F0 Offset: 0x1BBF7F0 VA: 0x1BBF7F0
	private IEnumerator ShowPrivilegeGainWnd() { }

	[IteratorStateMachine]
	// RVA: 0x1BBF89C Offset: 0x1BBF89C VA: 0x1BBF89C
	private IEnumerator ShowPrivilegeActivateWnd() { }

	// RVA: 0x1BBF948 Offset: 0x1BBF948 VA: 0x1BBF948
	private void StartStatusLevelExpChangeProcedure() { }

	// RVA: 0x1BBF9E4 Offset: 0x1BBF9E4 VA: 0x1BBF9E4 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x1BBCC98 Offset: 0x1BBCC98 VA: 0x1BBCC98
	private void StartShowChangeEffect() { }

	// RVA: 0x1BBFA74 Offset: 0x1BBFA74 VA: 0x1BBFA74
	private void ShowItemUnlockEffect() { }

	// RVA: 0x1BBEB28 Offset: 0x1BBEB28 VA: 0x1BBEB28
	private void SetCDNTexture() { }

	// RVA: 0x1BBFC20 Offset: 0x1BBFC20 VA: 0x1BBFC20
	private void OnDowloadFinishedSingleType(ResultTextureInfo textureInfo) { }

	// RVA: 0x1BBFC94 Offset: 0x1BBFC94 VA: 0x1BBFC94
	private void OnDowloadFinishedDoubleType(ResultTextureInfo textureInfo) { }

	// RVA: 0x1BBFD08 Offset: 0x1BBFD08 VA: 0x1BBFD08
	private void OnDowloadFinishedMiddleType(ResultTextureInfo textureInfo) { }

	// RVA: 0x1BBFD90 Offset: 0x1BBFD90 VA: 0x1BBFD90
	private void OnDowloadFinishedThreeRewardType(ResultTextureInfo texture) { }

	// RVA: 0x1BBFE04 Offset: 0x1BBFE04 VA: 0x1BBFE04
	private void OnDowloadFinishedFourRewardType(ResultTextureInfo texture) { }

	// RVA: 0x1BBFE78 Offset: 0x1BBFE78 VA: 0x1BBFE78
	private void OnDowloadFinishedFiveRewardType(ResultTextureInfo texture) { }

	// RVA: 0x1BBFEEC Offset: 0x1BBFEEC VA: 0x1BBFEEC
	private void OnDownLoadFinishiedCycleType(ResultTextureInfo texture) { }

	// RVA: 0x1BBB198 Offset: 0x1BBB198 VA: 0x1BBB198
	private void PrepareTopBarTokens() { }

	// RVA: 0x1BBFFB0 Offset: 0x1BBFFB0 VA: 0x1BBFFB0
	private static void OnTopBarGemsTokenClick() { }

	// RVA: 0x1BC0108 Offset: 0x1BC0108 VA: 0x1BC0108
	private void Update() { }

	// RVA: 0x1BC04E0 Offset: 0x1BC04E0 VA: 0x1BC04E0
	private void OnBigRewardBtnClick() { }

	// RVA: 0x1BC06D0 Offset: 0x1BC06D0 VA: 0x1BC06D0
	private void ClaimCurBigRewardItem() { }

	// RVA: 0x1BC08AC Offset: 0x1BC08AC VA: 0x1BC08AC
	private void OnShowNextBigRewardBtnClick() { }

	// RVA: 0x1BBA940 Offset: 0x1BBA940 VA: 0x1BBA940
	private void ScrollToSpecifiedPos(bool backToDefaultPos, bool scrollToHead = true, bool force = false) { }

	// RVA: 0x1BB8F0C Offset: 0x1BB8F0C VA: 0x1BB8F0C
	private void InitBPRewardItemTemplate() { }

	// RVA: 0x1BC0A4C Offset: 0x1BC0A4C VA: 0x1BC0A4C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1BC0DFC Offset: 0x1BC0DFC VA: 0x1BC0DFC Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1BC0EE0 Offset: 0x1BC0EE0 VA: 0x1BC0EE0
	private void OnRoyalBtnClick() { }

	// RVA: 0x1BC10D4 Offset: 0x1BC10D4 VA: 0x1BC10D4
	private void OnLimitedBtnClick() { }

	// RVA: 0x1BC12B8 Offset: 0x1BC12B8 VA: 0x1BC12B8
	private void OnArrowBtnClick() { }

	// RVA: 0x1BC0D54 Offset: 0x1BC0D54 VA: 0x1BC0D54
	private void OnPremiumPassSentSuccess() { }

	// RVA: 0x1BC13FC Offset: 0x1BC13FC VA: 0x1BC13FC
	private void OnPrizeBtnClick() { }

	// RVA: 0x1BC156C Offset: 0x1BC156C VA: 0x1BC156C
	private void OnShowPrivilegeBtnClick(EPrivilegeIndex index) { }

	// RVA: 0x1BC17C8 Offset: 0x1BC17C8 VA: 0x1BC17C8
	private void OnBackFlowPrivilegeBtnClick() { }

	// RVA: 0x1BC1980 Offset: 0x1BC1980 VA: 0x1BC1980
	private void OnUnlockBtnClick() { }

	// RVA: 0x1BC1AF0 Offset: 0x1BC1AF0 VA: 0x1BC1AF0
	private void OnSocialExperienceBtnClick() { }

	// RVA: 0x1BC1CF8 Offset: 0x1BC1CF8 VA: 0x1BC1CF8
	private void OnMissionBtnClick() { }

	// RVA: 0x1BC1E70 Offset: 0x1BC1E70 VA: 0x1BC1E70
	private void OpenDuoShareCtrl() { }

	// RVA: 0x1BC1EC4 Offset: 0x1BC1EC4 VA: 0x1BC1EC4
	private void OnSendPPBtnClick() { }

	// RVA: 0x1BC201C Offset: 0x1BC201C VA: 0x1BC201C
	private void OnExpreienceTipBtnClick() { }

	// RVA: 0x1BC2314 Offset: 0x1BC2314 VA: 0x1BC2314
	private void OnGainExperienceBtnClick() { }

	// RVA: 0x1BC260C Offset: 0x1BC260C VA: 0x1BC260C
	private void OnPrivilegeBtnClick() { }

	// RVA: 0x1BC27F0 Offset: 0x1BC27F0 VA: 0x1BC27F0
	private void OnClaimAllBtnClick() { }

	// RVA: 0x1BC2930 Offset: 0x1BC2930 VA: 0x1BC2930
	private void OnPreviewItem(uint baseItemIndex) { }

	// RVA: 0x1BC2CA4 Offset: 0x1BC2CA4 VA: 0x1BC2CA4
	private void ShowUnlockedSharePopupWnd() { }

	// RVA: 0x1BC0DA8 Offset: 0x1BC0DA8 VA: 0x1BC0DA8
	private void ShowReceivePremiumPassPopupWndIfReceived() { }

	// RVA: 0x1BC2FB4 Offset: 0x1BC2FB4 VA: 0x1BC2FB4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1BC3028 Offset: 0x1BC3028 VA: 0x1BC3028
	private void <OnUIInit>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x1BC3030 Offset: 0x1BC3030 VA: 0x1BC3030
	private void <OnUIInit>b__71_1() { }

	[CompilerGenerated]
	// RVA: 0x1BC3038 Offset: 0x1BC3038 VA: 0x1BC3038
	private void <OnUIInit>b__71_2() { }

	[CompilerGenerated]
	// RVA: 0x1BC3040 Offset: 0x1BC3040 VA: 0x1BC3040
	private void <OnUIInit>b__71_3() { }

	[CompilerGenerated]
	// RVA: 0x1BC3048 Offset: 0x1BC3048 VA: 0x1BC3048
	private void <ShowRewardLineGuide>b__81_0() { }

	[CompilerGenerated]
	// RVA: 0x1BC30B0 Offset: 0x1BC30B0 VA: 0x1BC30B0
	private void <ShowGradeLine>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x1BC3118 Offset: 0x1BC3118 VA: 0x1BC3118
	private void <ShowMissionGuide>b__83_0() { }

	[CompilerGenerated]
	// RVA: 0x1BC3174 Offset: 0x1BC3174 VA: 0x1BC3174
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_0() { }

	[CompilerGenerated]
	// RVA: 0x1BC3228 Offset: 0x1BC3228 VA: 0x1BC3228
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_1() { }

	[CompilerGenerated]
	// RVA: 0x1BC32DC Offset: 0x1BC32DC VA: 0x1BC32DC
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_2() { }

	[CompilerGenerated]
	// RVA: 0x1BC3390 Offset: 0x1BC3390 VA: 0x1BC3390
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_3() { }

	[CompilerGenerated]
	// RVA: 0x1BC3444 Offset: 0x1BC3444 VA: 0x1BC3444
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_4() { }

	[CompilerGenerated]
	// RVA: 0x1BC34F8 Offset: 0x1BC34F8 VA: 0x1BC34F8
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_5() { }

	[CompilerGenerated]
	// RVA: 0x1BC35AC Offset: 0x1BC35AC VA: 0x1BC35AC
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_6() { }

	[CompilerGenerated]
	// RVA: 0x1BC3660 Offset: 0x1BC3660 VA: 0x1BC3660
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_7() { }

	[CompilerGenerated]
	// RVA: 0x1BC3714 Offset: 0x1BC3714 VA: 0x1BC3714
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_8() { }

	[CompilerGenerated]
	// RVA: 0x1BC37C8 Offset: 0x1BC37C8 VA: 0x1BC37C8
	private UITable2.IUITable2Item <InitBPRewardItemTemplate>b__126_9() { }

	// RVA: 0x1BC387C Offset: 0x1BC387C VA: 0x1BC387C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x1BC3884 Offset: 0x1BC3884 VA: 0x1BC3884
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BC388C Offset: 0x1BC388C VA: 0x1BC388C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1BC3894 Offset: 0x1BC3894 VA: 0x1BC3894
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1BC389C Offset: 0x1BC389C VA: 0x1BC389C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1BC38A4 Offset: 0x1BC38A4 VA: 0x1BC38A4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1BC38AC Offset: 0x1BC38AC VA: 0x1BC38AC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1BC38B4 Offset: 0x1BC38B4 VA: 0x1BC38B4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1BC38BC Offset: 0x1BC38BC VA: 0x1BC38BC
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x1BC38C4 Offset: 0x1BC38C4 VA: 0x1BC38C4
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 16023
{

	// Fields
	public BPEventExpression desc; // 0x10

	// Methods

	// RVA: 0x1BE1448 Offset: 0x1BE1448 VA: 0x1BE1448
	public void .ctor() { }

	// RVA: 0x1BE1450 Offset: 0x1BE1450 VA: 0x1BE1450
	internal void <PrepareTopBarTokens>b__0() { }

	// RVA: 0x1BE15A0 Offset: 0x1BE15A0 VA: 0x1BE15A0
	internal void <PrepareTopBarTokens>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowInitEffect>d__102 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16024
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPasMainController <>4__this; // 0x20
	private bool <needReset>5__2; // 0x28
	private UIBooyahPassPurchaseRewardTipsWndController <rewardTipsCtrl>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BE16F0 Offset: 0x1BE16F0 VA: 0x1BE16F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BE171C Offset: 0x1BE171C VA: 0x1BE171C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BE1720 Offset: 0x1BE1720 VA: 0x1BE1720 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BE21C4 Offset: 0x1BE21C4 VA: 0x1BE21C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BE21CC Offset: 0x1BE21CC VA: 0x1BE21CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BE220C Offset: 0x1BE220C VA: 0x1BE220C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowPrivilegeActivateWnd>d__106 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16025
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPasMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BE2214 Offset: 0x1BE2214 VA: 0x1BE2214
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BE2240 Offset: 0x1BE2240 VA: 0x1BE2240 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BE2244 Offset: 0x1BE2244 VA: 0x1BE2244 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BE2640 Offset: 0x1BE2640 VA: 0x1BE2640 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BE2648 Offset: 0x1BE2648 VA: 0x1BE2648 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BE2688 Offset: 0x1BE2688 VA: 0x1BE2688 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowPrivilegeGainWnd>d__105 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16026
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPasMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BE2690 Offset: 0x1BE2690 VA: 0x1BE2690
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BE26BC Offset: 0x1BE26BC VA: 0x1BE26BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BE26C0 Offset: 0x1BE26C0 VA: 0x1BE26C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BE2AF0 Offset: 0x1BE2AF0 VA: 0x1BE2AF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BE2AF8 Offset: 0x1BE2AF8 VA: 0x1BE2AF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BE2B38 Offset: 0x1BE2B38 VA: 0x1BE2B38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowStateChangeEffect>d__103 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16027
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPasMainController <>4__this; // 0x20
	public bool canShowGradeBrushLightEffetct; // 0x28
	public bool showPrivilegeWnd; // 0x29

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BE2B40 Offset: 0x1BE2B40 VA: 0x1BE2B40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BE2B6C Offset: 0x1BE2B6C VA: 0x1BE2B6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BE2B70 Offset: 0x1BE2B70 VA: 0x1BE2B70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BE3378 Offset: 0x1BE3378 VA: 0x1BE3378 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BE3380 Offset: 0x1BE3380 VA: 0x1BE3380 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BE33C0 Offset: 0x1BE33C0 VA: 0x1BE33C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StatusLevelExpChangeProcedure>d__104 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16028
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPasMainController <>4__this; // 0x20
	private bool <isScrollViewLevelUpEffectAvailable>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BE33C8 Offset: 0x1BE33C8 VA: 0x1BE33C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BE33F4 Offset: 0x1BE33F4 VA: 0x1BE33F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BE33F8 Offset: 0x1BE33F8 VA: 0x1BE33F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BE3E84 Offset: 0x1BE3E84 VA: 0x1BE3E84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BE3E8C Offset: 0x1BE3E8C VA: 0x1BE3E8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BE3ECC Offset: 0x1BE3ECC VA: 0x1BE3ECC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
