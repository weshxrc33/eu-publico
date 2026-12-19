// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFrontEndPreviewVideoPlayerController : UIBaseController // TypeDefIndex: 24297
{

	// Fields
	private UIFrontEndPreviewVideoPlayerView m_View; // 0xB0
	private PreviewVideoParams m_PreviewVideoParams; // 0xB8
	private bool m_HasClickedPlayBtn; // 0xC0

	// Properties
	public bool IsPlaying { get; }

	// Methods

	// RVA: 0x4332EBC Offset: 0x4332EBC VA: 0x4332EBC
	public bool get_IsPlaying() { }

	// RVA: 0x4332F30 Offset: 0x4332F30 VA: 0x4332F30
	public static ResourceID GetResourceID() { }

	// RVA: 0x4332FDC Offset: 0x4332FDC VA: 0x4332FDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4333330 Offset: 0x4333330 VA: 0x4333330 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x43333D8 Offset: 0x43333D8 VA: 0x43333D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x43334A8 Offset: 0x43334A8 VA: 0x43334A8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x433350C Offset: 0x433350C VA: 0x433350C
	public void SetViewData(PreviewVideoParams videoParasms) { }

	// RVA: 0x4333B94 Offset: 0x4333B94 VA: 0x4333B94
	private void OnStartPlayBtnClick() { }

	// RVA: 0x4333884 Offset: 0x4333884 VA: 0x4333884
	private void PrepareVideo() { }

	// RVA: 0x4333EB8 Offset: 0x4333EB8 VA: 0x4333EB8
	private void OnVideoPrepareCallback() { }

	// RVA: 0x4333CE4 Offset: 0x4333CE4 VA: 0x4333CE4
	private void SetTextureSize() { }

	// RVA: 0x4333FB4 Offset: 0x4333FB4 VA: 0x4333FB4
	private void CloseVideoPreview() { }

	// RVA: 0x433406C Offset: 0x433406C VA: 0x433406C
	public void .ctor() { }

	// RVA: 0x4334120 Offset: 0x4334120 VA: 0x4334120
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4334128 Offset: 0x4334128 VA: 0x4334128
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x4334130 Offset: 0x4334130 VA: 0x4334130
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4334138 Offset: 0x4334138 VA: 0x4334138
	public void <>iFixBaseProxy_OnUIClose() { }
}
