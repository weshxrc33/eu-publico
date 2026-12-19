// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NativeReadHelper // TypeDefIndex: 38882
{

	// Fields
	private static readonly string USE_NATIVE_STREAM; // 0x0
	private static bool UseNativeStream; // 0x8

	// Methods

	// RVA: 0x7187340 Offset: 0x7187340 VA: 0x7187340
	public static CustomStreamReader GetCustomStreamReader(TextAsset textAsset, Encoding encoding) { }

	// RVA: 0x7187744 Offset: 0x7187744 VA: 0x7187744
	private static bool GetUseNativeStreamPref() { }

	// RVA: 0x71879FC Offset: 0x71879FC VA: 0x71879FC
	private static void SetUseNativeStreamPref(bool useNative) { }

	// RVA: 0x7187C58 Offset: 0x7187C58 VA: 0x7187C58
	public static void InitUseNativeStream() { }

	// RVA: 0x7187D60 Offset: 0x7187D60 VA: 0x7187D60
	public static void InitUseNativeStreamByGameVar(bool useNative) { }

	// RVA: 0x7187E78 Offset: 0x7187E78 VA: 0x7187E78
	public static StreamReader GetStreamReader(TextAsset textAsset, int minLength, out int length) { }

	// RVA: 0x7188114 Offset: 0x7188114 VA: 0x7188114
	public void .ctor() { }

	// RVA: 0x718811C Offset: 0x718811C VA: 0x718811C
	private static void .cctor() { }
}
