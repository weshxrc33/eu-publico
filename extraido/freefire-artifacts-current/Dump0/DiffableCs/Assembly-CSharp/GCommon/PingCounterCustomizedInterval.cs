// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PingCounterCustomizedInterval : PingCounterBase // TypeDefIndex: 38896
{

	// Fields
	private Queue<int> m_CachePingSentQueue; // 0x70
	private HashSet<int> m_CachedPingSentSet; // 0x78
	private static int Ping_CacheSentMaxCount; // 0x0

	// Methods

	// RVA: 0x71897E0 Offset: 0x71897E0 VA: 0x71897E0
	public void .ctor() { }

	// RVA: 0x718A43C Offset: 0x718A43C VA: 0x718A43C Slot: 16
	public override void PingSent(int sendCount) { }

	// RVA: 0x718A69C Offset: 0x718A69C VA: 0x718A69C Slot: 17
	public override void PushPingPack(int sendCount) { }

	// RVA: 0x718A8C8 Offset: 0x718A8C8 VA: 0x718A8C8 Slot: 18
	public override void Clear() { }

	// RVA: 0x718A9A4 Offset: 0x718A9A4 VA: 0x718A9A4 Slot: 19
	public override void SetParams(double pingInterval, int pingCount) { }

	// RVA: 0x718AB78 Offset: 0x718AB78 VA: 0x718AB78 Slot: 20
	public override void SetPingMax(int pingMax) { }

	// RVA: 0x718AD6C Offset: 0x718AD6C VA: 0x718AD6C
	private static void .cctor() { }
}
