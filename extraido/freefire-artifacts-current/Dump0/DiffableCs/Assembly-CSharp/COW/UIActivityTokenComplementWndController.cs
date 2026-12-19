// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityTokenComplementWndController : UIPopupWindowController // TypeDefIndex: 15430
{

	// Fields
	protected UILabel m_TitleLabel; // 0xF0
	protected UILabel m_TipsLabel; // 0xF8
	protected UILabel m_LimitLabel; // 0x100
	protected UILabel m_DescLabel; // 0x108
	protected Transform m_TokenItemContainer; // 0x110
	protected UIButton m_InfoBtn; // 0x118
	protected UIButton m_ConfirmBtn; // 0x120
	protected GameObject m_TipsItem; // 0x128
	protected UIButton m_TipsItemMask; // 0x130
	private UIStandardItemMAXBController m_ItemCtrl; // 0x138
	private Action<Vector3> m_OnConfirm; // 0x140
	private Action m_OnForceClose; // 0x148
	private uint m_TokenId; // 0x150
	private int m_ComplementNum; // 0x154
	private bool m_ClosedByConfirm; // 0x158

	// Methods

	// RVA: 0x19BE0D4 Offset: 0x19BE0D4 VA: 0x19BE0D4 Slot: 78
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19BE128 Offset: 0x19BE128 VA: 0x19BE128 Slot: 79
	protected virtual string GetTitleKey() { }

	// RVA: 0x19BE1A8 Offset: 0x19BE1A8 VA: 0x19BE1A8 Slot: 80
	protected virtual string GetTipsKey() { }

	// RVA: 0x19BE228 Offset: 0x19BE228 VA: 0x19BE228 Slot: 81
	protected virtual string GetLimitKey() { }

	// RVA: 0x19BE2A8 Offset: 0x19BE2A8 VA: 0x19BE2A8 Slot: 82
	protected virtual string GetHelpKey() { }

	// RVA: 0x19BE328 Offset: 0x19BE328 VA: 0x19BE328 Slot: 83
	protected virtual int GetPoolLimit() { }

	// RVA: 0x19BE40C Offset: 0x19BE40C VA: 0x19BE40C Slot: 84
	protected virtual UIStandardItemMAXBController OpenTokenItem(Transform parent) { }

	// RVA: 0x19BE4E4 Offset: 0x19BE4E4 VA: 0x19BE4E4 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	//  Slot: 85
	protected abstract void InitComponents();

	// RVA: 0x19BE590 Offset: 0x19BE590 VA: 0x19BE590 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19BE8DC Offset: 0x19BE8DC VA: 0x19BE8DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19BEBC0 Offset: 0x19BEBC0 VA: 0x19BEBC0 Slot: 65
	public override void BeforeForceClose() { }

	// RVA: 0x19BEC44 Offset: 0x19BEC44 VA: 0x19BEC44 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x19BED94 Offset: 0x19BED94 VA: 0x19BED94
	public void SetNotice(uint tokenId, int complementNum, Action<Vector3> onConfirm, Action onForceClose) { }

	// RVA: 0x19BF3C8 Offset: 0x19BF3C8 VA: 0x19BF3C8
	public Vector3 GetFlyStartWorldPosition() { }

	// RVA: 0x19BEE50 Offset: 0x19BEE50 VA: 0x19BEE50
	private void RefreshView() { }

	// RVA: 0x19BF49C Offset: 0x19BF49C VA: 0x19BF49C
	private void RefreshTokenItem() { }

	// RVA: 0x19BF694 Offset: 0x19BF694 VA: 0x19BF694
	private void OnClickInfo() { }

	// RVA: 0x19BF778 Offset: 0x19BF778 VA: 0x19BF778
	private void OnClickTipsMask() { }

	// RVA: 0x19BECA4 Offset: 0x19BECA4 VA: 0x19BECA4
	private void OnClickConfirm() { }

	// RVA: 0x19BF84C Offset: 0x19BF84C VA: 0x19BF84C
	protected void .ctor() { }

	// RVA: 0x19BF854 Offset: 0x19BF854 VA: 0x19BF854
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x19BF85C Offset: 0x19BF85C VA: 0x19BF85C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19BF864 Offset: 0x19BF864 VA: 0x19BF864
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19BF86C Offset: 0x19BF86C VA: 0x19BF86C
	public void <>iFixBaseProxy_BeforeForceClose() { }

	// RVA: 0x19BF874 Offset: 0x19BF874 VA: 0x19BF874
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
