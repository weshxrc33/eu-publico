// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewZoomInWithCameraController : UIPopupWindowController // TypeDefIndex: 24318
{

	// Fields
	private UIFrontEndPreviewZoomInWithCameraView m_View; // 0xF0
	private GameObject m_cameraObj; // 0xF8
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x100
	private Action m_CallBack; // 0x108
	private bool m_IsCreated; // 0x110
	private Vector3 m_LastPosition; // 0x114
	private Quaternion m_LastRotation; // 0x120
	private Transform m_Transform; // 0x130

	// Methods

	// RVA: 0x434017C Offset: 0x434017C VA: 0x434017C
	public static ResourceID GetResourceID() { }

	// RVA: 0x4340228 Offset: 0x4340228 VA: 0x4340228 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4340504 Offset: 0x4340504 VA: 0x4340504 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4340854 Offset: 0x4340854 VA: 0x4340854
	public void ShowCamera(ResourceID resId) { }

	// RVA: 0x4340B88 Offset: 0x4340B88 VA: 0x4340B88
	public void SetAvatarPosition(UIMaleAvatar avatar, Vector3 position, Quaternion rotation) { }

	// RVA: 0x4340DAC Offset: 0x4340DAC VA: 0x4340DAC
	public void SetCameraPosition(Vector3 position) { }

	// RVA: 0x4340ED4 Offset: 0x4340ED4 VA: 0x4340ED4
	public void SetFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x4340F44 Offset: 0x4340F44 VA: 0x4340F44
	private void OnBtnCloseClick() { }

	// RVA: 0x4340FA8 Offset: 0x4340FA8 VA: 0x4340FA8
	private void OnZoomCancel() { }

	// RVA: 0x4341034 Offset: 0x4341034 VA: 0x4341034 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x434113C Offset: 0x434113C VA: 0x434113C
	public void .ctor() { }

	// RVA: 0x4341144 Offset: 0x4341144 VA: 0x4341144
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x434114C Offset: 0x434114C VA: 0x434114C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4341154 Offset: 0x4341154 VA: 0x4341154
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
