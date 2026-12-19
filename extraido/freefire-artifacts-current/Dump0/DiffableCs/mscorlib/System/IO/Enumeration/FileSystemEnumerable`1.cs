// Dll : mscorlib.dll
// Namespace: System.IO.Enumeration
public class FileSystemEnumerable<TResult> : IEnumerable<TResult>, IEnumerable // TypeDefIndex: 41199
{

	// Fields
	private FileSystemEnumerable.DelegateEnumerator<TResult> _enumerator; // 0x0
	private readonly FileSystemEnumerable.FindTransform<TResult> _transform; // 0x0
	private readonly EnumerationOptions _options; // 0x0
	private readonly string _directory; // 0x0
	[CompilerGenerated]
	private FileSystemEnumerable.FindPredicate<TResult> <ShouldIncludePredicate>k__BackingField; // 0x0
	[CompilerGenerated]
	private FileSystemEnumerable.FindPredicate<TResult> <ShouldRecursePredicate>k__BackingField; // 0x0

	// Properties
	public FileSystemEnumerable.FindPredicate<TResult> ShouldIncludePredicate { get; set; }
	public FileSystemEnumerable.FindPredicate<TResult> ShouldRecursePredicate { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(string directory, FileSystemEnumerable.FindTransform<TResult> transform, EnumerationOptions options) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A27F8 Offset: 0x80A27F8 VA: 0x80A27F8
	|-FileSystemEnumerable<object>..ctor
	|
	|-RVA: 0x80A2B34 Offset: 0x80A2B34 VA: 0x80A2B34
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>..ctor
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public FileSystemEnumerable.FindPredicate<TResult> get_ShouldIncludePredicate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2A04 Offset: 0x80A2A04 VA: 0x80A2A04
	|-FileSystemEnumerable<object>.get_ShouldIncludePredicate
	|
	|-RVA: 0x80A2D68 Offset: 0x80A2D68 VA: 0x80A2D68
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>.get_ShouldIncludePredicate
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void set_ShouldIncludePredicate(FileSystemEnumerable.FindPredicate<TResult> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2A0C Offset: 0x80A2A0C VA: 0x80A2A0C
	|-FileSystemEnumerable<object>.set_ShouldIncludePredicate
	|
	|-RVA: 0x80A2D70 Offset: 0x80A2D70 VA: 0x80A2D70
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>.set_ShouldIncludePredicate
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public FileSystemEnumerable.FindPredicate<TResult> get_ShouldRecursePredicate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2A14 Offset: 0x80A2A14 VA: 0x80A2A14
	|-FileSystemEnumerable<object>.get_ShouldRecursePredicate
	|
	|-RVA: 0x80A2D78 Offset: 0x80A2D78 VA: 0x80A2D78
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>.get_ShouldRecursePredicate
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<TResult> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2A1C Offset: 0x80A2A1C VA: 0x80A2A1C
	|-FileSystemEnumerable<object>.GetEnumerator
	|
	|-RVA: 0x80A2D80 Offset: 0x80A2D80 VA: 0x80A2D80
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A2AF4 Offset: 0x80A2AF4 VA: 0x80A2AF4
	|-FileSystemEnumerable<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80A2E7C Offset: 0x80A2E7C VA: 0x80A2E7C
	|-FileSystemEnumerable<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : mscorlib.dll
// Namespace: 
public sealed class FindPredicate<TResult> : MulticastDelegate // TypeDefIndex: 41196
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A72D8 Offset: 0x80A72D8 VA: 0x80A72D8
	|-FileSystemEnumerable.FindPredicate<object>..ctor
	|
	|-RVA: 0x80A7428 Offset: 0x80A7428 VA: 0x80A7428
	|-FileSystemEnumerable.FindPredicate<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual bool Invoke(ref FileSystemEntry entry);
	/* GenericInstMethod :
	|
	|-RVA: 0x80A738C Offset: 0x80A738C VA: 0x80A738C
	|-FileSystemEnumerable.FindPredicate<object>.Invoke
	|
	|-RVA: 0x80A74DC Offset: 0x80A74DC VA: 0x80A74DC
	|-FileSystemEnumerable.FindPredicate<__Il2CppFullySharedGenericType>.Invoke
	*/
}

// Dll : mscorlib.dll
// Namespace: 
public sealed class FindTransform<TResult> : MulticastDelegate // TypeDefIndex: 41197
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A7578 Offset: 0x80A7578 VA: 0x80A7578
	|-FileSystemEnumerable.FindTransform<object>..ctor
	|
	|-RVA: 0x80A784C Offset: 0x80A784C VA: 0x80A784C
	|-FileSystemEnumerable.FindTransform<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TResult Invoke(ref FileSystemEntry entry);
	/* GenericInstMethod :
	|
	|-RVA: 0x80A762C Offset: 0x80A762C VA: 0x80A762C
	|-FileSystemEnumerable.FindTransform<object>.Invoke
	|
	|-RVA: 0x80A7904 Offset: 0x80A7904 VA: 0x80A7904
	|-FileSystemEnumerable.FindTransform<__Il2CppFullySharedGenericType>.Invoke
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class DelegateEnumerator<TResult> : FileSystemEnumerator<TResult> // TypeDefIndex: 41198
{

	// Fields
	private readonly FileSystemEnumerable<TResult> _enumerable; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(FileSystemEnumerable<TResult> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873D9D8 Offset: 0x873D9D8 VA: 0x873D9D8
	|-FileSystemEnumerable.DelegateEnumerator<object>..ctor
	|
	|-RVA: 0x873DBBC Offset: 0x873DBBC VA: 0x873DBBC
	|-FileSystemEnumerable.DelegateEnumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	protected override TResult TransformEntry(ref FileSystemEntry entry) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873DA44 Offset: 0x873DA44 VA: 0x873DA44
	|-FileSystemEnumerable.DelegateEnumerator<object>.TransformEntry
	|
	|-RVA: 0x873DCA0 Offset: 0x873DCA0 VA: 0x873DCA0
	|-FileSystemEnumerable.DelegateEnumerator<__Il2CppFullySharedGenericType>.TransformEntry
	*/

	// RVA: -1 Offset: -1 Slot: 10
	protected override bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873DA9C Offset: 0x873DA9C VA: 0x873DA9C
	|-FileSystemEnumerable.DelegateEnumerator<object>.ShouldRecurseIntoEntry
	|
	|-RVA: 0x873DE00 Offset: 0x873DE00 VA: 0x873DE00
	|-FileSystemEnumerable.DelegateEnumerator<__Il2CppFullySharedGenericType>.ShouldRecurseIntoEntry
	*/

	// RVA: -1 Offset: -1 Slot: 9
	protected override bool ShouldIncludeEntry(ref FileSystemEntry entry) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873DB2C Offset: 0x873DB2C VA: 0x873DB2C
	|-FileSystemEnumerable.DelegateEnumerator<object>.ShouldIncludeEntry
	|
	|-RVA: 0x873DF34 Offset: 0x873DF34 VA: 0x873DF34
	|-FileSystemEnumerable.DelegateEnumerator<__Il2CppFullySharedGenericType>.ShouldIncludeEntry
	*/
}
