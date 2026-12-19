// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class DuoEmoteUtil // TypeDefIndex: 19815
{

	// Methods

	// RVA: 0x2D7EE8C Offset: 0x2D7EE8C VA: 0x2D7EE8C
	public static void SetAvatarPosInLobby(UIMaleAvatar inviter, UIMaleAvatar invitee, EmoteData emote, UIMaleAvatar localAvatar) { }

	// RVA: 0x2D7F3A0 Offset: 0x2D7F3A0 VA: 0x2D7F3A0
	private static float GetDuoDistance(UIMaleAvatar avatar, EmoteData emote) { }

	// RVA: 0x2D7F274 Offset: 0x2D7F274 VA: 0x2D7F274
	public static void SetAvatarRotByDuoEmoteType(UIMaleAvatar avatar, PIHHNDFLIFC type, bool isInvitee = false) { }

	[IDTag(1)]
	// RVA: 0x2D7F8AC Offset: 0x2D7F8AC VA: 0x2D7F8AC
	public static void SetLocalInviterPos(UIMaleAvatar inviter, EmoteData emote) { }

	[IDTag(0)]
	// RVA: 0x2D7F770 Offset: 0x2D7F770 VA: 0x2D7F770
	private static void SetLocalInviterPos(UIMaleAvatar inviter, float duoDistance) { }

	// RVA: 0x2D7F514 Offset: 0x2D7F514 VA: 0x2D7F514
	private static void SetLocalInviteePos(UIMaleAvatar invitee, float duoDistance) { }

	// RVA: 0x2D7F918 Offset: 0x2D7F918 VA: 0x2D7F918
	public static void SetPreviewDuoEmoteSpecificPos(UIMaleAvatar avatar, Vector3 specificPos) { }

	// RVA: 0x2D7F658 Offset: 0x2D7F658 VA: 0x2D7F658
	public static void SetLobbyDuoEmotePosOffset(UIMaleAvatar avatar, Vector3 offsetPos) { }
}
