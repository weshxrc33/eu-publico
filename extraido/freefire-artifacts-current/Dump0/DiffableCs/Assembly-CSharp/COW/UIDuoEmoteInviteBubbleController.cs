// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDuoEmoteInviteBubbleController : UIBaseController // TypeDefIndex: 20406
{

	// Fields
	private UIDuoEmoteInviteBubbleView m_View; // 0xB0
	private uint m_EmoteId; // 0xB8
	private GroupMemberInfo m_MemberInfo; // 0xC0
	private uint m_CountDownDelayCall; // 0xC8
	private float m_CountDownTimer; // 0xCC
	private ResourceID m_JoinRemindSFX; // 0xD0
	private GameObject m_JoinRemindSFXOBJ; // 0xD8

	// Methods

	// RVA: 0x3076E98 Offset: 0x3076E98 VA: 0x3076E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3076F44 Offset: 0x3076F44 VA: 0x3076F44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3077280 Offset: 0x3077280 VA: 0x3077280 Slot: 40
	public override void Hide() { }

	// RVA: 0x3077528 Offset: 0x3077528 VA: 0x3077528 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3077594 Offset: 0x3077594 VA: 0x3077594
	public void HideAndStopEmote() { }

	// RVA: 0x30776E4 Offset: 0x30776E4 VA: 0x30776E4
	public void HideWhenTimeOut() { }

	// RVA: 0x3077860 Offset: 0x3077860 VA: 0x3077860
	private void HideByAccountId(ulong accountId) { }

	// RVA: 0x307791C Offset: 0x307791C VA: 0x307791C
	private void HideWhenEmoteFinish(GEvent _data) { }

	// RVA: 0x3077A44 Offset: 0x3077A44 VA: 0x3077A44
	private void HideWhenShowEmotes(GEvent _data) { }

	// RVA: 0x3077B6C Offset: 0x3077B6C VA: 0x3077B6C
	public float SetData(uint emoteId, GroupMemberInfo memInfo) { }

	// RVA: 0x3077FC8 Offset: 0x3077FC8 VA: 0x3077FC8
	private void RefreshCountDown() { }

	// RVA: 0x30781DC Offset: 0x30781DC VA: 0x30781DC
	private void OnJoinBtnClick() { }

	// RVA: 0x3077410 Offset: 0x3077410 VA: 0x3077410
	private void StopJoinRemindSFX() { }

	// RVA: 0x307827C Offset: 0x307827C VA: 0x307827C
	public void .ctor() { }

	// RVA: 0x3078358 Offset: 0x3078358 VA: 0x3078358
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3078360 Offset: 0x3078360 VA: 0x3078360
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3078368 Offset: 0x3078368 VA: 0x3078368
	public void <>iFixBaseProxy_OnUIDestory() { }
}
