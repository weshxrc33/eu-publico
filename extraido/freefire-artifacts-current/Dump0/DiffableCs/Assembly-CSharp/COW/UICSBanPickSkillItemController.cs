// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSBanPickSkillItemController : UIEasyListItemController // TypeDefIndex: 16319
{

	// Fields
	private UICSBanPickSkillItemView m_View; // 0xC8
	private bool m_IsCenterItem; // 0xD0
	private uint m_SkillID; // 0xD4
	private ECSBPPhase m_BPStatus; // 0xD8
	private UICSBanPickSkillItemData m_ItemData; // 0xE0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xE8
	private CSBPContext m_Context; // 0xF0
	private UIModelBanPick m_ModelBanPick; // 0xF8
	private Color m_NormalColor; // 0x100
	private Color m_DisabledColor; // 0x110
	private const string BAN_LINE_ANIMATION_NAME = "UIFX_UICSBanPickSkillItem_Ban";

	// Methods

	// RVA: 0x1D25ADC Offset: 0x1D25ADC VA: 0x1D25ADC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D25B88 Offset: 0x1D25B88 VA: 0x1D25B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D25F10 Offset: 0x1D25F10 VA: 0x1D25F10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D25F6C Offset: 0x1D25F6C VA: 0x1D25F6C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1D26B10 Offset: 0x1D26B10 VA: 0x1D26B10
	public void SetBanResultInfo(uint skilld) { }

	// RVA: 0x1D2610C Offset: 0x1D2610C VA: 0x1D2610C
	private void RefreshBanResultUI() { }

	// RVA: 0x1D2717C Offset: 0x1D2717C VA: 0x1D2717C
	public void InitTopBanItemUI() { }

	// RVA: 0x1D273B8 Offset: 0x1D273B8 VA: 0x1D273B8
	public void RefreshTopBanItemChoosingUI(uint skillID) { }

	// RVA: 0x1D274AC Offset: 0x1D274AC VA: 0x1D274AC
	public void RefreshTopBanItemSelected(uint skillID) { }

	// RVA: 0x1D26444 Offset: 0x1D26444 VA: 0x1D26444
	private void RefreshTopBanItemUI() { }

	// RVA: 0x1D26B74 Offset: 0x1D26B74 VA: 0x1D26B74
	private void RefreshSkillIcon() { }

	// RVA: 0x1D267A0 Offset: 0x1D267A0 VA: 0x1D267A0
	private void RefreshUI() { }

	// RVA: 0x1D275B4 Offset: 0x1D275B4 VA: 0x1D275B4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1D27790 Offset: 0x1D27790 VA: 0x1D27790 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x1D27BE0 Offset: 0x1D27BE0 VA: 0x1D27BE0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1D27E00 Offset: 0x1D27E00 VA: 0x1D27E00
	public void .ctor() { }

	// RVA: 0x1D27E4C Offset: 0x1D27E4C VA: 0x1D27E4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D27E54 Offset: 0x1D27E54 VA: 0x1D27E54
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D27E5C Offset: 0x1D27E5C VA: 0x1D27E5C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1D27E64 Offset: 0x1D27E64 VA: 0x1D27E64
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x1D27E6C Offset: 0x1D27E6C VA: 0x1D27E6C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
