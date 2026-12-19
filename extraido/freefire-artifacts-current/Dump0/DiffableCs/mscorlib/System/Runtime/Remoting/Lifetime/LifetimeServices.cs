// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Lifetime
[ComVisible(true)]
public sealed class LifetimeServices // TypeDefIndex: 40626
{

	// Fields
	private static TimeSpan _leaseManagerPollTime; // 0x0
	private static TimeSpan _leaseTime; // 0x8
	private static TimeSpan _renewOnCallTime; // 0x10
	private static TimeSpan _sponsorshipTimeout; // 0x18
	private static LeaseManager _leaseManager; // 0x20

	// Properties
	public static TimeSpan LeaseManagerPollTime { get; set; }
	public static TimeSpan LeaseTime { get; set; }
	public static TimeSpan RenewOnCallTime { get; set; }
	public static TimeSpan SponsorshipTimeout { get; set; }

	// Methods

	// RVA: 0x8A1123C Offset: 0x8A1123C VA: 0x8A1123C
	private static void .cctor() { }

	// RVA: 0x8A1139C Offset: 0x8A1139C VA: 0x8A1139C
	public static TimeSpan get_LeaseManagerPollTime() { }

	// RVA: 0x8A11418 Offset: 0x8A11418 VA: 0x8A11418
	public static void set_LeaseManagerPollTime(TimeSpan value) { }

	// RVA: 0x8A114AC Offset: 0x8A114AC VA: 0x8A114AC
	public static TimeSpan get_LeaseTime() { }

	// RVA: 0x8A11528 Offset: 0x8A11528 VA: 0x8A11528
	public static void set_LeaseTime(TimeSpan value) { }

	// RVA: 0x8A115B4 Offset: 0x8A115B4 VA: 0x8A115B4
	public static TimeSpan get_RenewOnCallTime() { }

	// RVA: 0x8A11630 Offset: 0x8A11630 VA: 0x8A11630
	public static void set_RenewOnCallTime(TimeSpan value) { }

	// RVA: 0x8A116BC Offset: 0x8A116BC VA: 0x8A116BC
	public static TimeSpan get_SponsorshipTimeout() { }

	// RVA: 0x8A11738 Offset: 0x8A11738 VA: 0x8A11738
	public static void set_SponsorshipTimeout(TimeSpan value) { }

	// RVA: 0x8A117C4 Offset: 0x8A117C4 VA: 0x8A117C4
	internal static void TrackLifetime(ServerIdentity identity) { }
}
