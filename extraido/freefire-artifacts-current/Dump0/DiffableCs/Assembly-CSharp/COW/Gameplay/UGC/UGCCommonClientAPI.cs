// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCCommonClientAPI // TypeDefIndex: 32911
{

	// Methods

	// RVA: 0x57A0554 Offset: 0x57A0554 VA: 0x57A0554
	public static void PlaySound(string audioType, float speed = 1) { }

	// RVA: 0x57A05F0 Offset: 0x57A05F0 VA: 0x57A05F0
	public static void PlayEffect(List<FGKOEGNKFBE> args) { }

	// RVA: 0x57A0B9C Offset: 0x57A0B9C VA: 0x57A0B9C
	public static void ShowTips(List<FGKOEGNKFBE> args) { }

	// RVA: 0x57A0DE8 Offset: 0x57A0DE8 VA: 0x57A0DE8
	public static void PlayEmote(List<FGKOEGNKFBE> args) { }

	// RVA: 0x57A12D8 Offset: 0x57A12D8 VA: 0x57A12D8
	public static void PlayEmoteByEntityID(string playerEntityID, string animClipResUUID, bool isLooping = false, bool overrideGamePlayControl = false, bool isCustomAnimClipRes = false, bool localOnly = false) { }

	// RVA: 0x57A1B4C Offset: 0x57A1B4C VA: 0x57A1B4C
	public static void PauseAnimtion(List<FGKOEGNKFBE> args) { }

	// RVA: 0x57A1FEC Offset: 0x57A1FEC VA: 0x57A1FEC
	public static void ControlCharacterAnimationClip(List<FGKOEGNKFBE> args) { }

	// RVA: 0x57A1C3C Offset: 0x57A1C3C VA: 0x57A1C3C
	public static void PauseAnimationByEntityID(string bindEntityID, bool pause) { }

	// RVA: 0x57A18C8 Offset: 0x57A18C8 VA: 0x57A18C8
	private static void TryResolveEmoteTarget(string entityID, out IUGCPlayer player, out UGCLevelObjectCustom customLevelObj) { }

	// RVA: 0x57A22D0 Offset: 0x57A22D0 VA: 0x57A22D0
	public void .ctor() { }
}
