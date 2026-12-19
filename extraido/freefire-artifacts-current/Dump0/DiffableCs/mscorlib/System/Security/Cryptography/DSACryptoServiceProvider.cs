// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class DSACryptoServiceProvider : DSA // TypeDefIndex: 40546
{

	// Fields
	private KeyPairPersistence store; // 0x20
	private bool persistKey; // 0x28
	private bool persisted; // 0x29
	private bool privateKeyExportable; // 0x2A
	private bool m_disposed; // 0x2B
	private DSAManaged dsa; // 0x30
	private static bool useMachineKeyStore; // 0x0

	// Properties
	public override int KeySize { get; }

	// Methods

	// RVA: 0x89EF558 Offset: 0x89EF558 VA: 0x89EF558
	public void .ctor() { }

	// RVA: 0x89EF590 Offset: 0x89EF590 VA: 0x89EF590
	public void .ctor(int dwKeySize) { }

	// RVA: 0x89EF5CC Offset: 0x89EF5CC VA: 0x89EF5CC
	private void Common(int dwKeySize, bool parameters) { }

	// RVA: 0x89EF828 Offset: 0x89EF828 VA: 0x89EF828 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x89EF8D4 Offset: 0x89EF8D4 VA: 0x89EF8D4 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x89EF90C Offset: 0x89EF90C VA: 0x89EF90C Slot: 9
	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x89EF9B8 Offset: 0x89EF9B8 VA: 0x89EF9B8 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89EFA1C Offset: 0x89EFA1C VA: 0x89EFA1C
	private void OnKeyGenerated(object sender, EventArgs e) { }
}
