// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinCustomAppearanceItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23832
{

	// Fields
	private UIWeaponSkinCustomAppearanceItemView m_View; // 0xC8
	private UIModelCollection m_ModelCollection; // 0xD0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xD8
	private UIModelEvoPass m_ModelEvoPass; // 0xE0
	private WeaponSkinBaseInfo m_Data; // 0xE8
	private bool m_IsIconAbReady; // 0xF0
	private GameObject m_GODiscolorItem; // 0xF8
	private ResourceID m_LastResourseId; // 0x100
	private bool m_MultiSelected; // 0x104
	private uint m_SkinID; // 0x108

	// Properties
	public UIButton GuideBtn { get; }
	public UIWidget GuideWidget { get; }

	// Methods

	// RVA: 0x4130D30 Offset: 0x4130D30 VA: 0x4130D30
	public UIButton get_GuideBtn() { }

	// RVA: 0x4130D98 Offset: 0x4130D98 VA: 0x4130D98
	public UIWidget get_GuideWidget() { }

	// RVA: 0x4130E00 Offset: 0x4130E00 VA: 0x4130E00
	public static ResourceID GetResourceID() { }

	// RVA: 0x4130EAC Offset: 0x4130EAC VA: 0x4130EAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4131290 Offset: 0x4131290 VA: 0x4131290 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41312F4 Offset: 0x41312F4 VA: 0x41312F4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4132788 Offset: 0x4132788 VA: 0x4132788 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x41327EC Offset: 0x41327EC VA: 0x41327EC Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x4132C20 Offset: 0x4132C20 VA: 0x4132C20 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x4132EC0 Offset: 0x4132EC0 VA: 0x4132EC0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x41324CC Offset: 0x41324CC VA: 0x41324CC
	public void RefreshMultiSelectEquipState() { }

	// RVA: 0x4132100 Offset: 0x4132100 VA: 0x4132100
	private void RefreshEvoPassIcon() { }

	// RVA: 0x4132398 Offset: 0x4132398 VA: 0x4132398
	private void RefreshTime() { }

	// RVA: 0x4131750 Offset: 0x4131750 VA: 0x4131750
	private void SetWeaponShowIcon(UIUtils.SpriteScaleType scaleType) { }

	// RVA: 0x4132F40 Offset: 0x4132F40 VA: 0x4132F40
	private void SetWeaponQualityBG(int Quality, UISprite QualityBG, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x4131F60 Offset: 0x4131F60 VA: 0x4131F60
	private void RefreshWeaponName() { }

	// RVA: 0x41315B4 Offset: 0x41315B4 VA: 0x41315B4
	public void DisableDiscoloration(UISprite spr) { }

	// RVA: 0x413319C Offset: 0x413319C VA: 0x413319C
	private void OnItemDownloadUpdate() { }

	// RVA: 0x4133288 Offset: 0x4133288 VA: 0x4133288 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4133400 Offset: 0x4133400 VA: 0x4133400 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x413348C Offset: 0x413348C VA: 0x413348C
	public void .ctor() { }

	// RVA: 0x4133508 Offset: 0x4133508 VA: 0x4133508
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4133510 Offset: 0x4133510 VA: 0x4133510
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4133518 Offset: 0x4133518 VA: 0x4133518
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x4133520 Offset: 0x4133520 VA: 0x4133520
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x4133528 Offset: 0x4133528 VA: 0x4133528
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x4133530 Offset: 0x4133530 VA: 0x4133530
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
