// Dll : Assembly-CSharp-firstpass.dll
// Namespace: SharpJson
internal class Lexer // TypeDefIndex: 41836
{

	// Fields
	[CompilerGenerated]
	private int <lineNumber>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <parseNumbersAsFloat>k__BackingField; // 0x14
	private char[] json; // 0x18
	private int index; // 0x20
	private bool success; // 0x24
	private char[] stringBuffer; // 0x28

	// Properties
	public bool hasError { get; }
	public int lineNumber { get; set; }
	public bool parseNumbersAsFloat { get; set; }

	// Methods

	// RVA: 0x1405118 Offset: 0x1405118 VA: 0x1405118
	public bool get_hasError() { }

	[CompilerGenerated]
	// RVA: 0x1405128 Offset: 0x1405128 VA: 0x1405128
	public int get_lineNumber() { }

	[CompilerGenerated]
	// RVA: 0x1405130 Offset: 0x1405130 VA: 0x1405130
	private void set_lineNumber(int value) { }

	[CompilerGenerated]
	// RVA: 0x1405138 Offset: 0x1405138 VA: 0x1405138
	public bool get_parseNumbersAsFloat() { }

	[CompilerGenerated]
	// RVA: 0x1405140 Offset: 0x1405140 VA: 0x1405140
	public void set_parseNumbersAsFloat(bool value) { }

	// RVA: 0x1405148 Offset: 0x1405148 VA: 0x1405148
	public void .ctor(string text) { }

	// RVA: 0x14051FC Offset: 0x14051FC VA: 0x14051FC
	public void Reset() { }

	// RVA: 0x1405210 Offset: 0x1405210 VA: 0x1405210
	public string ParseString() { }

	// RVA: 0x1405758 Offset: 0x1405758 VA: 0x1405758
	private string GetNumberString() { }

	// RVA: 0x14058D0 Offset: 0x14058D0 VA: 0x14058D0
	public float ParseFloatNumber() { }

	// RVA: 0x1405A24 Offset: 0x1405A24 VA: 0x1405A24
	public double ParseDoubleNumber() { }

	// RVA: 0x1405828 Offset: 0x1405828 VA: 0x1405828
	private int GetLastIndexOfNumber(int index) { }

	// RVA: 0x1405678 Offset: 0x1405678 VA: 0x1405678
	private void SkipWhiteSpaces() { }

	// RVA: 0x1405B78 Offset: 0x1405B78 VA: 0x1405B78
	public Lexer.Token LookAhead() { }

	// RVA: 0x1405DF8 Offset: 0x1405DF8 VA: 0x1405DF8
	public Lexer.Token NextToken() { }

	// RVA: 0x1405BB4 Offset: 0x1405BB4 VA: 0x1405BB4
	private static Lexer.Token NextToken(char[] json, ref int index) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Token // TypeDefIndex: 41835
{

	// Fields
	public int value__; // 0x0
	public const Lexer.Token None = 0;
	public const Lexer.Token Null = 1;
	public const Lexer.Token True = 2;
	public const Lexer.Token False = 3;
	public const Lexer.Token Colon = 4;
	public const Lexer.Token Comma = 5;
	public const Lexer.Token String = 6;
	public const Lexer.Token Number = 7;
	public const Lexer.Token CurlyOpen = 8;
	public const Lexer.Token CurlyClose = 9;
	public const Lexer.Token SquaredOpen = 10;
	public const Lexer.Token SquaredClose = 11;
}
