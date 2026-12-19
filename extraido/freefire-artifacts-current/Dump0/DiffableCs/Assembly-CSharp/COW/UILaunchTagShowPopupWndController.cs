// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILaunchTagShowPopupWndController : UIPopupWindowController // TypeDefIndex: 17374
{

	// Fields
	private UILaunchTagFrameView m_View; // 0xF0
	private uint m_AutoCloseDelayCall; // 0xF8
	private Action m_AfterClose; // 0x100

	// Methods

	// RVA: 0x2223E34 Offset: 0x2223E34 VA: 0x2223E34
	public static ResourceID GetResourceID() { }

	// RVA: 0x2223EE0 Offset: 0x2223EE0 VA: 0x2223EE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x222407C Offset: 0x222407C VA: 0x222407C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x221E810 Offset: 0x221E810 VA: 0x221E810
	public void SetShowContentByTagID(uint tagID, uint serialNumber, Action afterClose, bool isCommonLaunchTag = false) { }

	// RVA: 0x22240DC Offset: 0x22240DC VA: 0x22240DC
	private void AutoClose() { }

	// RVA: 0x222413C Offset: 0x222413C VA: 0x222413C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2224220 Offset: 0x2224220 VA: 0x2224220
	public void .ctor() { }

	// RVA: 0x2224228 Offset: 0x2224228 VA: 0x2224228
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2224230 Offset: 0x2224230 VA: 0x2224230
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2224238 Offset: 0x2224238 VA: 0x2224238
	public void <>iFixBaseProxy_OnUIClose() { }
}
