// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class SHA256Managed : SHA256 // TypeDefIndex: 40528
{

	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateSHA256; // 0x38
	private uint[] _W; // 0x40
	private static readonly uint[] _K; // 0x0

	// Methods

	// RVA: 0x89E474C Offset: 0x89E474C VA: 0x89E474C
	public void .ctor() { }

	// RVA: 0x89E4900 Offset: 0x89E4900 VA: 0x89E4900 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89E4950 Offset: 0x89E4950 VA: 0x89E4950 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89E4B3C Offset: 0x89E4B3C VA: 0x89E4B3C Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89E483C Offset: 0x89E483C VA: 0x89E483C
	private void InitializeState() { }

	// RVA: 0x89E4954 Offset: 0x89E4954 VA: 0x89E4954
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x89E4B40 Offset: 0x89E4B40 VA: 0x89E4B40
	private byte[] _EndHash() { }

	// RVA: 0x89E4CBC Offset: 0x89E4CBC VA: 0x89E4CBC
	private static void SHATransform(uint* expandedBuffer, uint* state, byte* block) { }

	// RVA: 0x89E5ACC Offset: 0x89E5ACC VA: 0x89E5ACC
	private static uint RotateRight(uint x, int n) { }

	// RVA: 0x89E5A40 Offset: 0x89E5A40 VA: 0x89E5A40
	private static uint Ch(uint x, uint y, uint z) { }

	// RVA: 0x89E5AB8 Offset: 0x89E5AB8 VA: 0x89E5AB8
	private static uint Maj(uint x, uint y, uint z) { }

	// RVA: 0x89E5AD4 Offset: 0x89E5AD4 VA: 0x89E5AD4
	private static uint sigma_0(uint x) { }

	// RVA: 0x89E5B3C Offset: 0x89E5B3C VA: 0x89E5B3C
	private static uint sigma_1(uint x) { }

	// RVA: 0x89E5A50 Offset: 0x89E5A50 VA: 0x89E5A50
	private static uint Sigma_0(uint x) { }

	// RVA: 0x89E59D8 Offset: 0x89E59D8 VA: 0x89E59D8
	private static uint Sigma_1(uint x) { }

	// RVA: 0x89E5890 Offset: 0x89E5890 VA: 0x89E5890
	private static void SHA256Expand(uint* x) { }

	// RVA: 0x89E5BA4 Offset: 0x89E5BA4 VA: 0x89E5BA4
	private static void .cctor() { }
}
