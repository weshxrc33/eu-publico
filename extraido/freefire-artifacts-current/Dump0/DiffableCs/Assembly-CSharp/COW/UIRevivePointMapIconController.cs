// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRevivePointMapIconController : MonoBehaviour // TypeDefIndex: 23277
{

	// Fields
	private uint m_RevivePointId; // 0x20
	private LevelRevivePoint m_RevivePoint; // 0x28
	private Vector3 m_RevivePointPos; // 0x30
	private CCFJENOCBDF m_CurrentState; // 0x3C
	private bool m_Advanced; // 0x40
	private bool m_IsPreview; // 0x41
	private bool m_InTriggerAllIsEnemy; // 0x42
	private bool m_RevivePointIconChangeEventRegistered; // 0x43
	private UIModelMatch m_ModelMatch; // 0x48
	private int m_RevivePointMarkShowDis; // 0x50
	private bool m_NeedUpdatePosition; // 0x54
	public UISprite ProgressBg; // 0x58
	public UISprite Progress; // 0x60
	public UISprite StateIcon; // 0x68
	public UISprite StateBg; // 0x70
	public UISprite StateBg2; // 0x78
	public GameObject StateBgCD; // 0x80
	public GameObject AdvancedStateBg; // 0x88
	public UILabel PointStatusLabel; // 0x90
	public UISprite PermanentIcon; // 0x98
	public VFXCreateHelper AdvanceRevivePointVFX; // 0xA0
	public Transform ActivityNode; // 0xA8
	public GameObject NormalStatus; // 0xB0
	public bool IsSoloRevivePoint; // 0xB8
	private bool m_ShowActivityNode; // 0xB9
	private UIHudActivityRevivePointIconController m_ActivityNode; // 0xC0
	private VisualInstanceHolder m_ActivityHolder; // 0xC8
	private StringBuilder m_DistanceStr; // 0xD0
	private int m_PrevDistance; // 0xD8
	internal static readonly Color ReviveSoloStateIconColor; // 0x0
	internal static readonly Color ReviveSoloStateBgColor; // 0x10
	internal static readonly Color ReviveSoloStateBg2Color; // 0x20
	internal static readonly Color ReviveSoloProgressBgColor; // 0x30
	internal static readonly Color ReviveTeamStateIconColor; // 0x40
	internal static readonly Color ReviveTeamStateBgColor; // 0x50
	internal static readonly Color ReviveTeamStateBg2Color; // 0x60
	internal static readonly Color ReviveTeamProgressBgColor; // 0x70
	internal static readonly Color ReviveAdvancedStateIconColor; // 0x80
	internal static readonly Color ReviveAdvancedStateBgColor; // 0x90
	internal static readonly Color ReviveAdvancedStateBg2Color; // 0xA0
	internal static readonly Color ReviveAdvancedProgressBgColor; // 0xB0
	private VisualInstanceHolder m_InTriggerAllIsEnemyVfx; // 0xE0
	private bool m_IsInit; // 0xE8
	private bool m_IsDestroyed; // 0xE9
	private uint m_AdvancedVFXHideDelayCall; // 0xEC

	// Methods

	// RVA: 0x3EF4858 Offset: 0x3EF4858 VA: 0x3EF4858
	private void Awake() { }

	// RVA: 0x3EF4BAC Offset: 0x3EF4BAC VA: 0x3EF4BAC
	private void OnDestroy() { }

	// RVA: 0x3EF48B8 Offset: 0x3EF48B8 VA: 0x3EF48B8
	private void TryInit() { }

	// RVA: 0x3EF4C0C Offset: 0x3EF4C0C VA: 0x3EF4C0C
	public void TryDestroy() { }

	// RVA: 0x3EF524C Offset: 0x3EF524C VA: 0x3EF524C
	private void RegisterRevivePointIconChangeEvent() { }

	// RVA: 0x3EF5378 Offset: 0x3EF5378 VA: 0x3EF5378
	private void UnRegisterRevivePointIconChangeEvent() { }

	// RVA: 0x3EF5498 Offset: 0x3EF5498 VA: 0x3EF5498
	public bool IsAdvanced() { }

	// RVA: 0x3EF54F0 Offset: 0x3EF54F0 VA: 0x3EF54F0
	public void SetState(CCFJENOCBDF state) { }

	// RVA: 0x3EF5A78 Offset: 0x3EF5A78 VA: 0x3EF5A78
	public void SetTime(int time) { }

	// RVA: 0x3EF5BD0 Offset: 0x3EF5BD0 VA: 0x3EF5BD0
	public void SetAdvanced(bool advanced) { }

	// RVA: 0x3EF4E94 Offset: 0x3EF4E94 VA: 0x3EF4E94
	private void RefreshTypeColors() { }

	// RVA: 0x3EF5794 Offset: 0x3EF5794 VA: 0x3EF5794
	private void RefreshState() { }

	// RVA: 0x3EF5C34 Offset: 0x3EF5C34 VA: 0x3EF5C34
	public void RefreshActivityNode(CCFJENOCBDF state) { }

	// RVA: 0x3EF55BC Offset: 0x3EF55BC VA: 0x3EF55BC
	private bool IsCapturing() { }

	// RVA: 0x3EF5F74 Offset: 0x3EF5F74 VA: 0x3EF5F74
	public void SetData(uint id, Vector3 pos) { }

	// RVA: 0x3EF62F8 Offset: 0x3EF62F8 VA: 0x3EF62F8
	public void SetPreview(bool isPreview) { }

	// RVA: 0x3EF6494 Offset: 0x3EF6494 VA: 0x3EF6494
	public bool IsPreview() { }

	// RVA: 0x3EF64F4 Offset: 0x3EF64F4 VA: 0x3EF64F4
	public void ApplyPOIMissionCompletedIconForHudItemMark(uint revivePointId, LevelRevivePoint revivePoint) { }

	// RVA: 0x3EF6584 Offset: 0x3EF6584 VA: 0x3EF6584
	private void ChangeIconRes(uint revivePointId) { }

	// RVA: 0x3EF61EC Offset: 0x3EF61EC VA: 0x3EF61EC
	private void TryApplyPOIMissionCompletedIcon() { }

	// RVA: 0x3EF6834 Offset: 0x3EF6834 VA: 0x3EF6834
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3EF6930 Offset: 0x3EF6930 VA: 0x3EF6930
	private void OnPermanentEvent() { }

	// RVA: 0x3EF69A0 Offset: 0x3EF69A0 VA: 0x3EF69A0
	private void InTriggerAllIsEnemyChanged(uint id, uint boolValue) { }

	// RVA: 0x3EF5620 Offset: 0x3EF5620 VA: 0x3EF5620
	private void ShowAllIsEnemyVfx(bool show) { }

	// RVA: 0x3EF6A98 Offset: 0x3EF6A98 VA: 0x3EF6A98
	public void Flash() { }

	// RVA: 0x3EF6BEC Offset: 0x3EF6BEC VA: 0x3EF6BEC
	public void .ctor() { }

	// RVA: 0x3EF6C64 Offset: 0x3EF6C64 VA: 0x3EF6C64
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3EF6E24 Offset: 0x3EF6E24 VA: 0x3EF6E24
	private void <ChangeIconRes>b__62_0(GameObject instance) { }

	[CompilerGenerated]
	// RVA: 0x3EF6EC8 Offset: 0x3EF6EC8 VA: 0x3EF6EC8
	private void <Flash>b__69_0() { }
}
