// Dll : Assembly-CSharp.dll
// Namespace: COW
public struct GameModeBanKey : IEquatable<GameModeBanKey> // TypeDefIndex: 25743
{

	// Fields
	public uint SubType; // 0x0
	public uint MatchMode; // 0x4

	// Methods

	// RVA: 0x47B1688 Offset: 0x47B1688 VA: 0x47B1688
	public void .ctor(uint subType, uint matchMode) { }

	[IDTag(0)]
	// RVA: 0x47B1698 Offset: 0x47B1698 VA: 0x47B1698 Slot: 4
	public bool Equals(GameModeBanKey other) { }

	[IDTag(1)]
	// RVA: 0x47B17B8 Offset: 0x47B17B8 VA: 0x47B17B8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x47B1900 Offset: 0x47B1900 VA: 0x47B1900 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x47B19D8 Offset: 0x47B19D8 VA: 0x47B19D8
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x47B1AC8 Offset: 0x47B1AC8 VA: 0x47B1AC8
	public int <>iFixBaseProxy_GetHashCode() { }
}
