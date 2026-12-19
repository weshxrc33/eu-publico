// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeType("Runtime/Graphics/RefreshRate.h")]
public struct RefreshRate : IEquatable<RefreshRate>, IComparable<RefreshRate> // TypeDefIndex: 42264
{

	// Fields
	public uint numerator; // 0x0
	public uint denominator; // 0x4

	// Properties
	public double value { get; }

	// Methods

	// RVA: 0x8D510B0 Offset: 0x8D510B0 VA: 0x8D510B0
	public double get_value() { }

	// RVA: 0x8D510D8 Offset: 0x8D510D8 VA: 0x8D510D8 Slot: 4
	public bool Equals(RefreshRate other) { }

	// RVA: 0x8D51158 Offset: 0x8D51158 VA: 0x8D51158 Slot: 5
	public int CompareTo(RefreshRate other) { }

	// RVA: 0x8D51210 Offset: 0x8D51210 VA: 0x8D51210 Slot: 3
	public override string ToString() { }
}
