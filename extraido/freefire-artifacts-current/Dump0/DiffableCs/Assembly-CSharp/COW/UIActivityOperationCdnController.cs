// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityOperationCdnController : UIBaseController // TypeDefIndex: 15385
{

	// Methods

	// RVA: 0x1964C00 Offset: 0x1964C00 VA: 0x1964C00
	protected void ResetOperateStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1974724 Offset: 0x1974724 VA: 0x1974724
	protected void HideCountdownDisplay(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x19749D8 Offset: 0x19749D8 VA: 0x19749D8
	protected void UpdateCountdownDisplay(UIActivityOperationCdnController.OperationCdnGo go, ulong startTime) { }

	// RVA: 0x196535C Offset: 0x196535C VA: 0x196535C
	protected void SetNotStartStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1964F7C Offset: 0x1964F7C VA: 0x1964F7C
	protected void SetNotStartCountdownStatus(UIActivityOperationCdnController.OperationCdnGo go, ulong startTime) { }

	// RVA: 0x1965560 Offset: 0x1965560 VA: 0x1965560
	protected void SetGoToStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1965704 Offset: 0x1965704 VA: 0x1965704
	protected void SetUnClaimableStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x19658A8 Offset: 0x19658A8 VA: 0x19658A8
	protected void SetClaimableStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1965A14 Offset: 0x1965A14 VA: 0x1965A14
	protected void SetClaimedStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1965CF8 Offset: 0x1965CF8 VA: 0x1965CF8
	protected void SetExpiredStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1974E1C Offset: 0x1974E1C VA: 0x1974E1C
	protected void SetCompleteStatus(UIActivityOperationCdnController.OperationCdnGo go) { }

	// RVA: 0x1974C6C Offset: 0x1974C6C VA: 0x1974C6C
	protected static void TryApplyCdn(UINetworkTexture tex, string url, GameObject fallbackOperate) { }

	// RVA: 0x197464C Offset: 0x197464C VA: 0x197464C
	protected static void HideCdn(UINetworkTexture tex) { }

	// RVA: 0x1964ED4 Offset: 0x1964ED4 VA: 0x1964ED4
	protected static bool IsActivityGroupInPreviewPeriod(UIModelActivity model, uint templateGroupId, uint fallbackGroupId) { }

	// RVA: 0x1966A3C Offset: 0x1966A3C VA: 0x1966A3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected struct OperationCdnGo // TypeDefIndex: 15384
{

	// Fields
	public GameObject gameObject; // 0x0
	public GameObject OperateWhite; // 0x8
	public GameObject OperateGray; // 0x10
	public GameObject OperateYellow; // 0x18
	public UILabel OperateTitle; // 0x20
	public GameObject OperateGained; // 0x28
	public UILabel OperateGainedLabel; // 0x30
	public UINetworkTexture GotoCdn; // 0x38
	public UINetworkTexture ClaimCdn; // 0x40
	public UINetworkTexture IncompleteCdn; // 0x48
	public string GotoUrl; // 0x50
	public string ClaimUrl; // 0x58
	public string IncompleteUrl; // 0x60
	public GameObject TimeLockIcon; // 0x68
	public UILabel TimeCountTitle; // 0x70

	// Properties
	public bool HasSeparateCountdownDisplay { get; }

	// Methods

	// RVA: 0x1974924 Offset: 0x1974924 VA: 0x1974924
	public bool get_HasSeparateCountdownDisplay() { }

	// RVA: 0x1964A38 Offset: 0x1964A38 VA: 0x1964A38
	public void .ctor(GameObject go, GameObject operateWhite, GameObject operateGray, GameObject operateYellow, UILabel operateTitle, GameObject operateGained, UILabel operateGainedLabel, UINetworkTexture gotoCdn, UINetworkTexture claimCdn, UINetworkTexture incompleteCdn, string gotoUrl, string claimUrl, string incompleteUrl, GameObject timeLockIcon, UILabel timeCountTitle) { }
}
