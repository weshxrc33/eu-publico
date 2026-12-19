// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class MethodInfo : MethodBase, _MethodInfo // TypeDefIndex: 41014
{

	// Properties
	public override MemberTypes MemberType { get; }
	public virtual ParameterInfo ReturnParameter { get; }
	public virtual Type ReturnType { get; }
	public abstract ICustomAttributeProvider ReturnTypeCustomAttributes { get; }
	internal virtual int GenericParameterCount { get; }

	// Methods

	// RVA: 0x8A6BE38 Offset: 0x8A6BE38 VA: 0x8A6BE38
	protected void .ctor() { }

	// RVA: 0x8A6BE40 Offset: 0x8A6BE40 VA: 0x8A6BE40 Slot: 12
	public override MemberTypes get_MemberType() { }

	// RVA: 0x8A6BE48 Offset: 0x8A6BE48 VA: 0x8A6BE48 Slot: 72
	public virtual ParameterInfo get_ReturnParameter() { }

	// RVA: 0x8A6BE78 Offset: 0x8A6BE78 VA: 0x8A6BE78 Slot: 73
	public virtual Type get_ReturnType() { }

	// RVA: 0x8A6BEA8 Offset: 0x8A6BEA8 VA: 0x8A6BEA8 Slot: 52
	public override Type[] GetGenericArguments() { }

	// RVA: 0x8A6BEFC Offset: 0x8A6BEFC VA: 0x8A6BEFC Slot: 74
	public virtual MethodInfo GetGenericMethodDefinition() { }

	// RVA: 0x8A6BF50 Offset: 0x8A6BF50 VA: 0x8A6BF50 Slot: 75
	public virtual MethodInfo MakeGenericMethod(Type[] typeArguments) { }

	//  Slot: 76
	public abstract MethodInfo GetBaseDefinition();

	//  Slot: 77
	public abstract ICustomAttributeProvider get_ReturnTypeCustomAttributes();

	// RVA: 0x8A6BFA4 Offset: 0x8A6BFA4 VA: 0x8A6BFA4 Slot: 78
	public virtual Delegate CreateDelegate(Type delegateType) { }

	// RVA: 0x8A6BFF8 Offset: 0x8A6BFF8 VA: 0x8A6BFF8 Slot: 79
	public virtual Delegate CreateDelegate(Type delegateType, object target) { }

	// RVA: 0x8A6C04C Offset: 0x8A6C04C VA: 0x8A6C04C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A6C054 Offset: 0x8A6C054 VA: 0x8A6C054 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A67A84 Offset: 0x8A67A84 VA: 0x8A67A84
	public static bool op_Equality(MethodInfo left, MethodInfo right) { }

	// RVA: 0x8A6B25C Offset: 0x8A6B25C VA: 0x8A6B25C
	public static bool op_Inequality(MethodInfo left, MethodInfo right) { }

	// RVA: 0x8A6C05C Offset: 0x8A6C05C VA: 0x8A6C05C Slot: 80
	internal virtual int get_GenericParameterCount() { }

	// RVA: 0x8A6C0A0 Offset: 0x8A6C0A0 VA: 0x8A6C0A0 Slot: 69
	private void System.Runtime.InteropServices._MethodInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6C0DC Offset: 0x8A6C0DC VA: 0x8A6C0DC Slot: 71
	private Type System.Runtime.InteropServices._MethodInfo.GetType() { }

	// RVA: 0x8A6C118 Offset: 0x8A6C118 VA: 0x8A6C118 Slot: 68
	private void System.Runtime.InteropServices._MethodInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6C154 Offset: 0x8A6C154 VA: 0x8A6C154 Slot: 67
	private void System.Runtime.InteropServices._MethodInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6C190 Offset: 0x8A6C190 VA: 0x8A6C190 Slot: 70
	private void System.Runtime.InteropServices._MethodInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
