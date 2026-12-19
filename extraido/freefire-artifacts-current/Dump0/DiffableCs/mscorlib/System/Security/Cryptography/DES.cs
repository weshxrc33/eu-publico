// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class DES : SymmetricAlgorithm // TypeDefIndex: 40491
{

	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public override byte[] Key { get; set; }

	// Methods

	// RVA: 0x89D7220 Offset: 0x89D7220 VA: 0x89D7220
	protected void .ctor() { }

	// RVA: 0x89D72C4 Offset: 0x89D72C4 VA: 0x89D72C4 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x89D7788 Offset: 0x89D7788 VA: 0x89D7788 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x89D79CC Offset: 0x89D79CC VA: 0x89D79CC
	public static DES Create() { }

	// RVA: 0x89D73D8 Offset: 0x89D73D8 VA: 0x89D73D8
	public static bool IsWeakKey(byte[] rgbKey) { }

	// RVA: 0x89D753C Offset: 0x89D753C VA: 0x89D753C
	public static bool IsSemiWeakKey(byte[] rgbKey) { }

	// RVA: 0x89D7B7C Offset: 0x89D7B7C VA: 0x89D7B7C
	private static bool IsLegalKeySize(byte[] rgbKey) { }

	// RVA: 0x89D7B9C Offset: 0x89D7B9C VA: 0x89D7B9C
	private static ulong QuadWordFromBigEndian(byte[] block) { }

	// RVA: 0x89D7C38 Offset: 0x89D7C38 VA: 0x89D7C38
	private static void .cctor() { }
}
