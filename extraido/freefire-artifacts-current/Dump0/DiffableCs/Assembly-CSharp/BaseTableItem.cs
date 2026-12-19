// Dll : Assembly-CSharp.dll
// Namespace: 
public class BaseTableItem : MonoBehaviour, ILayoutTableItem // TypeDefIndex: 500
{

	// Fields
	[SerializeField]
	private UIWidget m_Widget; // 0x20
	protected bool m_HasInit; // 0x28
	public bool m_SkipPadding; // 0x29

	// Methods

	// RVA: 0x3FA2BB4 Offset: 0x3FA2BB4 VA: 0x3FA2BB4 Slot: 8
	public virtual void Init() { }

	// RVA: 0x3FA2C9C Offset: 0x3FA2C9C VA: 0x3FA2C9C Slot: 9
	public virtual void UnInit() { }

	// RVA: 0x3FA2CA4 Offset: 0x3FA2CA4 VA: 0x3FA2CA4 Slot: 10
	public virtual Vector2 GetSize() { }

	[ContextMenu("Execute")]
	// RVA: 0x3FA2DA4 Offset: 0x3FA2DA4 VA: 0x3FA2DA4 Slot: 11
	protected virtual void EditorExecute() { }

	// RVA: 0x3FA2E88 Offset: 0x3FA2E88 VA: 0x3FA2E88 Slot: 12
	public virtual bool SkipPadding() { }

	// RVA: 0x3FA2E90 Offset: 0x3FA2E90 VA: 0x3FA2E90
	public void .ctor() { }
}
