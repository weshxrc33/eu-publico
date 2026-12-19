// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Assertions
[DebuggerStepThrough]
public static class Assert // TypeDefIndex: 42846
{

	// Fields
	[Obsolete("Future versions of Unity are expected to always throw exceptions and not have this field.")]
	public static bool raiseExceptions; // 0x0

	// Methods

	// RVA: 0x8DCEA14 Offset: 0x8DCEA14 VA: 0x8DCEA14
	private static void Fail(string message, string userMessage) { }

	[Conditional("UNITY_ASSERTIONS")]
	// RVA: -1 Offset: -1
	public static void IsNull<T>(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE4E4 Offset: 0x78CE4E4 VA: 0x78CE4E4
	|-Assert.IsNull<object>
	*/

	[Conditional("UNITY_ASSERTIONS")]
	// RVA: -1 Offset: -1
	public static void IsNull<T>(T value, string message) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE594 Offset: 0x78CE594 VA: 0x78CE594
	|-Assert.IsNull<object>
	*/

	[Conditional("UNITY_ASSERTIONS")]
	// RVA: 0x8DCEBF0 Offset: 0x8DCEBF0 VA: 0x8DCEBF0
	public static void IsNull(Object value, string message) { }

	// RVA: 0x8DCEE64 Offset: 0x8DCEE64 VA: 0x8DCEE64
	private static void .cctor() { }
}
