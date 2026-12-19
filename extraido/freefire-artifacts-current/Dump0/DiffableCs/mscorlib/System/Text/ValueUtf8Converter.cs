// Dll : mscorlib.dll
// Namespace: System.Text
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
internal struct ValueUtf8Converter // TypeDefIndex: 40441
{

	// Fields
	private byte[] _arrayToReturnToPool; // 0x0
	private Span<byte> _bytes; // 0x8

	// Methods

	// RVA: 0x89C301C Offset: 0x89C301C VA: 0x89C301C
	public void .ctor(Span<byte> initialBuffer) { }

	// RVA: 0x89C3028 Offset: 0x89C3028 VA: 0x89C3028
	public Span<byte> ConvertAndTerminateString(ReadOnlySpan<char> value) { }

	// RVA: 0x89C32F8 Offset: 0x89C32F8 VA: 0x89C32F8
	public void Dispose() { }
}
