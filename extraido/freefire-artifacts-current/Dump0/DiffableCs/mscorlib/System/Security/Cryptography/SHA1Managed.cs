// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class SHA1Managed : SHA1 // TypeDefIndex: 40526
{

	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateSHA1; // 0x38
	private uint[] _expandedBuffer; // 0x40

	// Methods

	// RVA: 0x89E331C Offset: 0x89E331C VA: 0x89E331C
	public void .ctor() { }

	// RVA: 0x89E350C Offset: 0x89E350C VA: 0x89E350C Slot: 20
	public override void Initialize() { }

	// RVA: 0x89E35CC Offset: 0x89E35CC VA: 0x89E35CC Slot: 18
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x89E3770 Offset: 0x89E3770 VA: 0x89E3770 Slot: 19
	protected override byte[] HashFinal() { }

	// RVA: 0x89E3484 Offset: 0x89E3484 VA: 0x89E3484
	private void InitializeState() { }

	// RVA: 0x89E35D0 Offset: 0x89E35D0 VA: 0x89E35D0
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x89E3774 Offset: 0x89E3774 VA: 0x89E3774
	private byte[] _EndHash() { }

	// RVA: 0x89E38F0 Offset: 0x89E38F0 VA: 0x89E38F0
	private static void SHATransform(uint* expandedBuffer, uint* state, byte* block) { }

	// RVA: 0x89E4694 Offset: 0x89E4694 VA: 0x89E4694
	private static void SHAExpand(uint* x) { }
}
