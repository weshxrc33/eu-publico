// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIImageShareEmojiSelectItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22334
{

	// Fields
	private UIImageShareEmojiSelectItemView m_View; // 0xC8
	private EmojiSelectItemData m_CurItemData; // 0xD0
	private UITipsNormalController m_tipsCtrl; // 0xD8
	private UIModelInventory m_ModelInventory; // 0xE0

	// Methods

	// RVA: 0x3A414D4 Offset: 0x3A414D4 VA: 0x3A414D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A41580 Offset: 0x3A41580 VA: 0x3A41580 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A4193C Offset: 0x3A4193C VA: 0x3A4193C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A419A0 Offset: 0x3A419A0 VA: 0x3A419A0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3A41B28 Offset: 0x3A41B28 VA: 0x3A41B28 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3A42008 Offset: 0x3A42008 VA: 0x3A42008
	private void RefreshGotoButtonVisibility() { }

	// RVA: 0x3A421BC Offset: 0x3A421BC VA: 0x3A421BC
	private void OnGotoBtnClick() { }

	// RVA: 0x3A4252C Offset: 0x3A4252C VA: 0x3A4252C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3A425F8 Offset: 0x3A425F8 VA: 0x3A425F8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3A42684 Offset: 0x3A42684 VA: 0x3A42684
	public void .ctor() { }

	// RVA: 0x3A4268C Offset: 0x3A4268C VA: 0x3A4268C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A42694 Offset: 0x3A42694 VA: 0x3A42694
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A4269C Offset: 0x3A4269C VA: 0x3A4269C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
