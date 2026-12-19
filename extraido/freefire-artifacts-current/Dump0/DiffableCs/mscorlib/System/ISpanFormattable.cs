// Dll : mscorlib.dll
// Namespace: System
internal interface ISpanFormattable // TypeDefIndex: 40016
{

	// Methods

	//  Slot: 0
	public abstract bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider);
}
