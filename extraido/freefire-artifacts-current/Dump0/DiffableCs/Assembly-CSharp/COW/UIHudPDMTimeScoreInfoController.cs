// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudPDMTimeScoreInfoController : UIBaseController // TypeDefIndex: 18185
{

	// Fields
	private UIHudPDMTimeScoreInfoView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private bool m_IsShowVfx; // 0xC0
	protected MutableString m_RankLabelTextBuilder; // 0xC8

	// Methods

	// RVA: 0x26731B0 Offset: 0x26731B0 VA: 0x26731B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x267325C Offset: 0x267325C VA: 0x267325C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2673798 Offset: 0x2673798 VA: 0x2673798
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x2673888 Offset: 0x2673888 VA: 0x2673888
	private void OnPhaseTimeChange(UiMatchPhaseTimeChangeContext ctx) { }

	// RVA: 0x2673A80 Offset: 0x2673A80 VA: 0x2673A80
	private void Update() { }

	// RVA: 0x2673AE8 Offset: 0x2673AE8 VA: 0x2673AE8
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x2673B58 Offset: 0x2673B58 VA: 0x2673B58
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x2673C44 Offset: 0x2673C44 VA: 0x2673C44
	private void OnLocalPlayerSetRank(uint data) { }

	// RVA: 0x2673DFC Offset: 0x2673DFC VA: 0x2673DFC
	private void OnFirstPlacePlayerSetKillCnt(int data) { }

	// RVA: 0x2673E6C Offset: 0x2673E6C VA: 0x2673E6C
	private void OnShowGuide(int value) { }

	// RVA: 0x2673F94 Offset: 0x2673F94 VA: 0x2673F94
	protected void OnTargetScoreChange(UiGameTargetscoreChangeContext data) { }

	// RVA: 0x2674140 Offset: 0x2674140 VA: 0x2674140
	public void ShowOvertimeVFX() { }

	// RVA: 0x26743B4 Offset: 0x26743B4 VA: 0x26743B4
	public void .ctor() { }

	// RVA: 0x2674474 Offset: 0x2674474 VA: 0x2674474
	public void <>iFixBaseProxy_OnUIInit() { }
}
