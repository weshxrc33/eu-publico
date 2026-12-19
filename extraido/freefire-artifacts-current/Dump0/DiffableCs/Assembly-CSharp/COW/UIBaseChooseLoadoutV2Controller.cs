// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIBaseChooseLoadoutV2Controller : UIBaseController, IEasyList // TypeDefIndex: 19835
{

	// Fields
	protected UIButton m_BrBtn; // 0xB0
	protected UIButton m_CsBtn; // 0xB8
	protected UIEasyList m_V2LoadoutItems; // 0xC0
	protected UIEasyList m_LoadoutLevels; // 0xC8
	protected UILabel m_LoadoutName; // 0xD0
	protected UILabel m_LoadoutDesc; // 0xD8
	protected GameObject m_CsSelect; // 0xE0
	protected GameObject m_CsUnselect; // 0xE8
	protected GameObject m_BrSelect; // 0xF0
	protected GameObject m_BrUnselect; // 0xF8
	protected UILabel m_LockTips; // 0x100
	protected UIModelLoadout m_Model; // 0x108
	private uint m_CurSelectedMode; // 0x110
	public uint CurSelectedLoadoutId; // 0x114
	private bool m_LoadoutLock; // 0x118
	private List<uint> m_LoadoutLevelList; // 0x120

	// Methods

	// RVA: 0x2D92F10 Offset: 0x2D92F10 VA: 0x2D92F10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D93268 Offset: 0x2D93268 VA: 0x2D93268 Slot: 31
	protected override void OnUIClose() { }

	//  Slot: 58
	protected abstract void InitView();

	// RVA: 0x2D935F8 Offset: 0x2D935F8 VA: 0x2D935F8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D93668 Offset: 0x2D93668 VA: 0x2D93668 Slot: 59
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D936D0 Offset: 0x2D936D0 VA: 0x2D936D0
	public int GetCurLoadoutLevelCount() { }

	// RVA: 0x2D93738 Offset: 0x2D93738 VA: 0x2D93738 Slot: 60
	protected virtual void RefreshSelectedMode() { }

	// RVA: 0x2D9388C Offset: 0x2D9388C VA: 0x2D9388C Slot: 61
	protected virtual void RefreshLoadoutLevelList() { }

	// RVA: 0x2D93A24 Offset: 0x2D93A24 VA: 0x2D93A24 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2D93B20 Offset: 0x2D93B20 VA: 0x2D93B20
	public uint GetLevelAbilityByIndex(int index) { }

	// RVA: 0x2D93BF8 Offset: 0x2D93BF8 VA: 0x2D93BF8
	private void OnLoadoutV2Change(uint loadoutV2) { }

	// RVA: 0x2D93E74 Offset: 0x2D93E74 VA: 0x2D93E74 Slot: 62
	protected virtual void OnBrBtnClick() { }

	// RVA: 0x2D93F24 Offset: 0x2D93F24 VA: 0x2D93F24 Slot: 63
	protected virtual void OnCsBtnClick() { }

	// RVA: 0x2D93FD4 Offset: 0x2D93FD4 VA: 0x2D93FD4
	protected void .ctor() { }

	// RVA: 0x2D9405C Offset: 0x2D9405C VA: 0x2D9405C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D94064 Offset: 0x2D94064 VA: 0x2D94064
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D9406C Offset: 0x2D9406C VA: 0x2D9406C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
