// Dll : mscorlib.dll
// Namespace: System.Reflection
[Extension]
public static class MemberInfoExtensions // TypeDefIndex: 41054
{

	// Methods

	[Extension]
	// RVA: 0x8A76C24 Offset: 0x8A76C24 VA: 0x8A76C24
	public static bool HasMetadataToken(MemberInfo member) { }

	[Extension]
	// RVA: 0x8A76D98 Offset: 0x8A76D98 VA: 0x8A76D98
	public static int GetMetadataToken(MemberInfo member) { }

	// RVA: 0x8A76D4C Offset: 0x8A76D4C VA: 0x8A76D4C
	private static int GetMetadataTokenOrZeroOrThrow(MemberInfo member) { }
}
