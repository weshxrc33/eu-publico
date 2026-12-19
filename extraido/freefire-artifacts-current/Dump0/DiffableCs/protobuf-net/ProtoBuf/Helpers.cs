// Dll : protobuf-net.dll
// Namespace: ProtoBuf
internal sealed class Helpers // TypeDefIndex: 43468
{

	// Fields
	public static readonly Type[] EmptyTypes; // 0x0

	// Methods

	// RVA: 0x8C1B118 Offset: 0x8C1B118 VA: 0x8C1B118
	public static bool IsNullOrEmpty(string value) { }

	[Conditional("DEBUG")]
	// RVA: 0x8C1B134 Offset: 0x8C1B134 VA: 0x8C1B134
	public static void DebugWriteLine(string message) { }

	[Conditional("DEBUG")]
	// RVA: 0x8C1B138 Offset: 0x8C1B138 VA: 0x8C1B138
	public static void DebugAssert(bool condition, string message) { }

	[Conditional("DEBUG")]
	// RVA: 0x8C1B13C Offset: 0x8C1B13C VA: 0x8C1B13C
	public static void DebugAssert(bool condition, string message, object[] args) { }

	[Conditional("DEBUG")]
	// RVA: 0x8C1A9AC Offset: 0x8C1A9AC VA: 0x8C1A9AC
	public static void DebugAssert(bool condition) { }

	// RVA: 0x8C1B140 Offset: 0x8C1B140 VA: 0x8C1B140
	public static void Sort(int[] keys, object[] values) { }

	// RVA: 0x8C1A9B0 Offset: 0x8C1A9B0 VA: 0x8C1A9B0
	public static void BlockCopy(byte[] from, int fromIndex, byte[] to, int toIndex, int count) { }

	// RVA: 0x8C1B2C8 Offset: 0x8C1B2C8 VA: 0x8C1B2C8
	public static bool IsInfinity(float value) { }

	// RVA: 0x8C1B2E0 Offset: 0x8C1B2E0 VA: 0x8C1B2E0
	internal static MethodInfo GetInstanceMethod(Type declaringType, string name) { }

	// RVA: 0x8C1B2FC Offset: 0x8C1B2FC VA: 0x8C1B2FC
	internal static MethodInfo GetStaticMethod(Type declaringType, string name) { }

	// RVA: 0x8C1B318 Offset: 0x8C1B318 VA: 0x8C1B318
	internal static MethodInfo GetStaticMethod(Type declaringType, string name, Type[] parameterTypes) { }

	// RVA: 0x8C1B340 Offset: 0x8C1B340 VA: 0x8C1B340
	internal static MethodInfo GetInstanceMethod(Type declaringType, string name, Type[] types) { }

	// RVA: 0x8C1B408 Offset: 0x8C1B408 VA: 0x8C1B408
	internal static bool IsSubclassOf(Type type, Type baseClass) { }

	// RVA: 0x8C1B450 Offset: 0x8C1B450 VA: 0x8C1B450
	public static bool IsInfinity(double value) { }

	// RVA: 0x8C1B468 Offset: 0x8C1B468 VA: 0x8C1B468
	public static ProtoTypeCode GetTypeCode(Type type) { }

	// RVA: 0x8C1B6F8 Offset: 0x8C1B6F8 VA: 0x8C1B6F8
	internal static Type GetUnderlyingType(Type type) { }

	// RVA: 0x8C1B700 Offset: 0x8C1B700 VA: 0x8C1B700
	internal static bool IsValueType(Type type) { }

	// RVA: 0x8C1B718 Offset: 0x8C1B718 VA: 0x8C1B718
	internal static bool IsSealed(Type type) { }

	// RVA: 0x8C1B730 Offset: 0x8C1B730 VA: 0x8C1B730
	internal static bool IsClass(Type type) { }

	// RVA: 0x8C1B748 Offset: 0x8C1B748 VA: 0x8C1B748
	internal static bool IsEnum(Type type) { }

	// RVA: 0x8C1B788 Offset: 0x8C1B788 VA: 0x8C1B788
	internal static MethodInfo GetGetMethod(PropertyInfo property, bool nonPublic, bool allowInternal) { }

	// RVA: 0x8C1B810 Offset: 0x8C1B810 VA: 0x8C1B810
	internal static MethodInfo GetSetMethod(PropertyInfo property, bool nonPublic, bool allowInternal) { }

	// RVA: 0x8C1B898 Offset: 0x8C1B898 VA: 0x8C1B898
	internal static ConstructorInfo GetConstructor(Type type, Type[] parameterTypes, bool nonPublic) { }

	// RVA: 0x8C1B8CC Offset: 0x8C1B8CC VA: 0x8C1B8CC
	internal static ConstructorInfo[] GetConstructors(Type type, bool nonPublic) { }

	// RVA: 0x8C1B920 Offset: 0x8C1B920 VA: 0x8C1B920
	internal static PropertyInfo GetProperty(Type type, string name, bool nonPublic) { }

	// RVA: 0x8C1B948 Offset: 0x8C1B948 VA: 0x8C1B948
	internal static object ParseEnum(Type type, string value) { }

	// RVA: 0x8C1B9B8 Offset: 0x8C1B9B8 VA: 0x8C1B9B8
	internal static MemberInfo[] GetInstanceFieldsAndProperties(Type type, bool publicOnly) { }

	// RVA: 0x8C1BAB8 Offset: 0x8C1BAB8 VA: 0x8C1BAB8
	internal static Type GetMemberType(MemberInfo member) { }

	// RVA: 0x8C1BBE4 Offset: 0x8C1BBE4 VA: 0x8C1BBE4
	internal static bool IsAssignableFrom(Type target, Type type) { }

	// RVA: 0x8C1BC2C Offset: 0x8C1BC2C VA: 0x8C1BC2C
	internal static Assembly GetAssembly(Type type) { }

	// RVA: 0x8C1BC6C Offset: 0x8C1BC6C VA: 0x8C1BC6C
	private static void .cctor() { }
}
