// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UITakePhotoGroupTemplateBaseController : UIBaseController, IEasyList // TypeDefIndex: 23546
{

	// Fields
	protected UIEasyList EasyList; // 0xB0
	protected UILabel Desc; // 0xB8
	protected UIButton ExpandBtn; // 0xC0
	protected UISprite IsExpandIcon; // 0xC8
	protected UISprite UnExpandIcon; // 0xD0
	protected List<UITakePhotoGroupTemplateItemBaseController> m_ItemListController; // 0xD8
	protected List<UITakePhotoGroupTemplateItemController> m_ItemListGroundEditController; // 0xE0
	protected List<UITakePhotoGroupBigEventBgItemBaseController> m_ItemListBigEventGroundController; // 0xE8
	private bool IsExpand; // 0xF0
	protected bool IsShowNameCtrl; // 0xF1
	protected UIButton HideNameCtrlsBtn; // 0xF8
	protected UISprite HideNameCtrlCheckIcon; // 0x100
	protected Animation ExpandAnim; // 0x108
	protected UITakePhotoGroupBaseController ParentCtrl; // 0x110

	// Methods

	// RVA: 0x4022FAC Offset: 0x4022FAC VA: 0x4022FAC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4023098 Offset: 0x4023098 VA: 0x4023098 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	//  Slot: 58
	protected abstract UIEasyListItemController OpenItemControllerInteral(Transform parent);

	// RVA: 0x4023118 Offset: 0x4023118 VA: 0x4023118 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40232AC Offset: 0x40232AC VA: 0x40232AC Slot: 29
	protected override void OnUIOpenAsChild() { }

	//  Slot: 59
	protected abstract void InitView();

	// RVA: 0x40233E0 Offset: 0x40233E0 VA: 0x40233E0 Slot: 60
	public virtual void SetData(List<GroupPhotoTemplateData> list, uint templateId = 0, uint templateType = 0) { }

	// RVA: 0x4023538 Offset: 0x4023538 VA: 0x4023538
	public void RefreshAllSelected(uint templateId) { }

	// RVA: 0x4023840 Offset: 0x4023840 VA: 0x4023840
	public void RefreshAllSelectedEditBackGround(uint backGroundId) { }

	// RVA: 0x4023B5C Offset: 0x4023B5C VA: 0x4023B5C
	public void RefreshAllSelectedBigEventBackGround(uint backGroundId) { }

	// RVA: 0x4023D34 Offset: 0x4023D34 VA: 0x4023D34
	public void RefreshAllDeleteEditBackGround(uint backGroundId) { }

	// RVA: 0x4023FB4 Offset: 0x4023FB4 VA: 0x4023FB4
	public void DeleteAllEditBackGround() { }

	// RVA: 0x4024204 Offset: 0x4024204 VA: 0x4024204 Slot: 61
	public virtual void OnSelectTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4024268 Offset: 0x4024268 VA: 0x4024268
	public void OnExpandBtn() { }

	// RVA: 0x40243AC Offset: 0x40243AC VA: 0x40243AC
	public void ExpandTemplate(bool isIn, bool isSkip = false) { }

	//  Slot: 62
	protected abstract string GetExpandAnimStr(bool isExpand);

	// RVA: 0x4024560 Offset: 0x4024560 VA: 0x4024560
	protected void OnHideNameCtrlsBtn() { }

	// RVA: 0x4023464 Offset: 0x4023464 VA: 0x4023464
	public void RefreshExpandIcon() { }

	// RVA: 0x4024770 Offset: 0x4024770 VA: 0x4024770
	protected Type GetBigEventBgItemControllerType() { }

	// RVA: 0x402486C Offset: 0x402486C VA: 0x402486C
	protected void .ctor() { }

	// RVA: 0x40249D8 Offset: 0x40249D8 VA: 0x40249D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40249E0 Offset: 0x40249E0 VA: 0x40249E0
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
