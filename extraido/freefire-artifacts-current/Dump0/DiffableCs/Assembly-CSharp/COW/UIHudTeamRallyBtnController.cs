// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTeamRallyBtnController : UIBaseController // TypeDefIndex: 22119
{

	// Fields
	private UIHudTeamRallyBtnView m_View; // 0xB0
	private float m_CooldownEndTime; // 0xB8
	private bool m_IsInCooldown; // 0xBC

	// Methods

	// RVA: 0x3948D2C Offset: 0x3948D2C VA: 0x3948D2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3948DE0 Offset: 0x3948DE0 VA: 0x3948DE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3949120 Offset: 0x3949120 VA: 0x3949120 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x394922C Offset: 0x394922C VA: 0x394922C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3949290 Offset: 0x3949290 VA: 0x3949290 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39492F4 Offset: 0x39492F4 VA: 0x39492F4
	public void SetViewData() { }

	// RVA: 0x394918C Offset: 0x394918C VA: 0x394918C
	private void RefreshView() { }

	// RVA: 0x3949354 Offset: 0x3949354 VA: 0x3949354
	private void SetButtonEnabled(bool enabled) { }

	// RVA: 0x394957C Offset: 0x394957C VA: 0x394957C
	private void UpdateCooldownDisplay(float remaining, float total) { }

	// RVA: 0x3949468 Offset: 0x3949468 VA: 0x3949468
	private void ResetCooldownDisplay() { }

	// RVA: 0x39490B0 Offset: 0x39490B0 VA: 0x39490B0
	private void ResetView() { }

	// RVA: 0x39496EC Offset: 0x39496EC VA: 0x39496EC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39497BC Offset: 0x39497BC VA: 0x39497BC
	private void Update() { }

	// RVA: 0x394992C Offset: 0x394992C VA: 0x394992C
	private void OnRallyBtnClick() { }

	// RVA: 0x3949D00 Offset: 0x3949D00 VA: 0x3949D00
	private void StartLocalCooldown() { }

	// RVA: 0x3949E28 Offset: 0x3949E28 VA: 0x3949E28
	private void OnTeamRallyCooldownSync(uint requesterPlayerID) { }

	// RVA: 0x3949FE8 Offset: 0x3949FE8 VA: 0x3949FE8
	public void .ctor() { }

	// RVA: 0x394A070 Offset: 0x394A070 VA: 0x394A070
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x394A078 Offset: 0x394A078 VA: 0x394A078
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x394A080 Offset: 0x394A080 VA: 0x394A080
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x394A088 Offset: 0x394A088 VA: 0x394A088
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x394A090 Offset: 0x394A090 VA: 0x394A090
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
