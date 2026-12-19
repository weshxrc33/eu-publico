// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatParentController : UIPopupWindowController // TypeDefIndex: 19991
{

	// Fields
	private UIChatParentView m_View; // 0xF0
	private UIChatController m_ChatController; // 0xF8

	// Methods

	// RVA: 0x2EA1D60 Offset: 0x2EA1D60 VA: 0x2EA1D60
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EA1E0C Offset: 0x2EA1E0C VA: 0x2EA1E0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA20DC Offset: 0x2EA20DC VA: 0x2EA20DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EA21FC Offset: 0x2EA21FC VA: 0x2EA21FC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2EA2300 Offset: 0x2EA2300 VA: 0x2EA2300
	public void GotoChannel(EChannel.ChannelType type, ulong roomid = 0) { }

	// RVA: 0x2EA2388 Offset: 0x2EA2388 VA: 0x2EA2388 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2EA2458 Offset: 0x2EA2458 VA: 0x2EA2458 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2EA2500 Offset: 0x2EA2500 VA: 0x2EA2500
	private void OnClose() { }

	// RVA: 0x2EA2560 Offset: 0x2EA2560 VA: 0x2EA2560
	private void CloseChatWindow() { }

	// RVA: 0x2EA27A4 Offset: 0x2EA27A4 VA: 0x2EA27A4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2EA2804 Offset: 0x2EA2804 VA: 0x2EA2804
	public void .ctor() { }

	// RVA: 0x2EA280C Offset: 0x2EA280C VA: 0x2EA280C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EA2814 Offset: 0x2EA2814 VA: 0x2EA2814
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EA281C Offset: 0x2EA281C VA: 0x2EA281C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2EA2824 Offset: 0x2EA2824 VA: 0x2EA2824
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2EA282C Offset: 0x2EA282C VA: 0x2EA282C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2EA2834 Offset: 0x2EA2834 VA: 0x2EA2834
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
