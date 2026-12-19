// Dll : System.dll
// Namespace: Internal.Cryptography
internal static class OidLookup // TypeDefIndex: 43154
{

	// Fields
	private static readonly ConcurrentDictionary<string, string> s_lateBoundOidToFriendlyName; // 0x0
	private static readonly ConcurrentDictionary<string, string> s_lateBoundFriendlyNameToOid; // 0x8
	private static readonly Dictionary<string, string> s_friendlyNameToOid; // 0x10
	private static readonly Dictionary<string, string> s_oidToFriendlyName; // 0x18
	private static readonly Dictionary<string, string> s_compatOids; // 0x20

	// Methods

	// RVA: 0x8C806C8 Offset: 0x8C806C8 VA: 0x8C806C8
	public static string ToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

	// RVA: 0x8C808B4 Offset: 0x8C808B4 VA: 0x8C808B4
	private static bool ShouldUseCache(OidGroup oidGroup) { }

	// RVA: 0x8C808BC Offset: 0x8C808BC VA: 0x8C808BC
	private static string NativeFriendlyNameToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

	// RVA: 0x8C80BE4 Offset: 0x8C80BE4 VA: 0x8C80BE4
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43153
{

	// Fields
	public static readonly OidLookup.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8C828E8 Offset: 0x8C828E8 VA: 0x8C828E8
	private static void .cctor() { }

	// RVA: 0x8C8294C Offset: 0x8C8294C VA: 0x8C8294C
	public void .ctor() { }

	// RVA: 0x8C82954 Offset: 0x8C82954 VA: 0x8C82954
	internal string <.cctor>b__10_0(KeyValuePair<string, string> kvp) { }

	// RVA: 0x8C82994 Offset: 0x8C82994 VA: 0x8C82994
	internal string <.cctor>b__10_1(KeyValuePair<string, string> kvp) { }
}
