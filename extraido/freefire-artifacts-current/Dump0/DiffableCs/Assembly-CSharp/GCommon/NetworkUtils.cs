// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class NetworkUtils // TypeDefIndex: 39102
{

	// Fields
	public static bool UseResolveDNS; // 0x0
	public static string VerAddrHost; // 0x8

	// Methods

	// RVA: 0x71E5C28 Offset: 0x71E5C28 VA: 0x71E5C28
	public static bool ParseUrlAddrAndPort(string url, out string outAddr, out int outPort) { }

	// RVA: 0x71E5D0C Offset: 0x71E5D0C VA: 0x71E5D0C
	public static byte[] HexStringToByte(string hexString) { }

	// RVA: 0x71E5F74 Offset: 0x71E5F74 VA: 0x71E5F74
	public static int[] ParseUDPHeadSecret(string udpHeadSecret) { }

	// RVA: 0x71E6318 Offset: 0x71E6318 VA: 0x71E6318
	public static IPAddress GetAddrByHostName(string serverAddr, PlatformUtility.NetworkInterface network = -1) { }

	// RVA: 0x71E6A40 Offset: 0x71E6A40 VA: 0x71E6A40
	public static bool IsValidUrl(string url) { }

	// RVA: 0x71E6B28 Offset: 0x71E6B28 VA: 0x71E6B28
	public static bool IsIPv6Only(out byte[] prefix, PlatformUtility.NetworkInterface network = -1) { }

	// RVA: 0x71E6DB4 Offset: 0x71E6DB4 VA: 0x71E6DB4
	public static IPAddress IPv4ToIPv6ForNAT64(IPAddress ipv4, byte[] prefix) { }

	// RVA: 0x71E6E90 Offset: 0x71E6E90 VA: 0x71E6E90
	public static PlatformUtility.NetworkInterface ENetworkType2NetworkInterface(ENetworkType networkType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39101
{

	// Fields
	public static readonly NetworkUtils.<>c <>9; // 0x0
	public static Converter<int, string> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x71E6EA4 Offset: 0x71E6EA4 VA: 0x71E6EA4
	private static void .cctor() { }

	// RVA: 0x71E6F08 Offset: 0x71E6F08 VA: 0x71E6F08
	public void .ctor() { }

	// RVA: 0x71E6F10 Offset: 0x71E6F10 VA: 0x71E6F10
	internal string <ParseUDPHeadSecret>b__4_0(int v) { }
}
