// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomPresetFriendUsagePopupController : UIPopupWindowController // TypeDefIndex: 23351
{

	// Fields
	private UIRoomPresetFriendUsagePopupView m_View; // 0xF0
	private RoomPresetFriendUsageInfo m_UsageInfo; // 0xF8
	private int m_OpenFrame; // 0x100
	private readonly List<UIRoomPresetFriendUsageItemController> m_ItemControllers; // 0x108

	// Methods

	// RVA: 0x3F36268 Offset: 0x3F36268 VA: 0x3F36268
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F3631C Offset: 0x3F3631C VA: 0x3F3631C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F36550 Offset: 0x3F36550 VA: 0x3F36550 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3F365B0 Offset: 0x3F365B0 VA: 0x3F365B0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3F36734 Offset: 0x3F36734 VA: 0x3F36734
	public void Setup(RoomPresetFriendUsageInfo usageInfo, Vector3 anchorPosition) { }

	// RVA: 0x3F36E7C Offset: 0x3F36E7C VA: 0x3F36E7C
	private void OnAnyClick(GameObject target) { }

	// RVA: 0x3F36F44 Offset: 0x3F36F44 VA: 0x3F36F44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F36A00 Offset: 0x3F36A00 VA: 0x3F36A00
	private void Refresh() { }

	// RVA: 0x3F37120 Offset: 0x3F37120 VA: 0x3F37120
	private string GetFriendDisplayName(UIModelFriends friendModel, ulong accountId) { }

	// RVA: 0x3F370A4 Offset: 0x3F370A4 VA: 0x3F370A4
	private void SetWaiting(bool waiting) { }

	// RVA: 0x3F37264 Offset: 0x3F37264 VA: 0x3F37264
	private void OnBtnClose() { }

	// RVA: 0x3F372C8 Offset: 0x3F372C8 VA: 0x3F372C8
	public void .ctor() { }

	// RVA: 0x3F37354 Offset: 0x3F37354 VA: 0x3F37354
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F3735C Offset: 0x3F3735C VA: 0x3F3735C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3F37364 Offset: 0x3F37364 VA: 0x3F37364
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3F3736C Offset: 0x3F3736C VA: 0x3F3736C
	public void <>iFixBaseProxy_OnUIClose() { }
}
