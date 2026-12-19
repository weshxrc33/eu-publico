// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonErrorWndController : UIPopupWindowController // TypeDefIndex: 20180
{

	// Fields
	private UICommonErrorWndView m_View; // 0xF0
	private Action m_callback; // 0xF8

	// Methods

	// RVA: 0x2F83240 Offset: 0x2F83240 VA: 0x2F83240
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F832EC Offset: 0x2F832EC VA: 0x2F832EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F8351C Offset: 0x2F8351C VA: 0x2F8351C
	public void SetInfo(string message, string title, Action callback) { }

	// RVA: 0x2F8364C Offset: 0x2F8364C VA: 0x2F8364C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F836DC Offset: 0x2F836DC VA: 0x2F836DC
	public void .ctor() { }

	// RVA: 0x2F836E4 Offset: 0x2F836E4 VA: 0x2F836E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F836EC Offset: 0x2F836EC VA: 0x2F836EC
	public void <>iFixBaseProxy_OnUIClose() { }
}
