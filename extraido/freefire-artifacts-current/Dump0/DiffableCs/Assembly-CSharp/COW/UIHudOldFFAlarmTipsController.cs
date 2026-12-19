// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudOldFFAlarmTipsController : UIBaseController, IUITopAlarmTip // TypeDefIndex: 21746
{

	// Fields
	public const float TotalDisplayDurationSec = 4.9;
	private const int LongBackgroundHorizontalPadding = 100;
	private UIHudOldFFAlarmTipsView m_View; // 0xB0

	// Methods

	// RVA: 0x377477C Offset: 0x377477C VA: 0x377477C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3774830 Offset: 0x3774830 VA: 0x3774830
	public static UIBaseController CreateTopAlarmTip(Transform parent, Vector3 localPosition, EUIAnchor anchor) { }

	// RVA: 0x37749A4 Offset: 0x37749A4 VA: 0x37749A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3774B40 Offset: 0x3774B40 VA: 0x3774B40 Slot: 56
	public void OnTopAlarmTipShow(object viewData) { }

	// RVA: 0x3774C10 Offset: 0x3774C10 VA: 0x3774C10
	private void RefreshLongBackgroundWidth() { }

	// RVA: 0x3774D7C Offset: 0x3774D7C VA: 0x3774D7C Slot: 57
	public void OnTopAlarmTipHide(bool interrupted, Action onFinished) { }

	// RVA: 0x3774E20 Offset: 0x3774E20 VA: 0x3774E20
	public void .ctor() { }

	// RVA: 0x3774EA8 Offset: 0x3774EA8 VA: 0x3774EA8
	public void <>iFixBaseProxy_OnUIInit() { }
}
