// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UDPReliableTracking // TypeDefIndex: 39145
{

	// Fields
	public const ushort MAX_ORDER_ID = 65535;
	private ushort m_LocalOrderID; // 0x10
	private ushort m_RequiredOrderID; // 0x12
	private object m_Locker; // 0x18
	private const double STALL_LOG_SECONDS = 3;
	private const double DIAG_UPDATE_GAP_SECONDS = 1;
	private ushort m_DiagMaxSeenOrderID; // 0x20
	private ushort m_DiagLastRequired; // 0x22
	private double m_DiagStallAccum; // 0x28
	private double m_DiagLastUpdateTime; // 0x30
	private double m_DiagLastLogTime; // 0x38
	private bool m_FlushForLongDeactiveTime; // 0x40
	private double m_LastFlushTime; // 0x48
	private LinkedList<UDPMsgPacket> m_PendingAckPacket; // 0x50
	private static readonly byte[] s_EmptyAckBits; // 0x0
	private byte[] m_AckBitsBuffer; // 0x58
	private bool m_CarryAckDirty; // 0x60
	private byte m_CarryAckConsumedMask; // 0x61
	private ushort m_CarryAckFirstBit; // 0x62
	private byte m_CarryAckBitsLen; // 0x64
	private double m_CarryAckDirtySince; // 0x68
	private byte[] m_CarryAckBits; // 0x70

	// Properties
	public bool NeedFlushForLongDeactiveTime { get; }

	// Methods

	// RVA: 0x71F57FC Offset: 0x71F57FC VA: 0x71F57FC
	public bool get_NeedFlushForLongDeactiveTime() { }

	// RVA: 0x71F5804 Offset: 0x71F5804 VA: 0x71F5804
	public void .ctor() { }

	// RVA: 0x71F5920 Offset: 0x71F5920 VA: 0x71F5920
	private void CheckRecvStall() { }

	// RVA: 0x71F5BF4 Offset: 0x71F5BF4 VA: 0x71F5BF4
	public bool Update(ref List<UDPMsgPacket> packetToResend) { }

	// RVA: 0x71F6224 Offset: 0x71F6224 VA: 0x71F6224
	private void FastResendOldRUDP(UDPMsgPacket msg) { }

	// RVA: 0x71F639C Offset: 0x71F639C VA: 0x71F639C
	private bool CheckAck(ushort msgOrderID, ushort firstBitOrderID, byte[] ackOrderBits, int ackBitsLen) { }

	// RVA: 0x71F6470 Offset: 0x71F6470 VA: 0x71F6470
	public void HandleAck(ushort firstBitOrderID, byte[] ackOrderBits) { }

	// RVA: 0x71F6494 Offset: 0x71F6494 VA: 0x71F6494
	public void HandleAck(ushort firstBitOrderID, byte[] ackOrderBits, int ackBitsLen) { }

	// RVA: 0x71F685C Offset: 0x71F685C VA: 0x71F685C
	public UDPReliableTracking.RECVRET PacketRecv(UDPMsgPacket packet) { }

	// RVA: 0x71F6A2C Offset: 0x71F6A2C VA: 0x71F6A2C
	public void ApplyReliableInfo(UDPMsgPacket packet) { }

	// RVA: 0x71F6428 Offset: 0x71F6428 VA: 0x71F6428
	private bool checkAckBits(byte[] ackBits, int bitIndex, int ackBitsLen) { }

	// RVA: 0x71F6C68 Offset: 0x71F6C68 VA: 0x71F6C68
	private void addAckBits(ref byte[] ackBits, int bitIndex, ref int usedLength) { }

	// RVA: 0x71F6DDC Offset: 0x71F6DDC VA: 0x71F6DDC
	public void GenAckBits(UDPMsgPacket newMsgPacket, LinkedList<UDPMsgPacket> pendingReliableRecvPacket, ref ushort firstBitOrderID, ref byte[] ackOrderBits) { }

	// RVA: 0x71F70BC Offset: 0x71F70BC VA: 0x71F70BC
	public void GenSingleAckBits(UDPMsgPacket v, ushort firstBitOrderID, ref byte[] ackOrderBits, ref int usedAckBitsLength) { }

	// RVA: 0x71F7164 Offset: 0x71F7164 VA: 0x71F7164
	public void MarkCarryAckDirty(UDPMsgPacket newMsgPacket, LinkedList<UDPMsgPacket> pendingReliableRecvPacket) { }

	// RVA: 0x71F7314 Offset: 0x71F7314 VA: 0x71F7314
	public bool TryConsumeCarryAckToPacket(UDPMsgPacket packet) { }

	// RVA: 0x71F7320 Offset: 0x71F7320 VA: 0x71F7320
	public bool TryConsumeCarryAckToPacketForChannel(UDPMsgPacket packet, byte channelBit, byte fullMask) { }

	// RVA: 0x71F7500 Offset: 0x71F7500 VA: 0x71F7500
	public bool ConsumeCarryAckIfTimeout(double timeoutS, ref ushort firstBitOrderID, byte[] bitsOut, ref int bitsLen) { }

	// RVA: 0x71F76C4 Offset: 0x71F76C4 VA: 0x71F76C4
	public void UpdateActiveTime(double last, double current) { }

	// RVA: 0x71F77D4 Offset: 0x71F77D4 VA: 0x71F77D4
	public void ResetIsPendingResend() { }

	// RVA: -1 Offset: -1
	private static void Sort<T>(LinkedListNode<T> head, LinkedListNode<T> tail, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C0C4C Offset: 0x79C0C4C VA: 0x79C0C4C
	|-UDPReliableTracking.Sort<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static void Swap<T>(LinkedListNode<T> a, LinkedListNode<T> b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C153C Offset: 0x79C153C VA: 0x79C153C
	|-UDPReliableTracking.Swap<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71F79C8 Offset: 0x71F79C8 VA: 0x71F79C8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CircularValue // TypeDefIndex: 39143
{

	// Methods

	// RVA: 0x71F6A14 Offset: 0x71F6A14 VA: 0x71F6A14
	public static ushort Inc(ushort v, ushort step, ushort maxValue = 65535) { }

	// RVA: 0x71F5BC4 Offset: 0x71F5BC4 VA: 0x71F5BC4
	public static bool Greater(ushort v1, ushort v2, ushort maxValue = 65535) { }

	// RVA: 0x71F7A40 Offset: 0x71F7A40 VA: 0x71F7A40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RECVRET // TypeDefIndex: 39144
{

	// Fields
	public int value__; // 0x0
	public const UDPReliableTracking.RECVRET ENQUEUE = 0;
	public const UDPReliableTracking.RECVRET PENDING = 1;
	public const UDPReliableTracking.RECVRET DROP = 2;
}
