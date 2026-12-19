// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIQuickMessageDragDropContainer : UIDragDropContainer // TypeDefIndex: 23186
{

	// Fields
	[SerializeField]
	private bool IsListTop; // 0x28
	[SerializeField]
	private bool IsListBottom; // 0x29
	private UIQuickMessageSettingController m_Parent; // 0x30
	private IQuickMsgContainerData m_Container; // 0x38
	private UIWidget UIWidget; // 0x40
	private const int DragingDepth = 500;

	// Methods

	// RVA: 0x3E7CB68 Offset: 0x3E7CB68 VA: 0x3E7CB68
	public void Init(UIQuickMessageSettingController parent, IQuickMsgContainerData msgContainerData) { }

	// RVA: 0x3E7CC50 Offset: 0x3E7CC50 VA: 0x3E7CC50
	private void OnDragDropItemOver() { }

	// RVA: 0x3E7CFF4 Offset: 0x3E7CFF4 VA: 0x3E7CFF4
	public void OnMsgDragStart() { }

	// RVA: 0x3E7D080 Offset: 0x3E7D080 VA: 0x3E7D080
	public void OnMsgDragRelease() { }

	// RVA: 0x3E7D10C Offset: 0x3E7D10C VA: 0x3E7D10C
	public void .ctor() { }
}
