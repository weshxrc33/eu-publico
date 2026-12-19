// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLocAirdropAlarmTipsController : UIBaseController, IUITopAlarmTip // TypeDefIndex: 21618
{

	// Fields
	private const string InAnimationName = "UIFX_UIHudLocAirdropAlarmTips_In";
	private const string OutAnimationName = "UIFX_UIHudLocAirdropAlarmTips_Out";
	private static readonly UIHudLocAirdropAlarmTipsViewData DefaultViewData; // 0x0
	private UIHudLocAirdropAlarmTipsView m_View; // 0xB0
	private uint m_HideDelayCallID; // 0xB8
	private Action m_OnHideFinished; // 0xC0

	// Methods

	// RVA: 0x36C5238 Offset: 0x36C5238 VA: 0x36C5238
	public static ResourceID GetResourceID() { }

	// RVA: 0x36C52EC Offset: 0x36C52EC VA: 0x36C52EC
	public static UIBaseController CreateTopAlarmTip(Transform parent, Vector3 localPosition, EUIAnchor anchor) { }

	// RVA: 0x36C5460 Offset: 0x36C5460 VA: 0x36C5460 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36C55FC Offset: 0x36C55FC VA: 0x36C55FC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x36C5770 Offset: 0x36C5770 VA: 0x36C5770 Slot: 56
	public void OnTopAlarmTipShow(object viewData) { }

	// RVA: 0x36C59B4 Offset: 0x36C59B4 VA: 0x36C59B4 Slot: 57
	public void OnTopAlarmTipHide(bool interrupted, Action onFinished) { }

	// RVA: 0x36C5678 Offset: 0x36C5678 VA: 0x36C5678
	private void CancelHideDelayCall() { }

	// RVA: 0x36C5C30 Offset: 0x36C5C30 VA: 0x36C5C30
	private void NotifyHideFinished() { }

	// RVA: 0x36C5CC0 Offset: 0x36C5CC0 VA: 0x36C5CC0
	public void .ctor() { }

	// RVA: 0x36C5D48 Offset: 0x36C5D48 VA: 0x36C5D48
	private static void .cctor() { }

	// RVA: 0x36C5E20 Offset: 0x36C5E20 VA: 0x36C5E20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36C5E28 Offset: 0x36C5E28 VA: 0x36C5E28
	public void <>iFixBaseProxy_OnUIClose() { }
}
