// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRReviveCountdownController : UIBaseController // TypeDefIndex: 16910
{

	// Fields
	private const string PlayerReviveTipsLocKey = "T_55_PD_HEXBR_RESPAWN_TIPS_1";
	private const string AreaReviveTipsLocKey = "T_55_PD_HEXBR_RESPAWN_TIPS02";
	private const float MinAreaReviveCountdownSec = 1;
	private const float PlayerReviveLastSecondsTriggerSec = 6;
	private UIHUDHEXBRReviveCountdownView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private UIHUDHEXBRReviveCountdownController.ECountdownType m_CountdownType; // 0xC0
	private bool m_WaitingPlayerRevive; // 0xC4
	private bool m_CanShowPlayerReviveLastSeconds; // 0xC5
	private bool m_ShowingPlayerReviveLastSeconds; // 0xC6
	private uint m_ShowAreaCountdownDelayCallID; // 0xC8

	// Methods

	// RVA: 0x1FA7FCC Offset: 0x1FA7FCC VA: 0x1FA7FCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FA8080 Offset: 0x1FA8080 VA: 0x1FA8080 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FA8374 Offset: 0x1FA8374 VA: 0x1FA8374 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1FA875C Offset: 0x1FA875C VA: 0x1FA875C
	public void SetPlayerReviveCountdown(float leftTimeSec) { }

	// RVA: 0x1FA8BA8 Offset: 0x1FA8BA8 VA: 0x1FA8BA8
	public void RefreshAreaReviveCountdown() { }

	// RVA: 0x1FA8C10 Offset: 0x1FA8C10 VA: 0x1FA8C10
	private void ScheduleAreaReviveCountdown() { }

	// RVA: 0x1FA8D74 Offset: 0x1FA8D74 VA: 0x1FA8D74
	private void RefreshCountdown() { }

	// RVA: 0x1FA8EAC Offset: 0x1FA8EAC VA: 0x1FA8EAC
	private bool TryGetAreaReviveCountdownData(out float leftTimeSec, out int showTimeSec) { }

	// RVA: 0x1FA8800 Offset: 0x1FA8800 VA: 0x1FA8800
	private void ShowCountdown(UIHUDHEXBRReviveCountdownController.ECountdownType countdownType, float leftTimeSec) { }

	// RVA: 0x1FA9168 Offset: 0x1FA9168 VA: 0x1FA9168
	private void ShowCountdownUI() { }

	// RVA: 0x1FA9038 Offset: 0x1FA9038 VA: 0x1FA9038
	private void HideCountdownUI() { }

	// RVA: 0x1FA8648 Offset: 0x1FA8648 VA: 0x1FA8648
	private void SetSafeZoneInfoVisible(bool visible) { }

	// RVA: 0x1FA90B0 Offset: 0x1FA90B0 VA: 0x1FA90B0
	private float GetAreaReviveLeftTimeSec() { }

	// RVA: 0x1FA936C Offset: 0x1FA936C VA: 0x1FA936C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x1FA9410 Offset: 0x1FA9410 VA: 0x1FA9410
	private void OnReviveZoneChanged() { }

	// RVA: 0x1FA94A0 Offset: 0x1FA94A0 VA: 0x1FA94A0
	private void OnMatchEnd() { }

	// RVA: 0x1FA955C Offset: 0x1FA955C VA: 0x1FA955C
	private void OnCountdownFinished() { }

	// RVA: 0x1FA91E0 Offset: 0x1FA91E0 VA: 0x1FA91E0
	private void RefreshPlayerReviveLastSeconds() { }

	// RVA: 0x1FA84B8 Offset: 0x1FA84B8 VA: 0x1FA84B8
	private void HidePlayerReviveLastSeconds() { }

	// RVA: 0x1FA85C0 Offset: 0x1FA85C0 VA: 0x1FA85C0
	private void ClearCountdown() { }

	// RVA: 0x1FA83FC Offset: 0x1FA83FC VA: 0x1FA83FC
	private void CancelShowAreaCountdownDelayCall() { }

	// RVA: 0x1FA9604 Offset: 0x1FA9604 VA: 0x1FA9604
	private void Update() { }

	// RVA: 0x1FA96DC Offset: 0x1FA96DC VA: 0x1FA96DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1FA9764 Offset: 0x1FA9764 VA: 0x1FA9764
	private void <ScheduleAreaReviveCountdown>b__17_0() { }

	// RVA: 0x1FA976C Offset: 0x1FA976C VA: 0x1FA976C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FA9774 Offset: 0x1FA9774 VA: 0x1FA9774
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECountdownType // TypeDefIndex: 16909
{

	// Fields
	public int value__; // 0x0
	public const UIHUDHEXBRReviveCountdownController.ECountdownType None = 0;
	public const UIHUDHEXBRReviveCountdownController.ECountdownType PlayerRevive = 1;
	public const UIHUDHEXBRReviveCountdownController.ECountdownType AreaRevive = 2;
}
