// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MUDPConnectionTracking // TypeDefIndex: 39056
{

	// Fields
	private object m_Locker; // 0x10
	private LinkedList<UDPMsgPacket> m_PendingAckPacket; // 0x18
	private ENetworkType m_NetworkType; // 0x20
	private bool m_FlushForLongDeactiveTime; // 0x24
	private double m_LastFlushTime; // 0x28

	// Properties
	public bool NeedFlushForLongDeactiveTime { get; }

	// Methods

	// RVA: 0x71CAA00 Offset: 0x71CAA00 VA: 0x71CAA00
	public void .ctor(ENetworkType networkType = 0) { }

	// RVA: 0x71CAAD8 Offset: 0x71CAAD8 VA: 0x71CAAD8
	public bool get_NeedFlushForLongDeactiveTime() { }

	// RVA: 0x71CAAE0 Offset: 0x71CAAE0 VA: 0x71CAAE0
	public void UpdateActiveTime(double last, double current) { }

	// RVA: 0x71CABF0 Offset: 0x71CABF0 VA: 0x71CABF0
	public void ApplyConnectionTrackingInfo(UDPMsgPacket packet) { }

	// RVA: 0x71CAF1C Offset: 0x71CAF1C VA: 0x71CAF1C
	public void HandleConnectionAck(ushort ack) { }

	// RVA: 0x71CB488 Offset: 0x71CB488 VA: 0x71CB488
	public bool Update(ref List<UDPMsgPacket> packetToResend) { }
}
