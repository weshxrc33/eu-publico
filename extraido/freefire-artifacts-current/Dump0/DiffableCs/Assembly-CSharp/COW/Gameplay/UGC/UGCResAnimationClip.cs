// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResAnimationClip : UGCResource // TypeDefIndex: 33270
{

	// Fields
	protected AnimationClip m_clip; // 0x50
	protected AnimationClip m_animatorClip; // 0x58
	protected bool m_isSupportAnimatorClip; // 0x60
	protected float m_length; // 0x64
	protected float m_start; // 0x68
	protected LPGLCLDNLNP m_resAnimationData; // 0x70
	private UGCResAnimationClip m_refAnimClip; // 0x78

	// Properties
	public bool IsValid { get; }
	public bool IsSupportAnimation { get; }
	public bool IsSupportAnimator { get; }
	public AnimationClip clip { get; }
	public AnimationClip animatorClip { get; }
	public float Length { get; }
	public LPGLCLDNLNP animationData { get; }

	// Methods

	// RVA: 0x58EEC3C Offset: 0x58EEC3C VA: 0x58EEC3C
	public bool get_IsValid() { }

	// RVA: 0x58EED54 Offset: 0x58EED54 VA: 0x58EED54
	public bool get_IsSupportAnimation() { }

	// RVA: 0x58EEE78 Offset: 0x58EEE78 VA: 0x58EEE78
	public bool get_IsSupportAnimator() { }

	// RVA: 0x58EEF90 Offset: 0x58EEF90 VA: 0x58EEF90
	public AnimationClip get_clip() { }

	// RVA: 0x58EF110 Offset: 0x58EF110 VA: 0x58EF110
	public AnimationClip get_animatorClip() { }

	// RVA: 0x58EF3B8 Offset: 0x58EF3B8 VA: 0x58EF3B8
	public float get_Length() { }

	// RVA: 0x58EF420 Offset: 0x58EF420 VA: 0x58EF420
	public LPGLCLDNLNP get_animationData() { }

	// RVA: 0x58EF478 Offset: 0x58EF478 VA: 0x58EF478
	private void ClearOtherResDependence() { }

	// RVA: 0x58EF4FC Offset: 0x58EF4FC VA: 0x58EF4FC Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x58EF804 Offset: 0x58EF804 VA: 0x58EF804 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58EFD10 Offset: 0x58EFD10 VA: 0x58EFD10 Slot: 8
	public override void OnUnityObjectLoadedWithSub(bool isSucc, Object resObject, string subIndex) { }

	// RVA: 0x58F034C Offset: 0x58F034C VA: 0x58F034C Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58F043C Offset: 0x58F043C VA: 0x58F043C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x58F044C Offset: 0x58F044C VA: 0x58F044C
	private void <LoadFromData>b__22_0(bool succ, UGCResAnimationClip resObj) { }

	// RVA: 0x58F0488 Offset: 0x58F0488 VA: 0x58F0488
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58F0490 Offset: 0x58F0490 VA: 0x58F0490
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58F0498 Offset: 0x58F0498 VA: 0x58F0498
	public void <>iFixBaseProxy_OnUnityObjectLoadedWithSub(bool P0, Object P1, string P2) { }

	// RVA: 0x58F04A0 Offset: 0x58F04A0 VA: 0x58F04A0
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}
