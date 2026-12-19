// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
public class DaylightTime // TypeDefIndex: 41224
{

	// Fields
	private readonly DateTime _start; // 0x10
	private readonly DateTime _end; // 0x18
	private readonly TimeSpan _delta; // 0x20

	// Properties
	public DateTime Start { get; }
	public DateTime End { get; }
	public TimeSpan Delta { get; }

	// Methods

	// RVA: 0x8AF97CC Offset: 0x8AF97CC VA: 0x8AF97CC
	public void .ctor(DateTime start, DateTime end, TimeSpan delta) { }

	// RVA: 0x8AF980C Offset: 0x8AF980C VA: 0x8AF980C
	public DateTime get_Start() { }

	// RVA: 0x8AF9814 Offset: 0x8AF9814 VA: 0x8AF9814
	public DateTime get_End() { }

	// RVA: 0x8AF981C Offset: 0x8AF981C VA: 0x8AF981C
	public TimeSpan get_Delta() { }
}
