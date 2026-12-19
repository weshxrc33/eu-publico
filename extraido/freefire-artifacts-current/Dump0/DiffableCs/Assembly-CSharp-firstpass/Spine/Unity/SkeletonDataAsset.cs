// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(fileName = "New SkeletonDataAsset", menuName = "Spine/SkeletonData Asset")]
public class SkeletonDataAsset : ScriptableObject // TypeDefIndex: 41940
{

	// Fields
	public AtlasAssetBase[] atlasAssets; // 0x18
	public float scale; // 0x20
	public TextAsset skeletonJSON; // 0x28
	public bool isUpgradingBlendModeMaterials; // 0x30
	public BlendModeMaterials blendModeMaterials; // 0x38
	[Tooltip("Use SkeletonDataModifierAssets to apply changes to the SkeletonData after being loaded, such as apply blend mode Materials to Attachments under slots with special blend modes.")]
	public List<SkeletonDataModifierAsset> skeletonDataModifiers; // 0x40
	[SpineAnimation("", "", false, false)]
	public string[] fromAnimation; // 0x48
	[SpineAnimation("", "", false, false)]
	public string[] toAnimation; // 0x50
	public float[] duration; // 0x58
	public float defaultMix; // 0x60
	public RuntimeAnimatorController controller; // 0x68
	private SkeletonData skeletonData; // 0x70
	private AnimationStateData stateData; // 0x78

	// Properties
	public bool IsLoaded { get; }

	// Methods

	// RVA: 0x143D184 Offset: 0x143D184 VA: 0x143D184
	public bool get_IsLoaded() { }

	// RVA: 0x143D194 Offset: 0x143D194 VA: 0x143D194
	public void Clear() { }

	// RVA: 0x143D1C8 Offset: 0x143D1C8 VA: 0x143D1C8
	public AnimationStateData GetAnimationStateData() { }

	// RVA: 0x143BAD8 Offset: 0x143BAD8 VA: 0x143BAD8
	public SkeletonData GetSkeletonData(bool quiet) { }

	// RVA: 0x143D724 Offset: 0x143D724 VA: 0x143D724
	internal void InitializeWithData(SkeletonData sd) { }

	// RVA: 0x143D7B8 Offset: 0x143D7B8 VA: 0x143D7B8
	public void FillStateData() { }

	// RVA: 0x143D208 Offset: 0x143D208 VA: 0x143D208
	internal Atlas[] GetAtlasArray() { }

	// RVA: 0x143D458 Offset: 0x143D458 VA: 0x143D458
	internal static SkeletonData ReadSkeletonData(byte[] bytes, AttachmentLoader attachmentLoader, float scale) { }

	// RVA: 0x143D624 Offset: 0x143D624 VA: 0x143D624
	internal static SkeletonData ReadSkeletonData(string text, AttachmentLoader attachmentLoader, float scale) { }

	// RVA: 0x143D898 Offset: 0x143D898 VA: 0x143D898
	public void .ctor() { }
}
