// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class UmaAvatarSimple : UMAAvatarBase, IUmaAvatar, IUmaAvatarWithSlots, IUmaAvatarBase // TypeDefIndex: 1192
{

	// Fields
	private UMAContextSimple m_ContextSimple; // 0xC0
	private UmaRecipeSimpleLibrary m_RecipeLibrary; // 0xC8
	private RaceData m_RaceData; // 0xD0
	private int[] m_Recipes; // 0xD8
	private int m_VisibleSlots; // 0xE0
	private int m_ChangedSlots; // 0xE4
	private bool lastBuildNotFinish; // 0xE8
	private bool m_HighPriorityBuildAfterSlotsLoaded; // 0xE9
	private ChangeRaceOptions defaultChangeRaceOptions; // 0xEC
	public string m_RaceName; // 0xF0
	private static int m_DebugIdGen; // 0x0
	public bool LogDebug; // 0xF8
	public int m_DebugId; // 0xFC
	public bool PreAsyncLoading; // 0x100
	public bool CountAbRefs; // 0x101
	public int m_CacheGeneration; // 0x104
	private bool m_CustomTextureDirty; // 0x108
	private bool IsVisible; // 0x109
	private static int[] s_SharedWardrobeSuppressBits; // 0x8
	private static int[] s_SharedWardrobeBeSuppressBits; // 0x10
	private static SlotData[] s_SharedOverlayData; // 0x18
	private static List<KeyValuePair<SlotData, AdditiveInfo>> s_SharedAdditiveSlots; // 0x20
	public bool AsyncLoadingBaseSlots; // 0x10A
	public bool BuildAfterWardrobeSlotsLoaded; // 0x10B
	public int NoAsyncLoadingWardrobeSlots; // 0x10C
	private int m_LoadingWardrobeSlots; // 0x110
	private int m_LoadedWardrobeSlots; // 0x114
	private LinkedList<uint>[] m_LoadingWardrobeTickes; // 0x118
	private LinkedList<uint> m_LoadingBaseTickes; // 0x120
	private Action<Object, uint, int> m_CallbackOnWardrobeSlotLoaded; // 0x128

	// Properties
	public int DisableAsyncLoadingWardrobeSlots { get; set; }

	// Methods

	// RVA: 0x1BD3B40 Offset: 0x1BD3B40 VA: 0x1BD3B40 Slot: 27
	public override void Initialize() { }

	// RVA: 0x1BD4240 Offset: 0x1BD4240 VA: 0x1BD4240 Slot: 42
	public void InitAsyncLoading(bool pre) { }

	// RVA: 0x1BD4470 Offset: 0x1BD4470 VA: 0x1BD4470 Slot: 30
	public override void EnableDebugLog(bool enable) { }

	// RVA: 0x1BD4684 Offset: 0x1BD4684 VA: 0x1BD4684 Slot: 28
	public override UMAContextIndividual UseIndividualContextCache(SlotOverlayAssetCache cache) { }

	// RVA: 0x1BD47B4 Offset: 0x1BD47B4 VA: 0x1BD47B4
	private void OnDestroy() { }

	// RVA: 0x1BD4ADC Offset: 0x1BD4ADC VA: 0x1BD4ADC
	private UmaRecipeSimple GetRecipe(int recipe) { }

	// RVA: 0x1BD43A0 Offset: 0x1BD43A0 VA: 0x1BD43A0
	private void Log(string s) { }

	// RVA: 0x1BD3FDC Offset: 0x1BD3FDC VA: 0x1BD3FDC
	private void LogError(string s) { }

	// RVA: 0x1BD40AC Offset: 0x1BD40AC VA: 0x1BD40AC
	private void InitSlots() { }

	// RVA: 0x1BD4CF4 Offset: 0x1BD4CF4 VA: 0x1BD4CF4 Slot: 48
	public void SetSlot(int recipe) { }

	// RVA: 0x1BD4E6C Offset: 0x1BD4E6C VA: 0x1BD4E6C Slot: 49
	public void SetSlot(int recipe, uint id) { }

	// RVA: 0x1BD4D1C Offset: 0x1BD4D1C VA: 0x1BD4D1C
	private void SetSlot(UmaRecipeSimple r) { }

	// RVA: 0x1BD50B0 Offset: 0x1BD50B0 VA: 0x1BD50B0
	private void SetSlot(int slot, int r) { }

	// RVA: 0x1BD5208 Offset: 0x1BD5208 VA: 0x1BD5208 Slot: 50
	public void ClearSlot(string ws) { }

	// RVA: 0x1BD523C Offset: 0x1BD523C VA: 0x1BD523C Slot: 51
	public void ClearSlots() { }

	// RVA: 0x1BD5330 Offset: 0x1BD5330 VA: 0x1BD5330 Slot: 52
	public bool IsSlotVisible(string slot) { }

	// RVA: 0x1BD5364 Offset: 0x1BD5364 VA: 0x1BD5364 Slot: 53
	public bool HasSlot(string slot) { }

	// RVA: 0x1BD53B8 Offset: 0x1BD53B8 VA: 0x1BD53B8 Slot: 47
	public bool IsSlotSuppressedByVisibleSlots(EWardrobeSlot slot) { }

	// RVA: 0x1BD555C Offset: 0x1BD555C VA: 0x1BD555C Slot: 43
	public bool IsAsyncLoading() { }

	// RVA: 0x1BD54C0 Offset: 0x1BD54C0 VA: 0x1BD54C0
	private UmaRecipeSimple GetRecipeForIdx(int idx) { }

	// RVA: 0x1BD557C Offset: 0x1BD557C VA: 0x1BD557C Slot: 54
	public List<uint> GetIds() { }

	// RVA: 0x1BD5A78 Offset: 0x1BD5A78 VA: 0x1BD5A78 Slot: 46
	public void SetCustomTextureDirty(bool dirty) { }

	// RVA: 0x1BD4158 Offset: 0x1BD4158 VA: 0x1BD4158
	public void InitRace(string racename) { }

	// RVA: 0x1BD5A80 Offset: 0x1BD5A80 VA: 0x1BD5A80 Slot: 34
	public void ChangeRace(string racename, ChangeRaceOptions opt = 0) { }

	// RVA: 0x1BD5C34 Offset: 0x1BD5C34 VA: 0x1BD5C34
	public void ChangeRace(RaceData race, ChangeRaceOptions opt = 0) { }

	// RVA: 0x1BD411C Offset: 0x1BD411C VA: 0x1BD411C
	private void InitColor() { }

	// RVA: 0x1BD5E30 Offset: 0x1BD5E30 VA: 0x1BD5E30
	private void LoadRaceBodyColor(RaceData race) { }

	// RVA: 0x1BD5E78 Offset: 0x1BD5E78 VA: 0x1BD5E78 Slot: 35
	public void SetColor(string name, OverlayColorData colorData, bool updateTexture = true) { }

	// RVA: 0x1BD5F60 Offset: 0x1BD5F60 VA: 0x1BD5F60
	public void SetColor(string name, Color color, bool updateTexture = true) { }

	// RVA: 0x1BD6014 Offset: 0x1BD6014 VA: 0x1BD6014
	private OverlayColorData GetColor(string name) { }

	// RVA: 0x1BD60F0 Offset: 0x1BD60F0 VA: 0x1BD60F0 Slot: 37
	public void ForceUpdateColor() { }

	// RVA: 0x1BD60DC Offset: 0x1BD60DC VA: 0x1BD60DC
	private void UpdateColors() { }

	// RVA: 0x1BD6104 Offset: 0x1BD6104 VA: 0x1BD6104 Slot: 31
	public override void SetVisible(bool visible) { }

	// RVA: 0x1BD626C Offset: 0x1BD626C VA: 0x1BD626C Slot: 38
	public void BuildCharacterImmediatly() { }

	// RVA: 0x1BD5E34 Offset: 0x1BD5E34 VA: 0x1BD5E34 Slot: 39
	public void BuildCharacter() { }

	// RVA: 0x1BD6CC8 Offset: 0x1BD6CC8 VA: 0x1BD6CC8 Slot: 40
	public void BuildCharacter(bool highPriority) { }

	// RVA: 0x1BD6554 Offset: 0x1BD6554 VA: 0x1BD6554
	private void DoBuild(bool onWardrobesLoaded, bool onBaseLoaded, bool immediatly, bool highPriority = false) { }

	// RVA: 0x1BD6374 Offset: 0x1BD6374 VA: 0x1BD6374
	private bool InitForBuildInNeed() { }

	// RVA: 0x1BD6D10 Offset: 0x1BD6D10 VA: 0x1BD6D10
	private bool IsRaceChanged() { }

	// RVA: 0x1BD6E30 Offset: 0x1BD6E30 VA: 0x1BD6E30
	private int CalcWardrobeSlots() { }

	// RVA: 0x1BD7764 Offset: 0x1BD7764 VA: 0x1BD7764
	private int CalcBaseSlots(int wardrobeSlots) { }

	// RVA: 0x1BD7BA8 Offset: 0x1BD7BA8 VA: 0x1BD7BA8
	private void LoadCharacter(int wardrobeSlots, int baseSlots, bool raceChanged, bool highPriority = false) { }

	// RVA: 0x1BD7F20 Offset: 0x1BD7F20 VA: 0x1BD7F20
	private void AddBaseSlots(List<SlotData> dst, RaceData racedata, UMAData.UMARecipe umaRecipe, UMATextRecipe baseRecipe, int baseSlots) { }

	// RVA: 0x1BD87DC Offset: 0x1BD87DC VA: 0x1BD87DC
	private void AddWardrobeRecipes(RaceData racedata, UMAData.UMARecipe umaRecipe, List<SlotData> dst, int wardrobeSlots, UMATextRecipe baseRecipe, int baseSlots) { }

	// RVA: 0x1BD93FC Offset: 0x1BD93FC VA: 0x1BD93FC
	private void UpdateRaceOnLoad(bool raceChanged, bool highPriority = false) { }

	// RVA: 0x1BD85F8 Offset: 0x1BD85F8 VA: 0x1BD85F8
	private void FixAdditiveSlotInBaseSlots(List<SlotData> slots) { }

	// RVA: 0x1BD9AF0 Offset: 0x1BD9AF0 VA: 0x1BD9AF0
	private void AddAdditiveSlots(List<SlotData> dst, int wardrobeSlots, int baseSlotsEnd, List<KeyValuePair<SlotData, AdditiveInfo>> additiveSlots) { }

	// RVA: 0x1BD9E44 Offset: 0x1BD9E44 VA: 0x1BD9E44
	private void AddAdditiveToBaseSlot(List<SlotData> dst, int baseSlotsEnd, OverlayData srcOverlay, AdditiveInfo additiveInfo) { }

	// RVA: 0x1BDA01C Offset: 0x1BDA01C VA: 0x1BDA01C
	public int get_DisableAsyncLoadingWardrobeSlots() { }

	// RVA: 0x1BDA024 Offset: 0x1BDA024 VA: 0x1BDA024
	public void set_DisableAsyncLoadingWardrobeSlots(int value) { }

	// RVA: 0x1BD556C Offset: 0x1BD556C VA: 0x1BD556C
	private bool HasWardrobeSlotsLoading() { }

	// RVA: 0x1BD7340 Offset: 0x1BD7340 VA: 0x1BD7340
	private void UpdateWardrobeSlotsLoading(ref int wardrobeSlots, bool needload) { }

	// RVA: 0x1BDA02C Offset: 0x1BDA02C VA: 0x1BDA02C
	private void CancelWardrobeSlotLoading(int slot) { }

	// RVA: 0x1BDA04C Offset: 0x1BDA04C VA: 0x1BDA04C
	private void StartWardrobeSlotLoading(int slot) { }

	// RVA: 0x1BDA63C Offset: 0x1BDA63C VA: 0x1BDA63C
	private LinkedList<uint> EnsureWardrobeTicketsList(int slot) { }

	// RVA: 0x1BDA76C Offset: 0x1BDA76C VA: 0x1BDA76C
	private void OnWardrobeSlotLoaded(Object asset, uint ticket, int slot) { }

	// RVA: 0x1BDB3E4 Offset: 0x1BDB3E4 VA: 0x1BDB3E4
	private void MarkSlotLoadFailed(int slot) { }

	// RVA: 0x1BDB418 Offset: 0x1BDB418 VA: 0x1BDB418
	private void OnAllWardrobeSlotsLoaded() { }

	// RVA: 0x1BD7B48 Offset: 0x1BD7B48 VA: 0x1BD7B48
	private bool HasBaseSlotsLoading() { }

	// RVA: 0x1BD78F4 Offset: 0x1BD78F4 VA: 0x1BD78F4
	private void UpdateBaseSlotsLoading(int baseSlots, bool raceChanged) { }

	// RVA: 0x1BDB4EC Offset: 0x1BDB4EC VA: 0x1BDB4EC
	private void StartBaseSlotLoading(string name, bool isSlot) { }

	// RVA: 0x1BDB6F0 Offset: 0x1BDB6F0 VA: 0x1BDB6F0
	private void OnBaseSlotLoaded(Object asset, uint ticket) { }

	// RVA: 0x1BDB9D8 Offset: 0x1BDB9D8 VA: 0x1BDB9D8
	private void OnAllBaseSlotsLoaded() { }

	// RVA: 0x1BD49C0 Offset: 0x1BD49C0 VA: 0x1BD49C0
	private void CancelAllSlotsLoading() { }

	// RVA: 0x1BDB42C Offset: 0x1BDB42C VA: 0x1BDB42C
	private void CancelBaseSlotsLoading() { }

	// RVA: 0x1BDB9EC Offset: 0x1BDB9EC VA: 0x1BDB9EC
	private void CancelWardrobeSlotsLoading() { }

	// RVA: 0x1BDBA60 Offset: 0x1BDBA60 VA: 0x1BDBA60
	private void CancelSlotsLoading(ref int slots, ICollection<uint>[] slotTickets) { }

	// RVA: 0x1BDA56C Offset: 0x1BDA56C VA: 0x1BDA56C
	private void CancelSlotLoading(ICollection<uint>[] slotTickets, int slot) { }

	// RVA: 0x1BDBAD8 Offset: 0x1BDBAD8 VA: 0x1BDBAD8
	public void .ctor() { }

	// RVA: 0x1BDBAFC Offset: 0x1BDBAFC VA: 0x1BDBAFC
	private static void .cctor() { }
}
