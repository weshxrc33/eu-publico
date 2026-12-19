// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditTagItemController : UIBaseController // TypeDefIndex: 21991
{

	// Fields
	private UIHudSceneEditTagItemView m_View; // 0xB0
	public SceneEditTagData data; // 0xB8
	public bool isFromLibrary; // 0xC0
	public OnAddTagDelegate OnAddTag; // 0xC8
	public OnRemoveTagDelegate OnRemoveTag; // 0xD0
	private float lastPressTime; // 0xD8
	private bool isPressed; // 0xDC
	private bool isSelected; // 0xDD
	private UIDetailTipsInGameController detailTips; // 0xE0

	// Methods

	// RVA: 0x38B8088 Offset: 0x38B8088 VA: 0x38B8088
	public static ResourceID GetResourceID() { }

	// RVA: 0x38B8134 Offset: 0x38B8134 VA: 0x38B8134 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38B83D8 Offset: 0x38B83D8 VA: 0x38B83D8
	public void SetItemData(SceneEditTagData tagData, bool isLibrary, bool isCurSelected) { }

	// RVA: 0x38B84A4 Offset: 0x38B84A4 VA: 0x38B84A4
	public void OnItemPress(GameObject obj, bool press) { }

	// RVA: 0x38B8674 Offset: 0x38B8674 VA: 0x38B8674
	public void Update() { }

	// RVA: 0x38B8770 Offset: 0x38B8770 VA: 0x38B8770
	public void OnLongPressItem() { }

	// RVA: 0x38B85BC Offset: 0x38B85BC VA: 0x38B85BC
	public void OnClickItem() { }

	// RVA: 0x38B8358 Offset: 0x38B8358 VA: 0x38B8358
	public void SetSelected(bool selected) { }

	// RVA: 0x38B8A78 Offset: 0x38B8A78 VA: 0x38B8A78
	public void .ctor() { }

	// RVA: 0x38B8B00 Offset: 0x38B8B00 VA: 0x38B8B00
	public void <>iFixBaseProxy_OnUIInit() { }
}
