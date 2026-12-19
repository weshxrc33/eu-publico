// Dll : mscorlib.dll
// Namespace: System.Text
public abstract class EncodingProvider // TypeDefIndex: 40422
{

	// Fields
	private static object s_InternalSyncObject; // 0x0
	private static EncodingProvider[] s_providers; // 0x8

	// Methods

	//  Slot: 4
	public abstract Encoding GetEncoding(string name);

	//  Slot: 5
	public abstract Encoding GetEncoding(int codepage);

	// RVA: 0x89AF698 Offset: 0x89AF698 VA: 0x89AF698 Slot: 6
	public virtual Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	// RVA: 0x89AF7D8 Offset: 0x89AF7D8 VA: 0x89AF7D8
	internal static Encoding GetEncodingFromProvider(int codepage) { }

	// RVA: 0x89AF8E8 Offset: 0x89AF8E8 VA: 0x89AF8E8
	internal static Encoding GetEncodingFromProvider(string encodingName) { }

	// RVA: 0x89AF9F8 Offset: 0x89AF9F8 VA: 0x89AF9F8
	internal static Encoding GetEncodingFromProvider(int codepage, EncoderFallback enc, DecoderFallback dec) { }

	// RVA: 0x89AFB20 Offset: 0x89AFB20 VA: 0x89AFB20
	private static void .cctor() { }
}
