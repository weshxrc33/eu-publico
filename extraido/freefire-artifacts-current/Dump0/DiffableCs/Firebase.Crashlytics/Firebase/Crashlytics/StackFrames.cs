// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
[DefaultMember("Item")]
internal class StackFrames : IDisposable, IEnumerable, IEnumerable<FirebaseCrashlyticsFrame> // TypeDefIndex: 44268
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public bool IsFixedSize { get; }
	public bool IsReadOnly { get; }
	public FirebaseCrashlyticsFrame Item { get; set; }
	public int Capacity { get; set; }
	public bool IsEmpty { get; }
	public int Count { get; }
	public bool IsSynchronized { get; }

	// Methods

	// RVA: 0x7831ED4 Offset: 0x7831ED4 VA: 0x7831ED4
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7831F40 Offset: 0x7831F40 VA: 0x7831F40
	internal static HandleRef getCPtr(StackFrames obj) { }

	// RVA: 0x7831F88 Offset: 0x7831F88 VA: 0x7831F88
	internal static HandleRef swigRelease(StackFrames obj) { }

	// RVA: 0x7832138 Offset: 0x7832138 VA: 0x7832138 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x78320A0 Offset: 0x78320A0 VA: 0x78320A0 Slot: 4
	public void Dispose() { }

	// RVA: 0x78321E4 Offset: 0x78321E4 VA: 0x78321E4 Slot: 7
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x78323BC Offset: 0x78323BC VA: 0x78323BC
	public void .ctor(IEnumerable c) { }

	// RVA: 0x7832998 Offset: 0x7832998 VA: 0x7832998
	public void .ctor(IEnumerable<FirebaseCrashlyticsFrame> c) { }

	// RVA: 0x7832CCC Offset: 0x7832CCC VA: 0x7832CCC
	public bool get_IsFixedSize() { }

	// RVA: 0x7832CD4 Offset: 0x7832CD4 VA: 0x7832CD4
	public bool get_IsReadOnly() { }

	// RVA: 0x7832CDC Offset: 0x7832CDC VA: 0x7832CDC
	public FirebaseCrashlyticsFrame get_Item(int index) { }

	// RVA: 0x7832E24 Offset: 0x7832E24 VA: 0x7832E24
	public void set_Item(int index, FirebaseCrashlyticsFrame value) { }

	// RVA: 0x7832F50 Offset: 0x7832F50 VA: 0x7832F50
	public int get_Capacity() { }

	// RVA: 0x7833064 Offset: 0x7833064 VA: 0x7833064
	public void set_Capacity(int value) { }

	// RVA: 0x7833304 Offset: 0x7833304 VA: 0x7833304
	public bool get_IsEmpty() { }

	// RVA: 0x783341C Offset: 0x783341C VA: 0x783341C
	public int get_Count() { }

	// RVA: 0x7833420 Offset: 0x7833420 VA: 0x7833420
	public bool get_IsSynchronized() { }

	// RVA: 0x7833428 Offset: 0x7833428 VA: 0x7833428
	public void CopyTo(FirebaseCrashlyticsFrame[] array) { }

	// RVA: 0x78336A0 Offset: 0x78336A0 VA: 0x78336A0
	public void CopyTo(FirebaseCrashlyticsFrame[] array, int arrayIndex) { }

	// RVA: 0x7833460 Offset: 0x7833460 VA: 0x7833460
	public void CopyTo(int index, FirebaseCrashlyticsFrame[] array, int arrayIndex, int count) { }

	// RVA: 0x783382C Offset: 0x783382C VA: 0x783382C
	public FirebaseCrashlyticsFrame[] ToArray() { }

	// RVA: 0x78338B4 Offset: 0x78338B4 VA: 0x78338B4 Slot: 6
	private IEnumerator<FirebaseCrashlyticsFrame> global::System.Collections.Generic.IEnumerable<Firebase.Crashlytics.FirebaseCrashlyticsFrame>.GetEnumerator() { }

	// RVA: 0x78339C8 Offset: 0x78339C8 VA: 0x78339C8 Slot: 5
	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x7833A6C Offset: 0x7833A6C VA: 0x7833A6C
	public StackFrames.StackFramesEnumerator GetEnumerator() { }

	// RVA: 0x7832764 Offset: 0x7832764 VA: 0x7832764
	public void .ctor() { }

	// RVA: 0x7833B14 Offset: 0x7833B14 VA: 0x7833B14
	public void .ctor(StackFrames other) { }

	// RVA: 0x7833C70 Offset: 0x7833C70 VA: 0x7833C70
	public void Clear() { }

	// RVA: 0x7832874 Offset: 0x7832874 VA: 0x7832874
	public void Add(FirebaseCrashlyticsFrame x) { }

	// RVA: 0x78330E4 Offset: 0x78330E4 VA: 0x78330E4
	private uint size() { }

	// RVA: 0x7833308 Offset: 0x7833308 VA: 0x7833308
	private bool empty() { }

	// RVA: 0x7832F54 Offset: 0x7832F54 VA: 0x7832F54
	private uint capacity() { }

	// RVA: 0x78331F4 Offset: 0x78331F4 VA: 0x78331F4
	private void reserve(uint n) { }

	// RVA: 0x7833E0C Offset: 0x7833E0C VA: 0x7833E0C
	public void .ctor(int capacity) { }

	// RVA: 0x78336E4 Offset: 0x78336E4 VA: 0x78336E4
	private FirebaseCrashlyticsFrame getitemcopy(int index) { }

	// RVA: 0x7832CE0 Offset: 0x7832CE0 VA: 0x7832CE0
	private FirebaseCrashlyticsFrame getitem(int index) { }

	// RVA: 0x7832E28 Offset: 0x7832E28 VA: 0x7832E28
	private void setitem(int index, FirebaseCrashlyticsFrame val) { }

	// RVA: 0x7833FBC Offset: 0x7833FBC VA: 0x7833FBC
	public void AddRange(StackFrames values) { }

	// RVA: 0x78340EC Offset: 0x78340EC VA: 0x78340EC
	public StackFrames GetRange(int index, int count) { }

	// RVA: 0x7834278 Offset: 0x7834278 VA: 0x7834278
	public void Insert(int index, FirebaseCrashlyticsFrame x) { }

	// RVA: 0x78343B0 Offset: 0x78343B0 VA: 0x78343B0
	public void InsertRange(int index, StackFrames values) { }

	// RVA: 0x78344E8 Offset: 0x78344E8 VA: 0x78344E8
	public void RemoveAt(int index) { }

	// RVA: 0x7834604 Offset: 0x7834604 VA: 0x7834604
	public void RemoveRange(int index, int count) { }

	// RVA: 0x78346F8 Offset: 0x78346F8 VA: 0x78346F8
	public static StackFrames Repeat(FirebaseCrashlyticsFrame value, int count) { }

	// RVA: 0x78348A0 Offset: 0x78348A0 VA: 0x78348A0
	public void Reverse() { }

	// RVA: 0x78349AC Offset: 0x78349AC VA: 0x78349AC
	public void Reverse(int index, int count) { }

	// RVA: 0x7834AA0 Offset: 0x7834AA0 VA: 0x7834AA0
	public void SetRange(int index, StackFrames values) { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
public sealed class StackFramesEnumerator : IEnumerator, IEnumerator<FirebaseCrashlyticsFrame>, IDisposable // TypeDefIndex: 44267
{

	// Fields
	private StackFrames collectionRef; // 0x10
	private int currentIndex; // 0x18
	private object currentObject; // 0x20
	private int currentSize; // 0x28

	// Properties
	public FirebaseCrashlyticsFrame Current { get; }
	private object global::System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x7833958 Offset: 0x7833958 VA: 0x7833958
	public void .ctor(StackFrames collection) { }

	// RVA: 0x7834BD8 Offset: 0x7834BD8 VA: 0x7834BD8 Slot: 7
	public FirebaseCrashlyticsFrame get_Current() { }

	// RVA: 0x7834CF8 Offset: 0x7834CF8 VA: 0x7834CF8 Slot: 5
	private object global::System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x7834CFC Offset: 0x7834CFC VA: 0x7834CFC Slot: 4
	public bool MoveNext() { }

	// RVA: 0x7834D78 Offset: 0x7834D78 VA: 0x7834D78 Slot: 6
	public void Reset() { }

	// RVA: 0x7834E14 Offset: 0x7834E14 VA: 0x7834E14 Slot: 8
	public void Dispose() { }
}
