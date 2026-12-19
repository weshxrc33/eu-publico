// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCrouchController : UIHudButtonBaseController // TypeDefIndex: 21289
{

	// Fields
	private UIHudCrouchView m_View; // 0xB8
	private bool m_IsHighlight; // 0xC0
	private float m_ForbidCrouchingEndTime; // 0xC4
	public const uint VISIBILITY_STATE_SNOWSLIDE = 67108864;
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	public const uint VISIBILITY_STATE_DANCEPOOL = 268435456;
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;

	// Methods

	// RVA: 0x34A8A5C Offset: 0x34A8A5C VA: 0x34A8A5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34A8B08 Offset: 0x34A8B08 VA: 0x34A8B08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34A908C Offset: 0x34A908C VA: 0x34A908C
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x34A9100 Offset: 0x34A9100 VA: 0x34A9100
	private void OnFixedUpdate() { }

	// RVA: 0x34A8F54 Offset: 0x34A8F54 VA: 0x34A8F54
	private void InitIsNewUI() { }

	// RVA: 0x34A91CC Offset: 0x34A91CC VA: 0x34A91CC
	public void SetForbidCrouchEndTime(float crouchingEndTime) { }

	// RVA: 0x34A9238 Offset: 0x34A9238 VA: 0x34A9238
	private void FakeClick() { }

	// RVA: 0x34A9368 Offset: 0x34A9368 VA: 0x34A9368 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x34A9864 Offset: 0x34A9864 VA: 0x34A9864 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34A9940 Offset: 0x34A9940 VA: 0x34A9940 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x34A99C8 Offset: 0x34A99C8 VA: 0x34A99C8
	private void Update() { }

	// RVA: 0x34A9C2C Offset: 0x34A9C2C VA: 0x34A9C2C
	private void SetHightlight(bool highlight) { }

	// RVA: 0x34A9EC0 Offset: 0x34A9EC0 VA: 0x34A9EC0
	private void OnLocalSnowSlideChanged() { }

	// RVA: 0x34AA018 Offset: 0x34AA018 VA: 0x34AA018
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x34AA1D4 Offset: 0x34AA1D4 VA: 0x34AA1D4
	private void OnCarryStateChanged() { }

	// RVA: 0x34AA324 Offset: 0x34AA324 VA: 0x34AA324
	private void OnPlayerStatsKnockDownChange(uint playerId, bool state) { }

	// RVA: 0x34AA538 Offset: 0x34AA538 VA: 0x34AA538
	private void OnPlayerDead() { }

	// RVA: 0x34AA598 Offset: 0x34AA598 VA: 0x34AA598
	private void OnVerticalCameraModeChanged(bool isVertical) { }

	// RVA: 0x34AA6E0 Offset: 0x34AA6E0 VA: 0x34AA6E0
	public void .ctor() { }

	// RVA: 0x34AA6E8 Offset: 0x34AA6E8 VA: 0x34AA6E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34AA6F0 Offset: 0x34AA6F0 VA: 0x34AA6F0
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x34AA6F8 Offset: 0x34AA6F8 VA: 0x34AA6F8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
