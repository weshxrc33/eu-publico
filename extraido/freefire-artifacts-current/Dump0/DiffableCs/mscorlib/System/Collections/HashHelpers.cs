// Dll : mscorlib.dll
// Namespace: System.Collections
internal static class HashHelpers // TypeDefIndex: 41306
{

	// Fields
	public static readonly int[] primes; // 0x0
	private static ConditionalWeakTable<object, SerializationInfo> s_serializationInfoTable; // 0x8

	// Properties
	internal static ConditionalWeakTable<object, SerializationInfo> SerializationInfoTable { get; }

	// Methods

	// RVA: 0x8B2B96C Offset: 0x8B2B96C VA: 0x8B2B96C
	public static bool IsPrime(int candidate) { }

	// RVA: 0x8B2BA30 Offset: 0x8B2BA30 VA: 0x8B2BA30
	public static int GetPrime(int min) { }

	// RVA: 0x8B2BC50 Offset: 0x8B2BC50 VA: 0x8B2BC50
	public static int ExpandPrime(int oldSize) { }

	// RVA: 0x8B2BCE8 Offset: 0x8B2BCE8 VA: 0x8B2BCE8
	internal static ConditionalWeakTable<object, SerializationInfo> get_SerializationInfoTable() { }

	// RVA: 0x8B2BDF8 Offset: 0x8B2BDF8 VA: 0x8B2BDF8
	private static void .cctor() { }
}
