// Dll : Assembly-CSharp.dll
// Namespace: UMACharacterSystem
public class DynamicCharacterAvatar : UmaAvatarWithSlots<UMATextRecipe>, IUmaAvatar, IUmaAvatarWithSlots, IUmaAvatarBase // TypeDefIndex: 1057
{

	// Fields
	public UMADataEvent RecipeUpdated; // 0xC8
	[Tooltip("Selects the race to used. When initialized, the Avatar will use the base recipe from the RaceData selected.")]
	public DynamicCharacterAvatar.RaceSetter activeRace; // 0xD0
	[EnumFlags]
	public ChangeRaceOptions defaultChangeRaceOptions; // 0xD8
	[Tooltip("Any colors here are set when the Avatar is first generated and updated as the values are changed using the color sliders")]
	public DynamicCharacterAvatar.ColorValueList characterColors; // 0xE0
	[EnumFlags]
	public DynamicCharacterAvatar.LoadOptions defaultLoadOptions; // 0xE8
	[Tooltip("If true ALL the colors in the 'characterColors' section of the component are added to the recipe on save. Otherwise only the colors used by the recipe are saved (UMA default)")]
	public bool ensureSharedColors; // 0xEC
	[HideInInspector]
	public List<string> assetBundlesUsedbyCharacter; // 0xF0
	public bool IsAsyncGeneration; // 0xF8
	[SerializeField]
	[Tooltip("Builds the character on recipe load or race changed. If you want to load multiple recipes into a character you can disable this and enable it when you are done. By default this should be true.")]
	private bool _buildCharacterEnabled; // 0xF9
	private string cacheStateNull; // 0x100
	private List<string> HiddenSlots; // 0x108
	private bool _isFirstSettingsBuild; // 0x110
	private List<UMATextRecipe> _visibleRecipes; // 0x118
	private List<KeyValuePair<SlotData, AdditiveInfo>> m_AdditiveSlots; // 0x120
	private List<int> m_RecipeSlotsStarts; // 0x128
	private bool m_CustomTextureDirty; // 0x130

	// Properties
	public string RacePreset { get; set; }
	public Dictionary<string, List<UMATextRecipe>> AvailableRecipes { get; }
	public List<string> CurrentWardrobeSlots { get; }
	public List<DynamicCharacterAvatar.ColorValue> ActiveColors { get; }
	public bool BuildCharacterEnabled { get; set; }
	private bool BuildUsingComponentSettings { get; }

	// Methods

	// RVA: 0x17CC334 Offset: 0x17CC334 VA: 0x17CC334
	public string get_RacePreset() { }

	// RVA: 0x17CC350 Offset: 0x17CC350 VA: 0x17CC350
	public void set_RacePreset(string value) { }

	// RVA: 0x17CC36C Offset: 0x17CC36C VA: 0x17CC36C
	public Dictionary<string, List<UMATextRecipe>> get_AvailableRecipes() { }

	// RVA: 0x17CC45C Offset: 0x17CC45C VA: 0x17CC45C
	public void AddAvailableRaceRecipesDictionary(string raceName, ref Dictionary<int, UMATextRecipe> availableRecipesDict) { }

	// RVA: 0x17CC898 Offset: 0x17CC898 VA: 0x17CC898
	public List<string> get_CurrentWardrobeSlots() { }

	// RVA: 0x17CC8C0 Offset: 0x17CC8C0 VA: 0x17CC8C0
	public List<DynamicCharacterAvatar.ColorValue> get_ActiveColors() { }

	// RVA: 0x17CC8DC Offset: 0x17CC8DC VA: 0x17CC8DC
	public bool get_BuildCharacterEnabled() { }

	// RVA: 0x17CC8E4 Offset: 0x17CC8E4 VA: 0x17CC8E4
	public void set_BuildCharacterEnabled(bool value) { }

	// RVA: 0x17CCB08 Offset: 0x17CCB08 VA: 0x17CCB08
	private bool get_BuildUsingComponentSettings() { }

	// RVA: 0x17CCC6C Offset: 0x17CCC6C VA: 0x17CCC6C Slot: 26
	public override void Awake() { }

