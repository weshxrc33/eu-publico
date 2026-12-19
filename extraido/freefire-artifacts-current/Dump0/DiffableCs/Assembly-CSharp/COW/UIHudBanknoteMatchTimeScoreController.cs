// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBanknoteMatchTimeScoreController : UIBaseController // TypeDefIndex: 27781
{

	// Fields
	private UIHudBanknoteMatchTimeScoreView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private UIModelMatch m_ModelMatch; // 0xC0
	private uint m_CurrentPointID; // 0xC8
	private int targetScore; // 0xCC
	private float m_LastOpenLBTime; // 0xD0
	private uint m_LocalScoreChangeCall; // 0xD4
	private uint m_OppScoreChangeCall; // 0xD8
	private const int OPEN_LB_CD = 5;
	private bool m_IsInScambleState; // 0xDC

	// Methods

	// RVA: 0x4F67300 Offset: 0x4F67300 VA: 0x4F67300
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F673AC Offset: 0x4F673AC VA: 0x4F673AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F67B4C Offset: 0x4F67B4C VA: 0x4F67B4C
	private void InitScoreUI() { }

	// RVA: 0x4F67DE0 Offset: 0x4F67DE0 VA: 0x4F67DE0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4F681B0 Offset: 0x4F681B0 VA: 0x4F681B0
	private void OnPhaseTimeChange(UiMatchPhaseTimeChangeContext ctx) { }

	// RVA: 0x4F683A8 Offset: 0x4F683A8 VA: 0x4F683A8
	private void Update() { }

	// RVA: 0x4F68410 Offset: 0x4F68410 VA: 0x4F68410
	private void OnLeaderBoardClick() { }

	// RVA: 0x4F68594 Offset: 0x4F68594 VA: 0x4F68594
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x4F689A8 Offset: 0x4F689A8 VA: 0x4F689A8
	private void OnPickupAmount(int amount) { }

	// RVA: 0x4F68B78 Offset: 0x4F68B78 VA: 0x4F68B78
	private void OnControlPointChange(uint id, int pointEndTime) { }

	// RVA: 0x4F67CF8 Offset: 0x4F67CF8 VA: 0x4F67CF8
	private void ClearUIShow() { }

	// RVA: 0x4F68F48 Offset: 0x4F68F48 VA: 0x4F68F48
	private void OnOccupateTeamChange(uint id, byte occuTeamIdx) { }

	// RVA: 0x4F69190 Offset: 0x4F69190 VA: 0x4F69190
	private void OnPhaseChange(uint id) { }

	// RVA: 0x4F6926C Offset: 0x4F6926C VA: 0x4F6926C
	private void OnRestAmountChange(int restAmount) { }

	// RVA: 0x4F69440 Offset: 0x4F69440 VA: 0x4F69440
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F694C8 Offset: 0x4F694C8 VA: 0x4F694C8
	private void <OnTeamScoreChange>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x4F69558 Offset: 0x4F69558 VA: 0x4F69558
	private void <OnTeamScoreChange>b__17_1() { }

	[CompilerGenerated]
	// RVA: 0x4F695E8 Offset: 0x4F695E8 VA: 0x4F695E8
	private void <OnPickupAmount>b__18_0() { }

	// RVA: 0x4F69678 Offset: 0x4F69678 VA: 0x4F69678
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F69680 Offset: 0x4F69680 VA: 0x4F69680
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
