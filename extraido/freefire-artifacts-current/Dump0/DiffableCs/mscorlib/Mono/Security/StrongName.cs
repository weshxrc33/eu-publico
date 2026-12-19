// Dll : mscorlib.dll
// Namespace: Mono.Security
internal sealed class StrongName // TypeDefIndex: 39880
{

	// Fields
	private RSA rsa; // 0x10
	private byte[] publicKey; // 0x18
	private byte[] keyToken; // 0x20
	private static object lockObject; // 0x0

	// Properties
	public RSA RSA { set; }

	// Methods

	// RVA: 0x898C078 Offset: 0x898C078 VA: 0x898C078
	public void .ctor(byte[] data) { }

	// RVA: 0x898C2A0 Offset: 0x898C2A0 VA: 0x898C2A0
	public void .ctor(RSA rsa) { }

	// RVA: 0x898C340 Offset: 0x898C340 VA: 0x898C340
	private void InvalidateCache() { }

	// RVA: 0x898C260 Offset: 0x898C260 VA: 0x898C260
	public void set_RSA(RSA value) { }

	// RVA: 0x898C374 Offset: 0x898C374 VA: 0x898C374
	private static void .cctor() { }
}
