// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class PropertyInfo : MemberInfo, _PropertyInfo // TypeDefIndex: 41027
{

	// Properties
	public override MemberTypes MemberType { get; }
	public abstract Type PropertyType { get; }
	public abstract PropertyAttributes Attributes { get; }
	public bool IsSpecialName { get; }
	public abstract bool CanRead { get; }
	public abstract bool CanWrite { get; }
	public virtual MethodInfo GetMethod { get; }
	public virtual MethodInfo SetMethod { get; }

	// Methods

	// RVA: 0x8A6EEA8 Offset: 0x8A6EEA8 VA: 0x8A6EEA8
	protected void .ctor() { }

	// RVA: 0x8A6EEB0 Offset: 0x8A6EEB0 VA: 0x8A6EEB0 Slot: 12
	public override MemberTypes get_MemberType() { }

	//  Slot: 30
	public abstract Type get_PropertyType();

	//  Slot: 31
	public abstract ParameterInfo[] GetIndexParameters();

	//  Slot: 32
	public abstract PropertyAttributes get_Attributes();

	// RVA: 0x8A6EEB8 Offset: 0x8A6EEB8 VA: 0x8A6EEB8 Slot: 33
	public bool get_IsSpecialName() { }

	//  Slot: 34
	public abstract bool get_CanRead();

	//  Slot: 35
	public abstract bool get_CanWrite();

	// RVA: 0x8A6EEF4 Offset: 0x8A6EEF4 VA: 0x8A6EEF4 Slot: 36
	public MethodInfo[] GetAccessors() { }

	//  Slot: 37
	public abstract MethodInfo[] GetAccessors(bool nonPublic);

	// RVA: 0x8A6EF2C Offset: 0x8A6EF2C VA: 0x8A6EF2C Slot: 38
	public virtual MethodInfo get_GetMethod() { }

	// RVA: 0x8A6EF64 Offset: 0x8A6EF64 VA: 0x8A6EF64 Slot: 39
	public MethodInfo GetGetMethod() { }

	//  Slot: 40
	public abstract MethodInfo GetGetMethod(bool nonPublic);

	// RVA: 0x8A6EF9C Offset: 0x8A6EF9C VA: 0x8A6EF9C Slot: 41
	public virtual MethodInfo get_SetMethod() { }

	// RVA: 0x8A6EFD4 Offset: 0x8A6EFD4 VA: 0x8A6EFD4 Slot: 42
	public MethodInfo GetSetMethod() { }

	//  Slot: 43
	public abstract MethodInfo GetSetMethod(bool nonPublic);

	// RVA: 0x8A6F00C Offset: 0x8A6F00C VA: 0x8A6F00C Slot: 44
	public virtual Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A6F050 Offset: 0x8A6F050 VA: 0x8A6F050 Slot: 45
	public virtual Type[] GetRequiredCustomModifiers() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A6F094 Offset: 0x8A6F094 VA: 0x8A6F094
	public object GetValue(object obj) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A6F0D4 Offset: 0x8A6F0D4 VA: 0x8A6F0D4 Slot: 46
	public virtual object GetValue(object obj, object[] index) { }

	//  Slot: 47
	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	// RVA: 0x8A6F12C Offset: 0x8A6F12C VA: 0x8A6F12C Slot: 48
	public virtual object GetConstantValue() { }

	// RVA: 0x8A6F15C Offset: 0x8A6F15C VA: 0x8A6F15C Slot: 49
	public virtual object GetRawConstantValue() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A6F18C Offset: 0x8A6F18C VA: 0x8A6F18C
	public void SetValue(object obj, object value) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x8A6F1DC Offset: 0x8A6F1DC VA: 0x8A6F1DC Slot: 50
	public virtual void SetValue(object obj, object value, object[] index) { }

	//  Slot: 51
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	// RVA: 0x8A6F23C Offset: 0x8A6F23C VA: 0x8A6F23C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A6F244 Offset: 0x8A6F244 VA: 0x8A6F244 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6AB24 Offset: 0x8A6AB24 VA: 0x8A6AB24
	public static bool op_Equality(PropertyInfo left, PropertyInfo right) { }

	// RVA: 0x8A6AAC8 Offset: 0x8A6AAC8 VA: 0x8A6AAC8
	public static bool op_Inequality(PropertyInfo left, PropertyInfo right) { }

	// RVA: 0x8A6F24C Offset: 0x8A6F24C VA: 0x8A6F24C Slot: 25
	private void System.Runtime.InteropServices._PropertyInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6F288 Offset: 0x8A6F288 VA: 0x8A6F288 Slot: 29
	private Type System.Runtime.InteropServices._PropertyInfo.GetType() { }

	// RVA: 0x8A6F2C4 Offset: 0x8A6F2C4 VA: 0x8A6F2C4 Slot: 26
	private void System.Runtime.InteropServices._PropertyInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6F300 Offset: 0x8A6F300 VA: 0x8A6F300 Slot: 27
	private void System.Runtime.InteropServices._PropertyInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6F33C Offset: 0x8A6F33C VA: 0x8A6F33C Slot: 28
	private void System.Runtime.InteropServices._PropertyInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
