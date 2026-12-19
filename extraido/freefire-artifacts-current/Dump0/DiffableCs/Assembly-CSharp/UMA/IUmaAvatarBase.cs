// Dll : Assembly-CSharp.dll
// Namespace: UMA
public interface IUmaAvatarBase // TypeDefIndex: 1066
{

	// Properties
	public abstract UMAData UmaData { get; }

	// Methods

	//  Slot: 0
	public abstract GameObject GetGameObject();

	//  Slot: 1
	public abstract UMAData get_UmaData();

	//  Slot: 2
	public abstract void SetEnableMipMap(bool enableMipMap);

	//  Slot: 3
	public abstract void SetEnableRenderTexturePool(bool flag);

	//  Slot: 4
	public abstract void SetTextureScaleFactor(int scale);

	//  Slot: 5
	public abstract void SetNormalSpecTexScale(float scale);

	//  Slot: 6
	public abstract void SetUpdateWhenOffSceen(bool flag);

	//  Slot: 7
	public abstract void SetNeedGenerateMesh(bool needMesh);

	//  Slot: 8
	public abstract void SetUsingRGB565(bool use);

	//  Slot: 9
	public abstract void SetAtlasResolutionScale(float scale);

	//  Slot: 10
	public abstract void SetNoMergeTexture(bool noMerge);

	//  Slot: 11
	public abstract void SetNoClothMergeTexture(bool noMerge);

	//  Slot: 12
	public abstract void SetNoSkinMergeWithCondition(bool noMerge);

	//  Slot: 13
	public abstract void SetUpdateTextureSizeByChannelType(bool update);

	//  Slot: 14
	public abstract void EnableDebugLog(bool enable);

	//  Slot: 15
	public abstract void SetVisible(bool visible);

	//  Slot: 16
	public abstract UMAContextIndividual UseIndividualContextCache(SlotOverlayAssetCache cache);

	//  Slot: 17
	public abstract void SetOverrideDecalTexture(Texture tex, uint clothId, int recipeHash);

	//  Slot: 18
	public abstract bool SetJerseyNumberInfo(JerseyCaptureInfo info);
}
