// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[Extension]
public static class CollectionExtensions // TypeDefIndex: 41383
{

	// Methods

	[Extension]
	// RVA: -1 Offset: -1
	public static TValue GetValueOrDefault<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EA944 Offset: 0x78EA944 VA: 0x78EA944
	|-CollectionExtensions.GetValueOrDefault<int, object>
	|
	|-RVA: 0x78EA9B0 Offset: 0x78EA9B0 VA: 0x78EA9B0
	|-CollectionExtensions.GetValueOrDefault<object, object>
	|
	|-RVA: 0x78EAA1C Offset: 0x78EAA1C VA: 0x78EAA1C
	|-CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static TValue GetValueOrDefault<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EAC50 Offset: 0x78EAC50 VA: 0x78EAC50
	|-CollectionExtensions.GetValueOrDefault<int, int>
	|
	|-RVA: 0x78EADB0 Offset: 0x78EADB0 VA: 0x78EADB0
	|-CollectionExtensions.GetValueOrDefault<int, object>
	|
	|-RVA: 0x78EAF10 Offset: 0x78EAF10 VA: 0x78EAF10
	|-CollectionExtensions.GetValueOrDefault<object, object>
	|
	|-RVA: 0x78EB070 Offset: 0x78EB070 VA: 0x78EB070
	|-CollectionExtensions.GetValueOrDefault<uint, float>
	|
	|-RVA: 0x78EB1D0 Offset: 0x78EB1D0 VA: 0x78EB1D0
	|-CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/
}
