// Dll : mscorlib.dll
// Namespace: System.Threading
[IsReadOnly]
public struct AsyncLocalValueChangedArgs<T> // TypeDefIndex: 40248
{

	// Fields
	[CompilerGenerated]
	private readonly T <PreviousValue>k__BackingField; // 0x0
	[CompilerGenerated]
	private readonly T <CurrentValue>k__BackingField; // 0x0
	[CompilerGenerated]
	private readonly bool <ThreadContextChanged>k__BackingField; // 0x0

	// Properties
	public T CurrentValue { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public T get_CurrentValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A15C8 Offset: 0x81A15C8 VA: 0x81A15C8
	|-AsyncLocalValueChangedArgs<object>.get_CurrentValue
	|
	|-RVA: 0x81A1684 Offset: 0x81A1684 VA: 0x81A1684
	|-AsyncLocalValueChangedArgs<__Il2CppFullySharedGenericType>.get_CurrentValue
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(T previousValue, T currentValue, bool contextChanged) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A15D8 Offset: 0x81A15D8 VA: 0x81A15D8
	|-AsyncLocalValueChangedArgs<object>..ctor
	|
	|-RVA: 0x81A183C Offset: 0x81A183C VA: 0x81A183C
	|-AsyncLocalValueChangedArgs<__Il2CppFullySharedGenericType>..ctor
	*/
}