	// RVA: 0x17CCF98 Offset: 0x17CCF98 VA: 0x17CCF98 Slot: 49
	public void BuildCharacterImmediatly() { }

	// RVA: 0x17CD1A4 Offset: 0x17CD1A4 VA: 0x17CD1A4
	public void SetAnimator(Animator amtr) { }

	// RVA: 0x17CD178 Offset: 0x17CD178 VA: 0x17CD178
	private void BuildFromComponentSettingsCOSync() { }

	[IteratorStateMachine]
	// RVA: 0x17CCB74 Offset: 0x17CCB74 VA: 0x17CCB74
	private IEnumerator BuildFromComponentSettingsCO() { }

	// RVA: 0x17CD26C Offset: 0x17CD26C VA: 0x17CD26C
	private void SetActiveRace(bool allowGenderFallback = false) { }

	// RVA: 0x17CDD38 Offset: 0x17CDD38 VA: 0x17CDD38 Slot: 45
	public void ChangeRace(string racename, ChangeRaceOptions customChangeRaceOptions = 0) { }

	// RVA: 0x17CDE1C Offset: 0x17CDE1C VA: 0x17CDE1C
	public void ChangeRace(RaceData race, ChangeRaceOptions customChangeRaceOptions = 0) { }

	// RVA: 0x17CE42C Offset: 0x17CE42C VA: 0x17CE42C
	private void PerformRaceChange(RaceData race, ChangeRaceOptions customChangeRaceOptions = 0) { }

	// RVA: 0x17CE940 Offset: 0x17CE940 VA: 0x17CE940
	protected UMATextRecipe FindSlotRecipe(string Slotname, int Recipename) { }

	// RVA: 0x17CEAC4 Offset: 0x17CEAC4 VA: 0x17CEAC4 Slot: 40
	protected override UMATextRecipe FindSlotRecipe(int Recipename) { }

	// RVA: 0x17CEB60 Offset: 0x17CEB60 VA: 0x17CEB60 Slot: 41
	protected override string GetRecipeSlot(UMATextRecipe recipe) { }

	// RVA: 0x17CEBE4 Offset: 0x17CEBE4 VA: 0x17CEBE4
	public string GetWardrobeItemName(string SlotName) { }

	// RVA: 0x17CED08 Offset: 0x17CED08 VA: 0x17CED08
	public void SetSlot(UMATextRecipe utr) { }

	// RVA: 0x17CEE34 Offset: 0x17CEE34 VA: 0x17CEE34
	public void SetSlot(string Slotname, int Recipename) { }

	// RVA: 0x17CEF84 Offset: 0x17CEF84 VA: 0x17CEF84 Slot: 58
	public bool IsSlotSuppressedByVisibleSlots(EWardrobeSlot slot) { }

	// RVA: 0x17CF118 Offset: 0x17CF118 VA: 0x17CF118 Slot: 43
	public override bool IsSlotVisible(string slot) { }

	// RVA: 0x17CF2BC Offset: 0x17CF2BC VA: 0x17CF2BC Slot: 53
	public void InitAsyncLoading(bool pre) { }

	// RVA: 0x17CF2C0 Offset: 0x17CF2C0 VA: 0x17CF2C0 Slot: 54
	public bool IsAsyncLoading() { }

	// RVA: 0x17CF2C8 Offset: 0x17CF2C8 VA: 0x17CF2C8
	private void ApplyCurrentWardrobeToNewRace() { }

	// RVA: 0x17CF63C Offset: 0x17CF63C VA: 0x17CF63C
	public void LoadWardrobeSet(List<WardrobeSettings> wardrobeSet, bool clearExisting = false) { }

	// RVA: 0x17CF8B4 Offset: 0x17CF8B4 VA: 0x17CF8B4
	public OverlayColorData GetColor(string Name) { }

	// RVA: 0x17CFA14 Offset: 0x17CFA14 VA: 0x17CFA14
	public void SetColor(string SharedColorName, Color AlbedoColor, Color MetallicRGB, float Gloss = 0, bool UpdateTexture = false) { }

	// RVA: 0x17CFB64 Offset: 0x17CFB64 VA: 0x17CFB64 Slot: 46
	public void SetColor(string Name, OverlayColorData colorData, bool UpdateTexture = true) { }

