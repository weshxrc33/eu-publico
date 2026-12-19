// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRBuildCardController : UIBaseController // TypeDefIndex: 16904
{

	// Fields
	private UIHUDHEXBRBuildCardView m_View; // 0xB0
	private IHexBuildCardInfo m_CardInfo; // 0xB8
	private byte m_SelectLv; // 0xC0
	private byte m_SlotIndex; // 0xC1
	private Action m_OnChosen; // 0xC8
	private bool m_Interactable; // 0xD0
	private const string RefreshEffectResName = "UIFX_UIHUDHEXBRBUILDCARD_REFRESH";
	private const string ChooseEffectResName = "UIFX_UIHUDHEXBRBUILDCARD_CHOOSE";
	private const string AnimInName = "UIFX_UIHUDHEXBRBuildCard_In";
	private const string AnimOutName = "UIFX_UIHUDHEXBRBuildCard_Out";
	private const float CardEffectLifetime = 0.3;

	// Methods

	// RVA: 0x1F9E63C Offset: 0x1F9E63C VA: 0x1F9E63C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F9E6F0 Offset: 0x1F9E6F0 VA: 0x1F9E6F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F9E9E0 Offset: 0x1F9E9E0 VA: 0x1F9E9E0
	public void SetChooseCallback(Action onChosen) { }

	// RVA: 0x1F9EA48 Offset: 0x1F9EA48 VA: 0x1F9EA48
	public void SetInteractable(bool interactable) { }

	// RVA: 0x1F9F04C Offset: 0x1F9F04C VA: 0x1F9F04C
	public void SetViewData(uint buildId, byte selectLv, byte slotIndex, bool playEnterAnim = true) { }

	// RVA: 0x1F9F934 Offset: 0x1F9F934 VA: 0x1F9F934
	public void PlayInAnimation() { }

	// RVA: 0x1F9FC80 Offset: 0x1F9FC80 VA: 0x1F9FC80
	public void ResetEnterPose() { }

	// RVA: 0x1F9FDEC Offset: 0x1F9FDEC VA: 0x1F9FDEC
	public void PlayOutAnimation() { }

	// RVA: 0x1F9FD0C Offset: 0x1F9FD0C VA: 0x1F9FD0C
	public void StopCardAnimation() { }

	// RVA: 0x1F9FE70 Offset: 0x1F9FE70 VA: 0x1F9FE70
	public bool IsCardAnimationPlaying() { }

	// RVA: 0x1F9FF5C Offset: 0x1F9FF5C VA: 0x1F9FF5C
	public void CompleteEnterAnimation() { }

	// RVA: 0x1FA0090 Offset: 0x1FA0090 VA: 0x1FA0090
	public void RefreshRerollTimes() { }

	// RVA: 0x1F9F9B8 Offset: 0x1F9F9B8 VA: 0x1F9F9B8
	private IHexBuildCardInfo ResolveCardInfo(uint buildId) { }

	// RVA: 0x1F9F73C Offset: 0x1F9F73C VA: 0x1F9F73C
	private void RefreshTag() { }

	// RVA: 0x1F9EC38 Offset: 0x1F9EC38 VA: 0x1F9EC38
	private void UpdateRefreshTimes() { }

	// RVA: 0x1F9FAEC Offset: 0x1F9FAEC VA: 0x1F9FAEC
	private void ReplayCardAnimation(string clipName) { }

	// RVA: 0x1FA00F0 Offset: 0x1FA00F0 VA: 0x1FA00F0
	private void PlayCardEffect(string resName) { }

	// RVA: 0x1FA0310 Offset: 0x1FA0310 VA: 0x1FA0310
	private void OnCardClick() { }

	// RVA: 0x1FA0618 Offset: 0x1FA0618 VA: 0x1FA0618
	private void OnRefreshButtonClick() { }

	// RVA: 0x1FA07C4 Offset: 0x1FA07C4 VA: 0x1FA07C4
	public void .ctor() { }

	// RVA: 0x1FA085C Offset: 0x1FA085C VA: 0x1FA085C
	public void <>iFixBaseProxy_OnUIInit() { }
}
