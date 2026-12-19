// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RelationshipMessageInfo : IEventContext // TypeDefIndex: 26910
{

	// Fields
	public ulong AccoutID; // 0x10
	public ulong SendTimeStamp; // 0x18
	public EFriend.RelationType RelationType; // 0x20
	public UIRelationshipMsgType MsgType; // 0x24
	public bool IsRead; // 0x28
	private uint m_DelayCall; // 0x2C

	// Properties
	public FriendAccountInfo SendMsgAccountInfo { get; set; }

	// Methods

	// RVA: 0x4C39E5C Offset: 0x4C39E5C VA: 0x4C39E5C
	public FriendAccountInfo get_SendMsgAccountInfo() { }

	// RVA: 0x4C39F0C Offset: 0x4C39F0C VA: 0x4C39F0C
	private void set_SendMsgAccountInfo(FriendAccountInfo value) { }

	// RVA: 0x4C39F70 Offset: 0x4C39F70 VA: 0x4C39F70 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x4C3A060 Offset: 0x4C3A060 VA: 0x4C3A060
	private void SetMessageCountDown(float validTime, UIRelationshipMsgType msgType) { }

	// RVA: 0x4C3A1D8 Offset: 0x4C3A1D8 VA: 0x4C3A1D8
	private void InitMessage() { }

	// RVA: 0x4C3A350 Offset: 0x4C3A350 VA: 0x4C3A350
	public void ChangeCurrentMsgType(UIRelationshipMsgType msgType) { }

	// RVA: 0x4C3A498 Offset: 0x4C3A498 VA: 0x4C3A498
	public static RelationshipMessageInfo op_Implicit(SepcialFriendsAppsRes appsRes) { }

	// RVA: 0x4C3A574 Offset: 0x4C3A574 VA: 0x4C3A574
	public static RelationshipMessageInfo CreateRelationshipMessageInfo(RelatedFriendRequestNtf appsRes, UIRelationshipMsgType msgType) { }

	// RVA: 0x4C3A56C Offset: 0x4C3A56C VA: 0x4C3A56C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 26909
{

	// Fields
	public RelationshipMessageInfo <>4__this; // 0x10
	public UIRelationshipMsgType msgType; // 0x18

	// Methods

	// RVA: 0x4C3A1D0 Offset: 0x4C3A1D0 VA: 0x4C3A1D0
	public void .ctor() { }

	// RVA: 0x4C3A640 Offset: 0x4C3A640 VA: 0x4C3A640
	internal void <SetMessageCountDown>b__0() { }
}
