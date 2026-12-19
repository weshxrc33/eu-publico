// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class UDPParameters // TypeDefIndex: 39140
{

	// Fields
	public static int MAX_RESEND_COUNT; // 0x0
	public static double RESEND_TIMEOUT; // 0x8
	public static double FIRST_RESEND_TIMEOUT; // 0x10
	public static double FIRST_FAST_RESEND_TIMEOUT; // 0x18
	public static double HELLO_RESEND_TIMEOUT; // 0x20
	public static int HELLO_MAX_RESEND_COUNT; // 0x28
	public static double MAX_RESEND_TIMEOUT; // 0x30
	public static double DEFAULT_DEACTIVE_TIME; // 0x38
	public static int MTU_LIMIT; // 0x40
	public static int MTU_LIMIT_C2S; // 0x44
	public static int UDP_HEAD_AND_ENCRY_SIZE; // 0x48
	public static int MAX_SPLIT_MSG_COUNT; // 0x4C
	public static byte[] SECRET_KEY; // 0x50
	public static int[] HEAD_SECRET; // 0x58
	public static byte[] SECRET_KEY_PROXY; // 0x60
	public static int[] HEAD_SECRET_PROXY; // 0x68
	public static int MSG_KEY_MIN; // 0x70
	public static int MSG_KEY_MID; // 0x74
	public static int MSG_KEY_MAX; // 0x78
	public static int JOIN_TIMEOUT; // 0x7C
	public static double RECONNECT_DELAY; // 0x80
	public static bool RUDP_C2S_ACK_ENC_ENABLE; // 0x88
	public static int MIN_RECV_SLEEP_TIME; // 0x8C
	public static double FLUSH_RESEND_DEACTIVVE_TIME; // 0x90
	public static double FLUSH_RESEND_DELTA_TIME; // 0x98
	public static double FLUSH_RESEND_INTERVAL_TIME; // 0xA0
	public static bool ENABLE_PACKAGE_POOL; // 0xA8
	public static bool ENABLE_MESSAGE_POOL; // 0xA9
	public static float FORCE_RECONNECT_TIMEOUT; // 0xAC
	public static bool ENABEL_MESSAGE_POOL_OPTIMIZATION; // 0xB0
	public static bool ENABLE_RUDP_FAST_RESEND; // 0xB1
	public static int RUDP_FAST_RESEND_TIMEOUT_MAX_STEP_COUNT; // 0xB4
	public static double RUDP_FAST_RESEND_TIMEOUT_STEP_INTERVAL; // 0xB8
	public static int UDPMESSAGE_HEADER_PROXY_SIZE; // 0xC0
	public static int RUDP_MAX_ACK_MASK_LEN; // 0xC4
	public static double CARRY_ACK_FLUSH_TIMEOUT; // 0xC8
	public static bool ENABLE_BUNDLE_RECV; // 0xD0
	public static Random m_Random; // 0xD8
	public const ushort RUDP_JOIN_MATCH = 100;
	public const ushort RUDP_JOIN_MATCH_FINISHED = 130;
	public const ushort RUDP_JOIN_MATCH_PREPARE = 447;
	public const ushort RUDP_JOIN_MATCH_POST = 448;
	public const ushort UDP_CMD_SEGMENT_BEGIN = 20000;
	public const ushort UDP_CMD_SEGMENT_END = 65535;
	public const int CMD_CIPHER_LEGACY = 0;
	public const int CMD_CIPHER_TEA = 1;
	public const int CMD_CIPHER_XOR = 2;
	public const int CMD_CIPHER_STATE_OFF = 0;
	public const int CMD_CIPHER_STATE_PENDING = 1;
	public const int CMD_CIPHER_STATE_ACTIVE = 2;
	public static bool ENABLE_TEA_KEY_DEBUG_LOG; // 0xE0

	// Methods

	// RVA: 0x71F1580 Offset: 0x71F1580 VA: 0x71F1580
	public static bool IsValidMsgKey(int msgKey) { }

	// RVA: 0x71F1640 Offset: 0x71F1640 VA: 0x71F1640
	public static bool IsMsgKeyRUDP(int msgKey) { }

	// RVA: 0x71F1700 Offset: 0x71F1700 VA: 0x71F1700
	public static bool IsOriginalKeyCmd(ushort cmd) { }

	// RVA: 0x71F1748 Offset: 0x71F1748 VA: 0x71F1748
	public static int GetCmdCipher(ushort cmd) { }

	// RVA: 0x71F1764 Offset: 0x71F1764 VA: 0x71F1764
	public static void LogTeaKey(string tag, ushort cmd, byte[] key, bool ok) { }

	// RVA: 0x71F1768 Offset: 0x71F1768 VA: 0x71F1768
	public static byte GenMsgKey(ushort cmd, byte sendOption) { }

	// RVA: 0x71F19B8 Offset: 0x71F19B8 VA: 0x71F19B8
	private static void .cctor() { }
}
