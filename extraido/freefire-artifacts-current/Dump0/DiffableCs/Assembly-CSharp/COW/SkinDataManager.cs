// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkinDataManager : SingletonModule<SkinDataManager> // TypeDefIndex: 14439
{

	// Fields
	private DeviceWhiteListSpecialData m_matchingDeviceWhiteListSpecialData; // 0x18

	// Properties
	public DeviceWhiteListSpecialData MatchingDeviceWhiteListSkinData { get; }

	// Methods

	// RVA: 0x162D980 Offset: 0x162D980 VA: 0x162D980
	public DeviceWhiteListSpecialData get_MatchingDeviceWhiteListSkinData() { }

	// RVA: 0x162D9D8 Offset: 0x162D9D8 VA: 0x162D9D8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x162E19C Offset: 0x162E19C VA: 0x162E19C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x162E1FC Offset: 0x162E1FC VA: 0x162E1FC
	public bool CheckApplySkinFlagByType(SkinDataManager.SkinType type) { }

	// RVA: 0x162E330 Offset: 0x162E330 VA: 0x162E330
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkinType // TypeDefIndex: 14437
{

	// Fields
	public int value__; // 0x0
	public const SkinDataManager.SkinType Weapon = 0;
	public const SkinDataManager.SkinType FistWeapon = 1;
	public const SkinDataManager.SkinType BackPack = 2;
	public const SkinDataManager.SkinType LootBox = 3;
	public const SkinDataManager.SkinType Parachute = 4;
	public const SkinDataManager.SkinType Skyboard = 5;
	public const SkinDataManager.SkinType Flight = 6;
	public const SkinDataManager.SkinType Vehicle = 7;
	public const SkinDataManager.SkinType ActionCollection = 8;
	public const SkinDataManager.SkinType Emote = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14438
{

	// Fields
	public static readonly SkinDataManager.<>c <>9; // 0x0
	public static Comparison<DeviceWhiteListSpecialData> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x162E388 Offset: 0x162E388 VA: 0x162E388
	private static void .cctor() { }

	// RVA: 0x162E3EC Offset: 0x162E3EC VA: 0x162E3EC
	public void .ctor() { }

	// RVA: 0x162E3F4 Offset: 0x162E3F4 VA: 0x162E3F4
	internal int <OnInit>b__4_0(DeviceWhiteListSpecialData a, DeviceWhiteListSpecialData b) { }
}
