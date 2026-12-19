// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudReviveNotifyController : UIBaseController, IScheduledNotification // TypeDefIndex: 21934
{

	// Fields
	public const int WL26_GPReviveCardID = -11;
	private UIHudReviveNotifyView m_View; // 0xB0
	private UIHudSFRoleplayReviveNotifySummonerNodeController m_SummonerNode; // 0xB8
	private GameObject m_IIVIcon; // 0xC0
	private GameObject m_EnergyDeviceIcon; // 0xC8
	private bool m_IsNIP26ExtraReviveOpen; // 0xD0
	private ResourceID m_NIP26BackgroundResourceID; // 0xD4
	private bool m_IsWL26_GPReviveIconSet; // 0xD8

	// Methods

	// RVA: 0x386B16C Offset: 0x386B16C VA: 0x386B16C
	public static ResourceID GetResourceID() { }

	// RVA: 0x386B218 Offset: 0x386B218 VA: 0x386B218 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x386B54C Offset: 0x386B54C VA: 0x386B54C
	private void SetNIP26Background(UISprite sprite) { }

	// RVA: 0x386B630 Offset: 0x386B630 VA: 0x386B630 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x386C15C Offset: 0x386C15C VA: 0x386C15C Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x386B7BC Offset: 0x386B7BC VA: 0x386B7BC
	private void SetData(int reviveCardID, string useRevivePlayerName, string customKey = "") { }

	// RVA: 0x386B740 Offset: 0x386B740 VA: 0x386B740
	public void RefreshRootView(bool isShow) { }

	// RVA: 0x386C1DC Offset: 0x386C1DC VA: 0x386C1DC
	private static EReviveType GetReviveType(int reviveCardID) { }

	// RVA: 0x386C3B0 Offset: 0x386C3B0 VA: 0x386C3B0
	public static bool IsShowReviveTips(int reviveCardID) { }

	// RVA: 0x386C414 Offset: 0x386C414 VA: 0x386C414
	public void .ctor() { }

	// RVA: 0x386C49C Offset: 0x386C49C VA: 0x386C49C
	public void <>iFixBaseProxy_OnUIInit() { }
}
