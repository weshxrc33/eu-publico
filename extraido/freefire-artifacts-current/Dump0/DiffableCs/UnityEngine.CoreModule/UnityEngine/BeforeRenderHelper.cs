// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal static class BeforeRenderHelper // TypeDefIndex: 42257
{

	// Fields
	private static List<BeforeRenderHelper.OrderBlock> s_OrderBlocks; // 0x0

	// Methods

	// RVA: 0x8D411AC Offset: 0x8D411AC VA: 0x8D411AC
	public static void Invoke() { }

	// RVA: 0x8D50588 Offset: 0x8D50588 VA: 0x8D50588
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private struct OrderBlock // TypeDefIndex: 42256
{

	// Fields
	internal int order; // 0x0
	internal UnityAction callback; // 0x8
}
