// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal class KeyPairPersistence // TypeDefIndex: 39886
{

	// Fields
	private static bool _userPathExists; // 0x0
	private static string _userPath; // 0x8
	private static bool _machinePathExists; // 0x10
	private static string _machinePath; // 0x18
	private CspParameters _params; // 0x10
	private string _keyvalue; // 0x18
	private string _filename; // 0x20
	private string _container; // 0x28
	private static object lockobj; // 0x20

	// Properties
	public string Filename { get; }
	public string KeyValue { get; set; }
	private static string UserPath { get; }
	private static string MachinePath { get; }
	private bool CanChange { get; }
	private bool UseDefaultKeyContainer { get; }
	private bool UseMachineKeyStore { get; }
	private string ContainerName { get; }

	// Methods

	// RVA: 0x8992348 Offset: 0x8992348 VA: 0x8992348
	public void .ctor(CspParameters parameters) { }

	// RVA: 0x8992350 Offset: 0x8992350 VA: 0x8992350
	public void .ctor(CspParameters parameters, string keyPair) { }

	// RVA: 0x8992494 Offset: 0x8992494 VA: 0x8992494
	public string get_Filename() { }

	// RVA: 0x899339C Offset: 0x899339C VA: 0x899339C
	public string get_KeyValue() { }

	// RVA: 0x89933A4 Offset: 0x89933A4 VA: 0x89933A4
	public void set_KeyValue(string value) { }

	// RVA: 0x89933C8 Offset: 0x89933C8 VA: 0x89933C8
	public void Save() { }

	// RVA: 0x89939E4 Offset: 0x89939E4 VA: 0x89939E4
	public void Remove() { }

	// RVA: 0x8992E00 Offset: 0x8992E00 VA: 0x8992E00
	private static string get_UserPath() { }

	// RVA: 0x8992864 Offset: 0x8992864 VA: 0x8992864
	private static string get_MachinePath() { }

	// RVA: 0x8993BE4 Offset: 0x8993BE4 VA: 0x8993BE4
	internal static bool _CanSecure(char* root) { }

	// RVA: 0x8993BE8 Offset: 0x8993BE8 VA: 0x8993BE8
	internal static bool _ProtectUser(char* path) { }

	// RVA: 0x8993BEC Offset: 0x8993BEC VA: 0x8993BEC
	internal static bool _ProtectMachine(char* path) { }

	// RVA: 0x8993BF0 Offset: 0x8993BF0 VA: 0x8993BF0
	internal static bool _IsUserProtected(char* path) { }

	// RVA: 0x8993BF4 Offset: 0x8993BF4 VA: 0x8993BF4
	internal static bool _IsMachineProtected(char* path) { }

	// RVA: 0x8993BF8 Offset: 0x8993BF8 VA: 0x8993BF8
	private static bool CanSecure(string path) { }

	// RVA: 0x8993918 Offset: 0x8993918 VA: 0x8993918
	private static bool ProtectUser(string path) { }

	// RVA: 0x899384C Offset: 0x899384C VA: 0x899384C
	private static bool ProtectMachine(string path) { }

	// RVA: 0x8993A4C Offset: 0x8993A4C VA: 0x8993A4C
	private static bool IsUserProtected(string path) { }

	// RVA: 0x8993B18 Offset: 0x8993B18 VA: 0x8993B18
	private static bool IsMachineProtected(string path) { }

	// RVA: 0x89933B8 Offset: 0x89933B8 VA: 0x89933B8
	private bool get_CanChange() { }

	// RVA: 0x8993CA8 Offset: 0x8993CA8 VA: 0x8993CA8
	private bool get_UseDefaultKeyContainer() { }

	// RVA: 0x8992844 Offset: 0x8992844 VA: 0x8992844
	private bool get_UseMachineKeyStore() { }

	// RVA: 0x8992690 Offset: 0x8992690 VA: 0x8992690
	private string get_ContainerName() { }

	// RVA: 0x89923F4 Offset: 0x89923F4 VA: 0x89923F4
	private CspParameters Copy(CspParameters p) { }

	// RVA: 0x8993624 Offset: 0x8993624 VA: 0x8993624
	private string ToXml() { }

	// RVA: 0x8993CC8 Offset: 0x8993CC8 VA: 0x8993CC8
	private static void .cctor() { }
}
