// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapLayerConfigDataManager : SingletonModule<MapLayerConfigDataManager> // TypeDefIndex: 11675
{

	// Fields
	public List<MapLayerConfigData> MapLayerConfigDatas; // 0x18

	// Methods

	// RVA: 0x4CBC668 Offset: 0x4CBC668 VA: 0x4CBC668 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CBC710 Offset: 0x4CBC710 VA: 0x4CBC710 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CBC768 Offset: 0x4CBC768 VA: 0x4CBC768
	private void LoadConfig() { }

	// RVA: 0x4CBD1C0 Offset: 0x4CBD1C0 VA: 0x4CBD1C0
	public string GetActivityLabel(uint mapId, uint modeId, uint layerId) { }

	// RVA: 0x4CBD3A4 Offset: 0x4CBD3A4 VA: 0x4CBD3A4
	public List<string> GetLayerRealNames(string layerName, uint modeID, uint mapID) { }

	// RVA: 0x4CBD670 Offset: 0x4CBD670 VA: 0x4CBD670
	public MapLayer GetLayerByMapIdAndLayerId(uint mapId, uint modeId, uint layerId) { }

	// RVA: 0x4CBD834 Offset: 0x4CBD834 VA: 0x4CBD834
	public uint GetLayerIDByLayerName(string layerName, uint modeID, uint mapID) { }

	// RVA: 0x4CBDA10 Offset: 0x4CBDA10 VA: 0x4CBDA10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 11671
{

	// Fields
	public uint mapId; // 0x10
	public uint modeId; // 0x14
	public uint layerId; // 0x18

	// Methods

	// RVA: 0x4DD7054 Offset: 0x4DD7054 VA: 0x4DD7054
	public void .ctor() { }

	// RVA: 0x4DD705C Offset: 0x4DD705C VA: 0x4DD705C
	internal bool <GetActivityLabel>b__0(MapLayerConfigData item) { }

	// RVA: 0x4DD70E8 Offset: 0x4DD70E8 VA: 0x4DD70E8
	internal bool <GetActivityLabel>b__1(MapLayer item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 11672
{

	// Fields
	public uint mapID; // 0x10
	public uint modeID; // 0x14
	public string layerName; // 0x18

	// Methods

	// RVA: 0x4DD7108 Offset: 0x4DD7108 VA: 0x4DD7108
	public void .ctor() { }

	// RVA: 0x4DD7110 Offset: 0x4DD7110 VA: 0x4DD7110
	internal bool <GetLayerRealNames>b__0(MapLayerConfigData item) { }

	// RVA: 0x4DD719C Offset: 0x4DD719C VA: 0x4DD719C
	internal bool <GetLayerRealNames>b__1(MapLayer item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 11673
{

	// Fields
	public uint mapId; // 0x10
	public uint modeId; // 0x14
	public uint layerId; // 0x18

	// Methods

	// RVA: 0x4DD71BC Offset: 0x4DD71BC VA: 0x4DD71BC
	public void .ctor() { }

	// RVA: 0x4DD71C4 Offset: 0x4DD71C4 VA: 0x4DD71C4
	internal bool <GetLayerByMapIdAndLayerId>b__0(MapLayerConfigData item) { }

	// RVA: 0x4DD7250 Offset: 0x4DD7250 VA: 0x4DD7250
	internal bool <GetLayerByMapIdAndLayerId>b__1(MapLayer item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 11674
{

	// Fields
	public uint mapID; // 0x10
	public uint modeID; // 0x14
	public string layerName; // 0x18

	// Methods

	// RVA: 0x4DD7270 Offset: 0x4DD7270 VA: 0x4DD7270
	public void .ctor() { }

	// RVA: 0x4DD7278 Offset: 0x4DD7278 VA: 0x4DD7278
	internal bool <GetLayerIDByLayerName>b__0(MapLayerConfigData item) { }

	// RVA: 0x4DD7304 Offset: 0x4DD7304 VA: 0x4DD7304
	internal bool <GetLayerIDByLayerName>b__1(MapLayer item) { }
}
