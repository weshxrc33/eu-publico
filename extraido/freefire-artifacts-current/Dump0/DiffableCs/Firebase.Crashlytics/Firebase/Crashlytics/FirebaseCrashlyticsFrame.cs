// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
public class FirebaseCrashlyticsFrame : IDisposable // TypeDefIndex: 44269
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public string library { get; set; }
	public string symbol { get; set; }
	public string fileName { get; set; }
	public string lineNumber { get; set; }

	// Methods

	// RVA: 0x7833F34 Offset: 0x7833F34 VA: 0x7833F34
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7833D7C Offset: 0x7833D7C VA: 0x7833D7C
	internal static HandleRef getCPtr(FirebaseCrashlyticsFrame obj) { }

	// RVA: 0x7834E28 Offset: 0x7834E28 VA: 0x7834E28
	internal static HandleRef swigRelease(FirebaseCrashlyticsFrame obj) { }

	// RVA: 0x7834FD8 Offset: 0x7834FD8 VA: 0x7834FD8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7834F40 Offset: 0x7834F40 VA: 0x7834F40 Slot: 4
	public void Dispose() { }

	// RVA: 0x7835084 Offset: 0x7835084 VA: 0x7835084 Slot: 5
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x783525C Offset: 0x783525C VA: 0x783525C
	public void set_library(string value) { }

	// RVA: 0x783537C Offset: 0x783537C VA: 0x783537C
	public string get_library() { }

	// RVA: 0x7835498 Offset: 0x7835498 VA: 0x7835498
	public void set_symbol(string value) { }

	// RVA: 0x78355B8 Offset: 0x78355B8 VA: 0x78355B8
	public string get_symbol() { }

	// RVA: 0x78356D4 Offset: 0x78356D4 VA: 0x78356D4
	public void set_fileName(string value) { }

	// RVA: 0x78357F4 Offset: 0x78357F4 VA: 0x78357F4
	public string get_fileName() { }

	// RVA: 0x7835910 Offset: 0x7835910 VA: 0x7835910
	public void set_lineNumber(string value) { }

	// RVA: 0x7835A30 Offset: 0x7835A30 VA: 0x7835A30
	public string get_lineNumber() { }

	// RVA: 0x7835B4C Offset: 0x7835B4C VA: 0x7835B4C
	public void .ctor() { }
}
