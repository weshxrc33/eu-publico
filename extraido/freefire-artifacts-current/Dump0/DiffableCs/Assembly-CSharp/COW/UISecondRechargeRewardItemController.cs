// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISecondRechargeRewardItemController : UIBaseController // TypeDefIndex: 23461
{

	// Fields
	private UISecondRechargeRewardItemView m_View; // 0xB0
	private uint m_DelayCallID; // 0xB8
	private bool m_IsRequestResponse; // 0xBC
	private BaseItemInfo m_BaseItemInfo; // 0xC0
	private int m_Index; // 0xC8
	private uint m_ItemId; // 0xCC
	private ClientActivityDesc m_ActivityDesc; // 0xD0
	private UISecondRechargeRewardItemController.OperateStatus m_OpState; // 0xD8

	// Methods

	// RVA: 0x3FCEC90 Offset: 0x3FCEC90 VA: 0x3FCEC90
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FCED3C Offset: 0x3FCED3C VA: 0x3FCED3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FCF08C Offset: 0x3FCF08C VA: 0x3FCF08C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FCD800 Offset: 0x3FCD800 VA: 0x3FCD800
	public void SetData(ClientActivityDesc activity, int index) { }

	// RVA: 0x3FCF004 Offset: 0x3FCF004 VA: 0x3FCF004
	private void ShowPreviewBtn(bool flag) { }

	// RVA: 0x3FCDF88 Offset: 0x3FCDF88 VA: 0x3FCDF88
	public void OnClickCliam() { }

	// RVA: 0x3FCF14C Offset: 0x3FCF14C VA: 0x3FCF14C
	private void OnClickItem() { }

	// RVA: 0x3FCF28C Offset: 0x3FCF28C VA: 0x3FCF28C
	private void OnPreviewBtnClick() { }

	// RVA: 0x3FCE808 Offset: 0x3FCE808 VA: 0x3FCE808
	public void SetSelectState(bool select) { }

	// RVA: 0x3FCE884 Offset: 0x3FCE884 VA: 0x3FCE884
	public int GetIndex() { }

	// RVA: 0x3FCF524 Offset: 0x3FCF524 VA: 0x3FCF524
	private void RequestAward() { }

	// RVA: 0x3FCDBD0 Offset: 0x3FCDBD0 VA: 0x3FCDBD0
	public void UpdateUI(uint state) { }

	// RVA: 0x3FCF704 Offset: 0x3FCF704 VA: 0x3FCF704
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3FCF78C Offset: 0x3FCF78C VA: 0x3FCF78C
	private void <RequestAward>b__19_0() { }

	// RVA: 0x3FCF798 Offset: 0x3FCF798 VA: 0x3FCF798
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FCF7A0 Offset: 0x3FCF7A0 VA: 0x3FCF7A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 23459
{

	// Fields
	public int value__; // 0x0
	public const UISecondRechargeRewardItemController.OperateStatus None = 0;
	public const UISecondRechargeRewardItemController.OperateStatus GoTo = 1;
	public const UISecondRechargeRewardItemController.OperateStatus UnFinished = 2;
	public const UISecondRechargeRewardItemController.OperateStatus Available = 3;
	public const UISecondRechargeRewardItemController.OperateStatus Received = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23460
{

	// Fields
	public static readonly UISecondRechargeRewardItemController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x3FCF7A8 Offset: 0x3FCF7A8 VA: 0x3FCF7A8
	private static void .cctor() { }

	// RVA: 0x3FCF80C Offset: 0x3FCF80C VA: 0x3FCF80C
	public void .ctor() { }

	// RVA: 0x3FCF814 Offset: 0x3FCF814 VA: 0x3FCF814
	internal BaseItemInfo <OnClickCliam>b__14_0(AwardDesc s) { }
}
