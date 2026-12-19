// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiMapModeSelectedContext : IEventContext // TypeDefIndex: 12781
{

	// Fields
	public readonly MapModeData MapData; // 0x10
	public readonly Nullable<uint> GroupMode; // 0x18
	public readonly bool HasGroupMode; // 0x20
	public readonly bool IsNewbie; // 0x21
	public readonly bool HasIsNewbie; // 0x22
	public readonly bool NeedAutoExpandGroup; // 0x23
	public readonly bool HasNeedAutoExpandGroup; // 0x24

	// Methods

	// RVA: 0x54FE540 Offset: 0x54FE540 VA: 0x54FE540
	public void .ctor(MapModeData mapData) { }

	// RVA: 0x54FE580 Offset: 0x54FE580 VA: 0x54FE580
	public void .ctor(MapModeData mapData, Nullable<uint> groupMode, bool isNewbie) { }

	// RVA: 0x54FE5E0 Offset: 0x54FE5E0 VA: 0x54FE5E0
	public void .ctor(MapModeData mapData, Nullable<uint> groupMode, bool isNewbie, bool needAutoExpandGroup) { }
}
