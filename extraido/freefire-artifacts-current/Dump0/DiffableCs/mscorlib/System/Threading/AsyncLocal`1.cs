// Dll : mscorlib.dll
// Namespace: System.Threading
public sealed class AsyncLocal<T> : IAsyncLocal // TypeDefIndex: 40246
{

	// Fields
	private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler; // 0x0

	// Properties
	public T Value { set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1B0C Offset: 0x81A1B0C VA: 0x81A1B0C
	|-AsyncLocal<object>..ctor
	|
	|-RVA: 0x81A1DBC Offset: 0x81A1DBC VA: 0x81A1DBC
	|-AsyncLocal<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void set_Value(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1B40 Offset: 0x81A1B40 VA: 0x81A1B40
	|-AsyncLocal<object>.set_Value
	|
	|-RVA: 0x81A1DF0 Offset: 0x81A1DF0 VA: 0x81A1DF0
	|-AsyncLocal<__Il2CppFullySharedGenericType>.set_Value
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private void System.Threading.IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81A1BB8 Offset: 0x81A1BB8 VA: 0x81A1BB8
	|-AsyncLocal<object>.System.Threading.IAsyncLocal.OnValueChanged
	|
	|-RVA: 0x81A1F70 Offset: 0x81A1F70 VA: 0x81A1F70
	|-AsyncLocal<__Il2CppFullySharedGenericType>.System.Threading.IAsyncLocal.OnValueChanged
	*/
}
