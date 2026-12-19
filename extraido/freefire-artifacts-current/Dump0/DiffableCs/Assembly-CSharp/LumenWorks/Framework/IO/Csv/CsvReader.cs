// Dll : Assembly-CSharp.dll
// Namespace: LumenWorks.Framework.IO.Csv
[DefaultMember("Item")]
public class CsvReader : IEnumerable<string[]>, IEnumerable, IDisposable, IIndexString // TypeDefIndex: 1301
{

	// Fields
	public static readonly int DefaultBufferSize; // 0x0
	public const char DefaultDelimiter = ',';
	public const char DefaultQuote = '"';
	public const char DefaultEscape = '"';
	public const char DefaultComment = '#';
	private static readonly StringComparer _fieldHeaderComparer; // 0x8
	private TextReader _reader; // 0x10
	private int _bufferSize; // 0x18
	private char _comment; // 0x1C
	private char _escape; // 0x1E
	private char _delimiter; // 0x20
	private char _quote; // 0x22
	private ValueTrimmingOptions _trimmingOptions; // 0x24
	private bool _hasHeaders; // 0x28
	private ParseErrorAction _defaultParseErrorAction; // 0x2C
	private MissingFieldAction _missingFieldAction; // 0x30
	private bool _supportsMultiline; // 0x34
	private bool _skipEmptyLines; // 0x35
	private bool _initialized; // 0x36
	private string[] _fieldHeaders; // 0x38
	private Dictionary<string, int> _fieldHeaderIndexes; // 0x40
	private long _currentRecordIndex; // 0x48
	private int _nextFieldStart; // 0x50
	private int _nextFieldIndex; // 0x54
	private string[] _fields; // 0x58
	private int _fieldCount; // 0x60
	private char[] _buffer; // 0x68
	private int _bufferLength; // 0x70
	private bool _eof; // 0x74
	private bool _eol; // 0x75
	private bool _firstRecordInCache; // 0x76
	private bool _missingFieldFlag; // 0x77
	private bool _parseErrorFlag; // 0x78
	private Type _csvParseType; // 0x80
	[CompilerGenerated]
	private EventHandler<ParseErrorEventArgs> ParseError; // 0x88
	[CompilerGenerated]
	private string <DefaultHeaderName>k__BackingField; // 0x90
	private bool _isDisposed; // 0x98
	private readonly object _lock; // 0xA0
	[CompilerGenerated]
	private EventHandler Disposed; // 0xA8

	// Properties
	public char Comment { get; }
	public char Escape { get; }
	public char Delimiter { get; }
	public char Quote { get; }
	public bool HasHeaders { get; }
	public ValueTrimmingOptions TrimmingOption { get; }
	public int BufferSize { get; }
	public ParseErrorAction DefaultParseErrorAction { get; set; }
	public MissingFieldAction MissingFieldAction { get; set; }
	public bool SupportsMultiline { get; set; }
	public bool SkipEmptyLines { get; set; }
	public string DefaultHeaderName { get; set; }
	public int FieldCount { get; }
	public virtual bool EndOfStream { get; }
	public virtual long CurrentRecordIndex { get; }
	public bool MissingFieldFlag { get; }
	public bool ParseErrorFlag { get; }
	public string Item { get; }
	public string Item { get; }
	public string Item { get; }
	public virtual string Item { get; }
	[Browsable(false)]
	public bool IsDisposed { get; }

	// Methods

	// RVA: 0x1DD304C Offset: 0x1DD304C VA: 0x1DD304C
	public void .ctor(TextReader reader, bool hasHeaders, Type csvParseType) { }

	// RVA: 0x1DD3408 Offset: 0x1DD3408 VA: 0x1DD3408
	public void .ctor(TextReader reader, bool hasHeaders, int bufferSize, Type csvParseType) { }

	// RVA: 0x1DD3440 Offset: 0x1DD3440 VA: 0x1DD3440
	public void .ctor(TextReader reader, bool hasHeaders, char delimiter, Type csvParseType) { }

