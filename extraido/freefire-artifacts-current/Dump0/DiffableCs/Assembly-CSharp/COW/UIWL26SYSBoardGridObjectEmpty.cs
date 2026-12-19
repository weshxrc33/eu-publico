// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSBoardGridObjectEmpty : UIWL26SYSBoardGridObject, UIModelWL26SYS.IWL26SYSBoardGridForceRefreshObject // TypeDefIndex: 15559
{

	// Fields
	private const string OPEN_ANIMATION = "UIFX_WL26_SYS_Empty_Open";
	private const float OPEN_EFFECT_DELAY = 0.16;
	private const float OPEN_EFFECT_DURATION = 1.2;
	private readonly Animation m_OpenAnimation; // 0x68
	private readonly Transform m_FriendAvatarTrans; // 0x70
	private readonly UILabel m_FriendNameLabel; // 0x78
	private readonly GameObject m_NameGo; // 0x80
	private readonly GameObject m_BubbleGo; // 0x88
	private readonly GameObject m_IconGo; // 0x90
	private IWL26SYSBoardGridDataEmpty m_Data; // 0x98
	private readonly UIModelFriends m_ModelFriends; // 0xA0
	private readonly UIModelWL26SYS m_ModelWL26SYS; // 0xA8
	private UIBaseHeadController m_FriendAvatar; // 0xB0
	private ulong m_FriendAccountId; // 0xB8
	private ulong m_RequestingAccountId; // 0xC0
	private bool m_IsDestroyed; // 0xC8
	private bool m_HasGiftDice; // 0xC9
	private uint m_BubbleKey; // 0xCC
	private uint m_OpenEffectDelayKey; // 0xD0
	private readonly float m_BubbleDuration; // 0xD4

	// Methods

	// RVA: 0x19FDE80 Offset: 0x19FDE80 VA: 0x19FDE80
	public void .ctor(GameObject gameObject, WL26SYSBoardGridView view, UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x19FE0C0 Offset: 0x19FE0C0 VA: 0x19FE0C0 Slot: 14
	public override void OnDestroy() { }

	// RVA: 0x19FE364 Offset: 0x19FE364 VA: 0x19FE364 Slot: 6
	public override void Init(IWL26SYSBoardGridData data) { }

	// RVA: 0x19FE4A8 Offset: 0x19FE4A8 VA: 0x19FE4A8 Slot: 7
	public override void Reset(IWL26SYSBoardGridData data) { }

	// RVA: 0x19FE574 Offset: 0x19FE574 VA: 0x19FE574
	private void PlayLoopEffect() { }

	// RVA: 0x19FE430 Offset: 0x19FE430 VA: 0x19FE430 Slot: 15
	public void ForceRefresh() { }

	// RVA: 0x19FEDB4 Offset: 0x19FEDB4 VA: 0x19FEDB4
	public float Refersh() { }

	// RVA: 0x19FEF58 Offset: 0x19FEF58 VA: 0x19FEF58
	private float PlayOpenAnimation() { }

	// RVA: 0x19FEC4C Offset: 0x19FEC4C VA: 0x19FEC4C
	private void SampleOpenAnimation(bool isOpen) { }

	// RVA: 0x19FE230 Offset: 0x19FE230 VA: 0x19FE230
	private void CancelOpenAnimation() { }

	// RVA: 0x19FF0E8 Offset: 0x19FF0E8 VA: 0x19FF0E8 Slot: 9
	public override void CancelPresentation() { }

	// RVA: 0x19FE6D0 Offset: 0x19FE6D0 VA: 0x19FE6D0
	private bool RefreshGiftDice() { }

	// RVA: 0x19FF24C Offset: 0x19FF24C VA: 0x19FF24C
	private void ApplyFriendInfo(BaseProfileInfo info) { }

	// RVA: 0x19FF164 Offset: 0x19FF164 VA: 0x19FF164
	private void SetIconVisible(bool visible) { }

	// RVA: 0x19FF4A0 Offset: 0x19FF4A0 VA: 0x19FF4A0 Slot: 12
	public override float PlayFlow(IWL26SYSBoardFlowData flow) { }

	[CompilerGenerated]
	// RVA: 0x19FF54C Offset: 0x19FF54C VA: 0x19FF54C
	private void <Refersh>b__26_0() { }

	// RVA: 0x19FF688 Offset: 0x19FF688 VA: 0x19FF688
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x19FF68C Offset: 0x19FF68C VA: 0x19FF68C
	public void <>iFixBaseProxy_Init(IWL26SYSBoardGridData P0) { }

	// RVA: 0x19FF690 Offset: 0x19FF690 VA: 0x19FF690
	public void <>iFixBaseProxy_Reset(IWL26SYSBoardGridData P0) { }

	// RVA: 0x19FF694 Offset: 0x19FF694 VA: 0x19FF694
	public void <>iFixBaseProxy_CancelPresentation() { }

	// RVA: 0x19FF6E8 Offset: 0x19FF6E8 VA: 0x19FF6E8
	public float <>iFixBaseProxy_PlayFlow(IWL26SYSBoardFlowData P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 15558
{

	// Fields
	public UIWL26SYSBoardGridObjectEmpty <>4__this; // 0x10
	public ulong senderAccountId; // 0x18

	// Methods

	// RVA: 0x19FF76C Offset: 0x19FF76C VA: 0x19FF76C
	public void .ctor() { }

	// RVA: 0x19FF774 Offset: 0x19FF774 VA: 0x19FF774
	internal void <RefreshGiftDice>b__0(List<AccountInfoBasic> infos) { }

	// RVA: 0x19FFA5C Offset: 0x19FFA5C VA: 0x19FFA5C
	internal void <RefreshGiftDice>b__1() { }
}
