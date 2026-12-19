// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClickInputView : MonoBehaviour // TypeDefIndex: 18680
{

	// Fields
	public UIInput TartgetUiInput; // 0x20
	public UIDragScrollView DragSV; // 0x28
	private bool m_IsSelect; // 0x30

	// Methods

	// RVA: 0x2867C4C Offset: 0x2867C4C VA: 0x2867C4C Slot: 4
	protected virtual void OnClick() { }

	// RVA: 0x2867D58 Offset: 0x2867D58 VA: 0x2867D58 Slot: 5
	public virtual void OnSelect(bool isSelected) { }

	// RVA: 0x2867E70 Offset: 0x2867E70 VA: 0x2867E70
	public void .ctor() { }
}
