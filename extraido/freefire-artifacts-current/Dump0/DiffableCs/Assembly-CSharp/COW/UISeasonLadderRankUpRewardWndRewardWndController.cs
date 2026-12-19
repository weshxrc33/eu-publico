// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonLadderRankUpRewardWndRewardWndController : CommonRewardWindowStyleBaseController // TypeDefIndex: 17358
{

	// Fields
	public CommonRewardWnd_BGStyle_SeasonLadderRankUPView m_View; // 0xD8
	private ELadderRankUpMatchType m_LadderRankUpMatchType; // 0xE0
	private ResourceID m_BigIconRes; // 0xE4
	private bool m_HasFirstRankReward; // 0xE8
	private string m_CurRankName; // 0xF0
	private uint m_CurRank; // 0xF8
	private bool showKey; // 0xFC
	private UIModelMall m_ModelMall; // 0x100
	private GameObject effect; // 0x108
	private string GUIDEBTNSPRITENAME; // 0x110
	private string NORMALBTNSPRITENAME; // 0x118

	// Methods

	// RVA: 0x221A090 Offset: 0x221A090 VA: 0x221A090
	public static ResourceID GetResourceID() { }

	// RVA: 0x221A13C Offset: 0x221A13C VA: 0x221A13C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x221A310 Offset: 0x221A310 VA: 0x221A310 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x221A374 Offset: 0x221A374 VA: 0x221A374 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x221A490 Offset: 0x221A490 VA: 0x221A490 Slot: 60
	protected override string GetGuideBtnSpriteName() { }

	// RVA: 0x221A4F0 Offset: 0x221A4F0 VA: 0x221A4F0 Slot: 61
	protected override string GetNormalBtnSpriteName() { }

	// RVA: 0x221A550 Offset: 0x221A550 VA: 0x221A550 Slot: 62
	protected override UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x221A6A4 Offset: 0x221A6A4 VA: 0x221A6A4 Slot: 63
	protected override UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x221A7F8 Offset: 0x221A7F8 VA: 0x221A7F8
	public void SetUIData(ELadderRankUpMatchType ladderRankUpMatchType, string rankName, ResourceID iconRes, uint rank, bool hsaFirstRankReward) { }

	// RVA: 0x221AB90 Offset: 0x221AB90 VA: 0x221AB90 Slot: 57
	public override Vector3 GetExtraItemPos() { }

	// RVA: 0x221AC00 Offset: 0x221AC00 VA: 0x221AC00 Slot: 56
	public override void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x221A8DC Offset: 0x221A8DC VA: 0x221A8DC
	private void RefreshUIView() { }

	// RVA: 0x221ACCC Offset: 0x221ACCC VA: 0x221ACCC
	public void .ctor() { }

	// RVA: 0x221AE04 Offset: 0x221AE04 VA: 0x221AE04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x221AE0C Offset: 0x221AE0C VA: 0x221AE0C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x221AE14 Offset: 0x221AE14 VA: 0x221AE14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x221AE1C Offset: 0x221AE1C VA: 0x221AE1C
	public string <>iFixBaseProxy_GetGuideBtnSpriteName() { }

	// RVA: 0x221AE24 Offset: 0x221AE24 VA: 0x221AE24
	public string <>iFixBaseProxy_GetNormalBtnSpriteName() { }

	// RVA: 0x221AE2C Offset: 0x221AE2C VA: 0x221AE2C
	public UIAtlas <>iFixBaseProxy_GetGuideBtnSpriteAtlas() { }

	// RVA: 0x221AE34 Offset: 0x221AE34 VA: 0x221AE34
	public UIAtlas <>iFixBaseProxy_GetNormalBtnSpriteAtlas() { }

	// RVA: 0x221AE3C Offset: 0x221AE3C VA: 0x221AE3C
	public Vector3 <>iFixBaseProxy_GetExtraItemPos() { }

	// RVA: 0x221AE44 Offset: 0x221AE44 VA: 0x221AE44
	public void <>iFixBaseProxy_GetRewardGridPosAndPivot(out Vector3 P0, out Nullable<UIWidget.Pivot> P1) { }
}
