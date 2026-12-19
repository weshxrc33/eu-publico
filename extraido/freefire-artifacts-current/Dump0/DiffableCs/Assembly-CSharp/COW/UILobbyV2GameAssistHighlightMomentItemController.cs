// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2GameAssistHighlightMomentItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22586
{

	// Fields
	private const string PostReviewOnlyIconName = "UI_Assistant_icon_Review";
	private UILobbyV2GameAssistHighlightMomentItemView m_View; // 0xD0
	private AssistHighlightMomentInfo m_Info; // 0xD8
	private ulong m_DisplayMatchId; // 0xE0
	private UIButton m_GotoPostReviewBtn; // 0xE8

	// Methods

	// RVA: 0x3B7D4EC Offset: 0x3B7D4EC VA: 0x3B7D4EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B7D5A0 Offset: 0x3B7D5A0 VA: 0x3B7D5A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B7D86C Offset: 0x3B7D86C VA: 0x3B7D86C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B7D9C8 Offset: 0x3B7D9C8 VA: 0x3B7D9C8 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B7DC6C Offset: 0x3B7DC6C VA: 0x3B7DC6C
	private void RefreshActionState() { }

	// RVA: 0x3B7E600 Offset: 0x3B7E600 VA: 0x3B7E600
	private void SetMatchTime() { }

	// RVA: 0x3B7DEA4 Offset: 0x3B7DEA4 VA: 0x3B7DEA4
	private void SetHighlightIcon(ulong matchId) { }

	// RVA: 0x3B7E134 Offset: 0x3B7E134 VA: 0x3B7E134
	private void SetModeName(ulong matchId) { }

	// RVA: 0x3B7E40C Offset: 0x3B7E40C VA: 0x3B7E40C
	private void SetHighlightLabel(ulong matchId) { }

	// RVA: 0x3B7E78C Offset: 0x3B7E78C VA: 0x3B7E78C
	private void OnGotoBtnClick() { }

	// RVA: 0x3B7E900 Offset: 0x3B7E900 VA: 0x3B7E900
	private void OnGotoPostReviewBtnClick() { }

	// RVA: 0x3B7EAE8 Offset: 0x3B7EAE8 VA: 0x3B7EAE8
	private bool HasOpenedMatchReview() { }

	// RVA: 0x3B7ED3C Offset: 0x3B7ED3C VA: 0x3B7ED3C
	public void .ctor() { }

	// RVA: 0x3B7ED44 Offset: 0x3B7ED44 VA: 0x3B7ED44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B7ED4C Offset: 0x3B7ED4C VA: 0x3B7ED4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3B7ED54 Offset: 0x3B7ED54 VA: 0x3B7ED54
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