	// RVA: 0x17CFF68 Offset: 0x17CFF68 VA: 0x17CFF68 Slot: 48
	public void ForceUpdateColor() { }

	// RVA: 0x17CFDA8 Offset: 0x17CFDA8 VA: 0x17CFDA8
	public void UpdateColors(bool triggerDirty = false) { }

	// RVA: 0x17CFF70 Offset: 0x17CFF70 VA: 0x17CFF70
	private OverlayColorData[] ImportSharedColors(OverlayColorData[] colorsToLoad, DynamicCharacterAvatar.LoadOptions thisLoadOptions) { }

	// RVA: 0x17D01AC Offset: 0x17D01AC VA: 0x17D01AC
	private List<string> GetBodyColorNames() { }

	// RVA: 0x17D0194 Offset: 0x17D0194 VA: 0x17D0194
	public List<OverlayColorData> LoadBodyColors(OverlayColorData[] colorsToLoad, bool apply = false) { }

	// RVA: 0x17D01A0 Offset: 0x17D01A0 VA: 0x17D01A0
	public List<OverlayColorData> LoadWardrobeColors(OverlayColorData[] colorsToLoad, bool apply = false) { }

	// RVA: 0x17D041C Offset: 0x17D041C VA: 0x17D041C
	private List<OverlayColorData> LoadBodyOrWardrobeColors(OverlayColorData[] colorsToLoad, bool loadingBody = true, bool apply = false) { }

	// RVA: 0x17CE87C Offset: 0x17CE87C VA: 0x17CE87C
	public List<OverlayColorData> RestoreCachedBodyColors(bool apply = false, bool fullRestore = false) { }

	// RVA: 0x17CE88C Offset: 0x17CE88C VA: 0x17CE88C
	public List<OverlayColorData> RestoreCachedWardrobeColors(bool apply = false, bool fullRestore = false) { }

	// RVA: 0x17D07DC Offset: 0x17D07DC VA: 0x17D07DC
	private List<OverlayColorData> RestoreCachedBodyOrWardrobeColors(bool restoringBody = true, bool apply = false, bool fullRestore = false) { }

	[IteratorStateMachine]
	// RVA: 0x17CE89C Offset: 0x17CE89C VA: 0x17CE89C
	private IEnumerator ImportSettingsCO(UMATextRecipe.DCSUniversalPackRecipe settingsToLoad, DynamicCharacterAvatar.LoadOptions customLoadOptions = 0, bool forceDCSLoad = false) { }

	[IteratorStateMachine]
	// RVA: 0x17CCBEC Offset: 0x17CCBEC VA: 0x17CCBEC
	private IEnumerator BuildCharacterWhenReady(bool highPriority = false) { }

	// RVA: 0x17CDC6C Offset: 0x17CDC6C VA: 0x17CDC6C Slot: 50
	public void BuildCharacter() { }

	// RVA: 0x17D0CD0 Offset: 0x17D0CD0 VA: 0x17D0CD0 Slot: 51
	public void BuildCharacter(bool highPriority) { }

	// RVA: 0x17D1D3C Offset: 0x17D1D3C VA: 0x17D1D3C
	private bool LoadCharacter(UMARecipeBase umaRecipe, List<UMAWardrobeRecipe> Replaces, bool highPriority, UMATextRecipe[] umaAdditionalSerializedRecipes) { }

	// RVA: 0x17CDFE4 Offset: 0x17CDFE4 VA: 0x17CDFE4
	private void UnloadAvatar() { }

	// RVA: 0x17D20C8 Offset: 0x17D20C8 VA: 0x17D20C8
	private void FixAdditiveSlotInBaseSlots(UMAData.UMARecipe umaRecipe) { }

	// RVA: 0x17D2AB0 Offset: 0x17D2AB0 VA: 0x17D2AB0
	private void AddAdditiveToBaseSlot(SlotData[] slotDataList, int start, int end, SlotData slot, AdditiveInfo additiveInfo) { }

	// RVA: 0x17D2278 Offset: 0x17D2278 VA: 0x17D2278
	public void AddAdditionalSerializedRecipes(UMATextRecipe[] umaAdditionalSerializedRecipes) { }

