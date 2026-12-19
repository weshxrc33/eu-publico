// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewWeaponProgressBarBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewWeaponProgressBarBaseView>, IUIModelDataChangeObserver // TypeDefIndex: 24305
{

	// Fields
	protected UIModelMall m_ModelMall; // 0xD8
	protected UIModelWeaponSkinPokedex m_ModelWeaponSkinPokedex; // 0xE0
	protected WeaponSkinPermanentDesc m_PermanentDesc; // 0xE8
	protected WeaponSkinPermanentGoPosDesc m_PermanentGoPosDesc; // 0xF0
	protected const string COLOR_YELLOW = "ffba00";
	protected uint m_BeforePermanent; // 0xF8
	protected BaseItemInfo m_SkinItemInfo; // 0x100

	// Methods

	// RVA: 0x43364F0 Offset: 0x43364F0 VA: 0x43364F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4336728 Offset: 0x4336728 VA: 0x4336728
	public void RefreshAllByItemInfo(BaseItemInfo skinItemInfo) { }

	// RVA: 0x4336980 Offset: 0x4336980 VA: 0x4336980
	public bool RefreshBeforeByItemID(uint itemID, bool needGoto = false, bool showOldPermanent = false) { }

	// RVA: 0x4336C98 Offset: 0x4336C98 VA: 0x4336C98
	private void OnClickTipsBtn() { }

	// RVA: 0x4336EE8 Offset: 0x4336EE8 VA: 0x4336EE8
	private void OnClickGotoBtn() { }

	// RVA: 0x43370E0 Offset: 0x43370E0 VA: 0x43370E0
	public void CustomizeInWeaponSkinLobbyMain() { }

	// RVA: 0x4337208 Offset: 0x4337208 VA: 0x4337208 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x43372CC Offset: 0x43372CC VA: 0x43372CC Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4337358 Offset: 0x4337358 VA: 0x4337358
	protected void .ctor() { }

	// RVA: 0x43373B0 Offset: 0x43373B0 VA: 0x43373B0
	public void <>iFixBaseProxy_OnUIInit() { }
}
