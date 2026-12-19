// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudAirdropAlarmTipsController : UIBaseController, IUITopAlarmTip // TypeDefIndex: 21101
{

	// Fields
	private const string InAnimationName = "UIFX_UIHudLocAirdropAlarmTips_In";
	private const string OutAnimationName = "UIFX_UIHudLocAirdropAlarmTips_Out";
	private UIHudAirdropAlarmTipsView m_View; // 0xB0
	private uint m_HideDelayCallID; // 0xB8
	private Action m_OnHideFinished; // 0xC0

	// Methods

	// RVA: 0x33E8B1C Offset: 0x33E8B1C VA: 0x33E8B1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33E8BD0 Offset: 0x33E8BD0 VA: 0x33E8BD0
	public static UIBaseController CreateTopAlarmTip(Transform parent, Vector3 localPosition, EUIAnchor anchor) { }

	// RVA: 0x33E8D44 Offset: 0x33E8D44 VA: 0x33E8D44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33E8EE0 Offset: 0x33E8EE0 VA: 0x33E8EE0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x33E9054 Offset: 0x33E9054 VA: 0x33E9054 Slot: 56
	public void OnTopAlarmTipShow(object viewData) { }

	// RVA: 0x33E91E8 Offset: 0x33E91E8 VA: 0x33E91E8 Slot: 57
	public void OnTopAlarmTipHide(bool interrupted, Action onFinished) { }

	// RVA: 0x33E8F5C Offset: 0x33E8F5C VA: 0x33E8F5C
	private void CancelHideDelayCall() { }

	// RVA: 0x33E9464 Offset: 0x33E9464 VA: 0x33E9464
	private void NotifyHideFinished() { }

	// RVA: 0x33E94F4 Offset: 0x33E94F4 VA: 0x33E94F4
	public void .ctor() { }

	// RVA: 0x33E957C Offset: 0x33E957C VA: 0x33E957C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33E9584 Offset: 0x33E9584 VA: 0x33E9584
	public void <>iFixBaseProxy_OnUIClose() { }
}
