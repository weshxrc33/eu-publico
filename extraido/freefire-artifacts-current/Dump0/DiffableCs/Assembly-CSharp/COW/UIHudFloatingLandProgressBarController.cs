// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFloatingLandProgressBarController : UIBaseController // TypeDefIndex: 21385
{

	// Fields
	private UIHudFloatingLandProgressBarView m_View; // 0xB0
	private LevelFloatingLand m_floatingLand; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private Player m_localPlayer; // 0xC8
	private uint m_preProgressValue; // 0xD0
	private int m_duration; // 0xD4
	private int m_leftTime; // 0xD8
	private int m_barEffectSpeed; // 0xDC
	private uint m_addScoreDelay; // 0xE0
	private float m_addScoreDelayTime; // 0xE4
	private Queue<TweenPositionArc> m_FlyObjectPool; // 0xE8
	private List<TweenPositionArc> m_AllFlyObj; // 0xF0

	// Methods

	// RVA: 0x3517514 Offset: 0x3517514 VA: 0x3517514
	public static ResourceID GetResourceID() { }

	// RVA: 0x35175C0 Offset: 0x35175C0 VA: 0x35175C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3517D3C Offset: 0x3517D3C VA: 0x3517D3C
	private void Update() { }

	// RVA: 0x3518868 Offset: 0x3518868 VA: 0x3518868
	private void UpdateProgress(uint value) { }

	// RVA: 0x3518EE4 Offset: 0x3518EE4 VA: 0x3518EE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35193B4 Offset: 0x35193B4 VA: 0x35193B4
	private void OnHideFloatingLand() { }

	// RVA: 0x3519428 Offset: 0x3519428 VA: 0x3519428
	private void OnFloatingLandSuccess() { }

	// RVA: 0x351949C Offset: 0x351949C VA: 0x351949C
	private void OnPlaySuccessCountDown(int option) { }

	// RVA: 0x35196FC Offset: 0x35196FC VA: 0x35196FC
	private void OnPlayBeKill() { }

	// RVA: 0x3519974 Offset: 0x3519974 VA: 0x3519974
	private void OnAddMoreScore() { }

	// RVA: 0x3519B50 Offset: 0x3519B50 VA: 0x3519B50 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x3519D04 Offset: 0x3519D04 VA: 0x3519D04
	private void OnMatchEnd() { }

	// RVA: 0x35189D8 Offset: 0x35189D8 VA: 0x35189D8
	public void PlayFly(float flySpeed = 1) { }

	// RVA: 0x3519D78 Offset: 0x3519D78 VA: 0x3519D78
	private void OnFlyObjEnd(TweenPositionArc flyObj) { }

	// RVA: 0x3519E9C Offset: 0x3519E9C VA: 0x3519E9C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3519FA8 Offset: 0x3519FA8 VA: 0x3519FA8
	private void <Update>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x3519FE4 Offset: 0x3519FE4 VA: 0x3519FE4
	private void <OnPlaySuccessCountDown>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x351A01C Offset: 0x351A01C VA: 0x351A01C
	private void <OnPlayBeKill>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x351A0A4 Offset: 0x351A0A4 VA: 0x351A0A4
	private void <OnAddMoreScore>b__21_0() { }

	// RVA: 0x351A110 Offset: 0x351A110 VA: 0x351A110
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x351A118 Offset: 0x351A118 VA: 0x351A118
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x351A120 Offset: 0x351A120 VA: 0x351A120
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
