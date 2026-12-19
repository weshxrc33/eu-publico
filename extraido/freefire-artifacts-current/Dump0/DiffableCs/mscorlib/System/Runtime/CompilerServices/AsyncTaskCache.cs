// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
internal static class AsyncTaskCache // TypeDefIndex: 40927
{

	// Fields
	internal static readonly Task<bool> TrueTask; // 0x0
	internal static readonly Task<bool> FalseTask; // 0x8
	internal static readonly Task<int>[] Int32Tasks; // 0x10

	// Methods

	// RVA: 0x8A5D0AC Offset: 0x8A5D0AC VA: 0x8A5D0AC
	private static Task<int>[] CreateInt32Tasks() { }

	// RVA: -1 Offset: -1
	internal static Task<TResult> CreateCacheableTask<TResult>(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CF044 Offset: 0x78CF044 VA: 0x78CF044
	|-AsyncTaskCache.CreateCacheableTask<bool>
	|
	|-RVA: 0x78CF110 Offset: 0x78CF110 VA: 0x78CF110
	|-AsyncTaskCache.CreateCacheableTask<int>
	|
	|-RVA: 0x78CF1DC Offset: 0x78CF1DC VA: 0x78CF1DC
	|-AsyncTaskCache.CreateCacheableTask<object>
	|
	|-RVA: 0x78CF2A8 Offset: 0x78CF2A8 VA: 0x78CF2A8
	|-AsyncTaskCache.CreateCacheableTask<VoidTaskResult>
	|
	|-RVA: 0x78CF480 Offset: 0x78CF480 VA: 0x78CF480
	|-AsyncTaskCache.CreateCacheableTask<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A5D1F0 Offset: 0x8A5D1F0 VA: 0x8A5D1F0
	private static void .cctor() { }
}
