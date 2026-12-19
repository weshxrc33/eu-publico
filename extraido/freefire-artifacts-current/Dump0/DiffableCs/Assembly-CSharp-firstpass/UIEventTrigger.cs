// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Event Trigger")]
public class UIEventTrigger : MonoBehaviour // TypeDefIndex: 41544
{

	// Fields
	public static UIEventTrigger current; // 0x0
	public List<EventDelegate> onHoverOver; // 0x20
	public List<EventDelegate> onHoverOut; // 0x28
	public List<EventDelegate> onPress; // 0x30
	public List<EventDelegate> onRelease; // 0x38
	public List<EventDelegate> onSelect; // 0x40
	public List<EventDelegate> onDeselect; // 0x48
	public List<EventDelegate> onClick; // 0x50
	public List<EventDelegate> onDoubleClick; // 0x58
	public List<EventDelegate> onDragStart; // 0x60
	public List<EventDelegate> onDragEnd; // 0x68
	public List<EventDelegate> onDragOver; // 0x70
	public List<EventDelegate> onDragOut; // 0x78
	public List<EventDelegate> onDrag; // 0x80

	// Properties
	public bool isColliderEnabled { get; }

	// Methods

	// RVA: 0x13E6A54 Offset: 0x13E6A54 VA: 0x13E6A54
	public bool get_isColliderEnabled() { }

	// RVA: 0x13E6B94 Offset: 0x13E6B94 VA: 0x13E6B94
	private void OnHover(bool isOver) { }

	// RVA: 0x13E6CE8 Offset: 0x13E6CE8 VA: 0x13E6CE8
	private void OnPress(bool pressed) { }

	// RVA: 0x13E6E3C Offset: 0x13E6E3C VA: 0x13E6E3C
	private void OnSelect(bool selected) { }

	// RVA: 0x13E6F90 Offset: 0x13E6F90 VA: 0x13E6F90
	private void OnClick() { }

	// RVA: 0x13E70C4 Offset: 0x13E70C4 VA: 0x13E70C4
	private void OnDoubleClick() { }

	// RVA: 0x13E71F8 Offset: 0x13E71F8 VA: 0x13E71F8
	private void OnDragStart() { }

	// RVA: 0x13E731C Offset: 0x13E731C VA: 0x13E731C
	private void OnDragEnd() { }

	// RVA: 0x13E7440 Offset: 0x13E7440 VA: 0x13E7440
	private void OnDragOver(GameObject go) { }

	// RVA: 0x13E7574 Offset: 0x13E7574 VA: 0x13E7574
	private void OnDragOut(GameObject go) { }

	// RVA: 0x13E76A8 Offset: 0x13E76A8 VA: 0x13E76A8
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x13E77CC Offset: 0x13E77CC VA: 0x13E77CC
	public void .ctor() { }
}
