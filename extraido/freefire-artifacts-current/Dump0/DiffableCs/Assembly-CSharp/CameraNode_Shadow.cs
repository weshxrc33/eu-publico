// Dll : Assembly-CSharp.dll
// Namespace: 
public class CameraNode_Shadow : PlanarShadowNode // TypeDefIndex: 815
{

	// Fields
	private Camera m_camera; // 0x20
	public CameraNode_Shadow.CameraStateChanged OnCameraNodeChanged; // 0x28

	// Properties
	public Camera camera { get; set; }

	// Methods

	// RVA: 0x6FBAFDC Offset: 0x6FBAFDC VA: 0x6FBAFDC
	public Camera get_camera() { }

	// RVA: 0x6FBAFE4 Offset: 0x6FBAFE4 VA: 0x6FBAFE4
	public void set_camera(Camera value) { }

	// RVA: 0x6FBB044 Offset: 0x6FBB044 VA: 0x6FBB044
	private void Init() { }

	// RVA: 0x6FBB090 Offset: 0x6FBB090 VA: 0x6FBB090 Slot: 6
	protected override void OnEnableDisable(bool isActive) { }

	// RVA: 0x6FBB0B4 Offset: 0x6FBB0B4 VA: 0x6FBB0B4 Slot: 7
	protected override void OnDestroy() { }

	// RVA: 0x6FBB194 Offset: 0x6FBB194 VA: 0x6FBB194
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CameraStateChanged : MulticastDelegate // TypeDefIndex: 814
{

	// Methods

	// RVA: 0x6FBB450 Offset: 0x6FBB450 VA: 0x6FBB450
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6FBB564 Offset: 0x6FBB564 VA: 0x6FBB564 Slot: 13
	public virtual void Invoke(CameraNode_Shadow node, bool active);

	// RVA: 0x6FBB578 Offset: 0x6FBB578 VA: 0x6FBB578 Slot: 14
	public virtual IAsyncResult BeginInvoke(CameraNode_Shadow node, bool active, AsyncCallback callback, object object);

	// RVA: 0x6FBB63C Offset: 0x6FBB63C VA: 0x6FBB63C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
