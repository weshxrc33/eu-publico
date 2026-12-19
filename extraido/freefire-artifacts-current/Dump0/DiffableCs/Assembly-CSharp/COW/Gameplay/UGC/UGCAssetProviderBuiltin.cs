// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public sealed class UGCAssetProviderBuiltin : UGCAssetProviderBase // TypeDefIndex: 33244
{

	// Fields
	private readonly EUGCAssetProviderType _providerId; // 0x18
	private readonly Dictionary<string, UGCAssetMetadata> _assetIdToMeta; // 0x20
	private readonly Dictionary<string, UGCPreview> _uuidToUGCPreview; // 0x28
	private readonly HashSet<string> _loadedTags; // 0x30

	// Properties
	public override EUGCAssetProviderType ProviderId { get; }
	public override string DisplayName { get; }

	// Methods

	// RVA: 0x58D759C Offset: 0x58D759C VA: 0x58D759C
	public void .ctor(EUGCAssetProviderType providerId) { }

	// RVA: 0x58D76E4 Offset: 0x58D76E4 VA: 0x58D76E4 Slot: 4
	public override EUGCAssetProviderType get_ProviderId() { }

	// RVA: 0x58D7744 Offset: 0x58D7744 VA: 0x58D7744 Slot: 5
	public override string get_DisplayName() { }

	// RVA: 0x58D783C Offset: 0x58D783C VA: 0x58D783C Slot: 6
	public override void Initialize(UGCAssetExplorer explorer) { }

	// RVA: 0x58D7938 Offset: 0x58D7938 VA: 0x58D7938 Slot: 19
	public override void EnsureAssetsForQuery(UGCQuery query) { }

	// RVA: 0x58DD5AC Offset: 0x58DD5AC VA: 0x58DD5AC
	private static string SafeId(string prefer, string fallback) { }

	// RVA: 0x58DD678 Offset: 0x58DD678 VA: 0x58DD678
	private void RegisterList(string category, List<CSVBaseData> list, MFABJLNMPLP resType, Func<GNLMCDANCJO, string> getId, Func<GNLMCDANCJO, string> getName, Func<GNLMCDANCJO, UGCPreview> createPreview, Func<CSVBaseData, GNLMCDANCJO> toBase) { }

	// RVA: 0x58DDD48 Offset: 0x58DDD48 VA: 0x58DDD48 Slot: 8
	public override UGCAssetMetadata GetAssetMetadata(string assetId) { }

	// RVA: 0x58DDE2C Offset: 0x58DDE2C VA: 0x58DDE2C Slot: 9
	public override void PrepareAssetForLoad(UGCAssetRef asset) { }

	// RVA: 0x58DDE90 Offset: 0x58DDE90 VA: 0x58DDE90 Slot: 12
	public override bool IsAssetInUse(UGCAssetRef asset, bool IgnorePackage = false) { }

	// RVA: 0x58DDF0C Offset: 0x58DDF0C VA: 0x58DDF0C Slot: 10
	public override bool DeleteAsset(UGCAssetRef asset) { }

	// RVA: 0x58DDF70 Offset: 0x58DDF70 VA: 0x58DDF70 Slot: 11
	public override bool IsPackageAsset(UGCAssetRef asset) { }

	// RVA: 0x58DDFD4 Offset: 0x58DDFD4 VA: 0x58DDFD4 Slot: 13
	public override bool RenameAsset(UGCAssetRef asset, string newName) { }

	// RVA: 0x58DE04C Offset: 0x58DE04C VA: 0x58DE04C Slot: 14
	public override bool TryCreatePreview(string assetId, UGCPreviewOptions options, out UGCPreview preview) { }

	// RVA: 0x58D8064 Offset: 0x58D8064 VA: 0x58D8064
	private void RegisterIcons() { }

	// RVA: 0x58D83F8 Offset: 0x58D83F8 VA: 0x58D83F8
	private void RegisterTextures() { }

	// RVA: 0x58D878C Offset: 0x58D878C VA: 0x58D878C
	private void RegisterSounds() { }

	// RVA: 0x58D8B20 Offset: 0x58D8B20 VA: 0x58D8B20
	private void RegisterVfx() { }

	// RVA: 0x58D8EB4 Offset: 0x58D8EB4 VA: 0x58D8EB4
	private void RegisterObjects() { }

	// RVA: 0x58D9364 Offset: 0x58D9364 VA: 0x58D9364
	private void RegisterItems() { }

	// RVA: 0x58D96F8 Offset: 0x58D96F8 VA: 0x58D96F8
	private void RegisterItemGenerators() { }

	// RVA: 0x58D9CC8 Offset: 0x58D9CC8 VA: 0x58D9CC8
	private void RegisterWeaponGenerators() { }

	// RVA: 0x58DA260 Offset: 0x58DA260 VA: 0x58DA260
	private void RegisterSkyEnv() { }

	// RVA: 0x58DA5F4 Offset: 0x58DA5F4 VA: 0x58DA5F4
	private void RegisterClothes() { }

	// RVA: 0x58DAA38 Offset: 0x58DAA38 VA: 0x58DAA38
	private void RegisterNPCAvatars() { }

	// RVA: 0x58DAE8C Offset: 0x58DAE8C VA: 0x58DAE8C
	private void RegisterPetClothes() { }

	// RVA: 0x58DB2E0 Offset: 0x58DB2E0 VA: 0x58DB2E0
	private void RegisterPetEmotes() { }

	// RVA: 0x58DB734 Offset: 0x58DB734 VA: 0x58DB734
	private void RegisterNPCAnimStateClips() { }

	// RVA: 0x58DBB88 Offset: 0x58DBB88 VA: 0x58DBB88
	private void RegisterWeaponSkins() { }

	// RVA: 0x58DBFDC Offset: 0x58DBFDC VA: 0x58DBFDC
	private void RegisterEmotes() { }

	// RVA: 0x58DC430 Offset: 0x58DC430 VA: 0x58DC430
	private void RegisterVehicleSkins() { }

	// RVA: 0x58DC884 Offset: 0x58DC884 VA: 0x58DC884
	private void RegisterBagSkins() { }

	// RVA: 0x58DCCD8 Offset: 0x58DCCD8 VA: 0x58DCCD8
	private void RegisterAvatarSkills() { }

	// RVA: 0x58DD12C Offset: 0x58DD12C VA: 0x58DD12C
	private void RegisterDialogueStyles() { }

	// RVA: 0x58DE148 Offset: 0x58DE148 VA: 0x58DE148
	public void <>iFixBaseProxy_Initialize(UGCAssetExplorer P0) { }

	// RVA: 0x58DE150 Offset: 0x58DE150 VA: 0x58DE150
	public void <>iFixBaseProxy_EnsureAssetsForQuery(UGCQuery P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33243
{

	// Fields
	public static readonly UGCAssetProviderBuiltin.<>c <>9; // 0x0
	public static Func<GNLMCDANCJO, string> <>9__20_0; // 0x8
	public static Func<GNLMCDANCJO, string> <>9__20_1; // 0x10
	public static Func<GNLMCDANCJO, UGCPreview> <>9__20_2; // 0x18
	public static Func<GNLMCDANCJO, string> <>9__21_0; // 0x20
	public static Func<GNLMCDANCJO, string> <>9__21_1; // 0x28
	public static Func<GNLMCDANCJO, UGCPreview> <>9__21_2; // 0x30
	public static Func<GNLMCDANCJO, string> <>9__22_0; // 0x38
	public static Func<GNLMCDANCJO, string> <>9__22_1; // 0x40
	public static Func<GNLMCDANCJO, UGCPreview> <>9__22_2; // 0x48
	public static Func<GNLMCDANCJO, string> <>9__23_0; // 0x50
	public static Func<GNLMCDANCJO, string> <>9__23_1; // 0x58
	public static Func<GNLMCDANCJO, UGCPreview> <>9__23_2; // 0x60
	public static Func<GNLMCDANCJO, string> <>9__24_0; // 0x68
	public static Func<GNLMCDANCJO, string> <>9__24_1; // 0x70
	public static Func<GNLMCDANCJO, UGCPreview> <>9__24_2; // 0x78
	public static Func<GNLMCDANCJO, string> <>9__25_0; // 0x80
	public static Func<GNLMCDANCJO, string> <>9__25_1; // 0x88
	public static Func<GNLMCDANCJO, UGCPreview> <>9__25_2; // 0x90
	public static Func<GNLMCDANCJO, string> <>9__26_0; // 0x98
	public static Func<GNLMCDANCJO, string> <>9__26_1; // 0xA0
	public static Func<GNLMCDANCJO, UGCPreview> <>9__26_2; // 0xA8
	public static Func<GNLMCDANCJO, string> <>9__27_0; // 0xB0
	public static Func<GNLMCDANCJO, string> <>9__27_1; // 0xB8
	public static Func<GNLMCDANCJO, UGCPreview> <>9__27_2; // 0xC0
	public static Func<GNLMCDANCJO, string> <>9__28_0; // 0xC8
	public static Func<GNLMCDANCJO, string> <>9__28_1; // 0xD0
	public static Func<GNLMCDANCJO, UGCPreview> <>9__28_2; // 0xD8
	public static Func<GNLMCDANCJO, string> <>9__29_0; // 0xE0
	public static Func<GNLMCDANCJO, string> <>9__29_1; // 0xE8
	public static Func<GNLMCDANCJO, UGCPreview> <>9__29_2; // 0xF0
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__29_3; // 0xF8
	public static Func<GNLMCDANCJO, string> <>9__30_0; // 0x100
	public static Func<GNLMCDANCJO, string> <>9__30_1; // 0x108
	public static Func<GNLMCDANCJO, UGCPreview> <>9__30_2; // 0x110
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__30_3; // 0x118
	public static Func<GNLMCDANCJO, string> <>9__31_0; // 0x120
	public static Func<GNLMCDANCJO, string> <>9__31_1; // 0x128
	public static Func<GNLMCDANCJO, UGCPreview> <>9__31_2; // 0x130
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__31_3; // 0x138
	public static Func<GNLMCDANCJO, string> <>9__32_0; // 0x140
	public static Func<GNLMCDANCJO, string> <>9__32_1; // 0x148
	public static Func<GNLMCDANCJO, UGCPreview> <>9__32_2; // 0x150
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__32_3; // 0x158
	public static Func<GNLMCDANCJO, string> <>9__33_0; // 0x160
	public static Func<GNLMCDANCJO, string> <>9__33_1; // 0x168
	public static Func<GNLMCDANCJO, UGCPreview> <>9__33_2; // 0x170
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__33_3; // 0x178
	public static Func<GNLMCDANCJO, string> <>9__34_0; // 0x180
	public static Func<GNLMCDANCJO, string> <>9__34_1; // 0x188
	public static Func<GNLMCDANCJO, UGCPreview> <>9__34_2; // 0x190
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__34_3; // 0x198
	public static Func<GNLMCDANCJO, string> <>9__35_0; // 0x1A0
	public static Func<GNLMCDANCJO, string> <>9__35_1; // 0x1A8
	public static Func<GNLMCDANCJO, UGCPreview> <>9__35_2; // 0x1B0
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__35_3; // 0x1B8
	public static Func<GNLMCDANCJO, string> <>9__36_0; // 0x1C0
	public static Func<GNLMCDANCJO, string> <>9__36_1; // 0x1C8
	public static Func<GNLMCDANCJO, UGCPreview> <>9__36_2; // 0x1D0
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__36_3; // 0x1D8
	public static Func<GNLMCDANCJO, string> <>9__37_0; // 0x1E0
	public static Func<GNLMCDANCJO, string> <>9__37_1; // 0x1E8
	public static Func<GNLMCDANCJO, UGCPreview> <>9__37_2; // 0x1F0
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__37_3; // 0x1F8
	public static Func<GNLMCDANCJO, string> <>9__38_0; // 0x200
	public static Func<GNLMCDANCJO, string> <>9__38_1; // 0x208
	public static Func<GNLMCDANCJO, UGCPreview> <>9__38_2; // 0x210
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__38_3; // 0x218
	public static Func<GNLMCDANCJO, string> <>9__39_0; // 0x220
	public static Func<GNLMCDANCJO, string> <>9__39_1; // 0x228
	public static Func<GNLMCDANCJO, UGCPreview> <>9__39_2; // 0x230
	public static Func<CSVBaseData, GNLMCDANCJO> <>9__39_3; // 0x238

	// Methods

	// RVA: 0x58DE158 Offset: 0x58DE158 VA: 0x58DE158
	private static void .cctor() { }

	// RVA: 0x58DE1BC Offset: 0x58DE1BC VA: 0x58DE1BC
	public void .ctor() { }

	// RVA: 0x58DE1C4 Offset: 0x58DE1C4 VA: 0x58DE1C4
	internal string <RegisterIcons>b__20_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE1E0 Offset: 0x58DE1E0 VA: 0x58DE1E0
	internal string <RegisterIcons>b__20_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE1F8 Offset: 0x58DE1F8 VA: 0x58DE1F8
	internal UGCPreview <RegisterIcons>b__20_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE2A4 Offset: 0x58DE2A4 VA: 0x58DE2A4
	internal string <RegisterTextures>b__21_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE2C0 Offset: 0x58DE2C0 VA: 0x58DE2C0
	internal string <RegisterTextures>b__21_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE2D8 Offset: 0x58DE2D8 VA: 0x58DE2D8
	internal UGCPreview <RegisterTextures>b__21_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE384 Offset: 0x58DE384 VA: 0x58DE384
	internal string <RegisterSounds>b__22_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE3A0 Offset: 0x58DE3A0 VA: 0x58DE3A0
	internal string <RegisterSounds>b__22_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE3B8 Offset: 0x58DE3B8 VA: 0x58DE3B8
	internal UGCPreview <RegisterSounds>b__22_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE464 Offset: 0x58DE464 VA: 0x58DE464
	internal string <RegisterVfx>b__23_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE480 Offset: 0x58DE480 VA: 0x58DE480
	internal string <RegisterVfx>b__23_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE498 Offset: 0x58DE498 VA: 0x58DE498
	internal UGCPreview <RegisterVfx>b__23_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE544 Offset: 0x58DE544 VA: 0x58DE544
	internal string <RegisterObjects>b__24_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE560 Offset: 0x58DE560 VA: 0x58DE560
	internal string <RegisterObjects>b__24_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE578 Offset: 0x58DE578 VA: 0x58DE578
	internal UGCPreview <RegisterObjects>b__24_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE628 Offset: 0x58DE628 VA: 0x58DE628
	internal string <RegisterItems>b__25_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE644 Offset: 0x58DE644 VA: 0x58DE644
	internal string <RegisterItems>b__25_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE65C Offset: 0x58DE65C VA: 0x58DE65C
	internal UGCPreview <RegisterItems>b__25_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE70C Offset: 0x58DE70C VA: 0x58DE70C
	internal string <RegisterItemGenerators>b__26_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE728 Offset: 0x58DE728 VA: 0x58DE728
	internal string <RegisterItemGenerators>b__26_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE740 Offset: 0x58DE740 VA: 0x58DE740
	internal UGCPreview <RegisterItemGenerators>b__26_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE7F0 Offset: 0x58DE7F0 VA: 0x58DE7F0
	internal string <RegisterWeaponGenerators>b__27_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE80C Offset: 0x58DE80C VA: 0x58DE80C
	internal string <RegisterWeaponGenerators>b__27_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE824 Offset: 0x58DE824 VA: 0x58DE824
	internal UGCPreview <RegisterWeaponGenerators>b__27_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE8D4 Offset: 0x58DE8D4 VA: 0x58DE8D4
	internal string <RegisterSkyEnv>b__28_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE8F0 Offset: 0x58DE8F0 VA: 0x58DE8F0
	internal string <RegisterSkyEnv>b__28_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE908 Offset: 0x58DE908 VA: 0x58DE908
	internal UGCPreview <RegisterSkyEnv>b__28_2(GNLMCDANCJO row) { }

	// RVA: 0x58DE9B4 Offset: 0x58DE9B4 VA: 0x58DE9B4
	internal string <RegisterClothes>b__29_0(GNLMCDANCJO d) { }

	// RVA: 0x58DE9D0 Offset: 0x58DE9D0 VA: 0x58DE9D0
	internal string <RegisterClothes>b__29_1(GNLMCDANCJO d) { }

	// RVA: 0x58DE9E8 Offset: 0x58DE9E8 VA: 0x58DE9E8
	internal UGCPreview <RegisterClothes>b__29_2(GNLMCDANCJO row) { }

	// RVA: 0x58DEAF4 Offset: 0x58DEAF4 VA: 0x58DEAF4
	internal GNLMCDANCJO <RegisterClothes>b__29_3(CSVBaseData csv) { }

	// RVA: 0x58DEB80 Offset: 0x58DEB80 VA: 0x58DEB80
	internal string <RegisterNPCAvatars>b__30_0(GNLMCDANCJO d) { }

	// RVA: 0x58DEBB4 Offset: 0x58DEBB4 VA: 0x58DEBB4
	internal string <RegisterNPCAvatars>b__30_1(GNLMCDANCJO d) { }

	// RVA: 0x58DEBCC Offset: 0x58DEBCC VA: 0x58DEBCC
	internal UGCPreview <RegisterNPCAvatars>b__30_2(GNLMCDANCJO row) { }

	// RVA: 0x58DED28 Offset: 0x58DED28 VA: 0x58DED28
	internal GNLMCDANCJO <RegisterNPCAvatars>b__30_3(CSVBaseData csv) { }

	// RVA: 0x58DEDB4 Offset: 0x58DEDB4 VA: 0x58DEDB4
	internal string <RegisterPetClothes>b__31_0(GNLMCDANCJO d) { }

	// RVA: 0x58DEDE8 Offset: 0x58DEDE8 VA: 0x58DEDE8
	internal string <RegisterPetClothes>b__31_1(GNLMCDANCJO d) { }

	// RVA: 0x58DEE00 Offset: 0x58DEE00 VA: 0x58DEE00
	internal UGCPreview <RegisterPetClothes>b__31_2(GNLMCDANCJO row) { }

	// RVA: 0x58DEF5C Offset: 0x58DEF5C VA: 0x58DEF5C
	internal GNLMCDANCJO <RegisterPetClothes>b__31_3(CSVBaseData csv) { }

	// RVA: 0x58DEFE8 Offset: 0x58DEFE8 VA: 0x58DEFE8
	internal string <RegisterPetEmotes>b__32_0(GNLMCDANCJO d) { }

	// RVA: 0x58DF01C Offset: 0x58DF01C VA: 0x58DF01C
	internal string <RegisterPetEmotes>b__32_1(GNLMCDANCJO d) { }

	// RVA: 0x58DF034 Offset: 0x58DF034 VA: 0x58DF034
	internal UGCPreview <RegisterPetEmotes>b__32_2(GNLMCDANCJO row) { }

	// RVA: 0x58DF190 Offset: 0x58DF190 VA: 0x58DF190
	internal GNLMCDANCJO <RegisterPetEmotes>b__32_3(CSVBaseData csv) { }

	// RVA: 0x58DF21C Offset: 0x58DF21C VA: 0x58DF21C
	internal string <RegisterNPCAnimStateClips>b__33_0(GNLMCDANCJO d) { }

	// RVA: 0x58DF314 Offset: 0x58DF314 VA: 0x58DF314
	internal string <RegisterNPCAnimStateClips>b__33_1(GNLMCDANCJO d) { }

	// RVA: 0x58DF32C Offset: 0x58DF32C VA: 0x58DF32C
	internal UGCPreview <RegisterNPCAnimStateClips>b__33_2(GNLMCDANCJO row) { }

	// RVA: 0x58DF3AC Offset: 0x58DF3AC VA: 0x58DF3AC
	internal GNLMCDANCJO <RegisterNPCAnimStateClips>b__33_3(CSVBaseData csv) { }

	// RVA: 0x58DF438 Offset: 0x58DF438 VA: 0x58DF438
	internal string <RegisterWeaponSkins>b__34_0(GNLMCDANCJO d) { }

	// RVA: 0x58DF46C Offset: 0x58DF46C VA: 0x58DF46C
	internal string <RegisterWeaponSkins>b__34_1(GNLMCDANCJO d) { }

	// RVA: 0x58DF484 Offset: 0x58DF484 VA: 0x58DF484
	internal UGCPreview <RegisterWeaponSkins>b__34_2(GNLMCDANCJO row) { }

	// RVA: 0x58DF590 Offset: 0x58DF590 VA: 0x58DF590
	internal GNLMCDANCJO <RegisterWeaponSkins>b__34_3(CSVBaseData csv) { }

	// RVA: 0x58DF61C Offset: 0x58DF61C VA: 0x58DF61C
	internal string <RegisterEmotes>b__35_0(GNLMCDANCJO d) { }

	// RVA: 0x58DF650 Offset: 0x58DF650 VA: 0x58DF650
	internal string <RegisterEmotes>b__35_1(GNLMCDANCJO d) { }

	// RVA: 0x58DF668 Offset: 0x58DF668 VA: 0x58DF668
	internal UGCPreview <RegisterEmotes>b__35_2(GNLMCDANCJO row) { }

	// RVA: 0x58DF7BC Offset: 0x58DF7BC VA: 0x58DF7BC
	internal GNLMCDANCJO <RegisterEmotes>b__35_3(CSVBaseData csv) { }

	// RVA: 0x58DF848 Offset: 0x58DF848 VA: 0x58DF848
	internal string <RegisterVehicleSkins>b__36_0(GNLMCDANCJO d) { }

	// RVA: 0x58DF864 Offset: 0x58DF864 VA: 0x58DF864
	internal string <RegisterVehicleSkins>b__36_1(GNLMCDANCJO d) { }

	// RVA: 0x58DF87C Offset: 0x58DF87C VA: 0x58DF87C
	internal UGCPreview <RegisterVehicleSkins>b__36_2(GNLMCDANCJO row) { }

	// RVA: 0x58DF988 Offset: 0x58DF988 VA: 0x58DF988
	internal GNLMCDANCJO <RegisterVehicleSkins>b__36_3(CSVBaseData csv) { }

	// RVA: 0x58DFA14 Offset: 0x58DFA14 VA: 0x58DFA14
	internal string <RegisterBagSkins>b__37_0(GNLMCDANCJO d) { }

	// RVA: 0x58DFA30 Offset: 0x58DFA30 VA: 0x58DFA30
	internal string <RegisterBagSkins>b__37_1(GNLMCDANCJO d) { }

	// RVA: 0x58DFA48 Offset: 0x58DFA48 VA: 0x58DFA48
	internal UGCPreview <RegisterBagSkins>b__37_2(GNLMCDANCJO row) { }

	// RVA: 0x58DFB54 Offset: 0x58DFB54 VA: 0x58DFB54
	internal GNLMCDANCJO <RegisterBagSkins>b__37_3(CSVBaseData csv) { }

	// RVA: 0x58DFBE0 Offset: 0x58DFBE0 VA: 0x58DFBE0
	internal string <RegisterAvatarSkills>b__38_0(GNLMCDANCJO d) { }

	// RVA: 0x58DFC14 Offset: 0x58DFC14 VA: 0x58DFC14
	internal string <RegisterAvatarSkills>b__38_1(GNLMCDANCJO d) { }

	// RVA: 0x58DFC2C Offset: 0x58DFC2C VA: 0x58DFC2C
	internal UGCPreview <RegisterAvatarSkills>b__38_2(GNLMCDANCJO row) { }

	// RVA: 0x58DFD38 Offset: 0x58DFD38 VA: 0x58DFD38
	internal GNLMCDANCJO <RegisterAvatarSkills>b__38_3(CSVBaseData csv) { }

	// RVA: 0x58DFDC4 Offset: 0x58DFDC4 VA: 0x58DFDC4
	internal string <RegisterDialogueStyles>b__39_0(GNLMCDANCJO d) { }

	// RVA: 0x58DFDE0 Offset: 0x58DFDE0 VA: 0x58DFDE0
	internal string <RegisterDialogueStyles>b__39_1(GNLMCDANCJO d) { }

	// RVA: 0x58DFE24 Offset: 0x58DFE24 VA: 0x58DFE24
	internal UGCPreview <RegisterDialogueStyles>b__39_2(GNLMCDANCJO row) { }

	// RVA: 0x58DFED0 Offset: 0x58DFED0 VA: 0x58DFED0
	internal GNLMCDANCJO <RegisterDialogueStyles>b__39_3(CSVBaseData csv) { }
}
