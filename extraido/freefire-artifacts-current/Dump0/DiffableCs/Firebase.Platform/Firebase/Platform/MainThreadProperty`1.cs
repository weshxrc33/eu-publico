// Dll : Firebase.Platform.dll
// Namespace: Firebase.Platform
internal class MainThreadProperty<T> // TypeDefIndex: 44344
{

	// Fields
	private Func<T> getPropertyDelegate; // 0x0
	private int lastGetPropertyTickCount; // 0x0
	private T cachedValue; // 0x0

	// Properties
	public T Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Func<T> getPropertyDelegate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841A9E0 Offset: 0x841A9E0 VA: 0x841A9E0
	|-MainThreadProperty<bool>..ctor
	|
	|-RVA: 0x841AF94 Offset: 0x841AF94 VA: 0x841AF94
	|-MainThreadProperty<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841AA1C Offset: 0x841AA1C VA: 0x841AA1C
	|-MainThreadProperty<bool>.get_Value
	|
	|-RVA: 0x841B06C Offset: 0x841B06C VA: 0x841B06C
	|-MainThreadProperty<__Il2CppFullySharedGenericType>.get_Value
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private T <get_Value>b__5_0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841AE34 Offset: 0x841AE34 VA: 0x841AE34
	|-MainThreadProperty<bool>.<get_Value>b__5_0
	|
	|-RVA: 0x841B728 Offset: 0x841B728 VA: 0x841B728
	|-MainThreadProperty<__Il2CppFullySharedGenericType>.<get_Value>b__5_0
	*/
}
