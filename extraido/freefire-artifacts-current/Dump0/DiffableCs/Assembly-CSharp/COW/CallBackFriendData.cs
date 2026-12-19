// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CallBackFriendData : IComparable // TypeDefIndex: 16734
{

	// Fields
	private ulong m_AccoutnID; // 0x10
	private FriendAccountInfo m_AccountInfo; // 0x18
	private CallBackFriendType m_Type; // 0x20

	// Properties
	public FriendAccountInfo AccountInfo { get; }
	public ulong AccountID { get; }
	public CallBackFriendType Type { get; set; }

	// Methods

	// RVA: 0x1F148AC Offset: 0x1F148AC VA: 0x1F148AC
	public FriendAccountInfo get_AccountInfo() { }

	// RVA: 0x1F1490C Offset: 0x1F1490C VA: 0x1F1490C
	public ulong get_AccountID() { }

	// RVA: 0x1F1496C Offset: 0x1F1496C VA: 0x1F1496C
	public CallBackFriendType get_Type() { }

	// RVA: 0x1F149CC Offset: 0x1F149CC VA: 0x1F149CC
	public void set_Type(CallBackFriendType value) { }

	// RVA: 0x1F14A34 Offset: 0x1F14A34 VA: 0x1F14A34
	public void .ctor(FriendAccountInfo accountInfo, ulong id, CallBackFriendType type) { }

	// RVA: 0x1F14A84 Offset: 0x1F14A84 VA: 0x1F14A84 Slot: 4
	public int CompareTo(object obj) { }
}
