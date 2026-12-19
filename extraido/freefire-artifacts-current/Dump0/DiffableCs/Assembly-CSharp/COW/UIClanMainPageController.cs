// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanMainPageController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 20069
{

	// Fields
	private UIClanMainPageView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xC0
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xC8
	private UIModelClanTrend m_ModelClanTrend; // 0xD0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xD8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xE0
	private UILobbyChatController m_ChatBtn; // 0xE8
	private ClanLuckyBagConfigData m_ClanLuckyBagConfigData; // 0xF0
	private List<UIClanContributionItemController> m_ClanContributionItems; // 0xF8
	private List<UIClanActivenessProgressBarItemController> m_ClanActivenessProgressBarItems; // 0x100
	private UIClanWarV2LeaderBoardMiniController m_UIClanWarV2LeaderBoardMiniController; // 0x108
	private UILeaderBoardTitleSingleController m_ClanWarTitle; // 0x110
	private UITipsNormalController m_SettingTipsCtrl; // 0x118
	private const uint RecentlyItemNum = 3;
	private bool m_IsCurrentTab; // 0x120
	private GameObject m_VFX; // 0x128
	private bool m_HasDelayInit; // 0x130
	private const int PROGRESS_BAR_GUIDE_DEPTH = 19;
	private const int CLAN_MALL_GUIDE_DEPTH = 19;
	private const string CLAN_MAIN_PAGE_SETTING_KEY = "CLAN_MAIN_PAGE_SETTING_KEY_{0}";
	private uint m_ClanPrivilegeVFXDelayCall; // 0x134
	private uint m_ClanPrivilegeFirstVFXDelayCall; // 0x138
	private Vector3 m_NoLowActivityPosition; // 0x13C
	private Vector3 m_HasLowActivityPosition; // 0x148
	private bool m_IsClanHacker; // 0x154

	// Methods

	// RVA: 0x2EEC140 Offset: 0x2EEC140 VA: 0x2EEC140
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EEC1EC Offset: 0x2EEC1EC VA: 0x2EEC1EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EED32C Offset: 0x2EED32C VA: 0x2EED32C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2EED5F8 Offset: 0x2EED5F8 VA: 0x2EED5F8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2EED72C Offset: 0x2EED72C VA: 0x2EED72C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EED484 Offset: 0x2EED484 VA: 0x2EED484
	public void ShowProgressBarGuide() { }

	// RVA: 0x2EED900 Offset: 0x2EED900 VA: 0x2EED900
	public void ShowClanMallGuide() { }

	// RVA: 0x2EEDCE8 Offset: 0x2EEDCE8 VA: 0x2EEDCE8
	private void OnTabSelected(int value) { }

	[IteratorStateMachine]
	// RVA: 0x2EED27C Offset: 0x2EED27C VA: 0x2EED27C
	private IEnumerator DelayInit() { }

	// RVA: 0x2EED6BC Offset: 0x2EED6BC VA: 0x2EED6BC
	private void RefreshMainPage() { }

	// RVA: 0x2EEDDD0 Offset: 0x2EEDDD0 VA: 0x2EEDDD0
	private void RefreshClanInfo() { }

	// RVA: 0x2EEECE8 Offset: 0x2EEECE8 VA: 0x2EEECE8
	private void RefreshPrivilegeRedDot() { }

	// RVA: 0x2EEEB54 Offset: 0x2EEEB54 VA: 0x2EEEB54
	private void RefreshClanSettingRedDot() { }

	// RVA: 0x2EEEDD8 Offset: 0x2EEEDD8 VA: 0x2EEEDD8
	private void RefreshClanTotalActivenessLabel() { }

	// RVA: 0x2EEFBE8 Offset: 0x2EEFBE8 VA: 0x2EEFBE8
	private void ShowProgressBar(UIProgressBar progressBar, int MaxValue, int MinValue, bool isDegardeBar = false) { }

	// RVA: 0x2EEFDB8 Offset: 0x2EEFDB8 VA: 0x2EEFDB8
	private void RefreshClanActive() { }

	// RVA: 0x2EEE4F4 Offset: 0x2EEE4F4 VA: 0x2EEE4F4
	private void RefreshRightInfo() { }

	// RVA: 0x2EECE98 Offset: 0x2EECE98 VA: 0x2EECE98
	private void InitActiveProcess() { }

	// RVA: 0x2EEF450 Offset: 0x2EEF450 VA: 0x2EEF450
	private void RefreshClanProgressBar() { }

	// RVA: 0x2EF0380 Offset: 0x2EF0380 VA: 0x2EF0380
	private void RefreshClanWarInfo() { }

	// RVA: 0x2EEF5D0 Offset: 0x2EEF5D0 VA: 0x2EEF5D0
	private void RefreshClanWarEmblem() { }

	// RVA: 0x2EF0600 Offset: 0x2EF0600 VA: 0x2EF0600
	private string GetLevelDetailString(ClanLevelData data) { }

	// RVA: 0x2EF0BB0 Offset: 0x2EF0BB0 VA: 0x2EF0BB0
	private void OnBtnApplyClick() { }

	// RVA: 0x2EF0D14 Offset: 0x2EF0D14 VA: 0x2EF0D14
	private void OnSettingClicked() { }

	// RVA: 0x2EF0F94 Offset: 0x2EF0F94 VA: 0x2EF0F94
	private void OnBuffClicked() { }

	// RVA: 0x2EF175C Offset: 0x2EF175C VA: 0x2EF175C
	private void OnOpenRankList() { }

	// RVA: 0x2EF19C0 Offset: 0x2EF19C0 VA: 0x2EF19C0
	private void OnClickClanWarLeaderboardBtn() { }

	// RVA: 0x2EF1CF0 Offset: 0x2EF1CF0 VA: 0x2EF1CF0
	private void OnInviteClick() { }

	// RVA: 0x2EF1F34 Offset: 0x2EF1F34 VA: 0x2EF1F34
	private void OnClanShopBtnClick() { }

	// RVA: 0x2EF2348 Offset: 0x2EF2348 VA: 0x2EF2348
	private void OnInviteFriendBtnClick() { }

	// RVA: 0x2EF24E0 Offset: 0x2EF24E0 VA: 0x2EF24E0
	private void OnClickObtainBtn() { }

	// RVA: 0x2EF2630 Offset: 0x2EF2630 VA: 0x2EF2630
	private void OnClickWeeklyTeamworkRewardRuleBtn() { }

	// RVA: 0x2EF27F4 Offset: 0x2EF27F4 VA: 0x2EF27F4
	private void OnClickClanIdCopyBtn() { }

	// RVA: 0x2EF2950 Offset: 0x2EF2950 VA: 0x2EF2950
	private void OnClickRegionBtn() { }

	// RVA: 0x2EF2B8C Offset: 0x2EF2B8C VA: 0x2EF2B8C
	private void OnClanNoticeBtnClick() { }

	// RVA: 0x2EF2C4C Offset: 0x2EF2C4C VA: 0x2EF2C4C
	private void OnClanHackerRemindRuleBtnClick() { }

	// RVA: 0x2EF2D74 Offset: 0x2EF2D74 VA: 0x2EF2D74
	private void SelectRegion(uint m_AreaID) { }

	// RVA: 0x2EF2EDC Offset: 0x2EF2EDC VA: 0x2EF2EDC
	private void RefreshLowActivityRemind() { }

	// RVA: 0x2EF3344 Offset: 0x2EF3344 VA: 0x2EF3344
	private void RefreshClanHackerRemind() { }

	// RVA: 0x2EF36F4 Offset: 0x2EF36F4 VA: 0x2EF36F4
	private void CheckIsClanHacker() { }

	// RVA: 0x2EF04EC Offset: 0x2EF04EC VA: 0x2EF04EC
	private void RefreshRightRemindContainer() { }

	// RVA: 0x2EF37E8 Offset: 0x2EF37E8 VA: 0x2EF37E8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EF3908 Offset: 0x2EF3908 VA: 0x2EF3908 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EECD9C Offset: 0x2EECD9C VA: 0x2EECD9C
	private void TryInitTips() { }

	// RVA: 0x2EF3DF8 Offset: 0x2EF3DF8 VA: 0x2EF3DF8
	public void OpenClanRequestWnd() { }

	// RVA: 0x2EF3F5C Offset: 0x2EF3F5C VA: 0x2EF3F5C Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2EEE920 Offset: 0x2EEE920 VA: 0x2EEE920
	private void RefreshClanPrivilegeInfo() { }

	// RVA: 0x2EF4190 Offset: 0x2EF4190 VA: 0x2EF4190
	private void TryShowClanPrivilegeVFX() { }

	// RVA: 0x2EF4838 Offset: 0x2EF4838 VA: 0x2EF4838
	private void OnPrivilegeClaimBtnClick() { }

	// RVA: 0x2EEF8A4 Offset: 0x2EEF8A4 VA: 0x2EEF8A4
	private void AutoOpenClanLocationSetting() { }

	// RVA: 0x2EF4950 Offset: 0x2EF4950 VA: 0x2EF4950
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EF4AAC Offset: 0x2EF4AAC VA: 0x2EF4AAC
	private void <TryShowClanPrivilegeVFX>b__73_0() { }

	[CompilerGenerated]
	// RVA: 0x2EF4B0C Offset: 0x2EF4B0C VA: 0x2EF4B0C
	private void <TryShowClanPrivilegeVFX>b__73_1() { }

	// RVA: 0x2EF4B44 Offset: 0x2EF4B44 VA: 0x2EF4B44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EF4B4C Offset: 0x2EF4B4C VA: 0x2EF4B4C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x2EF4B54 Offset: 0x2EF4B54 VA: 0x2EF4B54
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2EF4B5C Offset: 0x2EF4B5C VA: 0x2EF4B5C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInit>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20068
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanMainPageController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2EEDDA4 Offset: 0x2EEDDA4 VA: 0x2EEDDA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2EF4B64 Offset: 0x2EF4B64 VA: 0x2EF4B64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2EF4B68 Offset: 0x2EF4B68 VA: 0x2EF4B68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2EF4D04 Offset: 0x2EF4D04 VA: 0x2EF4D04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2EF4D0C Offset: 0x2EF4D0C VA: 0x2EF4D0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2EF4D4C Offset: 0x2EF4D4C VA: 0x2EF4D4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
