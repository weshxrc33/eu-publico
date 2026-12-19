// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class TreasureHuntNormalTreasureStateChangeContext : IEventContext // TypeDefIndex: 12379
{

	// Fields
	public readonly Vector3 Pos; // 0x10
	public readonly uint TreasureId; // 0x1C
	public readonly ETreasureHuntMapIconState State; // 0x20
	public readonly bool IsMapVisible; // 0x24

	// Methods

	// RVA: 0x54061F8 Offset: 0x54061F8 VA: 0x54061F8
	public void .ctor() { }

	// RVA: 0x5406224 Offset: 0x5406224 VA: 0x5406224
	public void .ctor(Vector3 pos) { }

	// RVA: 0x5406274 Offset: 0x5406274 VA: 0x5406274
	public void .ctor(Vector3 pos, uint treasureId) { }

	// RVA: 0x54062C8 Offset: 0x54062C8 VA: 0x54062C8
	public void .ctor(Vector3 pos, uint treasureId, ETreasureHuntMapIconState state) { }

	// RVA: 0x5406328 Offset: 0x5406328 VA: 0x5406328
	public void .ctor(Vector3 pos, uint treasureId, ETreasureHuntMapIconState state, bool isMapVisible) { }
}
