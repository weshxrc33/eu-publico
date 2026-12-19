// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LikeWorldChannelInfo // TypeDefIndex: 25519
{

	// Fields
	public ulong m_ChannelID; // 0x10
	public uint m_LeftTalkTimesDefault; // 0x18
	public uint m_LeftTalkTimesFast; // 0x1C
	public uint m_DailyMsgLimitDefault; // 0x20
	public uint m_DailyMsgLimitFast; // 0x24
	public bool m_EnableCustomMsg; // 0x28
	public uint m_LevelLimit; // 0x2C
	public bool m_UnbindLimit; // 0x30
	public EChannel.ChannelType m_ChannelType; // 0x34
	public ulong m_LastUpdateTimesLimitTs; // 0x38
	public ulong m_LastSendTs; // 0x40
	public ulong m_LastJoinChannelTimeStamp; // 0x48
	public static ulong JOIN_CHANNEL_CD; // 0x0
	public static int SERVER_UPDATE_HOUR; // 0x8

	// Methods

	[IDTag(2)]
	// RVA: 0x473F1D4 Offset: 0x473F1D4 VA: 0x473F1D4
	public static LikeWorldChannelInfo op_Implicit(JoinGeneralChanNtf info) { }

	[IDTag(1)]
	// RVA: 0x473F2AC Offset: 0x473F2AC VA: 0x473F2AC
	public static LikeWorldChannelInfo op_Implicit(JoinFreshChanNtf info) { }

	[IDTag(0)]
	// RVA: 0x473F384 Offset: 0x473F384 VA: 0x473F384
	public static LikeWorldChannelInfo op_Implicit(JoinWorldChanNtf info) { }

	// RVA: 0x473F454 Offset: 0x473F454 VA: 0x473F454
	public void SetLikeWorldChatLeftTimes(uint leftTalk, uint leftFast) { }

	// RVA: 0x473F50C Offset: 0x473F50C VA: 0x473F50C
	public bool IsLikeWorldTimesLimit(EChannel.MsgType msgType) { }

	// RVA: 0x473F584 Offset: 0x473F584 VA: 0x473F584
	public bool IsEnableCustomTalk() { }

	// RVA: 0x473F5DC Offset: 0x473F5DC VA: 0x473F5DC
	public void SetLeftFastTimesDown() { }

	// RVA: 0x473F63C Offset: 0x473F63C VA: 0x473F63C
	public void SetLeftTalkTimesDown() { }

	// RVA: 0x473F69C Offset: 0x473F69C VA: 0x473F69C
	public void ResetLastJoinChannelTimeStamp() { }

	// RVA: 0x473F29C Offset: 0x473F29C VA: 0x473F29C
	public void .ctor() { }

	// RVA: 0x473F6F4 Offset: 0x473F6F4 VA: 0x473F6F4
	private static void .cctor() { }
}
