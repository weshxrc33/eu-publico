// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid // TypeDefIndex: 40834
{

	// Fields
	private static readonly UIntPtr Uninitialized; // 0x0
	private UIntPtr _numBytes; // 0x20

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8A5830C Offset: 0x8A5830C VA: 0x8A5830C
	public void AcquirePointer(ref byte* pointer) { }

	// RVA: 0x8A58564 Offset: 0x8A58564 VA: 0x8A58564
	public void ReleasePointer() { }

	// RVA: 0x8A5840C Offset: 0x8A5840C VA: 0x8A5840C
	private static InvalidOperationException NotInitialized() { }

	// RVA: 0x8A58648 Offset: 0x8A58648 VA: 0x8A58648
	private static void .cctor() { }
}
