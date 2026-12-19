// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatar : UIAvatarBase // TypeDefIndex: 15946
{

	// Fields
	protected uint m_AvatarID; // 0x100
	protected bool m_AvatarIsABReady; // 0x104
	protected bool m_AvatarAnimIsAbReady; // 0x105
	[CompilerGenerated]
	private bool <IsDirty>k__BackingField; // 0x106
	protected bool m_IsCurrentModelFemale; // 0x107
	protected bool m_IsSettingAvatar; // 0x108
	protected CSSharedAvatarData m_SettingAvatarData; // 0x110
	protected Coroutine m_PlayGunCoroutine; // 0x118
	protected Coroutine m_PlayGunAnimCoroutine; // 0x120
	protected Coroutine m_PlayGunResetAnimCoroutine; // 0x128
	private uint m_RepairPreAvatarID; // 0x130

	// Properties
	public bool IsDirty { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B7AFC8 Offset: 0x1B7AFC8 VA: 0x1B7AFC8
	public bool get_IsDirty() { }

	[CompilerGenerated]
	// RVA: 0x1B7AFD0 Offset: 0x1B7AFD0 VA: 0x1B7AFD0
	protected void set_IsDirty(bool value) { }

	// RVA: 0x1B7AFD8 Offset: 0x1B7AFD8 VA: 0x1B7AFD8
	public bool IsCurrentModelFemale() { }

	// RVA: 0x1B7B030 Offset: 0x1B7B030 VA: 0x1B7B030
	public static CSSharedAvatarData GetAvatarData(uint id) { }

	// RVA: 0x1B7B0C0 Offset: 0x1B7B0C0 VA: 0x1B7B0C0
	public static AvatarWardrobeData GetWardrobeData(uint id) { }

	// RVA: 0x1B7B150 Offset: 0x1B7B150 VA: 0x1B7B150
	public static string GetSlot(AvatarWardrobeData data) { }

	// RVA: 0x1B7B1F8 Offset: 0x1B7B1F8 VA: 0x1B7B1F8
	public uint GetAvatarID() { }

	// RVA: 0x1B7B250 Offset: 0x1B7B250 VA: 0x1B7B250 Slot: 49
	protected virtual int GetClothRecipe(AvatarWardrobeData data, uint avatarId, bool female) { }

	// RVA: 0x1B7B318 Offset: 0x1B7B318 VA: 0x1B7B318 Slot: 50
	protected virtual int[] GetDefaultAvatarRecipes(CSSharedAvatarData data) { }

	// RVA: 0x1B7B37C Offset: 0x1B7B37C VA: 0x1B7B37C Slot: 51
	protected virtual int GetDefaultAvatarRecipe(CSSharedAvatarData data, int index) { }

	[IDTag(0)]
	// RVA: 0x1B7B428 Offset: 0x1B7B428 VA: 0x1B7B428 Slot: 52
	protected virtual bool AreAvatarResourcesReady(CSSharedAvatarData data, EAvatarResCheckPart part = 0) { }

	[IDTag(1)]
	// RVA: 0x1B7B4DC Offset: 0x1B7B4DC VA: 0x1B7B4DC
	protected bool AreAvatarResourcesReady(uint avatarId, EAvatarResCheckPart part = 0) { }

	// RVA: 0x1B7B58C Offset: 0x1B7B58C VA: 0x1B7B58C Slot: 53
	protected virtual bool AreClothResourcesReady(uint clothId) { }

	// RVA: 0x1B7B64C Offset: 0x1B7B64C VA: 0x1B7B64C
	internal void SetSlot(AvatarWardrobeData wData, bool isFemale, uint avatarId = 0) { }

	// RVA: 0x1B7B710 Offset: 0x1B7B710 VA: 0x1B7B710 Slot: 54
	internal virtual void SetAvatar(uint avatarId) { }

	// RVA: 0x1B7B8D0 Offset: 0x1B7B8D0 VA: 0x1B7B8D0 Slot: 55
	protected virtual void OnSetAvatar(CSSharedAvatarData aData) { }

	// RVA: 0x1B7BF04 Offset: 0x1B7BF04 VA: 0x1B7BF04 Slot: 44
	protected override void CharacterUpdateCallBack(UMAData data) { }

	// RVA: 0x1B7BFD0 Offset: 0x1B7BFD0 VA: 0x1B7BFD0 Slot: 56
	protected virtual void OnSetAvatarDone(CSSharedAvatarData aData) { }

	// RVA: 0x1B7BA34 Offset: 0x1B7BA34 VA: 0x1B7BA34
	protected void UpdateSlotsWithDefaultClothes(CSSharedAvatarData aData, bool facialDataReady) { }

	// RVA: 0x1B7C030 Offset: 0x1B7C030 VA: 0x1B7C030
	public void ClearLobbyAnimEffect() { }

	// RVA: 0x1B7C100 Offset: 0x1B7C100 VA: 0x1B7C100
	public void ForceSetColor(float f) { }

	// RVA: 0x1B7C320 Offset: 0x1B7C320 VA: 0x1B7C320
	internal void SetColor(float f, bool updateTexture) { }

	// RVA: 0x1B7BDA0 Offset: 0x1B7BDA0 VA: 0x1B7BDA0
	protected void SetDefaultColor(CSSharedAvatarData aData, bool updateTexture, bool facialDataReady) { }

	// RVA: 0x1B7C408 Offset: 0x1B7C408 VA: 0x1B7C408 Slot: 57
	public virtual void ResetAvatar() { }

	// RVA: 0x1B7C460 Offset: 0x1B7C460 VA: 0x1B7C460
	public void .ctor() { }

	// RVA: 0x1B7C544 Offset: 0x1B7C544 VA: 0x1B7C544
	public void <>iFixBaseProxy_CharacterUpdateCallBack(UMAData P0) { }
}
