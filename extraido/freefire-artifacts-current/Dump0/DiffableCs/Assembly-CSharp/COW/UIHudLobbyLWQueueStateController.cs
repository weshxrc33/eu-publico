// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyLWQueueStateController : UIBaseController // TypeDefIndex: 17437
{

	// Fields
	private UIHudLobbyLWQueueStateView m_View; // 0xB0
	private byte m_ZoneIndex; // 0xB8
	private ELobbyLWQueueState m_State; // 0xBC

	// Properties
	public ELobbyLWQueueState State { get; }

	// Methods

	// RVA: 0x22586AC Offset: 0x22586AC VA: 0x22586AC
	public ELobbyLWQueueState get_State() { }

	// RVA: 0x2258704 Offset: 0x2258704 VA: 0x2258704
	public static ResourceID GetResourceID() { }

	// RVA: 0x22587B8 Offset: 0x22587B8 VA: 0x22587B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22589EC Offset: 0x22589EC VA: 0x22589EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2258A50 Offset: 0x2258A50 VA: 0x2258A50
	public void RefreshQueueState(byte zoneIndex, int queuePosition, bool isDefender) { }

	// RVA: 0x2258C4C Offset: 0x2258C4C VA: 0x2258C4C
	public void SetTeleportingState(byte zoneIndex) { }

	// RVA: 0x2258BC8 Offset: 0x2258BC8 VA: 0x2258BC8
	private void SetState(ELobbyLWQueueState state, int queuePosition) { }

	// RVA: 0x2258D00 Offset: 0x2258D00 VA: 0x2258D00
	private void RefreshStatus() { }

	// RVA: 0x2259080 Offset: 0x2259080 VA: 0x2259080
	private void RefreshQueueNumber(int queuePosition) { }

	// RVA: 0x22591B8 Offset: 0x22591B8 VA: 0x22591B8
	private void OnBtnLeaveClick() { }

	// RVA: 0x22593B0 Offset: 0x22593B0 VA: 0x22593B0
	public void .ctor() { }

	// RVA: 0x2259438 Offset: 0x2259438 VA: 0x2259438
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2259440 Offset: 0x2259440 VA: 0x2259440
	public void <>iFixBaseProxy_OnUIDestory() { }
}
