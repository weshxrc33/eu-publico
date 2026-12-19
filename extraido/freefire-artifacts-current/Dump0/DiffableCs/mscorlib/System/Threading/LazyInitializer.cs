// Dll : mscorlib.dll
// Namespace: System.Threading
public static class LazyInitializer // TypeDefIndex: 40251
{

	// Methods

	// RVA: -1 Offset: -1
	public static T EnsureInitialized<T>(ref T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7964848 Offset: 0x7964848 VA: 0x7964848
	|-LazyInitializer.EnsureInitialized<object>
	*/

	// RVA: -1 Offset: -1
	private static T EnsureInitializedCore<T>(ref T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7964950 Offset: 0x7964950 VA: 0x7964950
	|-LazyInitializer.EnsureInitializedCore<object>
	*/

	// RVA: -1 Offset: -1
	public static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79648C8 Offset: 0x79648C8 VA: 0x79648C8
	|-LazyInitializer.EnsureInitialized<object>
	*/

	// RVA: -1 Offset: -1
	private static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7964A6C Offset: 0x7964A6C VA: 0x7964A6C
	|-LazyInitializer.EnsureInitializedCore<object>
	*/
}
