// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCommonBannerNotificationViewData // TypeDefIndex: 21241
{

	// Fields
	public string FirstLineStr; // 0x10
	public string SecondLineStr; // 0x18
	public string FirstLineKey; // 0x20
	public string SecondLineKey; // 0x28
	public bool IsOpeningNotification; // 0x30
	public bool ResetContentRootPosition; // 0x31
	public ResourceID PrefabRes; // 0x34
	public ResourceID IconSprite; // 0x38
	public Nullable<Color32> IconSpriteColor; // 0x3C
	public Action<UIHudCommonBannerNotificationShowRefrence> OnPlayCallback; // 0x48
	public Action<UIHudCommonBannerNotificationShowRefrence> OnFinishedCallback; // 0x50
	public ResourceID SoundRes; // 0x58
	public ResourceID EffectRes; // 0x5C

	// Methods

	// RVA: 0x347B160 Offset: 0x347B160 VA: 0x347B160
	public void .ctor(ResourceID prefabRes, string firstLineStr, string secondLineStr, bool isOpeningNotification = false, ResourceID iconSprite, Action<UIHudCommonBannerNotificationShowRefrence> onPlayCallback, Action<UIHudCommonBannerNotificationShowRefrence> onFinishedCallback, string soundRes = "", Nullable<Color32> iconSpriteColor, string effectRes = "") { }
}
