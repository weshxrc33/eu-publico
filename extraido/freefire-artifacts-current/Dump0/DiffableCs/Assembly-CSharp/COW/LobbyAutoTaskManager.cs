// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LobbyAutoTaskManager : SingletonModule<LobbyAutoTaskManager> // TypeDefIndex: 24904
{

	// Fields
	private AutoPopup m_LobbyAutoPopups; // 0x18

	// Methods

	// RVA: 0x454EDD8 Offset: 0x454EDD8 VA: 0x454EDD8
	public List<AutoPopup.ScheduleTask> ScheduleTasks() { }

	// RVA: 0x454EE40 Offset: 0x454EE40 VA: 0x454EE40 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x454EF3C Offset: 0x454EF3C VA: 0x454EF3C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x454EED4 Offset: 0x454EED4 VA: 0x454EED4
	public void Clear() { }

	// RVA: 0x454EF98 Offset: 0x454EF98 VA: 0x454EF98
	public void BlockAllTaskExceptWhiteList(bool preserveFirst = true) { }

	// RVA: 0x454F004 Offset: 0x454F004 VA: 0x454F004
	public void AddTask(AutoPopupTask task) { }

	// RVA: 0x454F070 Offset: 0x454F070 VA: 0x454F070
	public void StartTask() { }

	// RVA: 0x454F0D0 Offset: 0x454F0D0 VA: 0x454F0D0
	public void StopTask() { }

	// RVA: 0x454F138 Offset: 0x454F138 VA: 0x454F138
	public void Update() { }

	// RVA: 0x454F1C4 Offset: 0x454F1C4 VA: 0x454F1C4
	public bool CheckHasTask(AutoPopupTask task) { }

	// RVA: 0x454F230 Offset: 0x454F230 VA: 0x454F230
	public void .ctor() { }
}
