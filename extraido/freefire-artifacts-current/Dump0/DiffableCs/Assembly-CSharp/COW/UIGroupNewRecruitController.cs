// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGroupNewRecruitController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 21024
{

	// Fields
	private UIGroupNewRecruitView m_View; // 0xF0
	private UIModelChat m_ChatModel; // 0xF8
	private UIModelGroup m_GroupModel; // 0x100
	private UIModelRecruit m_ModelRecruit; // 0x108
	private UIModelMapOpeningInfo m_ModelMap; // 0x110
	private UIModelLadderMatch m_ModelLadderMatch; // 0x118
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x120
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x128
	private StringBuilder m_Builder; // 0x130
	private bool m_LastInCDState; // 0x138
	private uint m_WorldDelayCallID; // 0x13C
	private readonly float GREY_ALPHA; // 0x140
	private bool m_HasWorldToggleInit; // 0x144
	private bool m_NeedHighlightSaveBtn; // 0x145
	private bool m_FirstRecruit; // 0x146
	private uint m_ModeID; // 0x148
	private uint m_MatchID; // 0x14C
	private uint m_MapID; // 0x150
	private uint m_GroupID; // 0x154
	private int m_LadderLimitID; // 0x158
	private int m_LadderLimitMaxID; // 0x15C
	private uint m_Tag1; // 0x160
	private uint m_Tag2; // 0x164
	private List<uint> m_TeamTags; // 0x168
	private uint m_SpecialModeEventId; // 0x170
	private bool m_OpenMapBonus; // 0x174
	private bool m_CanChangeMapBonus; // 0x175
	private string m_RankMinName; // 0x178
	private string m_RankMaxName; // 0x180
	private string m_RankMinSpriteName; // 0x188
	private string m_RankMaxSpriteName; // 0x190
	private EGameModeCategory m_GameModeCategory; // 0x198
	private UIModelRecruit.ERecruitSource m_RecruitSource; // 0x19C
	private List<int> m_BRRankListForGroupRecruit; // 0x1A0
	private List<int> m_BRMaxRankListForGroupRecruit; // 0x1A8
	private List<int> m_CSRankListForGroupRecruit; // 0x1B0
	private List<int> m_CSMaxRankListForGroupRecruit; // 0x1B8
	private List<int> m_PeakScoreListForGroupRecruit; // 0x1C0
	private List<int> m_PeakMaxScoreListForGroupRecruit; // 0x1C8
	private List<UIGroupRecruitTagItemController> m_TagItems; // 0x1D0
	private UIRecruitPopMenuController m_RankMinMenuCtrl; // 0x1D8
	private UIRecruitPopMenuController m_RankMaxMenuCtrl; // 0x1E0
	private List<MultiPopMenuData> m_ModeMenuData; // 0x1E8
	private List<MultiPopMenuData> m_GroupMenuData; // 0x1F0
	private List<PopMenuData> m_RankMinMenuData; // 0x1F8
	private List<PopMenuData> m_CSRankMinMenuData; // 0x200
	private List<PopMenuData> m_RankMaxMenuData; // 0x208
	private List<PopMenuData> m_CSRankMaxMenuData; // 0x210
	private List<PopMenuData> m_PeakScoreMinMenuData; // 0x218
	private List<PopMenuData> m_PeakScoreMaxMenuData; // 0x220
	private const string HARD_ISOLATION_DISABLED_TIP = "";

	// Methods

	// RVA: 0x3381214 Offset: 0x3381214 VA: 0x3381214
	public static ResourceID GetResourceID() { }

	// RVA: 0x33812C0 Offset: 0x33812C0 VA: 0x33812C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3383AEC Offset: 0x3383AEC VA: 0x3383AEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3383BB0 Offset: 0x3383BB0 VA: 0x3383BB0
	public void SetRecruitSource(UIModelRecruit.ERecruitSource source) { }

	// RVA: 0x3383C18 Offset: 0x3383C18 VA: 0x3383C18
	private void SetMapBonusView() { }

	// RVA: 0x3383F34 Offset: 0x3383F34 VA: 0x3383F34
	private void SetCSPeakTournamentView() { }

	// RVA: 0x3384070 Offset: 0x3384070 VA: 0x3384070
	private void SetCSSpecialView() { }

	// RVA: 0x3384360 Offset: 0x3384360 VA: 0x3384360
	private void SetExtraView() { }

	// RVA: 0x33828F0 Offset: 0x33828F0 VA: 0x33828F0
	private void SetTeamTagView() { }

	// RVA: 0x3383148 Offset: 0x3383148 VA: 0x3383148
	private void SetSendToView(bool isInit) { }

	// RVA: 0x3381C88 Offset: 0x3381C88 VA: 0x3381C88
	private void InitDefaultSelection() { }

	// RVA: 0x3384748 Offset: 0x3384748 VA: 0x3384748
	public void ProcessDefaultLimitIDByMatchMode(uint matchMode, bool setByRecruitInfoValue) { }

	// RVA: 0x3384E68 Offset: 0x3384E68 VA: 0x3384E68
	private void TryResolveDefaultLimitIDWithoutHardIsolation(uint matchMode) { }

	// RVA: 0x3385140 Offset: 0x3385140 VA: 0x3385140
	private bool IsRecruitRankRangeEmpty() { }

	// RVA: 0x3385220 Offset: 0x3385220 VA: 0x3385220
	private bool IsRecruitRankMode(uint matchMode) { }

	// RVA: 0x3384C3C Offset: 0x3384C3C VA: 0x3384C3C
	private bool IsTeamRankLimitedForRecruitMode(uint matchMode) { }

	// RVA: 0x3384D4C Offset: 0x3384D4C VA: 0x3384D4C
	private bool WouldRecruitRangeTriggerHardIsolation(uint matchMode, int minRank, int maxRank) { }

	// RVA: 0x3385290 Offset: 0x3385290 VA: 0x3385290
	private void DefaultWorldState() { }

	// RVA: 0x3382EC0 Offset: 0x3382EC0 VA: 0x3382EC0
	private void SetGroupAndBtnView() { }

	// RVA: 0x33833D0 Offset: 0x33833D0 VA: 0x33833D0
	private void UpdateSendChannelView() { }

	// RVA: 0x33853CC Offset: 0x33853CC VA: 0x33853CC
	private void OnRecruitBtnClick() { }

	// RVA: 0x3385DAC Offset: 0x3385DAC VA: 0x3385DAC
	private void OnStopRecruitBtnClick() { }

	// RVA: 0x3385E40 Offset: 0x3385E40 VA: 0x3385E40
	private void OnMapBonusToggleChange() { }

	// RVA: 0x338600C Offset: 0x338600C VA: 0x338600C
	private void OnCSSpecialToggleChange() { }

	// RVA: 0x33862A4 Offset: 0x33862A4 VA: 0x33862A4
	private void OnChannelWorldToggleChange() { }

	// RVA: 0x33837BC Offset: 0x33837BC VA: 0x33837BC
	private void OnChannelWorldToggleChangeWithTips(bool needTips = true) { }

	// RVA: 0x33863B0 Offset: 0x33863B0 VA: 0x33863B0
	private void OnChannelClanToggleChange() { }

	// RVA: 0x3383A70 Offset: 0x3383A70 VA: 0x3383A70
	private void RefreshBannedTrioTips() { }

	// RVA: 0x33865E0 Offset: 0x33865E0 VA: 0x33865E0
	private void OnModeBtnClick() { }

	// RVA: 0x33868E4 Offset: 0x33868E4 VA: 0x33868E4
	private List<MultiPopMenuData> GetOrConstructModeMenu(ref string defaultID) { }

	// RVA: 0x3386D58 Offset: 0x3386D58 VA: 0x3386D58
	private void OnGroupBtnClick() { }

	// RVA: 0x3386FF4 Offset: 0x3386FF4 VA: 0x3386FF4
	private void OnRankTipsBtnClick() { }

	// RVA: 0x33844B4 Offset: 0x33844B4 VA: 0x33844B4
	private bool SetSelectModeID(uint modeid, uint matchid) { }

	// RVA: 0x3381EAC Offset: 0x3381EAC VA: 0x3381EAC
	private void SetLadderLimitView() { }

	// RVA: 0x3387604 Offset: 0x3387604 VA: 0x3387604
	private void ConstructLadderPopData() { }

	// RVA: 0x3388DD0 Offset: 0x3388DD0 VA: 0x3388DD0
	private void InitRankPopUpData() { }

	// RVA: 0x338850C Offset: 0x338850C VA: 0x338850C
	private void UpdateLadderPopData() { }

	// RVA: 0x3388FCC Offset: 0x3388FCC VA: 0x3388FCC
	private void SelectRankMinCallBack(object obj) { }

	// RVA: 0x3389570 Offset: 0x3389570 VA: 0x3389570
	private void SelectRankMaxCallBack(object obj) { }

	// RVA: 0x3387220 Offset: 0x3387220 VA: 0x3387220
	private bool SetSelectMapID(uint mapid, uint modeId) { }

	// RVA: 0x338735C Offset: 0x338735C VA: 0x338735C
	private void ConstructGroupMenuList() { }

	// RVA: 0x3389AF8 Offset: 0x3389AF8 VA: 0x3389AF8
	private void OnTeamTagSelected(UiRecruitTagStateChangedContext ctx) { }

	// RVA: 0x3389F28 Offset: 0x3389F28 VA: 0x3389F28
	private void OnSendRecruitSuccess() { }

	// RVA: 0x338A050 Offset: 0x338A050 VA: 0x338A050 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x338A140 Offset: 0x338A140 VA: 0x338A140 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x338A1CC Offset: 0x338A1CC VA: 0x338A1CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x338A5F0 Offset: 0x338A5F0 VA: 0x338A5F0
	private void <OnModeBtnClick>b__78_0(List<string> ids) { }

	[CompilerGenerated]
	// RVA: 0x338A714 Offset: 0x338A714 VA: 0x338A714
	private void <OnGroupBtnClick>b__80_0(List<string> ids) { }

	// RVA: 0x338A7BC Offset: 0x338A7BC VA: 0x338A7BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x338A7C4 Offset: 0x338A7C4 VA: 0x338A7C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
