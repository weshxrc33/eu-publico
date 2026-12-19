// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoundTransitionController : UIBaseController // TypeDefIndex: 16302
{

	// Fields
	private UIHudRoundTransitionView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private List<GameObject> m_BonusItemList; // 0xC0
	private HNKEFHNAKNL mGame; // 0xC8
	private int m_ScoreCached; // 0xD0
	private float m_Time; // 0xD4
	private bool m_ScoreAnimTick; // 0xD8
	private bool m_IsSetSelfTeamInfo; // 0xD9
	private bool m_IsSetOppoTeamInfo; // 0xDA
	private int m_LocalPlayerTeamId; // 0xDC
	private Vector3 m_DefaultBonusLableOffset; // 0xE0
	private uint m_DelayCallFeedbackIcon; // 0xEC
	private uint m_DelayCallFeedbackIconHide; // 0xF0
	private const float FEEDBACK_ICON_DEALYLONG = 1.8;
	private const float FEEDBACK_ICON_DEALY = 0.1;
	private VictoryPlayState m_PlayStatev; // 0xF4
	private bool m_ShowMedals; // 0xF8
	private uint[] m_GroupMedals; // 0x100
	private List<UIHUDFeedbackGroupItemController> m_ItemPool; // 0x108
	private List<string> feedbackItems; // 0x110
	private Color m_baseColor; // 0x118
	private UIHudFeedbackPopOverController m_PopOverCtrl; // 0x128
	private GameObject m_TreasureHuntGiftTip; // 0x130

	// Methods

	// RVA: 0x1D1147C Offset: 0x1D1147C VA: 0x1D1147C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D11520 Offset: 0x1D11520 VA: 0x1D11520 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D12A74 Offset: 0x1D12A74 VA: 0x1D12A74 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1D1323C Offset: 0x1D1323C VA: 0x1D1323C
	private void DebugLog(string msg) { }

	// RVA: 0x1D13298 Offset: 0x1D13298 VA: 0x1D13298
	private void onStackFeedbackShowHide(bool value) { }

	// RVA: 0x1D13450 Offset: 0x1D13450 VA: 0x1D13450
	private void PlayVictoryFeedback() { }

	// RVA: 0x1D13714 Offset: 0x1D13714 VA: 0x1D13714
	private void StartPlayDelay() { }

	// RVA: 0x1D13590 Offset: 0x1D13590 VA: 0x1D13590
	private void DelayShowFeedback() { }

	// RVA: 0x1D137D8 Offset: 0x1D137D8 VA: 0x1D137D8
	private void SetFeedbackView() { }

	// RVA: 0x1D13A88 Offset: 0x1D13A88 VA: 0x1D13A88 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D1435C Offset: 0x1D1435C VA: 0x1D1435C
	private void HideVicotryRoot() { }

	// RVA: 0x1D144D8 Offset: 0x1D144D8 VA: 0x1D144D8
	private void Update() { }

	// RVA: 0x1D148DC Offset: 0x1D148DC VA: 0x1D148DC
	private void OnEarnedCoinChanged(int coin) { }

	// RVA: 0x1D14108 Offset: 0x1D14108 VA: 0x1D14108
	private void SetUIData() { }

	// RVA: 0x1D149C4 Offset: 0x1D149C4 VA: 0x1D149C4
	public void SetBonusDetailsView(MCOMPNIAHBO res) { }

	// RVA: 0x1D155E4 Offset: 0x1D155E4 VA: 0x1D155E4
	private void RefreshMVPHeadSignIcon(Player mvpPlayer) { }

	// RVA: 0x1D15298 Offset: 0x1D15298 VA: 0x1D15298
	private string GetDescriptionOfBonusType(FOHACPECMEO bonusType) { }

	// RVA: 0x1D16368 Offset: 0x1D16368 VA: 0x1D16368
	private void OnScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x1D145EC Offset: 0x1D145EC VA: 0x1D145EC
	private void ShowScores() { }

	// RVA: 0x1D1447C Offset: 0x1D1447C VA: 0x1D1447C
	private void ResetScoreAnimation() { }

	// RVA: 0x1D164A8 Offset: 0x1D164A8 VA: 0x1D164A8
	private void OnLocalPlayerJoin() { }

	// RVA: 0x1D12320 Offset: 0x1D12320 VA: 0x1D12320
	private void OnFactionIDChanged(int value) { }

	// RVA: 0x1D16740 Offset: 0x1D16740 VA: 0x1D16740
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D16D0C Offset: 0x1D16D0C VA: 0x1D16D0C
	private void RfreshChangeSideNode() { }

	// RVA: 0x1D16D88 Offset: 0x1D16D88 VA: 0x1D16D88
	private void OnMatchPoint() { }

	// RVA: 0x1D169F4 Offset: 0x1D169F4 VA: 0x1D169F4
	private void RefreshMatchPointNode() { }

	// RVA: 0x1D16DE0 Offset: 0x1D16DE0 VA: 0x1D16DE0
	private void OnAnimEventGridReposition() { }

	// RVA: 0x1D16E58 Offset: 0x1D16E58 VA: 0x1D16E58
	private void OnAnimEventShowMatchPoint() { }

	// RVA: 0x1D16F68 Offset: 0x1D16F68 VA: 0x1D16F68
	private void OnAnimEventShowLastRound() { }

	// RVA: 0x1D17178 Offset: 0x1D17178 VA: 0x1D17178
	private void OnTransitionAppear() { }

	// RVA: 0x1D17280 Offset: 0x1D17280 VA: 0x1D17280
	private void OnShowRound() { }

	// RVA: 0x1D17388 Offset: 0x1D17388 VA: 0x1D17388
	private void OnGameZoneIndexChanged(UiSafezoneChangedContext ctx) { }

	// RVA: 0x1D17720 Offset: 0x1D17720 VA: 0x1D17720
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x1D17AA8 Offset: 0x1D17AA8 VA: 0x1D17AA8
	private void OnObserveredPlayerJoin(HMGPJFPFGNN playerID) { }

	// RVA: 0x1D17DF8 Offset: 0x1D17DF8 VA: 0x1D17DF8
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1D1597C Offset: 0x1D1597C VA: 0x1D1597C
	private void ShowGroupMedals(List<byte> groupMedals) { }

	// RVA: 0x1D181BC Offset: 0x1D181BC VA: 0x1D181BC
	private UIHUDFeedbackGroupItemController GetFeedBackItem() { }

	// RVA: 0x1D182A8 Offset: 0x1D182A8 VA: 0x1D182A8
	private void OnItemShow(int index) { }

	// RVA: 0x1D18424 Offset: 0x1D18424 VA: 0x1D18424
	private void OnItemFinish() { }

	// RVA: 0x1D17ED0 Offset: 0x1D17ED0 VA: 0x1D17ED0
	private void SetVictoryStyle(bool value) { }

	// RVA: 0x1D185F0 Offset: 0x1D185F0 VA: 0x1D185F0
	private void OnShowFeedbackEndIcon() { }

	// RVA: 0x1D18864 Offset: 0x1D18864 VA: 0x1D18864
	private void OnMatchEndV() { }

	// RVA: 0x1D1247C Offset: 0x1D1247C VA: 0x1D1247C
	private void RefreshUISkinChange() { }

	// RVA: 0x1D188F8 Offset: 0x1D188F8 VA: 0x1D188F8
	private void OnShowTreasureHuntGiftTip() { }

	// RVA: 0x1D18B08 Offset: 0x1D18B08 VA: 0x1D18B08
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D18C88 Offset: 0x1D18C88 VA: 0x1D18C88
	private void <DelayShowFeedback>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x1D18D74 Offset: 0x1D18D74 VA: 0x1D18D74
	private void <OnItemFinish>b__58_0() { }

	// RVA: 0x1D18E7C Offset: 0x1D18E7C VA: 0x1D18E7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D18E84 Offset: 0x1D18E84 VA: 0x1D18E84
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1D18E8C Offset: 0x1D18E8C VA: 0x1D18E8C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
