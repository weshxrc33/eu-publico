// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameAssistantLobbyRankingTipsBubbleController : UIRankingTipsBaseController // TypeDefIndex: 20939
{

	// Fields
	private UIGameAssistantLobbyRankingTipsBubbleView m_View; // 0x218
	public Transform m_AvatarTransform; // 0x220
	public bool IsInPetLobbyPanel; // 0x228
	private Camera m_Camera; // 0x230
	private Vector3 m_AvatarPos; // 0x238
	private Vector3 m_CameraPos; // 0x244
	private UIModelGroup m_ModelGroup; // 0x250
	private UIModelPet m_ModelPet; // 0x258
	private UIFrontEndScene m_CurrentScene; // 0x260
	private GameObject m_NoPetVFX; // 0x268
	private const string MAIN_ANIM_CLIP_DEFAULT = "UIFX_UIGameAssistantLobbyRankingTipsBubble_In_01";
	private const string MAIN_ANIM_CLIP_ACTIVITY_NOTICE = "UIFX_UIGameAssistantLobbyRankingTipsBubble_In_02_5S";

	// Methods

	// RVA: 0x32FB1E8 Offset: 0x32FB1E8 VA: 0x32FB1E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x32FB294 Offset: 0x32FB294 VA: 0x32FB294 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32FB5E0 Offset: 0x32FB5E0 VA: 0x32FB5E0
	private void InitCommonReference() { }

	// RVA: 0x32FBB24 Offset: 0x32FBB24 VA: 0x32FBB24 Slot: 58
	protected override void PlayMainAnimation() { }

	// RVA: 0x32FBCA0 Offset: 0x32FBCA0 VA: 0x32FBCA0 Slot: 59
	protected override void SkipActivityNoticeAnimation() { }

	// RVA: 0x32FBF2C Offset: 0x32FBF2C VA: 0x32FBF2C
	private void LateUpdate() { }

	// RVA: 0x32FC2E4 Offset: 0x32FC2E4 VA: 0x32FC2E4
	private void RequestHideGameAssistantBubble() { }

	// RVA: 0x32FC68C Offset: 0x32FC68C VA: 0x32FC68C Slot: 57
	protected override void RequestRestoreGameAssistantBubble() { }

	// RVA: 0x32FC430 Offset: 0x32FC430 VA: 0x32FC430
	public void UpdateTransform(Func<Vector3> getBubblePos) { }

	// RVA: 0x32FC7D8 Offset: 0x32FC7D8 VA: 0x32FC7D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32FC83C Offset: 0x32FC83C VA: 0x32FC83C
	public void .ctor() { }

	// RVA: 0x32FC8D8 Offset: 0x32FC8D8 VA: 0x32FC8D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32FC8E0 Offset: 0x32FC8E0 VA: 0x32FC8E0
	public void <>iFixBaseProxy_PlayMainAnimation() { }

	// RVA: 0x32FC8E8 Offset: 0x32FC8E8 VA: 0x32FC8E8
	public void <>iFixBaseProxy_SkipActivityNoticeAnimation() { }

	// RVA: 0x32FC8F0 Offset: 0x32FC8F0 VA: 0x32FC8F0
	public void <>iFixBaseProxy_RequestRestoreGameAssistantBubble() { }

	// RVA: 0x32FC8F8 Offset: 0x32FC8F8 VA: 0x32FC8F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
