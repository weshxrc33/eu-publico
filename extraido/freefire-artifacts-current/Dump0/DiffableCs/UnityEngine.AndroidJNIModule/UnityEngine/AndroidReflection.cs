// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
internal class AndroidReflection // TypeDefIndex: 44016
{

	// Fields
	private static readonly GlobalJavaObjectRef s_ReflectionHelperClass; // 0x0
	private static readonly IntPtr s_ReflectionHelperGetConstructorID; // 0x8
	private static readonly IntPtr s_ReflectionHelperGetMethodID; // 0x10
	private static readonly IntPtr s_ReflectionHelperGetFieldID; // 0x18
	private static readonly IntPtr s_ReflectionHelperGetFieldSignature; // 0x20
	private static readonly IntPtr s_ReflectionHelperNewProxyInstance; // 0x28
	private static readonly IntPtr s_ReflectionHelperCeateInvocationError; // 0x30
	private static readonly IntPtr s_FieldGetDeclaringClass; // 0x38

	// Methods

	// RVA: 0x8D0CDD8 Offset: 0x8D0CDD8 VA: 0x8D0CDD8
	public static bool IsPrimitive(Type t) { }

	// RVA: 0x8D0CDF0 Offset: 0x8D0CDF0 VA: 0x8D0CDF0
	public static bool IsAssignableFrom(Type t, Type from) { }

	// RVA: 0x8D0CE38 Offset: 0x8D0CE38 VA: 0x8D0CE38
	private static IntPtr GetStaticMethodID(string clazz, string methodName, string signature) { }

	// RVA: 0x8D0D030 Offset: 0x8D0D030 VA: 0x8D0D030
	private static IntPtr GetMethodID(string clazz, string methodName, string signature) { }

	// RVA: 0x8D0D228 Offset: 0x8D0D228 VA: 0x8D0D228
	public static IntPtr GetConstructorMember(IntPtr jclass, string signature) { }

	// RVA: 0x8D0D628 Offset: 0x8D0D628 VA: 0x8D0D628
	public static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x8D0D92C Offset: 0x8D0D92C VA: 0x8D0D92C
	public static IntPtr GetFieldMember(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x8D0DB44 Offset: 0x8D0DB44 VA: 0x8D0DB44
	public static IntPtr GetFieldClass(IntPtr field) { }

	// RVA: 0x8D0DC7C Offset: 0x8D0DC7C VA: 0x8D0DC7C
	public static string GetFieldSignature(IntPtr field) { }

	// RVA: 0x8D0DDE4 Offset: 0x8D0DDE4 VA: 0x8D0DDE4
	public static IntPtr NewProxyInstance(IntPtr player, IntPtr delegateHandle, IntPtr interfaze) { }

	// RVA: 0x8D09B50 Offset: 0x8D09B50 VA: 0x8D09B50
	internal static IntPtr CreateInvocationError(Exception ex, bool methodNotFound) { }

	// RVA: 0x8D0DF0C Offset: 0x8D0DF0C VA: 0x8D0DF0C
	private static void .cctor() { }
}
