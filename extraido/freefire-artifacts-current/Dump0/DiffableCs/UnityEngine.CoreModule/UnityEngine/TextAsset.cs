// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Scripting/TextAsset.h")]
public class TextAsset : Object // TypeDefIndex: 42452
{

	// Properties
	public byte[] bytes { get; }
	public string text { get; }
	public long dataSize { get; }

	// Methods

	// RVA: 0x8DA04B0 Offset: 0x8DA04B0 VA: 0x8DA04B0
	public byte[] get_bytes() { }

	// RVA: 0x8DA0500 Offset: 0x8DA0500 VA: 0x8DA0500
	private byte[] GetPreviewBytes(int maxByteCount) { }

	// RVA: 0x8DA0564 Offset: 0x8DA0564 VA: 0x8DA0564
	private static void Internal_CreateInstance(TextAsset self, string text) { }

	// RVA: 0x8DA05C8 Offset: 0x8DA05C8 VA: 0x8DA05C8
	private IntPtr GetDataPtr() { }

	// RVA: 0x8DA0618 Offset: 0x8DA0618 VA: 0x8DA0618
	private long GetDataSize() { }

	// RVA: 0x8DA0668 Offset: 0x8DA0668 VA: 0x8DA0668
	public string get_text() { }

	// RVA: 0x8DA0A1C Offset: 0x8DA0A1C VA: 0x8DA0A1C
	public long get_dataSize() { }

	// RVA: 0x8DA0A6C Offset: 0x8DA0A6C VA: 0x8DA0A6C Slot: 3
	public override string ToString() { }

	// RVA: 0x8DA0B18 Offset: 0x8DA0B18 VA: 0x8DA0B18
	public void .ctor() { }

	// RVA: 0x8DA0CC0 Offset: 0x8DA0CC0 VA: 0x8DA0CC0
	public void .ctor(string text) { }

	// RVA: 0x8DA0BE4 Offset: 0x8DA0BE4 VA: 0x8DA0BE4
	internal void .ctor(TextAsset.CreateOptions options, string text) { }

	// RVA: -1 Offset: -1
	public NativeArray<T> GetData<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BAD20 Offset: 0x79BAD20 VA: 0x79BAD20
	|-TextAsset.GetData<byte>
	|
	|-RVA: 0x79BADBC Offset: 0x79BADBC VA: 0x79BADBC
	|-TextAsset.GetData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DA0D90 Offset: 0x8DA0D90 VA: 0x8DA0D90
	internal string GetPreview(int maxChars) { }

	// RVA: 0x8DA0714 Offset: 0x8DA0714 VA: 0x8DA0714
	internal static string DecodeString(byte[] bytes) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal enum CreateOptions // TypeDefIndex: 42450
{

	// Fields
	public int value__; // 0x0
	public const TextAsset.CreateOptions None = 0;
	public const TextAsset.CreateOptions CreateNativeObject = 1;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private static class EncodingUtility // TypeDefIndex: 42451
{

	// Fields
	internal static readonly KeyValuePair<byte[], Encoding>[] encodingLookup; // 0x0
	internal static readonly Encoding targetEncoding; // 0x8

	// Methods

	// RVA: 0x8DA0E00 Offset: 0x8DA0E00 VA: 0x8DA0E00
	private static void .cctor() { }
}
