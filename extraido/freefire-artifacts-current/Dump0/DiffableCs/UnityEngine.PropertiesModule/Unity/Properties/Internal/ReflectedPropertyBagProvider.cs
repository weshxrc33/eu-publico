// Dll : UnityEngine.PropertiesModule.dll
// Namespace: Unity.Properties.Internal
internal class ReflectedPropertyBagProvider // TypeDefIndex: 44176
{

	// Fields
	private readonly MethodInfo m_CreatePropertyMethod; // 0x10
	private readonly MethodInfo m_CreatePropertyBagMethod; // 0x18
	private readonly MethodInfo m_CreateIndexedCollectionPropertyBagMethod; // 0x20
	private readonly MethodInfo m_CreateSetPropertyBagMethod; // 0x28
	private readonly MethodInfo m_CreateKeyValueCollectionPropertyBagMethod; // 0x30
	private readonly MethodInfo m_CreateKeyValuePairPropertyBagMethod; // 0x38
	private readonly MethodInfo m_CreateArrayPropertyBagMethod; // 0x40
	private readonly MethodInfo m_CreateListPropertyBagMethod; // 0x48
	private readonly MethodInfo m_CreateHashSetPropertyBagMethod; // 0x50
	private readonly MethodInfo m_CreateDictionaryPropertyBagMethod; // 0x58

	// Methods

	// RVA: 0x8E2C718 Offset: 0x8E2C718 VA: 0x8E2C718
	public void .ctor() { }

	// RVA: 0x8E2CB4C Offset: 0x8E2CB4C VA: 0x8E2CB4C
	public IPropertyBag CreatePropertyBag(Type type) { }

	// RVA: -1 Offset: -1
	public IPropertyBag<TContainer> CreatePropertyBag<TContainer>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79969EC Offset: 0x79969EC VA: 0x79969EC
	|-ReflectedPropertyBagProvider.CreatePropertyBag<__Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private void CreateProperty<TContainer, TValue>(IMemberInfo member, ReflectedPropertyBag<TContainer> propertyBag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7996774 Offset: 0x7996774 VA: 0x7996774
	|-ReflectedPropertyBagProvider.CreateProperty<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<TList> CreateIndexedCollectionPropertyBag<TList, TElement>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7996424 Offset: 0x7996424 VA: 0x7996424
	|-ReflectedPropertyBagProvider.CreateIndexedCollectionPropertyBag<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<TSet> CreateSetPropertyBag<TSet, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7998610 Offset: 0x7998610 VA: 0x7998610
	|-ReflectedPropertyBagProvider.CreateSetPropertyBag<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<TDictionary> CreateKeyValueCollectionPropertyBag<TDictionary, TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79964F8 Offset: 0x79964F8 VA: 0x79964F8
	|-ReflectedPropertyBagProvider.CreateKeyValueCollectionPropertyBag<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<KeyValuePair<TKey, TValue>> CreateKeyValuePairPropertyBag<TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79965CC Offset: 0x79965CC VA: 0x79965CC
	|-ReflectedPropertyBagProvider.CreateKeyValuePairPropertyBag<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<TElement[]> CreateArrayPropertyBag<TElement>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79961A8 Offset: 0x79961A8 VA: 0x79961A8
	|-ReflectedPropertyBagProvider.CreateArrayPropertyBag<__Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<List<TElement>> CreateListPropertyBag<TElement>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79966A0 Offset: 0x79966A0 VA: 0x79966A0
	|-ReflectedPropertyBagProvider.CreateListPropertyBag<__Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<HashSet<TElement>> CreateHashSetPropertyBag<TElement>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7996350 Offset: 0x7996350 VA: 0x7996350
	|-ReflectedPropertyBagProvider.CreateHashSetPropertyBag<__Il2CppFullySharedGenericType>
	*/

	[Preserve]
	// RVA: -1 Offset: -1
	private IPropertyBag<Dictionary<TKey, TValue>> CreateDictionaryPropertyBag<TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x799627C Offset: 0x799627C VA: 0x799627C
	|-ReflectedPropertyBagProvider.CreateDictionaryPropertyBag<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: 0x8E2CCA4 Offset: 0x8E2CCA4 VA: 0x8E2CCA4
	private static IEnumerable<MemberInfo> GetPropertyMembers(Type type) { }

	// RVA: 0x8E2CD64 Offset: 0x8E2CD64 VA: 0x8E2CD64
	private static bool IsValidMember(MemberInfo memberInfo) { }

	// RVA: 0x8E2CECC Offset: 0x8E2CECC VA: 0x8E2CECC
	private static bool IsValidPropertyType(Type type) { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44174
{

	// Fields
	public static readonly ReflectedPropertyBagProvider.<>c <>9; // 0x0
	public static Func<MethodInfo, bool> <>9__10_0; // 0x8
	public static Func<MemberInfo, int> <>9__22_0; // 0x10

	// Methods

	// RVA: 0x8E2CFD8 Offset: 0x8E2CFD8 VA: 0x8E2CFD8
	private static void .cctor() { }

	// RVA: 0x8E2D03C Offset: 0x8E2D03C VA: 0x8E2D03C
	public void .ctor() { }

	// RVA: 0x8E2D044 Offset: 0x8E2D044 VA: 0x8E2D044
	internal bool <.ctor>b__10_0(MethodInfo x) { }

	// RVA: 0x8E2D0E0 Offset: 0x8E2D0E0 VA: 0x8E2D0E0
	internal int <GetPropertyMembers>b__22_0(MemberInfo x) { }
}

// Dll : UnityEngine.PropertiesModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetPropertyMembers>d__22 : IEnumerable<MemberInfo>, IEnumerable, IEnumerator<MemberInfo>, IEnumerator, IDisposable // TypeDefIndex: 44175
{

	// Fields
	private int <>1__state; // 0x10
	private MemberInfo <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	private Type type; // 0x28
	public Type <>3__type; // 0x30
	private IOrderedEnumerable<MemberInfo> <members>5__1; // 0x38
	private IEnumerator<MemberInfo> <>s__2; // 0x40
	private MemberInfo <member>5__3; // 0x48
	private bool <hasDontCreatePropertyAttribute>5__4; // 0x50
	private bool <hasCreatePropertyAttribute>5__5; // 0x51
	private bool <hasNonSerializedAttribute>5__6; // 0x52
	private bool <hasSerializedFieldAttribute>5__7; // 0x53
	private FieldInfo <field>5__8; // 0x58

	// Properties
	private MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8E2CD2C Offset: 0x8E2CD2C VA: 0x8E2CD2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8E2D11C Offset: 0x8E2D11C VA: 0x8E2D11C Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8E2D220 Offset: 0x8E2D220 VA: 0x8E2D220 Slot: 8
	private bool MoveNext() { }

	// RVA: 0x8E2DB9C Offset: 0x8E2DB9C VA: 0x8E2DB9C
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x8E2DCB0 Offset: 0x8E2DCB0 VA: 0x8E2DCB0 Slot: 6
	private MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8E2DCB8 Offset: 0x8E2DCB8 VA: 0x8E2DCB8 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8E2DCF8 Offset: 0x8E2DCF8 VA: 0x8E2DCF8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8E2DD00 Offset: 0x8E2DD00 VA: 0x8E2DD00 Slot: 4
	private IEnumerator<MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8E2DDA8 Offset: 0x8E2DDA8 VA: 0x8E2DDA8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