	// RVA: 0x17D2C20 Offset: 0x17D2C20 VA: 0x17D2C20
	private void AddAdditiveSlots(UMATextRecipe[] recipes, List<int> recipeSlotStarts, SlotData[] slots, List<KeyValuePair<SlotData, AdditiveInfo>> additiveSlots) { }

	// RVA: 0x17D2F48 Offset: 0x17D2F48 VA: 0x17D2F48
	private void AddAdditiveToWardrobeSlot(SlotData[] slotDataList, int start, int end, SlotData slot, AdditiveInfo additiveInfo) { }

	// RVA: 0x17D2BC8 Offset: 0x17D2BC8 VA: 0x17D2BC8
	private void UpdateOverlayLimitSize(UMATextRecipe utr, UMAData.UMARecipe cachedRecipe) { }

	// RVA: 0x17D2874 Offset: 0x17D2874 VA: 0x17D2874
	private void RemoveHiddenSlots() { }

	// RVA: 0x17D3068 Offset: 0x17D3068 VA: 0x17D3068 Slot: 57
	public void SetCustomTextureDirty(bool dirty) { }

	// RVA: 0x17D3070 Offset: 0x17D3070 VA: 0x17D3070
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
public enum LoadOptions // TypeDefIndex: 1045
{

	// Fields
	public int value__; // 0x0
	public const DynamicCharacterAvatar.LoadOptions useDefaults = 0;
	public const DynamicCharacterAvatar.LoadOptions loadRace = 1;
	public const DynamicCharacterAvatar.LoadOptions loadWardrobe = 4;
	public const DynamicCharacterAvatar.LoadOptions loadBodyColors = 8;
	public const DynamicCharacterAvatar.LoadOptions loadWardrobeColors = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
public enum SaveOptions // TypeDefIndex: 1046
{

