// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class PlayerMoveEmoteStateLobby : StateMachineBehaviour // TypeDefIndex: 36953
{

	// Fields
	private UIMaleAvatar m_OwnerPlayer; // 0x18
	private float m_PrevTime; // 0x20
	private uint m_EmoteID; // 0x24
	private bool m_IsMoveEmote; // 0x28
	private float[] m_MoveEmoteFootStepTriggerTime; // 0x30
	private ResourceID m_FootStepRes; // 0x38
	private uint m_FootStepPlayingID; // 0x3C

	// Methods

	// RVA: 0x6A4C5D0 Offset: 0x6A4C5D0 VA: 0x6A4C5D0 Slot: 4
	public override void OnStateEnter(Animator MMJINPKFLFA, AnimatorStateInfo LBPBHILEIIG, int GKBLMFEOGJP) { }

	// RVA: 0x6A4C7DC Offset: 0x6A4C7DC VA: 0x6A4C7DC Slot: 5
	public override void OnStateUpdate(Animator MMJINPKFLFA, AnimatorStateInfo LBPBHILEIIG, int GKBLMFEOGJP) { }

	// RVA: 0x6A4CA30 Offset: 0x6A4CA30 VA: 0x6A4CA30 Slot: 6
	public override void OnStateExit(Animator MMJINPKFLFA, AnimatorStateInfo LBPBHILEIIG, int GKBLMFEOGJP) { }

	// RVA: 0x6A4CB30 Offset: 0x6A4CB30 VA: 0x6A4CB30
	private void OnDisable() { }

	// RVA: 0x6A4CBC8 Offset: 0x6A4CBC8 VA: 0x6A4CBC8
	public void .ctor() { }

	// RVA: 0x6A4CBD0 Offset: 0x6A4CBD0 VA: 0x6A4CBD0
	public void <>iFixBaseProxy_OnStateEnter(Animator P0, AnimatorStateInfo P1, int P2) { }

	// RVA: 0x6A4CC04 Offset: 0x6A4CC04 VA: 0x6A4CC04
	public void <>iFixBaseProxy_OnStateUpdate(Animator P0, AnimatorStateInfo P1, int P2) { }

	// RVA: 0x6A4CC38 Offset: 0x6A4CC38 VA: 0x6A4CC38
	public void <>iFixBaseProxy_OnStateExit(Animator P0, AnimatorStateInfo P1, int P2) { }
}
