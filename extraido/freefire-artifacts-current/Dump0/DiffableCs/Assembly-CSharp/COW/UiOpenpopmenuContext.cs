// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpenpopmenuContext : IEventContext // TypeDefIndex: 12177
{

	// Fields
	public readonly List<CommonPopMenuData> MenuDataList; // 0x10
	public readonly ulong UserId; // 0x18
	public readonly bool HasUserId; // 0x20
	public readonly Vector3 Pos; // 0x24
	public readonly bool HasPos; // 0x30
	public readonly bool IsRightPopup; // 0x31
	public readonly bool HasIsRightPopup; // 0x32
	public readonly int Depth; // 0x34
	public readonly bool HasDepth; // 0x38

	// Methods

	// RVA: 0x53495AC Offset: 0x53495AC VA: 0x53495AC
	public void .ctor(List<CommonPopMenuData> menuDataList) { }

	// RVA: 0x53495FC Offset: 0x53495FC VA: 0x53495FC
	public void .ctor(List<CommonPopMenuData> menuDataList, ulong userId, Vector3 pos) { }

	// RVA: 0x5349680 Offset: 0x5349680 VA: 0x5349680
	public void .ctor(List<CommonPopMenuData> menuDataList, ulong userId, bool isRightPopup, int depth) { }
}
