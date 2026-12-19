// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class FirebaseCrashlyticsInternal : IDisposable // TypeDefIndex: 44270
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	internal bool IsDisposed { get; }

	// Methods

	// RVA: 0x7835C60 Offset: 0x7835C60 VA: 0x7835C60
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7835CCC Offset: 0x7835CCC VA: 0x7835CCC
	internal static HandleRef getCPtr(FirebaseCrashlyticsInternal obj) { }

	// RVA: 0x7835D14 Offset: 0x7835D14 VA: 0x7835D14
	internal static HandleRef swigRelease(FirebaseCrashlyticsInternal obj) { }

	// RVA: 0x7835EC4 Offset: 0x7835EC4 VA: 0x7835EC4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7835E2C Offset: 0x7835E2C VA: 0x7835E2C Slot: 4
	public void Dispose() { }

	// RVA: 0x7835F70 Offset: 0x7835F70 VA: 0x7835F70 Slot: 5
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x78360E4 Offset: 0x78360E4 VA: 0x78360E4
	internal bool get_IsDisposed() { }

	// RVA: 0x78360F4 Offset: 0x78360F4 VA: 0x78360F4
	internal static FirebaseCrashlyticsInternal GetInstance(FirebaseApp app, out InitResult init_result_out) { }

	// RVA: 0x7836310 Offset: 0x7836310 VA: 0x7836310
	internal static FirebaseCrashlyticsInternal GetInstance(FirebaseApp app) { }

	// RVA: 0x78364A8 Offset: 0x78364A8 VA: 0x78364A8
	public void Log(string message) { }

	// RVA: 0x78365C8 Offset: 0x78365C8 VA: 0x78365C8
	public void SetCustomKey(string key, string value) { }

	// RVA: 0x7836730 Offset: 0x7836730 VA: 0x7836730
	public void SetUserId(string id) { }

	// RVA: 0x7836850 Offset: 0x7836850 VA: 0x7836850
	public void LogException(string name, string reason, StackFrames frames) { }

	// RVA: 0x7836A0C Offset: 0x7836A0C VA: 0x7836A0C
	public void LogExceptionAsFatal(string name, string reason, StackFrames frames) { }

	// RVA: 0x7836BC8 Offset: 0x7836BC8 VA: 0x7836BC8
	public bool IsCrashlyticsCollectionEnabled() { }

	// RVA: 0x7836CFC Offset: 0x7836CFC VA: 0x7836CFC
	public void SetCrashlyticsCollectionEnabled(bool enabled) { }
}
