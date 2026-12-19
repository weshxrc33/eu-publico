// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpenBriefBoxContext : IEventContext // TypeDefIndex: 12560
{

	// Fields
	public readonly List<CommonPopMenuData> List; // 0x10
	public readonly BaseProfileInfo Info; // 0x18
	public readonly Vector3 CheckWindowLeftOrRightPos; // 0x20
	public readonly string Region; // 0x30
	public readonly Vector3 WindowPos; // 0x38
	public readonly bool ShowSwitchButton; // 0x44
	public readonly Action OnCloseAction; // 0x48
	public readonly EventLogger.BriefBoxClickData ClickData; // 0x50

	// Methods

	// RVA: 0x540DD98 Offset: 0x540DD98 VA: 0x540DD98
	public void .ctor(List<CommonPopMenuData> list, BaseProfileInfo info, Vector3 checkWindowLeftOrRightPos, string region, Vector3 windowPos, bool showSwitchButton, Action onCloseAction, EventLogger.BriefBoxClickData clickData) { }
}
