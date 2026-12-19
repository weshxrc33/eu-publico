// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class TCPParameters // TypeDefIndex: 39126
{

	// Fields
	public static double DEFAULT_DEACTIVE_TIME; // 0x0
	public static double BACKGROUND_DEACTIVE_TIME; // 0x8
	public static double KEEP_ALIVE_INTERVAL_TIME; // 0x10
	public static byte DEFAULT_REGION; // 0x18
	public static int JOIN_TIMEOUT; // 0x1C
	public static byte KICK_BY_SERVER_MSG_CMD; // 0x20
	public static TCPParameters.KickByServerMsgDeserializer KICK_BY_SERVER_MSG_DESERIALIZER; // 0x28
	public static EProtoDataType PROTO_DATA_TYPE; // 0x30
	public static int TCP_MTU; // 0x34
	public static bool ReuseStreamWriter; // 0x38
	public static bool PERFRAME_HANDLE_ONEMSG; // 0x39

	// Methods

	// RVA: 0x71EED14 Offset: 0x71EED14 VA: 0x71EED14
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class KickByServerMsgDeserializer : MulticastDelegate // TypeDefIndex: 39125
{

	// Methods

	// RVA: 0x71EF038 Offset: 0x71EF038 VA: 0x71EF038
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71EF15C Offset: 0x71EF15C VA: 0x71EF15C Slot: 13
	public virtual EAccount.Proto Invoke(TCPMsgPacket packet);

	// RVA: 0x71EF170 Offset: 0x71EF170 VA: 0x71EF170 Slot: 14
	public virtual IAsyncResult BeginInvoke(TCPMsgPacket packet, AsyncCallback callback, object object);

	// RVA: 0x71EF1C0 Offset: 0x71EF1C0 VA: 0x71EF1C0 Slot: 15
	public virtual EAccount.Proto EndInvoke(IAsyncResult result);
}
