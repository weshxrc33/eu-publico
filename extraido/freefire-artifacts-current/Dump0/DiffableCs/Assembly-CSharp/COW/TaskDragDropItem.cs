// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskDragDropItem : UIDragDropItem // TypeDefIndex: 32029
{

	// Fields
	public int tag; // 0x138
	public int value; // 0x13C
	public string soundStartDrag; // 0x140
	public string soundReleaseDrag; // 0x148
	public bool IsFinishDragDisableInteract; // 0x150
	private TaskDragDropContainer m_LastDrop; // 0x158
	private ResourceID m_resStartDrag; // 0x160
	private ResourceID m_resReleaseDrag; // 0x164
	public Action OnFinishRightRelease; // 0x168

	// Methods

	// RVA: 0x54B9D2C Offset: 0x54B9D2C VA: 0x54B9D2C Slot: 7
	protected override void Start() { }

	// RVA: 0x54B9E98 Offset: 0x54B9E98 VA: 0x54B9E98 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x54B9FF4 Offset: 0x54B9FF4 VA: 0x54B9FF4 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x54BA3D8 Offset: 0x54BA3D8 VA: 0x54BA3D8
	public void .ctor() { }

	// RVA: 0x54BA470 Offset: 0x54BA470 VA: 0x54BA470
	public void <>iFixBaseProxy_Start() { }

	// RVA: 0x54BA478 Offset: 0x54BA478 VA: 0x54BA478
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x54BA480 Offset: 0x54BA480 VA: 0x54BA480
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }
}
