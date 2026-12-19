// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
public sealed class RNGCryptoServiceProvider : RandomNumberGenerator // TypeDefIndex: 40549
{

	// Fields
	private static object _lock; // 0x0
	private IntPtr _handle; // 0x10

	// Methods

	// RVA: 0x89F2A9C Offset: 0x89F2A9C VA: 0x89F2A9C
	private static void .cctor() { }

	// RVA: 0x89F2B2C Offset: 0x89F2B2C VA: 0x89F2B2C
	public void .ctor() { }

	// RVA: 0x89F2BAC Offset: 0x89F2BAC VA: 0x89F2BAC
	private void Check() { }

	// RVA: 0x89F2B28 Offset: 0x89F2B28 VA: 0x89F2B28
	private static bool RngOpen() { }

	// RVA: 0x89F2BA8 Offset: 0x89F2BA8 VA: 0x89F2BA8
	private static IntPtr RngInitialize(byte* seed, IntPtr seed_length) { }

	// RVA: 0x89F2C28 Offset: 0x89F2C28 VA: 0x89F2C28
	private static IntPtr RngGetBytes(IntPtr handle, byte* data, IntPtr data_length) { }

	// RVA: 0x89F2C2C Offset: 0x89F2C2C VA: 0x89F2C2C
	private static void RngClose(IntPtr handle) { }

	// RVA: 0x89F2C30 Offset: 0x89F2C30 VA: 0x89F2C30 Slot: 6
	public override void GetBytes(byte[] data) { }

	// RVA: 0x89F2E8C Offset: 0x89F2E8C VA: 0x89F2E8C Slot: 7
	public override void GetNonZeroBytes(byte[] data) { }

	// RVA: 0x89F304C Offset: 0x89F304C VA: 0x89F304C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x89F3144 Offset: 0x89F3144 VA: 0x89F3144 Slot: 5
	protected override void Dispose(bool disposing) { }
}
