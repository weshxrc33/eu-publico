// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditTransformGizmoController : UIBaseController // TypeDefIndex: 18819
{

	// Fields
	private UIHudSceneEditTransformGizmoView m_View; // 0xB0
	private Camera m_Camera; // 0xB8
	private SceneEditAgent agent; // 0xC0

	// Properties
	public Camera GameCamera { get; }
	private SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x290215C Offset: 0x290215C VA: 0x290215C
	public Camera get_GameCamera() { }

	// RVA: 0x2902278 Offset: 0x2902278 VA: 0x2902278
	private SceneEditAgent get_Agent() { }

	// RVA: 0x2902388 Offset: 0x2902388 VA: 0x2902388
	public static ResourceID GetResourceID() { }

	// RVA: 0x2902434 Offset: 0x2902434 VA: 0x2902434 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2902630 Offset: 0x2902630 VA: 0x2902630
	private void OnShowGizmo() { }

	// RVA: 0x29028A8 Offset: 0x29028A8 VA: 0x29028A8
	public void LateUpdate() { }

	// RVA: 0x2902BC4 Offset: 0x2902BC4 VA: 0x2902BC4
	public void .ctor() { }

	// RVA: 0x2902C4C Offset: 0x2902C4C VA: 0x2902C4C
	public void <>iFixBaseProxy_OnUIInit() { }
}
