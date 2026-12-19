// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ChatServiceConnectionHandler : ServiceConnectionHandler // TypeDefIndex: 14399
{

	// Fields
	private UIModelChat m_ChatModel; // 0x68
	private ulong m_ReservationReachLimitTime; // 0x70

	// Methods

	// RVA: 0x161F8D4 Offset: 0x161F8D4 VA: 0x161F8D4
	public void .ctor(string token, AntiAddicHistoryInfo antiAddicHistoryInfo, AccessValidInfo accessValidInfo) { }

	// RVA: 0x161FCF0 Offset: 0x161FCF0 VA: 0x161FCF0 Slot: 16
	public override EServiceHandler GetServiceHandlerName() { }

	// RVA: 0x161FD48 Offset: 0x161FD48 VA: 0x161FD48
	private void OnRecvChannelMessage(MessageNotify res) { }

	// RVA: 0x16208CC Offset: 0x16208CC VA: 0x16208CC
	private void OnRecvChatNty(MessageNotify res) { }

	// RVA: 0x1620F40 Offset: 0x1620F40 VA: 0x1620F40 Slot: 15
	protected override void OnServerConfirmed(TCPEmptyMessage res) { }

	// RVA: 0x1621454 Offset: 0x1621454 VA: 0x1621454 Slot: 14
	public override void OnDisconnected(EAccount.Proto reason) { }

	// RVA: 0x1621AE4 Offset: 0x1621AE4 VA: 0x1621AE4
	private void LeaveAllChannels() { }

	// RVA: 0x16205BC Offset: 0x16205BC VA: 0x16205BC
	private void JoinChannels() { }

	// RVA: 0x1621E48 Offset: 0x1621E48 VA: 0x1621E48
	public EServiceHandler <>iFixBaseProxy_GetServiceHandlerName() { }

	// RVA: 0x1621EF0 Offset: 0x1621EF0 VA: 0x1621EF0
	public void <>iFixBaseProxy_OnServerConfirmed(TCPEmptyMessage P0) { }

	// RVA: 0x1621EF4 Offset: 0x1621EF4 VA: 0x1621EF4
	public void <>iFixBaseProxy_OnDisconnected(EAccount.Proto P0) { }
}
