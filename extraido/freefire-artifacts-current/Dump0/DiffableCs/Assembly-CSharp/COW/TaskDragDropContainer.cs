// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskDragDropContainer : UIDragDropContainer // TypeDefIndex: 32028
{

	// Fields
	public Transform[] targetPosition; // 0x28
	public bool attached; // 0x30
	public int tag; // 0x34
	public int value; // 0x38
	private int m_TarIdx; // 0x3C

	// Methods

	// RVA: 0x54B9A84 Offset: 0x54B9A84 VA: 0x54B9A84
	private void Awake() { }

	// RVA: 0x54B9AE4 Offset: 0x54B9AE4 VA: 0x54B9AE4 Slot: 5
	public virtual void OnAddItem(TaskDragDropItem item) { }

	// RVA: 0x54B9C44 Offset: 0x54B9C44 VA: 0x54B9C44 Slot: 6
	public virtual void OnRemoveItem(TaskDragDropItem item) { }

	// RVA: 0x54B9CBC Offset: 0x54B9CBC VA: 0x54B9CBC Slot: 7
	public virtual bool Check() { }

	// RVA: 0x54B9D24 Offset: 0x54B9D24 VA: 0x54B9D24
	public void .ctor() { }
}
