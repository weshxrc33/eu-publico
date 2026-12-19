// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinCustomAttributeItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 23834
{

	// Fields
	private UIWeaponSkinCustomAttributeItemView m_View; // 0xB0
	private UIModelCollection m_ModelCollection; // 0xB8
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC0
	private UIModelEvoPass m_ModelEvoPass; // 0xC8
	public WeaponSkinBaseInfo Data; // 0xD0
	private bool m_IsIconAbReady; // 0xD8
	private ResourceID m_LastResourseId; // 0xDC
	private List<UIFrontEndPreviewWeaponPropertyItemController> m_PvpPropertyItems; // 0xE0
	private List<UIFrontEndPreviewWeaponPVePropertyItemController> m_PvePropertyItems; // 0xE8
	private List<WeaponScoreName> m_DetailInfoList; // 0xF0
	private bool m_hasPveProperty; // 0xF8
	private bool m_hasPvpProperty; // 0xF9
	private UISprite m_WeaponImg; // 0x100
	private attributeType m_CurType; // 0x108
	private uint m_TipDelayCall; // 0x10C

	// Properties
	public UIWidget GuideWidget { get; }
	public UIButton GuideBtn { get; }

	// Methods

	// RVA: 0x4133538 Offset: 0x4133538 VA: 0x4133538
	public UIWidget get_GuideWidget() { }

	// RVA: 0x41335A0 Offset: 0x41335A0 VA: 0x41335A0
	public UIButton get_GuideBtn() { }

	// RVA: 0x4133608 Offset: 0x4133608 VA: 0x4133608
	public static ResourceID GetResourceID() { }

	// RVA: 0x41336B4 Offset: 0x41336B4 VA: 0x41336B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4133A98 Offset: 0x4133A98 VA: 0x4133A98
	private void SetViewData(object data, int data_index) { }

	// RVA: 0x4133F04 Offset: 0x4133F04 VA: 0x4133F04
	private void RefreshPveScoreGrid() { }

	// RVA: 0x41356D8 Offset: 0x41356D8 VA: 0x41356D8
	private void InitPveItems() { }

	// RVA: 0x413464C Offset: 0x413464C VA: 0x413464C
	private void RefreshPvpScoreGrid() { }

	// RVA: 0x41358F4 Offset: 0x41358F4 VA: 0x41358F4
	private void InitPvpItems() { }

	// RVA: 0x4135158 Offset: 0x4135158 VA: 0x4135158
	private void RefreshEvoPassIcon() { }

	// RVA: 0x41353F0 Offset: 0x41353F0 VA: 0x41353F0
	private void RefreshTime() { }

	// RVA: 0x4135524 Offset: 0x4135524 VA: 0x4135524
	public void RefreshHLStateSprite() { }

	// RVA: 0x4134DFC Offset: 0x4134DFC VA: 0x4134DFC
	private void SetWeaponShowIcon(UIUtils.SpriteScaleType scaleType) { }

	// RVA: 0x4135B70 Offset: 0x4135B70 VA: 0x4135B70
	private void SetWeaponQualityBG(int Quality, UISprite QualityBG, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x4135DCC Offset: 0x4135DCC VA: 0x4135DCC
	public void ItemBtnClick() { }

	// RVA: 0x41360E8 Offset: 0x41360E8 VA: 0x41360E8
	private void OnSwitchClick() { }

	// RVA: 0x4136358 Offset: 0x4136358 VA: 0x4136358 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4136420 Offset: 0x4136420 VA: 0x4136420 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x41364B4 Offset: 0x41364B4 VA: 0x41364B4 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x413654C Offset: 0x413654C VA: 0x413654C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x4136644 Offset: 0x4136644 VA: 0x4136644
	private void OnItemDownloadUpdate() { }

	// RVA: 0x4136730 Offset: 0x4136730 VA: 0x4136730 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x41368A8 Offset: 0x41368A8 VA: 0x41368A8 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4136934 Offset: 0x4136934 VA: 0x4136934
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4136AD0 Offset: 0x4136AD0 VA: 0x4136AD0
	private void <OnSwitchClick>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x4136B40 Offset: 0x4136B40 VA: 0x4136B40
	private void <OnSwitchClick>b__32_1() { }

	// RVA: 0x4136BB0 Offset: 0x4136BB0 VA: 0x4136BB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4136BB8 Offset: 0x4136BB8 VA: 0x4136BB8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
