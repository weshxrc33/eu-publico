// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class SceneEditItemAdjustUIManager : SingletonModule<SceneEditItemAdjustUIManager> // TypeDefIndex: 18976
{

	// Fields
	private EAdjustType m_AdjustType; // 0x14
	public UIHudSceneEditInspectorController m_InspectorController; // 0x18
	private SceneEditAgent m_Agent; // 0x20

	// Properties
	private SceneEditAgent Agent { get; }
	public EAdjustType AdjustType { get; set; }

	// Methods

	// RVA: 0x29AB760 Offset: 0x29AB760 VA: 0x29AB760
	private SceneEditAgent get_Agent() { }

	// RVA: 0x29AB868 Offset: 0x29AB868 VA: 0x29AB868 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x29AB8C4 Offset: 0x29AB8C4 VA: 0x29AB8C4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x29AB920 Offset: 0x29AB920 VA: 0x29AB920
	public EAdjustType get_AdjustType() { }

	// RVA: 0x29AB980 Offset: 0x29AB980 VA: 0x29AB980
	public void set_AdjustType(EAdjustType value) { }

	// RVA: 0x29ABB60 Offset: 0x29ABB60 VA: 0x29ABB60
	public void SetAttriUIHideCallback(Action attributeCloseBtnCallback) { }

	// RVA: 0x29ABC54 Offset: 0x29ABC54 VA: 0x29ABC54
	public void RefreshPartAttributeUI(ItemEditAttributeUIData_V2 uiData) { }

	// RVA: 0x29ABD48 Offset: 0x29ABD48 VA: 0x29ABD48
	public void ReplacePartAttributeUI(string entityType, int startIndex, List<ItemEditAttributeUIData_V2> uiDatas, List<HOCIJMPEOIB.BMEFCIDPBFG> secondLevelUIDatas) { }

	// RVA: 0x29ABE70 Offset: 0x29ABE70 VA: 0x29ABE70
	public void .ctor() { }
}
