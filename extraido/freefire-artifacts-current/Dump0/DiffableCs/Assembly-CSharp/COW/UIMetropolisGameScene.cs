// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIMetropolisGameScene : UIUGCCommonInGameScene // TypeDefIndex: 27716
{

	// Fields
	private UIHudMetropolisOptionController m_HudOption; // 0x1190
	private UIHudMetropolisChooseFactionController m_HudChooseFaction; // 0x1198
	private UIHudMetropolisVehicleStoreController m_HudVehicleStore; // 0x11A0
	private UIHudMetropolisWeaponStoreController m_HudWeaponStore; // 0x11A8
	private UIHudMetropolisLeaderBoardController m_HudRankingList; // 0x11B0
	private UIHudMetropolisMessageController m_HudMessage; // 0x11B8
	private UIHudMetropolisChatController m_HudChat; // 0x11C0
	private UIHudMetropolisMissionController m_HudMission; // 0x11C8
	private UIHudMetropolisNotificationController m_HudNotification; // 0x11D0
	private UIHudMetropolisLotteryDrawController m_HudLotteryDraw; // 0x11D8
	private UIHudMetropolisMapAreaController m_HudMapArea; // 0x11E0
	private UIHudMetropolisGuideController m_HudGuide; // 0x11E8
	private UIHudMetropolisMapMarkController m_HudMapMark; // 0x11F0
	private UIHudMetropolisRemainingController m_HudRemaining; // 0x11F8
	private UIHudMetropolisInGameShopController m_UIShop; // 0x1200
	private UIHudMetropolisMiniGameGymController m_UIMiniGameGym; // 0x1208
	private UIHudMetropolisTokenFlyController m_TokenAnimUI; // 0x1210
	private UIHudMetropolisCoinController m_CoinUI; // 0x1218
	private UIHudMetropolisAreaInfoController m_AreaInfoUI; // 0x1220
	private Dictionary<HMGPJFPFGNN, UIHudMetropolisHPController> m_HPControllers; // 0x1228
	private UIModelMetropolis m_ModelMetropolis; // 0x1230

	// Methods

	// RVA: 0x4F03444 Offset: 0x4F03444 VA: 0x4F03444 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F03FD4 Offset: 0x4F03FD4 VA: 0x4F03FD4 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4F04B64 Offset: 0x4F04B64 VA: 0x4F04B64 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F04C40 Offset: 0x4F04C40 VA: 0x4F04C40 Slot: 37
	protected override void OnHudSettingChanged() { }

	// RVA: 0x4F04CAC Offset: 0x4F04CAC VA: 0x4F04CAC
	private void UpdateHudPosition() { }

	// RVA: 0x4F04EB0 Offset: 0x4F04EB0 VA: 0x4F04EB0
	private Transform GetCtrlParentTrans(UIBaseController controller) { }

	// RVA: 0x4F05040 Offset: 0x4F05040 VA: 0x4F05040 Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F050A0 Offset: 0x4F050A0 VA: 0x4F050A0 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F05100 Offset: 0x4F05100 VA: 0x4F05100 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F051C8 Offset: 0x4F051C8 VA: 0x4F051C8 Slot: 41
	protected override void OnPlayerFactionChanged(Player ctx) { }

	// RVA: 0x4F05590 Offset: 0x4F05590 VA: 0x4F05590 Slot: 39
	protected override void OnHandleLocalPlayerHitOther(HMGPJFPFGNN damager, HMGPJFPFGNN target) { }

	// RVA: 0x4F05D70 Offset: 0x4F05D70 VA: 0x4F05D70 Slot: 74
	protected override bool ShowTeammateInfo() { }

	// RVA: 0x4F05DCC Offset: 0x4F05DCC VA: 0x4F05DCC Slot: 87
	protected override void OnPreOpenMatchResult() { }

	// RVA: 0x4F05ED0 Offset: 0x4F05ED0 VA: 0x4F05ED0
	private void OnMetropolisAreaLocalPlayerEnter(UiMetropolisAreaLocalplayerEnterContext ctx) { }

	// RVA: 0x4F063D8 Offset: 0x4F063D8 VA: 0x4F063D8
	private void OnMetropolisAreaCountChange(uint areaid, uint playerCount) { }

	// RVA: 0x4F064EC Offset: 0x4F064EC VA: 0x4F064EC
	private void OnHandleFactionMessage(GEvent data) { }

	// RVA: 0x4F066AC Offset: 0x4F066AC VA: 0x4F066AC
	private void OnHandlePlayerMessage(GEvent data) { }

	// RVA: 0x4F067FC Offset: 0x4F067FC VA: 0x4F067FC
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x4F068F8 Offset: 0x4F068F8 VA: 0x4F068F8
	private void OnShowCountDown(UiHudTrainingShowcountdownContext ctx) { }

	// RVA: 0x4F06D3C Offset: 0x4F06D3C VA: 0x4F06D3C
	private void OnShowChangeFaction() { }

	// RVA: 0x4F07054 Offset: 0x4F07054 VA: 0x4F07054
	private void OnShowRankingList() { }

	// RVA: 0x4F0712C Offset: 0x4F0712C VA: 0x4F0712C
	private void OnShowMetropolisMission() { }

	// RVA: 0x4F07204 Offset: 0x4F07204 VA: 0x4F07204
	private void OnPlayerHpChanged(GEvent data) { }

	// RVA: 0x4F0754C Offset: 0x4F0754C VA: 0x4F0754C
	private void OnMetropolisTrackArea() { }

	// RVA: 0x4F07FA4 Offset: 0x4F07FA4 VA: 0x4F07FA4
	private void OnMetropolisTrackPosition(UiMetropolisTrackPositionContext data) { }

	// RVA: 0x4F080FC Offset: 0x4F080FC VA: 0x4F080FC
	private void OnShowChat() { }

	// RVA: 0x4F08328 Offset: 0x4F08328 VA: 0x4F08328
	protected void OnShowMetropolisShop(int shopType) { }

	// RVA: 0x4F08604 Offset: 0x4F08604 VA: 0x4F08604
	protected void OnShowInGameShop(bool show) { }

	// RVA: 0x4F08860 Offset: 0x4F08860 VA: 0x4F08860
	private void OnEnableBigMap(GEvent eventData) { }

	// RVA: 0x4F08B08 Offset: 0x4F08B08 VA: 0x4F08B08
	private void OnDisableBigMap(bool param) { }

	// RVA: 0x4F08CEC Offset: 0x4F08CEC VA: 0x4F08CEC
	private void OnShowTokenFly(UiMetropolisTokenFiyContext param) { }

	// RVA: 0x4F09030 Offset: 0x4F09030 VA: 0x4F09030
	private void OnMetropolisAreaStateChange(uint areaid, uint id1) { }

	// RVA: 0x4F091AC Offset: 0x4F091AC VA: 0x4F091AC
	private void OnMetropolisAreaStateEndTimeChange(uint areaid) { }

	// RVA: 0x4F09320 Offset: 0x4F09320 VA: 0x4F09320
	private void OnHandleSyncMiniGameGym(UiMetropolisSyncMiniGameGymContext ctx) { }

	// RVA: 0x4F07CA8 Offset: 0x4F07CA8 VA: 0x4F07CA8
	private void TrackPosition(Vector3 pos) { }

	// RVA: 0x4F07DE8 Offset: 0x4F07DE8 VA: 0x4F07DE8
	private void ShowTrackNoticeEffect() { }

	// RVA: 0x4F07E50 Offset: 0x4F07E50 VA: 0x4F07E50
	private void ShowMapAreaNoticeEffect(uint areaID) { }

	// RVA: 0x4F05814 Offset: 0x4F05814 VA: 0x4F05814
	private UIHudMetropolisHPController GetHpCtrl(HMGPJFPFGNN playerID) { }

	// RVA: 0x4F06E14 Offset: 0x4F06E14 VA: 0x4F06E14
	private void HideAllMetropolisNormalUI() { }

	// RVA: 0x4F0626C Offset: 0x4F0626C VA: 0x4F0626C
	private void HideMetropolisAreaUI() { }

	// RVA: 0x4F09954 Offset: 0x4F09954 VA: 0x4F09954
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F099E4 Offset: 0x4F099E4 VA: 0x4F099E4
	private IEnumerator <>n__0() { }

	// RVA: 0x4F099EC Offset: 0x4F099EC VA: 0x4F099EC
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F099F4 Offset: 0x4F099F4 VA: 0x4F099F4
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F099FC Offset: 0x4F099FC VA: 0x4F099FC
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F09A04 Offset: 0x4F09A04 VA: 0x4F09A04
	public void <>iFixBaseProxy_OnHudSettingChanged() { }

	// RVA: 0x4F09A0C Offset: 0x4F09A0C VA: 0x4F09A0C
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F09A14 Offset: 0x4F09A14 VA: 0x4F09A14
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F09A1C Offset: 0x4F09A1C VA: 0x4F09A1C
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4F09A24 Offset: 0x4F09A24 VA: 0x4F09A24
	public void <>iFixBaseProxy_OnPlayerFactionChanged(Player P0) { }

	// RVA: 0x4F09A2C Offset: 0x4F09A2C VA: 0x4F09A2C
	public void <>iFixBaseProxy_OnHandleLocalPlayerHitOther(HMGPJFPFGNN P0, HMGPJFPFGNN P1) { }

	// RVA: 0x4F09A74 Offset: 0x4F09A74 VA: 0x4F09A74
	public bool <>iFixBaseProxy_ShowTeammateInfo() { }

	// RVA: 0x4F09A7C Offset: 0x4F09A7C VA: 0x4F09A7C
	public void <>iFixBaseProxy_OnPreOpenMatchResult() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27715
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMetropolisGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F04C14 Offset: 0x4F04C14 VA: 0x4F04C14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F09A84 Offset: 0x4F09A84 VA: 0x4F09A84 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F09A88 Offset: 0x4F09A88 VA: 0x4F09A88 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F0A65C Offset: 0x4F0A65C VA: 0x4F0A65C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F0A664 Offset: 0x4F0A664 VA: 0x4F0A664 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F0A6A4 Offset: 0x4F0A6A4 VA: 0x4F0A6A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
