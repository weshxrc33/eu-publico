// Dll : mscorlib.dll
// Namespace: System.Reflection
internal struct MonoMethodInfo // TypeDefIndex: 41085
{

	// Fields
	private Type parent; // 0x0
	private Type ret; // 0x8
	internal MethodAttributes attrs; // 0x10
	internal MethodImplAttributes iattrs; // 0x14
	private CallingConventions callconv; // 0x18

	// Methods

	// RVA: 0x8A85308 Offset: 0x8A85308 VA: 0x8A85308
	private static void get_method_info(IntPtr handle, out MonoMethodInfo info) { }

	// RVA: 0x8A8530C Offset: 0x8A8530C VA: 0x8A8530C
	private static int get_method_attributes(IntPtr handle) { }

	// RVA: 0x8A85310 Offset: 0x8A85310 VA: 0x8A85310
	internal static MonoMethodInfo GetMethodInfo(IntPtr handle) { }

	// RVA: 0x8A8534C Offset: 0x8A8534C VA: 0x8A8534C
	internal static Type GetDeclaringType(IntPtr handle) { }

	// RVA: 0x8A85378 Offset: 0x8A85378 VA: 0x8A85378
	internal static Type GetReturnType(IntPtr handle) { }

	// RVA: 0x8A853A4 Offset: 0x8A853A4 VA: 0x8A853A4
	internal static MethodAttributes GetAttributes(IntPtr handle) { }

	// RVA: 0x8A853A8 Offset: 0x8A853A8 VA: 0x8A853A8
	internal static CallingConventions GetCallingConvention(IntPtr handle) { }

	// RVA: 0x8A853D4 Offset: 0x8A853D4 VA: 0x8A853D4
	internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle) { }

	// RVA: 0x8A85400 Offset: 0x8A85400 VA: 0x8A85400
	private static ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member) { }

	// RVA: 0x8A85404 Offset: 0x8A85404 VA: 0x8A85404
	internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member) { }

	// RVA: 0x8A85408 Offset: 0x8A85408 VA: 0x8A85408
	private static MarshalAsAttribute get_retval_marshal(IntPtr handle) { }

	// RVA: 0x8A8540C Offset: 0x8A8540C VA: 0x8A8540C
	internal static ParameterInfo GetReturnParameterInfo(RuntimeMethodInfo method) { }
}
