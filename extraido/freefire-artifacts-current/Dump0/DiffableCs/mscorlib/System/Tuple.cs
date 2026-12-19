// Dll : mscorlib.dll
// Namespace: System
public static class Tuple // TypeDefIndex: 40081
{

	// Methods

	// RVA: -1 Offset: -1
	public static Tuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC684 Offset: 0x79BC684 VA: 0x79BC684
	|-Tuple.Create<object, object>
	|
	|-RVA: 0x79BC74C Offset: 0x79BC74C VA: 0x79BC74C
	|-Tuple.Create<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static Tuple<T1, T2, T3> Create<T1, T2, T3>(T1 item1, T2 item2, T3 item3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC9D4 Offset: 0x79BC9D4 VA: 0x79BC9D4
	|-Tuple.Create<object, object, object>
	|
	|-RVA: 0x79BCAAC Offset: 0x79BCAAC VA: 0x79BCAAC
	|-Tuple.Create<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8B83884 Offset: 0x8B83884 VA: 0x8B83884
	internal static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x8B83890 Offset: 0x8B83890 VA: 0x8B83890
	internal static int CombineHashCodes(int h1, int h2, int h3) { }
}
