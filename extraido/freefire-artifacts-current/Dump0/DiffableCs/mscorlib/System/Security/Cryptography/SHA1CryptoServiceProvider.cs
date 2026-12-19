// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class SHA1CryptoServiceProvider : SHA1 // TypeDefIndex: 40553
{

	// Fields
	private SHA1Internal sha; // 0x28

	// Methods

	// RVA: 0x89F505C Offset: 0x89F505C VA: 0x89F505C
	public void .ctor() { }

	// RVA: 0x89F50D0 Offset: 0x89F50D0 VA: 0x89F50D0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x89F5180 Offset: 0x89F5180 VA: 0x89F5180 Slot: 13
	protected override void Dispose(bool disposing) { }

	// RVA: 0x89F5188 Offset: 0x89F5188 VA: 0x89F5188 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89F51A8 Offset: 0x89F51A8 VA: 0x89F51A8 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89F51C4 Offset: 0x89F51C4 VA: 0x89F51C4 Slot: 20
	public override void Initialize() { }
}
