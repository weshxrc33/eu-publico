// Dll : System.Core.dll
// Namespace: System.Security.Cryptography
public sealed class AesManaged : Aes // TypeDefIndex: 43858
{

	// Fields
	private RijndaelManaged m_rijndael; // 0x48

	// Properties
	public override int FeedbackSize { get; set; }
	public override byte[] IV { get; set; }
	public override byte[] Key { get; set; }
	public override int KeySize { get; set; }
	public override CipherMode Mode { get; set; }
	public override PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x8C682F8 Offset: 0x8C682F8 VA: 0x8C682F8
	public void .ctor() { }

	// RVA: 0x8C684D4 Offset: 0x8C684D4 VA: 0x8C684D4 Slot: 8
	public override int get_FeedbackSize() { }

	// RVA: 0x8C6850C Offset: 0x8C6850C VA: 0x8C6850C Slot: 9
	public override void set_FeedbackSize(int value) { }

	// RVA: 0x8C6854C Offset: 0x8C6854C VA: 0x8C6854C Slot: 10
	public override byte[] get_IV() { }

	// RVA: 0x8C68584 Offset: 0x8C68584 VA: 0x8C68584 Slot: 11
	public override void set_IV(byte[] value) { }

	// RVA: 0x8C685C4 Offset: 0x8C685C4 VA: 0x8C685C4 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x8C685FC Offset: 0x8C685FC VA: 0x8C685FC Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x8C68640 Offset: 0x8C68640 VA: 0x8C68640 Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x8C6867C Offset: 0x8C6867C VA: 0x8C6867C Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x8C686C0 Offset: 0x8C686C0 VA: 0x8C686C0 Slot: 18
	public override CipherMode get_Mode() { }

	// RVA: 0x8C686FC Offset: 0x8C686FC VA: 0x8C686FC Slot: 19
	public override void set_Mode(CipherMode value) { }

	// RVA: 0x8C68794 Offset: 0x8C68794 VA: 0x8C68794 Slot: 20
	public override PaddingMode get_Padding() { }

	// RVA: 0x8C687D0 Offset: 0x8C687D0 VA: 0x8C687D0 Slot: 21
	public override void set_Padding(PaddingMode value) { }

	// RVA: 0x8C68814 Offset: 0x8C68814 VA: 0x8C68814 Slot: 24
	public override ICryptoTransform CreateDecryptor() { }

	// RVA: 0x8C68850 Offset: 0x8C68850 VA: 0x8C68850 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv) { }

	// RVA: 0x8C689A8 Offset: 0x8C689A8 VA: 0x8C689A8 Slot: 22
	public override ICryptoTransform CreateEncryptor() { }

	// RVA: 0x8C689E4 Offset: 0x8C689E4 VA: 0x8C689E4 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv) { }

	// RVA: 0x8C68B3C Offset: 0x8C68B3C VA: 0x8C68B3C Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8C68CF8 Offset: 0x8C68CF8 VA: 0x8C68CF8 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x8C68D34 Offset: 0x8C68D34 VA: 0x8C68D34 Slot: 26
	public override void GenerateKey() { }
}
