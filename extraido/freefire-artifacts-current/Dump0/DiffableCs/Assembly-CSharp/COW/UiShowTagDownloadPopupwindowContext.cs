// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiShowTagDownloadPopupwindowContext : IEventContext // TypeDefIndex: 12311
{

	// Fields
	public readonly List<uint> TagList; // 0x10
	public readonly ResDownloadType ResType; // 0x18
	public readonly bool HasResType; // 0x1C
	public readonly EventLogger.ClickType ClickType; // 0x20
	public readonly string ClickString; // 0x28
	public readonly bool HasClickString; // 0x30
	public readonly Vector3 FlyInPos; // 0x34
	public readonly bool HasFlyInPos; // 0x40

	// Methods

	// RVA: 0x534F800 Offset: 0x534F800 VA: 0x534F800
	public void .ctor(List<uint> tagList) { }

	// RVA: 0x534F860 Offset: 0x534F860 VA: 0x534F860
	public void .ctor(List<uint> tagList, ResDownloadType resType) { }

	// RVA: 0x534F8D0 Offset: 0x534F8D0 VA: 0x534F8D0
	public void .ctor(List<uint> tagList, ResDownloadType resType, EventLogger.ClickType clickType, string clickString) { }

	// RVA: 0x534F950 Offset: 0x534F950 VA: 0x534F950
	public void .ctor(List<uint> tagList, ResDownloadType resType, EventLogger.ClickType clickType, string clickString, Vector3 flyInPos) { }
}
