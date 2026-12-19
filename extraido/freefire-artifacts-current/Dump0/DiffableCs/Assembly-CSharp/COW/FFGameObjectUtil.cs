// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class FFGameObjectUtil // TypeDefIndex: 13735
{

	// Fields
	private static char[] reused_buffer; // 0x0

	// Methods

	// RVA: 0x68F44EC Offset: 0x68F44EC VA: 0x68F44EC
	internal static void TryStartHitEffectFallback(EntityVisualEffectManager manager, uint uniqueID, GameObject instance) { }

	// RVA: 0x68F477C Offset: 0x68F477C VA: 0x68F477C
	public static bool IsName(GameObject go, string name) { }

	// RVA: 0x68F48D8 Offset: 0x68F48D8 VA: 0x68F48D8
	public static bool NameStartsWith(GameObject go, string prefix) { }

	// RVA: 0x68F4AAC Offset: 0x68F4AAC VA: 0x68F4AAC
	public static int GetNameNoAlloc(GameObject go, char[] buffer, out bool isValid) { }

	// RVA: 0x68F4CD4 Offset: 0x68F4CD4 VA: 0x68F4CD4
	private static bool BufferEqualsString(char[] buffer, int length, string name) { }

	// RVA: 0x68F4BB8 Offset: 0x68F4BB8 VA: 0x68F4BB8
	private static bool BufferStartsWith(char[] buffer, int length, string prefix) { }

	// RVA: 0x68F4E00 Offset: 0x68F4E00 VA: 0x68F4E00
	private static void .cctor() { }
}
