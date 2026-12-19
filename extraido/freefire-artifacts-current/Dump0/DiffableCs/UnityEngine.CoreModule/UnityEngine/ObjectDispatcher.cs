// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Misc/ObjectDispatcher.h")]
[StaticAccessor("GetObjectDispatcher()")]
[RequiredByNativeCode]
internal sealed class ObjectDispatcher // TypeDefIndex: 42382
{

	// Fields
	private IntPtr m_Ptr; // 0x10
	private static Action<Object[], IntPtr, IntPtr, int, int, Action<TypeDispatchData>> s_TypeDispatch; // 0x0
	private static Action<IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, int, Action<TransformDispatchData>> s_TransformDispatch; // 0x8

	// Methods

	// RVA: 0x8D95198 Offset: 0x8D95198 VA: 0x8D95198
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 42381
{

	// Fields
	public static readonly ObjectDispatcher.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8D952D8 Offset: 0x8D952D8 VA: 0x8D952D8
	private static void .cctor() { }

	// RVA: 0x8D9533C Offset: 0x8D9533C VA: 0x8D9533C
	public void .ctor() { }

	// RVA: 0x8D95344 Offset: 0x8D95344 VA: 0x8D95344
	internal void <.cctor>b__54_0(Object[] changed, IntPtr changedID, IntPtr destroyedID, int changedCount, int destroyedCount, Action<TypeDispatchData> callback) { }

	// RVA: 0x8D95444 Offset: 0x8D95444 VA: 0x8D95444
	internal void <.cctor>b__54_1(IntPtr transformed, IntPtr parents, IntPtr localToWorldMatrices, IntPtr positions, IntPtr rotations, IntPtr scales, int count, Action<TransformDispatchData> callback) { }
}
