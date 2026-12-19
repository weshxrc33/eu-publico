// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCClockRepItem // TypeDefIndex: 13951
{

	// Fields
	public const int PROP_ID_STARTEVENTID = -342000;
	public const int PROP_ID_STOPEVENTID = -342001;
	public const int PROP_ID_PAUSEEVENTID = -342002;
	public const int PROP_ID_STARTTIME = -342003;
	public const int PROP_ID_LOOPCOUNT = -342004;
	public const int PROP_ID_EVENTS = -342005;
	public const int PROP_ID_ISCOUNTDOWN = -342006;
	public const int PROP_ID_STATE = -342007;
	public const int PROP_ID_ENDTIMES = -342008;
	public const int PROP_ID_DURATIONTIMES = -342009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<long> OnStartEventIDChangeEvent; // 0x18
	public Action<long> OnStopEventIDChangeEvent; // 0x20
	public Action<long> OnPauseEventIDChangeEvent; // 0x28
	public Action<int> OnStartTimeChangeEvent; // 0x30
	public Action<int> OnLoopCountChangeEvent; // 0x38
	public Action<Dictionary<object, object>> OnEventsChangeEvent; // 0x40
	public Action<bool> OnIsCountdownChangeEvent; // 0x48
	public Action<int> OnStateChangeEvent; // 0x50
	public Action<int> OnEndTimeSChangeEvent; // 0x58
	public Action<int> OnDurationTimeSChangeEvent; // 0x60
	[CompilerGenerated]
	private long <StartEventID>k__BackingField; // 0x68
	[CompilerGenerated]
	private long <StopEventID>k__BackingField; // 0x70
	[CompilerGenerated]
	private long <PauseEventID>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <StartTime>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <LoopCount>k__BackingField; // 0x84
	[CompilerGenerated]
	private Dictionary<object, object> <Events>k__BackingField; // 0x88
	[CompilerGenerated]
	private bool <IsCountdown>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <State>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <EndTimeS>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <DurationTimeS>k__BackingField; // 0x9C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA0

	// Properties
	public long StartEventID { get; set; }
	public long StopEventID { get; set; }
	public long PauseEventID { get; set; }
	public int StartTime { get; set; }
	public int LoopCount { get; set; }
	public Dictionary<object, object> Events { get; set; }
	public bool IsCountdown { get; set; }
	public int State { get; set; }
	public int EndTimeS { get; set; }
	public int DurationTimeS { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB36BC Offset: 0x6EB36BC VA: 0x6EB36BC
	public long get_StartEventID() { }

	[CompilerGenerated]
	// RVA: 0x6EB36C4 Offset: 0x6EB36C4 VA: 0x6EB36C4
	private void set_StartEventID(long value) { }

	[CompilerGenerated]
	// RVA: 0x6EB36CC Offset: 0x6EB36CC VA: 0x6EB36CC
	public long get_StopEventID() { }

	[CompilerGenerated]
	// RVA: 0x6EB36D4 Offset: 0x6EB36D4 VA: 0x6EB36D4
	private void set_StopEventID(long value) { }

	[CompilerGenerated]
	// RVA: 0x6EB36DC Offset: 0x6EB36DC VA: 0x6EB36DC
	public long get_PauseEventID() { }

	[CompilerGenerated]
	// RVA: 0x6EB36E4 Offset: 0x6EB36E4 VA: 0x6EB36E4
	private void set_PauseEventID(long value) { }

	[CompilerGenerated]
	// RVA: 0x6EB36EC Offset: 0x6EB36EC VA: 0x6EB36EC
	public int get_StartTime() { }

	[CompilerGenerated]
	// RVA: 0x6EB36F4 Offset: 0x6EB36F4 VA: 0x6EB36F4
	private void set_StartTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB36FC Offset: 0x6EB36FC VA: 0x6EB36FC
	public int get_LoopCount() { }

	[CompilerGenerated]
	// RVA: 0x6EB3704 Offset: 0x6EB3704 VA: 0x6EB3704
	private void set_LoopCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB370C Offset: 0x6EB370C VA: 0x6EB370C
	public Dictionary<object, object> get_Events() { }

	[CompilerGenerated]
	// RVA: 0x6EB3714 Offset: 0x6EB3714 VA: 0x6EB3714
	private void set_Events(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6EB371C Offset: 0x6EB371C VA: 0x6EB371C
	public bool get_IsCountdown() { }

	[CompilerGenerated]
	// RVA: 0x6EB3724 Offset: 0x6EB3724 VA: 0x6EB3724
	private void set_IsCountdown(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EB372C Offset: 0x6EB372C VA: 0x6EB372C
	public int get_State() { }

	[CompilerGenerated]
	// RVA: 0x6EB3734 Offset: 0x6EB3734 VA: 0x6EB3734
	private void set_State(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB373C Offset: 0x6EB373C VA: 0x6EB373C
	public int get_EndTimeS() { }

	[CompilerGenerated]
	// RVA: 0x6EB3744 Offset: 0x6EB3744 VA: 0x6EB3744
	private void set_EndTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB374C Offset: 0x6EB374C VA: 0x6EB374C
	public int get_DurationTimeS() { }

	[CompilerGenerated]
	// RVA: 0x6EB3754 Offset: 0x6EB3754 VA: 0x6EB3754
	private void set_DurationTimeS(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB375C Offset: 0x6EB375C VA: 0x6EB375C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB3764 Offset: 0x6EB3764 VA: 0x6EB3764
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB376C Offset: 0x6EB376C VA: 0x6EB376C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB3A2C Offset: 0x6EB3A2C VA: 0x6EB3A2C
	public void OnDestroy() { }

	// RVA: 0x6EB3BB4 Offset: 0x6EB3BB4 VA: 0x6EB3BB4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
