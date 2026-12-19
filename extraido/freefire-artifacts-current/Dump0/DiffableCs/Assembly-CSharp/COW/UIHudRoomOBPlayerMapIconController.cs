// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoomOBPlayerMapIconController : UIBaseController // TypeDefIndex: 21954
{

	// Fields
	private const float SELECTED_VFX_SHOW_TIME = 3;
	private UIHudRoomOBPlayerMapIconView m_View; // 0xB0
	private HMGPJFPFGNN m_BoundPlayerId; // 0xB8
	private bool m_HasBoundPlayer; // 0xD0
	private uint m_HideSelectedVFXDelayCall; // 0xD4

	// Methods

	// RVA: 0x389A16C Offset: 0x389A16C VA: 0x389A16C
	public static ResourceID GetResourceID() { }

	// RVA: 0x389A220 Offset: 0x389A220 VA: 0x389A220 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x389A490 Offset: 0x389A490 VA: 0x389A490 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x389A5B8 Offset: 0x389A5B8 VA: 0x389A5B8 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x389A63C Offset: 0x389A63C VA: 0x389A63C
	public void BindPlayerData(PlayerData data) { }

	// RVA: 0x389A89C Offset: 0x389A89C VA: 0x389A89C
	private void SetDepth(uint depth) { }

	// RVA: 0x389AA30 Offset: 0x389AA30 VA: 0x389AA30
	private void RefreshObserverTrackingHighlight() { }

	// RVA: 0x389AC2C Offset: 0x389AC2C VA: 0x389AC2C
	public void SyncBigMapIcon(Player matchPlayer, UIMapUtil.MapOffsetContext ctx, Vector3 iconScale) { }

	// RVA: 0x389AFF4 Offset: 0x389AFF4 VA: 0x389AFF4
	private void OnGotoBtnClick() { }

	// RVA: 0x389B1AC Offset: 0x389B1AC VA: 0x389B1AC
	private void ShowSelectedVFX() { }

	// RVA: 0x389B2FC Offset: 0x389B2FC VA: 0x389B2FC
	private void HideSelectedVFX() { }

	// RVA: 0x389A4FC Offset: 0x389A4FC VA: 0x389A4FC
	private void CancelHideSelectedVFXDelayCall() { }

	// RVA: 0x389B370 Offset: 0x389B370 VA: 0x389B370
	public void .ctor() { }

	// RVA: 0x389B3F8 Offset: 0x389B3F8 VA: 0x389B3F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x389B400 Offset: 0x389B400 VA: 0x389B400
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x389B408 Offset: 0x389B408 VA: 0x389B408
	public void <>iFixBaseProxy_OnRecyle() { }
}
