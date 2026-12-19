// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class RIPEMD160Managed : RIPEMD160 // TypeDefIndex: 40519
{

	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateMD160; // 0x38
	private uint[] _blockDWords; // 0x40

	// Methods

	// RVA: 0x89DED90 Offset: 0x89DED90 VA: 0x89DED90
	public void .ctor() { }

	// RVA: 0x89DEF88 Offset: 0x89DEF88 VA: 0x89DEF88 Slot: 20
	public override void Initialize() { }

	// RVA: 0x89DF048 Offset: 0x89DF048 VA: 0x89DF048 Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89DF1EC Offset: 0x89DF1EC VA: 0x89DF1EC Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89DEF00 Offset: 0x89DEF00 VA: 0x89DEF00
	private void InitializeState() { }

	// RVA: 0x89DF04C Offset: 0x89DF04C VA: 0x89DF04C
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x89DF1F0 Offset: 0x89DF1F0 VA: 0x89DF1F0
	private byte[] _EndHash() { }

	// RVA: 0x89DF36C Offset: 0x89DF36C VA: 0x89DF36C
	private static void MDTransform(uint* blockDWords, uint* state, byte* block) { }

	// RVA: 0x89E0A68 Offset: 0x89E0A68 VA: 0x89E0A68
	private static uint F(uint x, uint y, uint z) { }

	// RVA: 0x89E0A74 Offset: 0x89E0A74 VA: 0x89E0A74
	private static uint G(uint x, uint y, uint z) { }

	// RVA: 0x89E0A84 Offset: 0x89E0A84 VA: 0x89E0A84
	private static uint H(uint x, uint y, uint z) { }

	// RVA: 0x89E0A90 Offset: 0x89E0A90 VA: 0x89E0A90
	private static uint I(uint x, uint y, uint z) { }

	// RVA: 0x89E0AA0 Offset: 0x89E0AA0 VA: 0x89E0AA0
	private static uint J(uint x, uint y, uint z) { }
}
