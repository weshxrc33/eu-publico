// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudDGGProgressBarController : UIBaseController // TypeDefIndex: 21321
{

	// Fields
	protected UIHudDGGProgressBarView m_View; // 0xB0
	protected int m_WinScore; // 0xB8
	protected int m_WinTime; // 0xBC
	private int m_MatchEndTime; // 0xC0
	private int m_CurLeftTime; // 0xC4
	private StringBuilder m_Timer; // 0xC8
	protected int m_MyScore; // 0xD0
	private int m_LeadingTeamID; // 0xD4
	protected int m_LeadingScore; // 0xD8
	protected int m_2ndScore; // 0xDC
	private int m_1stDepth; // 0xE0
	private int m_2ndDepth; // 0xE4

	// Methods

	// RVA: 0x34CEF70 Offset: 0x34CEF70 VA: 0x34CEF70
	public static ResourceID GetResourceID() { }

	// RVA: 0x34CF01C Offset: 0x34CF01C VA: 0x34CF01C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34CF6C4 Offset: 0x34CF6C4 VA: 0x34CF6C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34CFBBC Offset: 0x34CFBBC VA: 0x34CFBBC
	private void OnScoreChange(PlayerScoreChangedContext ctx) { }

	// RVA: 0x34CFEF4 Offset: 0x34CFEF4 VA: 0x34CFEF4
	private void OnLeadingTeamIDChange(int value) { }

	// RVA: 0x34CFF60 Offset: 0x34CFF60 VA: 0x34CFF60
	private void OnLeadingScoreChange(int value) { }

	// RVA: 0x34CFFCC Offset: 0x34CFFCC VA: 0x34CFFCC
	private void On2ndTeamIDChange(int value) { }

	// RVA: 0x34D0034 Offset: 0x34D0034 VA: 0x34D0034
	private void On2ndScoreChange(int value) { }

	// RVA: 0x34D00A0 Offset: 0x34D00A0 VA: 0x34D00A0
	public void OnFirstSecondInfoChange(int firstTeamdID, int firstScore, int secondTeamID, int secondScore) { }

	// RVA: 0x34D0140 Offset: 0x34D0140 VA: 0x34D0140
	public void OnWinScoreChange(int value) { }

	// RVA: 0x34D01A8 Offset: 0x34D01A8 VA: 0x34D01A8
	private void OnWinTimeChange(int value) { }

	// RVA: 0x34D0210 Offset: 0x34D0210 VA: 0x34D0210
	private void OnShowScoreTutorial() { }

	// RVA: 0x34D0358 Offset: 0x34D0358 VA: 0x34D0358
	public void OnMatchEndTimeChange(int value) { }

	// RVA: 0x34D03C0 Offset: 0x34D03C0 VA: 0x34D03C0
	private void OnStartMatchEndShow() { }

	// RVA: 0x34CFD44 Offset: 0x34CFD44 VA: 0x34CFD44
	private void UpdateBar() { }

	// RVA: 0x34D0424 Offset: 0x34D0424 VA: 0x34D0424 Slot: 56
	protected virtual void UpdateBarDetail(bool isLocalLeading) { }

	// RVA: 0x34D09AC Offset: 0x34D09AC VA: 0x34D09AC
	private void Update() { }

	// RVA: 0x34D0C88 Offset: 0x34D0C88 VA: 0x34D0C88
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34D0D18 Offset: 0x34D0D18 VA: 0x34D0D18
	private void <OnShowScoreTutorial>b__23_0() { }

	// RVA: 0x34D0DCC Offset: 0x34D0DCC VA: 0x34D0DCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34D0DD4 Offset: 0x34D0DD4 VA: 0x34D0DD4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
