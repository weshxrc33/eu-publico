// Dll : mscorlib.dll
// Namespace: System.Collections.Concurrent
[EventSource(Name = "System.Collections.Concurrent.ConcurrentCollectionsEventSource", Guid = "35167F8E-49B2-4b96-AB86-435B59336B5E")]
internal sealed class CDSCollectionETWBCLProvider : EventSource // TypeDefIndex: 41340
{

	// Fields
	public static CDSCollectionETWBCLProvider Log; // 0x0

	// Methods

	// RVA: 0x8B35A04 Offset: 0x8B35A04 VA: 0x8B35A04
	private void .ctor() { }

	[Event(3, )]
	// RVA: 0x8B35A0C Offset: 0x8B35A0C VA: 0x8B35A0C
	public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets) { }

	// RVA: 0x8B35A5C Offset: 0x8B35A5C VA: 0x8B35A5C
	private static void .cctor() { }
}
