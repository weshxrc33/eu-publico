// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPopWindowFrameController : MonoBehaviour // TypeDefIndex: 18232
{

	// Fields
	public const string CONTENT_IN_ANIM_START_EVT_NAME = "ContentInAnimStart";
	public UIPanel m_MainPanel; // 0x20
	public UIButton BtnClose; // 0x28
	public UILabel LabelTitle; // 0x30
	public UIButton BtnRule; // 0x38
	private string m_RuleKey; // 0x40
	private UIPopWindowFrameStyle m_FrameStyle; // 0x48
	private UIBaseController m_ParentController; // 0x50

	// Methods

	// RVA: 0x26C1D04 Offset: 0x26C1D04 VA: 0x26C1D04
	public void InitFrame(UIBaseController parentController, UIPopWindowFrameStyle frameStyle) { }

	// RVA: 0x26C20E8 Offset: 0x26C20E8 VA: 0x26C20E8
	public void SetFrameDepth(int newDepth) { }

	// RVA: 0x26C215C Offset: 0x26C215C VA: 0x26C215C
	public void OnBtnRuleClick() { }

	// RVA: 0x26C2334 Offset: 0x26C2334 VA: 0x26C2334
	public void SetCloseBtnVisble(bool flag) { }

	// RVA: 0x26C242C Offset: 0x26C242C VA: 0x26C242C
	public void .ctor() { }
}
