// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class ShadowCloneTemplateHelper // TypeDefIndex: 27290
{

	// Methods

	// RVA: 0x4D668B0 Offset: 0x4D668B0 VA: 0x4D668B0
	public static bool IsShadowCloneTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D66D3C Offset: 0x4D66D3C VA: 0x4D66D3C
	public static uint GetEffectiveMemberCount(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D66E38 Offset: 0x4D66E38 VA: 0x4D66E38
	public static bool IsSameAvatarPos(GroupPhotoTemplateData templateData, uint posId) { }

	// RVA: 0x4D66EE4 Offset: 0x4D66EE4 VA: 0x4D66EE4
	public static bool IsLockedSameAvatarPos(GroupPhotoTemplateData templateData, uint posId) { }

	// RVA: 0x4D66950 Offset: 0x4D66950 VA: 0x4D66950
	public static uint GetSourcePosId(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D66A10 Offset: 0x4D66A10 VA: 0x4D66A10
	public static List<uint> GetValidSameAvatarIds(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D66F74 Offset: 0x4D66F74 VA: 0x4D66F74
	public static uint GetAvatarPosId(SortedDictionary<uint, GroupPhotoAvatar> posToAvatarDic, ulong accountId) { }

	// RVA: 0x4D67150 Offset: 0x4D67150 VA: 0x4D67150
	public static SortedDictionary<uint, GroupPhotoAvatar> CreateShadowCloneWorkingAvatarData(GroupPhotoTemplateData templateData, SortedDictionary<uint, GroupPhotoAvatar> sourceAvatarDic, ulong selfAccountId, string selfNickName) { }

	// RVA: 0x4D6766C Offset: 0x4D6766C VA: 0x4D6766C
	public static GroupPhotoAvatar CloneAvatar(GroupPhotoAvatar sourceAvatar, uint targetPosId = 0, uint sourcePosId = 0) { }
}
