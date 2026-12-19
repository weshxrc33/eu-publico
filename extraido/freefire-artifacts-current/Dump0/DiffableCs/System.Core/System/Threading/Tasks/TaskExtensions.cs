// Dll : System.Core.dll
// Namespace: System.Threading.Tasks
[Extension]
public static class TaskExtensions // TypeDefIndex: 43903
{

	// Methods

	[Extension]
	// RVA: -1 Offset: -1
	public static Task<TResult> Unwrap<TResult>(Task<Task<TResult>> task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BA350 Offset: 0x79BA350 VA: 0x79BA350
	|-TaskExtensions.Unwrap<Int32Enum>
	|
	|-RVA: 0x79BA54C Offset: 0x79BA54C VA: 0x79BA54C
	|-TaskExtensions.Unwrap<__Il2CppFullySharedGenericType>
	*/
}
