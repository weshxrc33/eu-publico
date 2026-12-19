// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVehicleOverdriveController : UIHudVehicleButtonBaseController // TypeDefIndex: 22256
{

	// Fields
	private const float AirVortexGlidingScaleCompensation = 1.1891892;
	private UIHudVehicleOverdriveView m_View; // 0xD0
	private bool LastFrameCooldown; // 0xD8
	private uint m_RefreshVFXHolder; // 0xDC
	private bool m_IsUsingAirVortexGlidingPosition; // 0xE0

	// Methods

	// RVA: 0x39DF660 Offset: 0x39DF660 VA: 0x39DF660 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39DFC44 Offset: 0x39DFC44 VA: 0x39DFC44
	private void InitIsNewUI() { }

	// RVA: 0x39DF9A4 Offset: 0x39DF9A4 VA: 0x39DF9A4
	private void CheckVisiable() { }

	// RVA: 0x39E0160 Offset: 0x39E0160 VA: 0x39E0160 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x39E02B8 Offset: 0x39E02B8 VA: 0x39E02B8
	private void OnPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x39E0320 Offset: 0x39E0320 VA: 0x39E0320 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39E04CC Offset: 0x39E04CC VA: 0x39E04CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x39E0580 Offset: 0x39E0580 VA: 0x39E0580 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x39E0608 Offset: 0x39E0608 VA: 0x39E0608
	private void PlayRefreshVFX() { }

	// RVA: 0x39E0760 Offset: 0x39E0760 VA: 0x39E0760 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39E0928 Offset: 0x39E0928 VA: 0x39E0928
	private void Update() { }

	// RVA: 0x39E0D64 Offset: 0x39E0D64 VA: 0x39E0D64
	private void UpdateAirVortexGlidingBoost(Player localPlayer) { }

	// RVA: 0x39E0FCC Offset: 0x39E0FCC VA: 0x39E0FCC Slot: 60
	protected override EControlMode ShowInControlMode() { }

	// RVA: 0x39E1028 Offset: 0x39E1028 VA: 0x39E1028 Slot: 62
	protected override void RefreshVisibleWithControlMode(UInt128 active_group) { }

	// RVA: 0x39DFD7C Offset: 0x39DFD7C VA: 0x39DFD7C
	private void RefreshAirVortexGlidingPosition(Player localPlayer) { }

	// RVA: 0x39E1280 Offset: 0x39E1280 VA: 0x39E1280
	public void .ctor() { }

	// RVA: 0x39E12FC Offset: 0x39E12FC VA: 0x39E12FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39E1300 Offset: 0x39E1300 VA: 0x39E1300
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x39E1308 Offset: 0x39E1308 VA: 0x39E1308
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x39E1310 Offset: 0x39E1310 VA: 0x39E1310
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x39E1380 Offset: 0x39E1380 VA: 0x39E1380
	public void <>iFixBaseProxy_RefreshVisibleWithControlMode(UInt128 P0) { }
}
