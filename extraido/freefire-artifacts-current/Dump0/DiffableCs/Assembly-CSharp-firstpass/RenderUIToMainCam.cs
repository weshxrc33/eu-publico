// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent]
public class RenderUIToMainCam : MonoBehaviour // TypeDefIndex: 41731
{

	// Fields
	public Camera MainCamera; // 0x20
	public UICamera UICamera; // 0x28
	public static RenderUIToMainCam Instance; // 0x0
	public bool UsingCommandBuffer; // 0x30
	public bool OptDcOnWillRender; // 0x31
	public bool DestroyForPostEffect; // 0x32
	private int m_CullingMask; // 0x34
	private bool m_EnableDrawing; // 0x38

	// Properties
	public bool EnableDrawing { get; set; }

	// Methods

	// RVA: 0x14FC9FC Offset: 0x14FC9FC VA: 0x14FC9FC
	public bool get_EnableDrawing() { }

	// RVA: 0x14FCA04 Offset: 0x14FCA04 VA: 0x14FCA04
	public void set_EnableDrawing(bool value) { }

	// RVA: 0x14FCA0C Offset: 0x14FCA0C VA: 0x14FCA0C
	public void OnScreenSizeChanged() { }

	// RVA: 0x14FCA10 Offset: 0x14FCA10 VA: 0x14FCA10
	public static void DestroyInstance() { }

	// RVA: 0x14FCA14 Offset: 0x14FCA14 VA: 0x14FCA14
	public void SetHasPostEffect(bool has) { }

	// RVA: 0x14FCA18 Offset: 0x14FCA18 VA: 0x14FCA18
	public void AddRenderers(ICollection<Renderer> rs, bool useSharedMat) { }

	// RVA: 0x14FCA1C Offset: 0x14FCA1C VA: 0x14FCA1C
	public void AddRenderer(Renderer r, bool useSharedMat) { }

	// RVA: 0x14FCA20 Offset: 0x14FCA20 VA: 0x14FCA20
	public void RemoveRenderers(ICollection<Renderer> rs) { }

	// RVA: 0x14FCA24 Offset: 0x14FCA24 VA: 0x14FCA24
	public void RemoveRenderer(Renderer r) { }

	// RVA: 0x14FCA28 Offset: 0x14FCA28 VA: 0x14FCA28
	public void AddOnWillRenderObject(MonoBehaviour bev, Action func) { }

	// RVA: 0x14FCA2C Offset: 0x14FCA2C VA: 0x14FCA2C
	public void RemoveOnWillRenderObject(MonoBehaviour bev) { }

	// RVA: 0x14FCA30 Offset: 0x14FCA30 VA: 0x14FCA30
	public int GetCullingMask() { }

	// RVA: 0x14FCA38 Offset: 0x14FCA38 VA: 0x14FCA38
	public void .ctor() { }
}
