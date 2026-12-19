// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Lifetime
internal class LeaseManager // TypeDefIndex: 40623
{

	// Fields
	private ArrayList _objects; // 0x10
	private Timer _timer; // 0x18

	// Methods

	// RVA: 0x8A105B8 Offset: 0x8A105B8 VA: 0x8A105B8
	public void SetPollTime(TimeSpan timeSpan) { }

	// RVA: 0x8A106CC Offset: 0x8A106CC VA: 0x8A106CC
	public void TrackLifetime(ServerIdentity identity) { }

	// RVA: 0x8A1083C Offset: 0x8A1083C VA: 0x8A1083C
	public void StartManager() { }

	// RVA: 0x8A109D0 Offset: 0x8A109D0 VA: 0x8A109D0
	public void StopManager() { }

	// RVA: 0x8A10A10 Offset: 0x8A10A10 VA: 0x8A10A10
	public void ManageLeases(object state) { }

	// RVA: 0x8A10CF0 Offset: 0x8A10CF0 VA: 0x8A10CF0
	public void .ctor() { }
}
