// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public abstract class DecoderFallback // TypeDefIndex: 40405
{

	// Fields
	private static DecoderFallback s_replacementFallback; // 0x0
	private static DecoderFallback s_exceptionFallback; // 0x8

	// Properties
	public static DecoderFallback ReplacementFallback { get; }
	public static DecoderFallback ExceptionFallback { get; }
	public abstract int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C0C3C0 Offset: 0x8C0C3C0 VA: 0x8C0C3C0
	public static DecoderFallback get_ReplacementFallback() { }

	// RVA: 0x8C1042C Offset: 0x8C1042C VA: 0x8C1042C
	public static DecoderFallback get_ExceptionFallback() { }

	//  Slot: 4
	public abstract DecoderFallbackBuffer CreateFallbackBuffer();

	//  Slot: 5
	public abstract int get_MaxCharCount();

	// RVA: 0x8C0FA10 Offset: 0x8C0FA10 VA: 0x8C0FA10
	protected void .ctor() { }
}
