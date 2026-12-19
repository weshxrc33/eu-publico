// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public class CryptoConfig // TypeDefIndex: 40544
{

	// Fields
	private static readonly object lockObject; // 0x0
	private static Dictionary<string, Type> algorithms; // 0x8

	// Properties
	[MonoLimitation("nothing is FIPS certified so it never make sense to restrict to this (empty) subset")]
	public static bool AllowOnlyFipsAlgorithms { get; }

	// Methods

	// RVA: 0x89EAC54 Offset: 0x89EAC54 VA: 0x89EAC54
	public static object CreateFromName(string name) { }

	// RVA: 0x89EACDC Offset: 0x89EACDC VA: 0x89EACDC
	public static object CreateFromName(string name, object[] args) { }

	// RVA: 0x89ED084 Offset: 0x89ED084 VA: 0x89ED084
	public static string MapNameToOID(string name) { }

	// RVA: 0x89EDA48 Offset: 0x89EDA48 VA: 0x89EDA48
	public static byte[] EncodeOID(string str) { }

	// RVA: 0x89EDE84 Offset: 0x89EDE84 VA: 0x89EDE84
	private static byte[] EncodeLongNumber(long x) { }

	// RVA: 0x89DEEF8 Offset: 0x89DEEF8 VA: 0x89DEEF8
	public static bool get_AllowOnlyFipsAlgorithms() { }

	// RVA: 0x89EE044 Offset: 0x89EE044 VA: 0x89EE044
	private static void .cctor() { }
}
