// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class FieldInfo : MemberInfo, _FieldInfo // TypeDefIndex: 40998
{

	// Properties
	public override MemberTypes MemberType { get; }
	public abstract FieldAttributes Attributes { get; }
	public abstract Type FieldType { get; }
	public bool IsInitOnly { get; }
	public bool IsLiteral { get; }
	public bool IsNotSerialized { get; }
	public bool IsPinvokeImpl { get; }
	public bool IsSpecialName { get; }
	public bool IsStatic { get; }
	public bool IsAssembly { get; }
	public bool IsFamily { get; }
	public bool IsFamilyAndAssembly { get; }
	public bool IsFamilyOrAssembly { get; }
	public bool IsPrivate { get; }
	public bool IsPublic { get; }
	public virtual bool IsSecurityCritical { get; }
	public virtual bool IsSecuritySafeCritical { get; }
	public virtual bool IsSecurityTransparent { get; }
	public abstract RuntimeFieldHandle FieldHandle { get; }

	// Methods

	// RVA: 0x8A68444 Offset: 0x8A68444 VA: 0x8A68444
	protected void .ctor() { }

	// RVA: 0x8A6844C Offset: 0x8A6844C VA: 0x8A6844C Slot: 12
	public override MemberTypes get_MemberType() { }

	//  Slot: 30
	public abstract FieldAttributes get_Attributes();

	//  Slot: 31
	public abstract Type get_FieldType();

	// RVA: 0x8A68454 Offset: 0x8A68454 VA: 0x8A68454 Slot: 32
	public bool get_IsInitOnly() { }

	// RVA: 0x8A68490 Offset: 0x8A68490 VA: 0x8A68490 Slot: 33
	public bool get_IsLiteral() { }

	// RVA: 0x8A684CC Offset: 0x8A684CC VA: 0x8A684CC Slot: 34
	public bool get_IsNotSerialized() { }

	// RVA: 0x8A68508 Offset: 0x8A68508 VA: 0x8A68508 Slot: 35
	public bool get_IsPinvokeImpl() { }

	// RVA: 0x8A68544 Offset: 0x8A68544 VA: 0x8A68544 Slot: 36
	public bool get_IsSpecialName() { }

	// RVA: 0x8A68580 Offset: 0x8A68580 VA: 0x8A68580 Slot: 37
	public bool get_IsStatic() { }

	// RVA: 0x8A685BC Offset: 0x8A685BC VA: 0x8A685BC Slot: 38
	public bool get_IsAssembly() { }

	// RVA: 0x8A68600 Offset: 0x8A68600 VA: 0x8A68600 Slot: 39
	public bool get_IsFamily() { }

	// RVA: 0x8A68644 Offset: 0x8A68644 VA: 0x8A68644 Slot: 40
	public bool get_IsFamilyAndAssembly() { }

	// RVA: 0x8A68688 Offset: 0x8A68688 VA: 0x8A68688 Slot: 41
	public bool get_IsFamilyOrAssembly() { }

	// RVA: 0x8A686CC Offset: 0x8A686CC VA: 0x8A686CC Slot: 42
	public bool get_IsPrivate() { }

	// RVA: 0x8A68710 Offset: 0x8A68710 VA: 0x8A68710 Slot: 43
	public bool get_IsPublic() { }

	// RVA: 0x8A68754 Offset: 0x8A68754 VA: 0x8A68754 Slot: 44
	public virtual bool get_IsSecurityCritical() { }

	// RVA: 0x8A6875C Offset: 0x8A6875C VA: 0x8A6875C Slot: 45
	public virtual bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8A68764 Offset: 0x8A68764 VA: 0x8A68764 Slot: 46
	public virtual bool get_IsSecurityTransparent() { }

	//  Slot: 47
	public abstract RuntimeFieldHandle get_FieldHandle();

	// RVA: 0x8A6876C Offset: 0x8A6876C VA: 0x8A6876C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A68774 Offset: 0x8A68774 VA: 0x8A68774 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6877C Offset: 0x8A6877C VA: 0x8A6877C
	public static bool op_Equality(FieldInfo left, FieldInfo right) { }

	// RVA: 0x8A687D8 Offset: 0x8A687D8 VA: 0x8A687D8
	public static bool op_Inequality(FieldInfo left, FieldInfo right) { }

	//  Slot: 48
	public abstract object GetValue(object obj);

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A68834 Offset: 0x8A68834 VA: 0x8A68834 Slot: 49
	public void SetValue(object obj, object value) { }

	//  Slot: 50
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

	[CLSCompliant(false)]
	// RVA: 0x8A688D8 Offset: 0x8A688D8 VA: 0x8A688D8 Slot: 51
	public virtual void SetValueDirect(TypedReference obj, object value) { }

	[CLSCompliant(false)]
	// RVA: 0x8A6892C Offset: 0x8A6892C VA: 0x8A6892C Slot: 52
	public virtual object GetValueDirect(TypedReference obj) { }

	// RVA: 0x8A68980 Offset: 0x8A68980 VA: 0x8A68980 Slot: 53
	public virtual object GetRawConstantValue() { }

	// RVA: 0x8A689D4 Offset: 0x8A689D4 VA: 0x8A689D4 Slot: 54
	public virtual Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A68A04 Offset: 0x8A68A04 VA: 0x8A68A04 Slot: 55
	public virtual Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x8A68A34 Offset: 0x8A68A34 VA: 0x8A68A34
	private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle) { }

	// RVA: 0x8A68A38 Offset: 0x8A68A38 VA: 0x8A68A38
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle) { }

	[ComVisible(false)]
	// RVA: 0x8A68AB4 Offset: 0x8A68AB4 VA: 0x8A68AB4
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType) { }

	// RVA: 0x8A68B5C Offset: 0x8A68B5C VA: 0x8A68B5C Slot: 56
	internal virtual int GetFieldOffset() { }

	// RVA: 0x8A68BB0 Offset: 0x8A68BB0 VA: 0x8A68BB0
	private MarshalAsAttribute get_marshal_info() { }

	// RVA: 0x8A68BB4 Offset: 0x8A68BB4 VA: 0x8A68BB4
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x8A68E30 Offset: 0x8A68E30 VA: 0x8A68E30
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	// RVA: 0x8A6989C Offset: 0x8A6989C VA: 0x8A6989C Slot: 26
	private void System.Runtime.InteropServices._FieldInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A698D8 Offset: 0x8A698D8 VA: 0x8A698D8 Slot: 25
	private Type System.Runtime.InteropServices._FieldInfo.GetType() { }

	// RVA: 0x8A69914 Offset: 0x8A69914 VA: 0x8A69914 Slot: 27
	private void System.Runtime.InteropServices._FieldInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A69950 Offset: 0x8A69950 VA: 0x8A69950 Slot: 28
	private void System.Runtime.InteropServices._FieldInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6998C Offset: 0x8A6998C VA: 0x8A6998C Slot: 29
	private void System.Runtime.InteropServices._FieldInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
