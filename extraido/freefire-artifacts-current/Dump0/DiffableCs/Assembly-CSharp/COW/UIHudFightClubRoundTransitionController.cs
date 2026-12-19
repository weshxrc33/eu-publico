// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFightClubRoundTransitionController : UIBaseController // TypeDefIndex: 16292
{

	// Fields
	private UIHudRoundTransitionView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private HAGOLHAANIE mGame; // 0xC0
	private int m_ScoreCached; // 0xC8
	private float m_Time; // 0xCC
	private float m_ScoreAnimTime; // 0xD0
	private bool m_ScoreAnimTick; // 0xD4
	private bool m_ShowVicotry; // 0xD5

	// Methods

	// RVA: 0x1D087DC Offset: 0x1D087DC VA: 0x1D087DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D08880 Offset: 0x1D08880 VA: 0x1D08880 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D09354 Offset: 0x1D09354 VA: 0x1D09354 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1D098D0 Offset: 0x1D098D0 VA: 0x1D098D0
	private void SetFeedbackView() { }

	// RVA: 0x1D09AA0 Offset: 0x1D09AA0 VA: 0x1D09AA0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D0A0E4 Offset: 0x1D0A0E4 VA: 0x1D0A0E4
	private void HideVicotryRoot() { }

	// RVA: 0x1D0A260 Offset: 0x1D0A260 VA: 0x1D0A260
	private void Update() { }

	// RVA: 0x1D09E5C Offset: 0x1D09E5C VA: 0x1D09E5C
	private void SetUIData() { }

	// RVA: 0x1D0A75C Offset: 0x1D0A75C VA: 0x1D0A75C
	private void OnScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x1D0A424 Offset: 0x1D0A424 VA: 0x1D0A424
	private void ShowScores() { }

	// RVA: 0x1D0A204 Offset: 0x1D0A204 VA: 0x1D0A204
	private void ResetScoreAnimation() { }

	// RVA: 0x1D0A8AC Offset: 0x1D0A8AC VA: 0x1D0A8AC
	private void OnLocalPlayerJoin() { }

	// RVA: 0x1D0923C Offset: 0x1D0923C VA: 0x1D0923C
	private void OnFactionIDChanged(int value) { }

	// RVA: 0x1D0A900 Offset: 0x1D0A900 VA: 0x1D0A900
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D0B118 Offset: 0x1D0B118 VA: 0x1D0B118
	private void OnMatchPoint() { }

	// RVA: 0x1D0AC40 Offset: 0x1D0AC40 VA: 0x1D0AC40
	private void RefreshMatchPointNode() { }

	// RVA: 0x1D0B170 Offset: 0x1D0B170 VA: 0x1D0B170
	private void OnAnimEventGridReposition() { }

	// RVA: 0x1D0B1E8 Offset: 0x1D0B1E8 VA: 0x1D0B1E8
	private void OnAnimEventShowMatchPoint() { }

	// RVA: 0x1D0B388 Offset: 0x1D0B388 VA: 0x1D0B388
	private void OnAnimEventShowLastRound() { }

	// RVA: 0x1D0B5F0 Offset: 0x1D0B5F0 VA: 0x1D0B5F0
	private void OnTransitionAppear() { }

	// RVA: 0x1D0B6F8 Offset: 0x1D0B6F8 VA: 0x1D0B6F8
	private void OnGameZoneIndexChanged(UiSafezoneChangedContext ctx) { }

	// RVA: 0x1D0B9B4 Offset: 0x1D0B9B4 VA: 0x1D0B9B4
	public void .ctor() { }

	// RVA: 0x1D0BA3C Offset: 0x1D0BA3C VA: 0x1D0BA3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D0BA44 Offset: 0x1D0BA44 VA: 0x1D0BA44
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1D0BA4C Offset: 0x1D0BA4C VA: 0x1D0BA4C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
