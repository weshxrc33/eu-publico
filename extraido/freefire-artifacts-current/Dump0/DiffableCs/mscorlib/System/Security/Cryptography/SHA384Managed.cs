// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class SHA384Managed : SHA384 // TypeDefIndex: 40530
{

	// Fields
	private byte[] _buffer; // 0x28
	private ulong _count; // 0x30
	private ulong[] _stateSHA384; // 0x38
	private ulong[] _W; // 0x40
	private static readonly ulong[] _K; // 0x0

	// Methods

	// RVA: 0x89E5C6C Offset: 0x89E5C6C VA: 0x89E5C6C
	public void .ctor() { }

	// RVA: 0x89E5E60 Offset: 0x89E5E60 VA: 0x89E5E60 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89E5EB0 Offset: 0x89E5EB0 VA: 0x89E5EB0 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89E6098 Offset: 0x89E6098 VA: 0x89E6098 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89E5D5C Offset: 0x89E5D5C VA: 0x89E5D5C
	private void InitializeState() { }

	// RVA: 0x89E5EB4 Offset: 0x89E5EB4 VA: 0x89E5EB4
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x89E609C Offset: 0x89E609C VA: 0x89E609C
	private byte[] _EndHash() { }

	// RVA: 0x89E6218 Offset: 0x89E6218 VA: 0x89E6218
	private static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block) { }

	// RVA: 0x89E7270 Offset: 0x89E7270 VA: 0x89E7270
	private static ulong RotateRight(ulong x, int n) { }

	// RVA: 0x89E71E4 Offset: 0x89E71E4 VA: 0x89E71E4
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	// RVA: 0x89E725C Offset: 0x89E725C VA: 0x89E725C
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	// RVA: 0x89E71F4 Offset: 0x89E71F4 VA: 0x89E71F4
	private static ulong Sigma_0(ulong x) { }

	// RVA: 0x89E717C Offset: 0x89E717C VA: 0x89E717C
	private static ulong Sigma_1(ulong x) { }

	// RVA: 0x89E7278 Offset: 0x89E7278 VA: 0x89E7278
	private static ulong sigma_0(ulong x) { }

	// RVA: 0x89E72E0 Offset: 0x89E72E0 VA: 0x89E72E0
	private static ulong sigma_1(ulong x) { }

	// RVA: 0x89E7034 Offset: 0x89E7034 VA: 0x89E7034
	private static void SHA384Expand(ulong* x) { }

	// RVA: 0x89E7348 Offset: 0x89E7348 VA: 0x89E7348
	private static void .cctor() { }
}
