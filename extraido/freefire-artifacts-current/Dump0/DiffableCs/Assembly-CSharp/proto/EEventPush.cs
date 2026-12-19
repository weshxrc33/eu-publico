// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EEventPush // TypeDefIndex: 7242
{

	// Methods

	// RVA: 0x3A8EC58 Offset: 0x3A8EC58 VA: 0x3A8EC58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventPushType // TypeDefIndex: 7241
{

	// Fields
	public int value__; // 0x0
	public const EEventPush.EventPushType EventPushType_NONE = 0;
	public const EEventPush.EventPushType EventPushType_OFFLINEGROUPINVITE_BUDDY = 1;
	public const EEventPush.EventPushType EventPushType_OFFLINEGROUPINVITE_MENTOR = 2;
	public const EEventPush.EventPushType EventPushType_OFFLINEGROUPINVITE_STUDENT = 3;
	public const EEventPush.EventPushType EventPushType_GROUPREMIND_CAPTAIN_START = 4;
	public const EEventPush.EventPushType EventPushType_GROUPREMIND_MEMBER_READY = 5;
	public const EEventPush.EventPushType EventPushType_OFFLINEFRIENDS_VETERAN_ONLINE = 6;
	public const EEventPush.EventPushType EventPushType_OFFLINEVETERANS_FRIEND_ONLINE = 7;
	public const EEventPush.EventPushType EventPushType_GROUPREMIND_RETURN_TO_LOBBY = 8;
	public const EEventPush.EventPushType EventPushType_PURCHASE_CLAN_PRIVILEGE = 9;
	public const EEventPush.EventPushType EventPushType_SECURE_MAILBOX_APPLY = 10;
	public const EEventPush.EventPushType EventPushType_SECURE_MAILBOX_UNBINDING = 11;
	public const EEventPush.EventPushType EventPushType_SECURE_MAILBOX_BINDING = 12;
	public const EEventPush.EventPushType EventPushType_ESPORTS_ROUND_START = 13;
	public const EEventPush.EventPushType EventPushType_BIGEVENT_TREASURE_HUNT = 14;
	public const EEventPush.EventPushType EventPushType_ESPORTS_CHECKIN = 15;
	public const EEventPush.EventPushType EventPushType_SPARK_COLLAB_RETURN_REMIND = 16;
	public const EEventPush.EventPushType EventPushType_OFFLINEGROUPINVITE_INTIMACY = 17;
}
