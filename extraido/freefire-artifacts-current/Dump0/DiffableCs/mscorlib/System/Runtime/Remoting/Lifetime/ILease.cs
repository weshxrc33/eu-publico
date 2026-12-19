// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Lifetime
[ComVisible(true)]
public interface ILease // TypeDefIndex: 40619
{

	// Properties
	public abstract TimeSpan CurrentLeaseTime { get; }
	public abstract LeaseState CurrentState { get; }
	public abstract TimeSpan RenewOnCallTime { get; }

	// Methods

	//  Slot: 0
	public abstract TimeSpan get_CurrentLeaseTime();

	//  Slot: 1
	public abstract LeaseState get_CurrentState();

	//  Slot: 2
	public abstract TimeSpan get_RenewOnCallTime();

	//  Slot: 3
	public abstract TimeSpan Renew(TimeSpan renewalTime);
}
