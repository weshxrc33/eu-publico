// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComDefaultInterface]
[ClassInterface(_val = , _val = , )]
[Serializable]
public sealed class AssemblyName : ICloneable, ISerializable, IDeserializationCallback, _AssemblyName // TypeDefIndex: 41073
{

	// Fields
	private string name; // 0x10
	private string codebase; // 0x18
	private int major; // 0x20
	private int minor; // 0x24
	private int build; // 0x28
	private int revision; // 0x2C
	private CultureInfo cultureinfo; // 0x30
	private AssemblyNameFlags flags; // 0x38
	private AssemblyHashAlgorithm hashalg; // 0x3C
	private StrongNameKeyPair keypair; // 0x40
	private byte[] publicKey; // 0x48
	private byte[] keyToken; // 0x50
	private AssemblyVersionCompatibility versioncompat; // 0x58
	private Version version; // 0x60
	private ProcessorArchitecture processor_architecture; // 0x68
	private AssemblyContentType contentType; // 0x6C

	// Properties
	public ProcessorArchitecture ProcessorArchitecture { get; set; }
	public string Name { get; set; }
	public string CodeBase { get; set; }
	public string EscapedCodeBase { get; }
	public CultureInfo CultureInfo { get; set; }
	public AssemblyNameFlags Flags { get; set; }
	public string FullName { get; }
	public AssemblyHashAlgorithm HashAlgorithm { get; set; }
	public StrongNameKeyPair KeyPair { get; set; }
	public Version Version { get; set; }
	public AssemblyVersionCompatibility VersionCompatibility { get; set; }
	private bool IsPublicKeyValid { get; }
	public string CultureName { get; set; }
	[ComVisible(false)]
	public AssemblyContentType ContentType { get; set; }

	// Methods

	// RVA: 0x8A7C18C Offset: 0x8A7C18C VA: 0x8A7C18C
	public void .ctor() { }

