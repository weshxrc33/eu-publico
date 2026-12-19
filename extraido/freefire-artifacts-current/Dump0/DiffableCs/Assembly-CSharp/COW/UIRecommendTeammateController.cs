// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecommendTeammateController : UIBaseController // TypeDefIndex: 23232
{

	// Fields
	private UIRecommendTeammateView m_View; // 0xB0
	private const int AUTO_SHOW_DETAIL_COUNTDOWN = 10;
	private ulong m_UserID; // 0xB8
	private TeammateStats m_Target; // 0xC0
	private bool m_Confirm; // 0xC8
	private const string PRIMENICKNAMEKEY = "[x1.5][S0][-]{0}";
	private float m_CountDownTime; // 0xCC
	private bool m_IsInvite; // 0xD0
	private bool m_IsLeaderBoardTitleShowed; // 0xD1
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xD8
	private GameObject m_PrimeAvatarFrame; // 0xE0
	private ResourceID m_AvatarFrameRes; // 0xE8

	// Methods

	// RVA: 0x3EAA36C Offset: 0x3EAA36C VA: 0x3EAA36C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EAA418 Offset: 0x3EAA418 VA: 0x3EAA418 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EAA720 Offset: 0x3EAA720 VA: 0x3EAA720
	public void Update() { }

	// RVA: 0x3EAAA1C Offset: 0x3EAAA1C VA: 0x3EAAA1C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3EAA9AC Offset: 0x3EAA9AC VA: 0x3EAA9AC
	private void CloseUI(bool isConfirm = false) { }

	// RVA: 0x3EAAA8C Offset: 0x3EAAA8C VA: 0x3EAAA8C
	private void SendEventLog(bool isClick) { }

	// RVA: 0x3EAADE4 Offset: 0x3EAADE4 VA: 0x3EAADE4
	private void OnClickConfirmBtn() { }

	// RVA: 0x3EAAF88 Offset: 0x3EAAF88 VA: 0x3EAAF88
	private void SendJoin() { }

	// RVA: 0x3EAAEBC Offset: 0x3EAAEBC VA: 0x3EAAEBC
	private void SendInvite() { }

	// RVA: 0x3EAA928 Offset: 0x3EAA928 VA: 0x3EAA928
	private bool CanUpdateCountDown() { }

	// RVA: 0x3EAB054 Offset: 0x3EAB054 VA: 0x3EAB054 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3EAB0C8 Offset: 0x3EAB0C8 VA: 0x3EAB0C8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3EAB13C Offset: 0x3EAB13C VA: 0x3EAB13C
	private void OnClickClose() { }

	// RVA: 0x3EAB1E4 Offset: 0x3EAB1E4 VA: 0x3EAB1E4
	public void SetData(TeammateStats res, bool isTargetSingle, uint gameMode) { }

	// RVA: 0x3EAC820 Offset: 0x3EAC820 VA: 0x3EAC820
	private string BuildText(CriticalBehaviorInfo behavior) { }

	// RVA: 0x3EAC490 Offset: 0x3EAC490 VA: 0x3EAC490
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3EACA20 Offset: 0x3EACA20 VA: 0x3EACA20
	public void .ctor() { }

	// RVA: 0x3EACAA8 Offset: 0x3EACAA8 VA: 0x3EACAA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EACAB0 Offset: 0x3EACAB0 VA: 0x3EACAB0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3EACAB8 Offset: 0x3EACAB8 VA: 0x3EACAB8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3EACAC0 Offset: 0x3EACAC0 VA: 0x3EACAC0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
