// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDetectorController : UIBaseController // TypeDefIndex: 21319
{

	// Fields
	private UIHudDetectorView m_View; // 0xB0
	public bool IsFollowActionHud; // 0xB8
	public bool IsNormalViewHud; // 0xB9

	// Methods

	// RVA: 0x34CD104 Offset: 0x34CD104 VA: 0x34CD104
	public static ResourceID GetResourceID() { }

	// RVA: 0x34CD1B0 Offset: 0x34CD1B0 VA: 0x34CD1B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34CD80C Offset: 0x34CD80C VA: 0x34CD80C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34CDBBC Offset: 0x34CDBBC VA: 0x34CDBBC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34CDDE8 Offset: 0x34CDDE8 VA: 0x34CDDE8
	private void UpdatePlayerCountShow(Player changingPlayer, Player.FMMPPDGAMIJ newState) { }

	[IDTag(0)]
	// RVA: 0x34CDC7C Offset: 0x34CDC7C VA: 0x34CDC7C
	private void UpdateCount() { }

	[IDTag(1)]
	// RVA: 0x34CE1B4 Offset: 0x34CE1B4 VA: 0x34CE1B4
	private void UpdateCount(OnboardPlayerCountChangeParamContext ctx) { }

	// RVA: 0x34CDCE4 Offset: 0x34CDCE4 VA: 0x34CDCE4
	private void CheckPlayerStatus() { }

	// RVA: 0x34CE240 Offset: 0x34CE240 VA: 0x34CE240
	private static Player GetLocalPlayer() { }

	// RVA: 0x34CE38C Offset: 0x34CE38C VA: 0x34CE38C
	private void UpdateVisibleEvt() { }

	// RVA: 0x34CE420 Offset: 0x34CE420 VA: 0x34CE420
	private void OnLocalPlayerTeamParachuteModeChange(int parachuteMode) { }

	// RVA: 0x34CD694 Offset: 0x34CD694 VA: 0x34CD694
	private void UpdateVisible(object[] param) { }

	// RVA: 0x34CE4C8 Offset: 0x34CE4C8 VA: 0x34CE4C8
	public void .ctor() { }

	// RVA: 0x34CE550 Offset: 0x34CE550 VA: 0x34CE550
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34CE558 Offset: 0x34CE558 VA: 0x34CE558
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34CE560 Offset: 0x34CE560 VA: 0x34CE560
	public void <>iFixBaseProxy_OnUIOpen() { }
}
