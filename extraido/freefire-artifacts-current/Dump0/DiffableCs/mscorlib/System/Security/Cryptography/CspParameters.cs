// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class CspParameters // TypeDefIndex: 40489
{

	// Fields
	public int ProviderType; // 0x10
	public string ProviderName; // 0x18
	public string KeyContainerName; // 0x20
	public int KeyNumber; // 0x28
	private int m_flags; // 0x2C
	private CryptoKeySecurity m_cryptoKeySecurity; // 0x30
	private SecureString m_keyPassword; // 0x38
	private IntPtr m_parentWindowHandle; // 0x40

	// Properties
	public CspProviderFlags Flags { get; set; }

	// Methods

	// RVA: 0x89D6F6C Offset: 0x89D6F6C VA: 0x89D6F6C
	public CspProviderFlags get_Flags() { }

	// RVA: 0x89D6F74 Offset: 0x89D6F74 VA: 0x89D6F74
	public void set_Flags(CspProviderFlags value) { }

	// RVA: 0x89D7058 Offset: 0x89D7058 VA: 0x89D7058
	public void .ctor(int dwTypeIn) { }

	// RVA: 0x89D70AC Offset: 0x89D70AC VA: 0x89D70AC
	public void .ctor(int dwTypeIn, string strProviderNameIn, string strContainerNameIn) { }

	// RVA: 0x89D7110 Offset: 0x89D7110 VA: 0x89D7110
	internal void .ctor(int providerType, string providerName, string keyContainerName, CspProviderFlags flags) { }
}
