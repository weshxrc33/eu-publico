// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICraftlandSubscribePopupController : UIPopupWindowController // TypeDefIndex: 20275
{

	// Fields
	private const string PIC_URL = "https://dl.dir.freefiremobile.com/common/OB43/CSH/UGC/cdn.png";
	private UICraftlandSubscribePopupView m_View; // 0xF0
	private EventLogger.EventTypeUGCSubscribeToCraftlandUpdate m_SubscribeCraftlandLogger; // 0xF8
	private bool m_NeedSendReq; // 0x100
	private bool m_Inited; // 0x101

	// Methods

	// RVA: 0x2FD3758 Offset: 0x2FD3758 VA: 0x2FD3758
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FD3804 Offset: 0x2FD3804 VA: 0x2FD3804 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FD3A98 Offset: 0x2FD3A98 VA: 0x2FD3A98 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2FD3B70 Offset: 0x2FD3B70 VA: 0x2FD3B70
	public void SetViewData(bool sendReq) { }

	// RVA: 0x2FD3D98 Offset: 0x2FD3D98 VA: 0x2FD3D98
	public void SetEventLogger(EventLogger.EventTypeUGCSubscribeToCraftlandUpdate eventlogger) { }

	// RVA: 0x2FD3E00 Offset: 0x2FD3E00 VA: 0x2FD3E00
	private void OnClickConfirmBtn() { }

	// RVA: 0x2FD3EE0 Offset: 0x2FD3EE0 VA: 0x2FD3EE0
	private void OnClickCancelBtn() { }

	// RVA: 0x2FD4210 Offset: 0x2FD4210 VA: 0x2FD4210
	private void OnClickCloseBtn() { }

	// RVA: 0x2FD3FC4 Offset: 0x2FD3FC4 VA: 0x2FD3FC4
	private void ActiveGuide() { }

	// RVA: 0x2FD42F0 Offset: 0x2FD42F0 VA: 0x2FD42F0
	public void .ctor() { }

	// RVA: 0x2FD42F8 Offset: 0x2FD42F8 VA: 0x2FD42F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FD4300 Offset: 0x2FD4300 VA: 0x2FD4300
	public void <>iFixBaseProxy_OnUIClose() { }
}
