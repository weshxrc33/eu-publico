// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
public sealed class DocumentationSortingAttribute : Attribute // TypeDefIndex: 1492
{

	// Fields
	[CompilerGenerated]
	private DocumentationSortingAttribute.Level <Category>k__BackingField; // 0x10

	// Properties
	public DocumentationSortingAttribute.Level Category { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x20FA308 Offset: 0x20FA308 VA: 0x20FA308
	public DocumentationSortingAttribute.Level get_Category() { }

	[CompilerGenerated]
	// RVA: 0x20FA310 Offset: 0x20FA310 VA: 0x20FA310
	private void set_Category(DocumentationSortingAttribute.Level value) { }

	// RVA: 0x20FA318 Offset: 0x20FA318 VA: 0x20FA318
	public void .ctor(DocumentationSortingAttribute.Level category) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Level // TypeDefIndex: 1491
{

	// Fields
	public int value__; // 0x0
	public const DocumentationSortingAttribute.Level Undoc = 0;
	public const DocumentationSortingAttribute.Level API = 1;
	public const DocumentationSortingAttribute.Level UserRef = 2;
}
