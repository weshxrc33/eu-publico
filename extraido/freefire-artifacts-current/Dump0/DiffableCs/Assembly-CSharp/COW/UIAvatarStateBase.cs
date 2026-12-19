// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarStateBase // TypeDefIndex: 15978
{

	// Fields
	public uint AvatarID; // 0x10
	public uint CollectionId; // 0x14
	public uint CollectionLevel; // 0x18
	public float SkinColorNormed; // 0x1C
	public bool IsLocalAvatar; // 0x20
	public bool UseLobbyRecipes; // 0x21
	public List<uint> Clothes; // 0x28
	public ulong AccountID; // 0x30
	public ulong SetSharerID; // 0x38
	public Dictionary<uint, AvatarCustomData> CustomData; // 0x40
	public HashSet<uint> ClothEffectUnlockItems; // 0x48
	public int ClothesNotReadyCnt; // 0x50
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x58
	public bool PlayTriggerEffect; // 0x60
	public bool HideSkinRendererUntilNotDirty; // 0x61
	public Action<bool> AvatarInitedCallbackOnce; // 0x68
	public Action<UIStatedAvatar> AvatarUpdateCallbackOnce; // 0x70
	public Action OnAvatarUpdateFinished; // 0x78
	public bool IsSkipSetAnimator; // 0x80

	// Properties
	protected UIModelCollectionCustom ModelCollectionCustom { get; }

	// Methods

	// RVA: 0x1B834B8 Offset: 0x1B834B8 VA: 0x1B834B8
	protected UIModelCollectionCustom get_ModelCollectionCustom() { }

	// RVA: 0x1B83584 Offset: 0x1B83584 VA: 0x1B83584
	public void SetClothes(IEnumerable<uint> cs, ulong setSharerId = 0, bool clone = false) { }

	// RVA: 0x1B83D6C Offset: 0x1B83D6C VA: 0x1B83D6C
	public void RefreshCustomDataForCurrentClothes(ulong setSharerId = 0) { }

	// RVA: 0x1B83A84 Offset: 0x1B83A84 VA: 0x1B83A84
	public void refreshCustomData(uint clothid, ulong setSharerId = 0) { }

	// RVA: 0x1B83EEC Offset: 0x1B83EEC VA: 0x1B83EEC
	public void SetCollection(uint id, uint level = 3) { }

	// RVA: 0x1B83F60 Offset: 0x1B83F60 VA: 0x1B83F60
	public void ClearCollection() { }

	// RVA: 0x1B83FC0 Offset: 0x1B83FC0 VA: 0x1B83FC0
	public void SetClothEffectUnlockItems(IEnumerable<uint> cs) { }

	// RVA: 0x1B843A8 Offset: 0x1B843A8 VA: 0x1B843A8
	public void CloneTo(UIAvatarStateBase s) { }

	// RVA: 0x1B846C8 Offset: 0x1B846C8 VA: 0x1B846C8 Slot: 4
	public virtual void ResetOnceValues() { }

	// RVA: 0x1B84748 Offset: 0x1B84748 VA: 0x1B84748
	public void .ctor() { }
}
