// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAdminAbuseQuickMessagePanelController : UIChatFastMessagePanelController // TypeDefIndex: 15702
{

	// Fields
	private const int GridColumns = 2;
	private const float GridCellHeight = 68;
	private List<OHJPDEICBLP> m_Presets; // 0xC8
	private readonly List<UIAdminAbuseQuickMessagePanelController.PresetSnapshot> m_PresetSnapshots; // 0xD0
	private bool m_HasPresetSnapshot; // 0xD8
	private bool m_LastIsAdmin; // 0xD9
	private string m_LastAdminName; // 0xE0
	private UIWidget m_BgWidget; // 0xE8
	private UIWidget m_NodeWidget; // 0xF0
	private BoxCollider m_NodeCollider; // 0xF8
	private float m_BottomEdgeY; // 0x100
	private float m_ChromeHeight; // 0x104
	private float m_MaxClipHeight; // 0x108
	private bool m_HeightAdaptationReady; // 0x10C

	// Methods

	// RVA: 0x1A624D8 Offset: 0x1A624D8 VA: 0x1A624D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A62988 Offset: 0x1A62988 VA: 0x1A62988
	public bool TryGetRestingBackgroundBottomLeft(out Vector3 worldPosition) { }

	// RVA: 0x1A6253C Offset: 0x1A6253C VA: 0x1A6253C
	private void CacheHeightAdaptationRefs() { }

	// RVA: 0x1A62BF8 Offset: 0x1A62BF8 VA: 0x1A62BF8
	private void ApplyContentHeight(int itemCount) { }

	// RVA: 0x1A63020 Offset: 0x1A63020 VA: 0x1A63020 Slot: 58
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1A630F8 Offset: 0x1A630F8 VA: 0x1A630F8
	public void SetData(IList<OHJPDEICBLP> presets) { }

	// RVA: 0x1A63804 Offset: 0x1A63804 VA: 0x1A63804 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A6214C Offset: 0x1A6214C VA: 0x1A6214C
	public bool SendPresetAndClose(uint presetID) { }

	// RVA: 0x1A638FC Offset: 0x1A638FC VA: 0x1A638FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A63940 Offset: 0x1A63940 VA: 0x1A63940
	public void .ctor() { }

	// RVA: 0x1A63A20 Offset: 0x1A63A20 VA: 0x1A63A20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A63A28 Offset: 0x1A63A28 VA: 0x1A63A28
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x1A63A30 Offset: 0x1A63A30 VA: 0x1A63A30
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PresetSnapshot // TypeDefIndex: 15701
{

	// Fields
	public uint ID; // 0x10
	public string Key; // 0x18
	public int Sort; // 0x20
	public bool IsOpen; // 0x24
	public uint Type; // 0x28

	// Methods

	// RVA: 0x1A637FC Offset: 0x1A637FC VA: 0x1A637FC
	public void .ctor() { }
}
