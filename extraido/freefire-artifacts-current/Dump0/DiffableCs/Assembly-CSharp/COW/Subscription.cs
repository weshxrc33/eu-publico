// Dll : Assembly-CSharp.dll
// Namespace: COW
public class Subscription // TypeDefIndex: 24572
{

	// Fields
	private int _LastPaymentTime; // 0x10
	private int _NextPaymentTime; // 0x14
	private SubscriptionPeriod _Period; // 0x18
	private long _GracePeriodExpiryTime; // 0x20
	private long _OnHoldSince; // 0x28
	public SubscriptionStatus Status; // 0x30
	public const string PAYMENT_TIME_FORMAT_TO_MINS = "yyyy-MM-dd H:mm";
	public const string PAYMENT_TIME_FORMAT_TO_DATE = "yyyy-MM-dd";
	public const int TEST_RENEWAL_INTERVAL_SECS = 300;

	// Properties
	public int LastPaymentTime { get; set; }
	public SubscriptionPeriod Period { get; set; }
	public int NextPaymentTime { get; }
	public long GracePeriodExpiryTime { get; }
	public bool IsInGracePeriod { get; }
	public long OnHoldSince { get; }
	public bool IsOnHold { get; }

	// Methods

	// RVA: 0x4456850 Offset: 0x4456850 VA: 0x4456850
	private void _UpdateNextPaymentTime() { }

	// RVA: 0x4456D6C Offset: 0x4456D6C VA: 0x4456D6C
	public int get_LastPaymentTime() { }

	// RVA: 0x4456DC4 Offset: 0x4456DC4 VA: 0x4456DC4
	public void set_LastPaymentTime(int value) { }

	// RVA: 0x4456D14 Offset: 0x4456D14 VA: 0x4456D14
	public SubscriptionPeriod get_Period() { }

	// RVA: 0x4456E30 Offset: 0x4456E30 VA: 0x4456E30
	public void set_Period(SubscriptionPeriod value) { }

	// RVA: 0x4456E94 Offset: 0x4456E94 VA: 0x4456E94
	public static Subscription _(SDKIAP.Subscription subscription) { }

	// RVA: 0x4456C74 Offset: 0x4456C74 VA: 0x4456C74
	public bool HasLastPaymentTime() { }

	// RVA: 0x4456F78 Offset: 0x4456F78 VA: 0x4456F78
	public bool HasNextPaymentTime() { }

	// RVA: 0x4457028 Offset: 0x4457028 VA: 0x4457028
	public int get_NextPaymentTime() { }

	// RVA: 0x4457088 Offset: 0x4457088 VA: 0x4457088
	private Nullable<bool> PaymentOverdue() { }

	// RVA: 0x44571C0 Offset: 0x44571C0 VA: 0x44571C0
	public bool WillBegin() { }

	// RVA: 0x4457228 Offset: 0x4457228 VA: 0x4457228
	public bool WithinPeriod() { }

	// RVA: 0x445731C Offset: 0x445731C VA: 0x445731C
	public bool HasEnded() { }

	// RVA: 0x4457450 Offset: 0x4457450 VA: 0x4457450
	public bool CanSubscribe() { }

	// RVA: 0x44574C0 Offset: 0x44574C0 VA: 0x44574C0
	public bool CanUnsubscribe() { }

	// RVA: 0x445752C Offset: 0x445752C VA: 0x445752C
	public bool GotoSubscriptionManagement() { }

	// RVA: 0x4457774 Offset: 0x4457774 VA: 0x4457774
	public long get_GracePeriodExpiryTime() { }

	// RVA: 0x44577CC Offset: 0x44577CC VA: 0x44577CC
	public bool get_IsInGracePeriod() { }

	// RVA: 0x44578B8 Offset: 0x44578B8 VA: 0x44578B8
	public long get_OnHoldSince() { }

	// RVA: 0x4457918 Offset: 0x4457918 VA: 0x4457918
	public bool get_IsOnHold() { }

	// RVA: 0x4455B6C Offset: 0x4455B6C VA: 0x4455B6C
	public static string Brief(Subscription subscription) { }

	// RVA: 0x44561B4 Offset: 0x44561B4 VA: 0x44561B4
	public static string Detail(Subscription subscription) { }

	// RVA: 0x4456F70 Offset: 0x4456F70 VA: 0x4456F70
	public void .ctor() { }
}
