// Dll : Assembly-CSharp.dll
// Namespace: 
public class MinWidgetTableItem : BaseTableItem // TypeDefIndex: 503
{

	// Fields
	[SerializeField]
	private GameObject[] m_WidgetGOs; // 0x30
	[SerializeField]
	private ELayoutType m_SizType; // 0x38
	private List<ILayoutTableItem> m_Widgets; // 0x40
	private ILayoutTableItem m_MinHorizontal; // 0x48
	private ILayoutTableItem m_MinVertical; // 0x50

	// Methods

	// RVA: 0x3FA3C6C Offset: 0x3FA3C6C VA: 0x3FA3C6C Slot: 8
	public override void Init() { }

	// RVA: 0x3FA3F88 Offset: 0x3FA3F88 VA: 0x3FA3F88 Slot: 9
	public override void UnInit() { }

	// RVA: 0x3FA41A8 Offset: 0x3FA41A8 VA: 0x3FA41A8 Slot: 10
	public override Vector2 GetSize() { }

	[ContextMenu("Execute")]
	// RVA: 0x3FA4684 Offset: 0x3FA4684 VA: 0x3FA4684 Slot: 11
	protected override void EditorExecute() { }

	// RVA: 0x3FA47B4 Offset: 0x3FA47B4 VA: 0x3FA47B4
	public ILayoutTableItem GetSelectedItem() { }

	// RVA: 0x3FA47E4 Offset: 0x3FA47E4 VA: 0x3FA47E4
	public void .ctor() { }
}
