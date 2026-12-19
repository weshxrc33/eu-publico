// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTokenGunProgressController : UIHudNameBaseController // TypeDefIndex: 22147
{

	// Fields
	[SerializeField]
	private float m_CameraDistanceMin; // 0x108
	[SerializeField]
	private float m_CameraDistanceMax; // 0x10C
	[SerializeField]
	private float m_ScaleMin; // 0x110
	[SerializeField]
	private float m_ScaleMax; // 0x114
	[SerializeField]
	private float m_RightOffsetMin; // 0x118
	[SerializeField]
	private float m_RightOffsetMax; // 0x11C
	[SerializeField]
	private float m_UpOffsetMin; // 0x120
	[SerializeField]
	private float m_UpOffsetMax; // 0x124
	private UIHudTokenGunProgressView m_View; // 0x128
	private Player m_BindPlayer; // 0x130
	private AnimationState m_ProgressAnimationState; // 0x138
	private uint m_CurrentProgress; // 0x140
	private uint m_ExplodeEffectDelayCallID; // 0x144
	private bool m_IsExploding; // 0x148
	private bool m_IsFollowVisible; // 0x149

	// Methods

	// RVA: 0x395EFF8 Offset: 0x395EFF8 VA: 0x395EFF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x395F0AC Offset: 0x395F0AC VA: 0x395F0AC Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x395F108 Offset: 0x395F108 VA: 0x395F108 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x395F9F4 Offset: 0x395F9F4 VA: 0x395F9F4
	public void BindPlayer(Player player) { }

	// RVA: 0x395FB30 Offset: 0x395FB30 VA: 0x395FB30
	public void SetProgress(uint progress) { }

	// RVA: 0x395FDCC Offset: 0x395FDCC VA: 0x395FDCC
	public void PlayExplodeEffect() { }

	// RVA: 0x3960104 Offset: 0x3960104 VA: 0x3960104 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x39601C0 Offset: 0x39601C0 VA: 0x39601C0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x3960344 Offset: 0x3960344 VA: 0x3960344 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x3960918 Offset: 0x3960918 VA: 0x3960918 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3960A08 Offset: 0x3960A08 VA: 0x3960A08 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3960A74 Offset: 0x3960A74 VA: 0x3960A74 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3960AE0 Offset: 0x3960AE0 VA: 0x3960AE0 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x395F2AC Offset: 0x395F2AC VA: 0x395F2AC
	private void InitProgressAnimationState() { }

	// RVA: 0x395F868 Offset: 0x395F868 VA: 0x395F868
	private void SampleProgressAnimation(float normalizedProgress) { }

	// RVA: 0x395FC1C Offset: 0x395FC1C VA: 0x395FC1C
	private void RefreshContentVisibleState() { }

	// RVA: 0x395F77C Offset: 0x395F77C VA: 0x395F77C
	private void HideContentNodes() { }

	// RVA: 0x39600A4 Offset: 0x39600A4 VA: 0x39600A4
	private void OnExplodeEffectFinished() { }

	// RVA: 0x395FFB4 Offset: 0x395FFB4 VA: 0x395FFB4
	private void CancelExplodeEffectDelayCall() { }

	// RVA: 0x3960984 Offset: 0x3960984 VA: 0x3960984
	private void ClearState() { }

	// RVA: 0x395FAB4 Offset: 0x395FAB4 VA: 0x395FAB4
	private void SetFollowVisible(bool visible) { }

	// RVA: 0x3960B4C Offset: 0x3960B4C VA: 0x3960B4C
	public void .ctor() { }

	// RVA: 0x3960B78 Offset: 0x3960B78 VA: 0x3960B78
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3960BF4 Offset: 0x3960BF4 VA: 0x3960BF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3960BFC Offset: 0x3960BFC VA: 0x3960BFC
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x3960C04 Offset: 0x3960C04 VA: 0x3960C04
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3960C0C Offset: 0x3960C0C VA: 0x3960C0C
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x3960C14 Offset: 0x3960C14 VA: 0x3960C14
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3960C1C Offset: 0x3960C1C VA: 0x3960C1C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3960C24 Offset: 0x3960C24 VA: 0x3960C24
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3960C2C Offset: 0x3960C2C VA: 0x3960C2C
	public void <>iFixBaseProxy_OnRecyle() { }
}
