// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTeammatesInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22118
{

	// Fields
	private UIHudTeammatesInfoView m_View; // 0xB0
	private Dictionary<HMGPJFPFGNN, UIHudTeammateItem> m_Teammates; // 0xB8
	private Dictionary<ulong, HMGPJFPFGNN> m_UserIdToPlayerId; // 0xC0
	private UIModelMatch m_MatchModel; // 0xC8
	private Nullable<HMGPJFPFGNN> m_LandingFightReviveLogSource; // 0xD0
	private int m_LandingFightReviveRequestedSlots; // 0xF0
	private int m_LandingFightReviveVisibleSlots; // 0xF4
	private int m_LandingFightReviveMissingItems; // 0xF8
	private int m_LandingFightReviveHiddenIcons; // 0xFC
	private int m_LandingFightReviveLostIcons; // 0x100
	private int m_LandingFightReviveRemovedTargets; // 0x104
	private bool m_LandingFightReviveTeamUnavailable; // 0x108
	private List<UIHudTeammateItem> m_ListTeammateItem; // 0x110
	private Dictionary<int, Transform> m_DicPageGrid; // 0x118
	private UICenterOnChild m_wrapCenter; // 0x120
	private bool m_RemoveOnQuit; // 0x128
	private int m_totalTeammatePage; // 0x12C
	private Dictionary<HMGPJFPFGNN, FFHIKBLJNPL> m_TeammateSycInfo; // 0x130
	private int ITEM_PER_PAGE; // 0x138
	private int ITEM_HEIGHT; // 0x13C
	private IEnumerator m_ObserverTeammateSwitchEnuerator; // 0x140
	private object[] m_ObserverTeammateSwitchTmpData; // 0x148
	private float m_ScoreBoardOnPressedTime; // 0x150
	private float m_GetTeamSlotTime; // 0x154

	// Methods

	// RVA: 0x3936870 Offset: 0x3936870 VA: 0x3936870
	public static ResourceID GetResourceID() { }

	// RVA: 0x393691C Offset: 0x393691C VA: 0x393691C
	private bool NeedWrapPages() { }

	// RVA: 0x3936AB4 Offset: 0x3936AB4 VA: 0x3936AB4
	private bool AutoFitResposition() { }

	// RVA: 0x3936B5C Offset: 0x3936B5C VA: 0x3936B5C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3936BBC Offset: 0x3936BBC VA: 0x3936BBC
	public static bool DontDestroy() { }

	// RVA: 0x3936C08 Offset: 0x3936C08 VA: 0x3936C08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3936D84 Offset: 0x3936D84 VA: 0x3936D84 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3937AF8 Offset: 0x3937AF8 VA: 0x3937AF8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3939388 Offset: 0x3939388 VA: 0x3939388 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x393B464 Offset: 0x393B464 VA: 0x393B464 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x393AF80 Offset: 0x393AF80 VA: 0x393AF80
	private bool IsViewTeammateItem(UIHudTeammateItem item) { }

	// RVA: 0x393B094 Offset: 0x393B094 VA: 0x393B094
	private void ResetViewTeammateItem(UIHudTeammateItem item) { }

	// RVA: 0x393B2A8 Offset: 0x393B2A8 VA: 0x393B2A8
	private void ResetViewTeammateItems() { }

	// RVA: 0x393B6B4 Offset: 0x393B6B4 VA: 0x393B6B4
	private UIHudTeammateItem GetTeammateItemTemplate() { }

	// RVA: 0x393B870 Offset: 0x393B870 VA: 0x393B870
	private UIHudTeammateItem CreateTeammateItem() { }

	// RVA: 0x393796C Offset: 0x393796C VA: 0x393796C
	private void CreateTeammateItemsIfNeed(int needCount) { }

	// RVA: 0x393BB0C Offset: 0x393BB0C VA: 0x393BB0C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x393CD8C Offset: 0x393CD8C VA: 0x393CD8C
	private void RefreshTeammatesOnObserverSwitch(object[] param) { }

	// RVA: 0x393B390 Offset: 0x393B390 VA: 0x393B390
	private void CloseTeammateSwitchCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x393D394 Offset: 0x393D394 VA: 0x393D394
	private IEnumerator RefreshTeammatesDelayEnumerator() { }

	// RVA: 0x393C040 Offset: 0x393C040 VA: 0x393C040
	private void AvoidSameUIDWhenTeammateAdd(Player p) { }

	// RVA: 0x393CEEC Offset: 0x393CEEC VA: 0x393CEEC
	private void RefreshTeammatesAceShow(MatchModelKillData data) { }

	// RVA: 0x393D448 Offset: 0x393D448 VA: 0x393D448
	private void RefreshTeammates(object[] param) { }

	// RVA: 0x393F084 Offset: 0x393F084 VA: 0x393F084
	private void RefreshIIVFloatingLand() { }

	// RVA: 0x393ED38 Offset: 0x393ED38 VA: 0x393ED38
	private void RefreshEighthIcon() { }

	// RVA: 0x393F3B0 Offset: 0x393F3B0 VA: 0x393F3B0
	private void OnUGCFactionChange(UgcPlayerFactionChangedContext ctx) { }

	// RVA: 0x393F6CC Offset: 0x393F6CC VA: 0x393F6CC
	private void Update() { }

	// RVA: 0x393FF4C Offset: 0x393FF4C VA: 0x393FF4C
	private void RequestTeamSlotInfo() { }

	// RVA: 0x3940068 Offset: 0x3940068 VA: 0x3940068
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x39402EC Offset: 0x39402EC VA: 0x39402EC
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x39403AC Offset: 0x39403AC VA: 0x39403AC
	public UIWidget GetScoreBoardBtnTutorialWidget() { }

	// RVA: 0x3940498 Offset: 0x3940498 VA: 0x3940498
	public void OnClickScoreBoardBtn(GameObject go, bool value) { }

	// RVA: 0x3940570 Offset: 0x3940570 VA: 0x3940570 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3940600 Offset: 0x3940600 VA: 0x3940600
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x3940840 Offset: 0x3940840 VA: 0x3940840
	private void OnPlayerSpChange(GEvent data) { }

	// RVA: 0x3940A2C Offset: 0x3940A2C VA: 0x3940A2C
	private void OnUsingRevivePointStateChanged(uint data, uint oldValue) { }

	// RVA: 0x3940C24 Offset: 0x3940C24 VA: 0x3940C24
	private void OnLevelChanged(uint playerId, uint expLevel) { }

	// RVA: 0x3940E1C Offset: 0x3940E1C VA: 0x3940E1C
	private void OnRescueByTeammate(uint id) { }

	// RVA: 0x3940FF8 Offset: 0x3940FF8 VA: 0x3940FF8
	private void OnTeammateChangeToFootBall(TeammateOrLocalplayerChangeToFootballContext ctx) { }

	// RVA: 0x39411AC Offset: 0x39411AC VA: 0x39411AC
	private void OnPlayerKnockDownStateChanged(uint playerId, bool isKnockDown) { }

	// RVA: 0x394151C Offset: 0x394151C VA: 0x394151C
	private void OnPlayerMaxHPChanged(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x394167C Offset: 0x394167C VA: 0x394167C
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x3941768 Offset: 0x3941768 VA: 0x3941768
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x3941854 Offset: 0x3941854 VA: 0x3941854
	public void OnUpdateBeReaper(uint playerId) { }

	// RVA: 0x39419BC Offset: 0x39419BC VA: 0x39419BC
	private void RefreshIIVFloatingLandIcon(uint PlayerID, uint joinTime) { }

	// RVA: 0x3941AE8 Offset: 0x3941AE8 VA: 0x3941AE8
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x3941C10 Offset: 0x3941C10 VA: 0x3941C10
	private void OnPlayerOnOrOutIsland(Wlgp25PlayerOnOrOutIslandContext ctx) { }

	// RVA: 0x3941D00 Offset: 0x3941D00 VA: 0x3941D00
	private void OnPlayerUnderWaterChanged(uint id, bool isUnderWater) { }

	// RVA: 0x3941E24 Offset: 0x3941E24 VA: 0x3941E24
	private void RefreshTeammateStropIcon(Player ctx) { }

	// RVA: 0x3941F44 Offset: 0x3941F44 VA: 0x3941F44
	private void RefreshTeammateSlideIcon(Player ctx) { }

	// RVA: 0x3942064 Offset: 0x3942064 VA: 0x3942064
	private void RefreshIIVSkillIcon(Player ctx) { }

	// RVA: 0x3942174 Offset: 0x3942174 VA: 0x3942174
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x3942290 Offset: 0x3942290 VA: 0x3942290
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x3942394 Offset: 0x3942394 VA: 0x3942394
	private void OnTeammateKnockDown(uint playerID) { }

	// RVA: 0x3942584 Offset: 0x3942584 VA: 0x3942584
	private void OnTeammateRevive(uint playerID) { }

	// RVA: 0x3942784 Offset: 0x3942784 VA: 0x3942784
	private void OnTeammatePhyxStateChanged(uint playerID) { }

	// RVA: 0x39429C8 Offset: 0x39429C8 VA: 0x39429C8
	private void OnTeammateQuit(uint playerID) { }

	// RVA: 0x3942C68 Offset: 0x3942C68 VA: 0x3942C68
	private void OnRefreshQuitTeamMateUI(uint id) { }

	// RVA: 0x3942D84 Offset: 0x3942D84 VA: 0x3942D84
	private void OnRefreshQuitReviveTeamMateUI(uint id) { }

	// RVA: 0x3942EF4 Offset: 0x3942EF4 VA: 0x3942EF4
	public bool IsTeammateDisconnect(HMGPJFPFGNN pId) { }

	// RVA: 0x3942FFC Offset: 0x3942FFC VA: 0x3942FFC
	private void OnTeamateVadStateChange(string accountID_str, bool vad_flag) { }

	// RVA: 0x3943174 Offset: 0x3943174 VA: 0x3943174
	private void OnMicrophoneChanged(bool vad_flag) { }

	// RVA: 0x39433B4 Offset: 0x39433B4 VA: 0x39433B4
	private void OnOwnPlayerChange(bool vad_flag) { }

	// RVA: 0x3943530 Offset: 0x3943530 VA: 0x3943530
	private void OnTeammateMuteChange(string accountID_str, bool mute_flag) { }

	// RVA: 0x39436A8 Offset: 0x39436A8 VA: 0x39436A8
	private void OnTeamateStateChange(uint id) { }

	// RVA: 0x3943838 Offset: 0x3943838 VA: 0x3943838
	private void OnTeamInfoGet(UiSyncteaminfoContext ctx) { }

	// RVA: 0x393C3A0 Offset: 0x393C3A0 VA: 0x393C3A0
	private void Repositon() { }

	// RVA: 0x3943FCC Offset: 0x3943FCC VA: 0x3943FCC
	private void FitReposition() { }

	// RVA: 0x3944A9C Offset: 0x3944A9C VA: 0x3944A9C Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x3944C80 Offset: 0x3944C80 VA: 0x3944C80
	private void OnTeamParachuteModeChange(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x3944E48 Offset: 0x3944E48 VA: 0x3944E48
	private void OnTeamGatherPointStateChane(UiOnteamgatherpointStatechangeContext ctx) { }

	// RVA: 0x3945054 Offset: 0x3945054 VA: 0x3945054
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x39450E0 Offset: 0x39450E0 VA: 0x39450E0
	private void OnPlayerTrainingZoneChange(uint param0, uint param1) { }

	// RVA: 0x3945204 Offset: 0x3945204 VA: 0x3945204
	private void OnPlayerTokenChanged(UiHudTokenPlayerInfoChangedContext param) { }

	// RVA: 0x394530C Offset: 0x394530C VA: 0x394530C
	private void On3PInventoryChange(UiInv3pInventoryItemCountChangeContext ctx) { }

	// RVA: 0x393D10C Offset: 0x393D10C VA: 0x393D10C
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x394548C Offset: 0x394548C VA: 0x394548C
	private void OnADS1v1Countdown(UiAdsShow1v1CountdownContext ctx) { }

	// RVA: 0x3945AE0 Offset: 0x3945AE0 VA: 0x3945AE0
	private void OnADS1v1Selected(uint id) { }

	// RVA: 0x3945D5C Offset: 0x3945D5C VA: 0x3945D5C
	private void OnADSPlayerWin(UiAdsShowBonusCountdownContext ctx) { }

	// RVA: 0x394626C Offset: 0x394626C VA: 0x394626C
	private void OnLocalPlayerOnHandWeaponChange() { }

	// RVA: 0x3946568 Offset: 0x3946568 VA: 0x3946568
	private void OnPlayerBeKing(uint playerId, bool show) { }

	// RVA: 0x39466EC Offset: 0x39466EC VA: 0x39466EC
	private void OnRefreshSFRoleplayRole(uint playerId) { }

	// RVA: 0x3946804 Offset: 0x3946804 VA: 0x3946804
	private void OnRefreshInGulag(uint playerId) { }

	// RVA: 0x394691C Offset: 0x394691C VA: 0x394691C
	public bool PlayReviveBoxHighlightUIFX(HMGPJFPFGNN playerID, ResourceID resID) { }

	// RVA: 0x3946A84 Offset: 0x3946A84 VA: 0x3946A84
	private void OnChangeTeam(Player.PNMKAFJOPBC evt) { }

	// RVA: 0x39471B4 Offset: 0x39471B4 VA: 0x39471B4
	private GameObject GetActualCenteredObject(UICenterOnChild centerOnChild) { }

	// RVA: 0x393CC08 Offset: 0x393CC08 VA: 0x393CC08
	private void RefreshLandingFightProtection() { }

	// RVA: 0x3947454 Offset: 0x3947454 VA: 0x3947454
	private void OnLandingFightProtectionInfoChanged(GEvent evt) { }

	// RVA: 0x3947E0C Offset: 0x3947E0C VA: 0x3947E0C
	private void RecordLandingFightReviveHud(Player.GJADLKKNMAA protectionEvt, bool hasTeammates, int itemSlots, int visibleSlots) { }

	// RVA: 0x393AB70 Offset: 0x393AB70 VA: 0x393AB70
	private void FinishLandingFightReviveHudLog() { }

	// RVA: 0x3948258 Offset: 0x3948258 VA: 0x3948258
	private void OnPlayerBeRescuredDataChanged(RescueContext ctx) { }

	// RVA: 0x394837C Offset: 0x394837C VA: 0x394837C
	private void OnPlayerUsingRescureZoneDataChanged(ShowRescurezoneprocessContext ctx) { }

	// RVA: 0x39484A0 Offset: 0x39484A0 VA: 0x39484A0
	private void OnPlayerPacemakerStatusChange(uint playerID) { }

	// RVA: 0x39485BC Offset: 0x39485BC VA: 0x39485BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39486E4 Offset: 0x39486E4 VA: 0x39486E4
	private void <OnUIReInit>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x3948790 Offset: 0x3948790 VA: 0x3948790
	private void <OnADSPlayerWin>b__102_0() { }

	// RVA: 0x39488E8 Offset: 0x39488E8 VA: 0x39488E8
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x39488F0 Offset: 0x39488F0 VA: 0x39488F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39488F8 Offset: 0x39488F8 VA: 0x39488F8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3948900 Offset: 0x3948900 VA: 0x3948900
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3948908 Offset: 0x3948908 VA: 0x3948908
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3948910 Offset: 0x3948910 VA: 0x3948910
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3948918 Offset: 0x3948918 VA: 0x3948918
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22116
{

	// Fields
	public static readonly UIHudTeammatesInfoController.<>c <>9; // 0x0
	public static Comparison<MatchTeam.FFHIKBLJNPL> <>9__44_0; // 0x8
	public static Comparison<UIHudTeammateItem> <>9__90_0; // 0x10
	public static Comparison<UIHudTeammateItem> <>9__91_0; // 0x18
	public static Predicate<UIHudTeammateItem> <>9__91_1; // 0x20
	public static Comparison<MatchTeam.FFHIKBLJNPL> <>9__108_0; // 0x28

	// Methods

	// RVA: 0x3948920 Offset: 0x3948920 VA: 0x3948920
	private static void .cctor() { }

	// RVA: 0x3948984 Offset: 0x3948984 VA: 0x3948984
	public void .ctor() { }

	// RVA: 0x394898C Offset: 0x394898C VA: 0x394898C
	internal int <RefreshTeammates>b__44_0(MatchTeam.FFHIKBLJNPL a, MatchTeam.FFHIKBLJNPL b) { }

	// RVA: 0x39489C8 Offset: 0x39489C8 VA: 0x39489C8
	internal int <Repositon>b__90_0(UIHudTeammateItem a, UIHudTeammateItem b) { }

	// RVA: 0x3948A04 Offset: 0x3948A04 VA: 0x3948A04
	internal int <FitReposition>b__91_0(UIHudTeammateItem a, UIHudTeammateItem b) { }

	// RVA: 0x3948B1C Offset: 0x3948B1C VA: 0x3948B1C
	internal bool <FitReposition>b__91_1(UIHudTeammateItem e) { }

	// RVA: 0x3948BD4 Offset: 0x3948BD4 VA: 0x3948BD4
	internal int <OnChangeTeam>b__108_0(MatchTeam.FFHIKBLJNPL a, MatchTeam.FFHIKBLJNPL b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTeammatesDelayEnumerator>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22117
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTeammatesInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3948C10 Offset: 0x3948C10 VA: 0x3948C10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3948C3C Offset: 0x3948C3C VA: 0x3948C3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3948C40 Offset: 0x3948C40 VA: 0x3948C40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3948CDC Offset: 0x3948CDC VA: 0x3948CDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3948CE4 Offset: 0x3948CE4 VA: 0x3948CE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3948D24 Offset: 0x3948D24 VA: 0x3948D24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
