// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Logging/UnityLogWriter.bindings.h")]
internal class UnityLogWriter : TextWriter // TypeDefIndex: 42364
{

	// Methods

	[ThreadAndSerializationSafe]
	// RVA: 0x8D8798C Offset: 0x8D8798C VA: 0x8D8798C
	public static void WriteStringToUnityLog(string s) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D879E4 Offset: 0x8D879E4 VA: 0x8D879E4
	private static void WriteStringToUnityLogImpl(string s) { }

	// RVA: 0x8D87A34 Offset: 0x8D87A34 VA: 0x8D87A34
	public static void Init() { }

	// RVA: 0x8D87BC4 Offset: 0x8D87BC4 VA: 0x8D87BC4 Slot: 12
	public override void Write(char value) { }

	// RVA: 0x8D87CA0 Offset: 0x8D87CA0 VA: 0x8D87CA0 Slot: 15
	public override void Write(string s) { }

	// RVA: 0x8D87CFC Offset: 0x8D87CFC VA: 0x8D87CFC Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8D87B3C Offset: 0x8D87B3C VA: 0x8D87B3C
	public void .ctor() { }
}
