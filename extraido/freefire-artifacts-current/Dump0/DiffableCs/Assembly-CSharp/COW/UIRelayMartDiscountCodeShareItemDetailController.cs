// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeShareItemDetailController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18410
{

	// Fields
	private UIRelayMartDiscountCodeShareItemDetailView m_View; // 0xB0
	private UIModelRelayMart m_ModelRelayMart; // 0xB8
	private ulong m_LastBtnClickTime; // 0xC0
	private FastRelayMartDiscountCodeShareMessage m_Message; // 0xC8
	private bool m_HasClickGoToBtn; // 0xD0
	private EChannel.ChannelType m_RecvType; // 0xD4

	// Methods

	// RVA: 0x27600B8 Offset: 0x27600B8 VA: 0x27600B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x276016C Offset: 0x276016C VA: 0x276016C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x276046C Offset: 0x276046C VA: 0x276046C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x27606DC Offset: 0x27606DC VA: 0x27606DC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2760768 Offset: 0x2760768 VA: 0x2760768
	public void SetUIData(FastRelayMartDiscountCodeShareMessage message, string nickName = "", EChannel.ChannelType recvType = 12) { }

	// RVA: 0x2760AEC Offset: 0x2760AEC VA: 0x2760AEC
	private void OnGoToBtnClick() { }

	// RVA: 0x2760DFC Offset: 0x2760DFC VA: 0x2760DFC
	private void OnGoToSelfBtnClick() { }

	// RVA: 0x2760F24 Offset: 0x2760F24 VA: 0x2760F24
	public void .ctor() { }

	// RVA: 0x2760FE4 Offset: 0x2760FE4 VA: 0x2760FE4
	public void <>iFixBaseProxy_OnUIInit() { }
}
