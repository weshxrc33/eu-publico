// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICustomRoomRecruitController : UIPopupWindowController // TypeDefIndex: 18485
{

	// Fields
	private UICustomRoomRecruitView m_View; // 0xF0
	private UIModelRecruit m_ModelRecruit; // 0xF8
	private UIModelChat m_ModelChat; // 0x100
	private UIModelGroup m_ModelGroup; // 0x108
	private UIModelMapOpeningInfo m_ModelMap; // 0x110
	private UIModelCustomRoom m_ModelCustomRoom; // 0x118
	private uint m_WorldDelayCallID; // 0x120
	private bool m_HasWorldToggleInit; // 0x124
	private bool m_LastInCDState; // 0x125
	private StringBuilder m_Builder; // 0x128
	private const float GREY_ALPHA = 0.4;
	private bool m_FirstRecruit; // 0x130

	// Methods

	// RVA: 0x27B36C8 Offset: 0x27B36C8 VA: 0x27B36C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x27B377C Offset: 0x27B377C VA: 0x27B377C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27B45D4 Offset: 0x27B45D4 VA: 0x27B45D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27B3D60 Offset: 0x27B3D60 VA: 0x27B3D60
	private void InitRoomRecruitView() { }

	// RVA: 0x27B3F08 Offset: 0x27B3F08 VA: 0x27B3F08
	private void InitSendToView() { }

	// RVA: 0x27B4698 Offset: 0x27B4698 VA: 0x27B4698
	private void OnRecruitBtnClick() { }

	// RVA: 0x27B4978 Offset: 0x27B4978 VA: 0x27B4978
	private void OnStopRecruitBtnClick() { }

	// RVA: 0x27B4A0C Offset: 0x27B4A0C VA: 0x27B4A0C
	private void OnChannelWorldToggleChange() { }

	// RVA: 0x27B4ADC Offset: 0x27B4ADC VA: 0x27B4ADC
	private void OnChannelWorldToggleChangeWithTips(bool needTips = true) { }

	// RVA: 0x27B4D90 Offset: 0x27B4D90 VA: 0x27B4D90
	private void OnChannelClanToggleChange() { }

	// RVA: 0x27B4208 Offset: 0x27B4208 VA: 0x27B4208
	private void UpdateSendChannelView() { }

	// RVA: 0x27B4F90 Offset: 0x27B4F90 VA: 0x27B4F90
	private void DefaultWorldState() { }

	// RVA: 0x27B50D8 Offset: 0x27B50D8 VA: 0x27B50D8
	private void OnGetRecruitInfo() { }

	// RVA: 0x27B51E8 Offset: 0x27B51E8 VA: 0x27B51E8
	public void .ctor() { }

	// RVA: 0x27B5268 Offset: 0x27B5268 VA: 0x27B5268
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27B5270 Offset: 0x27B5270 VA: 0x27B5270
	public void <>iFixBaseProxy_OnUIDestory() { }
}