	// RVA: 0x8A7DFC0 Offset: 0x8A7DFC0 VA: 0x8A7DFC0
	private static bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined) { }

	// RVA: 0x8A7DFC4 Offset: 0x8A7DFC4 VA: 0x8A7DFC4
	public void .ctor(string assemblyName) { }

	// RVA: 0x8A7E2D8 Offset: 0x8A7E2D8 VA: 0x8A7E2D8
	public ProcessorArchitecture get_ProcessorArchitecture() { }

	// RVA: 0x8A7E2E0 Offset: 0x8A7E2E0 VA: 0x8A7E2E0
	public void set_ProcessorArchitecture(ProcessorArchitecture value) { }

	// RVA: 0x8A7E2E8 Offset: 0x8A7E2E8 VA: 0x8A7E2E8
	internal void .ctor(SerializationInfo si, StreamingContext sc) { }

	// RVA: 0x8A7E89C Offset: 0x8A7E89C VA: 0x8A7E89C
	public string get_Name() { }

	// RVA: 0x8A7E8A4 Offset: 0x8A7E8A4 VA: 0x8A7E8A4
	public void set_Name(string value) { }

	// RVA: 0x8A7E8AC Offset: 0x8A7E8AC VA: 0x8A7E8AC
	public string get_CodeBase() { }

	// RVA: 0x8A7E8B4 Offset: 0x8A7E8B4 VA: 0x8A7E8B4
	public void set_CodeBase(string value) { }

	// RVA: 0x8A7E8BC Offset: 0x8A7E8BC VA: 0x8A7E8BC
	public string get_EscapedCodeBase() { }

	// RVA: 0x8A7E93C Offset: 0x8A7E93C VA: 0x8A7E93C
	public CultureInfo get_CultureInfo() { }

	// RVA: 0x8A7E944 Offset: 0x8A7E944 VA: 0x8A7E944
	public void set_CultureInfo(CultureInfo value) { }

	// RVA: 0x8A7E94C Offset: 0x8A7E94C VA: 0x8A7E94C
	public AssemblyNameFlags get_Flags() { }

	// RVA: 0x8A7E954 Offset: 0x8A7E954 VA: 0x8A7E954
	public void set_Flags(AssemblyNameFlags value) { }

	// RVA: 0x8A7E95C Offset: 0x8A7E95C VA: 0x8A7E95C
	public string get_FullName() { }

	// RVA: 0x8A7EEA4 Offset: 0x8A7EEA4 VA: 0x8A7EEA4
	public AssemblyHashAlgorithm get_HashAlgorithm() { }

	// RVA: 0x8A7EEAC Offset: 0x8A7EEAC VA: 0x8A7EEAC
	public void set_HashAlgorithm(AssemblyHashAlgorithm value) { }

	// RVA: 0x8A7EEB4 Offset: 0x8A7EEB4 VA: 0x8A7EEB4
	public StrongNameKeyPair get_KeyPair() { }

	// RVA: 0x8A7EEBC Offset: 0x8A7EEBC VA: 0x8A7EEBC
	public void set_KeyPair(StrongNameKeyPair value) { }

	// RVA: 0x8A7EEC4 Offset: 0x8A7EEC4 VA: 0x8A7EEC4
	public Version get_Version() { }

	// RVA: 0x8A7C1D8 Offset: 0x8A7C1D8 VA: 0x8A7C1D8
	public void set_Version(Version value) { }

	// RVA: 0x8A7EECC Offset: 0x8A7EECC VA: 0x8A7EECC
	public AssemblyVersionCompatibility get_VersionCompatibility() { }

	// RVA: 0x8A7EED4 Offset: 0x8A7EED4 VA: 0x8A7EED4
	public void set_VersionCompatibility(AssemblyVersionCompatibility value) { }

	// RVA: 0x8A7EEDC Offset: 0x8A7EEDC VA: 0x8A7EEDC Slot: 3
	public override string ToString() { }

	// RVA: 0x8A7EF14 Offset: 0x8A7EF14 VA: 0x8A7EF14
	public byte[] GetPublicKey() { }

	// RVA: 0x8A7EF1C Offset: 0x8A7EF1C VA: 0x8A7EF1C
	public byte[] GetPublicKeyToken() { }

	// RVA: 0x8A7F0C0 Offset: 0x8A7F0C0 VA: 0x8A7F0C0
	private bool get_IsPublicKeyValid() { }

	// RVA: 0x8A7ED10 Offset: 0x8A7ED10 VA: 0x8A7ED10
	private byte[] InternalGetPublicKeyToken() { }

	// RVA: 0x8A7F1E0 Offset: 0x8A7F1E0 VA: 0x8A7F1E0
	private static void get_public_token(byte* token, byte* pubkey, int len) { }

	// RVA: 0x8A7F14C Offset: 0x8A7F14C VA: 0x8A7F14C
	private byte[] ComputePublicKeyToken() { }

	// RVA: 0x8A7F1E4 Offset: 0x8A7F1E4 VA: 0x8A7F1E4
	public static bool ReferenceMatchesDefinition(AssemblyName reference, AssemblyName definition) { }

	// RVA: 0x8A7C1B8 Offset: 0x8A7C1B8 VA: 0x8A7C1B8
	public void SetPublicKey(byte[] publicKey) { }

	// RVA: 0x8A7F27C Offset: 0x8A7F27C VA: 0x8A7F27C
	public void SetPublicKeyToken(byte[] publicKeyToken) { }

	// RVA: 0x8A7F284 Offset: 0x8A7F284 VA: 0x8A7F284 Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A7F5C0 Offset: 0x8A7F5C0 VA: 0x8A7F5C0 Slot: 4
	public object Clone() { }

	// RVA: 0x8A7F6BC Offset: 0x8A7F6BC VA: 0x8A7F6BC Slot: 6
	public void OnDeserialization(object sender) { }

	// RVA: 0x8A77434 Offset: 0x8A77434 VA: 0x8A77434
	public static AssemblyName GetAssemblyName(string assemblyFile) { }

	// RVA: 0x8A7F718 Offset: 0x8A7F718 VA: 0x8A7F718
	public string get_CultureName() { }

	// RVA: 0x8A7F75C Offset: 0x8A7F75C VA: 0x8A7F75C
	public void set_CultureName(string value) { }

	// RVA: 0x8A7F7DC Offset: 0x8A7F7DC VA: 0x8A7F7DC
	public AssemblyContentType get_ContentType() { }

	// RVA: 0x8A7F7E4 Offset: 0x8A7F7E4 VA: 0x8A7F7E4
	public void set_ContentType(AssemblyContentType value) { }

	// RVA: 0x8A7F7EC Offset: 0x8A7F7EC VA: 0x8A7F7EC
	private static MonoAssemblyName* GetNativeName(IntPtr assembly_ptr) { }

	// RVA: 0x8A7D130 Offset: 0x8A7D130 VA: 0x8A7D130
	internal void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef) { }

	// RVA: 0x8A7F7F0 Offset: 0x8A7F7F0 VA: 0x8A7F7F0
	internal static AssemblyName Create(Assembly assembly, bool fillCodebase) { }

	// RVA: 0x8A7F8D0 Offset: 0x8A7F8D0 VA: 0x8A7F8D0 Slot: 7
	private void System.Runtime.InteropServices._AssemblyName.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A7F90C Offset: 0x8A7F90C VA: 0x8A7F90C Slot: 8
	private void System.Runtime.InteropServices._AssemblyName.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A7F948 Offset: 0x8A7F948 VA: 0x8A7F948 Slot: 9
	private void System.Runtime.InteropServices._AssemblyName.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A7F984 Offset: 0x8A7F984 VA: 0x8A7F984 Slot: 10
	private void System.Runtime.InteropServices._AssemblyName.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
