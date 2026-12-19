// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[RequiredByNativeCode]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[NativeHeader("Runtime/Math/Matrix4x4.h")]
public class BatchRendererGroup // TypeDefIndex: 42773
{

	// Fields
	private IntPtr m_GroupHandle; // 0x10
	private BatchRendererGroup.OnPerformCulling m_PerformCulling; // 0x18

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DBE280 Offset: 0x8DBE280 VA: 0x8DBE280
	private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters, IntPtr userContext) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class OnPerformCulling : MulticastDelegate // TypeDefIndex: 42772
{

	// Methods

	// RVA: 0x8DBEAE4 Offset: 0x8DBEAE4 VA: 0x8DBEAE4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DBEBF8 Offset: 0x8DBEBF8 VA: 0x8DBEBF8 Slot: 13
	public virtual JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, BatchCullingOutput cullingOutput, IntPtr userContext);
}
