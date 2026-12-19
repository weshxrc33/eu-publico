// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyLWObserveNavigationController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17462
{

	// Fields
	private UILobbyLWObserveNavigationView m_View; // 0x128
	private UIHudFightClubMatchInfoController m_MatchInfoCtrl; // 0x130
	private HMGPJFPFGNN m_TargetPlayerID; // 0x138
	private bool m_HasRequestedAddFriend; // 0x150
	private const string QuitLabelLocKey = "T_48_ZZ_HC_QUIT";

	// Methods

	// RVA: 0x226E988 Offset: 0x226E988 VA: 0x226E988
	public static ResourceID GetResourceID() { }

	// RVA: 0x226EA3C Offset: 0x226EA3C VA: 0x226EA3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x226F164 Offset: 0x226F164 VA: 0x226F164 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x226F2D4 Offset: 0x226F2D4 VA: 0x226F2D4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x226F0F4 Offset: 0x226F0F4 VA: 0x226F0F4
	public void RefreshNavigation() { }

	// RVA: 0x226EE84 Offset: 0x226EE84 VA: 0x226EE84
	private void CreateScoreboardChild() { }

	// RVA: 0x226F364 Offset: 0x226F364 VA: 0x226F364
	public void RefreshScoreboard() { }

	// RVA: 0x226F1D0 Offset: 0x226F1D0 VA: 0x226F1D0
	private void OnCloseBtnClick() { }

	// RVA: 0x226FC38 Offset: 0x226FC38 VA: 0x226FC38
	private void OnSwitchBtnClick() { }

	// RVA: 0x226FD4C Offset: 0x226FD4C VA: 0x226FD4C
	private Player GetSpectatorTargetPlayer() { }

	// RVA: 0x226F5C4 Offset: 0x226F5C4 VA: 0x226F5C4
	private void RefreshTargetPlayer() { }

	// RVA: 0x226FF5C Offset: 0x226FF5C VA: 0x226FF5C
	private void ClearTargetPlayerInfo() { }

	// RVA: 0x226F8D4 Offset: 0x226F8D4 VA: 0x226F8D4
	private void RefreshTargetBg() { }

	// RVA: 0x227013C Offset: 0x227013C VA: 0x227013C
	private void RefreshTargetPlayerBtns(Player player) { }

	// RVA: 0x22705AC Offset: 0x22705AC VA: 0x22705AC
	private void OnAddFriendBtnClick() { }

	// RVA: 0x22707F8 Offset: 0x22707F8 VA: 0x22707F8
	private void OnAntihackBtnClick() { }

	// RVA: 0x2270D8C Offset: 0x2270D8C VA: 0x2270D8C
	private bool HasReportedPlayer(ulong userID) { }

	// RVA: 0x2270ED4 Offset: 0x2270ED4 VA: 0x2270ED4
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x226FB20 Offset: 0x226FB20 VA: 0x226FB20
	private void RefreshOperateBtns() { }

	// RVA: 0x22703F0 Offset: 0x22703F0 VA: 0x22703F0
	private bool TryGetLobbyLWObserveBattleInfo(out EIMAALJNGEE.KBACJLFHOCF battleInfo) { }

	// RVA: 0x2270FE8 Offset: 0x2270FE8 VA: 0x2270FE8
	private void RefreshQuitLabel(bool isResult, EIMAALJNGEE.KBACJLFHOCF battleInfo) { }

	// RVA: 0x227141C Offset: 0x227141C VA: 0x227141C Slot: 78
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22714A8 Offset: 0x22714A8 VA: 0x22714A8 Slot: 77
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2271574 Offset: 0x2271574 VA: 0x2271574
	public void .ctor() { }

	// RVA: 0x2271630 Offset: 0x2271630 VA: 0x2271630
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2271638 Offset: 0x2271638 VA: 0x2271638
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2271640 Offset: 0x2271640 VA: 0x2271640
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}
