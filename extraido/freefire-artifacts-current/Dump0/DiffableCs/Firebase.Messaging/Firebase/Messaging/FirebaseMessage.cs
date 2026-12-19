// Dll : Firebase.Messaging.dll
// Namespace: Firebase.Messaging
public sealed class FirebaseMessage : IDisposable // TypeDefIndex: 44507
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	private static DateTime UnixEpochUtc; // 0x0

	// Properties
	public FirebaseNotification Notification { get; }
	public IDictionary<string, string> Data { get; }
	public string MessageId { get; }
	public bool NotificationOpened { get; }

	// Methods

	// RVA: 0x7839B40 Offset: 0x7839B40 VA: 0x7839B40
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7839BAC Offset: 0x7839BAC VA: 0x7839BAC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7839E10 Offset: 0x7839E10 VA: 0x7839E10 Slot: 4
	public void Dispose() { }

	// RVA: 0x7839C40 Offset: 0x7839C40 VA: 0x7839C40
	public void Dispose(bool disposing) { }

	// RVA: 0x7839EB8 Offset: 0x7839EB8 VA: 0x7839EB8
	public FirebaseNotification get_Notification() { }

	// RVA: 0x783A0AC Offset: 0x783A0AC VA: 0x783A0AC
	public IDictionary<string, string> get_Data() { }

	// RVA: 0x783A1E4 Offset: 0x783A1E4 VA: 0x783A1E4
	public string get_MessageId() { }

	// RVA: 0x783A300 Offset: 0x783A300 VA: 0x783A300
	public bool get_NotificationOpened() { }

	// RVA: 0x783A434 Offset: 0x783A434 VA: 0x783A434
	private static void .cctor() { }
}
