// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public abstract class EncoderFallback // TypeDefIndex: 40416
{

	// Fields
	private static EncoderFallback s_replacementFallback; // 0x0
	private static EncoderFallback s_exceptionFallback; // 0x8

	// Properties
	public static EncoderFallback ReplacementFallback { get; }
	public static EncoderFallback ExceptionFallback { get; }
	public abstract int MaxCharCount { get; }

	// Methods

	// RVA: 0x8C0C2D4 Offset: 0x8C0C2D4 VA: 0x8C0C2D4
	public static EncoderFallback get_ReplacementFallback() { }

	// RVA: 0x8C12FE8 Offset: 0x8C12FE8 VA: 0x8C12FE8
	public static EncoderFallback get_ExceptionFallback() { }

	//  Slot: 4
	public abstract EncoderFallbackBuffer CreateFallbackBuffer();

	//  Slot: 5
	public abstract int get_MaxCharCount();

	// RVA: 0x8C120C4 Offset: 0x8C120C4 VA: 0x8C120C4
	protected void .ctor() { }
}
