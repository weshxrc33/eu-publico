// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskPicturePuzzle : BaseTask // TypeDefIndex: 32035
{

	// Fields
	public int SelectFragmentCount; // 0x84
	public List<TaskItemPicPuzzle> PicPuzzleList; // 0x88
	public List<Transform> FragmentShowRoot; // 0x90
	private List<TaskDragDropContainer> dragDropContainers; // 0x98
	private bool m_IsComplete; // 0xA0

	// Methods

	// RVA: 0x54BCE04 Offset: 0x54BCE04 VA: 0x54BCE04 Slot: 4
	public override void OnStart() { }

	// RVA: 0x54BD17C Offset: 0x54BD17C VA: 0x54BD17C
	private void CheckComplete() { }

	// RVA: 0x54BD31C Offset: 0x54BD31C VA: 0x54BD31C
	private void Update() { }

	// RVA: 0x54BD390 Offset: 0x54BD390 VA: 0x54BD390
	public void .ctor() { }

	// RVA: 0x54BD51C Offset: 0x54BD51C VA: 0x54BD51C
	public void <>iFixBaseProxy_OnStart() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32034
{

	// Fields
	public static readonly TaskPicturePuzzle.<>c <>9; // 0x0
	public static Func<TaskDragDropContainer, bool> <>9__6_0; // 0x8

	// Methods

	// RVA: 0x54BD520 Offset: 0x54BD520 VA: 0x54BD520
	private static void .cctor() { }

	// RVA: 0x54BD584 Offset: 0x54BD584 VA: 0x54BD584
	public void .ctor() { }

	// RVA: 0x54BD58C Offset: 0x54BD58C VA: 0x54BD58C
	internal bool <CheckComplete>b__6_0(TaskDragDropContainer container) { }
}
