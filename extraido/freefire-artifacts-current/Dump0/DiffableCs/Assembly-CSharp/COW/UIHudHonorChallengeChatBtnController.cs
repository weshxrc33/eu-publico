// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHonorChallengeChatBtnController : UIBaseController // TypeDefIndex: 21485
{

	// Fields
	private const string HonorChallengeChatWinIconSprite = "FF_UI_Emoji_yf_33";
	private const string HonorChallengeChatLoseIconSprite = "FF_UI_Emoji_yf_04";
	private UIHudHonorChallengeChatBtnView m_View; // 0xB0
	private uint m_ClickEffectUniqueID; // 0xB8
	private int m_ContinuousClickCount; // 0xBC
	private float m_CooldownStartTime; // 0xC0
	private bool m_IsInCooldown; // 0xC4

	// Methods

	// RVA: 0x35C6F08 Offset: 0x35C6F08 VA: 0x35C6F08
	public static ResourceID GetResourceID() { }

	// RVA: 0x35C6FBC Offset: 0x35C6FBC VA: 0x35C6FBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35C79A0 Offset: 0x35C79A0 VA: 0x35C79A0
	private void OnHonorChallengeChatBtnClick() { }

	// RVA: 0x35C7E14 Offset: 0x35C7E14 VA: 0x35C7E14
	private void StartHonorChallengeChatCooldown(float currentTime) { }

	// RVA: 0x35C8050 Offset: 0x35C8050 VA: 0x35C8050
	private void Update() { }

	// RVA: 0x35C8164 Offset: 0x35C8164 VA: 0x35C8164
	private void EndHonorChallengeChatCooldown() { }

	// RVA: 0x35C76C8 Offset: 0x35C76C8 VA: 0x35C76C8
	private void RefreshHonorChallengeChatNode() { }

	// RVA: 0x35C7EFC Offset: 0x35C7EFC VA: 0x35C7EFC
	private void SetHonorChallengeChatButtonInteractable(bool interactable) { }

	// RVA: 0x35C74E0 Offset: 0x35C74E0 VA: 0x35C74E0
	private void RefreshClickCount(bool playAnimation) { }

	// RVA: 0x35C7364 Offset: 0x35C7364 VA: 0x35C7364
	private void SetCooldownProgress(float progress) { }

	// RVA: 0x35C8230 Offset: 0x35C8230 VA: 0x35C8230 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35C7BB0 Offset: 0x35C7BB0 VA: 0x35C7BB0
	private void PlayHonorChallengeChatClickEffect() { }

	// RVA: 0x35C832C Offset: 0x35C832C VA: 0x35C832C
	private void DetachClickEffect() { }

	// RVA: 0x35C841C Offset: 0x35C841C VA: 0x35C841C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x35C7D90 Offset: 0x35C7D90 VA: 0x35C7D90
	private static bool DidLocalPlayerWinHonorChallengeLastRound(UIModelMatch modelMatch) { }

	// RVA: 0x35C8488 Offset: 0x35C8488 VA: 0x35C8488
	private void OnHonorChallengeBattleStarted() { }

	// RVA: 0x35C853C Offset: 0x35C853C VA: 0x35C853C
	private void OnHonorChallengeNewPhase(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x35C8608 Offset: 0x35C8608 VA: 0x35C8608
	public void .ctor() { }

	// RVA: 0x35C8690 Offset: 0x35C8690 VA: 0x35C8690
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35C8698 Offset: 0x35C8698 VA: 0x35C8698
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35C86A0 Offset: 0x35C86A0 VA: 0x35C86A0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
