// Dll : mscorlib.dll
// Namespace: Mono.Xml
internal class SmallXmlParser // TypeDefIndex: 39859
{

	// Fields
	private SmallXmlParser.IContentHandler handler; // 0x10
	private TextReader reader; // 0x18
	private Stack elementNames; // 0x20
	private Stack xmlSpaces; // 0x28
	private string xmlSpace; // 0x30
	private StringBuilder buffer; // 0x38
	private char[] nameBuffer; // 0x40
	private bool isWhitespace; // 0x48
	private SmallXmlParser.AttrListImpl attributes; // 0x50
	private int line; // 0x58
	private int column; // 0x5C
	private bool resetColumn; // 0x60

	// Methods

	// RVA: 0x897D590 Offset: 0x897D590 VA: 0x897D590
	public void .ctor() { }

	// RVA: 0x897D78C Offset: 0x897D78C VA: 0x897D78C
	private Exception Error(string msg) { }

	// RVA: 0x897D8D4 Offset: 0x897D8D4 VA: 0x897D8D4
	private Exception UnexpectedEndError() { }

	// RVA: 0x897DA20 Offset: 0x897DA20 VA: 0x897DA20
	private bool IsNameChar(char c, bool start) { }

	// RVA: 0x897DB20 Offset: 0x897DB20 VA: 0x897DB20
	private bool IsWhitespace(int c) { }

	// RVA: 0x897DB3C Offset: 0x897DB3C VA: 0x897DB3C
	public void SkipWhitespaces() { }

	// RVA: 0x897DCF0 Offset: 0x897DCF0 VA: 0x897DCF0
	private void HandleWhitespaces() { }

	// RVA: 0x897DB44 Offset: 0x897DB44 VA: 0x897DB44
	public void SkipWhitespaces(bool expected) { }

	// RVA: 0x897DEA8 Offset: 0x897DEA8 VA: 0x897DEA8
	private int Peek() { }

	// RVA: 0x897DE2C Offset: 0x897DE2C VA: 0x897DE2C
	private int Read() { }

	// RVA: 0x897DEE0 Offset: 0x897DEE0 VA: 0x897DEE0
	public void Expect(int c) { }

	// RVA: 0x897E000 Offset: 0x897E000 VA: 0x897E000
	private string ReadUntil(char until, bool handleReferences) { }

	// RVA: 0x897E3BC Offset: 0x897E3BC VA: 0x897E3BC
	public string ReadName() { }

	// RVA: 0x897E74C Offset: 0x897E74C VA: 0x897E74C
	public void Parse(TextReader input, SmallXmlParser.IContentHandler handler) { }

	// RVA: 0x897F524 Offset: 0x897F524 VA: 0x897F524
	private void Cleanup() { }

	// RVA: 0x897E968 Offset: 0x897E968 VA: 0x897E968
	public void ReadContent() { }

	// RVA: 0x897F368 Offset: 0x897F368 VA: 0x897F368
	private void HandleBufferedContent() { }

	// RVA: 0x897FB6C Offset: 0x897FB6C VA: 0x897FB6C
	private void ReadCharacters() { }

	// RVA: 0x897E15C Offset: 0x897E15C VA: 0x897E15C
	private void ReadReference() { }

	// RVA: 0x897FCC0 Offset: 0x897FCC0 VA: 0x897FCC0
	private int ReadCharacterReference() { }

	// RVA: 0x897F990 Offset: 0x897F990 VA: 0x897F990
	private void ReadAttribute(SmallXmlParser.AttrListImpl a) { }

	// RVA: 0x897F68C Offset: 0x897F68C VA: 0x897F68C
	private void ReadCDATASection() { }

	// RVA: 0x897F800 Offset: 0x897F800 VA: 0x897F800
	private void ReadComment() { }
}

// Dll : mscorlib.dll
// Namespace: 
public interface IContentHandler // TypeDefIndex: 39856
{

	// Methods

	//  Slot: 0
	public abstract void OnStartParsing(SmallXmlParser parser);

	//  Slot: 1
	public abstract void OnEndParsing(SmallXmlParser parser);

	//  Slot: 2
	public abstract void OnStartElement(string name, SmallXmlParser.IAttrList attrs);

	//  Slot: 3
	public abstract void OnEndElement(string name);

	//  Slot: 4
	public abstract void OnProcessingInstruction(string name, string text);

	//  Slot: 5
	public abstract void OnChars(string text);

	//  Slot: 6
	public abstract void OnIgnorableWhitespace(string text);
}

// Dll : mscorlib.dll
// Namespace: 
public interface IAttrList // TypeDefIndex: 39857
{

	// Properties
	public abstract string[] Names { get; }
	public abstract string[] Values { get; }

	// Methods

	//  Slot: 0
	public abstract string GetValue(int i);

	//  Slot: 1
	public abstract string GetValue(string name);

	//  Slot: 2
	public abstract string[] get_Names();

	//  Slot: 3
	public abstract string[] get_Values();
}

// Dll : mscorlib.dll
// Namespace: 
private class AttrListImpl : SmallXmlParser.IAttrList // TypeDefIndex: 39858
{

	// Fields
	private List<string> attrNames; // 0x10
	private List<string> attrValues; // 0x18

	// Properties
	public string[] Names { get; }
	public string[] Values { get; }

	// Methods

	// RVA: 0x8980040 Offset: 0x8980040 VA: 0x8980040 Slot: 4
	public string GetValue(int i) { }

	// RVA: 0x89800A4 Offset: 0x89800A4 VA: 0x89800A4 Slot: 5
	public string GetValue(string name) { }

	// RVA: 0x8980168 Offset: 0x8980168 VA: 0x8980168 Slot: 6
	public string[] get_Names() { }

	// RVA: 0x89801BC Offset: 0x89801BC VA: 0x89801BC Slot: 7
	public string[] get_Values() { }

	// RVA: 0x897F5EC Offset: 0x897F5EC VA: 0x897F5EC
	internal void Clear() { }

	// RVA: 0x897FEF0 Offset: 0x897FEF0 VA: 0x897FEF0
	internal void Add(string name, string value) { }

	// RVA: 0x897D6DC Offset: 0x897D6DC VA: 0x897D6DC
	public void .ctor() { }
}
