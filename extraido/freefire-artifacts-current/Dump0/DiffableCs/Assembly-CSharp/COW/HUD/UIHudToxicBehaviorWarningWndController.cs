// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudToxicBehaviorWarningWndController : UIBaseController // TypeDefIndex: 32233
{

	// Fields
	private UIHudToxicBehaviorWarningWndView m_View; // 0xB0
	private int m_TimeLeft; // 0xB8
	private float m_Percent; // 0xBC
	private uint m_DelayCall; // 0xC0
	private EWarningWndType m_WarningWndType; // 0xC4

	// Methods

	// RVA: 0x55A2DF0 Offset: 0x55A2DF0 VA: 0x55A2DF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A2EA4 Offset: 0x55A2EA4 VA: 0x55A2EA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A30D8 Offset: 0x55A30D8 VA: 0x55A30D8
	public void SetToxicBehaviorView() { }

	// RVA: 0x55A3968 Offset: 0x55A3968 VA: 0x55A3968
	public void SetFriendlyReminderView(DHKGKNPJCOO friendlyReminderType) { }

	// RVA: 0x55A3C60 Offset: 0x55A3C60 VA: 0x55A3C60
	public void SetCommonView(EWarningWndType eWarningWndType, InGameWarningWndColorType colorType, string title, string content) { }

	// RVA: 0x55A375C Offset: 0x55A375C VA: 0x55A375C
	private void SetTitleColor(InGameWarningWndColorType color, string tilte) { }

	// RVA: 0x55A3B78 Offset: 0x55A3B78 VA: 0x55A3B78
	private string GetStringByFriendlyReminderType(DHKGKNPJCOO friendlyReminderType) { }

	// RVA: 0x55A3DE8 Offset: 0x55A3DE8 VA: 0x55A3DE8
	private void CountDown() { }

	// RVA: 0x55A3F30 Offset: 0x55A3F30 VA: 0x55A3F30
	private void OnCloseBtn() { }

	// RVA: 0x55A4028 Offset: 0x55A4028 VA: 0x55A4028 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x55A40F0 Offset: 0x55A40F0 VA: 0x55A40F0
	public void .ctor() { }

	// RVA: 0x55A41A4 Offset: 0x55A41A4 VA: 0x55A41A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A41AC Offset: 0x55A41AC VA: 0x55A41AC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
