// Dll : mscorlib.dll
// Namespace: System.Diagnostics.Contracts
public static class Contract // TypeDefIndex: 41295
{

	// Methods

	[ReliabilityContract]
	// RVA: -1 Offset: -1
	public static bool ForAll<T>(IEnumerable<T> collection, Predicate<T> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F47D8 Offset: 0x78F47D8 VA: 0x78F47D8
	|-Contract.ForAll<object>
	|
	|-RVA: 0x78F4BAC Offset: 0x78F4BAC VA: 0x78F4BAC
	|-Contract.ForAll<__Il2CppFullySharedGenericType>
	*/
}
