// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudChatBoxController : UIHudNameBaseController // TypeDefIndex: 19311
{

	// Fields
	private UIHudChatboxView m_View; // 0x108
	private HMGPJFPFGNN m_TargetPlayerID; // 0x110
	private Player m_Player; // 0x128
	private uint m_DelayCallID; // 0x130
	private int m_StickWidth; // 0x134
	private int m_StickHeight; // 0x138
	private Vector3 m_DefaultStickerLocalPosition; // 0x13C
	private bool m_UseHudNameFollowNodePosition; // 0x148

	// Methods

	// RVA: 0x2B443B0 Offset: 0x2B443B0 VA: 0x2B443B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B4445C Offset: 0x2B4445C VA: 0x2B4445C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B44648 Offset: 0x2B44648 VA: 0x2B44648
	public void BindPlayer(HMGPJFPFGNN player_id, string msg) { }

	// RVA: 0x2B45088 Offset: 0x2B45088 VA: 0x2B45088
	public void UnBindPlayer() { }

	// RVA: 0x2B44DCC Offset: 0x2B44DCC VA: 0x2B44DCC
	private ChatStickerData GetStickerData(string message, out bool isSticker) { }

	// RVA: 0x2B4557C Offset: 0x2B4557C VA: 0x2B4557C
	private void BindStickerSprite(ChatStickerData stickerData) { }

	// RVA: 0x2B44F60 Offset: 0x2B44F60 VA: 0x2B44F60
	private void ResetStickerSprite() { }

	// RVA: 0x2B456C0 Offset: 0x2B456C0 VA: 0x2B456C0
	public bool IsValid() { }

	// RVA: 0x2B457A8 Offset: 0x2B457A8 VA: 0x2B457A8
	public bool IsBoundToPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x2B458B8 Offset: 0x2B458B8 VA: 0x2B458B8 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2B45A58 Offset: 0x2B45A58 VA: 0x2B45A58 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2B45AC0 Offset: 0x2B45AC0 VA: 0x2B45AC0 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x2B453D4 Offset: 0x2B453D4 VA: 0x2B453D4
	private void SetStickerLocalPositionForHudNameFollow(bool useHudNameFollowNode) { }

	// RVA: 0x2B451D0 Offset: 0x2B451D0 VA: 0x2B451D0
	private Transform GetTeammateChatBoxFollowNode() { }

	// RVA: 0x2B45BF0 Offset: 0x2B45BF0 VA: 0x2B45BF0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B45C54 Offset: 0x2B45C54 VA: 0x2B45C54 Slot: 76
	protected override bool IsVisibleWithZoneType(int zonetype) { }

	// RVA: 0x2B45CC0 Offset: 0x2B45CC0 VA: 0x2B45CC0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B45CC8 Offset: 0x2B45CC8 VA: 0x2B45CC8
	private void <BindPlayer>b__10_0() { }

	// RVA: 0x2B45E08 Offset: 0x2B45E08 VA: 0x2B45E08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B45E10 Offset: 0x2B45E10 VA: 0x2B45E10
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2B45E18 Offset: 0x2B45E18 VA: 0x2B45E18
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2B45E20 Offset: 0x2B45E20 VA: 0x2B45E20
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x2B45E28 Offset: 0x2B45E28 VA: 0x2B45E28
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B45E30 Offset: 0x2B45E30 VA: 0x2B45E30
	public bool <>iFixBaseProxy_IsVisibleWithZoneType(int P0) { }
}
