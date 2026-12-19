// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDLLMChatMessageItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 17377
{

	// Fields
	private UIHUDLLMChatMessageItemView m_View; // 0xB0
	private LLMMessageInfo m_LLMMessageInfo; // 0xB8
	private bool isSelf; // 0xC0

	// Properties
	private int BannerOffsetX { get; }
	private int BannerOffsetY { get; }
	public Bounds bounds { get; }

	// Methods

	// RVA: 0x222571C Offset: 0x222571C VA: 0x222571C
	private int get_BannerOffsetX() { }

	// RVA: 0x222578C Offset: 0x222578C VA: 0x222578C
	private int get_BannerOffsetY() { }

	// RVA: 0x22257F8 Offset: 0x22257F8 VA: 0x22257F8
	public Bounds get_bounds() { }

	// RVA: 0x2225874 Offset: 0x2225874 VA: 0x2225874
	public static ResourceID GetResourceID() { }

	// RVA: 0x2225920 Offset: 0x2225920 VA: 0x2225920 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2225BC4 Offset: 0x2225BC4 VA: 0x2225BC4
	public void SetUIData(LLMMessageInfo info) { }

	// RVA: 0x2225D08 Offset: 0x2225D08 VA: 0x2225D08
	private void InitView() { }

	// RVA: 0x2225EC0 Offset: 0x2225EC0 VA: 0x2225EC0
	private void RefreshLayoutView(bool isSelf) { }

	// RVA: 0x2225F58 Offset: 0x2225F58 VA: 0x2225F58
	private void RefreshContentView(LLMMessageInfo info, bool isSelf, bool isloading) { }

	// RVA: 0x22262A8 Offset: 0x22262A8 VA: 0x22262A8
	private void AdjustChatTable2Layout(GameObject view, bool isSelf) { }

	// RVA: 0x22265B8 Offset: 0x22265B8 VA: 0x22265B8
	private void OnBannerClick() { }

	// RVA: 0x2226614 Offset: 0x2226614 VA: 0x2226614 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2226710 Offset: 0x2226710 VA: 0x2226710 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x22267A8 Offset: 0x22267A8 VA: 0x22267A8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x22268A0 Offset: 0x22268A0 VA: 0x22268A0
	public void .ctor() { }

	// RVA: 0x2226928 Offset: 0x2226928 VA: 0x2226928
	public void <>iFixBaseProxy_OnUIInit() { }
}
