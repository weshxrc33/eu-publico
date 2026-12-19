// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudKillCamEntryController : UIBaseController // TypeDefIndex: 21578
{

	// Fields
	private UIHudKillCamEntryView m_View; // 0xB0
	private uint m_KillCamAutoHideDelayCallID; // 0xB8
	private uint m_AutoKillCamDelayCallID; // 0xBC
	private float m_StartShowTime; // 0xC0
	private const float KILLCAM_ENTRY_MAX_TIME = 15;
	private const int KILLCAM_COUNTDOWN_RESET_THRESHOLD = -1;

	// Methods

	// RVA: 0x36949A0 Offset: 0x36949A0 VA: 0x36949A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3694A4C Offset: 0x3694A4C VA: 0x3694A4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3694D34 Offset: 0x3694D34 VA: 0x3694D34
	public void OnKillCamEntryShow() { }

	// RVA: 0x3694F84 Offset: 0x3694F84 VA: 0x3694F84
	private void RefreshSpecialSkillTip() { }

	// RVA: 0x3695220 Offset: 0x3695220 VA: 0x3695220
	private void ResetAndHideUI() { }

	// RVA: 0x3695394 Offset: 0x3695394 VA: 0x3695394
	protected void Update() { }

	// RVA: 0x36952A0 Offset: 0x36952A0 VA: 0x36952A0
	protected void CancelAllDelayCalls() { }

	// RVA: 0x36958A4 Offset: 0x36958A4 VA: 0x36958A4 Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x36959A8 Offset: 0x36959A8 VA: 0x36959A8
	private void OnUIHudKillCamEntryClick() { }

	// RVA: 0x3695B80 Offset: 0x3695B80 VA: 0x3695B80
	public void .ctor() { }

	// RVA: 0x3695C08 Offset: 0x3695C08 VA: 0x3695C08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3695C10 Offset: 0x3695C10 VA: 0x3695C10
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }
}