	// RVA: 0x1DD34FC Offset: 0x1DD34FC VA: 0x1DD34FC
	public void .ctor(TextReader reader, bool hasHeaders, char delimiter, int bufferSize, Type csvParseType) { }

	// RVA: 0x1DD3530 Offset: 0x1DD3530 VA: 0x1DD3530
	public void .ctor(TextReader reader, bool hasHeaders, char delimiter, char quote, char escape, char comment, ValueTrimmingOptions trimmingOptions, Type csvParseType) { }

	// RVA: 0x1DD30FC Offset: 0x1DD30FC VA: 0x1DD30FC
	public void .ctor(TextReader reader, bool hasHeaders, char delimiter, char quote, char escape, char comment, ValueTrimmingOptions trimmingOptions, int bufferSize, Type csvParseType) { }

	[CompilerGenerated]
	// RVA: 0x1DD3760 Offset: 0x1DD3760 VA: 0x1DD3760
	public void add_ParseError(EventHandler<ParseErrorEventArgs> value) { }

	[CompilerGenerated]
	// RVA: 0x1DD3814 Offset: 0x1DD3814 VA: 0x1DD3814
	public void remove_ParseError(EventHandler<ParseErrorEventArgs> value) { }

	// RVA: 0x1DD38C8 Offset: 0x1DD38C8 VA: 0x1DD38C8 Slot: 8
	protected virtual void OnParseError(ParseErrorEventArgs e) { }

	// RVA: 0x1DD38EC Offset: 0x1DD38EC VA: 0x1DD38EC
	public char get_Comment() { }

	// RVA: 0x1DD38F4 Offset: 0x1DD38F4 VA: 0x1DD38F4
	public char get_Escape() { }

	// RVA: 0x1DD38FC Offset: 0x1DD38FC VA: 0x1DD38FC
	public char get_Delimiter() { }

	// RVA: 0x1DD3904 Offset: 0x1DD3904 VA: 0x1DD3904
	public char get_Quote() { }

	// RVA: 0x1DD390C Offset: 0x1DD390C VA: 0x1DD390C
	public bool get_HasHeaders() { }

	// RVA: 0x1DD3914 Offset: 0x1DD3914 VA: 0x1DD3914
	public ValueTrimmingOptions get_TrimmingOption() { }

	// RVA: 0x1DD391C Offset: 0x1DD391C VA: 0x1DD391C
	public int get_BufferSize() { }

	// RVA: 0x1DD3924 Offset: 0x1DD3924 VA: 0x1DD3924
	public ParseErrorAction get_DefaultParseErrorAction() { }

	// RVA: 0x1DD392C Offset: 0x1DD392C VA: 0x1DD392C
	public void set_DefaultParseErrorAction(ParseErrorAction value) { }

	// RVA: 0x1DD3934 Offset: 0x1DD3934 VA: 0x1DD3934
	public MissingFieldAction get_MissingFieldAction() { }

	// RVA: 0x1DD393C Offset: 0x1DD393C VA: 0x1DD393C
	public void set_MissingFieldAction(MissingFieldAction value) { }

	// RVA: 0x1DD3944 Offset: 0x1DD3944 VA: 0x1DD3944
	public bool get_SupportsMultiline() { }

	// RVA: 0x1DD394C Offset: 0x1DD394C VA: 0x1DD394C
	public void set_SupportsMultiline(bool value) { }

	// RVA: 0x1DD3954 Offset: 0x1DD3954 VA: 0x1DD3954
	public bool get_SkipEmptyLines() { }

