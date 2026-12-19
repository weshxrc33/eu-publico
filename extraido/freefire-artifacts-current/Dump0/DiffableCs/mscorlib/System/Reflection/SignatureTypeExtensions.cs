// Dll : mscorlib.dll
// Namespace: System.Reflection
[Extension]
internal static class SignatureTypeExtensions // TypeDefIndex: 41040
{

	// Methods

	[Extension]
	// RVA: 0x8A72410 Offset: 0x8A72410 VA: 0x8A72410
	public static bool MatchesParameterTypeExactly(Type pattern, ParameterInfo parameter) { }

	[Extension]
	// RVA: 0x8A724F4 Offset: 0x8A724F4 VA: 0x8A724F4
	internal static bool MatchesExactly(SignatureType pattern, Type actual) { }

	[Extension]
	// RVA: 0x8A72934 Offset: 0x8A72934 VA: 0x8A72934
	internal static Type TryResolveAgainstGenericMethod(SignatureType signatureType, MethodInfo genericMethod) { }

	[Extension]
	// RVA: 0x8A72980 Offset: 0x8A72980 VA: 0x8A72980
	private static Type TryResolve(SignatureType signatureType, Type[] genericMethodParameters) { }

	[Extension]
	// RVA: 0x8A72E18 Offset: 0x8A72E18 VA: 0x8A72E18
	private static Type TryMakeArrayType(Type type) { }

	[Extension]
	// RVA: 0x8A72EE0 Offset: 0x8A72EE0 VA: 0x8A72EE0
	private static Type TryMakeArrayType(Type type, int rank) { }

	[Extension]
	// RVA: 0x8A72FB0 Offset: 0x8A72FB0 VA: 0x8A72FB0
	private static Type TryMakeByRefType(Type type) { }

	[Extension]
	// RVA: 0x8A73078 Offset: 0x8A73078 VA: 0x8A73078
	private static Type TryMakePointerType(Type type) { }

	[Extension]
	// RVA: 0x8A73140 Offset: 0x8A73140 VA: 0x8A73140
	private static Type TryMakeGenericType(Type type, Type[] instantiation) { }
}
