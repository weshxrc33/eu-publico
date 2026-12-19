// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Mono/Coroutine.h")]
[RequiredByNativeCode]
public sealed class Coroutine : YieldInstruction // TypeDefIndex: 42429
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Methods

	// RVA: 0x8D9C188 Offset: 0x8D9C188 VA: 0x8D9C188
	private void .ctor() { }

	// RVA: 0x8D9C190 Offset: 0x8D9C190 VA: 0x8D9C190 Slot: 1
	protected override void Finalize() { }

	[FreeFunction("Coroutine::CleanupCoroutineGC", true)]
	// RVA: 0x8D9C248 Offset: 0x8D9C248 VA: 0x8D9C248
	private static void ReleaseCoroutine(IntPtr ptr) { }
}
