// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSeafoodLittleGirlGameController : UIBaseController // TypeDefIndex: 21996
{

	// Fields
	private UIHudSeafoodLittleGirlGameView m_View; // 0xB0
	private GameObject m_warningHud; // 0xB8

	// Methods

	// RVA: 0x38B9FB0 Offset: 0x38B9FB0 VA: 0x38B9FB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38BA05C Offset: 0x38BA05C VA: 0x38BA05C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38BA4A4 Offset: 0x38BA4A4 VA: 0x38BA4A4
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x38BA3DC Offset: 0x38BA3DC VA: 0x38BA3DC
	private void ResetState() { }

	// RVA: 0x38BA678 Offset: 0x38BA678 VA: 0x38BA678
	private void OnEnterLittleGirl() { }

	// RVA: 0x38BAD8C Offset: 0x38BAD8C VA: 0x38BAD8C
	private void OnExitLittleGirl() { }

	// RVA: 0x38BAE08 Offset: 0x38BAE08 VA: 0x38BAE08
	private void OnLittleGirlStateChange(LevelSeafoodLittleGirl ctx) { }

	// RVA: 0x38BB568 Offset: 0x38BB568 VA: 0x38BB568
	private void OnLittleGirlDetectStateChange(uint state) { }

	// RVA: 0x38BA888 Offset: 0x38BA888 VA: 0x38BA888
	private void UpdateLittleGirlState(LevelSeafoodLittleGirl littleGirl, bool realChangeState = false) { }

	// RVA: 0x38BB910 Offset: 0x38BB910 VA: 0x38BB910
	private void PlayReadTextAudio() { }

	// RVA: 0x38BBC48 Offset: 0x38BBC48 VA: 0x38BBC48
	private void LateUpdate() { }

	// RVA: 0x38BB300 Offset: 0x38BB300 VA: 0x38BB300
	private GameObject PoolGetResetRes(ResourceID resId, Transform targetParent) { }

	// RVA: 0x38BC034 Offset: 0x38BC034 VA: 0x38BC034 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38BC098 Offset: 0x38BC098 VA: 0x38BC098 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38BA530 Offset: 0x38BA530 VA: 0x38BA530
	private void HideWarning() { }

	// RVA: 0x38BC1C8 Offset: 0x38BC1C8 VA: 0x38BC1C8
	public void .ctor() { }

	// RVA: 0x38BC250 Offset: 0x38BC250 VA: 0x38BC250
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38BC258 Offset: 0x38BC258 VA: 0x38BC258
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x38BC260 Offset: 0x38BC260 VA: 0x38BC260
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
