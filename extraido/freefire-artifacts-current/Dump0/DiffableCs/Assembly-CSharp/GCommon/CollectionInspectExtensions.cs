// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Extension]
public static class CollectionInspectExtensions // TypeDefIndex: 38710
{

	// Fields
	private const int m_CachedIndentationLevel = 4;
	private const int m_DefaultMaximumNestingLevel = 7;
	private const string m_Indentation = "    ";
	private static readonly string[] m_CachedIndentationStr; // 0x0

	// Methods

	// RVA: 0x711C5BC Offset: 0x711C5BC VA: 0x711C5BC
	private static void .cctor() { }

	// RVA: 0x711C80C Offset: 0x711C80C VA: 0x711C80C
	private static void IndentationIfNeeded(CollectionInspectExtensions.InspectionContext context, int indentSize) { }

	// RVA: 0x711C988 Offset: 0x711C988 VA: 0x711C988
	private static CollectionInspectExtensions.InspectionResult InspectObject(CollectionInspectExtensions.InspectionContext context, object obj, int indentSize) { }

	// RVA: 0x711D5F0 Offset: 0x711D5F0 VA: 0x711D5F0
	private static void InspectAsElementObject(CollectionInspectExtensions.InspectionContext context, object obj) { }

	// RVA: 0x711D12C Offset: 0x711D12C VA: 0x711D12C
	private static CollectionInspectExtensions.InspectionResult InspectEnumerable(CollectionInspectExtensions.InspectionContext context, IEnumerable enumerable, int indentSize) { }

	// RVA: 0x711CBCC Offset: 0x711CBCC VA: 0x711CBCC
	private static CollectionInspectExtensions.InspectionResult InspectDictionary(CollectionInspectExtensions.InspectionContext context, IDictionary dictionary, int indentSize) { }

	[Extension]
	// RVA: 0x711D818 Offset: 0x711D818 VA: 0x711D818
	public static string Inspect(IEnumerable enumerable, string title, bool indent = false) { }

	[Extension]
	// RVA: 0x711D85C Offset: 0x711D85C VA: 0x711D85C
	public static string Inspect(IDictionary dictionary, string title, bool indent = false) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum InspectionResult // TypeDefIndex: 38708
{

	// Fields
	public byte value__; // 0x0
	public const CollectionInspectExtensions.InspectionResult Continue = 0;
	public const CollectionInspectExtensions.InspectionResult StopWithNestingLevel = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class InspectionContext // TypeDefIndex: 38709
{

	// Fields
	public readonly int MaximumNestingLevel; // 0x10
	[CompilerGenerated]
	private bool <Inspecting>k__BackingField; // 0x14
	[CompilerGenerated]
	private bool <Indentation>k__BackingField; // 0x15
	[CompilerGenerated]
	private StringBuilder <Builder>k__BackingField; // 0x18

	// Properties
	private bool Inspecting { get; set; }
	private bool Indentation { get; set; }
	public StringBuilder Builder { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x711D8A0 Offset: 0x711D8A0 VA: 0x711D8A0
	private bool get_Inspecting() { }

	[CompilerGenerated]
	// RVA: 0x711D8A8 Offset: 0x711D8A8 VA: 0x711D8A8
	private void set_Inspecting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x711D8B0 Offset: 0x711D8B0 VA: 0x711D8B0
	private bool get_Indentation() { }

	[CompilerGenerated]
	// RVA: 0x711D8B8 Offset: 0x711D8B8 VA: 0x711D8B8
	private void set_Indentation(bool value) { }

	[CompilerGenerated]
	// RVA: 0x711D8C0 Offset: 0x711D8C0 VA: 0x711D8C0
	public StringBuilder get_Builder() { }

	[CompilerGenerated]
	// RVA: 0x711D8C8 Offset: 0x711D8C8 VA: 0x711D8C8
	private void set_Builder(StringBuilder value) { }

	// RVA: 0x711D8D0 Offset: 0x711D8D0 VA: 0x711D8D0
	public void .ctor(int maximumNestingLevel) { }

	// RVA: 0x711D73C Offset: 0x711D73C VA: 0x711D73C
	public int IncreaseIndent(int indentLevel) { }

	// RVA: 0x711D954 Offset: 0x711D954 VA: 0x711D954
	public void AppendTitle(string title) { }

	// RVA: 0x711D750 Offset: 0x711D750 VA: 0x711D750
	public void AppendNewLineIfIndentation() { }

	// RVA: 0x711D77C Offset: 0x711D77C VA: 0x711D77C
	public void AppendObjectSeparator() { }

	// RVA: 0x711D9E8 Offset: 0x711D9E8 VA: 0x711D9E8
	public void AppendSuffix(CollectionInspectExtensions.InspectionResult ret) { }

	// RVA: 0x711DAF0 Offset: 0x711DAF0 VA: 0x711DAF0
	public void Prepare(bool indent) { }

	// RVA: 0x711DB00 Offset: 0x711DB00 VA: 0x711DB00
	public string Output() { }
}
