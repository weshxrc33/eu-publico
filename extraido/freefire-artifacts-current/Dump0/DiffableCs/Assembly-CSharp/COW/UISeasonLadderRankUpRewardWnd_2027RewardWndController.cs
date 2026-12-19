// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonLadderRankUpRewardWnd_2027RewardWndController : CommonRewardWindowStyleBaseController // TypeDefIndex: 17359
{

	// Fields
	public CommonRewardWnd_BGStyle_SeasonLadderRankUP_2027View m_View; // 0xD8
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

	// RVA: 0x221AE4C Offset: 0x221AE4C VA: 0x221AE4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x221AF00 Offset: 0x221AF00 VA: 0x221AF00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x221B0D4 Offset: 0x221B0D4 VA: 0x221B0D4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x221B138 Offset: 0x221B138 VA: 0x221B138 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x221B254 Offset: 0x221B254 VA: 0x221B254 Slot: 60
	protected override string GetGuideBtnSpriteName() { }

	// RVA: 0x221B2B4 Offset: 0x221B2B4 VA: 0x221B2B4 Slot: 61
	protected override string GetNormalBtnSpriteName() { }

	// RVA: 0x221B314 Offset: 0x221B314 VA: 0x221B314 Slot: 62
	protected override UIAtlas GetGuideBtnSpriteAtlas() { }

	// RVA: 0x221B468 Offset: 0x221B468 VA: 0x221B468 Slot: 63
	protected override UIAtlas GetNormalBtnSpriteAtlas() { }

	// RVA: 0x221B5BC Offset: 0x221B5BC VA: 0x221B5BC Slot: 66
	public override bool UseGlassBG() { }

	// RVA: 0x221B61C Offset: 0x221B61C VA: 0x221B61C
	public void SetUIData(ELadderRankUpMatchType ladderRankUpMatchType, string rankName, ResourceID iconRes, uint rank, bool hsaFirstRankReward) { }

	// RVA: 0x221B9B4 Offset: 0x221B9B4 VA: 0x221B9B4 Slot: 57
	public override Vector3 GetExtraItemPos() { }

	// RVA: 0x221BA24 Offset: 0x221BA24 VA: 0x221BA24 Slot: 56
	public override void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x221B700 Offset: 0x221B700 VA: 0x221B700
	private void RefreshUIView() { }

	// RVA: 0x221BADC Offset: 0x221BADC VA: 0x221BADC
	public void .ctor() { }

	// RVA: 0x221BC14 Offset: 0x221BC14 VA: 0x221BC14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x221BC1C Offset: 0x221BC1C VA: 0x221BC1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x221BC24 Offset: 0x221BC24 VA: 0x221BC24
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x221BC2C Offset: 0x221BC2C VA: 0x221BC2C
	public string <>iFixBaseProxy_GetGuideBtnSpriteName() { }

	// RVA: 0x221BC34 Offset: 0x221BC34 VA: 0x221BC34
	public string <>iFixBaseProxy_GetNormalBtnSpriteName() { }

	// RVA: 0x221BC3C Offset: 0x221BC3C VA: 0x221BC3C
	public UIAtlas <>iFixBaseProxy_GetGuideBtnSpriteAtlas() { }

	// RVA: 0x221BC44 Offset: 0x221BC44 VA: 0x221BC44
	public UIAtlas <>iFixBaseProxy_GetNormalBtnSpriteAtlas() { }

	// RVA: 0x221BC4C Offset: 0x221BC4C VA: 0x221BC4C
	public bool <>iFixBaseProxy_UseGlassBG() { }

	// RVA: 0x221BC54 Offset: 0x221BC54 VA: 0x221BC54
	public Vector3 <>iFixBaseProxy_GetExtraItemPos() { }

	// RVA: 0x221BC5C Offset: 0x221BC5C VA: 0x221BC5C
	public void <>iFixBaseProxy_GetRewardGridPosAndPivot(out Vector3 P0, out Nullable<UIWidget.Pivot> P1) { }
}
