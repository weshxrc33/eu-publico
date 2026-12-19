// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip.Compression.Streams
public class DeflaterOutputStream : Stream // TypeDefIndex: 1232
{

	// Fields
	private string password; // 0x28
	private ICryptoTransform cryptoTransform_; // 0x30
	protected byte[] AESAuthCode; // 0x38
	private byte[] buffer_; // 0x40
	protected Deflater deflater_; // 0x48
	protected Stream baseOutputStream_; // 0x50
	private bool isClosed_; // 0x58
	private bool isStreamOwner_; // 0x59
	private static RNGCryptoServiceProvider _aesRnd; // 0x0

	// Properties
	public bool IsStreamOwner { get; set; }
	public bool CanPatchEntries { get; }
	public string Password { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1CDC1EC Offset: 0x1CDC1EC VA: 0x1CDC1EC
	public void .ctor(Stream baseOutputStream) { }

	// RVA: 0x1CCEDDC Offset: 0x1CCEDDC VA: 0x1CCEDDC
	public void .ctor(Stream baseOutputStream, Deflater deflater) { }

	// RVA: 0x1CCEF2C Offset: 0x1CCEF2C VA: 0x1CCEF2C
	public void .ctor(Stream baseOutputStream, Deflater deflater, int bufferSize) { }

	// RVA: 0x1CD0BEC Offset: 0x1CD0BEC VA: 0x1CD0BEC Slot: 34
	public virtual void Finish() { }

	// RVA: 0x1CDC264 Offset: 0x1CDC264 VA: 0x1CDC264
	public bool get_IsStreamOwner() { }

	// RVA: 0x1CDC26C Offset: 0x1CDC26C VA: 0x1CDC26C
	public void set_IsStreamOwner(bool value) { }

	// RVA: 0x1CD0790 Offset: 0x1CD0790 VA: 0x1CD0790
	public bool get_CanPatchEntries() { }

	// RVA: 0x1CDC274 Offset: 0x1CDC274 VA: 0x1CDC274
	public string get_Password() { }

	// RVA: 0x1CDC27C Offset: 0x1CDC27C VA: 0x1CDC27C
	public void set_Password(string value) { }

	// RVA: 0x1CD0F4C Offset: 0x1CD0F4C VA: 0x1CD0F4C
	protected void EncryptBlock(byte[] buffer, int offset, int length) { }

	// RVA: 0x1CD0E6C Offset: 0x1CD0E6C VA: 0x1CD0E6C
	protected void InitializePassword(string password) { }

	// RVA: 0x1CD102C Offset: 0x1CD102C VA: 0x1CD102C
	protected void InitializeAESPassword(ZipEntry entry, string rawPassword, out byte[] salt, out byte[] pwdVerifier) { }

	// RVA: 0x1CDC29C Offset: 0x1CDC29C VA: 0x1CDC29C
	protected void Deflate() { }

	// RVA: 0x1CDC3B8 Offset: 0x1CDC3B8 VA: 0x1CDC3B8 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1CDC3C0 Offset: 0x1CDC3C0 VA: 0x1CDC3C0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1CDC3C8 Offset: 0x1CDC3C8 VA: 0x1CDC3C8 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x1CDC400 Offset: 0x1CDC400 VA: 0x1CDC400 Slot: 11
	public override long get_Length() { }

	// RVA: 0x1CDC438 Offset: 0x1CDC438 VA: 0x1CDC438 Slot: 12
	public override long get_Position() { }

	// RVA: 0x1CDC470 Offset: 0x1CDC470 VA: 0x1CDC470 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x1CDC4C4 Offset: 0x1CDC4C4 VA: 0x1CDC4C4 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1CDC518 Offset: 0x1CDC518 VA: 0x1CDC518 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1CDC56C Offset: 0x1CDC56C VA: 0x1CDC56C Slot: 30
	public override int ReadByte() { }

	// RVA: 0x1CDC5C0 Offset: 0x1CDC5C0 VA: 0x1CDC5C0 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CDC614 Offset: 0x1CDC614 VA: 0x1CDC614 Slot: 18
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1CDC668 Offset: 0x1CDC668 VA: 0x1CDC668 Slot: 22
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1CDC6BC Offset: 0x1CDC6BC VA: 0x1CDC6BC Slot: 16
	public override void Flush() { }

	// RVA: 0x1CDC714 Offset: 0x1CDC714 VA: 0x1CDC714 Slot: 14
	public override void Close() { }

	// RVA: 0x1CDC948 Offset: 0x1CDC948 VA: 0x1CDC948
	private void GetAuthCodeIfAES() { }

	// RVA: 0x1CDCA4C Offset: 0x1CDCA4C VA: 0x1CDCA4C Slot: 33
	public override void WriteByte(byte value) { }

	// RVA: 0x1CD1478 Offset: 0x1CD1478 VA: 0x1CD1478 Slot: 31
	public override void Write(byte[] buffer, int offset, int count) { }
}
