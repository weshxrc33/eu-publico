// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class RC2 : SymmetricAlgorithm // TypeDefIndex: 40512
{

	// Fields
	protected int EffectiveKeySizeValue; // 0x44
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public virtual int EffectiveKeySize { get; }
	public override int KeySize { get; set; }

	// Methods

	// RVA: 0x89DA7B4 Offset: 0x89DA7B4 VA: 0x89DA7B4
	protected void .ctor() { }

	// RVA: 0x89DA858 Offset: 0x89DA858 VA: 0x89DA858 Slot: 28
	public virtual int get_EffectiveKeySize() { }

	// RVA: 0x89DA874 Offset: 0x89DA874 VA: 0x89DA874 Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x89DA87C Offset: 0x89DA87C VA: 0x89DA87C Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x89DA8E8 Offset: 0x89DA8E8 VA: 0x89DA8E8
	private static void .cctor() { }
}
