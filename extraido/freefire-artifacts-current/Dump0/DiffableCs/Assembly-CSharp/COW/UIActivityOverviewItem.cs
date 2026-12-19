// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityOverviewItem : MonoBehaviour // TypeDefIndex: 15390
{

	// Fields
	public UIButton GoToBtn; // 0x20
	public UINetworkTexture AD; // 0x28
	public GameObject Tag; // 0x30
	public UILabel TagLabel; // 0x38
	public UISprite TagIconBg; // 0x40
	public UISprite TagIcon; // 0x48
	public GameObject RedPoint; // 0x50
	public UIButton BG; // 0x58
	public UIDragScrollView UIDragView; // 0x60
	public UILabel BtnLabel; // 0x68
	public UICountDownLabel CountDownLable; // 0x70
	public GameObject CountDownRoot; // 0x78
	public GameObject CountDownIcon; // 0x80
	public UITable CountDownTable; // 0x88
	private ClientActivityDesc m_ActivityDesc; // 0x90
	private UIModelActivity m_ActivityModel; // 0x98
	private string m_CategoryTitle; // 0xA0

	// Methods

	// RVA: 0x1977658 Offset: 0x1977658 VA: 0x1977658
	public void Init() { }

	// RVA: 0x19777E0 Offset: 0x19777E0 VA: 0x19777E0
	public void SetCategoryTitle(string title) { }

	// RVA: 0x1977848 Offset: 0x1977848 VA: 0x1977848
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x19778E4 Offset: 0x19778E4 VA: 0x19778E4
	private void RefreshOverviewItem() { }

	// RVA: 0x1978144 Offset: 0x1978144 VA: 0x1978144
	private void SetGotoBtn() { }

	// RVA: 0x19785EC Offset: 0x19785EC VA: 0x19785EC
	public void Reload() { }

	// RVA: 0x1977E4C Offset: 0x1977E4C VA: 0x1977E4C
	private void OnShowActivityTime() { }

	// RVA: 0x1977FF4 Offset: 0x1977FF4 VA: 0x1977FF4
	private void OnOutShowPeriod() { }

	// RVA: 0x1978644 Offset: 0x1978644 VA: 0x1978644
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x19786B0 Offset: 0x19786B0 VA: 0x19786B0
	private void OnGoToClick() { }

	// RVA: 0x1978458 Offset: 0x1978458 VA: 0x1978458
	private bool IsActivityRewardedAndHide() { }

	// RVA: 0x197898C Offset: 0x197898C VA: 0x197898C
	private void SendBannerClickLog(uint id) { }

	// RVA: 0x1978AE0 Offset: 0x1978AE0 VA: 0x1978AE0
	public void .ctor() { }
}
