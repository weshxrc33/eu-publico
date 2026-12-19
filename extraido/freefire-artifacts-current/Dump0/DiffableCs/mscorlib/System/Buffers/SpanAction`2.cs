// Dll : mscorlib.dll
// Namespace: System.Buffers
public sealed class SpanAction<T, TArg> : MulticastDelegate // TypeDefIndex: 41410
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3834 Offset: 0x85F3834 VA: 0x85F3834
	|-SpanAction<char, ValueTuple<object, int, int>>..ctor
	|
	|-RVA: 0x85F39A4 Offset: 0x85F39A4 VA: 0x85F39A4
	|-SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, bool>>..ctor
	|
	|-RVA: 0x85F3B48 Offset: 0x85F3B48 VA: 0x85F3B48
	|-SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>>..ctor
	|
	|-RVA: 0x85F3DFC Offset: 0x85F3DFC VA: 0x85F3DFC
	|-SpanAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(Span<T> span, TArg arg);
	/* GenericInstMethod :
	|
	|-RVA: 0x85F38D8 Offset: 0x85F38D8 VA: 0x85F38D8
	|-SpanAction<char, ValueTuple<object, int, int>>.Invoke
	|
	|-RVA: 0x85F3A48 Offset: 0x85F3A48 VA: 0x85F3A48
	|-SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, bool>>.Invoke
	|
	|-RVA: 0x85F3BEC Offset: 0x85F3BEC VA: 0x85F3BEC
	|-SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>>.Invoke
	|
	|-RVA: 0x85F3EA4 Offset: 0x85F3EA4 VA: 0x85F3EA4
	|-SpanAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}
