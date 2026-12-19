// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Extension]
public static class UMAUtils // TypeDefIndex: 1169
{

	// Fields
	public const string SKIN_COLOR_NAME = "Skin";
	public const int SKIN_COLOR_INDEX = 1;
	public const int NONE_COLOR_INDEX = 0;
	public const UMACompressionMode DefaultCompressMode = 3;

	// Methods

	// RVA: 0x1BC38CC Offset: 0x1BC38CC VA: 0x1BC38CC
	public static Transform FindMyChild(Transform parentTF, string childName) { }

	[Extension]
	// RVA: 0x1BC3A00 Offset: 0x1BC3A00 VA: 0x1BC3A00
	public static Transform FindChildExpend(Transform parentTF, string childName) { }

	[Extension]
	// RVA: 0x1BC3B34 Offset: 0x1BC3B34 VA: 0x1BC3B34
	public static Transform FindChildCompomentExpend(Transform parentTF, string childName) { }

	// RVA: 0x1BC3C24 Offset: 0x1BC3C24 VA: 0x1BC3C24
	public static int StringToHash(string name) { }

	// RVA: 0x1BC3C2C Offset: 0x1BC3C2C VA: 0x1BC3C2C
	public static float GaussianRandom(float mean, float dev) { }

	// RVA: 0x1BC3CA0 Offset: 0x1BC3CA0 VA: 0x1BC3CA0
	public static int Count1(int n) { }

	// RVA: 0x1BC3CB4 Offset: 0x1BC3CB4 VA: 0x1BC3CB4
	public static OverlayColorData[] CreateDefaultColors() { }

	// RVA: 0x1BC3DD4 Offset: 0x1BC3DD4 VA: 0x1BC3DD4
	public static OverlayColorData CreateDefaultColor(string name) { }

	// RVA: 0x1BC3EF4 Offset: 0x1BC3EF4 VA: 0x1BC3EF4
	public static OverlayColorData GetColor(string name, OverlayColorData[] colors) { }
}
