// Dll : Assembly-CSharp-firstpass.dll
// Namespace: SharpJson
public class JsonDecoder // TypeDefIndex: 41837
{

	// Fields
	[CompilerGenerated]
	private string <errorMessage>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <parseNumbersAsFloat>k__BackingField; // 0x18
	private Lexer lexer; // 0x20

	// Properties
	public string errorMessage { get; set; }
	public bool parseNumbersAsFloat { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1405E20 Offset: 0x1405E20 VA: 0x1405E20
	public string get_errorMessage() { }

	[CompilerGenerated]
	// RVA: 0x1405E28 Offset: 0x1405E28 VA: 0x1405E28
	private void set_errorMessage(string value) { }

	[CompilerGenerated]
	// RVA: 0x1405E30 Offset: 0x1405E30 VA: 0x1405E30
	public bool get_parseNumbersAsFloat() { }

	[CompilerGenerated]
	// RVA: 0x1405E38 Offset: 0x1405E38 VA: 0x1405E38
	public void set_parseNumbersAsFloat(bool value) { }

	// RVA: 0x1405E40 Offset: 0x1405E40 VA: 0x1405E40
	public void .ctor() { }

	// RVA: 0x1405E78 Offset: 0x1405E78 VA: 0x1405E78
	public object Decode(string text) { }

	// RVA: 0x1406218 Offset: 0x1406218 VA: 0x1406218
	private IDictionary<string, object> ParseObject() { }

	// RVA: 0x14065A8 Offset: 0x14065A8 VA: 0x14065A8
	private IList<object> ParseArray() { }

	// RVA: 0x1405F18 Offset: 0x1405F18 VA: 0x1405F18
	private object ParseValue() { }

	// RVA: 0x14064F8 Offset: 0x14064F8 VA: 0x14064F8
	private void TriggerError(string message) { }

	// RVA: -1 Offset: -1
	private T EvalLexer<T>(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79600DC Offset: 0x79600DC VA: 0x79600DC
	|-JsonDecoder.EvalLexer<double>
	|
	|-RVA: 0x7960158 Offset: 0x7960158 VA: 0x7960158
	|-JsonDecoder.EvalLexer<object>
	|
	|-RVA: 0x79601D4 Offset: 0x79601D4 VA: 0x79601D4
	|-JsonDecoder.EvalLexer<float>
	|
	|-RVA: 0x7960250 Offset: 0x7960250 VA: 0x7960250
	|-JsonDecoder.EvalLexer<__Il2CppFullySharedGenericType>
	*/
}
