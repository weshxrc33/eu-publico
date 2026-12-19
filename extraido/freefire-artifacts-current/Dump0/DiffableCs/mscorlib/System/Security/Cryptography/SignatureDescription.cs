// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class SignatureDescription // TypeDefIndex: 40533
{

	// Fields
	private string _strKey; // 0x10
	private string _strDigest; // 0x18
	private string _strFormatter; // 0x20
	private string _strDeformatter; // 0x28

	// Properties
	public string KeyAlgorithm { set; }
	public string DigestAlgorithm { set; }
	public string FormatterAlgorithm { set; }
	public string DeformatterAlgorithm { set; }

	// Methods

	// RVA: 0x89E8960 Offset: 0x89E8960 VA: 0x89E8960
	public void .ctor() { }

	// RVA: 0x89E8968 Offset: 0x89E8968 VA: 0x89E8968
	public void set_KeyAlgorithm(string value) { }

	// RVA: 0x89E8970 Offset: 0x89E8970 VA: 0x89E8970
	public void set_DigestAlgorithm(string value) { }

	// RVA: 0x89E8978 Offset: 0x89E8978 VA: 0x89E8978
	public void set_FormatterAlgorithm(string value) { }

	// RVA: 0x89E8980 Offset: 0x89E8980 VA: 0x89E8980
	public void set_DeformatterAlgorithm(string value) { }
}
