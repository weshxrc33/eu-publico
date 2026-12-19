// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlaneNode_Shadow : PlanarShadowNode // TypeDefIndex: 821
{

	// Fields
	private Transform m_transform; // 0x20
	public Renderer shadowPlaneRender; // 0x28
	private float altitude; // 0x30
	private float curError; // 0x34
	public PlaneNode_Shadow.PlaneStateChanged OnPlaneNodeChanged; // 0x38

	// Properties
	public Transform shadowPlaneTrans { get; set; }

	// Methods

	// RVA: 0x6FBEB54 Offset: 0x6FBEB54 VA: 0x6FBEB54
	public Transform get_shadowPlaneTrans() { }

	// RVA: 0x6FBD068 Offset: 0x6FBD068 VA: 0x6FBD068
	public void set_shadowPlaneTrans(Transform value) { }

	// RVA: 0x6FBEB5C Offset: 0x6FBEB5C VA: 0x6FBEB5C
	private void Init() { }

	// RVA: 0x6FBEBC4 Offset: 0x6FBEBC4 VA: 0x6FBEBC4 Slot: 6
	protected override void OnEnableDisable(bool isActive) { }

	// RVA: 0x6FBEBE8 Offset: 0x6FBEBE8 VA: 0x6FBEBE8
	private void LateUpdate() { }

	// RVA: 0x6FBEC84 Offset: 0x6FBEC84 VA: 0x6FBEC84 Slot: 7
	protected override void OnDestroy() { }

	// RVA: 0x6FBED60 Offset: 0x6FBED60 VA: 0x6FBED60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PlaneStateChanged : MulticastDelegate // TypeDefIndex: 820
{

	// Methods

	// RVA: 0x6FBCF54 Offset: 0x6FBCF54 VA: 0x6FBCF54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6FBF014 Offset: 0x6FBF014 VA: 0x6FBF014 Slot: 13
	public virtual void Invoke(PlaneNode_Shadow node, bool active);

	// RVA: 0x6FBF028 Offset: 0x6FBF028 VA: 0x6FBF028 Slot: 14
	public virtual IAsyncResult BeginInvoke(PlaneNode_Shadow node, bool active, AsyncCallback callback, object object);

	// RVA: 0x6FBF0EC Offset: 0x6FBF0EC VA: 0x6FBF0EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
