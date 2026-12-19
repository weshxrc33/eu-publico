// Dll : Assembly-CSharp.dll
// Namespace: AFMiniJSON
public static class Json // TypeDefIndex: 1541
{

	// Methods

	// RVA: 0x2108D64 Offset: 0x2108D64 VA: 0x2108D64
	public static object Deserialize(string json) { }

	// RVA: 0x2109C64 Offset: 0x2109C64 VA: 0x2109C64
	public static string Serialize(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Parser : IDisposable // TypeDefIndex: 1539
{

	// Fields
	private const string WORD_BREAK = "{}[],:\"";
	private StringReader json; // 0x10

	// Properties
	private char PeekChar { get; }
	private char NextChar { get; }
	private string NextWord { get; }
	private Json.Parser.TOKEN NextToken { get; }

	// Methods

	// RVA: 0x210B394 Offset: 0x210B394 VA: 0x210B394
	public static bool IsWordBreak(char c) { }

	// RVA: 0x210B464 Offset: 0x210B464 VA: 0x210B464
	private void .ctor(string jsonString) { }

	// RVA: 0x210B0E8 Offset: 0x210B0E8 VA: 0x210B0E8
	public static object Parse(string jsonString) { }

	// RVA: 0x210B50C Offset: 0x210B50C VA: 0x210B50C Slot: 4
	public void Dispose() { }

	// RVA: 0x210B548 Offset: 0x210B548 VA: 0x210B548
	private Dictionary<string, object> ParseObject() { }

	// RVA: 0x210BF20 Offset: 0x210BF20 VA: 0x210BF20
	private List<object> ParseArray() { }

	// RVA: 0x210B4E4 Offset: 0x210B4E4 VA: 0x210B4E4
	private object ParseValue() { }

	// RVA: 0x210C0A0 Offset: 0x210C0A0 VA: 0x210C0A0
	private object ParseByToken(Json.Parser.TOKEN token) { }

	// RVA: 0x210B9E0 Offset: 0x210B9E0 VA: 0x210B9E0
	private string ParseString() { }

	// RVA: 0x210C1C8 Offset: 0x210C1C8 VA: 0x210C1C8
	private object ParseNumber() { }

	// RVA: 0x210C584 Offset: 0x210C584 VA: 0x210C584
	private void EatWhitespace() { }

	// RVA: 0x210C6D4 Offset: 0x210C6D4 VA: 0x210C6D4
	private char get_PeekChar() { }

	// RVA: 0x210C2B0 Offset: 0x210C2B0 VA: 0x210C2B0
	private char get_NextChar() { }

	// RVA: 0x210C348 Offset: 0x210C348 VA: 0x210C348
	private string get_NextWord() { }

	// RVA: 0x210B700 Offset: 0x210B700 VA: 0x210B700
	private Json.Parser.TOKEN get_NextToken() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TOKEN // TypeDefIndex: 1538
{

	// Fields
	public int value__; // 0x0
	public const Json.Parser.TOKEN NONE = 0;
	public const Json.Parser.TOKEN CURLY_OPEN = 1;
	public const Json.Parser.TOKEN CURLY_CLOSE = 2;
	public const Json.Parser.TOKEN SQUARED_OPEN = 3;
	public const Json.Parser.TOKEN SQUARED_CLOSE = 4;
	public const Json.Parser.TOKEN COLON = 5;
	public const Json.Parser.TOKEN COMMA = 6;
	public const Json.Parser.TOKEN STRING = 7;
	public const Json.Parser.TOKEN NUMBER = 8;
	public const Json.Parser.TOKEN TRUE = 9;
	public const Json.Parser.TOKEN FALSE = 10;
	public const Json.Parser.TOKEN NULL = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Serializer // TypeDefIndex: 1540
{

	// Fields
	private StringBuilder builder; // 0x10

	// Methods

	// RVA: 0x210C76C Offset: 0x210C76C VA: 0x210C76C
	private void .ctor() { }

	// RVA: 0x210B2B4 Offset: 0x210B2B4 VA: 0x210B2B4
	public static string Serialize(object obj) { }

	// RVA: 0x210C7E4 Offset: 0x210C7E4 VA: 0x210C7E4
	private void SerializeValue(object value) { }

	// RVA: 0x210D054 Offset: 0x210D054 VA: 0x210D054
	private void SerializeObject(IDictionary obj) { }

	// RVA: 0x210CCDC Offset: 0x210CCDC VA: 0x210CCDC
	private void SerializeArray(IList anArray) { }

	// RVA: 0x210CA08 Offset: 0x210CA08 VA: 0x210CA08
	private void SerializeString(string str) { }

	// RVA: 0x210D528 Offset: 0x210D528 VA: 0x210D528
	private void SerializeOther(object value) { }
}
