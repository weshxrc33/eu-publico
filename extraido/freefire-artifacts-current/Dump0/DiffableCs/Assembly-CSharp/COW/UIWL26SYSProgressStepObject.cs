// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSProgressStepObject // TypeDefIndex: 15564
{

	// Fields
	private const float STEP_UIFX_DURATION = 0.2;
	private const float COMPLETE_UIFX_DURATION = 2;
	private const float LAP_RESET_DELAY = 0.5;
	private readonly WL26SYSProgressStepView m_View; // 0x10
	private readonly UIModelWL26SYS.IWL26SYSContext m_Context; // 0x18
	private readonly List<UIWL26SYSProgressStepGoObject> m_StepObjects; // 0x20
	private int m_StartIndex; // 0x28
	private int m_CurrentIndex; // 0x2C
	private int m_PendingCollapsedIndex; // 0x30
	private uint m_LapResetDelayKey; // 0x34
	private bool m_IsLapResetPending; // 0x38

	// Methods

	// RVA: 0x1A03DF0 Offset: 0x1A03DF0 VA: 0x1A03DF0
	public void .ctor(WL26SYSProgressStepView view, UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x1A03EBC Offset: 0x1A03EBC VA: 0x1A03EBC
	public void Reset(UIModelWL26SYS.WL26SYSBoardMap boardMap) { }

	// RVA: 0x1A04BD8 Offset: 0x1A04BD8 VA: 0x1A04BD8
	public void Reach(int gridIndex) { }

	// RVA: 0x1A054D0 Offset: 0x1A054D0 VA: 0x1A054D0
	public void SetCollapsed(int gridIndex) { }

	// RVA: 0x1A05598 Offset: 0x1A05598 VA: 0x1A05598
	public void LeaveCurrentGrid() { }

	// RVA: 0x1A042E8 Offset: 0x1A042E8 VA: 0x1A042E8
	public void Destroy() { }

	// RVA: 0x1A043F8 Offset: 0x1A043F8 VA: 0x1A043F8
	private void CreateStepObjects(int stepCount) { }

	// RVA: 0x1A0575C Offset: 0x1A0575C VA: 0x1A0575C
	private float GetStepAngle(int index, int count) { }

	// RVA: 0x1A05890 Offset: 0x1A05890 VA: 0x1A05890
	private Vector3 GetStepLocalPosition(float angle) { }

	// RVA: 0x1A05A58 Offset: 0x1A05A58 VA: 0x1A05A58
	private float GetStartAngle() { }

	// RVA: 0x1A049D0 Offset: 0x1A049D0 VA: 0x1A049D0
	private void RestoreCurrentLapProgress(int currentIndex) { }

	// RVA: 0x1A05AE4 Offset: 0x1A05AE4 VA: 0x1A05AE4
	private int GetNextIndex(int index) { }

	// RVA: 0x1A04D08 Offset: 0x1A04D08 VA: 0x1A04D08
	private UIWL26SYSProgressStepGoObject GetStepObject(int gridIndex) { }

	// RVA: 0x1A05B84 Offset: 0x1A05B84 VA: 0x1A05B84
	private void ResetForNewLap() { }

	// RVA: 0x1A052F8 Offset: 0x1A052F8 VA: 0x1A052F8
	private void ScheduleLapReset() { }

	// RVA: 0x1A04DD8 Offset: 0x1A04DD8 VA: 0x1A04DD8
	private void ApplyPendingLapReset() { }

	// RVA: 0x1A04230 Offset: 0x1A04230 VA: 0x1A04230
	private void CancelPendingLapReset() { }

	// RVA: 0x1A04EAC Offset: 0x1A04EAC VA: 0x1A04EAC
	private void PlayStepUIFX(UIWL26SYSProgressStepGoObject stepObject, bool isStart) { }

	// RVA: 0x1A05098 Offset: 0x1A05098 VA: 0x1A05098
	private void PlayCompleteUIFX(UIWL26SYSProgressStepGoObject stepObject) { }

	[CompilerGenerated]
	// RVA: 0x1A05DE8 Offset: 0x1A05DE8 VA: 0x1A05DE8
	private void <ScheduleLapReset>b__25_0() { }
}
