// Dll : mscorlib.dll
// Namespace: System.Resources
internal sealed class RuntimeResourceSet : ResourceSet, IEnumerable // TypeDefIndex: 40951
{

	// Fields
	internal const int Version = 2;
	private Dictionary<string, ResourceLocator> _resCache; // 0x28
	private ResourceReader _defaultReader; // 0x30
	private Dictionary<string, ResourceLocator> _caseInsensitiveTable; // 0x38
	private bool _haveReadFromReader; // 0x40

	// Methods

	// RVA: 0x8A5E970 Offset: 0x8A5E970 VA: 0x8A5E970
	internal void .ctor(string fileName) { }

	// RVA: 0x8A5EC34 Offset: 0x8A5EC34 VA: 0x8A5EC34
	internal void .ctor(Stream stream) { }

	// RVA: 0x8A5ED5C Offset: 0x8A5ED5C VA: 0x8A5ED5C Slot: 6
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A5EEF0 Offset: 0x8A5EEF0 VA: 0x8A5EEF0 Slot: 7
	public override IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x8A5F01C Offset: 0x8A5F01C VA: 0x8A5F01C Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8A5EEF4 Offset: 0x8A5EEF4 VA: 0x8A5EEF4
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	// RVA: 0x8A5F020 Offset: 0x8A5F020 VA: 0x8A5F020 Slot: 8
	public override string GetString(string key) { }

	// RVA: 0x8A5FAD8 Offset: 0x8A5FAD8 VA: 0x8A5FAD8 Slot: 9
	public override string GetString(string key, bool ignoreCase) { }

	// RVA: 0x8A5FB5C Offset: 0x8A5FB5C VA: 0x8A5FB5C Slot: 10
	public override object GetObject(string key) { }

	// RVA: 0x8A5FB68 Offset: 0x8A5FB68 VA: 0x8A5FB68 Slot: 11
	public override object GetObject(string key, bool ignoreCase) { }

	// RVA: 0x8A5F0A0 Offset: 0x8A5F0A0 VA: 0x8A5F0A0
	private object GetObject(string key, bool ignoreCase, bool isString) { }

	// RVA: 0x8A60518 Offset: 0x8A60518 VA: 0x8A60518
	private object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<string, ResourceLocator> copyOfCache, bool keyInWrongCase) { }
}
