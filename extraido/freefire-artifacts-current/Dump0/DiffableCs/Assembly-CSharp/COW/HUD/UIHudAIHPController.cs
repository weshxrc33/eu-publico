// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudAIHPController : UIHudNameBaseController, IHudNameController // TypeDefIndex: 32178
{

	// Fields
	private UIHudInfectionHPView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayerID; // 0x110
	private float m_Counter; // 0x128
	private float m_AIHP; // 0x12C
	private bool m_IsPlayer; // 0x130
	private NetworkAIPawn m_BindAI; // 0x138
	private Player m_BindPlayer; // 0x140
	private EnemyHPHudManager m_EnemyHPHudManager; // 0x148
	private int m_MaxDisplayedTempSP; // 0x150
	public const uint ISVISIBLE_PLAYER = 1;
	public const uint ISVISIBLE_HP = 2;
	private BitArrayBoolean m_Visible; // 0x158

	// Methods

	// RVA: 0x554656C Offset: 0x554656C VA: 0x554656C
	public static ResourceID GetResourceID() { }

	// RVA: 0x5546618 Offset: 0x5546618 VA: 0x5546618 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5546940 Offset: 0x5546940 VA: 0x5546940 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x55469A0 Offset: 0x55469A0 VA: 0x55469A0 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5546A00 Offset: 0x5546A00 VA: 0x5546A00 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x5546C48 Offset: 0x5546C48 VA: 0x5546C48 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x5546CA4 Offset: 0x5546CA4 VA: 0x5546CA4 Slot: 78
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x55472D0 Offset: 0x55472D0 VA: 0x55472D0 Slot: 79
	public void UnbindPlayer() { }

	// RVA: 0x55475FC Offset: 0x55475FC VA: 0x55475FC
	private void OnSPChanged(GEvent data) { }

	// RVA: 0x5547884 Offset: 0x5547884 VA: 0x5547884
	internal void SetEnemyHPHudManager(EnemyHPHudManager manager) { }

	// RVA: 0x5547044 Offset: 0x5547044 VA: 0x5547044
	private void RefreshSP(bool playTween) { }

	// RVA: 0x5546870 Offset: 0x5546870 VA: 0x5546870
	private void ResetSP() { }

	// RVA: 0x55478EC Offset: 0x55478EC VA: 0x55478EC
	public void OnHpChanged(HMGPJFPFGNN id, int oldHP, int curHP, int maxHP, bool isPlayer = false) { }

	// RVA: 0x5547D6C Offset: 0x5547D6C VA: 0x5547D6C
	public void OnAIRecycle(uint playerid) { }

	// RVA: 0x5547E90 Offset: 0x5547E90 VA: 0x5547E90
	private void Update() { }

	// RVA: 0x5548228 Offset: 0x5548228 VA: 0x5548228
	public void .ctor() { }

	// RVA: 0x5548318 Offset: 0x5548318 VA: 0x5548318
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5548320 Offset: 0x5548320 VA: 0x5548320
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x5548328 Offset: 0x5548328 VA: 0x5548328
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x5548330 Offset: 0x5548330 VA: 0x5548330
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x5548338 Offset: 0x5548338 VA: 0x5548338
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}
