// Dll : Firebase.Platform.dll
// Namespace: Firebase
internal class ExceptionAggregator // TypeDefIndex: 44321
{

	// Fields
	[ThreadStatic]
	private static List<Exception> threadLocalExceptions; // 0x0

	// Properties
	private static List<Exception> Exceptions { get; }

	// Methods

	// RVA: 0x783EF9C Offset: 0x783EF9C VA: 0x783EF9C
	private static List<Exception> get_Exceptions() { }

	// RVA: 0x783F078 Offset: 0x783F078 VA: 0x783F078
	public static Exception GetAndClearPendingExceptions() { }

	// RVA: 0x783F1D0 Offset: 0x783F1D0 VA: 0x783F1D0
	public static void ThrowAndClearPendingExceptions() { }

	// RVA: 0x783F210 Offset: 0x783F210 VA: 0x783F210
	public static Exception LogException(Exception exception) { }

	// RVA: 0x783F8E4 Offset: 0x783F8E4 VA: 0x783F8E4
	public static void Wrap(Action action) { }

	// RVA: -1 Offset: -1
	public static T Wrap<T>(Func<T> func, T errorValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794D348 Offset: 0x794D348 VA: 0x794D348
	|-ExceptionAggregator.Wrap<int>
	|
	|-RVA: 0x794D470 Offset: 0x794D470 VA: 0x794D470
	|-ExceptionAggregator.Wrap<__Il2CppFullySharedGenericType>
	*/
}
