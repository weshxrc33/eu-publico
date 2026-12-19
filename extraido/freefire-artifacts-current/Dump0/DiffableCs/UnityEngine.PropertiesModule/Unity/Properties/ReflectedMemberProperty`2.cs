// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties
public class ReflectedMemberProperty<TContainer, TValue> : Property<TContainer, TValue> // TypeDefIndex: 44089
{

	// Fields
	private readonly IMemberInfo m_Info; // 0x0
	private readonly bool m_IsStructContainerType; // 0x0
	private ReflectedMemberProperty.GetStructValueAction<TContainer, TValue> m_GetStructValueAction; // 0x0
	private ReflectedMemberProperty.SetStructValueAction<TContainer, TValue> m_SetStructValueAction; // 0x0
	private ReflectedMemberProperty.GetClassValueAction<TContainer, TValue> m_GetClassValueAction; // 0x0
	private ReflectedMemberProperty.SetClassValueAction<TContainer, TValue> m_SetClassValueAction; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private readonly bool <IsReadOnly>k__BackingField; // 0x0

	// Properties
	public override string Name { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1 Slot: 7
	public override string get_Name() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BDD74 Offset: 0x85BDD74 VA: 0x85BDD74
	|-ReflectedMemberProperty<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Name
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(IMemberInfo info, string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BDD7C Offset: 0x85BDD7C VA: 0x85BDD7C
	|-ReflectedMemberProperty<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private sealed class GetStructValueAction<TContainer, TValue> : MulticastDelegate // TypeDefIndex: 44085
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80C9B98 Offset: 0x80C9B98 VA: 0x80C9B98
	|-ReflectedMemberProperty.GetStructValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TValue Invoke(ref TContainer container);
	/* GenericInstMethod :
	|
	|-RVA: 0x80C9C50 Offset: 0x80C9C50 VA: 0x80C9C50
	|-ReflectedMemberProperty.GetStructValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private sealed class SetStructValueAction<TContainer, TValue> : MulticastDelegate // TypeDefIndex: 44086
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4B48 Offset: 0x85C4B48 VA: 0x85C4B48
	|-ReflectedMemberProperty.SetStructValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(ref TContainer container, TValue value);
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4C04 Offset: 0x85C4C04 VA: 0x85C4C04
	|-ReflectedMemberProperty.SetStructValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private sealed class GetClassValueAction<TContainer, TValue> : MulticastDelegate // TypeDefIndex: 44087
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80C985C Offset: 0x80C985C VA: 0x80C985C
	|-ReflectedMemberProperty.GetClassValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TValue Invoke(TContainer container);
	/* GenericInstMethod :
	|
	|-RVA: 0x80C9970 Offset: 0x80C9970 VA: 0x80C9970
	|-ReflectedMemberProperty.GetClassValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
private sealed class SetClassValueAction<TContainer, TValue> : MulticastDelegate // TypeDefIndex: 44088
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4448 Offset: 0x85C4448 VA: 0x85C4448
	|-ReflectedMemberProperty.SetClassValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(TContainer container, TValue value);
	/* GenericInstMethod :
	|
	|-RVA: 0x85C4560 Offset: 0x85C4560 VA: 0x85C4560
	|-ReflectedMemberProperty.SetClassValueAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}
