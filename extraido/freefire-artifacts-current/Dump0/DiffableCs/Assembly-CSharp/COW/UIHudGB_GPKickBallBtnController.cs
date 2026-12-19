// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGB_GPKickBallBtnController : UIHudButtonBaseController // TypeDefIndex: 21418
{

	// Fields
	private UIHudGB_GPKickBallBtnView m_View; // 0xB8
	private float m_ChargeRatio; // 0xC0
	private float m_ChargeStartTime; // 0xC4
	private const float MaxChargeRatio = 1;
	private bool m_LastLineShown; // 0xC8
	private int m_ShowFrameCounter; // 0xCC
	private uint m_VFXHolder; // 0xD0
	private AudioResource m_ChargeLoopSound; // 0xD8

	// Methods

	// RVA: 0x357925C Offset: 0x357925C VA: 0x357925C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3579310 Offset: 0x3579310 VA: 0x3579310 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3579710 Offset: 0x3579710 VA: 0x3579710 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3579798 Offset: 0x3579798 VA: 0x3579798 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3579A00 Offset: 0x3579A00 VA: 0x3579A00
	private void Update() { }

	// RVA: 0x3579FF0 Offset: 0x3579FF0 VA: 0x3579FF0
	private void ShowKickFootballLine(Player localPlayer, Player targetPlayer) { }

	// RVA: 0x357A604 Offset: 0x357A604 VA: 0x357A604
	private void HideKickFootballLine() { }

	// RVA: 0x357A72C Offset: 0x357A72C VA: 0x357A72C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x357A828 Offset: 0x357A828 VA: 0x357A828 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x357AC20 Offset: 0x357AC20 VA: 0x357AC20 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x357ADA8 Offset: 0x357ADA8 VA: 0x357ADA8 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x357B048 Offset: 0x357B048 VA: 0x357B048
	private void CancelBtn() { }

	// RVA: 0x357B1D4 Offset: 0x357B1D4 VA: 0x357B1D4
	private void CancelLine(int target) { }

	// RVA: 0x357AAF0 Offset: 0x357AAF0 VA: 0x357AAF0
	private void StartChargeLoopSound() { }

	// RVA: 0x3579924 Offset: 0x3579924 VA: 0x3579924
	private void StopChargeLoopSound() { }

	// RVA: 0x357AF98 Offset: 0x357AF98 VA: 0x357AF98
	private void ResetButton() { }

	// RVA: 0x3579ED0 Offset: 0x3579ED0 VA: 0x3579ED0
	private bool CheckButtonCanShow() { }

	// RVA: 0x357B2F0 Offset: 0x357B2F0 VA: 0x357B2F0
	public void OnTreasuryTriggerChanged(bool enter) { }

	// RVA: 0x357B35C Offset: 0x357B35C VA: 0x357B35C
	public void OnVehiclTriggerChanged(bool enter) { }

	// RVA: 0x357B3C8 Offset: 0x357B3C8 VA: 0x357B3C8
	private void OnExitTrigger() { }

	// RVA: 0x357B448 Offset: 0x357B448 VA: 0x357B448
	public void .ctor() { }

	// RVA: 0x357B458 Offset: 0x357B458 VA: 0x357B458
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x357B460 Offset: 0x357B460 VA: 0x357B460
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x357B468 Offset: 0x357B468 VA: 0x357B468
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x357B470 Offset: 0x357B470 VA: 0x357B470
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x357B478 Offset: 0x357B478 VA: 0x357B478
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x357B480 Offset: 0x357B480 VA: 0x357B480
	public void <>iFixBaseProxy_OnBtnUp() { }
}
