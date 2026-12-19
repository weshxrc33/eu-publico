// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BackendLogRsaEncryptor : IDisposable // TypeDefIndex: 32093
{

	// Fields
	public const string HeaderPrefix = "file_header_prefix";
	private const string PublicKeyPem = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtm1tj4dB2xJVrx5QHpi9\ndqu4nWyxEg2MInpg4bn9Bb7ubO1EwuvLrLDuJDEDUqMNk6WLiRz2Pge3T9VN0HyW\nfZ1lzez+6QTVHFvvyNO+8mRGZN5xB2PPgr03+W/6qLUd+c9DAHiWrJ1u8L+DJL3j\n1SL3Wi5M7B/mgHsw3PV23qVQ2rE8d7nrw2xK52GKh2PLPmI3ntJqVfKV/xXjsrXz\nk0WnQyzAlBkpbQ3x5IClWb3ce5VRUWRx3UB0//bUTwCOHnlXxLHQ8zMZBbVuTizX\n8s3Pq1UKvg72xWdFFgdsjsuQhjyPIHd+2HwOzlHhbE7uOTlvV2UcdHh+2y5Btz2x\nAwIDAQAB";
	private static RSACryptoServiceProvider s_RsaPublic; // 0x0
	private static readonly object s_RsaLock; // 0x8
	private AesManaged m_Aes; // 0x10
	private bool m_Disposed; // 0x18
	[CompilerGenerated]
	private bool <HeaderWritten>k__BackingField; // 0x19

	// Properties
	public bool HeaderWritten { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x55129A0 Offset: 0x55129A0 VA: 0x55129A0
	public bool get_HeaderWritten() { }

	[CompilerGenerated]
	// RVA: 0x55129A8 Offset: 0x55129A8 VA: 0x55129A8
	private void set_HeaderWritten(bool value) { }

	// RVA: 0x55129B0 Offset: 0x55129B0 VA: 0x55129B0
	private static RSACryptoServiceProvider GetRsaPublic() { }

	// RVA: 0x5512D04 Offset: 0x5512D04 VA: 0x5512D04
	public string CreateHeaderLine() { }

	// RVA: 0x551311C Offset: 0x551311C VA: 0x551311C
	public void MarkHeaderWritten() { }

	// RVA: 0x5513180 Offset: 0x5513180 VA: 0x5513180
	public string EncryptLine(string plainText) { }

	// RVA: 0x5513634 Offset: 0x5513634 VA: 0x5513634 Slot: 4
	public void Dispose() { }

	// RVA: 0x5513098 Offset: 0x5513098 VA: 0x5513098
	private void DisposeAes() { }

	// RVA: 0x5512BD8 Offset: 0x5512BD8 VA: 0x5512BD8
	private static RSACryptoServiceProvider CreateRsaFromPublicPem(string pem) { }

	// RVA: 0x5513700 Offset: 0x5513700 VA: 0x5513700
	private static byte[] DecodePemBody(string pem) { }

	// RVA: 0x551385C Offset: 0x551385C VA: 0x551385C
	private static RSAParameters ParseSubjectPublicKeyInfo(byte[] der) { }

	// RVA: 0x55139F4 Offset: 0x55139F4 VA: 0x55139F4
	private static void ExpectTag(byte[] data, ref int offset, byte tag) { }

	// RVA: 0x5513AEC Offset: 0x5513AEC VA: 0x5513AEC
	private static int ReadDerLength(byte[] data, ref int offset) { }

	// RVA: 0x5513BCC Offset: 0x5513BCC VA: 0x5513BCC
	private static byte[] ReadDerInteger(byte[] data, ref int offset) { }

	// RVA: 0x5513D1C Offset: 0x5513D1C VA: 0x5513D1C
	public void .ctor() { }

	// RVA: 0x5513D24 Offset: 0x5513D24 VA: 0x5513D24
	private static void .cctor() { }
}
