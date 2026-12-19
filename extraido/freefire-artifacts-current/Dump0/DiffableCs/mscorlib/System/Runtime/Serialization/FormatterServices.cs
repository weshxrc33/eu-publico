// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[ComVisible(true)]
public static class FormatterServices // TypeDefIndex: 40743
{

	// Fields
	internal static ConcurrentDictionary<MemberHolder, MemberInfo[]> m_MemberInfoTable; // 0x0
	private static bool unsafeTypeForwardersIsEnabled; // 0x8
	private static bool unsafeTypeForwardersIsEnabledInitialized; // 0x9
	private static readonly Type[] advancedTypes; // 0x10
	private static Binder s_binder; // 0x18

	// Methods

	// RVA: 0x8A2F3C0 Offset: 0x8A2F3C0 VA: 0x8A2F3C0
	private static void .cctor() { }

	// RVA: 0x8A2F568 Offset: 0x8A2F568 VA: 0x8A2F568
	private static MemberInfo[] GetSerializableMembers(RuntimeType type) { }

	// RVA: 0x8A2F780 Offset: 0x8A2F780 VA: 0x8A2F780
	private static bool CheckSerializable(RuntimeType type) { }

	// RVA: 0x8A2F7C0 Offset: 0x8A2F7C0 VA: 0x8A2F7C0
	private static MemberInfo[] InternalGetSerializableMembers(RuntimeType type) { }

	// RVA: 0x8A2FF8C Offset: 0x8A2FF8C VA: 0x8A2FF8C
	private static bool GetParentTypes(RuntimeType parentType, out RuntimeType[] parentTypes, out int parentTypeCount) { }

	// RVA: 0x8A30540 Offset: 0x8A30540 VA: 0x8A30540
	public static MemberInfo[] GetSerializableMembers(Type type, StreamingContext context) { }

	// RVA: 0x8A307F0 Offset: 0x8A307F0 VA: 0x8A307F0
	public static object GetUninitializedObject(Type type) { }

	// RVA: 0x8A309B4 Offset: 0x8A309B4 VA: 0x8A309B4
	private static object nativeGetUninitializedObject(RuntimeType type) { }

	// RVA: 0x8A309BC Offset: 0x8A309BC VA: 0x8A309BC
	private static bool GetEnableUnsafeTypeForwarders() { }

	// RVA: 0x8A309C4 Offset: 0x8A309C4 VA: 0x8A309C4
	internal static bool UnsafeTypeForwardersIsEnabled() { }

	// RVA: 0x8A30AAC Offset: 0x8A30AAC VA: 0x8A30AAC
	internal static void SerializationSetValue(MemberInfo fi, object target, object value) { }

	// RVA: 0x8A30DEC Offset: 0x8A30DEC VA: 0x8A30DEC
	public static object PopulateObjectMembers(object obj, MemberInfo[] members, object[] data) { }

	// RVA: 0x8A31120 Offset: 0x8A31120 VA: 0x8A31120
	public static object[] GetObjectData(object obj, MemberInfo[] members) { }

	// RVA: 0x8A315D4 Offset: 0x8A315D4 VA: 0x8A315D4
	public static Type GetTypeFromAssembly(Assembly assem, string name) { }

	// RVA: 0x8A31678 Offset: 0x8A31678 VA: 0x8A31678
	internal static Assembly LoadAssemblyFromString(string assemblyName) { }

	// RVA: 0x8A31680 Offset: 0x8A31680 VA: 0x8A31680
	internal static Assembly LoadAssemblyFromStringNoThrow(string assemblyName) { }

	// RVA: 0x8A31770 Offset: 0x8A31770 VA: 0x8A31770
	internal static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom) { }

	// RVA: 0x8A31914 Offset: 0x8A31914 VA: 0x8A31914
	internal static string GetClrTypeFullName(Type type) { }

	// RVA: 0x8A319C0 Offset: 0x8A319C0 VA: 0x8A319C0
	private static string GetClrTypeFullNameForArray(Type type) { }

	// RVA: 0x8A31C08 Offset: 0x8A31C08 VA: 0x8A31C08
	private static string GetClrTypeFullNameForNonArrayTypes(Type type) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 40742
{

	// Fields
	public Type type; // 0x10

	// Methods

	// RVA: 0x8A307E8 Offset: 0x8A307E8 VA: 0x8A307E8
	public void .ctor() { }

	// RVA: 0x8A31EA8 Offset: 0x8A31EA8 VA: 0x8A31EA8
	internal MemberInfo[] <GetSerializableMembers>b__0(MemberHolder _) { }
}
