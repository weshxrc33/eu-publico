// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BooyahPassShareExpData : IComparable // TypeDefIndex: 24754
{

	// Fields
	private uint m_Level; // 0x10
	private uint m_ReceiveTimes; // 0x14
	private bool m_CanClaim; // 0x18
	private bool m_CanSend; // 0x19
	private BooyahPassShareExpStatus m_Status; // 0x1C
	private ulong m_AccoutnID; // 0x20
	private FriendAccountInfo m_AccountInfo; // 0x28
	private BooyahPassStatusType m_CurrentPassStatus; // 0x30
	private BooyahPassFriendType m_FrinedType; // 0x34
	private bool m_IsSameVersion; // 0x38

	// Properties
	public FriendAccountInfo AccountInfo { get; }
	public uint Level { get; }
	public uint ReceiveTimes { get; }
	public BooyahPassShareExpStatus Status { get; }
	public ulong AccountID { get; }
	public BooyahPassStatusType CurrentPassStatus { get; }
	public uint FriendType { get; }
	public bool IsSameVersion { get; }

	// Methods

	// RVA: 0x44D7BBC Offset: 0x44D7BBC VA: 0x44D7BBC
	public FriendAccountInfo get_AccountInfo() { }

	// RVA: 0x44D7C14 Offset: 0x44D7C14 VA: 0x44D7C14
	public uint get_Level() { }

	// RVA: 0x44D7C6C Offset: 0x44D7C6C VA: 0x44D7C6C
	public uint get_ReceiveTimes() { }

	// RVA: 0x44D7CC4 Offset: 0x44D7CC4 VA: 0x44D7CC4
	public BooyahPassShareExpStatus get_Status() { }

	// RVA: 0x44D7D1C Offset: 0x44D7D1C VA: 0x44D7D1C
	public ulong get_AccountID() { }

	// RVA: 0x44D7D74 Offset: 0x44D7D74 VA: 0x44D7D74
	public BooyahPassStatusType get_CurrentPassStatus() { }

	// RVA: 0x44D7DCC Offset: 0x44D7DCC VA: 0x44D7DCC
	public uint get_FriendType() { }

	// RVA: 0x44D7E24 Offset: 0x44D7E24 VA: 0x44D7E24
	public bool get_IsSameVersion() { }

	// RVA: 0x44D7E7C Offset: 0x44D7E7C VA: 0x44D7E7C
	public void .ctor(uint level, FriendAccountInfo accountInfo, ulong id, BooyahPassStatusType currentPassStatus) { }

	// RVA: 0x44D82BC Offset: 0x44D82BC VA: 0x44D82BC
	public void SetReceiveTimes(uint receiveTimes) { }

	// RVA: 0x44D831C Offset: 0x44D831C VA: 0x44D831C
	public void SetClaimData(bool canclaim) { }

	// RVA: 0x44D81D0 Offset: 0x44D81D0 VA: 0x44D81D0
	private void SetReleaseVersion() { }

	// RVA: 0x44D8380 Offset: 0x44D8380 VA: 0x44D8380 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x44D8938 Offset: 0x44D8938 VA: 0x44D8938
	public void SetSharedExpClaimed() { }

	// RVA: 0x44D8990 Offset: 0x44D8990 VA: 0x44D8990
	public void SetSharedExpSended() { }

	// RVA: 0x44D7F04 Offset: 0x44D7F04 VA: 0x44D7F04
	public void SetStatus() { }

	// RVA: 0x44D80A4 Offset: 0x44D80A4 VA: 0x44D80A4
	private void SetFriendType() { }

	// RVA: 0x44D89E8 Offset: 0x44D89E8 VA: 0x44D89E8
	public void SetAccountInfo(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 24753
{

	// Fields
	public ulong accoutnID; // 0x10
	public ulong otherAccountID; // 0x18

	// Methods

	// RVA: 0x44D8930 Offset: 0x44D8930 VA: 0x44D8930
	public void .ctor() { }

	// RVA: 0x44D8A50 Offset: 0x44D8A50 VA: 0x44D8A50
	internal bool <CompareTo>b__0(TeamMemberWithAccountInfo e) { }

	// RVA: 0x44D8A80 Offset: 0x44D8A80 VA: 0x44D8A80
	internal bool <CompareTo>b__1(TeamMemberWithAccountInfo e) { }
}