	// Fields
	public int value__; // 0x0
	public const DynamicCharacterAvatar.SaveOptions useDefaults = 0;
	public const DynamicCharacterAvatar.SaveOptions saveWardrobe = 2;
	public const DynamicCharacterAvatar.SaveOptions saveColors = 4;
	public const DynamicCharacterAvatar.SaveOptions saveAnimator = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum loadPathTypes // TypeDefIndex: 1047
{

	// Fields
	public int value__; // 0x0
	public const DynamicCharacterAvatar.loadPathTypes persistentDataPath = 0;
	public const DynamicCharacterAvatar.loadPathTypes Resources = 1;
	public const DynamicCharacterAvatar.loadPathTypes FileSystem = 2;
	public const DynamicCharacterAvatar.loadPathTypes CharacterSystem = 3;
	public const DynamicCharacterAvatar.loadPathTypes String = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum savePathTypes // TypeDefIndex: 1048
{

	// Fields
	public int value__; // 0x0
	public const DynamicCharacterAvatar.savePathTypes persistentDataPath = 0;
	public const DynamicCharacterAvatar.savePathTypes Resources = 1;
	public const DynamicCharacterAvatar.savePathTypes FileSystem = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RaceSetter // TypeDefIndex: 1049
{

	// Fields
	public string name; // 0x10
	[SerializeField]
	private RaceData _data; // 0x18
	[SerializeField]
	private RaceData[] _cachedRaceDatas; // 0x20

	// Properties
	public RaceData data { get; set; }
	public RaceData racedata { get; }

	// Methods

	// RVA: 0x17CDCA0 Offset: 0x17CDCA0 VA: 0x17CDCA0
	public RaceData get_data() { }

	// RVA: 0x17D34EC Offset: 0x17D34EC VA: 0x17D34EC
	public void set_data(RaceData value) { }

	// RVA: 0x17D34F4 Offset: 0x17D34F4 VA: 0x17D34F4
	public RaceData get_racedata() { }

	// RVA: 0x17D33B8 Offset: 0x17D33B8 VA: 0x17D33B8
	private RaceData Validate() { }

	// RVA: 0x17D3324 Offset: 0x17D3324 VA: 0x17D3324
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WardrobeRecipeListItem // TypeDefIndex: 1050
{

	// Fields
	public string _recipeName; // 0x10
	public UMATextRecipe _recipe; // 0x18
	public List<string> _compatibleRaces; // 0x20

	// Methods

	// RVA: 0x17D34FC Offset: 0x17D34FC VA: 0x17D34FC
	public void .ctor() { }

	// RVA: 0x17D3504 Offset: 0x17D3504 VA: 0x17D3504
	public void .ctor(string recipeName) { }

	// RVA: 0x17D3538 Offset: 0x17D3538 VA: 0x17D3538
	public void .ctor(UMATextRecipe recipe) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WardrobeRecipeList // TypeDefIndex: 1051
{

	// Fields
	[Tooltip("If this is checked and the Avatar is NOT creating itself from a previously saved recipe, recipes in here will be added to the Avatar when it loads")]
	public bool loadDefaultRecipes; // 0x10
	public List<DynamicCharacterAvatar.WardrobeRecipeListItem> recipes; // 0x18

	// Methods

	// RVA: 0x17D3604 Offset: 0x17D3604 VA: 0x17D3604
	public List<DynamicCharacterAvatar.WardrobeRecipeListItem> Validate(bool allowDownloadables = false, string raceName = "") { }

	// RVA: 0x17D3CD0 Offset: 0x17D3CD0 VA: 0x17D3CD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ColorValue : OverlayColorData // TypeDefIndex: 1052
{

	// Fields
	[SerializeField]
	[FormerlySerializedAs("Name")]
	private string _name; // 0x28
	[SerializeField]
	[FormerlySerializedAs("Color")]
	private Color _color; // 0x30
	[SerializeField]
	[FormerlySerializedAs("MetallicGloss")]
	private Color _metallicGloss; // 0x40
	public bool valuesConverted; // 0x50

	// Properties
	public string Name { get; set; }
	public Color Color { get; set; }
	public Color MetallicGloss { get; set; }

	// Methods

	// RVA: 0x17D3D64 Offset: 0x17D3D64 VA: 0x17D3D64
	public string get_Name() { }

	// RVA: 0x17D3E34 Offset: 0x17D3E34 VA: 0x17D3E34
	public void set_Name(string value) { }

	// RVA: 0x17D3E3C Offset: 0x17D3E3C VA: 0x17D3E3C
	public Color get_Color() { }

	// RVA: 0x17D3E6C Offset: 0x17D3E6C VA: 0x17D3E6C
	public void set_Color(Color value) { }

	// RVA: 0x17D3E74 Offset: 0x17D3E74 VA: 0x17D3E74
	public Color get_MetallicGloss() { }

	// RVA: 0x17D3EC4 Offset: 0x17D3EC4 VA: 0x17D3EC4
	public void set_MetallicGloss(Color value) { }

	// RVA: 0x17D3F44 Offset: 0x17D3F44 VA: 0x17D3F44
	public void .ctor() { }

	// RVA: 0x17D4054 Offset: 0x17D4054 VA: 0x17D4054
	public void .ctor(int channels) { }

	// RVA: 0x17D4068 Offset: 0x17D4068 VA: 0x17D4068
	public void .ctor(string nameVal, Color colorVal) { }

	// RVA: 0x17D41C8 Offset: 0x17D41C8 VA: 0x17D41C8
	public void .ctor(string nameVal, OverlayColorData color) { }

	// RVA: 0x17D4224 Offset: 0x17D4224 VA: 0x17D4224
	public void .ctor(DynamicCharacterAvatar.ColorValue col) { }

	// RVA: 0x17D4264 Offset: 0x17D4264 VA: 0x17D4264
	public void .ctor(OverlayColorData col) { }

	// RVA: 0x17D3D94 Offset: 0x17D3D94 VA: 0x17D3D94
	private void ConvertOldFieldsToNew() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[Serializable]
public class ColorValueList // TypeDefIndex: 1053
{

	// Fields
	[FormerlySerializedAs("Colors")]
	public List<DynamicCharacterAvatar.ColorValue> _colors; // 0x10

	// Properties
	public List<DynamicCharacterAvatar.ColorValue> Colors { get; set; }

	// Methods

	// RVA: 0x17D42A4 Offset: 0x17D42A4 VA: 0x17D42A4
	public List<DynamicCharacterAvatar.ColorValue> get_Colors() { }

	// RVA: 0x17D42AC Offset: 0x17D42AC VA: 0x17D42AC
	public void set_Colors(List<DynamicCharacterAvatar.ColorValue> value) { }

	// RVA: 0x17D332C Offset: 0x17D332C VA: 0x17D332C
	public void .ctor() { }

	// RVA: 0x17D42B4 Offset: 0x17D42B4 VA: 0x17D42B4
	public void .ctor(OverlayColorData[] colors) { }

	// RVA: 0x17D4390 Offset: 0x17D4390 VA: 0x17D4390
	public void .ctor(List<DynamicCharacterAvatar.ColorValue> colorValueList) { }

	// RVA: 0x17D443C Offset: 0x17D443C VA: 0x17D443C
	private DynamicCharacterAvatar.ColorValue GetColorValue(string name) { }

	// RVA: 0x17D45C4 Offset: 0x17D45C4 VA: 0x17D45C4
	public OverlayColorData[] ToOverlayColors() { }

	// RVA: 0x17D4618 Offset: 0x17D4618 VA: 0x17D4618
	public OverlayColorData ToOverlayColorData(DynamicCharacterAvatar.ColorValue cv) { }

	// RVA: 0x17D4620 Offset: 0x17D4620 VA: 0x17D4620
	public bool GetColor(string Name, out Color c) { }

	// RVA: 0x17CF96C Offset: 0x17CF96C VA: 0x17CF96C
	public bool GetColor(string Name, out OverlayColorData c) { }

	// RVA: 0x17D46A0 Offset: 0x17D46A0 VA: 0x17D46A0
	public void SetColor(string name, Color c) { }

	// RVA: 0x17CFBC4 Offset: 0x17CFBC4 VA: 0x17CFBC4
	public void SetColor(string name, OverlayColorData c) { }

	// RVA: 0x17D4820 Offset: 0x17D4820 VA: 0x17D4820
	public void RemoveColor(string name) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BuildCharacterWhenReady>d__69 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1054
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DynamicCharacterAvatar <>4__this; // 0x20
	public bool highPriority; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17D0CA4 Offset: 0x17D0CA4 VA: 0x17D0CA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D49BC Offset: 0x17D49BC VA: 0x17D49BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D49C0 Offset: 0x17D49C0 VA: 0x17D49C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D4A48 Offset: 0x17D4A48 VA: 0x17D4A48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D4A50 Offset: 0x17D4A50 VA: 0x17D4A50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D4A90 Offset: 0x17D4A90 VA: 0x17D4A90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BuildFromComponentSettingsCO>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1055
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DynamicCharacterAvatar <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17CDC74 Offset: 0x17CDC74 VA: 0x17CDC74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D4A98 Offset: 0x17D4A98 VA: 0x17D4A98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D4A9C Offset: 0x17D4A9C VA: 0x17D4A9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D4B80 Offset: 0x17D4B80 VA: 0x17D4B80 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D4B88 Offset: 0x17D4B88 VA: 0x17D4B88 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D4BC8 Offset: 0x17D4BC8 VA: 0x17D4BC8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ImportSettingsCO>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1056
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DynamicCharacterAvatar.LoadOptions customLoadOptions; // 0x20
	public DynamicCharacterAvatar <>4__this; // 0x28
	public bool forceDCSLoad; // 0x30
	public UMATextRecipe.DCSUniversalPackRecipe settingsToLoad; // 0x38
	private DynamicCharacterAvatar.LoadOptions <thisLoadOptions>5__2; // 0x40
	private bool <wasBuildCharacterEnabled>5__3; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17D0C78 Offset: 0x17D0C78 VA: 0x17D0C78
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17D4BD0 Offset: 0x17D4BD0 VA: 0x17D4BD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17D4BD4 Offset: 0x17D4BD4 VA: 0x17D4BD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17D4FC8 Offset: 0x17D4FC8 VA: 0x17D4FC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17D4FD0 Offset: 0x17D4FD0 VA: 0x17D4FD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17D5010 Offset: 0x17D5010 VA: 0x17D5010 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
