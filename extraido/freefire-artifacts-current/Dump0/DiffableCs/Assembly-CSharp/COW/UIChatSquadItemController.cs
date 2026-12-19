// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatSquadItemController : UIEasyListItemController, ITipsDelegate // TypeDefIndex: 20001
{

	// Fields
	private UIChatSquadItemView m_View; // 0xC8
	private ChatChannelInfo m_Data; // 0xD0
	private UIModelCupMatch m_ModelCupMatch; // 0xD8
	private UIModelChampionship m_ModelChampionship; // 0xE0

	// Methods

	// RVA: 0x2EA8A00 Offset: 0x2EA8A00 VA: 0x2EA8A00
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EA8AAC Offset: 0x2EA8AAC VA: 0x2EA8AAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA8D94 Offset: 0x2EA8D94 VA: 0x2EA8D94 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EA8E3C Offset: 0x2EA8E3C VA: 0x2EA8E3C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2EA92EC Offset: 0x2EA92EC VA: 0x2EA92EC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2EA9418 Offset: 0x2EA9418 VA: 0x2EA9418 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2EA9498 Offset: 0x2EA9498 VA: 0x2EA9498 Slot: 64
	private void COW.ITipsDelegate.OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2EA9194 Offset: 0x2EA9194 VA: 0x2EA9194
	private void RefreshUnreadTips() { }

	// RVA: 0x2EA952C Offset: 0x2EA952C VA: 0x2EA952C
	public void .ctor() { }

	// RVA: 0x2EA9534 Offset: 0x2EA9534 VA: 0x2EA9534
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EA953C Offset: 0x2EA953C VA: 0x2EA953C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EA9544 Offset: 0x2EA9544 VA: 0x2EA9544
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2EA954C Offset: 0x2EA954C VA: 0x2EA954C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
