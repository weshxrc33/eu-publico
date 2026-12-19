// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResCustomPlayer : UGCResource // TypeDefIndex: 33321
{

	// Fields
	protected DJADDGCAAFC m_resPlayerData; // 0x50
	protected UGCResOneAvatar m_avatarRes; // 0x58
	protected Dictionary<string, Dictionary<string, UGCResAnimationClip>> m_animations; // 0x60
	protected Dictionary<string, Dictionary<string, UGCResAnimationClip>> m_animationsFemale; // 0x68
	private List<UGCResAnimationClip> m_loadedAnimationClips; // 0x70
	private UGCResAnimationClip m_disableAnimationClip; // 0x78
	private UGCResAnimationClip m_idleAnimationClip; // 0x80

	// Properties
	public Dictionary<string, Dictionary<string, UGCResAnimationClip>> ReplaceAnimations { get; }
	public Dictionary<string, Dictionary<string, UGCResAnimationClip>> ReplaceAnimationsFemale { get; }
	public UGCResOneAvatar AvatarRes { get; }
	public float Scale { get; }
	public string PrefabID { get; }
	public bool IsCustomFemale { get; }
	public ADPCHCPEOEL OverrideAnimCtrlsConfig { get; }
	public bool IsDisableOtherAnimation { get; }
	public UGCResAnimationClip DisableAnimationClip { get; }

	// Methods

	// RVA: 0x5905628 Offset: 0x5905628 VA: 0x5905628
	public Dictionary<string, Dictionary<string, UGCResAnimationClip>> get_ReplaceAnimations() { }

	// RVA: 0x5905688 Offset: 0x5905688 VA: 0x5905688
	public Dictionary<string, Dictionary<string, UGCResAnimationClip>> get_ReplaceAnimationsFemale() { }

	// RVA: 0x59056E8 Offset: 0x59056E8 VA: 0x59056E8
	public UGCResOneAvatar get_AvatarRes() { }

	// RVA: 0x5905748 Offset: 0x5905748 VA: 0x5905748
	public float get_Scale() { }

	// RVA: 0x59057C0 Offset: 0x59057C0 VA: 0x59057C0
	public string get_PrefabID() { }

	// RVA: 0x5905860 Offset: 0x5905860 VA: 0x5905860
	public bool get_IsCustomFemale() { }

	// RVA: 0x59058E0 Offset: 0x59058E0 VA: 0x59058E0
	public ADPCHCPEOEL get_OverrideAnimCtrlsConfig() { }

	// RVA: 0x5905948 Offset: 0x5905948 VA: 0x5905948
	public bool get_IsDisableOtherAnimation() { }

	// RVA: 0x59059B4 Offset: 0x59059B4 VA: 0x59059B4
	public UGCResAnimationClip get_DisableAnimationClip() { }

	// RVA: 0x5905A14 Offset: 0x5905A14 VA: 0x5905A14
	private void ClearOtherResDependence() { }

	// RVA: 0x5905EB0 Offset: 0x5905EB0 VA: 0x5905EB0 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x590685C Offset: 0x590685C VA: 0x590685C Slot: 11
	protected override void AfterOneDependLoaded() { }

	// RVA: 0x5906988 Offset: 0x5906988 VA: 0x5906988
	private void ApplyAliasAnimations(bool isFemale) { }

	// RVA: 0x5906570 Offset: 0x5906570 VA: 0x5906570
	private void InitAnimationDictionary() { }

	// RVA: 0x5905D04 Offset: 0x5905D04 VA: 0x5905D04
	private void ClearAnimationMap(Dictionary<string, Dictionary<string, UGCResAnimationClip>> animMap) { }

	// RVA: 0x590700C Offset: 0x590700C VA: 0x590700C
	private bool IsLoopedAnimation(string animName) { }

	// RVA: 0x5907124 Offset: 0x5907124 VA: 0x5907124
	private void AddAnimationClip(string animType, string animName, UGCResAnimationClip clip) { }

	// RVA: 0x5907478 Offset: 0x5907478 VA: 0x5907478
	private void addToAnimationMap(string animType, string animName, UGCResAnimationClip clip, Dictionary<string, Dictionary<string, UGCResAnimationClip>> animMap) { }

	// RVA: 0x59077A4 Offset: 0x59077A4 VA: 0x59077A4 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x590781C Offset: 0x590781C VA: 0x590781C Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x590790C Offset: 0x590790C VA: 0x590790C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x59079B0 Offset: 0x59079B0 VA: 0x59079B0
	private void <LoadFromData>b__26_0(bool succ, UGCResOneAvatar resObj) { }

	// RVA: 0x59079EC Offset: 0x59079EC VA: 0x59079EC
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x5907AB4 Offset: 0x5907AB4 VA: 0x5907AB4
	public void <>iFixBaseProxy_AfterOneDependLoaded() { }

	// RVA: 0x5907AB8 Offset: 0x5907AB8 VA: 0x5907AB8
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x5907BA8 Offset: 0x5907BA8 VA: 0x5907BA8
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 33320
{

	// Fields
	public MMBCCHCCDPO replaceClip; // 0x10
	public UGCResCustomPlayer <>4__this; // 0x18

	// Methods

	// RVA: 0x5906854 Offset: 0x5906854 VA: 0x5906854
	public void .ctor() { }

	// RVA: 0x5907BFC Offset: 0x5907BFC VA: 0x5907BFC
	internal void <LoadFromData>b__1(bool succ, UGCResAnimationClip resObj) { }
}
