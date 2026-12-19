// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Utilities/Hash128.h")]
[NativeHeader("Runtime/Export/Hashing/Hash128.bindings.h")]
[Serializable]
public struct Hash128 : IComparable, IComparable<Hash128>, IEquatable<Hash128> // TypeDefIndex: 42353
{

	// Fields
	internal ulong u64_0; // 0x0
	internal ulong u64_1; // 0x8

	// Methods

	// RVA: 0x8D84E70 Offset: 0x8D84E70 VA: 0x8D84E70
	public void .ctor(ulong u64_0, ulong u64_1) { }

	// RVA: 0x8D84E80 Offset: 0x8D84E80 VA: 0x8D84E80 Slot: 5
	public int CompareTo(Hash128 rhs) { }

	// RVA: 0x8D84F58 Offset: 0x8D84F58 VA: 0x8D84F58 Slot: 3
	public override string ToString() { }

	[FreeFunction("Hash128ToString", IsThreadSafe = true)]
	// RVA: 0x8D84FC0 Offset: 0x8D84FC0 VA: 0x8D84FC0
	private static string Hash128ToStringImpl(Hash128 hash) { }

	// RVA: 0x8D850DC Offset: 0x8D850DC VA: 0x8D850DC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8D85244 Offset: 0x8D85244 VA: 0x8D85244 Slot: 6
	public bool Equals(Hash128 obj) { }

	// RVA: 0x8D8526C Offset: 0x8D8526C VA: 0x8D8526C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D852E0 Offset: 0x8D852E0 VA: 0x8D852E0 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x8D85188 Offset: 0x8D85188 VA: 0x8D85188
	public static bool op_Equality(Hash128 hash1, Hash128 hash2) { }

	// RVA: 0x8D84ECC Offset: 0x8D84ECC VA: 0x8D84ECC
	public static bool op_LessThan(Hash128 x, Hash128 y) { }

	// RVA: 0x8D84EE4 Offset: 0x8D84EE4 VA: 0x8D84EE4
	public static bool op_GreaterThan(Hash128 x, Hash128 y) { }

	// RVA: 0x8D8508C Offset: 0x8D8508C VA: 0x8D8508C
	private static string Hash128ToStringImpl_Injected(ref Hash128 hash) { }
}
