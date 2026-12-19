// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICommonSettingDragDropContainer : UIDragDropContainer // TypeDefIndex: 19065
{

	// Fields
	[SerializeField]
	private bool IsListTop; // 0x28
	[SerializeField]
	private bool IsListBottom; // 0x29
	private UIWidget UIWidget; // 0x30
	private const int DragingDepth = 500;
	private ICommonSettingDragParent m_Parent; // 0x38
	private ICommonSettingDragItem m_Item; // 0x40
	public const int None = -1;
	public const int ListTop = -2;
	public const int ListBottom = -3;

	// Methods

	// RVA: 0x2A07F68 Offset: 0x2A07F68 VA: 0x2A07F68
	public void Init(ICommonSettingDragParent parent, ICommonSettingDragItem item) { }

	// RVA: 0x2A0B554 Offset: 0x2A0B554 VA: 0x2A0B554
	private void OnDragDropItemOver() { }

	// RVA: 0x2A0B718 Offset: 0x2A0B718 VA: 0x2A0B718
	public void OnMsgDragStart() { }

	// RVA: 0x2A0B7A4 Offset: 0x2A0B7A4 VA: 0x2A0B7A4
	public void OnMsgDragRelease() { }

	// RVA: 0x2A0B830 Offset: 0x2A0B830 VA: 0x2A0B830
	public void .ctor() { }
}
