// Dll : Assembly-CSharp.dll
// Namespace: COW.RemoteNotifications
public class RemoteNotificationManager // TypeDefIndex: 32280
{

	// Fields
	private static RemoteNotificationManager _I; // 0x0
	[CompilerGenerated]
	private string <Token>k__BackingField; // 0x10
	protected List<RemoteNotificationManager.IRmtNtfObserver> _RmtNtfObserver; // 0x18

	// Properties
	public static RemoteNotificationManager I { get; }
	public virtual string Token { get; set; }

	// Methods

	// RVA: 0x55C4820 Offset: 0x55C4820 VA: 0x55C4820
	protected void .ctor() { }

	// RVA: 0x55C48AC Offset: 0x55C48AC VA: 0x55C48AC
	public static RemoteNotificationManager get_I() { }

	// RVA: 0x55C5D0C Offset: 0x55C5D0C VA: 0x55C5D0C
	protected static void _Log(string log) { }

	// RVA: 0x55C5DBC Offset: 0x55C5DBC VA: 0x55C5DBC
	protected static void _LogError(string log) { }

	// RVA: 0x55C5E6C Offset: 0x55C5E6C VA: 0x55C5E6C
	internal static void Log(string log) { }

	[CompilerGenerated]
	// RVA: 0x55C5ECC Offset: 0x55C5ECC VA: 0x55C5ECC Slot: 4
	public virtual string get_Token() { }

	[CompilerGenerated]
	// RVA: 0x55C5ED4 Offset: 0x55C5ED4 VA: 0x55C5ED4
	private void set_Token(string value) { }

	// RVA: 0x55C5EDC Offset: 0x55C5EDC VA: 0x55C5EDC
	public void RegisterObserver(RemoteNotificationManager.IRmtNtfObserver observer) { }

	// RVA: 0x55C60BC Offset: 0x55C60BC VA: 0x55C60BC
	public void UnregisterObserver(RemoteNotificationManager.IRmtNtfObserver observer) { }

	// RVA: 0x55C61A4 Offset: 0x55C61A4 VA: 0x55C61A4
	protected void NotifyObservers() { }

	// RVA: 0x55C6310 Offset: 0x55C6310 VA: 0x55C6310 Slot: 5
	public virtual void BeforeLoginSDK() { }

	// RVA: 0x55C636C Offset: 0x55C636C VA: 0x55C636C Slot: 6
	public virtual void AfterLoginSDK() { }

	// RVA: 0x55C63C8 Offset: 0x55C63C8 VA: 0x55C63C8 Slot: 7
	public virtual void BeforeLoginServer() { }

	// RVA: 0x55C6424 Offset: 0x55C6424 VA: 0x55C6424 Slot: 8
	public virtual void AfterLoginServer() { }

	// RVA: 0x55C6478 Offset: 0x55C6478 VA: 0x55C6478 Slot: 9
	public virtual void BeforeLogoutServer() { }

	// RVA: 0x55C64CC Offset: 0x55C64CC VA: 0x55C64CC Slot: 10
	public virtual void AfterLogoutServer() { }

	// RVA: 0x55C6520 Offset: 0x55C6520 VA: 0x55C6520 Slot: 11
	public virtual void BeforeLogoutSDK() { }

	// RVA: 0x55C6574 Offset: 0x55C6574 VA: 0x55C6574 Slot: 12
	public virtual void AfterLogoutSDK() { }

	// RVA: 0x55C65C8 Offset: 0x55C65C8 VA: 0x55C65C8 Slot: 13
	public virtual void BeforeChangeLanguage() { }

	// RVA: 0x55C661C Offset: 0x55C661C VA: 0x55C661C Slot: 14
	public virtual void AfterChangeLanguage() { }

	// RVA: 0x55C6670 Offset: 0x55C6670 VA: 0x55C6670 Slot: 15
	public virtual void BeforeChangeFirstTimePaid() { }

	// RVA: 0x55C66C4 Offset: 0x55C66C4 VA: 0x55C66C4 Slot: 16
	public virtual void AfterChangeFirstTimePaid() { }

	// RVA: 0x55C6718 Offset: 0x55C6718 VA: 0x55C6718 Slot: 17
	public virtual void BeforeChangeClanID() { }

	// RVA: 0x55C676C Offset: 0x55C676C VA: 0x55C676C Slot: 18
	public virtual void AfterChangeClanID() { }

	// RVA: 0x55C67C0 Offset: 0x55C67C0 VA: 0x55C67C0 Slot: 19
	public virtual void AfterChangeElitePassBadgeNumber() { }

	// RVA: 0x55C681C Offset: 0x55C681C VA: 0x55C681C Slot: 20
	public virtual void BeforeChangePlayerLevel() { }

	// RVA: 0x55C6870 Offset: 0x55C6870 VA: 0x55C6870 Slot: 21
	public virtual void AfterChangePlayerLevel() { }

	// RVA: 0x55C68C4 Offset: 0x55C68C4 VA: 0x55C68C4 Slot: 22
	public virtual void BeforeChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55C6918 Offset: 0x55C6918 VA: 0x55C6918 Slot: 23
	public virtual void AfterChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55C696C Offset: 0x55C696C VA: 0x55C696C Slot: 24
	public virtual void OnEnterGame() { }

	// RVA: 0x55C69C0 Offset: 0x55C69C0 VA: 0x55C69C0 Slot: 25
	public virtual void OnLeaveGame() { }

	// RVA: 0x55C6A14 Offset: 0x55C6A14 VA: 0x55C6A14 Slot: 26
	public virtual void CheckAndLogRecvedNtfs(bool shouldClearNtfs, out bool willClearNtfs) { }

	[CompilerGenerated]
	// RVA: 0x55C6A88 Offset: 0x55C6A88 VA: 0x55C6A88
	private void <NotifyObservers>b__15_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IRmtNtfObserver // TypeDefIndex: 32279
{

	// Methods

	//  Slot: 0
	public abstract void OnTokenReceived(string token);
}
