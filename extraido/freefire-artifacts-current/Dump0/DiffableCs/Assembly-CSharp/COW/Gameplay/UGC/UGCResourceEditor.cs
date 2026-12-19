// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceEditor // TypeDefIndex: 33426
{

	// Fields
	public static string S_PrefixAutoNPCPath; // 0x0
	private UGCResourcePackage m_package; // 0x10
	private UGCResourcePackage m_packageResName; // 0x18
	private static UGCResourceEditor ms_simulate; // 0x8
	private byte[] m_magicVersion; // 0x20

	// Properties
	private JMJLPHIHEOL NormalResPackageData { get; }
	private JMJLPHIHEOL ResNamePackageData { get; }

	// Methods

	// RVA: 0x5941B58 Offset: 0x5941B58 VA: 0x5941B58
	public void .ctor() { }

	// RVA: 0x5941BEC Offset: 0x5941BEC VA: 0x5941BEC
	private JMJLPHIHEOL get_NormalResPackageData() { }

	// RVA: 0x5941C58 Offset: 0x5941C58 VA: 0x5941C58
	private JMJLPHIHEOL get_ResNamePackageData() { }

	// RVA: 0x594078C Offset: 0x594078C VA: 0x594078C
	public static UGCResourceEditor TryGet() { }

	// RVA: 0x5941CC4 Offset: 0x5941CC4 VA: 0x5941CC4
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x59422C4 Offset: 0x59422C4 VA: 0x59422C4
	public bool UnloadProject() { }

	// RVA: 0x594233C Offset: 0x594233C VA: 0x594233C
	private void saveOnePackage(MemoryStream writer, UGCResourcePackage package) { }

	// RVA: 0x59424C8 Offset: 0x59424C8 VA: 0x59424C8
	private int loadOnePackage(byte[] projectBytes, int index, UGCResourcePackage package) { }

	// RVA: 0x5941EFC Offset: 0x5941EFC VA: 0x5941EFC
	private void loadFromProjectDataMultiPackage(byte[] projectDataBytes, int index) { }

	// RVA: 0x5942618 Offset: 0x5942618 VA: 0x5942618
	private byte[] saveMultiPackageToProjectData() { }

	// RVA: 0x59429E8 Offset: 0x59429E8 VA: 0x59429E8
	public bool Export(out byte[] projectDataBytes, ref EditorMiscData miscData) { }

	// RVA: 0x5942A90 Offset: 0x5942A90 VA: 0x5942A90
	public bool CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x5942AF8 Offset: 0x5942AF8 VA: 0x5942AF8
	private void collectResName(UGCResourcePackage package, KDFKENAAPJP resContentData) { }

	// RVA: 0x5942D94 Offset: 0x5942D94 VA: 0x5942D94
	public void CollectResourcePackage(KDFKENAAPJP resContentData) { }

	// RVA: 0x5943368 Offset: 0x5943368 VA: 0x5943368
	private void collectResAvatarCSSItems(DDBPKDMLJAE item, List<uint> cssItemIDs) { }

	// RVA: 0x5943584 Offset: 0x5943584 VA: 0x5943584
	private void collectTimeLineAssetsRefResIDs(DDBPKDMLJAE item, ref List<uint> cssItemIDs, ref List<string> resUIDs) { }

	// RVA: 0x5943810 Offset: 0x5943810 VA: 0x5943810
	private void collectTimelineTrackResRef(FKJIPCNKEHP trackData, ref List<uint> cssItemIDs, ref List<string> resUIDs) { }

	// RVA: 0x5943A28 Offset: 0x5943A28 VA: 0x5943A28
	private void collectResTimeLineAnimationClipCSSItems(FKJIPCNKEHP trackData, ref List<uint> cssItemIDs) { }

	// RVA: 0x5943BD4 Offset: 0x5943BD4 VA: 0x5943BD4
	private void collectResTimeLineAudioClipResUID(FKJIPCNKEHP trackData, ref List<string> resUIDs) { }

	// RVA: 0x59436D4 Offset: 0x59436D4 VA: 0x59436D4
	private void addCSSItemToList(List<uint> cssItemIDs, uint itemID) { }

	// RVA: 0x5941444 Offset: 0x5941444 VA: 0x5941444
	public DDBPKDMLJAE GetCustomResource(string resUUID) { }

	// RVA: 0x5943E00 Offset: 0x5943E00 VA: 0x5943E00
	private void validateResourcePackage() { }

	// RVA: 0x5941628 Offset: 0x5941628 VA: 0x5941628
	public void AddCustomResource(DDBPKDMLJAE resItem) { }

	// RVA: 0x5943FF0 Offset: 0x5943FF0 VA: 0x5943FF0
	public void UpdateCustomResource(DDBPKDMLJAE resItem) { }

	// RVA: 0x5944278 Offset: 0x5944278 VA: 0x5944278
	public void RemoveCustomResource(DDBPKDMLJAE resItem) { }

	// RVA: 0x59444CC Offset: 0x59444CC VA: 0x59444CC
	private void validateBuildinResPackage() { }

	// RVA: 0x594476C Offset: 0x594476C VA: 0x594476C
	public static void addCustomResource(DDBPKDMLJAE resItem, UGCResourcePackage package) { }

	// RVA: 0x5940974 Offset: 0x5940974 VA: 0x5940974
	public void AddBuildinRefResource(string resname, MFABJLNMPLP resType) { }

	[IteratorStateMachine]
	// RVA: 0x5944988 Offset: 0x5944988 VA: 0x5944988
	public IEnumerable<DDBPKDMLJAE> GetPackageItemEnumerator() { }

	// RVA: 0x5944A80 Offset: 0x5944A80 VA: 0x5944A80
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetPackageItemEnumerator>d__35 : IEnumerable<DDBPKDMLJAE>, IEnumerable, IEnumerator<DDBPKDMLJAE>, IEnumerator, IDisposable // TypeDefIndex: 33425
{

	// Fields
	private int <>1__state; // 0x10
	private DDBPKDMLJAE <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public UGCResourceEditor <>4__this; // 0x28
	private int <i>5__2; // 0x30

	// Properties
	private DDBPKDMLJAE System.Collections.Generic.IEnumerator<message.UGCResourcePackageItem>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5944A48 Offset: 0x5944A48 VA: 0x5944A48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5944AEC Offset: 0x5944AEC VA: 0x5944AEC Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5944AF0 Offset: 0x5944AF0 VA: 0x5944AF0 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5944C74 Offset: 0x5944C74 VA: 0x5944C74 Slot: 6
	private DDBPKDMLJAE System.Collections.Generic.IEnumerator<message.UGCResourcePackageItem>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5944C7C Offset: 0x5944C7C VA: 0x5944C7C Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5944CBC Offset: 0x5944CBC VA: 0x5944CBC Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5944CC4 Offset: 0x5944CC4 VA: 0x5944CC4 Slot: 4
	private IEnumerator<DDBPKDMLJAE> System.Collections.Generic.IEnumerable<message.UGCResourcePackageItem>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x5944D78 Offset: 0x5944D78 VA: 0x5944D78 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
