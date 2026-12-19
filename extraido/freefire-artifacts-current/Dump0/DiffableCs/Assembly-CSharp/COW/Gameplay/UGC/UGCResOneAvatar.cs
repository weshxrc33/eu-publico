// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResOneAvatar : UGCResource // TypeDefIndex: 33326
{

	// Fields
	public static string FFEmotePrefix; // 0x0
	private NDMHIHLBPPG m_resAvatarData; // 0x50
	private UGCResSkeleton m_resSkeleton; // 0x58
	public List<UGCResOneAvatar.AvatarPart> AvatarPartList; // 0x60
	public UGCResAnimationClip DefaultIdleClip; // 0x68

	// Properties
	public NDMHIHLBPPG AvatarData { get; }
	public UGCResSkeleton Skeleton { get; }
	public bool IsFFPlayerAvatar { get; }

	// Methods

	// RVA: 0x5908530 Offset: 0x5908530 VA: 0x5908530
	public NDMHIHLBPPG get_AvatarData() { }

	// RVA: 0x5908588 Offset: 0x5908588 VA: 0x5908588
	public UGCResSkeleton get_Skeleton() { }

	// RVA: 0x59085E8 Offset: 0x59085E8 VA: 0x59085E8
	private void ClearOtherResDependence() { }

	// RVA: 0x59088B0 Offset: 0x59088B0 VA: 0x59088B0 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x59090C0 Offset: 0x59090C0 VA: 0x59090C0 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x5909264 Offset: 0x5909264 VA: 0x5909264 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x5909300 Offset: 0x5909300 VA: 0x5909300
	public bool get_IsFFPlayerAvatar() { }

	// RVA: 0x5909380 Offset: 0x5909380 VA: 0x5909380
	public void .ctor() { }

	// RVA: 0x5909414 Offset: 0x5909414 VA: 0x5909414
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5909480 Offset: 0x5909480 VA: 0x5909480
	private void <LoadFromData>b__11_0(bool succ, UGCResSkeleton resObj) { }

	[CompilerGenerated]
	// RVA: 0x59094BC Offset: 0x59094BC VA: 0x59094BC
	private void <LoadFromData>b__11_1(bool succ, UGCResAnimationClip resObj) { }

	// RVA: 0x59094F8 Offset: 0x59094F8 VA: 0x59094F8
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x590955C Offset: 0x590955C VA: 0x590955C
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x59095D4 Offset: 0x59095D4 VA: 0x59095D4
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarPart // TypeDefIndex: 33324
{

	// Fields
	public POGJOIMIDAM m_partData; // 0x10
	public UGCGameObject m_resGameObject; // 0x18

	// Methods

	// RVA: 0x59090B8 Offset: 0x59090B8 VA: 0x59090B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 33325
{

	// Fields
	public UGCResOneAvatar.AvatarPart part; // 0x10
	public UGCResOneAvatar <>4__this; // 0x18

	// Methods

	// RVA: 0x59090B0 Offset: 0x59090B0 VA: 0x59090B0
	public void .ctor() { }

	// RVA: 0x5909628 Offset: 0x5909628 VA: 0x5909628
	internal void <LoadFromData>b__2(bool succ, UGCGameObject resObj) { }
}
