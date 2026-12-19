// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudControlMatchTimeScoreController : UIBaseController // TypeDefIndex: 27788
{

	// Fields
	private UIHudControlMatchTimeScoreView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private UIModelMatch m_ModelMatch; // 0xC0
	private uint m_CurrentPointID; // 0xC8
	private byte m_OccuTeamID; // 0xCC
	private int targetScore; // 0xD0
	private float m_LastOpenLBTime; // 0xD4
	private const int OPEN_LB_CD = 5;
	private const uint NO_OCCUPY_COLOR = 279686059;
	private const uint LOCAL_OCCUPY_COLOR = 280398352;
	private const uint OPP_OCCUPY_COLOR = 270355907;
	private const uint NO_OCCUPY_LIGHT = 268435456;
	private const uint LOCAL_OCCYPY_LIGHT = 281786200;
	private const uint OPP_OCCUPY_LIGHT = 268480255;

	// Methods

	// RVA: 0x4F82F18 Offset: 0x4F82F18 VA: 0x4F82F18
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F82FC4 Offset: 0x4F82FC4 VA: 0x4F82FC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F83704 Offset: 0x4F83704 VA: 0x4F83704
	private void InitScoreUI() { }

	// RVA: 0x4F839E8 Offset: 0x4F839E8 VA: 0x4F839E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4F83DB8 Offset: 0x4F83DB8 VA: 0x4F83DB8
	private void OnPhaseTimeChange(UiMatchPhaseTimeChangeContext ctx) { }

	// RVA: 0x4F83FB0 Offset: 0x4F83FB0 VA: 0x4F83FB0
	private void Update() { }

	// RVA: 0x4F84018 Offset: 0x4F84018 VA: 0x4F84018
	private void OnLeaderBoardClick() { }

	// RVA: 0x4F8419C Offset: 0x4F8419C VA: 0x4F8419C
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x4F84348 Offset: 0x4F84348 VA: 0x4F84348
	private void OnControlPointChange(uint id, int pointEndTime) { }

	// RVA: 0x4F83838 Offset: 0x4F83838 VA: 0x4F83838
	private void ClearUIShow() { }

	// RVA: 0x4F8458C Offset: 0x4F8458C VA: 0x4F8458C
	private void OnOccupateTeamChange(uint id, byte value1) { }

	// RVA: 0x4F84AF8 Offset: 0x4F84AF8 VA: 0x4F84AF8
	private void OnPhaseChange(uint id) { }

	// RVA: 0x4F84850 Offset: 0x4F84850 VA: 0x4F84850
	private void PlayLocalOccupyEffect() { }

	// RVA: 0x4F849A4 Offset: 0x4F849A4 VA: 0x4F849A4
	private void PlayOppOccupyEffect() { }

	// RVA: 0x4F84BD4 Offset: 0x4F84BD4 VA: 0x4F84BD4
	private void OnFactionIDChanged(int value) { }

	// RVA: 0x4F84C44 Offset: 0x4F84C44 VA: 0x4F84C44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F84CCC Offset: 0x4F84CCC VA: 0x4F84CCC
	private void <PlayLocalOccupyEffect>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x4F84D40 Offset: 0x4F84D40 VA: 0x4F84D40
	private void <PlayOppOccupyEffect>b__27_0() { }

	// RVA: 0x4F84DB4 Offset: 0x4F84DB4 VA: 0x4F84DB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F84DBC Offset: 0x4F84DBC VA: 0x4F84DBC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
