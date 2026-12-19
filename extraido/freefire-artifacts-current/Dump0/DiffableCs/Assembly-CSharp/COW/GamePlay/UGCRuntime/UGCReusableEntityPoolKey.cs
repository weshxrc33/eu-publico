// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public struct UGCReusableEntityPoolKey : IEquatable<UGCReusableEntityPoolKey> // TypeDefIndex: 38544
{

	// Fields
	public readonly EUGCReusableEntityResourceKind ResourceKind; // 0x0
	public readonly string ResourceID; // 0x8

	// Methods

	// RVA: 0x7074740 Offset: 0x7074740 VA: 0x7074740
	public void .ctor(EUGCReusableEntityResourceKind resourceKind, string resourceID) { }

	[IDTag(0)]
	// RVA: 0x7074760 Offset: 0x7074760 VA: 0x7074760 Slot: 4
	public bool Equals(UGCReusableEntityPoolKey other) { }

	[IDTag(1)]
	// RVA: 0x70748B0 Offset: 0x70748B0 VA: 0x70748B0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x70749FC Offset: 0x70749FC VA: 0x70749FC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x7074B48 Offset: 0x7074B48 VA: 0x7074B48
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x7074C38 Offset: 0x7074C38 VA: 0x7074C38
	public int <>iFixBaseProxy_GetHashCode() { }
}
