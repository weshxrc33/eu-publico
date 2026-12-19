// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAuxAimController : UIHudButtonBaseController // TypeDefIndex: 21121
{

	// Fields
	private UIHudAuxAimView m_View; // 0xB8
	private bool m_HasRegistedButton; // 0xC0
	private const float m_BGRangeRadius = 0.08;
	private const float m_DirectionVal = 0;
	private string m_strButtonAction; // 0xC8
	private bool m_ShowByConfig; // 0xD0
	private bool m_ShowByPlayerState; // 0xD1
	private Vector3 m_StartPos; // 0xD4

	// Methods

	// RVA: 0x33F792C Offset: 0x33F792C VA: 0x33F792C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F79D8 Offset: 0x33F79D8 VA: 0x33F79D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F7E88 Offset: 0x33F7E88 VA: 0x33F7E88 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33F8158 Offset: 0x33F8158 VA: 0x33F8158 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33F8738 Offset: 0x33F8738 VA: 0x33F8738
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x33F88C8 Offset: 0x33F88C8 VA: 0x33F88C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33F81D4 Offset: 0x33F81D4 VA: 0x33F81D4
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x33F8A90 Offset: 0x33F8A90 VA: 0x33F8A90
	private void OnLocalPlayerAdd() { }

	// RVA: 0x33F8AF0 Offset: 0x33F8AF0 VA: 0x33F8AF0
	private void Update() { }

	// RVA: 0x33F9094 Offset: 0x33F9094 VA: 0x33F9094 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x33F90F8 Offset: 0x33F90F8 VA: 0x33F90F8 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x33F915C Offset: 0x33F915C VA: 0x33F915C Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x33F8FD4 Offset: 0x33F8FD4 VA: 0x33F8FD4
	private void UpdateBtnPushStatus(bool down) { }

	// RVA: 0x33F91BC Offset: 0x33F91BC VA: 0x33F91BC
	private void OnHudSettingChanged() { }

	// RVA: 0x33F921C Offset: 0x33F921C VA: 0x33F921C
	private void OnPlayerFPPModeChange() { }

	// RVA: 0x33F927C Offset: 0x33F927C VA: 0x33F927C
	private void OnHudSettingChange() { }

	// RVA: 0x33F84FC Offset: 0x33F84FC VA: 0x33F84FC
	private void UpdateShowConfig() { }

	// RVA: 0x33F85B4 Offset: 0x33F85B4 VA: 0x33F85B4
	private void UpdateVisibility() { }

	// RVA: 0x33F93BC Offset: 0x33F93BC VA: 0x33F93BC
	private void OnShowSelf(bool param) { }

	// RVA: 0x33F9428 Offset: 0x33F9428 VA: 0x33F9428
	private void OnAimingEnemy() { }

	// RVA: 0x33F9514 Offset: 0x33F9514 VA: 0x33F9514
	public void .ctor() { }

	// RVA: 0x33F9578 Offset: 0x33F9578 VA: 0x33F9578
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F9580 Offset: 0x33F9580 VA: 0x33F9580
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x33F9588 Offset: 0x33F9588 VA: 0x33F9588
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x33F9590 Offset: 0x33F9590 VA: 0x33F9590
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x33F9598 Offset: 0x33F9598 VA: 0x33F9598
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x33F95A0 Offset: 0x33F95A0 VA: 0x33F95A0
	public void <>iFixBaseProxy_OnBtnUp() { }
}
