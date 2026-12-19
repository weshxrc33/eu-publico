// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWL26SYSSendGiftPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15644
{

	// Fields
	private UIWL26SYSSendGiftPopupWndView m_View; // 0xF0
	private UIModelWL26SYS m_ModelWL26SYS; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private bool isForceRefersh; // 0x108
	private List<WL26SysFriendInfo> m_FriendInfoList; // 0x110
	private UIBaseHeadController m_SelfHeadController; // 0x118
	private UIBaseHeadController m_FriendGiftHeadController; // 0x120
	private GameObject m_HandEffect; // 0x128
	private uint m_GiftEffectEndDelayKey; // 0x130
	private uint m_SelfShowDelayKey; // 0x134
	private bool m_IsGiftEffectPlaying; // 0x138
	private const float GIFT_EFFECT_FALLBACK_DURATION = 3;

	// Methods

	// RVA: 0x1A390CC Offset: 0x1A390CC VA: 0x1A390CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A39178 Offset: 0x1A39178 VA: 0x1A39178 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A39584 Offset: 0x1A39584 VA: 0x1A39584 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1A3961C Offset: 0x1A3961C VA: 0x1A3961C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A3977C Offset: 0x1A3977C VA: 0x1A3977C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1A397D4 Offset: 0x1A397D4 VA: 0x1A397D4 Slot: 80
	protected virtual void InitTable2Template() { }

	// RVA: 0x1A398C8 Offset: 0x1A398C8 VA: 0x1A398C8
	private void OnClickCloseBtn() { }

	// RVA: 0x1A39924 Offset: 0x1A39924 VA: 0x1A39924
	private void OnClickEmptyFriendBtn() { }

	// RVA: 0x1A399FC Offset: 0x1A399FC VA: 0x1A399FC
	public void SetState(bool isRefersh, uint goldenDice) { }

	// RVA: 0x1A39C04 Offset: 0x1A39C04 VA: 0x1A39C04
	private ulong[] GetFriendAccountIdsSortedByIntimacy() { }

	// RVA: 0x1A39B18 Offset: 0x1A39B18 VA: 0x1A39B18
	private void RefreshFriendContainer() { }

	// RVA: 0x1A39A80 Offset: 0x1A39A80 VA: 0x1A39A80
	private void ApplayGoldenDice(uint goldenDice) { }

	// RVA: 0x1A39ED8 Offset: 0x1A39ED8 VA: 0x1A39ED8
	private void RequestFriendInfo(ulong[] friendAccountIds) { }

	// RVA: 0x1A39F64 Offset: 0x1A39F64 VA: 0x1A39F64
	private void LoadFriendInfoList() { }

	// RVA: 0x1A3A278 Offset: 0x1A3A278 VA: 0x1A3A278
	private void RefreshFriendInfoList() { }

	// RVA: 0x1A3A474 Offset: 0x1A3A474 VA: 0x1A3A474
	private void PlaySendGoldenDiceSuccessEffect(ulong friendId) { }

	// RVA: 0x1A3A744 Offset: 0x1A3A744 VA: 0x1A3A744
	private void RefreshGiftEffectProfile(ulong friendId) { }

	// RVA: 0x1A3ACC4 Offset: 0x1A3ACC4 VA: 0x1A3ACC4
	private void PlayHandEffect() { }

	// RVA: 0x1A3B0EC Offset: 0x1A3B0EC VA: 0x1A3B0EC
	private float GetGiftEffectDuration(GameObject effect, out float eventTime) { }

	// RVA: 0x1A3B300 Offset: 0x1A3B300 VA: 0x1A3B300
	private void ShowSelfContainer(float eventTime) { }

	// RVA: 0x1A3B498 Offset: 0x1A3B498 VA: 0x1A3B498
	private void ScheduleGiftEffectEnd(float duration) { }

	// RVA: 0x1A3B5F8 Offset: 0x1A3B5F8 VA: 0x1A3B5F8
	private void OnGiftEffectEnd() { }

	// RVA: 0x1A3AFD8 Offset: 0x1A3AFD8 VA: 0x1A3AFD8
	private void DestroyHandEffect() { }

	// RVA: 0x1A39680 Offset: 0x1A39680 VA: 0x1A39680
	private void ClearGiftEffect() { }

	// RVA: 0x1A3B70C Offset: 0x1A3B70C VA: 0x1A3B70C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A3B954 Offset: 0x1A3B954 VA: 0x1A3B954 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A3BA08 Offset: 0x1A3BA08 VA: 0x1A3BA08
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1A3BA10 Offset: 0x1A3BA10 VA: 0x1A3BA10
	private UITable2.IUITable2Item <InitTable2Template>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x1A3BAC4 Offset: 0x1A3BAC4 VA: 0x1A3BAC4
	private void <ShowSelfContainer>b__31_0() { }

	// RVA: 0x1A3BB08 Offset: 0x1A3BB08 VA: 0x1A3BB08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A3BB10 Offset: 0x1A3BB10 VA: 0x1A3BB10
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1A3BB18 Offset: 0x1A3BB18 VA: 0x1A3BB18
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A3BB20 Offset: 0x1A3BB20 VA: 0x1A3BB20
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15643
{

	// Fields
	public static readonly UIWL26SYSSendGiftPopupWndController.<>c <>9; // 0x0
	public static Comparison<FriendAccountInfo> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x1A3BB28 Offset: 0x1A3BB28 VA: 0x1A3BB28
	private static void .cctor() { }

	// RVA: 0x1A3BB8C Offset: 0x1A3BB8C VA: 0x1A3BB8C
	public void .ctor() { }

	// RVA: 0x1A3BB94 Offset: 0x1A3BB94 VA: 0x1A3BB94
	internal int <GetFriendAccountIdsSortedByIntimacy>b__21_0(FriendAccountInfo a, FriendAccountInfo b) { }
}
