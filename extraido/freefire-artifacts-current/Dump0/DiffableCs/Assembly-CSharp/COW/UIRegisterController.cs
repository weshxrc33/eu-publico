// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRegisterController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23247
{

	// Fields
	private UIRegisterView m_View; // 0xB0
	private UIRegisterController.RegisterState m_RegisterState; // 0xB8
	private string m_RegisterName; // 0xC0
	private uint m_RegisterAvatarID; // 0xC8
	private UICreateCharacterController m_CtrlCreateName; // 0xD0
	private UICheckIsNewbieOrVeteranController m_CtrlCheckIsNewbieOrVerteran; // 0xD8
	private UIModelLogin m_ModelLogin; // 0xE0
	private UIModelUser m_modelUser; // 0xE8
	private const float m_ExitAnimDuration = 9;
	private uint m_DelayCallExitAnimFinish; // 0xF0
	private uint m_DelayCallShowBtnClose; // 0xF4
	private float m_OpenCreateNameTime; // 0xF8
	public ulong m_AccountId; // 0x100
	private bool IsDefaultChooseNewbie; // 0x108
	private bool m_HasSubmitCraftlandPromotionChoice; // 0x109

	// Methods

	// RVA: 0x3EC8958 Offset: 0x3EC8958 VA: 0x3EC8958
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EC8A04 Offset: 0x3EC8A04 VA: 0x3EC8A04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EC9894 Offset: 0x3EC9894 VA: 0x3EC9894 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EC9C04 Offset: 0x3EC9C04 VA: 0x3EC9C04 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ECA158 Offset: 0x3ECA158 VA: 0x3ECA158 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EC92F8 Offset: 0x3EC92F8 VA: 0x3EC92F8
	private void OnSwitchRegisterState(UIRegisterController.RegisterState nextState) { }

	// RVA: 0x3ECA1E8 Offset: 0x3ECA1E8 VA: 0x3ECA1E8
	private void OnRegisterNameConfirm(string data0, uint data1) { }

	// RVA: 0x3ECA350 Offset: 0x3ECA350 VA: 0x3ECA350
	private void OnRegisterCheckNewbieVeteranConfirm(int value) { }

	// RVA: 0x3ECA05C Offset: 0x3ECA05C VA: 0x3ECA05C
	private bool IsCraftlandPromotionRegisterFlow() { }

	// RVA: 0x3ECA434 Offset: 0x3ECA434 VA: 0x3ECA434
	private void SubmitCraftlandPromotionNewbieChoice() { }

	// RVA: 0x3ECA4B4 Offset: 0x3ECA4B4 VA: 0x3ECA4B4
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3ECA0C4 Offset: 0x3ECA0C4 VA: 0x3ECA0C4
	private void SwitchCaption(string caption) { }

	// RVA: 0x3ECA9B8 Offset: 0x3ECA9B8 VA: 0x3ECA9B8
	private void OnBtnCloseClick() { }

	// RVA: 0x3ECAA1C Offset: 0x3ECAA1C VA: 0x3ECAA1C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3ECAAA4 Offset: 0x3ECAAA4 VA: 0x3ECAAA4
	private void <OnUIInit>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x3ECAB18 Offset: 0x3ECAB18 VA: 0x3ECAB18
	private void <ProcessAnimEvt>b__26_0() { }

	// RVA: 0x3ECABB4 Offset: 0x3ECABB4 VA: 0x3ECABB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ECABBC Offset: 0x3ECABBC VA: 0x3ECABBC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RegisterState // TypeDefIndex: 23246
{

	// Fields
	public int value__; // 0x0
	public const UIRegisterController.RegisterState None = 0;
	public const UIRegisterController.RegisterState NewbieVerteranCheck = 1;
	public const UIRegisterController.RegisterState Name = 2;
	public const UIRegisterController.RegisterState Finish = 3;
}
