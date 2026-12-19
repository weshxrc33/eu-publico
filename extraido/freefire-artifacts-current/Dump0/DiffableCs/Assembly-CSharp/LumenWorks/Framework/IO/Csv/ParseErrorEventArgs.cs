// Dll : Assembly-CSharp.dll
// Namespace: LumenWorks.Framework.IO.Csv
public class ParseErrorEventArgs : EventArgs // TypeDefIndex: 1302
{

	// Fields
	private MalformedCsvException _error; // 0x10
	private ParseErrorAction _action; // 0x18

	// Properties
	public MalformedCsvException Error { get; }
	public ParseErrorAction Action { get; set; }

	// Methods

	// RVA: 0x1DD69C4 Offset: 0x1DD69C4 VA: 0x1DD69C4
	public void .ctor(MalformedCsvException error, ParseErrorAction defaultAction) { }

	// RVA: 0x1DD7728 Offset: 0x1DD7728 VA: 0x1DD7728
	public MalformedCsvException get_Error() { }

	// RVA: 0x1DD7730 Offset: 0x1DD7730 VA: 0x1DD7730
	public ParseErrorAction get_Action() { }

	// RVA: 0x1DD7738 Offset: 0x1DD7738 VA: 0x1DD7738
	public void set_Action(ParseErrorAction value) { }
}
