// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[IsReadOnly]
public struct HashAlgorithmName : IEquatable<HashAlgorithmName> // TypeDefIndex: 40475
{

	// Fields
	private readonly string _name; // 0x0

	// Properties
	public static HashAlgorithmName SHA1 { get; }
	public static HashAlgorithmName SHA256 { get; }
	public static HashAlgorithmName SHA384 { get; }
	public static HashAlgorithmName SHA512 { get; }
	public string Name { get; }

	// Methods

	// RVA: 0x89CEC3C Offset: 0x89CEC3C VA: 0x89CEC3C
	public static HashAlgorithmName get_SHA1() { }

	// RVA: 0x89CF634 Offset: 0x89CF634 VA: 0x89CF634
	public static HashAlgorithmName get_SHA256() { }

	// RVA: 0x89CF778 Offset: 0x89CF778 VA: 0x89CF778
	public static HashAlgorithmName get_SHA384() { }

	// RVA: 0x89CF8DC Offset: 0x89CF8DC VA: 0x89CF8DC
	public static HashAlgorithmName get_SHA512() { }

	// RVA: 0x89D5BF0 Offset: 0x89D5BF0 VA: 0x89D5BF0
	public void .ctor(string name) { }

	// RVA: 0x89D5C00 Offset: 0x89D5C00 VA: 0x89D5C00
	public string get_Name() { }

	// RVA: 0x89D5C10 Offset: 0x89D5C10 VA: 0x89D5C10 Slot: 3
	public override string ToString() { }

	// RVA: 0x89D5CE8 Offset: 0x89D5CE8 VA: 0x89D5CE8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x89D5D88 Offset: 0x89D5D88 VA: 0x89D5D88 Slot: 4
	public bool Equals(HashAlgorithmName other) { }

	// RVA: 0x89D5E40 Offset: 0x89D5E40 VA: 0x89D5E40 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89CF624 Offset: 0x89CF624 VA: 0x89CF624
	public static bool op_Equality(HashAlgorithmName left, HashAlgorithmName right) { }
}
