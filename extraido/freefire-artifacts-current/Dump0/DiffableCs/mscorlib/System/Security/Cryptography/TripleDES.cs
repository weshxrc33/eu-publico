// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class TripleDES : SymmetricAlgorithm // TypeDefIndex: 40541
{

	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public override byte[] Key { get; set; }

	// Methods

	// RVA: 0x89E9A30 Offset: 0x89E9A30 VA: 0x89E9A30
	protected void .ctor() { }

	// RVA: 0x89E9AE0 Offset: 0x89E9AE0 VA: 0x89E9AE0 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x89E9D68 Offset: 0x89E9D68 VA: 0x89E9D68 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x89EA00C Offset: 0x89EA00C VA: 0x89EA00C
	public static TripleDES Create() { }

	// RVA: 0x89E9BC4 Offset: 0x89E9BC4 VA: 0x89E9BC4
	public static bool IsWeakKey(byte[] rgbKey) { }

	// RVA: 0x89EA1F0 Offset: 0x89EA1F0 VA: 0x89EA1F0
	private static bool EqualBytes(byte[] rgbKey, int start1, int start2, int count) { }

	// RVA: 0x89EA118 Offset: 0x89EA118 VA: 0x89EA118
	private static bool IsLegalKeySize(byte[] rgbKey) { }

	// RVA: 0x89EA3A8 Offset: 0x89EA3A8 VA: 0x89EA3A8
	private static void .cctor() { }
}
