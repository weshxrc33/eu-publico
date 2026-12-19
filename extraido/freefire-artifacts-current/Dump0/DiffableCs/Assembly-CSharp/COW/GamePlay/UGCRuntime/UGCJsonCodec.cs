// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCJsonCodec // TypeDefIndex: 38369
{

	// Methods

	// RVA: 0x6F8E348 Offset: 0x6F8E348 VA: 0x6F8E348
	public static bool TryEncode(object data, out string json) { }

	// RVA: 0x6F8E538 Offset: 0x6F8E538 VA: 0x6F8E538
	private static void EncodeValue(object value, StringBuilder text, HashSet<object> ancestors, int depth) { }

	// RVA: 0x6F8EFB8 Offset: 0x6F8EFB8 VA: 0x6F8EFB8
	private static void EncodeString(string value, StringBuilder text) { }

	// RVA: 0x6F8F18C Offset: 0x6F8F18C VA: 0x6F8F18C
	public static bool TryDecode(string json, out object data) { }

	// RVA: 0x6F8F480 Offset: 0x6F8F480 VA: 0x6F8F480
	private static Queue<object> ReadNumbers(string json) { }

	// RVA: 0x6F8F87C Offset: 0x6F8F87C VA: 0x6F8F87C
	private static object DecodeValue(JsonReader reader, Queue<object> numbers, int depth) { }
}
