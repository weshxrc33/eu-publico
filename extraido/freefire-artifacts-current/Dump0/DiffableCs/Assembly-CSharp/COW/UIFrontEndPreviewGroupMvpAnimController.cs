// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewGroupMvpAnimController : UIPreviewPopUpWindowController // TypeDefIndex: 24238
{

	// Fields
	private UIFrontEndPreviewZoomInWithCameraView m_View; // 0x118
	private Action m_CloseAction; // 0x120

	// Methods

	// RVA: 0x431DF8C Offset: 0x431DF8C VA: 0x431DF8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x431E038 Offset: 0x431E038 VA: 0x431E038 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x431E39C Offset: 0x431E39C VA: 0x431E39C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x431E534 Offset: 0x431E534 VA: 0x431E534 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x431E604 Offset: 0x431E604 VA: 0x431E604
	private void OnBtnCloseClick() { }

	// RVA: 0x431E758 Offset: 0x431E758 VA: 0x431E758
	public void ShowGroupAnim(uint groupAnimId, Action action) { }

	// RVA: 0x431E814 Offset: 0x431E814 VA: 0x431E814
	public void ShowCameraEmote(uint emoteId, Action action) { }

	// RVA: 0x431E94C Offset: 0x431E94C VA: 0x431E94C Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x431E9AC Offset: 0x431E9AC VA: 0x431E9AC Slot: 99
	protected override void OpenPreview() { }

	// RVA: 0x431EBD4 Offset: 0x431EBD4 VA: 0x431EBD4 Slot: 100
	protected override void ClosePreview() { }

	// RVA: 0x431EC48 Offset: 0x431EC48 VA: 0x431EC48 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x431ECB0 Offset: 0x431ECB0 VA: 0x431ECB0
	public void .ctor() { }

	// RVA: 0x431ECB8 Offset: 0x431ECB8 VA: 0x431ECB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x431ECC0 Offset: 0x431ECC0 VA: 0x431ECC0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x431ECC8 Offset: 0x431ECC8 VA: 0x431ECC8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x431ECD0 Offset: 0x431ECD0 VA: 0x431ECD0
	public void <>iFixBaseProxy_OpenPreview() { }

	// RVA: 0x431ECD8 Offset: 0x431ECD8 VA: 0x431ECD8
	public void <>iFixBaseProxy_ClosePreview() { }
}
