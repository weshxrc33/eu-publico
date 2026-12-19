// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoPopup // TypeDefIndex: 14518
{

	// Fields
	private AutoPopup.State m_State; // 0x10
	private List<AutoPopup.ScheduleTask> m_ScheduleTasks; // 0x18
	private static readonly HashSet<Type> m_BlockWhiteList; // 0x0

	// Methods

	// RVA: 0x1645DC0 Offset: 0x1645DC0 VA: 0x1645DC0
	public static bool IsAutoPopupDisabled() { }

	// RVA: 0x1645E00 Offset: 0x1645E00 VA: 0x1645E00
	public List<AutoPopup.ScheduleTask> ScheduleTasks() { }

	// RVA: 0x1645E58 Offset: 0x1645E58 VA: 0x1645E58
	public void StartTask() { }

	// RVA: 0x1645EB4 Offset: 0x1645EB4 VA: 0x1645EB4
	public void StopTask() { }

	// RVA: 0x1645F10 Offset: 0x1645F10 VA: 0x1645F10
	public AutoPopup.State NowState() { }

	// RVA: 0x1645F68 Offset: 0x1645F68 VA: 0x1645F68
	public void AddTask(AutoPopupTask task) { }

	// RVA: 0x16461A8 Offset: 0x16461A8 VA: 0x16461A8
	public void Update() { }

	// RVA: 0x1646520 Offset: 0x1646520 VA: 0x1646520
	public void RemoveTask(AutoPopup.ScheduleTask scheduleTask) { }

	// RVA: 0x16465C0 Offset: 0x16465C0 VA: 0x16465C0
	public void Reset() { }

	// RVA: 0x1646664 Offset: 0x1646664 VA: 0x1646664
	public void BlockAllTaskExceptWhiteList(bool preserveFirst = true) { }

	// RVA: 0x1646A78 Offset: 0x1646A78 VA: 0x1646A78
	public bool CheckHasTask(AutoPopupTask task) { }

	// RVA: 0x1646D38 Offset: 0x1646D38 VA: 0x1646D38
	public void Clear() { }

	// RVA: 0x1646DE0 Offset: 0x1646DE0 VA: 0x1646DE0
	public void .ctor() { }

	// RVA: 0x1646E6C Offset: 0x1646E6C VA: 0x1646E6C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 14515
{

	// Fields
	public int value__; // 0x0
	public const AutoPopup.State None = 0;
	public const AutoPopup.State Start = 1;
	public const AutoPopup.State End = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskState // TypeDefIndex: 14516
{

	// Fields
	public int value__; // 0x0
	public const AutoPopup.TaskState None = 0;
	public const AutoPopup.TaskState WatingData = 1;
	public const AutoPopup.TaskState Do = 2;
	public const AutoPopup.TaskState WaitingDone = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ScheduleTask // TypeDefIndex: 14517
{

	// Fields
	public AutoPopup.TaskState state; // 0x10
	public List<int> waitHttpMessages; // 0x18
	public HttpRequest currentWaitHttpRequest; // 0x20
	public AutoPopupTask task; // 0x28

	// Methods

	// RVA: 0x164611C Offset: 0x164611C VA: 0x164611C
	public void .ctor() { }
}
