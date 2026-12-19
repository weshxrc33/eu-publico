// Dll : System.Core.dll
// Namespace: System.Security.Cryptography
public sealed class AesCryptoServiceProvider : Aes // TypeDefIndex: 43859
{

	// Properties
	public override byte[] IV { get; set; }
	public override byte[] Key { get; set; }
	public override int KeySize { get; set; }
	public override int FeedbackSize { get; set; }
	public override CipherMode Mode { get; set; }
	public override PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x8C68D70 Offset: 0x8C68D70 VA: 0x8C68D70
	public void .ctor() { }

	// RVA: 0x8C68DE0 Offset: 0x8C68DE0 VA: 0x8C68DE0 Slot: 27
	public override void GenerateIV() { }

	// RVA: 0x8C68E18 Offset: 0x8C68E18 VA: 0x8C68E18 Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x8C68E50 Offset: 0x8C68E50 VA: 0x8C68E50 Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv) { }

	// RVA: 0x8C696B4 Offset: 0x8C696B4 VA: 0x8C696B4 Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv) { }

	// RVA: 0x8C697B8 Offset: 0x8C697B8 VA: 0x8C697B8 Slot: 10
	public override byte[] get_IV() { }

	// RVA: 0x8C697C0 Offset: 0x8C697C0 VA: 0x8C697C0 Slot: 11
	public override void set_IV(byte[] value) { }

	// RVA: 0x8C697C8 Offset: 0x8C697C8 VA: 0x8C697C8 Slot: 12
	public override byte[] get_Key() { }

	// RVA: 0x8C697D0 Offset: 0x8C697D0 VA: 0x8C697D0 Slot: 13
	public override void set_Key(byte[] value) { }

	// RVA: 0x8C697D8 Offset: 0x8C697D8 VA: 0x8C697D8 Slot: 16
	public override int get_KeySize() { }

	// RVA: 0x8C697E0 Offset: 0x8C697E0 VA: 0x8C697E0 Slot: 17
	public override void set_KeySize(int value) { }

	// RVA: 0x8C697E8 Offset: 0x8C697E8 VA: 0x8C697E8 Slot: 8
	public override int get_FeedbackSize() { }

	// RVA: 0x8C697F0 Offset: 0x8C697F0 VA: 0x8C697F0 Slot: 9
	public override void set_FeedbackSize(int value) { }

	// RVA: 0x8C697F8 Offset: 0x8C697F8 VA: 0x8C697F8 Slot: 18
	public override CipherMode get_Mode() { }

	// RVA: 0x8C69800 Offset: 0x8C69800 VA: 0x8C69800 Slot: 19
	public override void set_Mode(CipherMode value) { }

	// RVA: 0x8C69864 Offset: 0x8C69864 VA: 0x8C69864 Slot: 20
	public override PaddingMode get_Padding() { }

	// RVA: 0x8C6986C Offset: 0x8C6986C VA: 0x8C6986C Slot: 21
	public override void set_Padding(PaddingMode value) { }

	// RVA: 0x8C69874 Offset: 0x8C69874 VA: 0x8C69874 Slot: 24
	public override ICryptoTransform CreateDecryptor() { }

	// RVA: 0x8C698F0 Offset: 0x8C698F0 VA: 0x8C698F0 Slot: 22
	public override ICryptoTransform CreateEncryptor() { }

	// RVA: 0x8C6996C Offset: 0x8C6996C VA: 0x8C6996C Slot: 5
	protected override void Dispose(bool disposing) { }
}
