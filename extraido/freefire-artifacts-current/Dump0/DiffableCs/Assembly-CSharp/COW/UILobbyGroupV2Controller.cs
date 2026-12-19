// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyGroupV2Controller : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17472
{

	// Fields
	private UILobbyGroupV2View m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private UIModelChampionship m_ModelChampionship; // 0xC8
	private UIModelCupMatch m_ModelCupMatch; // 0xD0
	private UIModelChat m_ModelChat; // 0xD8
	private UIModelHuntingGround m_ModelHuntingGround; // 0xE0
	private UIModelWeaponPower m_ModelWeaponPower; // 0xE8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xF0
	private UIModelMatch m_ModelMatch; // 0xF8
	private UIModelInventory m_ModelInventory; // 0x100
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0x108
	private UILobbyV2TeamInfoController m_TeamInfoController; // 0x110
	private UILobbyV2TeamLimitTipsController m_TeamLimitTipsController; // 0x118
	private UILobbyGroupV2InGameTeamInfoController m_InGameTeamInfoCtrl; // 0x120
	protected byte m_GameMode; // 0x128
	private UIPopupMessageBoxController m_QuitDialog; // 0x130
	private UICountDownController m_BanMatchCDCtrl; // 0x138
	private MHDHIJFMCHE m_GroupMode; // 0x140
	private uint m_DelayCallID; // 0x144
	private readonly int INVITE_GUIDE_TIME; // 0x148
	private uint m_TipsGuideCall; // 0x14C
	private uint m_StartGameGuideCall; // 0x150
	private UICommonGuideController m_CommonGuideCtrl; // 0x158
	private uint m_PlayDelayCall; // 0x160
	private uint m_AllReadyDelayCall; // 0x164
	private bool m_UpdateAfterPurchase; // 0x168
	private bool m_AllReady; // 0x169
	private GameObject m_RemindPlayShot; // 0x170
	private Color TeamLimitGreyColor; // 0x178
	private string m_defaultStartIcon; // 0x188
	private bool m_IsInGame; // 0x190
	private Vector3 m_InfoGridOriPosition; // 0x194
	private Vector3 m_InfoGridSoloPosition; // 0x1A0
	private const string MIX_GROUP_FIGHTON_TIPS_KEY = "T_53_D_1V1FIGHTON_TIPS2";
	public const string BRMapIcon = "FF_icon_RankTipsUp";
	public const string CSMapIcon = "FF_icon_RankTipsUp_CS";
	public const string BRMapLackIcon = "FF_icon_RankTipsUp_01";
	public const string CSMapLackIcon = "FF_icon_RankTipsUp_CS_01";
	private const string MapLight = "UI_Bg_Line_03";
	public const string SocialBufIcon = "UI_icon_socialbuff";
	private const string SocialBufLight = "UI_Bg_Line_02";
	public const string TeamRankLimitedIcon = "UI_Icon_Rank02";
	public static bool DebugSkipCSPeakSquadCheck; // 0x0

	// Methods

	// RVA: 0x2273CE8 Offset: 0x2273CE8 VA: 0x2273CE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2273D94 Offset: 0x2273D94 VA: 0x2273D94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22774AC Offset: 0x22774AC VA: 0x22774AC
	private void TryInitInGameTeamInfo() { }

	// RVA: 0x2277754 Offset: 0x2277754 VA: 0x2277754
	private void GroupVoiceRejoin(GroupVoiceJoinContext ctx) { }

	// RVA: 0x2275F84 Offset: 0x2275F84 VA: 0x2275F84
	private void TryJoinGroupVoiceRoom(bool forceJoin = false) { }

	// RVA: 0x22777EC Offset: 0x22777EC VA: 0x22777EC
	private void OnRemindSuccess() { }

	// RVA: 0x22779B0 Offset: 0x22779B0 VA: 0x22779B0
	private void OnGetRemind(int param) { }

	// RVA: 0x2277BA0 Offset: 0x2277BA0 VA: 0x2277BA0
	private void OnPeriodicLadderMapSelectChanged(UiPeriodicLadderMapSelectChangedContext param) { }

	// RVA: 0x22782D8 Offset: 0x22782D8 VA: 0x22782D8
	private void RefreshBtnTeamInfoView() { }

	[IteratorStateMachine]
	// RVA: 0x2278510 Offset: 0x2278510 VA: 0x2278510
	private IEnumerator DelayReposInfoGrid() { }

	// RVA: 0x2275E50 Offset: 0x2275E50 VA: 0x2275E50
	private void UpdateGroupInfo() { }

	// RVA: 0x22785C4 Offset: 0x22785C4 VA: 0x22785C4
	private void UpdateSkillBtnState() { }

	// RVA: 0x2279094 Offset: 0x2279094 VA: 0x2279094
	private void OnCupTicketToggleChange() { }

	// RVA: 0x22794DC Offset: 0x22794DC VA: 0x22794DC
	private void OnBanMatchBtnClick() { }

	// RVA: 0x22795C4 Offset: 0x22795C4 VA: 0x22795C4
	private void OnInHippoCrisisBtnClick() { }

	// RVA: 0x2279684 Offset: 0x2279684 VA: 0x2279684
	private void OnInRoomBtnClick() { }

	// RVA: 0x227976C Offset: 0x227976C VA: 0x227976C
	private void OnOpenCustomRoom(UiOpencustomroomContext ctx) { }

	// RVA: 0x22797D4 Offset: 0x22797D4 VA: 0x22797D4
	private void OnCloseCustomRoom(UiClosecustomroomContext ctx) { }

	// RVA: 0x227983C Offset: 0x227983C VA: 0x227983C
	private bool CanRequestUseTicket(bool choice) { }

	// RVA: 0x22799E4 Offset: 0x22799E4 VA: 0x22799E4
	public void SetData(string modeName, string mapName, uint groupMode) { }

	// RVA: 0x2279A60 Offset: 0x2279A60 VA: 0x2279A60
	private void OnClickLeaveGroup() { }

	// RVA: 0x2279BDC Offset: 0x2279BDC VA: 0x2279BDC
	private void onLeaveBtnClick() { }

	// RVA: 0x227A06C Offset: 0x227A06C VA: 0x227A06C
	public void OnUGCLeaveGroup() { }

	// RVA: 0x227A0DC Offset: 0x227A0DC VA: 0x227A0DC
	public void ResetReadyBtn() { }

	// RVA: 0x227A16C Offset: 0x227A16C VA: 0x227A16C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2277398 Offset: 0x2277398 VA: 0x2277398
	private void OnMatchmakingHide() { }

	// RVA: 0x227729C Offset: 0x227729C VA: 0x227729C
	private void OnMatchmakingShow() { }

	// RVA: 0x227B37C Offset: 0x227B37C VA: 0x227B37C
	private void OnRoomHangup() { }

	// RVA: 0x227B4A0 Offset: 0x227B4A0 VA: 0x227B4A0
	private void OnRoomHangupEnd() { }

	// RVA: 0x227B5C4 Offset: 0x227B5C4 VA: 0x227B5C4
	private void OnCupTeamLockSuccess() { }

	// RVA: 0x227B638 Offset: 0x227B638 VA: 0x227B638
	private void OnGroupQuit() { }

	// RVA: 0x227B924 Offset: 0x227B924 VA: 0x227B924 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x227BF1C Offset: 0x227BF1C VA: 0x227BF1C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x227C220 Offset: 0x227C220 VA: 0x227C220
	public void ResetInfoGridPosition() { }

	// RVA: 0x227B6AC Offset: 0x227B6AC VA: 0x227B6AC
	public void CloseGroupUI() { }

	// RVA: 0x227C2A0 Offset: 0x227C2A0 VA: 0x227C2A0
	public void OnPlayBtnClickOffline() { }

	// RVA: 0x227C684 Offset: 0x227C684 VA: 0x227C684
	public void OnPlayBtnClick() { }

	// RVA: 0x227CCCC Offset: 0x227CCCC VA: 0x227CCCC
	private bool IsCSPeakSquadSelected() { }

	// RVA: 0x227CBD0 Offset: 0x227CBD0 VA: 0x227CBD0
	private bool IsCSPeakSquadPlayerCountEnough() { }

	// RVA: 0x227CDD4 Offset: 0x227CDD4 VA: 0x227CDD4
	private void RequestPlayAfterCreateGroup() { }

	// RVA: 0x227CF90 Offset: 0x227CF90 VA: 0x227CF90
	private void OnRecruitBtnClick() { }

	// RVA: 0x227D2B8 Offset: 0x227D2B8 VA: 0x227D2B8
	private void OnCupMatchSecondConfirm() { }

	// RVA: 0x227D3B4 Offset: 0x227D3B4 VA: 0x227D3B4
	private void HideReadyEffect() { }

	// RVA: 0x227D418 Offset: 0x227D418 VA: 0x227D418
	public void OnReadyBtnClick() { }

	// RVA: 0x227D978 Offset: 0x227D978 VA: 0x227D978
	private void OnHighPingExpire() { }

	// RVA: 0x227D47C Offset: 0x227D47C VA: 0x227D47C
	private void OnReady(bool manualClick) { }

	// RVA: 0x227DACC Offset: 0x227DACC VA: 0x227DACC
	private void RefreshReadyState(GroupChangeAvailableMapsNtfContext ctx) { }

	// RVA: 0x227BDDC Offset: 0x227BDDC VA: 0x227BDDC
	private void OnRecruitStateChange(bool showRecruiting) { }

	// RVA: 0x2279AD8 Offset: 0x2279AD8 VA: 0x2279AD8
	private bool IsOpenHippoCrisisLobby() { }

	// RVA: 0x227DF78 Offset: 0x227DF78 VA: 0x227DF78
	private bool CheckIsMapAvailabe() { }

	[IteratorStateMachine]
	// RVA: 0x227D9DC Offset: 0x227D9DC VA: 0x227D9DC
	private IEnumerator SetButtonCoolDown(UIButton btn, float delayTime) { }

	// RVA: 0x227E28C Offset: 0x227E28C VA: 0x227E28C
	private void StartMatchMaking() { }

	// RVA: 0x227E354 Offset: 0x227E354 VA: 0x227E354 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x227F24C Offset: 0x227F24C VA: 0x227F24C
	private static bool IsNewGroupChatMessageAdded(uint propID, object[] param) { }

	// RVA: 0x227F3C0 Offset: 0x227F3C0 VA: 0x227F3C0
	private void TryShowSocialAreaGroupRemindTips() { }

	// RVA: 0x227F594 Offset: 0x227F594 VA: 0x227F594 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2278BB4 Offset: 0x2278BB4 VA: 0x2278BB4
	private void RefreshRankLimitView() { }

	// RVA: 0x227F7D0 Offset: 0x227F7D0 VA: 0x227F7D0
	private void SetTeamRankLimitTipBg(bool showSoft, bool showHard) { }

	// RVA: 0x227FAE0 Offset: 0x227FAE0 VA: 0x227FAE0
	private void HandleLeaveNtf(int value) { }

	// RVA: 0x227FC5C Offset: 0x227FC5C VA: 0x227FC5C
	private void OnGroupStartNtf(GroupStartNtfContext data) { }

	// RVA: 0x227FDA0 Offset: 0x227FDA0 VA: 0x227FDA0
	private void OnGroupStopNtf(GroupStopNtfContext ctx) { }

	// RVA: 0x2280288 Offset: 0x2280288 VA: 0x2280288
	private void OnGroupReadyNtf(GroupReadyNtfContext ctx) { }

	// RVA: 0x2278174 Offset: 0x2278174 VA: 0x2278174
	private void RefreshReadyBtnStyle() { }

	// RVA: 0x228046C Offset: 0x228046C VA: 0x228046C
	private void OnGroupAllReadyStateChanged(bool allReady) { }

	// RVA: 0x2277C30 Offset: 0x2277C30 VA: 0x2277C30
	private void RefreshStartBtn(bool showAllReady = false, bool showAllReadyTips = false) { }

	// RVA: 0x2280760 Offset: 0x2280760 VA: 0x2280760
	private void RefreshInHippoCrisisState() { }

	// RVA: 0x227B1A4 Offset: 0x227B1A4 VA: 0x227B1A4
	private void ShowReadyEffect(GroupEffectShow show) { }

	// RVA: 0x228096C Offset: 0x228096C VA: 0x228096C
	private void OnJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x22809D4 Offset: 0x22809D4 VA: 0x22809D4
	private void OnLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x2280A3C Offset: 0x2280A3C VA: 0x2280A3C
	private void OnGroupChangeNtf() { }

	// RVA: 0x227628C Offset: 0x227628C VA: 0x227628C
	private void HideOnlineMatchInfo() { }

	// RVA: 0x22763A4 Offset: 0x22763A4 VA: 0x22763A4
	private void RefreshChampionshipInfo() { }

	// RVA: 0x2276960 Offset: 0x2276960 VA: 0x2276960
	private void RefreshCupMatchInfo() { }

	// RVA: 0x227EAD8 Offset: 0x227EAD8 VA: 0x227EAD8
	private void RefreshChampionshipTeamName() { }

	// RVA: 0x227EBD0 Offset: 0x227EBD0 VA: 0x227EBD0
	private void RefreshCupMatchTeamName() { }

	// RVA: 0x2275D08 Offset: 0x2275D08 VA: 0x2275D08
	private void RefreshAutoMatchUI(bool forceSetAutoMacth = false) { }

	// RVA: 0x2280AD8 Offset: 0x2280AD8 VA: 0x2280AD8
	private void OnServiceOff(int value) { }

	// RVA: 0x2280DBC Offset: 0x2280DBC VA: 0x2280DBC
	private void OnQuitToSolo() { }

	// RVA: 0x2280E44 Offset: 0x2280E44 VA: 0x2280E44
	private void OnCreateGroupFail() { }

	// RVA: 0x2280EC0 Offset: 0x2280EC0 VA: 0x2280EC0
	private void OnDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x2280F28 Offset: 0x2280F28 VA: 0x2280F28
	private void NotInGroup() { }

	// RVA: 0x2280F88 Offset: 0x2280F88 VA: 0x2280F88
	private void OnTicketBtnClick() { }

	// RVA: 0x228114C Offset: 0x228114C VA: 0x228114C
	public void StartNewbieGuide() { }

	// RVA: 0x22812F8 Offset: 0x22812F8 VA: 0x22812F8
	public void StopNewbieGuide(int value) { }

	// RVA: 0x227C030 Offset: 0x227C030 VA: 0x227C030
	public void OnStopGroupNewbieGuide() { }

	// RVA: 0x2281360 Offset: 0x2281360 VA: 0x2281360
	private void OnShowLobbyStartGameGuide(object[] data) { }

	// RVA: 0x22815F8 Offset: 0x22815F8 VA: 0x22815F8
	private void RefreshGroupLeaderView() { }

	// RVA: 0x2281700 Offset: 0x2281700 VA: 0x2281700
	private void OnGroupNotReady() { }

	// RVA: 0x228057C Offset: 0x228057C VA: 0x228057C
	public void StopRemindAnim(bool flag) { }

	// RVA: 0x22819A0 Offset: 0x22819A0 VA: 0x22819A0
	private void OnSelfNotReady() { }

	// RVA: 0x227B0E8 Offset: 0x227B0E8 VA: 0x227B0E8
	private void CancelPlayDelayCall() { }

	// RVA: 0x2275C8C Offset: 0x2275C8C VA: 0x2275C8C
	private void ShowCupTeamLocking(bool show) { }

	// RVA: 0x2277100 Offset: 0x2277100 VA: 0x2277100
	private void RefreshGameLobbyEnterStyle() { }

	// RVA: 0x2281A98 Offset: 0x2281A98 VA: 0x2281A98
	private void RefreshStartBtnView(string lobbyStartIcon) { }

	// RVA: 0x2281BE8 Offset: 0x2281BE8 VA: 0x2281BE8
	private void OnBtnTeamInfoClick() { }

	// RVA: 0x2281FE4 Offset: 0x2281FE4 VA: 0x2281FE4
	private void OnBtnRankLimitClick() { }

	// RVA: 0x2278E08 Offset: 0x2278E08 VA: 0x2278E08
	private void RefreshBtnView() { }

	// RVA: 0x227EE40 Offset: 0x227EE40 VA: 0x227EE40
	private void RefreshBanMatchView() { }

	// RVA: 0x228228C Offset: 0x228228C VA: 0x228228C
	private void GroupInfoSync() { }

	// RVA: 0x22823DC Offset: 0x22823DC VA: 0x22823DC
	public void SetPanelDepth(int depth) { }

	// RVA: 0x22824C8 Offset: 0x22824C8 VA: 0x22824C8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22825E4 Offset: 0x22825E4 VA: 0x22825E4
	private void <onLeaveBtnClick>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x2282608 Offset: 0x2282608 VA: 0x2282608
	private void <onLeaveBtnClick>b__64_1() { }

	[CompilerGenerated]
	// RVA: 0x2282618 Offset: 0x2282618 VA: 0x2282618
	private void <RefreshStartBtn>b__108_0() { }

	[CompilerGenerated]
	// RVA: 0x2282644 Offset: 0x2282644 VA: 0x2282644
	private void <StartNewbieGuide>b__126_0() { }

	[CompilerGenerated]
	// RVA: 0x2282950 Offset: 0x2282950 VA: 0x2282950
	private void <OnGroupNotReady>b__131_0() { }

	[CompilerGenerated]
	// RVA: 0x2282978 Offset: 0x2282978 VA: 0x2282978
	private void <RefreshBanMatchView>b__141_0() { }

	// RVA: 0x228297C Offset: 0x228297C VA: 0x228297C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2282984 Offset: 0x2282984 VA: 0x2282984
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x228298C Offset: 0x228298C VA: 0x228298C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2282994 Offset: 0x2282994 VA: 0x2282994
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 17469
{

	// Fields
	public UIModelGroup modelGroup; // 0x10

	// Methods

	// RVA: 0x22BF7E8 Offset: 0x22BF7E8 VA: 0x22BF7E8
	public void .ctor() { }

	// RVA: 0x22BF7F0 Offset: 0x22BF7F0 VA: 0x22BF7F0
	internal void <OnPlayBtnClickOffline>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayReposInfoGrid>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17470
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyGroupV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22BF930 Offset: 0x22BF930 VA: 0x22BF930
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22BF95C Offset: 0x22BF95C VA: 0x22BF95C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22BF960 Offset: 0x22BF960 VA: 0x22BF960 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22BFA00 Offset: 0x22BFA00 VA: 0x22BFA00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22BFA08 Offset: 0x22BFA08 VA: 0x22BFA08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22BFA48 Offset: 0x22BFA48 VA: 0x22BFA48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonCoolDown>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17471
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UILobbyGroupV2Controller <>4__this; // 0x28
	public UIButton btn; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22BFA50 Offset: 0x22BFA50 VA: 0x22BFA50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22BFA7C Offset: 0x22BFA7C VA: 0x22BFA7C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22BFA80 Offset: 0x22BFA80 VA: 0x22BFA80 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22BFB6C Offset: 0x22BFB6C VA: 0x22BFB6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22BFB74 Offset: 0x22BFB74 VA: 0x22BFB74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22BFBB4 Offset: 0x22BFBB4 VA: 0x22BFBB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
