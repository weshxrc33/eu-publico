// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class SHA512Managed : SHA512 // TypeDefIndex: 40532
{

	// Fields
	private byte[] _buffer; // 0x28
	private ulong _count; // 0x30
	private ulong[] _stateSHA512; // 0x38
	private ulong[] _W; // 0x40
	private static readonly ulong[] _K; // 0x0

	// Methods

	// RVA: 0x89E7410 Offset: 0x89E7410 VA: 0x89E7410
	public void .ctor() { }

	// RVA: 0x89E7604 Offset: 0x89E7604 VA: 0x89E7604 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89E7654 Offset: 0x89E7654 VA: 0x89E7654 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89E783C Offset: 0x89E783C VA: 0x89E783C Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89E7500 Offset: 0x89E7500 VA: 0x89E7500
	private void InitializeState() { }

	// RVA: 0x89E7658 Offset: 0x89E7658 VA: 0x89E7658
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x89E7840 Offset: 0x89E7840 VA: 0x89E7840
	private byte[] _EndHash() { }

	// RVA: 0x89E79BC Offset: 0x89E79BC VA: 0x89E79BC
	private static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block) { }

	// RVA: 0x89E87EC Offset: 0x89E87EC VA: 0x89E87EC
	private static ulong RotateRight(ulong x, int n) { }

	// RVA: 0x89E8760 Offset: 0x89E8760 VA: 0x89E8760
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	// RVA: 0x89E87D8 Offset: 0x89E87D8 VA: 0x89E87D8
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	// RVA: 0x89E8770 Offset: 0x89E8770 VA: 0x89E8770
	private static ulong Sigma_0(ulong x) { }

	// RVA: 0x89E86F8 Offset: 0x89E86F8 VA: 0x89E86F8
	private static ulong Sigma_1(ulong x) { }

	// RVA: 0x89E87F4 Offset: 0x89E87F4 VA: 0x89E87F4
	private static ulong sigma_0(ulong x) { }

	// RVA: 0x89E885C Offset: 0x89E885C VA: 0x89E885C
	private static ulong sigma_1(ulong x) { }

	// RVA: 0x89E85B0 Offset: 0x89E85B0 VA: 0x89E85B0
	private static void SHA512Expand(ulong* x) { }

	// RVA: 0x89E88C4 Offset: 0x89E88C4 VA: 0x89E88C4
	private static void .cctor() { }
}
