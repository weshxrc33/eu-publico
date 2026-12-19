// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class FrontEndPreviewDetailSkillInfoPanelBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<FrontEndPreviewDetailSkillInfoPanelBaseView> // TypeDefIndex: 24176
{

	// Fields
	private AvatarSkillData m_AvatarSkillData; // 0xD8
	private uint m_DelayCallID; // 0xE0
	private const int BGPADDDING = 14;
	private bool m_IsScrollViewMoving; // 0xE4
	private float m_OriginalScrollViewYPosition; // 0xE8
	private float m_RealScrollViewHeight; // 0xEC
	private float m_OriginalScrollViewHeight; // 0xF0
	private const int m_OriginalPanelDepth = 50;

	// Methods

	// RVA: 0x42C4DB0 Offset: 0x42C4DB0 VA: 0x42C4DB0 Slot: 57
	protected override void InitView() { }

	// RVA: 0x42C4FB4 Offset: 0x42C4FB4 VA: 0x42C4FB4
	private void OnScrollViewDragStarted() { }

	// RVA: 0x42C5054 Offset: 0x42C5054 VA: 0x42C5054
	public void RefreshPetSkillInfo(uint skillID) { }

	// RVA: 0x42C53CC Offset: 0x42C53CC VA: 0x42C53CC
	public void RefreshAvatarSkillInfo(AvatarSkillData avatarSkillData) { }

	// RVA: 0x42C5294 Offset: 0x42C5294 VA: 0x42C5294
	private void ResetOnRefresh() { }

	// RVA: 0x42C56B0 Offset: 0x42C56B0 VA: 0x42C56B0
	private void SetScrollViewMoving() { }

	// RVA: 0x42C5824 Offset: 0x42C5824 VA: 0x42C5824
	private void OnScrollViewPositionFinish() { }

	// RVA: 0x42C5600 Offset: 0x42C5600 VA: 0x42C5600
	private void SetBg() { }

	// RVA: 0x42C589C Offset: 0x42C589C VA: 0x42C589C
	private void DescLabelCallBack(int lines) { }

	// RVA: 0x42C59E4 Offset: 0x42C59E4 VA: 0x42C59E4
	private void OnSkillBtnClick() { }

	// RVA: 0x42C5FA8 Offset: 0x42C5FA8 VA: 0x42C5FA8
	public void Update() { }

	// RVA: 0x42C6078 Offset: 0x42C6078 VA: 0x42C6078
	public void SetScrollViewPanelDepth(int depth) { }

	// RVA: 0x42C60F4 Offset: 0x42C60F4 VA: 0x42C60F4
	protected void .ctor() { }

	// RVA: 0x42C614C Offset: 0x42C614C VA: 0x42C614C
	public void <>iFixBaseProxy_InitView() { }
}
