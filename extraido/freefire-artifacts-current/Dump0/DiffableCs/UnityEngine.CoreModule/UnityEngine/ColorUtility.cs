// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Math/ColorUtility.h")]
public class ColorUtility // TypeDefIndex: 42367
{

	// Methods

	[FreeFunction("TryParseHtmlColor", true)]
	// RVA: 0x8D88F5C Offset: 0x8D88F5C VA: 0x8D88F5C
	internal static bool DoTryParseHtmlColor(string htmlString, out Color32 color) { }

	// RVA: 0x8D88FC0 Offset: 0x8D88FC0 VA: 0x8D88FC0
	public static bool TryParseHtmlString(string htmlString, out Color color) { }

	// RVA: 0x8D89074 Offset: 0x8D89074 VA: 0x8D89074
	public static string ToHtmlStringRGB(Color color) { }

	// RVA: 0x8D894CC Offset: 0x8D894CC VA: 0x8D894CC
	public static string ToHtmlStringRGBA(Color color) { }
}
