// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureLeaderNoticePopupWindowController : UIPopupWindowController // TypeDefIndex: 16804
{

	// Fields
	private UIPaymentSquadTreasureLeaderNoticePopupWindowView m_View; // 0xF0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xF8
	private uint m_PlayOutVFX; // 0x100
	private uint m_PlayOutVFXDelayCall; // 0x104
	private List<UIPaymentSquadTreasureTeammateItemController> m_TeamItemCtrlList; // 0x108

	// Methods

	// RVA: 0x1F46DCC Offset: 0x1F46DCC VA: 0x1F46DCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F46E80 Offset: 0x1F46E80 VA: 0x1F46E80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F47714 Offset: 0x1F47714 VA: 0x1F47714 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F47224 Offset: 0x1F47224 VA: 0x1F47224
	private void RefreshContent() { }

	// RVA: 0x1F4781C Offset: 0x1F4781C VA: 0x1F4781C
	private void RefreshTeamName() { }

	// RVA: 0x1F479D8 Offset: 0x1F479D8 VA: 0x1F479D8
	private void RefreshTeamList() { }

	// RVA: 0x1F47DE4 Offset: 0x1F47DE4 VA: 0x1F47DE4
	private void OnOkBtnClick() { }

	// RVA: 0x1F48084 Offset: 0x1F48084 VA: 0x1F48084
	private void OnInviteBtnClick() { }

	// RVA: 0x1F481C0 Offset: 0x1F481C0 VA: 0x1F481C0
	private void OnIAPBtnClick() { }

	// RVA: 0x1F482FC Offset: 0x1F482FC VA: 0x1F482FC
	private void OnCloseBtnClick() { }

	// RVA: 0x1F47678 Offset: 0x1F47678 VA: 0x1F47678
	private void PlayInVFX() { }

	// RVA: 0x1F47E48 Offset: 0x1F47E48 VA: 0x1F47E48
	private void PlayOutVFX(Action callback) { }

	// RVA: 0x1F48368 Offset: 0x1F48368 VA: 0x1F48368
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F483F4 Offset: 0x1F483F4 VA: 0x1F483F4
	private void <RefreshContent>b__8_0() { }

	// RVA: 0x1F4846C Offset: 0x1F4846C VA: 0x1F4846C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F48474 Offset: 0x1F48474 VA: 0x1F48474
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16802
{

	// Fields
	public static readonly UIPaymentSquadTreasureLeaderNoticePopupWindowController.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__10_0; // 0x8
	public static Action <>9__12_0; // 0x10
	public static Action <>9__13_0; // 0x18

	// Methods

	// RVA: 0x1F4847C Offset: 0x1F4847C VA: 0x1F4847C
	private static void .cctor() { }

	// RVA: 0x1F484E0 Offset: 0x1F484E0 VA: 0x1F484E0
	public void .ctor() { }

	// RVA: 0x1F484E8 Offset: 0x1F484E8 VA: 0x1F484E8
	internal int <RefreshTeamList>b__10_0(TopUpMember a, TopUpMember b) { }

	// RVA: 0x1F48514 Offset: 0x1F48514 VA: 0x1F48514
	internal void <OnInviteBtnClick>b__12_0() { }

	// RVA: 0x1F48618 Offset: 0x1F48618 VA: 0x1F48618
	internal void <OnIAPBtnClick>b__13_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 16803
{

	// Fields
	public UIPaymentSquadTreasureLeaderNoticePopupWindowController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x1F48360 Offset: 0x1F48360 VA: 0x1F48360
	public void .ctor() { }

	// RVA: 0x1F48728 Offset: 0x1F48728 VA: 0x1F48728
	internal void <PlayOutVFX>b__0() { }
}
