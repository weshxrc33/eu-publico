// Dll : mscorlib.dll
// Namespace: System.IO.Enumeration
public abstract class FileSystemEnumerator<TResult> : CriticalFinalizerObject, IEnumerator<TResult>, IDisposable, IEnumerator // TypeDefIndex: 41208
{

	// Fields
	private readonly string _originalRootDirectory; // 0x0
	private readonly string _rootDirectory; // 0x0
	private readonly EnumerationOptions _options; // 0x0
	private readonly object _lock; // 0x0
	private string _currentPath; // 0x0
	private IntPtr _directoryHandle; // 0x0
	private bool _lastEntryFound; // 0x0
	private Queue<string> _pending; // 0x0
	private Interop.Sys.DirectoryEntry _entry; // 0x0
	private TResult _current; // 0x0
	private char[] _pathBuffer; // 0x0
	private byte[] _entryBuffer; // 0x0

	// Properties
	public TResult Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(string directory, EnumerationOptions options) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2EF8 Offset: 0x80A2EF8 VA: 0x80A2EF8
	|-FileSystemEnumerator<object>..ctor
	|
	|-RVA: 0x80A476C Offset: 0x80A476C VA: 0x80A476C
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private bool InternalContinueOnError(Interop.ErrorInfo info, bool ignoreNotFound = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A33E4 Offset: 0x80A33E4 VA: 0x80A33E4
	|-FileSystemEnumerator<object>.InternalContinueOnError
	|
	|-RVA: 0x80A4F28 Offset: 0x80A4F28 VA: 0x80A4F28
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.InternalContinueOnError
	*/

	// RVA: -1 Offset: -1
	private static bool IsDirectoryNotFound(Interop.ErrorInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A34EC Offset: 0x80A34EC VA: 0x80A34EC
	|-FileSystemEnumerator<object>.IsDirectoryNotFound
	|
	|-RVA: 0x80A50B4 Offset: 0x80A50B4 VA: 0x80A50B4
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.IsDirectoryNotFound
	*/

	// RVA: -1 Offset: -1
	private static bool IsAccessError(Interop.ErrorInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3508 Offset: 0x80A3508 VA: 0x80A3508
	|-FileSystemEnumerator<object>.IsAccessError
	|
	|-RVA: 0x80A50D0 Offset: 0x80A50D0 VA: 0x80A50D0
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.IsAccessError
	*/

	// RVA: -1 Offset: -1
	private IntPtr CreateDirectoryHandle(string path, bool ignoreNotFound = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3534 Offset: 0x80A3534 VA: 0x80A3534
	|-FileSystemEnumerator<object>.CreateDirectoryHandle
	|
	|-RVA: 0x80A50FC Offset: 0x80A50FC VA: 0x80A50FC
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.CreateDirectoryHandle
	*/

	// RVA: -1 Offset: -1
	private void CloseDirectoryHandle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3634 Offset: 0x80A3634 VA: 0x80A3634
	|-FileSystemEnumerator<object>.CloseDirectoryHandle
	|
	|-RVA: 0x80A5228 Offset: 0x80A5228 VA: 0x80A5228
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.CloseDirectoryHandle
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A36D4 Offset: 0x80A36D4 VA: 0x80A36D4
	|-FileSystemEnumerator<object>.MoveNext
	|
	|-RVA: 0x80A5308 Offset: 0x80A5308 VA: 0x80A5308
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void FindNextEntry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3C9C Offset: 0x80A3C9C VA: 0x80A3C9C
	|-FileSystemEnumerator<object>.FindNextEntry
	|
	|-RVA: 0x80A6034 Offset: 0x80A6034 VA: 0x80A6034
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.FindNextEntry
	*/

	// RVA: -1 Offset: -1
	private void FindNextEntry(byte* entryBufferPtr, int bufferLength) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3D20 Offset: 0x80A3D20 VA: 0x80A3D20
	|-FileSystemEnumerator<object>.FindNextEntry
	|
	|-RVA: 0x80A61A4 Offset: 0x80A61A4 VA: 0x80A61A4
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.FindNextEntry
	*/

	// RVA: -1 Offset: -1
	private bool DequeueNextDirectory() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A3F18 Offset: 0x80A3F18 VA: 0x80A3F18
	|-FileSystemEnumerator<object>.DequeueNextDirectory
	|
	|-RVA: 0x80A6440 Offset: 0x80A6440 VA: 0x80A6440
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.DequeueNextDirectory
	*/

	// RVA: -1 Offset: -1
	private void InternalDispose(bool disposing) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4030 Offset: 0x80A4030 VA: 0x80A4030
	|-FileSystemEnumerator<object>.InternalDispose
	|
	|-RVA: 0x80A6708 Offset: 0x80A6708 VA: 0x80A6708
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.InternalDispose
	*/

	// RVA: -1 Offset: -1 Slot: 9
	protected virtual bool ShouldIncludeEntry(ref FileSystemEntry entry) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4318 Offset: 0x80A4318 VA: 0x80A4318
	|-FileSystemEnumerator<object>.ShouldIncludeEntry
	|
	|-RVA: 0x80A6C28 Offset: 0x80A6C28 VA: 0x80A6C28
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.ShouldIncludeEntry
	*/

	// RVA: -1 Offset: -1 Slot: 10
	protected virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4320 Offset: 0x80A4320 VA: 0x80A4320
	|-FileSystemEnumerator<object>.ShouldRecurseIntoEntry
	|
	|-RVA: 0x80A6C30 Offset: 0x80A6C30 VA: 0x80A6C30
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.ShouldRecurseIntoEntry
	*/

	//  Slot: 11
	protected abstract TResult TransformEntry(ref FileSystemEntry entry);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.TransformEntry
	*/

	// RVA: -1 Offset: -1 Slot: 12
	protected virtual void OnDirectoryFinished(ReadOnlySpan<char> directory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4328 Offset: 0x80A4328 VA: 0x80A4328
	|-FileSystemEnumerator<object>.OnDirectoryFinished
	|
	|-RVA: 0x80A6C38 Offset: 0x80A6C38 VA: 0x80A6C38
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.OnDirectoryFinished
	*/

	// RVA: -1 Offset: -1 Slot: 13
	protected virtual bool ContinueOnError(int error) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A432C Offset: 0x80A432C VA: 0x80A432C
	|-FileSystemEnumerator<object>.ContinueOnError
	|
	|-RVA: 0x80A6C3C Offset: 0x80A6C3C VA: 0x80A6C3C
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.ContinueOnError
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TResult get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4334 Offset: 0x80A4334 VA: 0x80A4334
	|-FileSystemEnumerator<object>.get_Current
	|
	|-RVA: 0x80A6C44 Offset: 0x80A6C44 VA: 0x80A6C44
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A433C Offset: 0x80A433C VA: 0x80A433C
	|-FileSystemEnumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x80A6CD0 Offset: 0x80A6CD0 VA: 0x80A6CD0
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1
	private void DirectoryFinished() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4374 Offset: 0x80A4374 VA: 0x80A4374
	|-FileSystemEnumerator<object>.DirectoryFinished
	|
	|-RVA: 0x80A6DF0 Offset: 0x80A6DF0 VA: 0x80A6DF0
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.DirectoryFinished
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4550 Offset: 0x80A4550 VA: 0x80A4550
	|-FileSystemEnumerator<object>.Reset
	|
	|-RVA: 0x80A7040 Offset: 0x80A7040 VA: 0x80A7040
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4588 Offset: 0x80A4588 VA: 0x80A4588
	|-FileSystemEnumerator<object>.Dispose
	|
	|-RVA: 0x80A7078 Offset: 0x80A7078 VA: 0x80A7078
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 14
	protected virtual void Dispose(bool disposing) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4660 Offset: 0x80A4660 VA: 0x80A4660
	|-FileSystemEnumerator<object>.Dispose
	|
	|-RVA: 0x80A7154 Offset: 0x80A7154 VA: 0x80A7154
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A4664 Offset: 0x80A4664 VA: 0x80A4664
	|-FileSystemEnumerator<object>.Finalize
	|
	|-RVA: 0x80A7158 Offset: 0x80A7158 VA: 0x80A7158
	|-FileSystemEnumerator<__Il2CppFullySharedGenericType>.Finalize
	*/
}
