// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class VerInfoIntegrity // TypeDefIndex: 39149
{

	// Fields
	private static string s_CdnUrl; // 0x0
	private static string s_AbHotUpdateCdnUrl; // 0x8
	private static string s_GameVar; // 0x10
	private static string s_VercfgSign; // 0x18

	// Methods

	// RVA: 0x72006E0 Offset: 0x72006E0 VA: 0x72006E0
	public static void Record(string cdnUrl, string abHotUpdateCdnUrl, string gamevar, string vercfgSign) { }

	// RVA: 0x7200814 Offset: 0x7200814 VA: 0x7200814
	public static void Clear() { }

	// RVA: 0x72008C4 Offset: 0x72008C4 VA: 0x72008C4
	public static string BuildRaw() { }

	// RVA: 0x7200CE0 Offset: 0x7200CE0 VA: 0x7200CE0
	public static string GetSign() { }

	// RVA: 0x7200D5C Offset: 0x7200D5C VA: 0x7200D5C
	public static void FillLoginReq(out string vercfgRaw, out string vercfgSign) { }

	// RVA: 0x7200A20 Offset: 0x7200A20 VA: 0x7200A20
	private static string Md5Hex(string input) { }

	// RVA: 0x7200E04 Offset: 0x7200E04 VA: 0x7200E04
	private static void .cctor() { }
}
