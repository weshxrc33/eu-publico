// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVerticalPreviewController : UIPreviewPopUpWindowController // TypeDefIndex: 23798
{

	// Fields
	private UIVerticalPreviewView m_View; // 0x118
	private FrontEndPreviewComponent.ShowPreviewType m_ShowPreviewType; // 0x120
	private bool m_IsZoomIn; // 0x124
	private bool m_IsOpenZoomIn; // 0x125
	private UIVerticalPreviewController.VerticalPreviewState m_VerticalPreviewState; // 0x128
	private PreviewCameraMove m_PreviewCameraMove; // 0x130
	private uint m_ItemId; // 0x138
	private bool m_IsBackpack; // 0x13C
	private ECollectionLevel m_BackpackLevel; // 0x140
	private PreviewShowAvatarParams m_ShowAvatarParams; // 0x148
	private Vector3 m_VerticalPreviewShadowRoation; // 0x1A0
	private Vector3 m_VerticalPreviewShadowPos; // 0x1AC
	private Vector3 m_ZoomInCamPos; // 0x1B8
	private Vector3 m_ZoomOutCamPos; // 0x1C4
	public const float m_MoveTime = 0.8;

	// Methods

	// RVA: 0x410BC28 Offset: 0x410BC28 VA: 0x410BC28
	public static ResourceID GetResourceID() { }

	// RVA: 0x410BCD4 Offset: 0x410BCD4 VA: 0x410BCD4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x410C198 Offset: 0x410C198 VA: 0x410C198 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x410C2F4 Offset: 0x410C2F4 VA: 0x410C2F4
	private void SetBtnState(bool flag) { }

	// RVA: 0x410C4CC Offset: 0x410C4CC VA: 0x410C4CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x410CB28 Offset: 0x410CB28 VA: 0x410CB28 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x410CC10 Offset: 0x410CC10 VA: 0x410CC10 Slot: 95
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x410CC70 Offset: 0x410CC70 VA: 0x410CC70 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x410CCD8 Offset: 0x410CCD8 VA: 0x410CCD8 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x410CD38 Offset: 0x410CD38 VA: 0x410CD38 Slot: 99
	protected override void OpenPreview() { }

	// RVA: 0x410CF68 Offset: 0x410CF68 VA: 0x410CF68 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x410D264 Offset: 0x410D264 VA: 0x410D264
	public void SetData(FrontEndPreviewComponent.ShowPreviewType previewType, bool isZoomIn, uint itemId, ECollectionLevel backpackLevel, PreviewShowAvatarParams previewShowAvatarParams, bool adjustBackPackRotation) { }

	// RVA: 0x410D7D8 Offset: 0x410D7D8 VA: 0x410D7D8
	public void ShowVerticalPreview(bool adjustBackPackRotation) { }

	// RVA: 0x410C908 Offset: 0x410C908 VA: 0x410C908
	private void AdaptationBGSize() { }

	// RVA: 0x410D664 Offset: 0x410D664 VA: 0x410D664
	private void InitCameraMovePosData() { }

	// RVA: 0x410DEB0 Offset: 0x410DEB0 VA: 0x410DEB0
	private void OnExitBtnClicked() { }

	// RVA: 0x410BE30 Offset: 0x410BE30 VA: 0x410BE30
	private void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x410DFE0 Offset: 0x410DFE0 VA: 0x410DFE0
	private void OnZoomInOutBtnClicked() { }

	// RVA: 0x410E208 Offset: 0x410E208 VA: 0x410E208
	private void OnTakePhotoBtnClick() { }

	// RVA: 0x410DCB4 Offset: 0x410DCB4 VA: 0x410DCB4
	public void SetGravityAlignX() { }

	// RVA: 0x410CA08 Offset: 0x410CA08 VA: 0x410CA08
	private void RefreshBGCDN() { }

	// RVA: 0x410E524 Offset: 0x410E524 VA: 0x410E524
	public void .ctor() { }

	// RVA: 0x410E54C Offset: 0x410E54C VA: 0x410E54C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x410E554 Offset: 0x410E554 VA: 0x410E554
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x410E55C Offset: 0x410E55C VA: 0x410E55C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x410E564 Offset: 0x410E564 VA: 0x410E564
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x410E56C Offset: 0x410E56C VA: 0x410E56C
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x410E574 Offset: 0x410E574 VA: 0x410E574
	public void <>iFixBaseProxy_OpenPreview() { }

	// RVA: 0x410E57C Offset: 0x410E57C VA: 0x410E57C
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VerticalPreviewState // TypeDefIndex: 23797
{

	// Fields
	public int value__; // 0x0
	public const UIVerticalPreviewController.VerticalPreviewState None = 0;
	public const UIVerticalPreviewController.VerticalPreviewState BACKPACK = 1;
	public const UIVerticalPreviewController.VerticalPreviewState PERSONZOOMIN = 2;
	public const UIVerticalPreviewController.VerticalPreviewState PERSONZOOMOUT = 3;
}
