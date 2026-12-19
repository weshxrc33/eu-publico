// Dll : Assembly-CSharp.dll
// Namespace: COW
public struct PreviewShowAvatarParams // TypeDefIndex: 24146
{

	// Fields
	public uint AvatarID; // 0x0
	public List<uint> ClothList; // 0x8
	public uint WeaponID; // 0x10
	public bool NeedShowAnim; // 0x14
	public bool NeedOptionalDownload; // 0x15
	public bool NeedClearUI; // 0x16
	public List<uint> CheckOptionalIds; // 0x18
	public uint ClothEffectItemID; // 0x20
	public HashSet<uint> UnlockClothEffectItemIds; // 0x28
	public bool NeedCheckClothEffectUnlock; // 0x30
	public PreviewBackpackParams BackPackParams; // 0x38
	public Nullable<uint> SkinColor; // 0x40
	public ulong AccountID; // 0x48
	public bool NeedAddLobbyCloth; // 0x50
}
