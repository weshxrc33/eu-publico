// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PingCounterBase : PingCounterInterface // TypeDefIndex: 38895
{

	// Fields
	private Queue<int> m_PingQueue; // 0x10
	private int m_TotalPingValue; // 0x18
	private int m_CurPingValue; // 0x1C
	private int m_TotalServerPingLag; // 0x20
	private int m_TotalServerPingCount; // 0x24
	private int m_TotalServerPingLagB500; // 0x28
	private int m_TotalServerPingCountB500; // 0x2C
	private int m_TotalServerPingLag100_200; // 0x30
	private int m_TotalServerPingCount100_200; // 0x34
	private int m_TotalServerPingLag200_300; // 0x38
	private int m_TotalServerPingCount200_300; // 0x3C
	private int m_TotalServerPingLag300_400; // 0x40
	private int m_TotalServerPingCount300_400; // 0x44
	private int m_TotalServerPingLag400_500; // 0x48
	private int m_TotalServerPingCount400_500; // 0x4C
	private int m_TotalServerPingLagA500; // 0x50
	private int m_TotalServerPingCountA500; // 0x54
	private int m_MaxServerPing; // 0x58
	private bool m_StartToCollectPing; // 0x5C
	private float m_StartShowTime; // 0x60
	private int m_LastSendPingCount; // 0x64
	private bool m_LastPingBack; // 0x68
	[CompilerGenerated]
	private int <LastPingPushValue>k__BackingField; // 0x6C
	public static int PING_COUNT; // 0x0
	public static int PING_MAXVALUE; // 0x4
	public static double PING_INVERVAL; // 0x8

	// Properties
	public int LastPingPushValue { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7189AEC Offset: 0x7189AEC VA: 0x7189AEC
	public int get_LastPingPushValue() { }

	[CompilerGenerated]
	// RVA: 0x7189AF4 Offset: 0x7189AF4 VA: 0x7189AF4
	private void set_LastPingPushValue(int value) { }

	// RVA: 0x718992C Offset: 0x718992C VA: 0x718992C
	public void .ctor() { }

	// RVA: 0x7189AFC Offset: 0x7189AFC VA: 0x7189AFC
	private void Awake() { }

	// RVA: 0x7189B90 Offset: 0x7189B90 VA: 0x7189B90 Slot: 16
	public virtual void PingSent(int sendCount) { }

	// RVA: 0x7189F28 Offset: 0x7189F28 VA: 0x7189F28 Slot: 17
	public virtual void PushPingPack(int sendCount) { }

	// RVA: 0x7189C34 Offset: 0x7189C34 VA: 0x7189C34
	protected void PushPingValue(int value) { }

	// RVA: 0x718A06C Offset: 0x718A06C VA: 0x718A06C Slot: 8
	public int CurrentPingValue() { }

	// RVA: 0x718A0B8 Offset: 0x718A0B8 VA: 0x718A0B8 Slot: 9
	public void StartCountToServer() { }

	// RVA: 0x718A0C4 Offset: 0x718A0C4 VA: 0x718A0C4 Slot: 10
	public void PopPingToServer(out int average, out int max, out int avgB500, out int count100200, out int count200300, out int count300400, out int count400500, out int countA500, out int total) { }

	// RVA: 0x718A13C Offset: 0x718A13C VA: 0x718A13C Slot: 11
	public void GetPingInfo(out int average, out int max, out int avgB500, out int count100200, out int count200300, out int count300400, out int count400500, out int countA500, out int total) { }

	// RVA: 0x718A1A4 Offset: 0x718A1A4 VA: 0x718A1A4 Slot: 6
	public void GetCurrentPingStatus(out int ping, out int a500) { }

	// RVA: 0x718A1E4 Offset: 0x718A1E4 VA: 0x718A1E4 Slot: 18
	public virtual void Clear() { }

	// RVA: 0x718A258 Offset: 0x718A258 VA: 0x718A258 Slot: 19
	public virtual void SetParams(double pingInterval, int pingCount) { }

	// RVA: 0x718A2D0 Offset: 0x718A2D0 VA: 0x718A2D0 Slot: 20
	public virtual void SetPingMax(int pingMax) { }

	// RVA: 0x718A35C Offset: 0x718A35C VA: 0x718A35C Slot: 14
	public double GetPingInterval() { }

	// RVA: 0x718A3D8 Offset: 0x718A3D8 VA: 0x718A3D8 Slot: 15
	public int GetLastPushPingValue() { }

	// RVA: 0x718A3E0 Offset: 0x718A3E0 VA: 0x718A3E0
	private static void .cctor() { }
}
