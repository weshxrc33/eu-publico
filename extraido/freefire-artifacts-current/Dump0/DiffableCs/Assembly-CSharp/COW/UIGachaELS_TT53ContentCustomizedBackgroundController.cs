// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53ContentCustomizedBackgroundController : UIGachaContentCustomizedBackgroundBaseController // TypeDefIndex: 20617
{

	// Fields
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_EnterVFX; // 0xF8
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_LoopVFX; // 0x100
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_IdleVFX; // 0x108
	private Animator m_IdleAnimator; // 0x110
	private const double ENTER_VFX_LENGTH = 1.1;
	private const double ENTER_FINISHED_TIME = 3;
	private const double SWITCH_TIME_ONE = 4.8;
	private const double SWITCH_TIME_TWO = 13.4;

	// Properties
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX EnterVFX { get; }
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX LoopVFX { get; }

	// Methods

	// RVA: 0x318CEF4 Offset: 0x318CEF4 VA: 0x318CEF4
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX get_EnterVFX() { }

	// RVA: 0x318CF4C Offset: 0x318CF4C VA: 0x318CF4C
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX get_LoopVFX() { }

	// RVA: 0x318CFA4 Offset: 0x318CFA4 VA: 0x318CFA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x318D080 Offset: 0x318D080 VA: 0x318D080
	public static ResourceID GetResourceID() { }

	// RVA: 0x318D134 Offset: 0x318D134 VA: 0x318D134 Slot: 58
	public override void SetViewData(uint gachaID = 0) { }

	// RVA: 0x318D544 Offset: 0x318D544 VA: 0x318D544 Slot: 62
	public override void ShowVFX(EGachaCustomizedBackgroundVFXType type, int index = 0, bool forceRefresh = false) { }

	// RVA: 0x318DAD4 Offset: 0x318DAD4 VA: 0x318DAD4
	private void HideConflictingVFXForIdle() { }

	// RVA: 0x318DB8C Offset: 0x318DB8C VA: 0x318DB8C Slot: 59
	protected override void OnMaskBtnClick() { }

	// RVA: 0x318DCEC Offset: 0x318DCEC VA: 0x318DCEC Slot: 60
	protected override void OnVFXShow() { }

	// RVA: 0x318DD48 Offset: 0x318DD48 VA: 0x318DD48 Slot: 61
	protected override void OnVFXHide() { }

	// RVA: 0x318DE38 Offset: 0x318DE38 VA: 0x318DE38
	private void OnAnimEvt(string data) { }

	// RVA: 0x318DF44 Offset: 0x318DF44 VA: 0x318DF44
	public void .ctor() { }

	// RVA: 0x318DF4C Offset: 0x318DF4C VA: 0x318DF4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x318DF54 Offset: 0x318DF54 VA: 0x318DF54
	public void <>iFixBaseProxy_ShowVFX(EGachaCustomizedBackgroundVFXType P0, int P1, bool P2) { }
}
