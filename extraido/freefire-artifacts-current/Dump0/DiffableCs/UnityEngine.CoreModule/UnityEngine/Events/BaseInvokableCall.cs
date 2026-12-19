// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
internal abstract class BaseInvokableCall // TypeDefIndex: 42511
{

	// Methods

	// RVA: 0x8DB0BCC Offset: 0x8DB0BCC VA: 0x8DB0BCC
	protected void .ctor() { }

	// RVA: 0x8DB0BD4 Offset: 0x8DB0BD4 VA: 0x8DB0BD4
	protected void .ctor(object target, MethodInfo function) { }

	//  Slot: 4
	public abstract void Invoke(object[] args);

	// RVA: -1 Offset: -1
	protected static void ThrowOnInvalidArg<T>(object arg) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D4670 Offset: 0x78D4670 VA: 0x78D4670
	|-BaseInvokableCall.ThrowOnInvalidArg<bool>
	|
	|-RVA: 0x78D47FC Offset: 0x78D47FC VA: 0x78D47FC
	|-BaseInvokableCall.ThrowOnInvalidArg<Color>
	|
	|-RVA: 0x78D4988 Offset: 0x78D4988 VA: 0x78D4988
	|-BaseInvokableCall.ThrowOnInvalidArg<int>
	|
	|-RVA: 0x78D4B14 Offset: 0x78D4B14 VA: 0x78D4B14
	|-BaseInvokableCall.ThrowOnInvalidArg<object>
	|
	|-RVA: 0x78D4CA0 Offset: 0x78D4CA0 VA: 0x78D4CA0
	|-BaseInvokableCall.ThrowOnInvalidArg<float>
	|
	|-RVA: 0x78D4E2C Offset: 0x78D4E2C VA: 0x78D4E2C
	|-BaseInvokableCall.ThrowOnInvalidArg<TypeInfo>
	|
	|-RVA: 0x78D4FB8 Offset: 0x78D4FB8 VA: 0x78D4FB8
	|-BaseInvokableCall.ThrowOnInvalidArg<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8DB0CE0 Offset: 0x8DB0CE0 VA: 0x8DB0CE0
	protected static bool AllowInvoke(Delegate delegate) { }

	//  Slot: 5
	public abstract bool Find(object targetObj, MethodInfo method);
}
