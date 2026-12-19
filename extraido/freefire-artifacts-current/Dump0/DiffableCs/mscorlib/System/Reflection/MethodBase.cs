// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class MethodBase : MemberInfo, _MethodBase // TypeDefIndex: 41012
{

	// Properties
	public abstract MethodAttributes Attributes { get; }
	public virtual MethodImplAttributes MethodImplementationFlags { get; }
	public virtual CallingConventions CallingConvention { get; }
	public bool IsAbstract { get; }
	public bool IsConstructor { get; }
	public bool IsFinal { get; }
	public bool IsHideBySig { get; }
	public bool IsSpecialName { get; }
	public bool IsStatic { get; }
	public bool IsVirtual { get; }
	public bool IsAssembly { get; }
	public bool IsFamily { get; }
	public bool IsFamilyAndAssembly { get; }
	public bool IsFamilyOrAssembly { get; }
	public bool IsPrivate { get; }
	public bool IsPublic { get; }
	public virtual bool IsConstructedGenericMethod { get; }
	public virtual bool IsGenericMethod { get; }
	public virtual bool IsGenericMethodDefinition { get; }
	public virtual bool ContainsGenericParameters { get; }
	public abstract RuntimeMethodHandle MethodHandle { get; }
	public virtual bool IsSecurityCritical { get; }
	public virtual bool IsSecuritySafeCritical { get; }
	public virtual bool IsSecurityTransparent { get; }

	// Methods

	// RVA: 0x8A66FB4 Offset: 0x8A66FB4 VA: 0x8A66FB4
	protected void .ctor() { }

	//  Slot: 30
	public abstract ParameterInfo[] GetParameters();

	//  Slot: 31
	public abstract MethodAttributes get_Attributes();

	// RVA: 0x8A6AD04 Offset: 0x8A6AD04 VA: 0x8A6AD04 Slot: 32
	public virtual MethodImplAttributes get_MethodImplementationFlags() { }

	//  Slot: 33
	public abstract MethodImplAttributes GetMethodImplementationFlags();

	// RVA: 0x8A6AD38 Offset: 0x8A6AD38 VA: 0x8A6AD38 Slot: 34
	public virtual MethodBody GetMethodBody() { }

	// RVA: 0x8A6AD78 Offset: 0x8A6AD78 VA: 0x8A6AD78 Slot: 35
	public virtual CallingConventions get_CallingConvention() { }

	// RVA: 0x8A6AD80 Offset: 0x8A6AD80 VA: 0x8A6AD80 Slot: 36
	public bool get_IsAbstract() { }

	// RVA: 0x8A6ADBC Offset: 0x8A6ADBC VA: 0x8A6ADBC Slot: 37
	public bool get_IsConstructor() { }

	// RVA: 0x8A6AE7C Offset: 0x8A6AE7C VA: 0x8A6AE7C Slot: 38
	public bool get_IsFinal() { }

	// RVA: 0x8A6AEB8 Offset: 0x8A6AEB8 VA: 0x8A6AEB8 Slot: 39
	public bool get_IsHideBySig() { }

	// RVA: 0x8A6AEF4 Offset: 0x8A6AEF4 VA: 0x8A6AEF4 Slot: 40
	public bool get_IsSpecialName() { }

	// RVA: 0x8A67DC0 Offset: 0x8A67DC0 VA: 0x8A67DC0 Slot: 41
	public bool get_IsStatic() { }

	// RVA: 0x8A6AF30 Offset: 0x8A6AF30 VA: 0x8A6AF30 Slot: 42
	public bool get_IsVirtual() { }

	// RVA: 0x8A6AF6C Offset: 0x8A6AF6C VA: 0x8A6AF6C Slot: 43
	public bool get_IsAssembly() { }

	// RVA: 0x8A6AFB0 Offset: 0x8A6AFB0 VA: 0x8A6AFB0 Slot: 44
	public bool get_IsFamily() { }

	// RVA: 0x8A6AFF4 Offset: 0x8A6AFF4 VA: 0x8A6AFF4 Slot: 45
	public bool get_IsFamilyAndAssembly() { }

	// RVA: 0x8A6B038 Offset: 0x8A6B038 VA: 0x8A6B038 Slot: 46
	public bool get_IsFamilyOrAssembly() { }

	// RVA: 0x8A6B07C Offset: 0x8A6B07C VA: 0x8A6B07C Slot: 47
	public bool get_IsPrivate() { }

	// RVA: 0x8A6B0C0 Offset: 0x8A6B0C0 VA: 0x8A6B0C0 Slot: 48
	public bool get_IsPublic() { }

	// RVA: 0x8A6B104 Offset: 0x8A6B104 VA: 0x8A6B104 Slot: 49
	public virtual bool get_IsConstructedGenericMethod() { }

	// RVA: 0x8A6B160 Offset: 0x8A6B160 VA: 0x8A6B160 Slot: 50
	public virtual bool get_IsGenericMethod() { }

	// RVA: 0x8A6B168 Offset: 0x8A6B168 VA: 0x8A6B168 Slot: 51
	public virtual bool get_IsGenericMethodDefinition() { }

	// RVA: 0x8A6B170 Offset: 0x8A6B170 VA: 0x8A6B170 Slot: 52
	public virtual Type[] GetGenericArguments() { }

	// RVA: 0x8A6B1C4 Offset: 0x8A6B1C4 VA: 0x8A6B1C4 Slot: 53
	public virtual bool get_ContainsGenericParameters() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x8A67AE0 Offset: 0x8A67AE0 VA: 0x8A67AE0 Slot: 54
	public object Invoke(object obj, object[] parameters) { }

	//  Slot: 55
	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	//  Slot: 56
	public abstract RuntimeMethodHandle get_MethodHandle();

	// RVA: 0x8A6B1CC Offset: 0x8A6B1CC VA: 0x8A6B1CC Slot: 57
	public virtual bool get_IsSecurityCritical() { }

	// RVA: 0x8A6B1FC Offset: 0x8A6B1FC VA: 0x8A6B1FC Slot: 58
	public virtual bool get_IsSecuritySafeCritical() { }

	// RVA: 0x8A6B22C Offset: 0x8A6B22C VA: 0x8A6B22C Slot: 59
	public virtual bool get_IsSecurityTransparent() { }

	// RVA: 0x8A67014 Offset: 0x8A67014 VA: 0x8A67014 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A67024 Offset: 0x8A67024 VA: 0x8A67024 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6A860 Offset: 0x8A6A860 VA: 0x8A6A860
	public static bool op_Equality(MethodBase left, MethodBase right) { }

	// RVA: 0x8A6A848 Offset: 0x8A6A848 VA: 0x8A6A848
	public static bool op_Inequality(MethodBase left, MethodBase right) { }

	// RVA: 0x8A6B2B8 Offset: 0x8A6B2B8 VA: 0x8A6B2B8 Slot: 60
	internal virtual ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x8A6B2EC Offset: 0x8A6B2EC VA: 0x8A6B2EC Slot: 61
	internal virtual int GetParametersCount() { }

	// RVA: 0x8A6B330 Offset: 0x8A6B330 VA: 0x8A6B330 Slot: 62
	internal virtual Type GetParameterType(int pos) { }

	// RVA: 0x8A6B370 Offset: 0x8A6B370 VA: 0x8A6B370 Slot: 63
	internal virtual int get_next_table_index(object obj, int table, int count) { }

	// RVA: 0x8A6B3C4 Offset: 0x8A6B3C4 VA: 0x8A6B3C4 Slot: 64
	internal virtual string FormatNameAndSig(bool serialization) { }

	// RVA: 0x8A6B7B0 Offset: 0x8A6B7B0 VA: 0x8A6B7B0 Slot: 65
	internal virtual Type[] GetParameterTypes() { }

	// RVA: 0x8A6B910 Offset: 0x8A6B910 VA: 0x8A6B910 Slot: 66
	internal virtual ParameterInfo[] GetParametersNoCopy() { }

	// RVA: 0x8A6B944 Offset: 0x8A6B944 VA: 0x8A6B944
	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle) { }

	[ComVisible(false)]
	// RVA: 0x8A6BB78 Offset: 0x8A6BB78 VA: 0x8A6BB78
	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle, RuntimeTypeHandle declaringType) { }

	// RVA: 0x8A6B514 Offset: 0x8A6B514 VA: 0x8A6B514
	internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization) { }

	// RVA: 0x8A6BC9C Offset: 0x8A6BC9C VA: 0x8A6BC9C
	public static MethodBase GetCurrentMethod() { }

	// RVA: 0x8A6BD0C Offset: 0x8A6BD0C VA: 0x8A6BD0C Slot: 25
	private void System.Runtime.InteropServices._MethodBase.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6BD48 Offset: 0x8A6BD48 VA: 0x8A6BD48 Slot: 29
	private Type System.Runtime.InteropServices._MethodBase.GetType() { }

	// RVA: 0x8A6BD84 Offset: 0x8A6BD84 VA: 0x8A6BD84 Slot: 26
	private void System.Runtime.InteropServices._MethodBase.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6BDC0 Offset: 0x8A6BDC0 VA: 0x8A6BDC0 Slot: 27
	private void System.Runtime.InteropServices._MethodBase.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6BDFC Offset: 0x8A6BDFC VA: 0x8A6BDFC Slot: 28
	private void System.Runtime.InteropServices._MethodBase.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
