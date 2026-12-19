// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableDrawRenderersUtility.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderContext.bindings.h")]
[NativeType("Runtime/Graphics/ScriptableRenderLoop/ScriptableRenderContext.h")]
public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext> // TypeDefIndex: 42778
{

	// Fields
	private static readonly ShaderTagId kRenderTypeTag; // 0x0
	private IntPtr m_Ptr; // 0x0

	// Methods

	// RVA: 0x8DC091C Offset: 0x8DC091C VA: 0x8DC091C
	private void GetCameras_Internal(Type listType, object resultList) { }

	// RVA: 0x8DC0514 Offset: 0x8DC0514 VA: 0x8DC0514
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0x8DC051C Offset: 0x8DC051C VA: 0x8DC051C
	internal void GetCameras(List<Camera> results) { }

	// RVA: 0x8DC0B00 Offset: 0x8DC0B00 VA: 0x8DC0B00 Slot: 4
	public bool Equals(ScriptableRenderContext other) { }

	// RVA: 0x8DC0BF0 Offset: 0x8DC0BF0 VA: 0x8DC0BF0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8DC0CFC Offset: 0x8DC0CFC VA: 0x8DC0CFC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DC0D10 Offset: 0x8DC0D10 VA: 0x8DC0D10
	private static void .cctor() { }

	// RVA: 0x8DC09D0 Offset: 0x8DC09D0 VA: 0x8DC09D0
	private static void GetCameras_Internal_Injected(ref ScriptableRenderContext _unity_self, Type listType, object resultList) { }
}
