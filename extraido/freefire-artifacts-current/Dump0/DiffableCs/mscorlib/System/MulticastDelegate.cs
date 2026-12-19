// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public abstract class MulticastDelegate : Delegate // TypeDefIndex: 40198
{

	// Fields
	private Delegate[] delegates; // 0x78

	// Methods

	// RVA: 0x8BCD990 Offset: 0x8BCD990 VA: 0x8BCD990 Slot: 9
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BCD994 Offset: 0x8BCD994 VA: 0x8BCD994 Slot: 6
	protected sealed override object DynamicInvokeImpl(object[] args) { }

	// RVA: 0x8BCDA48 Offset: 0x8BCDA48 VA: 0x8BCDA48 Slot: 0
	public sealed override bool Equals(object obj) { }

	// RVA: 0x8BCDB94 Offset: 0x8BCDB94 VA: 0x8BCDB94 Slot: 2
	public sealed override int GetHashCode() { }

	// RVA: 0x8BCDB98 Offset: 0x8BCDB98 VA: 0x8BCDB98 Slot: 8
	protected override MethodInfo GetMethodImpl() { }

	// RVA: 0x8BCDBFC Offset: 0x8BCDBFC VA: 0x8BCDBFC Slot: 10
	public sealed override Delegate[] GetInvocationList() { }

	// RVA: 0x8BCDD04 Offset: 0x8BCDD04 VA: 0x8BCDD04 Slot: 11
	protected sealed override Delegate CombineImpl(Delegate follow) { }

	// RVA: 0x8BCDFF8 Offset: 0x8BCDFF8 VA: 0x8BCDFF8
	private int LastIndexOf(Delegate[] haystack, Delegate[] needle) { }

	// RVA: 0x8BCE15C Offset: 0x8BCE15C VA: 0x8BCE15C Slot: 12
	protected sealed override Delegate RemoveImpl(Delegate value) { }
}
