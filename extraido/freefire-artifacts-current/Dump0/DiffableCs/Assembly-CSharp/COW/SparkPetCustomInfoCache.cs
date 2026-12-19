// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetCustomInfoCache // TypeDefIndex: 27175
{

	// Fields
	private uint temper; // 0x10
	private uint appearance_stage; // 0x14
	private uint colorID; // 0x18
	private List<SparkStageAppearance> stage_appearance_items; // 0x20
	private bool show_spark_in_lobby; // 0x28
	private bool show_collab_spark; // 0x29
	private EFriend.SparkCollabDisplayMode collab_display_mode; // 0x2C
	private bool isFirstChooseTemper; // 0x30
	private bool isSystemChooseTemper; // 0x31
	private bool isDirty; // 0x32

	// Properties
	public uint Temper { get; }
	public uint AppearanceStage { get; }
	public uint[] AppearanceItemIds { get; }
	public bool ShowSparkInLobby { get; }
	public bool ShowCollabSpark { get; }
	public EFriend.SparkCollabDisplayMode CollabDisplayMode { get; }
	public bool IsFirstChooseTemper { get; }
	public bool IsSystemChooseTemper { get; }
	public bool IsDirty { get; }

	// Methods

	// RVA: 0x4D17170 Offset: 0x4D17170 VA: 0x4D17170
	public uint get_Temper() { }

	// RVA: 0x4D171D0 Offset: 0x4D171D0 VA: 0x4D171D0
	public uint get_AppearanceStage() { }

	// RVA: 0x4D17228 Offset: 0x4D17228 VA: 0x4D17228
	public uint[] get_AppearanceItemIds() { }

	// RVA: 0x4D173F8 Offset: 0x4D173F8 VA: 0x4D173F8
	public bool get_ShowSparkInLobby() { }

	// RVA: 0x4D17458 Offset: 0x4D17458 VA: 0x4D17458
	public bool get_ShowCollabSpark() { }

	// RVA: 0x4D174B0 Offset: 0x4D174B0 VA: 0x4D174B0
	public EFriend.SparkCollabDisplayMode get_CollabDisplayMode() { }

	// RVA: 0x4D17510 Offset: 0x4D17510 VA: 0x4D17510
	public bool get_IsFirstChooseTemper() { }

	// RVA: 0x4D17570 Offset: 0x4D17570 VA: 0x4D17570
	public bool get_IsSystemChooseTemper() { }

	// RVA: 0x4D175D0 Offset: 0x4D175D0 VA: 0x4D175D0
	public bool get_IsDirty() { }

	// RVA: 0x4D17630 Offset: 0x4D17630 VA: 0x4D17630
	public void Reset() { }

	// RVA: 0x4D177C4 Offset: 0x4D177C4 VA: 0x4D177C4
	public void CopyFrom(CSGetSparkInfoRes sparkInfo) { }

	// RVA: 0x4D17914 Offset: 0x4D17914 VA: 0x4D17914
	private List<SparkStageAppearance> DeepCopyStageAppearanceItems(List<SparkStageAppearance> source) { }

	// RVA: 0x4D17C48 Offset: 0x4D17C48 VA: 0x4D17C48
	public CSSetSparkCustomInfoReq ToRequest() { }

	// RVA: 0x4D17D14 Offset: 0x4D17D14 VA: 0x4D17D14
	public void SetAppearanceStage(uint value) { }

	// RVA: 0x4D17D80 Offset: 0x4D17D80 VA: 0x4D17D80
	public void SetTemper(uint value) { }

	// RVA: 0x4D17DF4 Offset: 0x4D17DF4 VA: 0x4D17DF4
	public uint GetTemper() { }

	// RVA: 0x4D17E54 Offset: 0x4D17E54 VA: 0x4D17E54
	public void SetColorID(uint value) { }

	// RVA: 0x4D17F58 Offset: 0x4D17F58 VA: 0x4D17F58
	public uint GetColorID() { }

	// RVA: 0x4D17FB8 Offset: 0x4D17FB8 VA: 0x4D17FB8
	public void SetAppearanceItems(uint[] value) { }

	// RVA: 0x4D18198 Offset: 0x4D18198 VA: 0x4D18198
	public void SetShowSparkInLobby(bool value) { }

	// RVA: 0x4D1820C Offset: 0x4D1820C VA: 0x4D1820C
	public void SetShowCollabSpark(bool value) { }

	// RVA: 0x4D18278 Offset: 0x4D18278 VA: 0x4D18278
	public void SetCollabDisplayMode(EFriend.SparkCollabDisplayMode value) { }

	// RVA: 0x4D182EC Offset: 0x4D182EC VA: 0x4D182EC
	public void SetIsFirstChooseTemper(bool value) { }

	// RVA: 0x4D18360 Offset: 0x4D18360 VA: 0x4D18360
	public void SetIsSystemChooseTemper(bool value) { }

	// RVA: 0x4D183D4 Offset: 0x4D183D4 VA: 0x4D183D4
	public bool CheckIsDirty(CSGetSparkInfoRes sparkInfo) { }

	// RVA: 0x4D18554 Offset: 0x4D18554 VA: 0x4D18554
	private bool AppearanceItemsEqual(List<SparkStageAppearance> appearanceItems1, List<SparkStageAppearance> appearanceItems2) { }

	// RVA: 0x4D18768 Offset: 0x4D18768 VA: 0x4D18768
	private bool ArrayEqual(uint[] arr1, uint[] arr2) { }

	// RVA: 0x4D18854 Offset: 0x4D18854 VA: 0x4D18854
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4D188E0 Offset: 0x4D188E0 VA: 0x4D188E0
	private bool <get_AppearanceItemIds>b__15_0(SparkStageAppearance x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27174
{

	// Fields
	public static readonly SparkPetCustomInfoCache.<>c <>9; // 0x0
	public static Func<SparkStageAppearance, IEnumerable<uint>> <>9__15_1; // 0x8

	// Methods

	// RVA: 0x4D18918 Offset: 0x4D18918 VA: 0x4D18918
	private static void .cctor() { }

	// RVA: 0x4D1897C Offset: 0x4D1897C VA: 0x4D1897C
	public void .ctor() { }

	// RVA: 0x4D18984 Offset: 0x4D18984 VA: 0x4D18984
	internal IEnumerable<uint> <get_AppearanceItemIds>b__15_1(SparkStageAppearance x) { }
}
