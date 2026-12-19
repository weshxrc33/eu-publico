// Dll : System.dll
// Namespace: System.Net
public static class Dns // TypeDefIndex: 43338
{

	// Methods

	// RVA: 0x8CC1BF4 Offset: 0x8CC1BF4 VA: 0x8CC1BF4
	private static bool GetHostByName_icall(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	// RVA: 0x8CC1BF8 Offset: 0x8CC1BF8 VA: 0x8CC1BF8
	private static bool GetHostByAddr_icall(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	// RVA: 0x8CC1BFC Offset: 0x8CC1BFC VA: 0x8CC1BFC
	private static bool GetHostName_icall(out string h_name) { }

	// RVA: 0x8CC1C00 Offset: 0x8CC1C00 VA: 0x8CC1C00
	private static void Error_11001(string hostName) { }

	// RVA: 0x8CC1C68 Offset: 0x8CC1C68 VA: 0x8CC1C68
	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist) { }

	// RVA: 0x8CC2148 Offset: 0x8CC2148 VA: 0x8CC2148
	private static IPHostEntry GetHostByAddressFromString(string address, bool parse) { }

	// RVA: 0x8CC2408 Offset: 0x8CC2408 VA: 0x8CC2408
	public static IPHostEntry GetHostEntry(string hostNameOrAddress) { }

	// RVA: 0x8CC25E8 Offset: 0x8CC25E8 VA: 0x8CC25E8
	public static IPHostEntry GetHostEntry(IPAddress address) { }

	// RVA: 0x8CC27A8 Offset: 0x8CC27A8 VA: 0x8CC27A8
	public static IPAddress[] GetHostAddresses(string hostNameOrAddress) { }

	[Obsolete("Use GetHostEntry instead")]
	// RVA: 0x8CC2670 Offset: 0x8CC2670 VA: 0x8CC2670
	public static IPHostEntry GetHostByName(string hostName) { }

	// RVA: 0x8CC2A04 Offset: 0x8CC2A04 VA: 0x8CC2A04
	public static string GetHostName() { }
}
