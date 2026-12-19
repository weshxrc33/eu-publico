// Dll : Assembly-CSharp.dll
// Namespace: 
public class RenderNode_Shadow : PlanarShadowNode // TypeDefIndex: 823
{

	// Fields
	private Renderer m_Renderer; // 0x20
	public CommandBuffer commandBuffer; // 0x28
	private ShadowCastingMode shadowCastingMode; // 0x30
	public RenderNode_Shadow.RenderNodeActiveChanged OnRenderNodeChanged; // 0x38
	public int subMeshCnt; // 0x40

	// Properties
	public Renderer Render { get; set; }

	// Methods

	// RVA: 0x6FBF0F8 Offset: 0x6FBF0F8 VA: 0x6FBF0F8
	public Renderer get_Render() { }

	// RVA: 0x6FBCF2C Offset: 0x6FBCF2C VA: 0x6FBCF2C
	public void set_Render(Renderer value) { }

	// RVA: 0x6FBF248 Offset: 0x6FBF248 VA: 0x6FBF248 Slot: 6
	protected override void OnEnableDisable(bool isActive) { }

	// RVA: 0x6FBF100 Offset: 0x6FBF100 VA: 0x6FBF100
	private void Init() { }

	// RVA: 0x6FBF294 Offset: 0x6FBF294 VA: 0x6FBF294
	private void LateUpdate() { }

	// RVA: 0x6FBF394 Offset: 0x6FBF394 VA: 0x6FBF394 Slot: 7
	protected override void OnDestroy() { }

	// RVA: 0x6FBF49C Offset: 0x6FBF49C VA: 0x6FBF49C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RenderNodeActiveChanged : MulticastDelegate // TypeDefIndex: 822
{

	// Methods

	// RVA: 0x6FBCBBC Offset: 0x6FBCBBC VA: 0x6FBCBBC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6FBF750 Offset: 0x6FBF750 VA: 0x6FBF750 Slot: 13
	public virtual void Invoke(RenderNode_Shadow node, bool active);

	// RVA: 0x6FBF764 Offset: 0x6FBF764 VA: 0x6FBF764 Slot: 14
	public virtual IAsyncResult BeginInvoke(RenderNode_Shadow node, bool active, AsyncCallback callback, object object);

	// RVA: 0x6FBF828 Offset: 0x6FBF828 VA: 0x6FBF828 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
