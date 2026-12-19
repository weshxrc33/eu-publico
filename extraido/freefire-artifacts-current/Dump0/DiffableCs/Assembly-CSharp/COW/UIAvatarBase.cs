// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarBase : Entity // TypeDefIndex: 15945
{

	// Fields
	public SharedColorTable SkinColor; // 0x68
	protected IUmaAvatar m_Avatar; // 0x70
	protected GameObject m_AvatarGo; // 0x78
	protected BoxCollider m_AvatarBoxCollider; // 0x80
	public LobbyAvatarClothEffectComponent m_ClothEffectComponent; // 0x88
	public MaterialAnimComponent m_MaterialAnimComponent; // 0x90
	protected AvatarEffect m_AvatarEffect; // 0x98
	[CompilerGenerated]
	private bool <UseIngameGroupAnimVfxInLobbySocialArea>k__BackingField; // 0xA0
	protected bool m_IsLocalAvatar; // 0xA1
	public bool IsTeammateAvatar; // 0xA2
	protected ulong m_AccountId; // 0xA8
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xB0
	protected bool m_AvatarReady; // 0xB8
	protected bool m_AvatarCreated; // 0xB9
	[CompilerGenerated]
	private bool <IsClothReady>k__BackingField; // 0xBA
	[CompilerGenerated]
	private bool <IsProcessCustomData>k__BackingField; // 0xBB
	protected bool m_IsBuildingForJerseyNumber; // 0xBC
	protected bool m_PendingChangesForBuild; // 0xBD
	protected bool m_HidingSkinRender; // 0xBE
	protected bool m_IsPreviewAvatar; // 0xBF
	protected bool m_HasUpdateCallback; // 0xC0
	protected bool m_PlayEmoteBGMLoop; // 0xC1
	protected AudioResource m_AudioRes; // 0xC8
	public bool SkipInitBuild; // 0xD0
	protected int m_backpackSlot; // 0xD4
	protected UIModelTailor m_UIModelTailor; // 0xD8
	protected UIModelCollectionCustom m_UIModelCollectionCustom; // 0xE0
	public bool isUseSpecialAnimCtrl; // 0xE8
	public ResourceID SpecialAnimResID; // 0xEC
	public bool isNeedResetOnEnable; // 0xF0
	private UMAData m_CacheUMAData; // 0xF8

	// Properties
	public IUmaAvatar IAvatar { get; }
	protected BoxCollider AvatarBoxCollider { get; }
	public bool UseIngameGroupAnimVfxInLobbySocialArea { get; set; }
	public FrontEndPreviewComponent FrontEndPreviewComponent { get; }
	public bool IsLocalAvatar { get; }
	public bool AvatarReady { get; }
	public bool AvatarCreated { get; }
	public bool IsClothReady { get; set; }
	public bool IsProcessCustomData { get; set; }
	public bool IsPreviewAvatar { get; }
	public UMAData CacheUMAData { get; }
	protected virtual bool UseHighQualityRecipes { get; }
	protected virtual bool UseLobbyPresentation { get; }
	protected virtual bool UseLobbyHDRecipes { get; }

	// Methods

	// RVA: 0x1B77BBC Offset: 0x1B77BBC VA: 0x1B77BBC
	public IUmaAvatar get_IAvatar() { }

	// RVA: 0x1B77C14 Offset: 0x1B77C14 VA: 0x1B77C14
	protected BoxCollider get_AvatarBoxCollider() { }

	[CompilerGenerated]
	// RVA: 0x1B77D1C Offset: 0x1B77D1C VA: 0x1B77D1C
	public bool get_UseIngameGroupAnimVfxInLobbySocialArea() { }

	[CompilerGenerated]
	// RVA: 0x1B77D24 Offset: 0x1B77D24 VA: 0x1B77D24
	public void set_UseIngameGroupAnimVfxInLobbySocialArea(bool value) { }

	// RVA: 0x1B77D2C Offset: 0x1B77D2C VA: 0x1B77D2C
	public FrontEndPreviewComponent get_FrontEndPreviewComponent() { }

	// RVA: 0x1B77D84 Offset: 0x1B77D84 VA: 0x1B77D84
	public bool get_IsLocalAvatar() { }

	// RVA: 0x1B77DDC Offset: 0x1B77DDC VA: 0x1B77DDC
	public bool get_AvatarReady() { }

	// RVA: 0x1B77E34 Offset: 0x1B77E34 VA: 0x1B77E34
	public bool get_AvatarCreated() { }

	[CompilerGenerated]
	// RVA: 0x1B77E8C Offset: 0x1B77E8C VA: 0x1B77E8C
	public bool get_IsClothReady() { }

	[CompilerGenerated]
	// RVA: 0x1B77E94 Offset: 0x1B77E94 VA: 0x1B77E94
	protected void set_IsClothReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1B77E9C Offset: 0x1B77E9C VA: 0x1B77E9C
	public bool get_IsProcessCustomData() { }

	[CompilerGenerated]
	// RVA: 0x1B77EA4 Offset: 0x1B77EA4 VA: 0x1B77EA4
	protected void set_IsProcessCustomData(bool value) { }

	// RVA: 0x1B77EAC Offset: 0x1B77EAC VA: 0x1B77EAC
	public bool get_IsPreviewAvatar() { }

	// RVA: 0x1B77F04 Offset: 0x1B77F04 VA: 0x1B77F04
	public UMAData get_CacheUMAData() { }

	// RVA: 0x1B77F5C Offset: 0x1B77F5C VA: 0x1B77F5C
	private void InitRecipeDic() { }

	// RVA: 0x1B77FB0 Offset: 0x1B77FB0 VA: 0x1B77FB0 Slot: 34
	public virtual void InitAvatar(bool isLocal, bool isPreview = false, int textureScale = 1, FrontEndPreviewComponent frontEndPreviewComponent, bool isTeammate = false) { }

	// RVA: 0x1B78630 Offset: 0x1B78630 VA: 0x1B78630 Slot: 35
	protected virtual bool get_UseHighQualityRecipes() { }

	// RVA: 0x1B78688 Offset: 0x1B78688 VA: 0x1B78688 Slot: 36
	protected virtual bool get_UseLobbyPresentation() { }

	// RVA: 0x1B786E0 Offset: 0x1B786E0 VA: 0x1B786E0 Slot: 37
	protected virtual bool get_UseLobbyHDRecipes() { }

	// RVA: 0x1B78780 Offset: 0x1B78780 VA: 0x1B78780 Slot: 38
	protected virtual void ConfigureAvatarRendering(bool isLocal, int textureScale) { }

	// RVA: 0x1B79104 Offset: 0x1B79104 VA: 0x1B79104 Slot: 39
	protected virtual void ConfigureAvatarReferences() { }

	// RVA: 0x1B792F8 Offset: 0x1B792F8 VA: 0x1B792F8
	public void UpdateFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x1B79360 Offset: 0x1B79360 VA: 0x1B79360
	public void HideRender(bool visble = false) { }

	// RVA: 0x1B79478 Offset: 0x1B79478 VA: 0x1B79478
	public void SetOverrideDecalTexture(Texture tex, uint clothId, int recipeHash) { }

	// RVA: 0x1B795B0 Offset: 0x1B795B0 VA: 0x1B795B0 Slot: 40
	public virtual void RegisterPausableManager() { }

	// RVA: 0x1B79604 Offset: 0x1B79604 VA: 0x1B79604
	private void OnEnable() { }

	// RVA: 0x1B79714 Offset: 0x1B79714 VA: 0x1B79714 Slot: 41
	protected virtual void OnInitAvatarBeforeBuild(bool isLocal) { }

	// RVA: 0x1B79770 Offset: 0x1B79770 VA: 0x1B79770 Slot: 42
	protected virtual void CharacterCreatedCallback(UMAData umaData) { }

	// RVA: 0x1B79990 Offset: 0x1B79990 VA: 0x1B79990
	private void OnCharacterReady(UMAData umaData) { }

	// RVA: 0x1B79B8C Offset: 0x1B79B8C VA: 0x1B79B8C Slot: 43
	protected virtual void OnInitAvatarAfterBuild(bool isLocal) { }

	// RVA: 0x1B79BE8 Offset: 0x1B79BE8 VA: 0x1B79BE8 Slot: 44
	protected virtual void CharacterUpdateCallBack(UMAData umaData) { }

	// RVA: -1 Offset: -1
	protected IEnumerator WaitUntilNotDirty<T>(Action<T> callback, T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CC7CC Offset: 0x79CC7CC VA: 0x79CC7CC
	|-UIAvatarBase.WaitUntilNotDirty<object>
	|
	|-RVA: 0x79CC870 Offset: 0x79CC870 VA: 0x79CC870
	|-UIAvatarBase.WaitUntilNotDirty<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	private IEnumerator WaitUntilNotDirtyEnum<T>(Action<T> callback, T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CCA44 Offset: 0x79CCA44 VA: 0x79CCA44
	|-UIAvatarBase.WaitUntilNotDirtyEnum<object>
	|
	|-RVA: 0x79CCB58 Offset: 0x79CCB58 VA: 0x79CCB58
	|-UIAvatarBase.WaitUntilNotDirtyEnum<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1B79C44 Offset: 0x1B79C44 VA: 0x1B79C44
	private bool IsUmaContextDestroyed() { }

	// RVA: 0x1B79D14 Offset: 0x1B79D14 VA: 0x1B79D14 Slot: 45
	internal virtual void SetSlot(int recipe, bool checkload = true) { }

	// RVA: 0x1B79EC8 Offset: 0x1B79EC8 VA: 0x1B79EC8 Slot: 46
	internal virtual void ClearSlot(string slot) { }

	// RVA: 0x1B79FEC Offset: 0x1B79FEC VA: 0x1B79FEC
	protected void ClearSlotRaw(UIModelAvatarBase.EWardrobeType t) { }

	// RVA: 0x1B7A120 Offset: 0x1B7A120 VA: 0x1B7A120 Slot: 47
	protected virtual void ChangeRace(string race) { }

	// RVA: 0x1B7A224 Offset: 0x1B7A224 VA: 0x1B7A224
	protected void SetColor(Color c, bool updateTexture) { }

	// RVA: 0x1B7A3D0 Offset: 0x1B7A3D0 VA: 0x1B7A3D0 Slot: 48
	protected virtual void BuildAndUpdateAvatar() { }

	// RVA: 0x1B7A5C4 Offset: 0x1B7A5C4 VA: 0x1B7A5C4
	public void BuildIfChanged() { }

	// RVA: 0x1B7A648 Offset: 0x1B7A648 VA: 0x1B7A648
	public void WaitBuildSync(bool removeNonDirty = true) { }

	// RVA: 0x1B7A870 Offset: 0x1B7A870 VA: 0x1B7A870
	public bool IsAvatarDirty() { }

	// RVA: 0x1B7A97C Offset: 0x1B7A97C VA: 0x1B7A97C
	public void HidekinMeshRenderer(bool b) { }

	// RVA: 0x1B7AC9C Offset: 0x1B7AC9C VA: 0x1B7AC9C
	public void SetCharacterAway(bool isaway, bool idNeedMoveBoxCollider = false) { }

	// RVA: 0x1B7AEEC Offset: 0x1B7AEEC VA: 0x1B7AEEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitUntilNotDirtyEnum>d__77<T> : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15944
{

	// Fields
	private int <>1__state; // 0x0
	private object <>2__current; // 0x0
	public UIAvatarBase <>4__this; // 0x0
	public Action<T> callback; // 0x0
	public T t; // 0x0

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B63F7C Offset: 0x7B63F7C VA: 0x7B63F7C
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>..ctor
	|
	|-RVA: 0x7B64160 Offset: 0x7B64160 VA: 0x7B64160
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B63FA8 Offset: 0x7B63FA8 VA: 0x7B63FA8
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B641E0 Offset: 0x7B641E0 VA: 0x7B641E0
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B63FAC Offset: 0x7B63FAC VA: 0x7B63FAC
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>.MoveNext
	|
	|-RVA: 0x7B641E4 Offset: 0x7B641E4 VA: 0x7B641E4
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64118 Offset: 0x7B64118 VA: 0x7B64118
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>.System.Collections.Generic.IEnumerator<System.Object>.get_Current
	|
	|-RVA: 0x7B645C4 Offset: 0x7B645C4 VA: 0x7B645C4
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<System.Object>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64120 Offset: 0x7B64120 VA: 0x7B64120
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B64614 Offset: 0x7B64614 VA: 0x7B64614
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B64158 Offset: 0x7B64158 VA: 0x7B64158
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B6464C Offset: 0x7B6464C VA: 0x7B6464C
	|-UIAvatarBase.<WaitUntilNotDirtyEnum>d__77<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
