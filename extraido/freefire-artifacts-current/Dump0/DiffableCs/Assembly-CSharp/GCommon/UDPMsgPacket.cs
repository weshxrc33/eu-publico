// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UDPMsgPacket : ObjectPoolCallbackBase // TypeDefIndex: 39142
{

	// Fields
	private static SyncedObjectPool<UDPMsgPacket> m_MsgPacketPool; // 0x0
	public const uint UDPMESSAGE_HEADER_MINI_SIZE = 5;
	public const uint UDPMESSAGE_HEADER_RELIABLE_SIZE = 10;
	public const uint UDPMESSAGE_HEADER_NONRELIABLE_SIZE = 8;
	public const byte UDPMESSAGE_SENDOPTION_NONE = 0;
	public const byte UDPMESSAGE_SENDOPTION_HELLO = 1;
	public const byte UDPMESSAGE_SENDOPTION_RELIABLE = 2;
	public const byte UDPMESSAGE_SENDOPTION_BYEBYE = 3;
	public const byte UDPMESSAGE_SENDOPTION_VAR = 4;
	public const byte UDPMESSAGE_SENDOPTION_VAR_RELIABLE = 5;
	public const uint UDPMESSAGE_FLAG_ENCRYPTION = 1;
	public const uint UDPMESSAGE_FLAG_ZIP = 2;
	public const uint UDPMESSAGE_FLAG_CARRY_ACK = 4;
	public const int CARRY_ACK_BITS_MAX = 25;
	public const int CARRY_ACK_HEAD_SIZE = 3;
	public const int CARRY_ACK_BLOCK_MAX_SIZE = 28;
	public const uint UDPMESSAGE_FLAG_BUNDLE = 8;
	public const byte BUNDLE_CAPS_MAGIC = 181;
	public const byte BUNDLE_CAPS_RECV_DOWNLINK = 1;
	public const uint UDPMESSAGE_FLAG_XOR = 16;
	public const int UNSERIALIZE_OK = 0;
	public const int UNSERIALIZE_HEADER_FAIL = 1;
	public const int UNSERIALIZE_PAYLOAD_FAIL = 2;
	public const int UNSERIALIZE_BOUND_FAIL = 3;
	public byte MsgKey; // 0x11
	public byte CRC7; // 0x12
	public byte SendOption; // 0x13
	public ushort Cmd; // 0x14
	public ushort OrderID; // 0x16
	public byte Flags; // 0x18
	public ushort Length; // 0x1A
	public ulong DestinationIP; // 0x20
	public byte[] Data; // 0x28
	public bool IsPendingResend; // 0x30
	public bool IsAcked; // 0x31
	public double NextResendTime; // 0x38
	public int ResendCount; // 0x40
	public double ResendTimeRatio; // 0x48
	public bool IsResend; // 0x50
	public bool HasRecvCarryAck; // 0x51
	public ushort RecvCarryAckFirstBit; // 0x52
	public byte RecvCarryAckBitsLen; // 0x54
	public byte[] RecvCarryAckBits; // 0x58
	public bool HasSendCarryAck; // 0x60
	public ushort SendCarryAckFirstBit; // 0x62
	public byte SendCarryAckBitsLen; // 0x64
	public byte[] SendCarryAckBits; // 0x68

	// Methods

	// RVA: 0x71F1C04 Offset: 0x71F1C04 VA: 0x71F1C04
	public static UDPMsgPacket Get() { }

	// RVA: 0x71E379C Offset: 0x71E379C VA: 0x71E379C
	public static void Put(UDPMsgPacket p) { }

	// RVA: 0x71F1C98 Offset: 0x71F1C98 VA: 0x71F1C98
	public static UDPMsgPacket Clone(UDPMsgPacket srcPacket) { }

	// RVA: 0x71F1DF4 Offset: 0x71F1DF4 VA: 0x71F1DF4
	public static void ClearCache() { }

	// RVA: 0x71F1E84 Offset: 0x71F1E84 VA: 0x71F1E84 Slot: 7
	public override void OnAllocated() { }

	// RVA: 0x71F1ED8 Offset: 0x71F1ED8 VA: 0x71F1ED8
	public void ClearCarryAck() { }

	// RVA: 0x71F1EF4 Offset: 0x71F1EF4 VA: 0x71F1EF4
	public uint Unserialize(IUDPSession session, BinaryReader reader, int availableLength) { }

	// RVA: 0x71F2C24 Offset: 0x71F2C24 VA: 0x71F2C24
	public int UnserializeInDatagram(IUDPSession session, BinaryReader reader, int availableLength, out int wireSize) { }

	// RVA: 0x71F1F1C Offset: 0x71F1F1C VA: 0x71F1F1C
	private uint UnserializeCore(IUDPSession session, BinaryReader reader, int availableLength, bool strict, out int failKind, out int wireSize) { }

	// RVA: 0x71F2C5C Offset: 0x71F2C5C VA: 0x71F2C5C
	private bool DecodeCmdCipherPayload(IUDPSession session, int cmdCipher) { }

	// RVA: 0x71F3330 Offset: 0x71F3330 VA: 0x71F3330
	public uint Serialize(IUDPSession session, BinaryWriter writer) { }

	// RVA: 0x71F4D2C Offset: 0x71F4D2C VA: 0x71F4D2C
	public uint ProxySerialize(IUDPSession session, BinaryWriter writer, ushort cmdToWrite) { }

	// RVA: 0x71F55A4 Offset: 0x71F55A4 VA: 0x71F55A4
	public static bool NeedProxyUnSerialze(uint cmd) { }

	// RVA: 0x71F18FC Offset: 0x71F18FC VA: 0x71F18FC
	public static bool IsReliable(uint cmd, byte sendOption) { }

	// RVA: 0x71F55B4 Offset: 0x71F55B4 VA: 0x71F55B4
	public bool IsReliable() { }

	// RVA: 0x71E388C Offset: 0x71E388C VA: 0x71E388C
	public bool IsVarPacket() { }

	// RVA: 0x71F56D4 Offset: 0x71F56D4 VA: 0x71F56D4
	public void .ctor() { }

	// RVA: 0x71F5768 Offset: 0x71F5768 VA: 0x71F5768
	private static void .cctor() { }
}
