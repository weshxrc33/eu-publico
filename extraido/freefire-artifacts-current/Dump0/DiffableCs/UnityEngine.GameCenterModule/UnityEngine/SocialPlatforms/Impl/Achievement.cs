// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class Achievement : IAchievement // TypeDefIndex: 44309
{

	// Fields
	private bool m_Completed; // 0x10
	private bool m_Hidden; // 0x11
	private DateTime m_LastReportedDate; // 0x18
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <id>k__BackingField; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private double <percentCompleted>k__BackingField; // 0x28

	// Properties
	public string id { get; set; }
	public double percentCompleted { get; set; }
	public bool completed { get; }
	public bool hidden { get; }
	public DateTime lastReportedDate { get; }

	// Methods

	// RVA: 0x8DD0F6C Offset: 0x8DD0F6C VA: 0x8DD0F6C
	public void .ctor(string id, double percentCompleted, bool completed, bool hidden, DateTime lastReportedDate) { }

	// RVA: 0x8DD0FDC Offset: 0x8DD0FDC VA: 0x8DD0FDC
	public void .ctor(string id, double percent) { }

	// RVA: 0x8DD1080 Offset: 0x8DD1080 VA: 0x8DD1080
	public void .ctor() { }

	// RVA: 0x8DD1140 Offset: 0x8DD1140 VA: 0x8DD1140 Slot: 3
	public override string ToString() { }

	[CompilerGenerated]
	// RVA: 0x8DD1394 Offset: 0x8DD1394 VA: 0x8DD1394 Slot: 4
	public string get_id() { }

	[CompilerGenerated]
	// RVA: 0x8DD139C Offset: 0x8DD139C VA: 0x8DD139C Slot: 5
	public void set_id(string value) { }

	[CompilerGenerated]
	// RVA: 0x8DD13A4 Offset: 0x8DD13A4 VA: 0x8DD13A4 Slot: 6
	public double get_percentCompleted() { }

	[CompilerGenerated]
	// RVA: 0x8DD13AC Offset: 0x8DD13AC VA: 0x8DD13AC Slot: 7
	public void set_percentCompleted(double value) { }

	// RVA: 0x8DD137C Offset: 0x8DD137C VA: 0x8DD137C Slot: 8
	public bool get_completed() { }

	// RVA: 0x8DD1384 Offset: 0x8DD1384 VA: 0x8DD1384 Slot: 9
	public bool get_hidden() { }

	// RVA: 0x8DD138C Offset: 0x8DD138C VA: 0x8DD138C Slot: 10
	public DateTime get_lastReportedDate() { }
}
