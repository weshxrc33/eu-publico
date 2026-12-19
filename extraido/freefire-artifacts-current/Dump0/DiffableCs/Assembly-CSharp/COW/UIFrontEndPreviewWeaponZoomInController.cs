// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewWeaponZoomInController : UIPopupWindowController // TypeDefIndex: 24317
{

	// Fields
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xF0
	private UIFrontEndPreviewWeaponZoomInView m_View; // 0xF8
	private GameObject m_ItemCameraGo; // 0x100
	private Camera m_ItemCamera; // 0x108
	private GameObject m_ZoomItem; // 0x110
	private Action m_CallBack; // 0x118
	private bool m_IsCreated; // 0x120
	private bool m_CanRotated; // 0x121
	private const float m_RotateRate = 0.5;

	// Methods

	// RVA: 0x433F118 Offset: 0x433F118 VA: 0x433F118
	public static ResourceID GetResourceID() { }

	// RVA: 0x433F1C4 Offset: 0x433F1C4 VA: 0x433F1C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x433F73C Offset: 0x433F73C VA: 0x433F73C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x433FBB8 Offset: 0x433FBB8 VA: 0x433FBB8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x433FA98 Offset: 0x433FA98 VA: 0x433FA98
	private void SetItemCamState(bool enabled) { }

	// RVA: 0x433FC18 Offset: 0x433FC18 VA: 0x433FC18
	private void Rotate3DModel() { }

	// RVA: 0x433FE70 Offset: 0x433FE70 VA: 0x433FE70
	private void Update() { }

	// RVA: 0x433FEEC Offset: 0x433FEEC VA: 0x433FEEC
	private void OnBtnCloseClick() { }

	// RVA: 0x433FF8C Offset: 0x433FF8C VA: 0x433FF8C
	private void OnZoomCancel() { }

	// RVA: 0x433FFEC Offset: 0x433FFEC VA: 0x433FFEC
	private void OnZoomClose() { }

	// RVA: 0x434004C Offset: 0x434004C VA: 0x434004C Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x4340154 Offset: 0x4340154 VA: 0x4340154
	public void .ctor() { }

	// RVA: 0x434015C Offset: 0x434015C VA: 0x434015C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4340164 Offset: 0x4340164 VA: 0x4340164
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x434016C Offset: 0x434016C VA: 0x434016C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x4340174 Offset: 0x4340174 VA: 0x4340174
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
