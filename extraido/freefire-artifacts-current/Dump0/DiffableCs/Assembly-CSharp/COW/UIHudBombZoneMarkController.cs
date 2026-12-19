// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombZoneMarkController : UIHudNameBaseController // TypeDefIndex: 21164
{

	// Fields
	private UIHudBombZoneMarkView m_View; // 0x108
	private SafeZone.ICGFDLPJCMJ m_BombZoneInfo; // 0x110
	private Color bombColor; // 0x118

	// Properties
	public SafeZone.ICGFDLPJCMJ BombZoneInfo { get; set; }

	// Methods

	// RVA: 0x341C324 Offset: 0x341C324 VA: 0x341C324
	public static ResourceID GetResourceID() { }

	// RVA: 0x341C3D0 Offset: 0x341C3D0 VA: 0x341C3D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x341C940 Offset: 0x341C940 VA: 0x341C940 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x341CBF4 Offset: 0x341CBF4 VA: 0x341CBF4
	public SafeZone.ICGFDLPJCMJ get_BombZoneInfo() { }

	// RVA: 0x341CC54 Offset: 0x341CC54 VA: 0x341CC54
	public void set_BombZoneInfo(SafeZone.ICGFDLPJCMJ value) { }

	// RVA: 0x341CD3C Offset: 0x341CD3C VA: 0x341CD3C Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x341CD98 Offset: 0x341CD98 VA: 0x341CD98 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x341CED0 Offset: 0x341CED0 VA: 0x341CED0 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x341CF30 Offset: 0x341CF30 VA: 0x341CF30 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x341D05C Offset: 0x341D05C VA: 0x341D05C
	private void OnBombRoundChange(byte data) { }

	// RVA: 0x341D258 Offset: 0x341D258 VA: 0x341D258
	private void OnEnterBombArea(int zoneIndex, bool isEnter) { }

	// RVA: 0x341D304 Offset: 0x341D304 VA: 0x341D304
	private void OnBombSettled(UiBombSettledContext ctx) { }

	// RVA: 0x341D55C Offset: 0x341D55C VA: 0x341D55C
	private void OnBombRemoved(uint id, int bombZoneIndex) { }

	// RVA: 0x341D11C Offset: 0x341D11C VA: 0x341D11C
	private void SetBombArrowStatus(bool hasBomb) { }

	// RVA: 0x341D6FC Offset: 0x341D6FC VA: 0x341D6FC
	public void .ctor() { }

	// RVA: 0x341D714 Offset: 0x341D714 VA: 0x341D714
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x341D71C Offset: 0x341D71C VA: 0x341D71C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x341D724 Offset: 0x341D724 VA: 0x341D724
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x341D72C Offset: 0x341D72C VA: 0x341D72C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x341D734 Offset: 0x341D734 VA: 0x341D734
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x341D73C Offset: 0x341D73C VA: 0x341D73C
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}
