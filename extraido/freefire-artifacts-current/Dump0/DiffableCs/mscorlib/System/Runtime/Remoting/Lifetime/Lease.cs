// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Lifetime
internal class Lease : MarshalByRefObject, ILease // TypeDefIndex: 40622
{

	// Fields
	private DateTime _leaseExpireTime; // 0x18
	private LeaseState _currentState; // 0x20
	private TimeSpan _initialLeaseTime; // 0x28
	private TimeSpan _renewOnCallTime; // 0x30
	private TimeSpan _sponsorshipTimeout; // 0x38
	private ArrayList _sponsors; // 0x40
	private Queue _renewingSponsors; // 0x48
	private Lease.RenewalDelegate _renewalDelegate; // 0x50

	// Properties
	public TimeSpan CurrentLeaseTime { get; }
	public LeaseState CurrentState { get; }
	public TimeSpan RenewOnCallTime { get; }

	// Methods

	// RVA: 0x8A0F51C Offset: 0x8A0F51C VA: 0x8A0F51C
	public void .ctor() { }

	// RVA: 0x8A0F6FC Offset: 0x8A0F6FC VA: 0x8A0F6FC Slot: 6
	public TimeSpan get_CurrentLeaseTime() { }

	// RVA: 0x8A0F770 Offset: 0x8A0F770 VA: 0x8A0F770 Slot: 7
	public LeaseState get_CurrentState() { }

	// RVA: 0x8A0F778 Offset: 0x8A0F778 VA: 0x8A0F778
	public void Activate() { }

	// RVA: 0x8A0F784 Offset: 0x8A0F784 VA: 0x8A0F784 Slot: 8
	public TimeSpan get_RenewOnCallTime() { }

	// RVA: 0x8A0F78C Offset: 0x8A0F78C VA: 0x8A0F78C Slot: 9
	public TimeSpan Renew(TimeSpan renewalTime) { }

	// RVA: 0x8A0F880 Offset: 0x8A0F880 VA: 0x8A0F880 Slot: 10
	public void Unregister(ISponsor obj) { }

	// RVA: 0x8A0FA10 Offset: 0x8A0FA10 VA: 0x8A0FA10
	internal void UpdateState() { }

	// RVA: 0x8A0FC50 Offset: 0x8A0FC50 VA: 0x8A0FC50
	private void CheckNextSponsor() { }

	// RVA: 0x8A100C4 Offset: 0x8A100C4 VA: 0x8A100C4
	private void ProcessSponsorResponse(object state, bool timedOut) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class RenewalDelegate : MulticastDelegate // TypeDefIndex: 40621
{

	// Methods

	// RVA: 0x8A0FF50 Offset: 0x8A0FF50 VA: 0x8A0FF50
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A105A4 Offset: 0x8A105A4 VA: 0x8A105A4 Slot: 13
	public virtual TimeSpan Invoke(ILease lease);

	// RVA: 0x8A10074 Offset: 0x8A10074 VA: 0x8A10074 Slot: 14
	public virtual IAsyncResult BeginInvoke(ILease lease, AsyncCallback callback, object object);

	// RVA: 0x8A102EC Offset: 0x8A102EC VA: 0x8A102EC Slot: 15
	public virtual TimeSpan EndInvoke(IAsyncResult result);
}
