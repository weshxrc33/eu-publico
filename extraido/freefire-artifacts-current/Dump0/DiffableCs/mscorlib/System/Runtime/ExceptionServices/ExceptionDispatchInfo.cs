// Dll : mscorlib.dll
// Namespace: System.Runtime.ExceptionServices
public sealed class ExceptionDispatchInfo // TypeDefIndex: 40881
{

	// Fields
	private Exception m_Exception; // 0x10
	private object m_stackTrace; // 0x18

	// Properties
	internal object BinaryStackTraceArray { get; }
	public Exception SourceException { get; }

	// Methods

	// RVA: 0x8A5B3B4 Offset: 0x8A5B3B4 VA: 0x8A5B3B4
	private void .ctor(Exception exception) { }

	// RVA: 0x8A5B4FC Offset: 0x8A5B4FC VA: 0x8A5B4FC
	internal object get_BinaryStackTraceArray() { }

	// RVA: 0x8A5AF6C Offset: 0x8A5AF6C VA: 0x8A5AF6C
	public static ExceptionDispatchInfo Capture(Exception source) { }

	// RVA: 0x8A5B504 Offset: 0x8A5B504 VA: 0x8A5B504
	public Exception get_SourceException() { }

	[StackTraceHidden]
	// RVA: 0x8A5B030 Offset: 0x8A5B030 VA: 0x8A5B030
	public void Throw() { }
}
