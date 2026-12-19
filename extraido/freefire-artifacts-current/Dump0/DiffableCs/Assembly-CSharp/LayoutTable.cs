// Dll : Assembly-CSharp.dll
// Namespace: 
public class LayoutTable : BaseTableItem // TypeDefIndex: 502
{

	// Fields
	[SerializeField]
	private ELayoutType m_LayoutType; // 0x2C
	[SerializeField]
	private Transform m_StartTopLeftPos; // 0x30
	[SerializeField]
	private GameObject[] m_GOs; // 0x38
	[SerializeField]
	private Vector2 m_Padding; // 0x40
	[SerializeField]
	private bool m_ExecuteOnStart; // 0x48
	private List<ILayoutTableItem> m_Items; // 0x50
	[CompilerGenerated]
	private float <TotalWidthForVertical>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <TotalHeightForVertical>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <TotalHeightForHorizontal>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <TotalWidthForHorizontal>k__BackingField; // 0x64

	// Properties
	public float TotalWidthForVertical { get; set; }
	public float TotalHeightForVertical { get; set; }
	public float TotalHeightForHorizontal { get; set; }
	public float TotalWidthForHorizontal { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3FA2E98 Offset: 0x3FA2E98 VA: 0x3FA2E98
	public float get_TotalWidthForVertical() { }

	[CompilerGenerated]
	// RVA: 0x3FA2EA0 Offset: 0x3FA2EA0 VA: 0x3FA2EA0
	private void set_TotalWidthForVertical(float value) { }

	[CompilerGenerated]
	// RVA: 0x3FA2EA8 Offset: 0x3FA2EA8 VA: 0x3FA2EA8
	public float get_TotalHeightForVertical() { }

	[CompilerGenerated]
	// RVA: 0x3FA2EB0 Offset: 0x3FA2EB0 VA: 0x3FA2EB0
	private void set_TotalHeightForVertical(float value) { }

	[CompilerGenerated]
	// RVA: 0x3FA2EB8 Offset: 0x3FA2EB8 VA: 0x3FA2EB8
	public float get_TotalHeightForHorizontal() { }

	[CompilerGenerated]
	// RVA: 0x3FA2EC0 Offset: 0x3FA2EC0 VA: 0x3FA2EC0
	private void set_TotalHeightForHorizontal(float value) { }

	[CompilerGenerated]
	// RVA: 0x3FA2EC8 Offset: 0x3FA2EC8 VA: 0x3FA2EC8
	public float get_TotalWidthForHorizontal() { }

	[CompilerGenerated]
	// RVA: 0x3FA2ED0 Offset: 0x3FA2ED0 VA: 0x3FA2ED0
	private void set_TotalWidthForHorizontal(float value) { }

	// RVA: 0x3FA2ED8 Offset: 0x3FA2ED8 VA: 0x3FA2ED8
	public GameObject[] GetGos() { }

	// RVA: 0x3FA2EE0 Offset: 0x3FA2EE0 VA: 0x3FA2EE0
	public List<ILayoutTableItem> GetItems() { }

	// RVA: 0x3FA2EE8 Offset: 0x3FA2EE8 VA: 0x3FA2EE8
	private void Start() { }

	// RVA: 0x3FA3508 Offset: 0x3FA3508 VA: 0x3FA3508 Slot: 8
	public override void Init() { }

	// RVA: 0x3FA3868 Offset: 0x3FA3868 VA: 0x3FA3868 Slot: 9
	public override void UnInit() { }

	[ContextMenu("Execute")]
	// RVA: 0x3FA3A64 Offset: 0x3FA3A64 VA: 0x3FA3A64 Slot: 11
	protected override void EditorExecute() { }

	// RVA: 0x3FA2F4C Offset: 0x3FA2F4C VA: 0x3FA2F4C
	public void Execute() { }

	// RVA: 0x3FA3B7C Offset: 0x3FA3B7C VA: 0x3FA3B7C Slot: 10
	public override Vector2 GetSize() { }

	// RVA: 0x3FA3BE0 Offset: 0x3FA3BE0 VA: 0x3FA3BE0
	public void .ctor() { }
}
