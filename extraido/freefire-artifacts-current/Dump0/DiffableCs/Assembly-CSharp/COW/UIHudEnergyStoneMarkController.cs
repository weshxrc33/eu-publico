// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudEnergyStoneMarkController : UIHudNameBaseController // TypeDefIndex: 21349
{

	// Fields
	private List<EnergyStoneMarkScore> m_ScoreList; // 0x108
	private const uint MYTEAMARROWCOLOR = 285212633;
	private const uint OPPOTEAMARRORCOLOR = 285150040;
	private UIHudEnergyStoneMarkView m_View; // 0x110
	private HMGPJFPFGNN m_BindPlayerID; // 0x118

	// Methods

	// RVA: 0x34F0CA4 Offset: 0x34F0CA4 VA: 0x34F0CA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F0D50 Offset: 0x34F0D50 VA: 0x34F0D50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F102C Offset: 0x34F102C VA: 0x34F102C
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x34F116C Offset: 0x34F116C VA: 0x34F116C
	private bool IsSameOrLeftTeam(HMGPJFPFGNN pID) { }

	// RVA: 0x34F1318 Offset: 0x34F1318 VA: 0x34F1318
	private void SetArrowColor(Color color) { }

	// RVA: 0x34F1448 Offset: 0x34F1448 VA: 0x34F1448 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x34F153C Offset: 0x34F153C VA: 0x34F153C Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x34F159C Offset: 0x34F159C VA: 0x34F159C Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x34F15FC Offset: 0x34F15FC VA: 0x34F15FC Slot: 63
	protected override bool NeedShowOutScreenAllow() { }

	// RVA: 0x34F16F0 Offset: 0x34F16F0 VA: 0x34F16F0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x34F1A4C Offset: 0x34F1A4C VA: 0x34F1A4C
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x34F1ABC Offset: 0x34F1ABC VA: 0x34F1ABC Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x34F1B2C Offset: 0x34F1B2C VA: 0x34F1B2C
	private void OnPlayerScoreChange(UiFlagbattleAddscorebyscoreregionContext ctx) { }

	// RVA: 0x34F1C50 Offset: 0x34F1C50 VA: 0x34F1C50
	private void ShowScoreChange(int scoreValue, byte scoreRegion, bool isLeftTeam) { }

	// RVA: 0x34F2014 Offset: 0x34F2014 VA: 0x34F2014
	public void .ctor() { }

	// RVA: 0x34F20A0 Offset: 0x34F20A0 VA: 0x34F20A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F20A8 Offset: 0x34F20A8 VA: 0x34F20A8
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x34F20B0 Offset: 0x34F20B0 VA: 0x34F20B0
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x34F20B8 Offset: 0x34F20B8 VA: 0x34F20B8
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x34F20C0 Offset: 0x34F20C0 VA: 0x34F20C0
	public bool <>iFixBaseProxy_NeedShowOutScreenAllow() { }

	// RVA: 0x34F20C8 Offset: 0x34F20C8 VA: 0x34F20C8
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x34F20D0 Offset: 0x34F20D0 VA: 0x34F20D0
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 21348
{

	// Fields
	public EnergyStoneMarkScore score; // 0x10
	public List<EnergyStoneMarkScore> socreList; // 0x18

	// Methods

	// RVA: 0x34F200C Offset: 0x34F200C VA: 0x34F200C
	public void .ctor() { }

	// RVA: 0x34F20D8 Offset: 0x34F20D8 VA: 0x34F20D8
	internal void <ShowScoreChange>b__0() { }
}
