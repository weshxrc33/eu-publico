// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public class X509Chain : IDisposable // TypeDefIndex: 43243
{

	// Fields
	private X509ChainImpl impl; // 0x10

	// Methods

	// RVA: 0x8CB3FEC Offset: 0x8CB3FEC VA: 0x8CB3FEC
	public void .ctor() { }

	// RVA: 0x8CB4060 Offset: 0x8CB4060 VA: 0x8CB4060
	public void .ctor(bool useMachineContext) { }

	[MonoTODO("Mono's X509Chain is fully managed. All handles are invalid.")]
	// RVA: 0x8CB413C Offset: 0x8CB413C VA: 0x8CB413C
	public void .ctor(IntPtr chainContext) { }

	// RVA: 0x8CB4184 Offset: 0x8CB4184 VA: 0x8CB4184 Slot: 4
	public void Dispose() { }

	// RVA: 0x8CB421C Offset: 0x8CB421C VA: 0x8CB421C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8CB435C Offset: 0x8CB435C VA: 0x8CB435C Slot: 1
	protected override void Finalize() { }
}
