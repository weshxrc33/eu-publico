// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FriendCallData : IComparable // TypeDefIndex: 16730
{

	// Fields
	private bool m_HasBeenInvited; // 0x10
	private ulong m_AccoutnID; // 0x18
	private FriendAccountInfo m_AccountInfo; // 0x20
	private string m_LastLoginTime; // 0x28

	// Properties
	public FriendAccountInfo AccountInfo { get; }
	public ulong AccountID { get; }
	public bool HasBeenInvited { get; set; }
	public string LastLoginTime { get; }

	// Methods

	// RVA: 0x1F12E70 Offset: 0x1F12E70 VA: 0x1F12E70
	public FriendAccountInfo get_AccountInfo() { }

	// RVA: 0x1F129AC Offset: 0x1F129AC VA: 0x1F129AC
	public ulong get_AccountID() { }

	// RVA: 0x1F12500 Offset: 0x1F12500 VA: 0x1F12500
	public bool get_HasBeenInvited() { }

	// RVA: 0x1F12ED0 Offset: 0x1F12ED0 VA: 0x1F12ED0
	public void set_HasBeenInvited(bool value) { }

	// RVA: 0x1F12F38 Offset: 0x1F12F38 VA: 0x1F12F38
	public string get_LastLoginTime() { }

	// RVA: 0x1F12F98 Offset: 0x1F12F98 VA: 0x1F12F98
	public void .ctor(FriendAccountInfo accountInfo, ulong id, bool hasBeenInvited) { }

	// RVA: 0x1F13088 Offset: 0x1F13088 VA: 0x1F13088 Slot: 4
	public int CompareTo(object obj) { }
}
