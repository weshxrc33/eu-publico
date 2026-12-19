// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudDetectiveScanBeMarkedTipsController : UIBaseController // TypeDefIndex: 21317
{

	// Fields
	private const float DefaultWarningAnimationLength = 1;
	private UIHudDetectiveScanBeMarkedTipsView m_View; // 0xB0

	// Methods

	// RVA: 0x34CBEE0 Offset: 0x34CBEE0 VA: 0x34CBEE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x34CBF8C Offset: 0x34CBF8C VA: 0x34CBF8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34CC1D0 Offset: 0x34CC1D0 VA: 0x34CC1D0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x34CC23C Offset: 0x34CC23C VA: 0x34CC23C
	public void SetViewData(DetectiveScanBeMarkedTipsState state, float duration, float elapsed = 0) { }

	// RVA: 0x34CC11C Offset: 0x34CC11C VA: 0x34CC11C
	private void ResetView() { }

	// RVA: 0x34CC36C Offset: 0x34CC36C VA: 0x34CC36C
	private void SetNodeActive(GameObject node, bool active) { }

	// RVA: 0x34CC47C Offset: 0x34CC47C VA: 0x34CC47C
	private void PlayWarningAnimation(float duration, float elapsed) { }

	// RVA: 0x34CC6E4 Offset: 0x34CC6E4 VA: 0x34CC6E4
	private void StopWarningAnimation() { }

	// RVA: 0x34CC818 Offset: 0x34CC818 VA: 0x34CC818
	private AnimationState GetWarningAnimationState(Animation animation) { }

	// RVA: 0x34CCC00 Offset: 0x34CCC00 VA: 0x34CCC00
	public void .ctor() { }

	// RVA: 0x34CCC88 Offset: 0x34CCC88 VA: 0x34CCC88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34CCC90 Offset: 0x34CCC90 VA: 0x34CCC90
	public void <>iFixBaseProxy_OnUIClose() { }
}
