// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public abstract class Delegate : ICloneable, ISerializable // TypeDefIndex: 40176
{

	// Fields
	private IntPtr method_ptr; // 0x10
	private IntPtr invoke_impl; // 0x18
	private object m_target; // 0x20
	private IntPtr method; // 0x28
	private IntPtr delegate_trampoline; // 0x30
	private IntPtr extra_arg; // 0x38
	private IntPtr method_code; // 0x40
	private IntPtr interp_method; // 0x48
	private IntPtr interp_invoke_impl; // 0x50
	private MethodInfo method_info; // 0x58
	private MethodInfo original_method_info; // 0x60
	private DelegateData data; // 0x68
	private bool method_is_virtual; // 0x70

	// Properties
	public MethodInfo Method { get; }
	public object Target { get; }

	// Methods

	// RVA: 0x8BC567C Offset: 0x8BC567C VA: 0x8BC567C
	public MethodInfo get_Method() { }

	// RVA: 0x8BC56AC Offset: 0x8BC56AC VA: 0x8BC56AC
	private MethodInfo GetVirtualMethod_internal() { }

	// RVA: 0x8BC56B0 Offset: 0x8BC56B0 VA: 0x8BC56B0
	public object get_Target() { }

	// RVA: 0x8BC56B8 Offset: 0x8BC56B8 VA: 0x8BC56B8
	internal static Delegate CreateDelegate_internal(Type type, object target, MethodInfo info, bool throwOnBindFailure) { }

	// RVA: 0x8BC56BC Offset: 0x8BC56BC VA: 0x8BC56BC
	private static bool arg_type_match(Type delArgType, Type argType) { }

	// RVA: 0x8BC58E4 Offset: 0x8BC58E4 VA: 0x8BC58E4
	private static bool arg_type_match_this(Type delArgType, Type argType, bool boxedThis) { }

	// RVA: 0x8BC5A7C Offset: 0x8BC5A7C VA: 0x8BC5A7C
	private static bool return_type_match(Type delReturnType, Type returnType) { }

	// RVA: 0x8BC5D24 Offset: 0x8BC5D24 VA: 0x8BC5D24
	public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure) { }

	// RVA: 0x8BC5D2C Offset: 0x8BC5D2C VA: 0x8BC5D2C
	private static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure, bool allowClosed) { }

	// RVA: 0x8BC6738 Offset: 0x8BC6738 VA: 0x8BC6738
	public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method) { }

	// RVA: 0x8BC6744 Offset: 0x8BC6744 VA: 0x8BC6744
	public static Delegate CreateDelegate(Type type, MethodInfo method, bool throwOnBindFailure) { }

	// RVA: 0x8BC6758 Offset: 0x8BC6758 VA: 0x8BC6758
	public static Delegate CreateDelegate(Type type, MethodInfo method) { }

	// RVA: 0x8BC676C Offset: 0x8BC676C VA: 0x8BC676C
	public static Delegate CreateDelegate(Type type, object target, string method) { }

	// RVA: 0x8BC6780 Offset: 0x8BC6780 VA: 0x8BC6780
	private static MethodInfo GetCandidateMethod(Type type, Type target, string method, BindingFlags bflags, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x8BC6C6C Offset: 0x8BC6C6C VA: 0x8BC6C6C
	public static Delegate CreateDelegate(Type type, Type target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x8BC6DC0 Offset: 0x8BC6DC0 VA: 0x8BC6DC0
	public static Delegate CreateDelegate(Type type, Type target, string method) { }

	// RVA: 0x8BC6DCC Offset: 0x8BC6DCC VA: 0x8BC6DCC
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase, bool throwOnBindFailure) { }

	// RVA: 0x8BC6778 Offset: 0x8BC6778 VA: 0x8BC6778
	public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase) { }

	// RVA: 0x8BC6EB4 Offset: 0x8BC6EB4 VA: 0x8BC6EB4
	public object DynamicInvoke(object[] args) { }

	// RVA: 0x8BC6EEC Offset: 0x8BC6EEC VA: 0x8BC6EEC
	private void InitializeDelegateData() { }

	// RVA: 0x8BC7004 Offset: 0x8BC7004 VA: 0x8BC7004 Slot: 6
	protected virtual object DynamicInvokeImpl(object[] args) { }

	// RVA: 0x8BC7354 Offset: 0x8BC7354 VA: 0x8BC7354 Slot: 7
	public virtual object Clone() { }

	// RVA: 0x8BC735C Offset: 0x8BC735C VA: 0x8BC735C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BC7538 Offset: 0x8BC7538 VA: 0x8BC7538 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BC75C4 Offset: 0x8BC75C4 VA: 0x8BC75C4 Slot: 8
	protected virtual MethodInfo GetMethodImpl() { }

	// RVA: 0x8BC76CC Offset: 0x8BC76CC VA: 0x8BC76CC Slot: 9
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BC7940 Offset: 0x8BC7940 VA: 0x8BC7940 Slot: 10
	public virtual Delegate[] GetInvocationList() { }

	// RVA: 0x8BC1768 Offset: 0x8BC1768 VA: 0x8BC1768
	public static Delegate Combine(Delegate a, Delegate b) { }

	[ComVisible(true)]
	// RVA: 0x8BC79E8 Offset: 0x8BC79E8 VA: 0x8BC79E8
	public static Delegate Combine(Delegate[] delegates) { }

	// RVA: 0x8BC7A48 Offset: 0x8BC7A48 VA: 0x8BC7A48 Slot: 11
	protected virtual Delegate CombineImpl(Delegate d) { }

	// RVA: 0x8BC1974 Offset: 0x8BC1974 VA: 0x8BC1974
	public static Delegate Remove(Delegate source, Delegate value) { }

	// RVA: 0x8BC7AA0 Offset: 0x8BC7AA0 VA: 0x8BC7AA0 Slot: 12
	protected virtual Delegate RemoveImpl(Delegate d) { }

	// RVA: 0x8BC7AE4 Offset: 0x8BC7AE4 VA: 0x8BC7AE4
	public static bool op_Equality(Delegate d1, Delegate d2) { }

	// RVA: 0x8BC7B3C Offset: 0x8BC7B3C VA: 0x8BC7B3C
	public static bool op_Inequality(Delegate d1, Delegate d2) { }

	// RVA: 0x8BC7B90 Offset: 0x8BC7B90 VA: 0x8BC7B90
	internal static MulticastDelegate AllocDelegateLike_internal(Delegate d) { }
}
