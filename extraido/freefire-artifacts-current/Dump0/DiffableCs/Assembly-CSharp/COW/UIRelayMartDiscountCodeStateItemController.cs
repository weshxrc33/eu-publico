// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRelayMartDiscountCodeStateItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 18411
{

	// Fields
	private UIRelayMartDiscountCodeStateItemView m_View; // 0xC8
	private UIModelRelayMart m_ModelRelayMart; // 0xD0
	private UIModelFriends m_ModelFriends; // 0xD8
	private bool m_IsDefaultOpen; // 0xE0
	private RelayMartDiscountCodeInfo m_ItemData; // 0xE8
	private UIBaseProfileInfoController m_BaseProfile; // 0xF0
	private string m_OccupanterRegion; // 0xF8
	private bool m_IsProfileReady; // 0x100
	private ulong m_AppliedOccupantId; // 0x108

	// Methods

	// RVA: 0x2760FEC Offset: 0x2760FEC VA: 0x2760FEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x27610A0 Offset: 0x27610A0 VA: 0x27610A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27615E8 Offset: 0x27615E8 VA: 0x27615E8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2759D54 Offset: 0x2759D54 VA: 0x2759D54
	public void RefreshView() { }

	// RVA: 0x276189C Offset: 0x276189C VA: 0x276189C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2761964 Offset: 0x2761964 VA: 0x2761964 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x27619F0 Offset: 0x27619F0 VA: 0x27619F0
	private void OnRefreshAccountInfo(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x2761BF8 Offset: 0x2761BF8 VA: 0x2761BF8
	private void OnHeadClick() { }

	// RVA: 0x2761800 Offset: 0x2761800 VA: 0x2761800
	private void ApplyOccupantProfile(BaseProfileInfo baseProfile) { }

	// RVA: 0x2761734 Offset: 0x2761734 VA: 0x2761734
	private void RefreshProfileInfo() { }

	// RVA: 0x2761DC0 Offset: 0x2761DC0 VA: 0x2761DC0
	private void OnIsPublicCheckBoxClick() { }

	// RVA: 0x2761568 Offset: 0x2761568 VA: 0x2761568
	private void RefreshPublictate() { }

	// RVA: 0x2761F70 Offset: 0x2761F70 VA: 0x2761F70
	private void OnShareBtnClick() { }

	// RVA: 0x2762044 Offset: 0x2762044 VA: 0x2762044
	private void OnCopyBtnClick() { }

	// RVA: 0x2762214 Offset: 0x2762214 VA: 0x2762214
	private void OnClaimBtnClick() { }

	// RVA: 0x275B134 Offset: 0x275B134 VA: 0x275B134
	public void ShowCheckNoticeBubble() { }

	// RVA: 0x275B220 Offset: 0x275B220 VA: 0x275B220
	public void HideCheckNoticeBubble() { }

	// RVA: 0x276238C Offset: 0x276238C VA: 0x276238C
	public bool IsUnpublishedCode(ulong selfId) { }

	// RVA: 0x2762420 Offset: 0x2762420 VA: 0x2762420
	public string GetDiscountCode() { }

	// RVA: 0x27624C8 Offset: 0x27624C8 VA: 0x27624C8
	public void .ctor() { }

	// RVA: 0x27624D0 Offset: 0x27624D0 VA: 0x27624D0
	public void <>iFixBaseProxy_OnUIInit() { }
}
