// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public abstract class SymmetricAlgorithm : IDisposable // TypeDefIndex: 40540
{

	// Fields
	protected int BlockSizeValue; // 0x10
	protected int FeedbackSizeValue; // 0x14
	protected byte[] IVValue; // 0x18
	protected byte[] KeyValue; // 0x20
	protected KeySizes[] LegalBlockSizesValue; // 0x28
	protected KeySizes[] LegalKeySizesValue; // 0x30
	protected int KeySizeValue; // 0x38
	protected CipherMode ModeValue; // 0x3C
	protected PaddingMode PaddingValue; // 0x40

	// Properties
	public virtual int BlockSize { get; set; }
	public virtual int FeedbackSize { get; set; }
	public virtual byte[] IV { get; set; }
	public virtual byte[] Key { get; set; }
	public virtual KeySizes[] LegalBlockSizes { get; }
	public virtual KeySizes[] LegalKeySizes { get; }
	public virtual int KeySize { get; set; }
	public virtual CipherMode Mode { get; set; }
	public virtual PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x89E8D04 Offset: 0x89E8D04 VA: 0x89E8D04
	protected void .ctor() { }

	// RVA: 0x89E8D34 Offset: 0x89E8D34 VA: 0x89E8D34 Slot: 4
	public void Dispose() { }

	// RVA: 0x89E8DCC Offset: 0x89E8DCC VA: 0x89E8DCC
	public void Clear() { }

	// RVA: 0x89E8E8C Offset: 0x89E8E8C VA: 0x89E8E8C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x89E8F08 Offset: 0x89E8F08 VA: 0x89E8F08 Slot: 6
	public virtual int get_BlockSize() { }

	// RVA: 0x89E8F10 Offset: 0x89E8F10 VA: 0x89E8F10 Slot: 7
	public virtual void set_BlockSize(int value) { }

	// RVA: 0x89E9014 Offset: 0x89E9014 VA: 0x89E9014 Slot: 8
	public virtual int get_FeedbackSize() { }

	// RVA: 0x89E901C Offset: 0x89E901C VA: 0x89E901C Slot: 9
	public virtual void set_FeedbackSize(int value) { }

	// RVA: 0x89E909C Offset: 0x89E909C VA: 0x89E909C Slot: 10
	public virtual byte[] get_IV() { }

	// RVA: 0x89E913C Offset: 0x89E913C VA: 0x89E913C Slot: 11
	public virtual void set_IV(byte[] value) { }

	// RVA: 0x89E92B0 Offset: 0x89E92B0 VA: 0x89E92B0 Slot: 12
	public virtual byte[] get_Key() { }

	// RVA: 0x89E9350 Offset: 0x89E9350 VA: 0x89E9350 Slot: 13
	public virtual void set_Key(byte[] value) { }

	// RVA: 0x89E9634 Offset: 0x89E9634 VA: 0x89E9634 Slot: 14
	public virtual KeySizes[] get_LegalBlockSizes() { }

	// RVA: 0x89E96B0 Offset: 0x89E96B0 VA: 0x89E96B0 Slot: 15
	public virtual KeySizes[] get_LegalKeySizes() { }

	// RVA: 0x89E972C Offset: 0x89E972C VA: 0x89E972C Slot: 16
	public virtual int get_KeySize() { }

	// RVA: 0x89E9734 Offset: 0x89E9734 VA: 0x89E9734 Slot: 17
	public virtual void set_KeySize(int value) { }

	// RVA: 0x89E9848 Offset: 0x89E9848 VA: 0x89E9848 Slot: 18
	public virtual CipherMode get_Mode() { }

	// RVA: 0x89E9850 Offset: 0x89E9850 VA: 0x89E9850 Slot: 19
	public virtual void set_Mode(CipherMode value) { }

	// RVA: 0x89E98C0 Offset: 0x89E98C0 VA: 0x89E98C0 Slot: 20
	public virtual PaddingMode get_Padding() { }

	// RVA: 0x89E98C8 Offset: 0x89E98C8 VA: 0x89E98C8 Slot: 21
	public virtual void set_Padding(PaddingMode value) { }

	// RVA: 0x89E9560 Offset: 0x89E9560 VA: 0x89E9560
	public bool ValidKeySize(int bitLength) { }

	// RVA: 0x89E9938 Offset: 0x89E9938 VA: 0x89E9938 Slot: 22
	public virtual ICryptoTransform CreateEncryptor() { }

	//  Slot: 23
	public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV);

	// RVA: 0x89E99B4 Offset: 0x89E99B4 VA: 0x89E99B4 Slot: 24
	public virtual ICryptoTransform CreateDecryptor() { }

	//  Slot: 25
	public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV);

	//  Slot: 26
	public abstract void GenerateKey();

	//  Slot: 27
	public abstract void GenerateIV();
}
