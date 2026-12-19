// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FriendReunionInviterData : IComparable // TypeDefIndex: 16721
{

	// Fields
	private ulong m_AccoutnID; // 0x10
	private FriendAccountInfo m_AccountInfo; // 0x18
	private AccountInfoBasic m_AccountInfoNotFriend; // 0x20
	private ulong m_InviteTime; // 0x28
	private bool m_IsBind; // 0x30

	// Properties
	public FriendAccountInfo AccountInfo { get; }
	public AccountInfoBasic AccountInfoNotFriend { get; }
	public ulong AccountID { get; }
	public ulong InviteTime { get; }
	public bool IsBind { get; }

	// Methods

	// RVA: 0x1F0569C Offset: 0x1F0569C VA: 0x1F0569C
	public FriendAccountInfo get_AccountInfo() { }

	// RVA: 0x1F0A7E4 Offset: 0x1F0A7E4 VA: 0x1F0A7E4
	public AccountInfoBasic get_AccountInfoNotFriend() { }

	// RVA: 0x1F059E8 Offset: 0x1F059E8 VA: 0x1F059E8
	public ulong get_AccountID() { }

	// RVA: 0x1F0A844 Offset: 0x1F0A844 VA: 0x1F0A844
	public ulong get_InviteTime() { }

	// RVA: 0x1F0A8A4 Offset: 0x1F0A8A4 VA: 0x1F0A8A4
	public bool get_IsBind() { }

	// RVA: 0x1F081A8 Offset: 0x1F081A8 VA: 0x1F081A8
	public void .ctor(FriendAccountInfo accountInfo, ulong id, ulong inviteTime, bool isBind, AccountInfoBasic accountInfoNotFriend) { }

	// RVA: 0x1F0A904 Offset: 0x1F0A904 VA: 0x1F0A904 Slot: 4
	public int CompareTo(object obj) { }
}