	// RVA: 0x1DD395C Offset: 0x1DD395C VA: 0x1DD395C
	public void set_SkipEmptyLines(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1DD3964 Offset: 0x1DD3964 VA: 0x1DD3964
	public string get_DefaultHeaderName() { }

	[CompilerGenerated]
	// RVA: 0x1DD396C Offset: 0x1DD396C VA: 0x1DD396C
	public void set_DefaultHeaderName(string value) { }

	// RVA: 0x1DD3974 Offset: 0x1DD3974 VA: 0x1DD3974
	public int get_FieldCount() { }

	// RVA: 0x1DD3A0C Offset: 0x1DD3A0C VA: 0x1DD3A0C Slot: 9
	public virtual bool get_EndOfStream() { }

	// RVA: 0x1DD3A14 Offset: 0x1DD3A14 VA: 0x1DD3A14
	public string[] GetFieldHeaders() { }

	// RVA: 0x1DD3B18 Offset: 0x1DD3B18 VA: 0x1DD3B18 Slot: 10
	public virtual long get_CurrentRecordIndex() { }

	// RVA: 0x1DD3B20 Offset: 0x1DD3B20 VA: 0x1DD3B20
	public bool get_MissingFieldFlag() { }

	// RVA: 0x1DD3B28 Offset: 0x1DD3B28 VA: 0x1DD3B28
	public bool get_ParseErrorFlag() { }

	// RVA: 0x1DD3B30 Offset: 0x1DD3B30 VA: 0x1DD3B30
	public string get_Item(int record, string field) { }

	// RVA: 0x1DD3E50 Offset: 0x1DD3E50 VA: 0x1DD3E50
	public string get_Item(int record, int field) { }

	// RVA: 0x1DD3C4C Offset: 0x1DD3C4C VA: 0x1DD3C4C
	public string get_Item(string field) { }

	// RVA: 0x1DD4098 Offset: 0x1DD4098 VA: 0x1DD4098 Slot: 11
	public virtual string get_Item(int field) { }

	// RVA: 0x1DD39C0 Offset: 0x1DD39C0 VA: 0x1DD39C0
	private void EnsureInitialize() { }

	// RVA: 0x1DD3F7C Offset: 0x1DD3F7C VA: 0x1DD3F7C
	public int GetFieldIndex(string header) { }

	// RVA: 0x1DD4EFC Offset: 0x1DD4EFC VA: 0x1DD4EFC
	public void CopyCurrentRecordTo(string[] array) { }

	// RVA: 0x1DD4F04 Offset: 0x1DD4F04 VA: 0x1DD4F04
	public void CopyCurrentRecordTo(string[] array, int index) { }

	// RVA: 0x1DD5210 Offset: 0x1DD5210 VA: 0x1DD5210
	public string GetCurrentRawData() { }

	// RVA: 0x1DD528C Offset: 0x1DD528C VA: 0x1DD528C
	private bool IsWhiteSpace(char c) { }

	// RVA: 0x1DD52DC Offset: 0x1DD52DC VA: 0x1DD52DC Slot: 12
	public virtual bool MoveTo(long record) { }

	// RVA: 0x1DD5394 Offset: 0x1DD5394 VA: 0x1DD5394
	private bool ParseNewLine(ref int pos) { }

	// RVA: 0x1DD56F4 Offset: 0x1DD56F4 VA: 0x1DD56F4
	private bool IsNewLine(int pos) { }

	// RVA: 0x1DD5650 Offset: 0x1DD5650 VA: 0x1DD5650
	private bool ReadBuffer() { }

	// RVA: 0x1DD40A4 Offset: 0x1DD40A4 VA: 0x1DD40A4
	private string ReadField(int field, bool initializing, bool discardValue) { }

	// RVA: 0x1DD5358 Offset: 0x1DD5358 VA: 0x1DD5358
	public bool ReadNextRecord() { }

	// RVA: 0x1DD6100 Offset: 0x1DD6100 VA: 0x1DD6100 Slot: 13
	protected virtual bool ReadNextRecord(bool onlyReadHeaders, bool skipToNextLine) { }

	// RVA: 0x1DD6654 Offset: 0x1DD6654 VA: 0x1DD6654
	private bool SkipEmptyAndCommentedLines(ref int pos) { }

	// RVA: 0x1DD6920 Offset: 0x1DD6920 VA: 0x1DD6920
	private void DoSkipEmptyAndCommentedLines(ref int pos) { }

	// RVA: 0x1DD5B58 Offset: 0x1DD5B58 VA: 0x1DD5B58
	private bool SkipWhiteSpaces(ref int pos) { }

	// RVA: 0x1DD6838 Offset: 0x1DD6838 VA: 0x1DD6838
	private bool SkipToNextLine(ref int pos) { }

	// RVA: 0x1DD5D8C Offset: 0x1DD5D8C VA: 0x1DD5D8C
	private void HandleParseError(MalformedCsvException error, ref int pos) { }

	// RVA: 0x1DD3604 Offset: 0x1DD3604 VA: 0x1DD3604
	private string GetExceptionMessage(string info) { }

	// RVA: 0x1DD5C9C Offset: 0x1DD5C9C VA: 0x1DD5C9C
	private string GetCSVParseType() { }

	// RVA: 0x1DD581C Offset: 0x1DD581C VA: 0x1DD581C
	private string HandleMissingField(string value, int fieldIndex, ref int currentPosition) { }

	// RVA: 0x1DD6B28 Offset: 0x1DD6B28 VA: 0x1DD6B28
	public CsvReader.RecordEnumerator GetEnumerator() { }

	// RVA: 0x1DD6BC8 Offset: 0x1DD6BC8 VA: 0x1DD6BC8 Slot: 4
	private IEnumerator<string[]> System.Collections.Generic.IEnumerable<System.String[]>.GetEnumerator() { }

	// RVA: 0x1DD6C4C Offset: 0x1DD6C4C VA: 0x1DD6C4C Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[CompilerGenerated]
	// RVA: 0x1DD6CD0 Offset: 0x1DD6CD0 VA: 0x1DD6CD0
	public void add_Disposed(EventHandler value) { }

	[CompilerGenerated]
	// RVA: 0x1DD6D74 Offset: 0x1DD6D74 VA: 0x1DD6D74
	public void remove_Disposed(EventHandler value) { }

	// RVA: 0x1DD6E18 Offset: 0x1DD6E18 VA: 0x1DD6E18
	public bool get_IsDisposed() { }

	// RVA: 0x1DD6E20 Offset: 0x1DD6E20 VA: 0x1DD6E20 Slot: 14
	protected virtual void OnDisposed(EventArgs e) { }

	// RVA: 0x1DD5754 Offset: 0x1DD5754 VA: 0x1DD5754
	protected void CheckDisposed() { }

	// RVA: 0x1DD6E44 Offset: 0x1DD6E44 VA: 0x1DD6E44 Slot: 6
	public void Dispose() { }

	// RVA: 0x1DD6EE8 Offset: 0x1DD6EE8 VA: 0x1DD6EE8 Slot: 15
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1DD71EC Offset: 0x1DD71EC VA: 0x1DD71EC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1DD72D8 Offset: 0x1DD72D8 VA: 0x1DD72D8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum DataReaderValidations // TypeDefIndex: 1299
{

	// Fields
	public int value__; // 0x0
	public const CsvReader.DataReaderValidations None = 0;
	public const CsvReader.DataReaderValidations IsInitialized = 1;
	public const CsvReader.DataReaderValidations IsNotClosed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct RecordEnumerator : IEnumerator<string[]>, IEnumerator, IDisposable // TypeDefIndex: 1300
{

	// Fields
	private CsvReader _reader; // 0x0
	private string[] _current; // 0x8
	private long _currentRecordIndex; // 0x10

	// Properties
	public string[] Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x1DD6B3C Offset: 0x1DD6B3C VA: 0x1DD6B3C
	public void .ctor(CsvReader reader) { }

	// RVA: 0x1DD73FC Offset: 0x1DD73FC VA: 0x1DD73FC Slot: 4
	public string[] get_Current() { }

	// RVA: 0x1DD740C Offset: 0x1DD740C VA: 0x1DD740C Slot: 6
	public bool MoveNext() { }

	// RVA: 0x1DD7584 Offset: 0x1DD7584 VA: 0x1DD7584 Slot: 8
	public void Reset() { }

	// RVA: 0x1DD7640 Offset: 0x1DD7640 VA: 0x1DD7640 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x1DD76C0 Offset: 0x1DD76C0 VA: 0x1DD76C0 Slot: 5
	public void Dispose() { }
}
