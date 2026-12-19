// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public abstract class RenderPipeline // TypeDefIndex: 42775
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <disposed>k__BackingField; // 0x10

	// Properties
	public bool disposed { get; set; }

	// Methods

	//  Slot: 4
	protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

	// RVA: -1 Offset: -1 Slot: 5
	protected virtual void ProcessRenderRequests<RequestData>(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79989CC Offset: 0x79989CC VA: 0x79989CC
	|-RenderPipeline.ProcessRenderRequests<object>
	|
	|-RVA: 0x79989D0 Offset: 0x79989D0 VA: 0x79989D0
	|-RenderPipeline.ProcessRenderRequests<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8DBF018 Offset: 0x8DBF018 VA: 0x8DBF018 Slot: 6
	protected virtual void Render(ScriptableRenderContext context, List<Camera> cameras) { }

	// RVA: 0x8DBF0A0 Offset: 0x8DBF0A0 VA: 0x8DBF0A0
	internal void InternalRender(ScriptableRenderContext context, List<Camera> cameras) { }

	// RVA: -1 Offset: -1
	internal void InternalProcessRenderRequests<RequestData>(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79986E4 Offset: 0x79986E4 VA: 0x79986E4
	|-RenderPipeline.InternalProcessRenderRequests<object>
	|
	|-RVA: 0x79987D4 Offset: 0x79987D4 VA: 0x79987D4
	|-RenderPipeline.InternalProcessRenderRequests<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: 0x8DBF154 Offset: 0x8DBF154 VA: 0x8DBF154
	public bool get_disposed() { }

	[CompilerGenerated]
	// RVA: 0x8DBF15C Offset: 0x8DBF15C VA: 0x8DBF15C
	private void set_disposed(bool value) { }

	// RVA: 0x8DBF164 Offset: 0x8DBF164 VA: 0x8DBF164
	internal void Dispose() { }

	// RVA: 0x8DBF1F0 Offset: 0x8DBF1F0 VA: 0x8DBF1F0 Slot: 7
	protected virtual void Dispose(bool disposing) { }
}
