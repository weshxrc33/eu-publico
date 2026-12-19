// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[IsReadOnly]
[Serializable]
public struct KeyValuePair<TKey, TValue> // TypeDefIndex: 41373
{

	// Fields
	private readonly TKey key; // 0x0
	private readonly TValue value; // 0x0

	// Properties
	public TKey Key { get; }
	public TValue Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F9C6C Offset: 0x81F9C6C VA: 0x81F9C6C
	|-KeyValuePair<KeyValuePair<object, object>, int>..ctor
	|
	|-RVA: 0x81F9E74 Offset: 0x81F9E74 VA: 0x81F9E74
	|-KeyValuePair<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x81FA018 Offset: 0x81FA018 VA: 0x81FA018
	|-KeyValuePair<KeyValuePair<uint, int>, bool>..ctor
	|
	|-RVA: 0x81FA1D4 Offset: 0x81FA1D4 VA: 0x81FA1D4
	|-KeyValuePair<KeyValuePair<uint, int>, Int32Enum>..ctor
	|
	|-RVA: 0x81FA390 Offset: 0x81FA390 VA: 0x81FA390
	|-KeyValuePair<KeyValuePair<uint, int>, object>..ctor
	|
	|-RVA: 0x81FA4E0 Offset: 0x81FA4E0 VA: 0x81FA4E0
	|-KeyValuePair<KeyValuePair<uint, uint>, object>..ctor
	|
	|-RVA: 0x81FA630 Offset: 0x81FA630 VA: 0x81FA630
	|-KeyValuePair<Pair<uint, Int32Enum>, object>..ctor
	|
	|-RVA: 0x81FA780 Offset: 0x81FA780 VA: 0x81FA780
	|-KeyValuePair<Pair<uint, object>, object>..ctor
	|
	|-RVA: 0x81FA928 Offset: 0x81FA928 VA: 0x81FA928
	|-KeyValuePair<Pair<uint, uint>, object>..ctor
	|
	|-RVA: 0x81FAA78 Offset: 0x81FAA78 VA: 0x81FAA78
	|-KeyValuePair<ValueTuple<object, object>, object>..ctor
	|
	|-RVA: 0x81FAC1C Offset: 0x81FAC1C VA: 0x81FAC1C
	|-KeyValuePair<bool, object>..ctor
	|
	|-RVA: 0x81FAD6C Offset: 0x81FAD6C VA: 0x81FAD6C
	|-KeyValuePair<Bounds, object>..ctor
	|
	|-RVA: 0x81FAEBC Offset: 0x81FAEBC VA: 0x81FAEBC
	|-KeyValuePair<byte, bool>..ctor
	|
	|-RVA: 0x81FB078 Offset: 0x81FB078 VA: 0x81FB078
	|-KeyValuePair<byte, byte>..ctor
	|
	|-RVA: 0x81FB234 Offset: 0x81FB234 VA: 0x81FB234
	|-KeyValuePair<byte, HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x81FB3F8 Offset: 0x81FB3F8 VA: 0x81FB3F8
	|-KeyValuePair<byte, int>..ctor
	|
	|-RVA: 0x81FB5B4 Offset: 0x81FB5B4 VA: 0x81FB5B4
	|-KeyValuePair<byte, object>..ctor
	|
	|-RVA: 0x81FB704 Offset: 0x81FB704 VA: 0x81FB704
	|-KeyValuePair<byte, uint>..ctor
	|
	|-RVA: 0x81FB8C0 Offset: 0x81FB8C0 VA: 0x81FB8C0
	|-KeyValuePair<byte, Vector2>..ctor
	|
	|-RVA: 0x81FBA74 Offset: 0x81FBA74 VA: 0x81FBA74
	|-KeyValuePair<char, Int32Enum>..ctor
	|
	|-RVA: 0x81FBC30 Offset: 0x81FBC30 VA: 0x81FBC30
	|-KeyValuePair<HMGPJFPFGNN, bool>..ctor
	|
	|-RVA: 0x81FBDEC Offset: 0x81FBDEC VA: 0x81FBDEC
	|-KeyValuePair<HMGPJFPFGNN, byte>..ctor
	|
	|-RVA: 0x81FBFA8 Offset: 0x81FBFA8 VA: 0x81FBFA8
	|-KeyValuePair<HMGPJFPFGNN, int>..ctor
	|
	|-RVA: 0x81FC164 Offset: 0x81FC164 VA: 0x81FC164
	|-KeyValuePair<HMGPJFPFGNN, object>..ctor
	|
	|-RVA: 0x81FC2B4 Offset: 0x81FC2B4 VA: 0x81FC2B4
	|-KeyValuePair<HMGPJFPFGNN, float>..ctor
	|
	|-RVA: 0x81FC470 Offset: 0x81FC470 VA: 0x81FC470
	|-KeyValuePair<HMGPJFPFGNN, uint>..ctor
	|
	|-RVA: 0x81FC62C Offset: 0x81FC62C VA: 0x81FC62C
	|-KeyValuePair<HMGPJFPFGNN, ulong>..ctor
	|
	|-RVA: 0x81FC7E0 Offset: 0x81FC7E0 VA: 0x81FC7E0
	|-KeyValuePair<HMGPJFPFGNN, Vector2>..ctor
	|
	|-RVA: 0x81FC994 Offset: 0x81FC994 VA: 0x81FC994
	|-KeyValuePair<HMGPJFPFGNN, Vector3>..ctor
	|
	|-RVA: 0x81FCB30 Offset: 0x81FCB30 VA: 0x81FCB30
	|-KeyValuePair<HMGPJFPFGNN, HGLGCJPLLHH.MJDOPGJPFFE>..ctor
	|
	|-RVA: 0x81FCCE4 Offset: 0x81FCCE4 VA: 0x81FCCE4
	|-KeyValuePair<short, object>..ctor
	|
	|-RVA: 0x81FCE34 Offset: 0x81FCE34 VA: 0x81FCE34
	|-KeyValuePair<int, KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x81FCFF0 Offset: 0x81FCFF0 VA: 0x81FCFF0
	|-KeyValuePair<int, Nullable<bool>>..ctor
	|
	|-RVA: 0x81FD1AC Offset: 0x81FD1AC VA: 0x81FD1AC
	|-KeyValuePair<int, Nullable<Vector3>>..ctor
	|
	|-RVA: 0x81FD378 Offset: 0x81FD378 VA: 0x81FD378
	|-KeyValuePair<int, bool>..ctor
	|
	|-RVA: 0x81FD534 Offset: 0x81FD534 VA: 0x81FD534
	|-KeyValuePair<int, Bounds>..ctor
	|
	|-RVA: 0x81FD6F8 Offset: 0x81FD6F8 VA: 0x81FD6F8
	|-KeyValuePair<int, Color>..ctor
	|
	|-RVA: 0x81FD8BC Offset: 0x81FD8BC VA: 0x81FD8BC
	|-KeyValuePair<int, Color32>..ctor
	|
	|-RVA: 0x81FDA70 Offset: 0x81FDA70 VA: 0x81FDA70
	|-KeyValuePair<int, HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x81FDC34 Offset: 0x81FDC34 VA: 0x81FDC34
	|-KeyValuePair<int, short>..ctor
	|
	|-RVA: 0x81FDDF0 Offset: 0x81FDDF0 VA: 0x81FDDF0
	|-KeyValuePair<int, int>..ctor
	|
	|-RVA: 0x81FDFA4 Offset: 0x81FDFA4 VA: 0x81FDFA4
	|-KeyValuePair<int, long>..ctor
	|
	|-RVA: 0x81FE160 Offset: 0x81FE160 VA: 0x81FE160
	|-KeyValuePair<int, Matrix4x4>..ctor
	|
	|-RVA: 0x81FE34C Offset: 0x81FE34C VA: 0x81FE34C
	|-KeyValuePair<int, object>..ctor
	|
	|-RVA: 0x81FE49C Offset: 0x81FE49C VA: 0x81FE49C
	|-KeyValuePair<int, Quaternion>..ctor
	|
	|-RVA: 0x81FE660 Offset: 0x81FE660 VA: 0x81FE660
	|-KeyValuePair<int, RenderInstancedDataLayout>..ctor
	|
	|-RVA: 0x81FE82C Offset: 0x81FE82C VA: 0x81FE82C
	|-KeyValuePair<int, ResourceID>..ctor
	|
	|-RVA: 0x81FE9E0 Offset: 0x81FE9E0 VA: 0x81FE9E0
	|-KeyValuePair<int, float>..ctor
	|
	|-RVA: 0x81FEB9C Offset: 0x81FEB9C VA: 0x81FEB9C
	|-KeyValuePair<int, ushort>..ctor
	|
	|-RVA: 0x81FED58 Offset: 0x81FED58 VA: 0x81FED58
	|-KeyValuePair<int, uint>..ctor
	|
	|-RVA: 0x81FEF0C Offset: 0x81FEF0C VA: 0x81FEF0C
	|-KeyValuePair<int, ulong>..ctor
	|
	|-RVA: 0x81FF0C8 Offset: 0x81FF0C8 VA: 0x81FF0C8
	|-KeyValuePair<int, Vector2>..ctor
	|
	|-RVA: 0x81FF27C Offset: 0x81FF27C VA: 0x81FF27C
	|-KeyValuePair<int, Vector3>..ctor
	|
	|-RVA: 0x81FF418 Offset: 0x81FF418 VA: 0x81FF418
	|-KeyValuePair<int, Vector4>..ctor
	|
	|-RVA: 0x81FF5DC Offset: 0x81FF5DC VA: 0x81FF5DC
	|-KeyValuePair<Int32Enum, int>..ctor
	|
	|-RVA: 0x81FF790 Offset: 0x81FF790 VA: 0x81FF790
	|-KeyValuePair<Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x81FF944 Offset: 0x81FF944 VA: 0x81FF944
	|-KeyValuePair<Int32Enum, object>..ctor
	|
	|-RVA: 0x81FFA94 Offset: 0x81FFA94 VA: 0x81FFA94
	|-KeyValuePair<Int32Enum, uint>..ctor
	|
	|-RVA: 0x81FFC48 Offset: 0x81FFC48 VA: 0x81FFC48
	|-KeyValuePair<long, GCHandle>..ctor
	|
	|-RVA: 0x81FFDFC Offset: 0x81FFDFC VA: 0x81FFDFC
	|-KeyValuePair<long, int>..ctor
	|
	|-RVA: 0x81FFFB8 Offset: 0x81FFFB8 VA: 0x81FFFB8
	|-KeyValuePair<long, long>..ctor
	|
	|-RVA: 0x820016C Offset: 0x820016C VA: 0x820016C
	|-KeyValuePair<long, object>..ctor
	|
	|-RVA: 0x82002BC Offset: 0x82002BC VA: 0x82002BC
	|-KeyValuePair<long, uint>..ctor
	|
	|-RVA: 0x8200478 Offset: 0x8200478 VA: 0x8200478
	|-KeyValuePair<IntPtr, int>..ctor
	|
	|-RVA: 0x8200634 Offset: 0x8200634 VA: 0x8200634
	|-KeyValuePair<IntPtr, object>..ctor
	|
	|-RVA: 0x8200784 Offset: 0x8200784 VA: 0x8200784
	|-KeyValuePair<object, KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x820095C Offset: 0x820095C VA: 0x820095C
	|-KeyValuePair<object, ArrayMetadata>..ctor
	|
	|-RVA: 0x8200B2C Offset: 0x8200B2C VA: 0x8200B2C
	|-KeyValuePair<object, ArrayMetadata>..ctor
	|
	|-RVA: 0x8200CFC Offset: 0x8200CFC VA: 0x8200CFC
	|-KeyValuePair<object, bool>..ctor
	|
	|-RVA: 0x8200EA8 Offset: 0x8200EA8 VA: 0x8200EA8
	|-KeyValuePair<object, Bounds>..ctor
	|
	|-RVA: 0x8201078 Offset: 0x8201078 VA: 0x8201078
	|-KeyValuePair<object, Color>..ctor
	|
	|-RVA: 0x8201264 Offset: 0x8201264 VA: 0x8201264
	|-KeyValuePair<object, Color32>..ctor
	|
	|-RVA: 0x8201410 Offset: 0x8201410 VA: 0x8201410
	|-KeyValuePair<object, double>..ctor
	|
	|-RVA: 0x82015CC Offset: 0x82015CC VA: 0x82015CC
	|-KeyValuePair<object, short>..ctor
	|
	|-RVA: 0x8201778 Offset: 0x8201778 VA: 0x8201778
	|-KeyValuePair<object, int>..ctor
	|
	|-RVA: 0x8201924 Offset: 0x8201924 VA: 0x8201924
	|-KeyValuePair<object, Int32Enum>..ctor
	|
	|-RVA: 0x8201AD0 Offset: 0x8201AD0 VA: 0x8201AD0
	|-KeyValuePair<object, long>..ctor
	|
	|-RVA: 0x8201C7C Offset: 0x8201C7C VA: 0x8201C7C
	|-KeyValuePair<object, IntPtr>..ctor
	|
	|-RVA: 0x8201E28 Offset: 0x8201E28 VA: 0x8201E28
	|-KeyValuePair<object, object>..ctor
	|
	|-RVA: 0x8201F70 Offset: 0x8201F70 VA: 0x8201F70
	|-KeyValuePair<object, ObjectMetadata>..ctor
	|
	|-RVA: 0x8202150 Offset: 0x8202150 VA: 0x8202150
	|-KeyValuePair<object, ObjectMetadata>..ctor
	|
	|-RVA: 0x8202330 Offset: 0x8202330 VA: 0x8202330
	|-KeyValuePair<object, Playable>..ctor
	|
	|-RVA: 0x82024F4 Offset: 0x82024F4 VA: 0x82024F4
	|-KeyValuePair<object, PropertyMetadata>..ctor
	|
	|-RVA: 0x82026D4 Offset: 0x82026D4 VA: 0x82026D4
	|-KeyValuePair<object, PropertyMetadata>..ctor
	|
	|-RVA: 0x82028B4 Offset: 0x82028B4 VA: 0x82028B4
	|-KeyValuePair<object, Rect>..ctor
	|
	|-RVA: 0x8202AA0 Offset: 0x8202AA0 VA: 0x8202AA0
	|-KeyValuePair<object, ResourceID>..ctor
	|
	|-RVA: 0x8202C4C Offset: 0x8202C4C VA: 0x8202C4C
	|-KeyValuePair<object, ResourceLocator>..ctor
	|
	|-RVA: 0x8202E1C Offset: 0x8202E1C VA: 0x8202E1C
	|-KeyValuePair<object, float>..ctor
	|
	|-RVA: 0x8202FD8 Offset: 0x8202FD8 VA: 0x8202FD8
	|-KeyValuePair<object, uint>..ctor
	|
	|-RVA: 0x8203184 Offset: 0x8203184 VA: 0x8203184
	|-KeyValuePair<object, UInt32Enum>..ctor
	|
	|-RVA: 0x8203330 Offset: 0x8203330 VA: 0x8203330
	|-KeyValuePair<object, ulong>..ctor
	|
	|-RVA: 0x82034DC Offset: 0x82034DC VA: 0x82034DC
	|-KeyValuePair<object, Vector3>..ctor
	|
	|-RVA: 0x82036A8 Offset: 0x82036A8 VA: 0x82036A8
	|-KeyValuePair<object, Vector4>..ctor
	|
	|-RVA: 0x8203894 Offset: 0x8203894 VA: 0x8203894
	|-KeyValuePair<object, GrassSystem.GrassInstSimInfo>..ctor
	|
	|-RVA: 0x8203A6C Offset: 0x8203A6C VA: 0x8203A6C
	|-KeyValuePair<object, ParticleSystem.MinMaxCurve>..ctor
	|
	|-RVA: 0x8203C54 Offset: 0x8203C54 VA: 0x8203C54
	|-KeyValuePair<object, UGCAvatarMaterialOverride.DefaultMaterialSnapshot>..ctor
	|
	|-RVA: 0x8203E24 Offset: 0x8203E24 VA: 0x8203E24
	|-KeyValuePair<PlayableGraph, int>..ctor
	|
	|-RVA: 0x8203FE0 Offset: 0x8203FE0 VA: 0x8203FE0
	|-KeyValuePair<ResourceID, bool>..ctor
	|
	|-RVA: 0x820419C Offset: 0x820419C VA: 0x820419C
	|-KeyValuePair<ResourceID, int>..ctor
	|
	|-RVA: 0x8204350 Offset: 0x8204350 VA: 0x8204350
	|-KeyValuePair<ResourceID, object>..ctor
	|
	|-RVA: 0x82044A0 Offset: 0x82044A0 VA: 0x82044A0
	|-KeyValuePair<ResourceID, ResourceID>..ctor
	|
	|-RVA: 0x8204654 Offset: 0x8204654 VA: 0x8204654
	|-KeyValuePair<ResourceID, float>..ctor
	|
	|-RVA: 0x8204810 Offset: 0x8204810 VA: 0x8204810
	|-KeyValuePair<ResourceID, uint>..ctor
	|
	|-RVA: 0x82049C4 Offset: 0x82049C4 VA: 0x82049C4
	|-KeyValuePair<float, object>..ctor
	|
	|-RVA: 0x8204B0C Offset: 0x8204B0C VA: 0x8204B0C
	|-KeyValuePair<StringSlice, object>..ctor
	|
	|-RVA: 0x8204CB0 Offset: 0x8204CB0 VA: 0x8204CB0
	|-KeyValuePair<TerrainTileCoord, object>..ctor
	|
	|-RVA: 0x8204E00 Offset: 0x8204E00 VA: 0x8204E00
	|-KeyValuePair<ushort, bool>..ctor
	|
	|-RVA: 0x8204FBC Offset: 0x8204FBC VA: 0x8204FBC
	|-KeyValuePair<ushort, object>..ctor
	|
	|-RVA: 0x820510C Offset: 0x820510C VA: 0x820510C
	|-KeyValuePair<ushort, float>..ctor
	|
	|-RVA: 0x82052C8 Offset: 0x82052C8 VA: 0x82052C8
	|-KeyValuePair<uint, KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x8205494 Offset: 0x8205494 VA: 0x8205494
	|-KeyValuePair<uint, KeyValuePair<object, uint>>..ctor
	|
	|-RVA: 0x8205660 Offset: 0x8205660 VA: 0x8205660
	|-KeyValuePair<uint, Nullable<bool>>..ctor
	|
	|-RVA: 0x820581C Offset: 0x820581C VA: 0x820581C
	|-KeyValuePair<uint, bool>..ctor
	|
	|-RVA: 0x82059D8 Offset: 0x82059D8 VA: 0x82059D8
	|-KeyValuePair<uint, byte>..ctor
	|
	|-RVA: 0x8205B94 Offset: 0x8205B94 VA: 0x8205B94
	|-KeyValuePair<uint, char>..ctor
	|
	|-RVA: 0x8205D50 Offset: 0x8205D50 VA: 0x8205D50
	|-KeyValuePair<uint, HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x8205F14 Offset: 0x8205F14 VA: 0x8205F14
	|-KeyValuePair<uint, int>..ctor
	|
	|-RVA: 0x82060C8 Offset: 0x82060C8 VA: 0x82060C8
	|-KeyValuePair<uint, long>..ctor
	|
	|-RVA: 0x8206284 Offset: 0x8206284 VA: 0x8206284
	|-KeyValuePair<uint, object>..ctor
	|
	|-RVA: 0x82063D4 Offset: 0x82063D4 VA: 0x82063D4
	|-KeyValuePair<uint, ResourceID>..ctor
	|
	|-RVA: 0x8206588 Offset: 0x8206588 VA: 0x8206588
	|-KeyValuePair<uint, float>..ctor
	|
	|-RVA: 0x8206744 Offset: 0x8206744 VA: 0x8206744
	|-KeyValuePair<uint, ushort>..ctor
	|
	|-RVA: 0x8206900 Offset: 0x8206900 VA: 0x8206900
	|-KeyValuePair<uint, uint>..ctor
	|
	|-RVA: 0x8206AB4 Offset: 0x8206AB4 VA: 0x8206AB4
	|-KeyValuePair<uint, ulong>..ctor
	|
	|-RVA: 0x8206C70 Offset: 0x8206C70 VA: 0x8206C70
	|-KeyValuePair<uint, Vector2>..ctor
	|
	|-RVA: 0x8206E24 Offset: 0x8206E24 VA: 0x8206E24
	|-KeyValuePair<uint, Vector3>..ctor
	|
	|-RVA: 0x8206FC0 Offset: 0x8206FC0 VA: 0x8206FC0
	|-KeyValuePair<uint, Vector4>..ctor
	|
	|-RVA: 0x8207184 Offset: 0x8207184 VA: 0x8207184
	|-KeyValuePair<uint, IngameQuickChatV2Manager.PendingMarkVoiceData>..ctor
	|
	|-RVA: 0x8207348 Offset: 0x8207348 VA: 0x8207348
	|-KeyValuePair<uint, UINIP26SYSStarBoardController.BoardSound>..ctor
	|
	|-RVA: 0x8207504 Offset: 0x8207504 VA: 0x8207504
	|-KeyValuePair<ulong, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x82076D0 Offset: 0x82076D0 VA: 0x82076D0
	|-KeyValuePair<ulong, bool>..ctor
	|
	|-RVA: 0x820788C Offset: 0x820788C VA: 0x820788C
	|-KeyValuePair<ulong, byte>..ctor
	|
	|-RVA: 0x8207A48 Offset: 0x8207A48 VA: 0x8207A48
	|-KeyValuePair<ulong, HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x8207C0C Offset: 0x8207C0C VA: 0x8207C0C
	|-KeyValuePair<ulong, int>..ctor
	|
	|-RVA: 0x8207DC8 Offset: 0x8207DC8 VA: 0x8207DC8
	|-KeyValuePair<ulong, long>..ctor
	|
	|-RVA: 0x8207F7C Offset: 0x8207F7C VA: 0x8207F7C
	|-KeyValuePair<ulong, object>..ctor
	|
	|-RVA: 0x82080CC Offset: 0x82080CC VA: 0x82080CC
	|-KeyValuePair<ulong, float>..ctor
	|
	|-RVA: 0x8208288 Offset: 0x8208288 VA: 0x8208288
	|-KeyValuePair<ulong, uint>..ctor
	|
	|-RVA: 0x8208444 Offset: 0x8208444 VA: 0x8208444
	|-KeyValuePair<ulong, ulong>..ctor
	|
	|-RVA: 0x82085F8 Offset: 0x82085F8 VA: 0x82085F8
	|-KeyValuePair<Vector2Int, bool>..ctor
	|
	|-RVA: 0x82087B4 Offset: 0x82087B4 VA: 0x82087B4
	|-KeyValuePair<Vector2Int, object>..ctor
	|
	|-RVA: 0x8208904 Offset: 0x8208904 VA: 0x8208904
	|-KeyValuePair<Vector3, object>..ctor
	|
	|-RVA: 0x8208A2C Offset: 0x8208A2C VA: 0x8208A2C
	|-KeyValuePair<Vector3, float>..ctor
	|
	|-RVA: 0x8208BC0 Offset: 0x8208BC0 VA: 0x8208BC0
	|-KeyValuePair<Vector3, uint>..ctor
	|
	|-RVA: 0x8208D5C Offset: 0x8208D5C VA: 0x8208D5C
	|-KeyValuePair<Vector4, object>..ctor
	|
	|-RVA: 0x8208EAC Offset: 0x8208EAC VA: 0x8208EAC
	|-KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x820974C Offset: 0x820974C VA: 0x820974C
	|-KeyValuePair<AdminAbuseChatHistoryFeed.LayoutKey, object>..ctor
	|
	|-RVA: 0x820997C Offset: 0x820997C VA: 0x820997C
	|-KeyValuePair<Regex.CachedCodeEntryKey, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public TKey get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F9CD0 Offset: 0x81F9CD0 VA: 0x81F9CD0
	|-KeyValuePair<KeyValuePair<object, object>, int>.get_Key
	|
	|-RVA: 0x81F9EE8 Offset: 0x81F9EE8 VA: 0x81F9EE8
	|-KeyValuePair<KeyValuePair<object, object>, object>.get_Key
	|
	|-RVA: 0x81FA030 Offset: 0x81FA030 VA: 0x81FA030
	|-KeyValuePair<KeyValuePair<uint, int>, bool>.get_Key
	|
	|-RVA: 0x81FA1EC Offset: 0x81FA1EC VA: 0x81FA1EC
	|-KeyValuePair<KeyValuePair<uint, int>, Int32Enum>.get_Key
	|
	|-RVA: 0x81FA3B0 Offset: 0x81FA3B0 VA: 0x81FA3B0
	|-KeyValuePair<KeyValuePair<uint, int>, object>.get_Key
	|
	|-RVA: 0x81FA500 Offset: 0x81FA500 VA: 0x81FA500
	|-KeyValuePair<KeyValuePair<uint, uint>, object>.get_Key
	|
	|-RVA: 0x81FA650 Offset: 0x81FA650 VA: 0x81FA650
	|-KeyValuePair<Pair<uint, Int32Enum>, object>.get_Key
	|
	|-RVA: 0x81FA7F8 Offset: 0x81FA7F8 VA: 0x81FA7F8
	|-KeyValuePair<Pair<uint, object>, object>.get_Key
	|
	|-RVA: 0x81FA948 Offset: 0x81FA948 VA: 0x81FA948
	|-KeyValuePair<Pair<uint, uint>, object>.get_Key
	|
	|-RVA: 0x81FAAEC Offset: 0x81FAAEC VA: 0x81FAAEC
	|-KeyValuePair<ValueTuple<object, object>, object>.get_Key
	|
	|-RVA: 0x81FAC3C Offset: 0x81FAC3C VA: 0x81FAC3C
	|-KeyValuePair<bool, object>.get_Key
	|
	|-RVA: 0x81FADA4 Offset: 0x81FADA4 VA: 0x81FADA4
	|-KeyValuePair<Bounds, object>.get_Key
	|
	|-RVA: 0x81FAED4 Offset: 0x81FAED4 VA: 0x81FAED4
	|-KeyValuePair<byte, bool>.get_Key
	|
	|-RVA: 0x81FB090 Offset: 0x81FB090 VA: 0x81FB090
	|-KeyValuePair<byte, byte>.get_Key
	|
	|-RVA: 0x81FB26C Offset: 0x81FB26C VA: 0x81FB26C
	|-KeyValuePair<byte, HMGPJFPFGNN>.get_Key
	|
	|-RVA: 0x81FB410 Offset: 0x81FB410 VA: 0x81FB410
	|-KeyValuePair<byte, int>.get_Key
	|
	|-RVA: 0x81FB5D4 Offset: 0x81FB5D4 VA: 0x81FB5D4
	|-KeyValuePair<byte, object>.get_Key
	|
	|-RVA: 0x81FB71C Offset: 0x81FB71C VA: 0x81FB71C
	|-KeyValuePair<byte, uint>.get_Key
	|
	|-RVA: 0x81FB8D8 Offset: 0x81FB8D8 VA: 0x81FB8D8
	|-KeyValuePair<byte, Vector2>.get_Key
	|
	|-RVA: 0x81FBA8C Offset: 0x81FBA8C VA: 0x81FBA8C
	|-KeyValuePair<char, Int32Enum>.get_Key
	|
	|-RVA: 0x81FBC60 Offset: 0x81FBC60 VA: 0x81FBC60
	|-KeyValuePair<HMGPJFPFGNN, bool>.get_Key
	|
	|-RVA: 0x81FBE1C Offset: 0x81FBE1C VA: 0x81FBE1C
	|-KeyValuePair<HMGPJFPFGNN, byte>.get_Key
	|
	|-RVA: 0x81FBFD8 Offset: 0x81FBFD8 VA: 0x81FBFD8
	|-KeyValuePair<HMGPJFPFGNN, int>.get_Key
	|
	|-RVA: 0x81FC19C Offset: 0x81FC19C VA: 0x81FC19C
	|-KeyValuePair<HMGPJFPFGNN, object>.get_Key
	|
	|-RVA: 0x81FC2E4 Offset: 0x81FC2E4 VA: 0x81FC2E4
	|-KeyValuePair<HMGPJFPFGNN, float>.get_Key
	|
	|-RVA: 0x81FC4A0 Offset: 0x81FC4A0 VA: 0x81FC4A0
	|-KeyValuePair<HMGPJFPFGNN, uint>.get_Key
	|
	|-RVA: 0x81FC654 Offset: 0x81FC654 VA: 0x81FC654
	|-KeyValuePair<HMGPJFPFGNN, ulong>.get_Key
	|
	|-RVA: 0x81FC810 Offset: 0x81FC810 VA: 0x81FC810
	|-KeyValuePair<HMGPJFPFGNN, Vector2>.get_Key
	|
	|-RVA: 0x81FC9CC Offset: 0x81FC9CC VA: 0x81FC9CC
	|-KeyValuePair<HMGPJFPFGNN, Vector3>.get_Key
	|
	|-RVA: 0x81FCB58 Offset: 0x81FCB58 VA: 0x81FCB58
	|-KeyValuePair<HMGPJFPFGNN, HGLGCJPLLHH.MJDOPGJPFFE>.get_Key
	|
	|-RVA: 0x81FCD04 Offset: 0x81FCD04 VA: 0x81FCD04
	|-KeyValuePair<short, object>.get_Key
	|
	|-RVA: 0x81FCE4C Offset: 0x81FCE4C VA: 0x81FCE4C
	|-KeyValuePair<int, KeyValuePair<int, int>>.get_Key
	|
	|-RVA: 0x81FD008 Offset: 0x81FD008 VA: 0x81FD008
	|-KeyValuePair<int, Nullable<bool>>.get_Key
	|
	|-RVA: 0x81FD1CC Offset: 0x81FD1CC VA: 0x81FD1CC
	|-KeyValuePair<int, Nullable<Vector3>>.get_Key
	|
	|-RVA: 0x81FD390 Offset: 0x81FD390 VA: 0x81FD390
	|-KeyValuePair<int, bool>.get_Key
	|
	|-RVA: 0x81FD56C Offset: 0x81FD56C VA: 0x81FD56C
	|-KeyValuePair<int, Bounds>.get_Key
	|
	|-RVA: 0x81FD718 Offset: 0x81FD718 VA: 0x81FD718
	|-KeyValuePair<int, Color>.get_Key
	|
	|-RVA: 0x81FD8CC Offset: 0x81FD8CC VA: 0x81FD8CC
	|-KeyValuePair<int, Color32>.get_Key
	|
	|-RVA: 0x81FDAA8 Offset: 0x81FDAA8 VA: 0x81FDAA8
	|-KeyValuePair<int, HMGPJFPFGNN>.get_Key
	|
	|-RVA: 0x81FDC4C Offset: 0x81FDC4C VA: 0x81FDC4C
	|-KeyValuePair<int, short>.get_Key
	|
	|-RVA: 0x81FDE00 Offset: 0x81FDE00 VA: 0x81FDE00
	|-KeyValuePair<int, int>.get_Key
	|
	|-RVA: 0x81FDFBC Offset: 0x81FDFBC VA: 0x81FDFBC
	|-KeyValuePair<int, long>.get_Key
	|
	|-RVA: 0x81FE1A8 Offset: 0x81FE1A8 VA: 0x81FE1A8
	|-KeyValuePair<int, Matrix4x4>.get_Key
	|
	|-RVA: 0x81FE36C Offset: 0x81FE36C VA: 0x81FE36C
	|-KeyValuePair<int, object>.get_Key
	|
	|-RVA: 0x81FE4BC Offset: 0x81FE4BC VA: 0x81FE4BC
	|-KeyValuePair<int, Quaternion>.get_Key
	|
	|-RVA: 0x81FE680 Offset: 0x81FE680 VA: 0x81FE680
	|-KeyValuePair<int, RenderInstancedDataLayout>.get_Key
	|
	|-RVA: 0x81FE83C Offset: 0x81FE83C VA: 0x81FE83C
	|-KeyValuePair<int, ResourceID>.get_Key
	|
	|-RVA: 0x81FE9F8 Offset: 0x81FE9F8 VA: 0x81FE9F8
	|-KeyValuePair<int, float>.get_Key
	|
	|-RVA: 0x81FEBB4 Offset: 0x81FEBB4 VA: 0x81FEBB4
	|-KeyValuePair<int, ushort>.get_Key
	|
	|-RVA: 0x81FED68 Offset: 0x81FED68 VA: 0x81FED68
	|-KeyValuePair<int, uint>.get_Key
	|
	|-RVA: 0x81FEF24 Offset: 0x81FEF24 VA: 0x81FEF24
	|-KeyValuePair<int, ulong>.get_Key
	|
	|-RVA: 0x81FF0E0 Offset: 0x81FF0E0 VA: 0x81FF0E0
	|-KeyValuePair<int, Vector2>.get_Key
	|
	|-RVA: 0x81FF29C Offset: 0x81FF29C VA: 0x81FF29C
	|-KeyValuePair<int, Vector3>.get_Key
	|
	|-RVA: 0x81FF438 Offset: 0x81FF438 VA: 0x81FF438
	|-KeyValuePair<int, Vector4>.get_Key
	|
	|-RVA: 0x81FF5EC Offset: 0x81FF5EC VA: 0x81FF5EC
	|-KeyValuePair<Int32Enum, int>.get_Key
	|
	|-RVA: 0x81FF7A0 Offset: 0x81FF7A0 VA: 0x81FF7A0
	|-KeyValuePair<Int32Enum, Int32Enum>.get_Key
	|
	|-RVA: 0x81FF964 Offset: 0x81FF964 VA: 0x81FF964
	|-KeyValuePair<Int32Enum, object>.get_Key
	|
	|-RVA: 0x81FFAA4 Offset: 0x81FFAA4 VA: 0x81FFAA4
	|-KeyValuePair<Int32Enum, uint>.get_Key
	|
	|-RVA: 0x81FFC58 Offset: 0x81FFC58 VA: 0x81FFC58
	|-KeyValuePair<long, GCHandle>.get_Key
	|
	|-RVA: 0x81FFE14 Offset: 0x81FFE14 VA: 0x81FFE14
	|-KeyValuePair<long, int>.get_Key
	|
	|-RVA: 0x81FFFC8 Offset: 0x81FFFC8 VA: 0x81FFFC8
	|-KeyValuePair<long, long>.get_Key
	|
	|-RVA: 0x820018C Offset: 0x820018C VA: 0x820018C
	|-KeyValuePair<long, object>.get_Key
	|
	|-RVA: 0x82002D4 Offset: 0x82002D4 VA: 0x82002D4
	|-KeyValuePair<long, uint>.get_Key
	|
	|-RVA: 0x8200490 Offset: 0x8200490 VA: 0x8200490
	|-KeyValuePair<IntPtr, int>.get_Key
	|
	|-RVA: 0x8200654 Offset: 0x8200654 VA: 0x8200654
	|-KeyValuePair<IntPtr, object>.get_Key
	|
	|-RVA: 0x820080C Offset: 0x820080C VA: 0x820080C
	|-KeyValuePair<object, KeyValuePair<ResourceID, object>>.get_Key
	|
	|-RVA: 0x82009DC Offset: 0x82009DC VA: 0x82009DC
	|-KeyValuePair<object, ArrayMetadata>.get_Key
	|
	|-RVA: 0x8200BAC Offset: 0x8200BAC VA: 0x8200BAC
	|-KeyValuePair<object, ArrayMetadata>.get_Key
	|
	|-RVA: 0x8200D58 Offset: 0x8200D58 VA: 0x8200D58
	|-KeyValuePair<object, bool>.get_Key
	|
	|-RVA: 0x8200F30 Offset: 0x8200F30 VA: 0x8200F30
	|-KeyValuePair<object, Bounds>.get_Key
	|
	|-RVA: 0x8201114 Offset: 0x8201114 VA: 0x8201114
	|-KeyValuePair<object, Color>.get_Key
	|
	|-RVA: 0x82012C0 Offset: 0x82012C0 VA: 0x82012C0
	|-KeyValuePair<object, Color32>.get_Key
	|
	|-RVA: 0x820147C Offset: 0x820147C VA: 0x820147C
	|-KeyValuePair<object, double>.get_Key
	|
	|-RVA: 0x8201628 Offset: 0x8201628 VA: 0x8201628
	|-KeyValuePair<object, short>.get_Key
	|
	|-RVA: 0x82017D4 Offset: 0x82017D4 VA: 0x82017D4
	|-KeyValuePair<object, int>.get_Key
	|
	|-RVA: 0x8201980 Offset: 0x8201980 VA: 0x8201980
	|-KeyValuePair<object, Int32Enum>.get_Key
	|
	|-RVA: 0x8201B2C Offset: 0x8201B2C VA: 0x8201B2C
	|-KeyValuePair<object, long>.get_Key
	|
	|-RVA: 0x8201CD8 Offset: 0x8201CD8 VA: 0x8201CD8
	|-KeyValuePair<object, IntPtr>.get_Key
	|
	|-RVA: 0x8201E90 Offset: 0x8201E90 VA: 0x8201E90
	|-KeyValuePair<object, object>.get_Key
	|
	|-RVA: 0x8202008 Offset: 0x8202008 VA: 0x8202008
	|-KeyValuePair<object, ObjectMetadata>.get_Key
	|
	|-RVA: 0x82021E8 Offset: 0x82021E8 VA: 0x82021E8
	|-KeyValuePair<object, ObjectMetadata>.get_Key
	|
	|-RVA: 0x82023A4 Offset: 0x82023A4 VA: 0x82023A4
	|-KeyValuePair<object, Playable>.get_Key
	|
	|-RVA: 0x820258C Offset: 0x820258C VA: 0x820258C
	|-KeyValuePair<object, PropertyMetadata>.get_Key
	|
	|-RVA: 0x820276C Offset: 0x820276C VA: 0x820276C
	|-KeyValuePair<object, PropertyMetadata>.get_Key
	|
	|-RVA: 0x8202950 Offset: 0x8202950 VA: 0x8202950
	|-KeyValuePair<object, Rect>.get_Key
	|
	|-RVA: 0x8202AFC Offset: 0x8202AFC VA: 0x8202AFC
	|-KeyValuePair<object, ResourceID>.get_Key
	|
	|-RVA: 0x8202CCC Offset: 0x8202CCC VA: 0x8202CCC
	|-KeyValuePair<object, ResourceLocator>.get_Key
	|
	|-RVA: 0x8202E88 Offset: 0x8202E88 VA: 0x8202E88
	|-KeyValuePair<object, float>.get_Key
	|
	|-RVA: 0x8203034 Offset: 0x8203034 VA: 0x8203034
	|-KeyValuePair<object, uint>.get_Key
	|
	|-RVA: 0x82031E0 Offset: 0x82031E0 VA: 0x82031E0
	|-KeyValuePair<object, UInt32Enum>.get_Key
	|
	|-RVA: 0x820338C Offset: 0x820338C VA: 0x820338C
	|-KeyValuePair<object, ulong>.get_Key
	|
	|-RVA: 0x8203570 Offset: 0x8203570 VA: 0x8203570
	|-KeyValuePair<object, Vector3>.get_Key
	|
	|-RVA: 0x8203744 Offset: 0x8203744 VA: 0x8203744
	|-KeyValuePair<object, Vector4>.get_Key
	|
	|-RVA: 0x820390C Offset: 0x820390C VA: 0x820390C
	|-KeyValuePair<object, GrassSystem.GrassInstSimInfo>.get_Key
	|
	|-RVA: 0x8203AF4 Offset: 0x8203AF4 VA: 0x8203AF4
	|-KeyValuePair<object, ParticleSystem.MinMaxCurve>.get_Key
	|
	|-RVA: 0x8203CD4 Offset: 0x8203CD4 VA: 0x8203CD4
	|-KeyValuePair<object, UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.get_Key
	|
	|-RVA: 0x8203E3C Offset: 0x8203E3C VA: 0x8203E3C
	|-KeyValuePair<PlayableGraph, int>.get_Key
	|
	|-RVA: 0x8203FF8 Offset: 0x8203FF8 VA: 0x8203FF8
	|-KeyValuePair<ResourceID, bool>.get_Key
	|
	|-RVA: 0x82041AC Offset: 0x82041AC VA: 0x82041AC
	|-KeyValuePair<ResourceID, int>.get_Key
	|
	|-RVA: 0x8204370 Offset: 0x8204370 VA: 0x8204370
	|-KeyValuePair<ResourceID, object>.get_Key
	|
	|-RVA: 0x82044B0 Offset: 0x82044B0 VA: 0x82044B0
	|-KeyValuePair<ResourceID, ResourceID>.get_Key
	|
	|-RVA: 0x820466C Offset: 0x820466C VA: 0x820466C
	|-KeyValuePair<ResourceID, float>.get_Key
	|
	|-RVA: 0x8204820 Offset: 0x8204820 VA: 0x8204820
	|-KeyValuePair<ResourceID, uint>.get_Key
	|
	|-RVA: 0x82049DC Offset: 0x82049DC VA: 0x82049DC
	|-KeyValuePair<float, object>.get_Key
	|
	|-RVA: 0x8204B80 Offset: 0x8204B80 VA: 0x8204B80
	|-KeyValuePair<StringSlice, object>.get_Key
	|
	|-RVA: 0x8204CD0 Offset: 0x8204CD0 VA: 0x8204CD0
	|-KeyValuePair<TerrainTileCoord, object>.get_Key
	|
	|-RVA: 0x8204E18 Offset: 0x8204E18 VA: 0x8204E18
	|-KeyValuePair<ushort, bool>.get_Key
	|
	|-RVA: 0x8204FDC Offset: 0x8204FDC VA: 0x8204FDC
	|-KeyValuePair<ushort, object>.get_Key
	|
	|-RVA: 0x8205124 Offset: 0x8205124 VA: 0x8205124
	|-KeyValuePair<ushort, float>.get_Key
	|
	|-RVA: 0x82052F0 Offset: 0x82052F0 VA: 0x82052F0
	|-KeyValuePair<uint, KeyValuePair<int, object>>.get_Key
	|
	|-RVA: 0x82054BC Offset: 0x82054BC VA: 0x82054BC
	|-KeyValuePair<uint, KeyValuePair<object, uint>>.get_Key
	|
	|-RVA: 0x8205678 Offset: 0x8205678 VA: 0x8205678
	|-KeyValuePair<uint, Nullable<bool>>.get_Key
	|
	|-RVA: 0x8205834 Offset: 0x8205834 VA: 0x8205834
	|-KeyValuePair<uint, bool>.get_Key
	|
	|-RVA: 0x82059F0 Offset: 0x82059F0 VA: 0x82059F0
	|-KeyValuePair<uint, byte>.get_Key
	|
	|-RVA: 0x8205BAC Offset: 0x8205BAC VA: 0x8205BAC
	|-KeyValuePair<uint, char>.get_Key
	|
	|-RVA: 0x8205D88 Offset: 0x8205D88 VA: 0x8205D88
	|-KeyValuePair<uint, HMGPJFPFGNN>.get_Key
	|
	|-RVA: 0x8205F24 Offset: 0x8205F24 VA: 0x8205F24
	|-KeyValuePair<uint, int>.get_Key
	|
	|-RVA: 0x82060E0 Offset: 0x82060E0 VA: 0x82060E0
	|-KeyValuePair<uint, long>.get_Key
	|
	|-RVA: 0x82062A4 Offset: 0x82062A4 VA: 0x82062A4
	|-KeyValuePair<uint, object>.get_Key
	|
	|-RVA: 0x82063E4 Offset: 0x82063E4 VA: 0x82063E4
	|-KeyValuePair<uint, ResourceID>.get_Key
	|
	|-RVA: 0x82065A0 Offset: 0x82065A0 VA: 0x82065A0
	|-KeyValuePair<uint, float>.get_Key
	|
	|-RVA: 0x820675C Offset: 0x820675C VA: 0x820675C
	|-KeyValuePair<uint, ushort>.get_Key
	|
	|-RVA: 0x8206910 Offset: 0x8206910 VA: 0x8206910
	|-KeyValuePair<uint, uint>.get_Key
	|
	|-RVA: 0x8206ACC Offset: 0x8206ACC VA: 0x8206ACC
	|-KeyValuePair<uint, ulong>.get_Key
	|
	|-RVA: 0x8206C88 Offset: 0x8206C88 VA: 0x8206C88
	|-KeyValuePair<uint, Vector2>.get_Key
	|
	|-RVA: 0x8206E44 Offset: 0x8206E44 VA: 0x8206E44
	|-KeyValuePair<uint, Vector3>.get_Key
	|
	|-RVA: 0x8206FE0 Offset: 0x8206FE0 VA: 0x8206FE0
	|-KeyValuePair<uint, Vector4>.get_Key
	|
	|-RVA: 0x82071BC Offset: 0x82071BC VA: 0x82071BC
	|-KeyValuePair<uint, IngameQuickChatV2Manager.PendingMarkVoiceData>.get_Key
	|
	|-RVA: 0x8207360 Offset: 0x8207360 VA: 0x8207360
	|-KeyValuePair<uint, UINIP26SYSStarBoardController.BoardSound>.get_Key
	|
	|-RVA: 0x820752C Offset: 0x820752C VA: 0x820752C
	|-KeyValuePair<ulong, KeyValuePair<object, object>>.get_Key
	|
	|-RVA: 0x82076E8 Offset: 0x82076E8 VA: 0x82076E8
	|-KeyValuePair<ulong, bool>.get_Key
	|
	|-RVA: 0x82078A4 Offset: 0x82078A4 VA: 0x82078A4
	|-KeyValuePair<ulong, byte>.get_Key
	|
	|-RVA: 0x8207A80 Offset: 0x8207A80 VA: 0x8207A80
	|-KeyValuePair<ulong, HMGPJFPFGNN>.get_Key
	|
	|-RVA: 0x8207C24 Offset: 0x8207C24 VA: 0x8207C24
	|-KeyValuePair<ulong, int>.get_Key
	|
	|-RVA: 0x8207DD8 Offset: 0x8207DD8 VA: 0x8207DD8
	|-KeyValuePair<ulong, long>.get_Key
	|
	|-RVA: 0x8207F9C Offset: 0x8207F9C VA: 0x8207F9C
	|-KeyValuePair<ulong, object>.get_Key
	|
	|-RVA: 0x82080E4 Offset: 0x82080E4 VA: 0x82080E4
	|-KeyValuePair<ulong, float>.get_Key
	|
	|-RVA: 0x82082A0 Offset: 0x82082A0 VA: 0x82082A0
	|-KeyValuePair<ulong, uint>.get_Key
	|
	|-RVA: 0x8208454 Offset: 0x8208454 VA: 0x8208454
	|-KeyValuePair<ulong, ulong>.get_Key
	|
	|-RVA: 0x8208610 Offset: 0x8208610 VA: 0x8208610
	|-KeyValuePair<Vector2Int, bool>.get_Key
	|
	|-RVA: 0x82087D4 Offset: 0x82087D4 VA: 0x82087D4
	|-KeyValuePair<Vector2Int, object>.get_Key
	|
	|-RVA: 0x8208924 Offset: 0x8208924 VA: 0x8208924
	|-KeyValuePair<Vector3, object>.get_Key
	|
	|-RVA: 0x8208A44 Offset: 0x8208A44 VA: 0x8208A44
	|-KeyValuePair<Vector3, float>.get_Key
	|
	|-RVA: 0x8208BE0 Offset: 0x8208BE0 VA: 0x8208BE0
	|-KeyValuePair<Vector3, uint>.get_Key
	|
	|-RVA: 0x8208D7C Offset: 0x8208D7C VA: 0x8208D7C
	|-KeyValuePair<Vector4, object>.get_Key
	|
	|-RVA: 0x8209114 Offset: 0x8209114 VA: 0x8209114
	|-KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Key
	|
	|-RVA: 0x82097D0 Offset: 0x82097D0 VA: 0x82097D0
	|-KeyValuePair<AdminAbuseChatHistoryFeed.LayoutKey, object>.get_Key
	|
	|-RVA: 0x8209A08 Offset: 0x8209A08 VA: 0x8209A08
	|-KeyValuePair<Regex.CachedCodeEntryKey, object>.get_Key
	*/

	// RVA: -1 Offset: -1
	public TValue get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F9CE8 Offset: 0x81F9CE8 VA: 0x81F9CE8
	|-KeyValuePair<KeyValuePair<object, object>, int>.get_Value
	|
	|-RVA: 0x81F9F00 Offset: 0x81F9F00 VA: 0x81F9F00
	|-KeyValuePair<KeyValuePair<object, object>, object>.get_Value
	|
	|-RVA: 0x81FA040 Offset: 0x81FA040 VA: 0x81FA040
	|-KeyValuePair<KeyValuePair<uint, int>, bool>.get_Value
	|
	|-RVA: 0x81FA1FC Offset: 0x81FA1FC VA: 0x81FA1FC
	|-KeyValuePair<KeyValuePair<uint, int>, Int32Enum>.get_Value
	|
	|-RVA: 0x81FA3C0 Offset: 0x81FA3C0 VA: 0x81FA3C0
	|-KeyValuePair<KeyValuePair<uint, int>, object>.get_Value
	|
	|-RVA: 0x81FA510 Offset: 0x81FA510 VA: 0x81FA510
	|-KeyValuePair<KeyValuePair<uint, uint>, object>.get_Value
	|
	|-RVA: 0x81FA660 Offset: 0x81FA660 VA: 0x81FA660
	|-KeyValuePair<Pair<uint, Int32Enum>, object>.get_Value
	|
	|-RVA: 0x81FA810 Offset: 0x81FA810 VA: 0x81FA810
	|-KeyValuePair<Pair<uint, object>, object>.get_Value
	|
	|-RVA: 0x81FA958 Offset: 0x81FA958 VA: 0x81FA958
	|-KeyValuePair<Pair<uint, uint>, object>.get_Value
	|
	|-RVA: 0x81FAB04 Offset: 0x81FAB04 VA: 0x81FAB04
	|-KeyValuePair<ValueTuple<object, object>, object>.get_Value
	|
	|-RVA: 0x81FAC4C Offset: 0x81FAC4C VA: 0x81FAC4C
	|-KeyValuePair<bool, object>.get_Value
	|
	|-RVA: 0x81FADCC Offset: 0x81FADCC VA: 0x81FADCC
	|-KeyValuePair<Bounds, object>.get_Value
	|
	|-RVA: 0x81FAEE4 Offset: 0x81FAEE4 VA: 0x81FAEE4
	|-KeyValuePair<byte, bool>.get_Value
	|
	|-RVA: 0x81FB0A0 Offset: 0x81FB0A0 VA: 0x81FB0A0
	|-KeyValuePair<byte, byte>.get_Value
	|
	|-RVA: 0x81FB27C Offset: 0x81FB27C VA: 0x81FB27C
	|-KeyValuePair<byte, HMGPJFPFGNN>.get_Value
	|
	|-RVA: 0x81FB420 Offset: 0x81FB420 VA: 0x81FB420
	|-KeyValuePair<byte, int>.get_Value
	|
	|-RVA: 0x81FB5E4 Offset: 0x81FB5E4 VA: 0x81FB5E4
	|-KeyValuePair<byte, object>.get_Value
	|
	|-RVA: 0x81FB72C Offset: 0x81FB72C VA: 0x81FB72C
	|-KeyValuePair<byte, uint>.get_Value
	|
	|-RVA: 0x81FB8E8 Offset: 0x81FB8E8 VA: 0x81FB8E8
	|-KeyValuePair<byte, Vector2>.get_Value
	|
	|-RVA: 0x81FBA9C Offset: 0x81FBA9C VA: 0x81FBA9C
	|-KeyValuePair<char, Int32Enum>.get_Value
	|
	|-RVA: 0x81FBC88 Offset: 0x81FBC88 VA: 0x81FBC88
	|-KeyValuePair<HMGPJFPFGNN, bool>.get_Value
	|
	|-RVA: 0x81FBE44 Offset: 0x81FBE44 VA: 0x81FBE44
	|-KeyValuePair<HMGPJFPFGNN, byte>.get_Value
	|
	|-RVA: 0x81FC000 Offset: 0x81FC000 VA: 0x81FC000
	|-KeyValuePair<HMGPJFPFGNN, int>.get_Value
	|
	|-RVA: 0x81FC1C4 Offset: 0x81FC1C4 VA: 0x81FC1C4
	|-KeyValuePair<HMGPJFPFGNN, object>.get_Value
	|
	|-RVA: 0x81FC30C Offset: 0x81FC30C VA: 0x81FC30C
	|-KeyValuePair<HMGPJFPFGNN, float>.get_Value
	|
	|-RVA: 0x81FC4C8 Offset: 0x81FC4C8 VA: 0x81FC4C8
	|-KeyValuePair<HMGPJFPFGNN, uint>.get_Value
	|
	|-RVA: 0x81FC67C Offset: 0x81FC67C VA: 0x81FC67C
	|-KeyValuePair<HMGPJFPFGNN, ulong>.get_Value
	|
	|-RVA: 0x81FC838 Offset: 0x81FC838 VA: 0x81FC838
	|-KeyValuePair<HMGPJFPFGNN, Vector2>.get_Value
	|
	|-RVA: 0x81FC9F4 Offset: 0x81FC9F4 VA: 0x81FC9F4
	|-KeyValuePair<HMGPJFPFGNN, Vector3>.get_Value
	|
	|-RVA: 0x81FCB80 Offset: 0x81FCB80 VA: 0x81FCB80
	|-KeyValuePair<HMGPJFPFGNN, HGLGCJPLLHH.MJDOPGJPFFE>.get_Value
	|
	|-RVA: 0x81FCD14 Offset: 0x81FCD14 VA: 0x81FCD14
	|-KeyValuePair<short, object>.get_Value
	|
	|-RVA: 0x81FCE5C Offset: 0x81FCE5C VA: 0x81FCE5C
	|-KeyValuePair<int, KeyValuePair<int, int>>.get_Value
	|
	|-RVA: 0x81FD018 Offset: 0x81FD018 VA: 0x81FD018
	|-KeyValuePair<int, Nullable<bool>>.get_Value
	|
	|-RVA: 0x81FD1DC Offset: 0x81FD1DC VA: 0x81FD1DC
	|-KeyValuePair<int, Nullable<Vector3>>.get_Value
	|
	|-RVA: 0x81FD3A0 Offset: 0x81FD3A0 VA: 0x81FD3A0
	|-KeyValuePair<int, bool>.get_Value
	|
	|-RVA: 0x81FD57C Offset: 0x81FD57C VA: 0x81FD57C
	|-KeyValuePair<int, Bounds>.get_Value
	|
	|-RVA: 0x81FD728 Offset: 0x81FD728 VA: 0x81FD728
	|-KeyValuePair<int, Color>.get_Value
	|
	|-RVA: 0x81FD8DC Offset: 0x81FD8DC VA: 0x81FD8DC
	|-KeyValuePair<int, Color32>.get_Value
	|
	|-RVA: 0x81FDAB8 Offset: 0x81FDAB8 VA: 0x81FDAB8
	|-KeyValuePair<int, HMGPJFPFGNN>.get_Value
	|
	|-RVA: 0x81FDC5C Offset: 0x81FDC5C VA: 0x81FDC5C
	|-KeyValuePair<int, short>.get_Value
	|
	|-RVA: 0x81FDE10 Offset: 0x81FDE10 VA: 0x81FDE10
	|-KeyValuePair<int, int>.get_Value
	|
	|-RVA: 0x81FDFCC Offset: 0x81FDFCC VA: 0x81FDFCC
	|-KeyValuePair<int, long>.get_Value
	|
	|-RVA: 0x81FE1B8 Offset: 0x81FE1B8 VA: 0x81FE1B8
	|-KeyValuePair<int, Matrix4x4>.get_Value
	|
	|-RVA: 0x81FE37C Offset: 0x81FE37C VA: 0x81FE37C
	|-KeyValuePair<int, object>.get_Value
	|
	|-RVA: 0x81FE4CC Offset: 0x81FE4CC VA: 0x81FE4CC
	|-KeyValuePair<int, Quaternion>.get_Value
	|
	|-RVA: 0x81FE690 Offset: 0x81FE690 VA: 0x81FE690
	|-KeyValuePair<int, RenderInstancedDataLayout>.get_Value
	|
	|-RVA: 0x81FE84C Offset: 0x81FE84C VA: 0x81FE84C
	|-KeyValuePair<int, ResourceID>.get_Value
	|
	|-RVA: 0x81FEA08 Offset: 0x81FEA08 VA: 0x81FEA08
	|-KeyValuePair<int, float>.get_Value
	|
	|-RVA: 0x81FEBC4 Offset: 0x81FEBC4 VA: 0x81FEBC4
	|-KeyValuePair<int, ushort>.get_Value
	|
	|-RVA: 0x81FED78 Offset: 0x81FED78 VA: 0x81FED78
	|-KeyValuePair<int, uint>.get_Value
	|
	|-RVA: 0x81FEF34 Offset: 0x81FEF34 VA: 0x81FEF34
	|-KeyValuePair<int, ulong>.get_Value
	|
	|-RVA: 0x81FF0F0 Offset: 0x81FF0F0 VA: 0x81FF0F0
	|-KeyValuePair<int, Vector2>.get_Value
	|
	|-RVA: 0x81FF2AC Offset: 0x81FF2AC VA: 0x81FF2AC
	|-KeyValuePair<int, Vector3>.get_Value
	|
	|-RVA: 0x81FF448 Offset: 0x81FF448 VA: 0x81FF448
	|-KeyValuePair<int, Vector4>.get_Value
	|
	|-RVA: 0x81FF5FC Offset: 0x81FF5FC VA: 0x81FF5FC
	|-KeyValuePair<Int32Enum, int>.get_Value
	|
	|-RVA: 0x81FF7B0 Offset: 0x81FF7B0 VA: 0x81FF7B0
	|-KeyValuePair<Int32Enum, Int32Enum>.get_Value
	|
	|-RVA: 0x81FF974 Offset: 0x81FF974 VA: 0x81FF974
	|-KeyValuePair<Int32Enum, object>.get_Value
	|
	|-RVA: 0x81FFAB4 Offset: 0x81FFAB4 VA: 0x81FFAB4
	|-KeyValuePair<Int32Enum, uint>.get_Value
	|
	|-RVA: 0x81FFC68 Offset: 0x81FFC68 VA: 0x81FFC68
	|-KeyValuePair<long, GCHandle>.get_Value
	|
	|-RVA: 0x81FFE24 Offset: 0x81FFE24 VA: 0x81FFE24
	|-KeyValuePair<long, int>.get_Value
	|
	|-RVA: 0x81FFFD8 Offset: 0x81FFFD8 VA: 0x81FFFD8
	|-KeyValuePair<long, long>.get_Value
	|
	|-RVA: 0x820019C Offset: 0x820019C VA: 0x820019C
	|-KeyValuePair<long, object>.get_Value
	|
	|-RVA: 0x82002E4 Offset: 0x82002E4 VA: 0x82002E4
	|-KeyValuePair<long, uint>.get_Value
	|
	|-RVA: 0x82004A0 Offset: 0x82004A0 VA: 0x82004A0
	|-KeyValuePair<IntPtr, int>.get_Value
	|
	|-RVA: 0x8200664 Offset: 0x8200664 VA: 0x8200664
	|-KeyValuePair<IntPtr, object>.get_Value
	|
	|-RVA: 0x820081C Offset: 0x820081C VA: 0x820081C
	|-KeyValuePair<object, KeyValuePair<ResourceID, object>>.get_Value
	|
	|-RVA: 0x82009EC Offset: 0x82009EC VA: 0x82009EC
	|-KeyValuePair<object, ArrayMetadata>.get_Value
	|
	|-RVA: 0x8200BBC Offset: 0x8200BBC VA: 0x8200BBC
	|-KeyValuePair<object, ArrayMetadata>.get_Value
	|
	|-RVA: 0x8200D68 Offset: 0x8200D68 VA: 0x8200D68
	|-KeyValuePair<object, bool>.get_Value
	|
	|-RVA: 0x8200F40 Offset: 0x8200F40 VA: 0x8200F40
	|-KeyValuePair<object, Bounds>.get_Value
	|
	|-RVA: 0x8201124 Offset: 0x8201124 VA: 0x8201124
	|-KeyValuePair<object, Color>.get_Value
	|
	|-RVA: 0x82012D0 Offset: 0x82012D0 VA: 0x82012D0
	|-KeyValuePair<object, Color32>.get_Value
	|
	|-RVA: 0x820148C Offset: 0x820148C VA: 0x820148C
	|-KeyValuePair<object, double>.get_Value
	|
	|-RVA: 0x8201638 Offset: 0x8201638 VA: 0x8201638
	|-KeyValuePair<object, short>.get_Value
	|
	|-RVA: 0x82017E4 Offset: 0x82017E4 VA: 0x82017E4
	|-KeyValuePair<object, int>.get_Value
	|
	|-RVA: 0x8201990 Offset: 0x8201990 VA: 0x8201990
	|-KeyValuePair<object, Int32Enum>.get_Value
	|
	|-RVA: 0x8201B3C Offset: 0x8201B3C VA: 0x8201B3C
	|-KeyValuePair<object, long>.get_Value
	|
	|-RVA: 0x8201CE8 Offset: 0x8201CE8 VA: 0x8201CE8
	|-KeyValuePair<object, IntPtr>.get_Value
	|
	|-RVA: 0x8201EA0 Offset: 0x8201EA0 VA: 0x8201EA0
	|-KeyValuePair<object, object>.get_Value
	|
	|-RVA: 0x8202018 Offset: 0x8202018 VA: 0x8202018
	|-KeyValuePair<object, ObjectMetadata>.get_Value
	|
	|-RVA: 0x82021F8 Offset: 0x82021F8 VA: 0x82021F8
	|-KeyValuePair<object, ObjectMetadata>.get_Value
	|
	|-RVA: 0x82023B4 Offset: 0x82023B4 VA: 0x82023B4
	|-KeyValuePair<object, Playable>.get_Value
	|
	|-RVA: 0x820259C Offset: 0x820259C VA: 0x820259C
	|-KeyValuePair<object, PropertyMetadata>.get_Value
	|
	|-RVA: 0x820277C Offset: 0x820277C VA: 0x820277C
	|-KeyValuePair<object, PropertyMetadata>.get_Value
	|
	|-RVA: 0x8202960 Offset: 0x8202960 VA: 0x8202960
	|-KeyValuePair<object, Rect>.get_Value
	|
	|-RVA: 0x8202B0C Offset: 0x8202B0C VA: 0x8202B0C
	|-KeyValuePair<object, ResourceID>.get_Value
	|
	|-RVA: 0x8202CDC Offset: 0x8202CDC VA: 0x8202CDC
	|-KeyValuePair<object, ResourceLocator>.get_Value
	|
	|-RVA: 0x8202E98 Offset: 0x8202E98 VA: 0x8202E98
	|-KeyValuePair<object, float>.get_Value
	|
	|-RVA: 0x8203044 Offset: 0x8203044 VA: 0x8203044
	|-KeyValuePair<object, uint>.get_Value
	|
	|-RVA: 0x82031F0 Offset: 0x82031F0 VA: 0x82031F0
	|-KeyValuePair<object, UInt32Enum>.get_Value
	|
	|-RVA: 0x820339C Offset: 0x820339C VA: 0x820339C
	|-KeyValuePair<object, ulong>.get_Value
	|
	|-RVA: 0x8203580 Offset: 0x8203580 VA: 0x8203580
	|-KeyValuePair<object, Vector3>.get_Value
	|
	|-RVA: 0x8203754 Offset: 0x8203754 VA: 0x8203754
	|-KeyValuePair<object, Vector4>.get_Value
	|
	|-RVA: 0x820391C Offset: 0x820391C VA: 0x820391C
	|-KeyValuePair<object, GrassSystem.GrassInstSimInfo>.get_Value
	|
	|-RVA: 0x8203B04 Offset: 0x8203B04 VA: 0x8203B04
	|-KeyValuePair<object, ParticleSystem.MinMaxCurve>.get_Value
	|
	|-RVA: 0x8203CE4 Offset: 0x8203CE4 VA: 0x8203CE4
	|-KeyValuePair<object, UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.get_Value
	|
	|-RVA: 0x8203E54 Offset: 0x8203E54 VA: 0x8203E54
	|-KeyValuePair<PlayableGraph, int>.get_Value
	|
	|-RVA: 0x8204008 Offset: 0x8204008 VA: 0x8204008
	|-KeyValuePair<ResourceID, bool>.get_Value
	|
	|-RVA: 0x82041BC Offset: 0x82041BC VA: 0x82041BC
	|-KeyValuePair<ResourceID, int>.get_Value
	|
	|-RVA: 0x8204380 Offset: 0x8204380 VA: 0x8204380
	|-KeyValuePair<ResourceID, object>.get_Value
	|
	|-RVA: 0x82044C0 Offset: 0x82044C0 VA: 0x82044C0
	|-KeyValuePair<ResourceID, ResourceID>.get_Value
	|
	|-RVA: 0x820467C Offset: 0x820467C VA: 0x820467C
	|-KeyValuePair<ResourceID, float>.get_Value
	|
	|-RVA: 0x8204830 Offset: 0x8204830 VA: 0x8204830
	|-KeyValuePair<ResourceID, uint>.get_Value
	|
	|-RVA: 0x82049EC Offset: 0x82049EC VA: 0x82049EC
	|-KeyValuePair<float, object>.get_Value
	|
	|-RVA: 0x8204B98 Offset: 0x8204B98 VA: 0x8204B98
	|-KeyValuePair<StringSlice, object>.get_Value
	|
	|-RVA: 0x8204CE0 Offset: 0x8204CE0 VA: 0x8204CE0
	|-KeyValuePair<TerrainTileCoord, object>.get_Value
	|
	|-RVA: 0x8204E28 Offset: 0x8204E28 VA: 0x8204E28
	|-KeyValuePair<ushort, bool>.get_Value
	|
	|-RVA: 0x8204FEC Offset: 0x8204FEC VA: 0x8204FEC
	|-KeyValuePair<ushort, object>.get_Value
	|
	|-RVA: 0x8205134 Offset: 0x8205134 VA: 0x8205134
	|-KeyValuePair<ushort, float>.get_Value
	|
	|-RVA: 0x8205300 Offset: 0x8205300 VA: 0x8205300
	|-KeyValuePair<uint, KeyValuePair<int, object>>.get_Value
	|
	|-RVA: 0x82054CC Offset: 0x82054CC VA: 0x82054CC
	|-KeyValuePair<uint, KeyValuePair<object, uint>>.get_Value
	|
	|-RVA: 0x8205688 Offset: 0x8205688 VA: 0x8205688
	|-KeyValuePair<uint, Nullable<bool>>.get_Value
	|
	|-RVA: 0x8205844 Offset: 0x8205844 VA: 0x8205844
	|-KeyValuePair<uint, bool>.get_Value
	|
	|-RVA: 0x8205A00 Offset: 0x8205A00 VA: 0x8205A00
	|-KeyValuePair<uint, byte>.get_Value
	|
	|-RVA: 0x8205BBC Offset: 0x8205BBC VA: 0x8205BBC
	|-KeyValuePair<uint, char>.get_Value
	|
	|-RVA: 0x8205D98 Offset: 0x8205D98 VA: 0x8205D98
	|-KeyValuePair<uint, HMGPJFPFGNN>.get_Value
	|
	|-RVA: 0x8205F34 Offset: 0x8205F34 VA: 0x8205F34
	|-KeyValuePair<uint, int>.get_Value
	|
	|-RVA: 0x82060F0 Offset: 0x82060F0 VA: 0x82060F0
	|-KeyValuePair<uint, long>.get_Value
	|
	|-RVA: 0x82062B4 Offset: 0x82062B4 VA: 0x82062B4
	|-KeyValuePair<uint, object>.get_Value
	|
	|-RVA: 0x82063F4 Offset: 0x82063F4 VA: 0x82063F4
	|-KeyValuePair<uint, ResourceID>.get_Value
	|
	|-RVA: 0x82065B0 Offset: 0x82065B0 VA: 0x82065B0
	|-KeyValuePair<uint, float>.get_Value
	|
	|-RVA: 0x820676C Offset: 0x820676C VA: 0x820676C
	|-KeyValuePair<uint, ushort>.get_Value
	|
	|-RVA: 0x8206920 Offset: 0x8206920 VA: 0x8206920
	|-KeyValuePair<uint, uint>.get_Value
	|
	|-RVA: 0x8206ADC Offset: 0x8206ADC VA: 0x8206ADC
	|-KeyValuePair<uint, ulong>.get_Value
	|
	|-RVA: 0x8206C98 Offset: 0x8206C98 VA: 0x8206C98
	|-KeyValuePair<uint, Vector2>.get_Value
	|
	|-RVA: 0x8206E54 Offset: 0x8206E54 VA: 0x8206E54
	|-KeyValuePair<uint, Vector3>.get_Value
	|
	|-RVA: 0x8206FF0 Offset: 0x8206FF0 VA: 0x8206FF0
	|-KeyValuePair<uint, Vector4>.get_Value
	|
	|-RVA: 0x82071CC Offset: 0x82071CC VA: 0x82071CC
	|-KeyValuePair<uint, IngameQuickChatV2Manager.PendingMarkVoiceData>.get_Value
	|
	|-RVA: 0x8207370 Offset: 0x8207370 VA: 0x8207370
	|-KeyValuePair<uint, UINIP26SYSStarBoardController.BoardSound>.get_Value
	|
	|-RVA: 0x820753C Offset: 0x820753C VA: 0x820753C
	|-KeyValuePair<ulong, KeyValuePair<object, object>>.get_Value
	|
	|-RVA: 0x82076F8 Offset: 0x82076F8 VA: 0x82076F8
	|-KeyValuePair<ulong, bool>.get_Value
	|
	|-RVA: 0x82078B4 Offset: 0x82078B4 VA: 0x82078B4
	|-KeyValuePair<ulong, byte>.get_Value
	|
	|-RVA: 0x8207A90 Offset: 0x8207A90 VA: 0x8207A90
	|-KeyValuePair<ulong, HMGPJFPFGNN>.get_Value
	|
	|-RVA: 0x8207C34 Offset: 0x8207C34 VA: 0x8207C34
	|-KeyValuePair<ulong, int>.get_Value
	|
	|-RVA: 0x8207DE8 Offset: 0x8207DE8 VA: 0x8207DE8
	|-KeyValuePair<ulong, long>.get_Value
	|
	|-RVA: 0x8207FAC Offset: 0x8207FAC VA: 0x8207FAC
	|-KeyValuePair<ulong, object>.get_Value
	|
	|-RVA: 0x82080F4 Offset: 0x82080F4 VA: 0x82080F4
	|-KeyValuePair<ulong, float>.get_Value
	|
	|-RVA: 0x82082B0 Offset: 0x82082B0 VA: 0x82082B0
	|-KeyValuePair<ulong, uint>.get_Value
	|
	|-RVA: 0x8208464 Offset: 0x8208464 VA: 0x8208464
	|-KeyValuePair<ulong, ulong>.get_Value
	|
	|-RVA: 0x8208620 Offset: 0x8208620 VA: 0x8208620
	|-KeyValuePair<Vector2Int, bool>.get_Value
	|
	|-RVA: 0x82087E4 Offset: 0x82087E4 VA: 0x82087E4
	|-KeyValuePair<Vector2Int, object>.get_Value
	|
	|-RVA: 0x820893C Offset: 0x820893C VA: 0x820893C
	|-KeyValuePair<Vector3, object>.get_Value
	|
	|-RVA: 0x8208A5C Offset: 0x8208A5C VA: 0x8208A5C
	|-KeyValuePair<Vector3, float>.get_Value
	|
	|-RVA: 0x8208BF8 Offset: 0x8208BF8 VA: 0x8208BF8
	|-KeyValuePair<Vector3, uint>.get_Value
	|
	|-RVA: 0x8208D94 Offset: 0x8208D94 VA: 0x8208D94
	|-KeyValuePair<Vector4, object>.get_Value
	|
	|-RVA: 0x82092C4 Offset: 0x82092C4 VA: 0x82092C4
	|-KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Value
	|
	|-RVA: 0x8209858 Offset: 0x8209858 VA: 0x8209858
	|-KeyValuePair<AdminAbuseChatHistoryFeed.LayoutKey, object>.get_Value
	|
	|-RVA: 0x8209A30 Offset: 0x8209A30 VA: 0x8209A30
	|-KeyValuePair<Regex.CachedCodeEntryKey, object>.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F9CF8 Offset: 0x81F9CF8 VA: 0x81F9CF8
	|-KeyValuePair<KeyValuePair<object, object>, int>.ToString
	|
	|-RVA: 0x81F9F10 Offset: 0x81F9F10 VA: 0x81F9F10
	|-KeyValuePair<KeyValuePair<object, object>, object>.ToString
	|
	|-RVA: 0x81FA050 Offset: 0x81FA050 VA: 0x81FA050
	|-KeyValuePair<KeyValuePair<uint, int>, bool>.ToString
	|
	|-RVA: 0x81FA20C Offset: 0x81FA20C VA: 0x81FA20C
	|-KeyValuePair<KeyValuePair<uint, int>, Int32Enum>.ToString
	|
	|-RVA: 0x81FA3D0 Offset: 0x81FA3D0 VA: 0x81FA3D0
	|-KeyValuePair<KeyValuePair<uint, int>, object>.ToString
	|
	|-RVA: 0x81FA520 Offset: 0x81FA520 VA: 0x81FA520
	|-KeyValuePair<KeyValuePair<uint, uint>, object>.ToString
	|
	|-RVA: 0x81FA670 Offset: 0x81FA670 VA: 0x81FA670
	|-KeyValuePair<Pair<uint, Int32Enum>, object>.ToString
	|
	|-RVA: 0x81FA820 Offset: 0x81FA820 VA: 0x81FA820
	|-KeyValuePair<Pair<uint, object>, object>.ToString
	|
	|-RVA: 0x81FA968 Offset: 0x81FA968 VA: 0x81FA968
	|-KeyValuePair<Pair<uint, uint>, object>.ToString
	|
	|-RVA: 0x81FAB14 Offset: 0x81FAB14 VA: 0x81FAB14
	|-KeyValuePair<ValueTuple<object, object>, object>.ToString
	|
	|-RVA: 0x81FAC5C Offset: 0x81FAC5C VA: 0x81FAC5C
	|-KeyValuePair<bool, object>.ToString
	|
	|-RVA: 0x81FADDC Offset: 0x81FADDC VA: 0x81FADDC
	|-KeyValuePair<Bounds, object>.ToString
	|
	|-RVA: 0x81FAEF4 Offset: 0x81FAEF4 VA: 0x81FAEF4
	|-KeyValuePair<byte, bool>.ToString
	|
	|-RVA: 0x81FB0B0 Offset: 0x81FB0B0 VA: 0x81FB0B0
	|-KeyValuePair<byte, byte>.ToString
	|
	|-RVA: 0x81FB2A4 Offset: 0x81FB2A4 VA: 0x81FB2A4
	|-KeyValuePair<byte, HMGPJFPFGNN>.ToString
	|
	|-RVA: 0x81FB430 Offset: 0x81FB430 VA: 0x81FB430
	|-KeyValuePair<byte, int>.ToString
	|
	|-RVA: 0x81FB5F4 Offset: 0x81FB5F4 VA: 0x81FB5F4
	|-KeyValuePair<byte, object>.ToString
	|
	|-RVA: 0x81FB73C Offset: 0x81FB73C VA: 0x81FB73C
	|-KeyValuePair<byte, uint>.ToString
	|
	|-RVA: 0x81FB8F8 Offset: 0x81FB8F8 VA: 0x81FB8F8
	|-KeyValuePair<byte, Vector2>.ToString
	|
	|-RVA: 0x81FBAAC Offset: 0x81FBAAC VA: 0x81FBAAC
	|-KeyValuePair<char, Int32Enum>.ToString
	|
	|-RVA: 0x81FBC98 Offset: 0x81FBC98 VA: 0x81FBC98
	|-KeyValuePair<HMGPJFPFGNN, bool>.ToString
	|
	|-RVA: 0x81FBE54 Offset: 0x81FBE54 VA: 0x81FBE54
	|-KeyValuePair<HMGPJFPFGNN, byte>.ToString
	|
	|-RVA: 0x81FC010 Offset: 0x81FC010 VA: 0x81FC010
	|-KeyValuePair<HMGPJFPFGNN, int>.ToString
	|
	|-RVA: 0x81FC1D4 Offset: 0x81FC1D4 VA: 0x81FC1D4
	|-KeyValuePair<HMGPJFPFGNN, object>.ToString
	|
	|-RVA: 0x81FC31C Offset: 0x81FC31C VA: 0x81FC31C
	|-KeyValuePair<HMGPJFPFGNN, float>.ToString
	|
	|-RVA: 0x81FC4D8 Offset: 0x81FC4D8 VA: 0x81FC4D8
	|-KeyValuePair<HMGPJFPFGNN, uint>.ToString
	|
	|-RVA: 0x81FC68C Offset: 0x81FC68C VA: 0x81FC68C
	|-KeyValuePair<HMGPJFPFGNN, ulong>.ToString
	|
	|-RVA: 0x81FC848 Offset: 0x81FC848 VA: 0x81FC848
	|-KeyValuePair<HMGPJFPFGNN, Vector2>.ToString
	|
	|-RVA: 0x81FCA0C Offset: 0x81FCA0C VA: 0x81FCA0C
	|-KeyValuePair<HMGPJFPFGNN, Vector3>.ToString
	|
	|-RVA: 0x81FCB90 Offset: 0x81FCB90 VA: 0x81FCB90
	|-KeyValuePair<HMGPJFPFGNN, HGLGCJPLLHH.MJDOPGJPFFE>.ToString
	|
	|-RVA: 0x81FCD24 Offset: 0x81FCD24 VA: 0x81FCD24
	|-KeyValuePair<short, object>.ToString
	|
	|-RVA: 0x81FCE6C Offset: 0x81FCE6C VA: 0x81FCE6C
	|-KeyValuePair<int, KeyValuePair<int, int>>.ToString
	|
	|-RVA: 0x81FD028 Offset: 0x81FD028 VA: 0x81FD028
	|-KeyValuePair<int, Nullable<bool>>.ToString
	|
	|-RVA: 0x81FD1FC Offset: 0x81FD1FC VA: 0x81FD1FC
	|-KeyValuePair<int, Nullable<Vector3>>.ToString
	|
	|-RVA: 0x81FD3B0 Offset: 0x81FD3B0 VA: 0x81FD3B0
	|-KeyValuePair<int, bool>.ToString
	|
	|-RVA: 0x81FD5A4 Offset: 0x81FD5A4 VA: 0x81FD5A4
	|-KeyValuePair<int, Bounds>.ToString
	|
	|-RVA: 0x81FD740 Offset: 0x81FD740 VA: 0x81FD740
	|-KeyValuePair<int, Color>.ToString
	|
	|-RVA: 0x81FD8EC Offset: 0x81FD8EC VA: 0x81FD8EC
	|-KeyValuePair<int, Color32>.ToString
	|
	|-RVA: 0x81FDAE0 Offset: 0x81FDAE0 VA: 0x81FDAE0
	|-KeyValuePair<int, HMGPJFPFGNN>.ToString
	|
	|-RVA: 0x81FDC6C Offset: 0x81FDC6C VA: 0x81FDC6C
	|-KeyValuePair<int, short>.ToString
	|
	|-RVA: 0x81FDE20 Offset: 0x81FDE20 VA: 0x81FDE20
	|-KeyValuePair<int, int>.ToString
	|
	|-RVA: 0x81FDFDC Offset: 0x81FDFDC VA: 0x81FDFDC
	|-KeyValuePair<int, long>.ToString
	|
	|-RVA: 0x81FE1F0 Offset: 0x81FE1F0 VA: 0x81FE1F0
	|-KeyValuePair<int, Matrix4x4>.ToString
	|
	|-RVA: 0x81FE38C Offset: 0x81FE38C VA: 0x81FE38C
	|-KeyValuePair<int, object>.ToString
	|
	|-RVA: 0x81FE4E4 Offset: 0x81FE4E4 VA: 0x81FE4E4
	|-KeyValuePair<int, Quaternion>.ToString
	|
	|-RVA: 0x81FE6B0 Offset: 0x81FE6B0 VA: 0x81FE6B0
	|-KeyValuePair<int, RenderInstancedDataLayout>.ToString
	|
	|-RVA: 0x81FE85C Offset: 0x81FE85C VA: 0x81FE85C
	|-KeyValuePair<int, ResourceID>.ToString
	|
	|-RVA: 0x81FEA18 Offset: 0x81FEA18 VA: 0x81FEA18
	|-KeyValuePair<int, float>.ToString
	|
	|-RVA: 0x81FEBD4 Offset: 0x81FEBD4 VA: 0x81FEBD4
	|-KeyValuePair<int, ushort>.ToString
	|
	|-RVA: 0x81FED88 Offset: 0x81FED88 VA: 0x81FED88
	|-KeyValuePair<int, uint>.ToString
	|
	|-RVA: 0x81FEF44 Offset: 0x81FEF44 VA: 0x81FEF44
	|-KeyValuePair<int, ulong>.ToString
	|
	|-RVA: 0x81FF100 Offset: 0x81FF100 VA: 0x81FF100
	|-KeyValuePair<int, Vector2>.ToString
	|
	|-RVA: 0x81FF2C4 Offset: 0x81FF2C4 VA: 0x81FF2C4
	|-KeyValuePair<int, Vector3>.ToString
	|
	|-RVA: 0x81FF460 Offset: 0x81FF460 VA: 0x81FF460
	|-KeyValuePair<int, Vector4>.ToString
	|
	|-RVA: 0x81FF60C Offset: 0x81FF60C VA: 0x81FF60C
	|-KeyValuePair<Int32Enum, int>.ToString
	|
	|-RVA: 0x81FF7C0 Offset: 0x81FF7C0 VA: 0x81FF7C0
	|-KeyValuePair<Int32Enum, Int32Enum>.ToString
	|
	|-RVA: 0x81FF984 Offset: 0x81FF984 VA: 0x81FF984
	|-KeyValuePair<Int32Enum, object>.ToString
	|
	|-RVA: 0x81FFAC4 Offset: 0x81FFAC4 VA: 0x81FFAC4
	|-KeyValuePair<Int32Enum, uint>.ToString
	|
	|-RVA: 0x81FFC78 Offset: 0x81FFC78 VA: 0x81FFC78
	|-KeyValuePair<long, GCHandle>.ToString
	|
	|-RVA: 0x81FFE34 Offset: 0x81FFE34 VA: 0x81FFE34
	|-KeyValuePair<long, int>.ToString
	|
	|-RVA: 0x81FFFE8 Offset: 0x81FFFE8 VA: 0x81FFFE8
	|-KeyValuePair<long, long>.ToString
	|
	|-RVA: 0x82001AC Offset: 0x82001AC VA: 0x82001AC
	|-KeyValuePair<long, object>.ToString
	|
	|-RVA: 0x82002F4 Offset: 0x82002F4 VA: 0x82002F4
	|-KeyValuePair<long, uint>.ToString
	|
	|-RVA: 0x82004B0 Offset: 0x82004B0 VA: 0x82004B0
	|-KeyValuePair<IntPtr, int>.ToString
	|
	|-RVA: 0x8200674 Offset: 0x8200674 VA: 0x8200674
	|-KeyValuePair<IntPtr, object>.ToString
	|
	|-RVA: 0x8200834 Offset: 0x8200834 VA: 0x8200834
	|-KeyValuePair<object, KeyValuePair<ResourceID, object>>.ToString
	|
	|-RVA: 0x8200A04 Offset: 0x8200A04 VA: 0x8200A04
	|-KeyValuePair<object, ArrayMetadata>.ToString
	|
	|-RVA: 0x8200BD4 Offset: 0x8200BD4 VA: 0x8200BD4
	|-KeyValuePair<object, ArrayMetadata>.ToString
	|
	|-RVA: 0x8200D78 Offset: 0x8200D78 VA: 0x8200D78
	|-KeyValuePair<object, bool>.ToString
	|
	|-RVA: 0x8200F68 Offset: 0x8200F68 VA: 0x8200F68
	|-KeyValuePair<object, Bounds>.ToString
	|
	|-RVA: 0x820113C Offset: 0x820113C VA: 0x820113C
	|-KeyValuePair<object, Color>.ToString
	|
	|-RVA: 0x82012E0 Offset: 0x82012E0 VA: 0x82012E0
	|-KeyValuePair<object, Color32>.ToString
	|
	|-RVA: 0x820149C Offset: 0x820149C VA: 0x820149C
	|-KeyValuePair<object, double>.ToString
	|
	|-RVA: 0x8201648 Offset: 0x8201648 VA: 0x8201648
	|-KeyValuePair<object, short>.ToString
	|
	|-RVA: 0x82017F4 Offset: 0x82017F4 VA: 0x82017F4
	|-KeyValuePair<object, int>.ToString
	|
	|-RVA: 0x82019A0 Offset: 0x82019A0 VA: 0x82019A0
	|-KeyValuePair<object, Int32Enum>.ToString
	|
	|-RVA: 0x8201B4C Offset: 0x8201B4C VA: 0x8201B4C
	|-KeyValuePair<object, long>.ToString
	|
	|-RVA: 0x8201CF8 Offset: 0x8201CF8 VA: 0x8201CF8
	|-KeyValuePair<object, IntPtr>.ToString
	|
	|-RVA: 0x8201EB0 Offset: 0x8201EB0 VA: 0x8201EB0
	|-KeyValuePair<object, object>.ToString
	|
	|-RVA: 0x8202040 Offset: 0x8202040 VA: 0x8202040
	|-KeyValuePair<object, ObjectMetadata>.ToString
	|
	|-RVA: 0x8202220 Offset: 0x8202220 VA: 0x8202220
	|-KeyValuePair<object, ObjectMetadata>.ToString
	|
	|-RVA: 0x82023CC Offset: 0x82023CC VA: 0x82023CC
	|-KeyValuePair<object, Playable>.ToString
	|
	|-RVA: 0x82025C4 Offset: 0x82025C4 VA: 0x82025C4
	|-KeyValuePair<object, PropertyMetadata>.ToString
	|
	|-RVA: 0x82027A4 Offset: 0x82027A4 VA: 0x82027A4
	|-KeyValuePair<object, PropertyMetadata>.ToString
	|
	|-RVA: 0x8202978 Offset: 0x8202978 VA: 0x8202978
	|-KeyValuePair<object, Rect>.ToString
	|
	|-RVA: 0x8202B1C Offset: 0x8202B1C VA: 0x8202B1C
	|-KeyValuePair<object, ResourceID>.ToString
	|
	|-RVA: 0x8202CF4 Offset: 0x8202CF4 VA: 0x8202CF4
	|-KeyValuePair<object, ResourceLocator>.ToString
	|
	|-RVA: 0x8202EA8 Offset: 0x8202EA8 VA: 0x8202EA8
	|-KeyValuePair<object, float>.ToString
	|
	|-RVA: 0x8203054 Offset: 0x8203054 VA: 0x8203054
	|-KeyValuePair<object, uint>.ToString
	|
	|-RVA: 0x8203200 Offset: 0x8203200 VA: 0x8203200
	|-KeyValuePair<object, UInt32Enum>.ToString
	|
	|-RVA: 0x82033AC Offset: 0x82033AC VA: 0x82033AC
	|-KeyValuePair<object, ulong>.ToString
	|
	|-RVA: 0x8203598 Offset: 0x8203598 VA: 0x8203598
	|-KeyValuePair<object, Vector3>.ToString
	|
	|-RVA: 0x820376C Offset: 0x820376C VA: 0x820376C
	|-KeyValuePair<object, Vector4>.ToString
	|
	|-RVA: 0x820393C Offset: 0x820393C VA: 0x820393C
	|-KeyValuePair<object, GrassSystem.GrassInstSimInfo>.ToString
	|
	|-RVA: 0x8203B24 Offset: 0x8203B24 VA: 0x8203B24
	|-KeyValuePair<object, ParticleSystem.MinMaxCurve>.ToString
	|
	|-RVA: 0x8203CFC Offset: 0x8203CFC VA: 0x8203CFC
	|-KeyValuePair<object, UGCAvatarMaterialOverride.DefaultMaterialSnapshot>.ToString
	|
	|-RVA: 0x8203E64 Offset: 0x8203E64 VA: 0x8203E64
	|-KeyValuePair<PlayableGraph, int>.ToString
	|
	|-RVA: 0x8204018 Offset: 0x8204018 VA: 0x8204018
	|-KeyValuePair<ResourceID, bool>.ToString
	|
	|-RVA: 0x82041CC Offset: 0x82041CC VA: 0x82041CC
	|-KeyValuePair<ResourceID, int>.ToString
	|
	|-RVA: 0x8204390 Offset: 0x8204390 VA: 0x8204390
	|-KeyValuePair<ResourceID, object>.ToString
	|
	|-RVA: 0x82044D0 Offset: 0x82044D0 VA: 0x82044D0
	|-KeyValuePair<ResourceID, ResourceID>.ToString
	|
	|-RVA: 0x820468C Offset: 0x820468C VA: 0x820468C
	|-KeyValuePair<ResourceID, float>.ToString
	|
	|-RVA: 0x8204840 Offset: 0x8204840 VA: 0x8204840
	|-KeyValuePair<ResourceID, uint>.ToString
	|
	|-RVA: 0x82049FC Offset: 0x82049FC VA: 0x82049FC
	|-KeyValuePair<float, object>.ToString
	|
	|-RVA: 0x8204BA8 Offset: 0x8204BA8 VA: 0x8204BA8
	|-KeyValuePair<StringSlice, object>.ToString
	|
	|-RVA: 0x8204CF0 Offset: 0x8204CF0 VA: 0x8204CF0
	|-KeyValuePair<TerrainTileCoord, object>.ToString
	|
	|-RVA: 0x8204E38 Offset: 0x8204E38 VA: 0x8204E38
	|-KeyValuePair<ushort, bool>.ToString
	|
	|-RVA: 0x8204FFC Offset: 0x8204FFC VA: 0x8204FFC
	|-KeyValuePair<ushort, object>.ToString
	|
	|-RVA: 0x8205144 Offset: 0x8205144 VA: 0x8205144
	|-KeyValuePair<ushort, float>.ToString
	|
	|-RVA: 0x8205318 Offset: 0x8205318 VA: 0x8205318
	|-KeyValuePair<uint, KeyValuePair<int, object>>.ToString
	|
	|-RVA: 0x82054E4 Offset: 0x82054E4 VA: 0x82054E4
	|-KeyValuePair<uint, KeyValuePair<object, uint>>.ToString
	|
	|-RVA: 0x8205698 Offset: 0x8205698 VA: 0x8205698
	|-KeyValuePair<uint, Nullable<bool>>.ToString
	|
	|-RVA: 0x8205854 Offset: 0x8205854 VA: 0x8205854
	|-KeyValuePair<uint, bool>.ToString
	|
	|-RVA: 0x8205A10 Offset: 0x8205A10 VA: 0x8205A10
	|-KeyValuePair<uint, byte>.ToString
	|
	|-RVA: 0x8205BCC Offset: 0x8205BCC VA: 0x8205BCC
	|-KeyValuePair<uint, char>.ToString
	|
	|-RVA: 0x8205DC0 Offset: 0x8205DC0 VA: 0x8205DC0
	|-KeyValuePair<uint, HMGPJFPFGNN>.ToString
	|
	|-RVA: 0x8205F44 Offset: 0x8205F44 VA: 0x8205F44
	|-KeyValuePair<uint, int>.ToString
	|
	|-RVA: 0x8206100 Offset: 0x8206100 VA: 0x8206100
	|-KeyValuePair<uint, long>.ToString
	|
	|-RVA: 0x82062C4 Offset: 0x82062C4 VA: 0x82062C4
	|-KeyValuePair<uint, object>.ToString
	|
	|-RVA: 0x8206404 Offset: 0x8206404 VA: 0x8206404
	|-KeyValuePair<uint, ResourceID>.ToString
	|
	|-RVA: 0x82065C0 Offset: 0x82065C0 VA: 0x82065C0
	|-KeyValuePair<uint, float>.ToString
	|
	|-RVA: 0x820677C Offset: 0x820677C VA: 0x820677C
	|-KeyValuePair<uint, ushort>.ToString
	|
	|-RVA: 0x8206930 Offset: 0x8206930 VA: 0x8206930
	|-KeyValuePair<uint, uint>.ToString
	|
	|-RVA: 0x8206AEC Offset: 0x8206AEC VA: 0x8206AEC
	|-KeyValuePair<uint, ulong>.ToString
	|
	|-RVA: 0x8206CA8 Offset: 0x8206CA8 VA: 0x8206CA8
	|-KeyValuePair<uint, Vector2>.ToString
	|
	|-RVA: 0x8206E6C Offset: 0x8206E6C VA: 0x8206E6C
	|-KeyValuePair<uint, Vector3>.ToString
	|
	|-RVA: 0x8207008 Offset: 0x8207008 VA: 0x8207008
	|-KeyValuePair<uint, Vector4>.ToString
	|
	|-RVA: 0x82071F4 Offset: 0x82071F4 VA: 0x82071F4
	|-KeyValuePair<uint, IngameQuickChatV2Manager.PendingMarkVoiceData>.ToString
	|
	|-RVA: 0x8207380 Offset: 0x8207380 VA: 0x8207380
	|-KeyValuePair<uint, UINIP26SYSStarBoardController.BoardSound>.ToString
	|
	|-RVA: 0x8207554 Offset: 0x8207554 VA: 0x8207554
	|-KeyValuePair<ulong, KeyValuePair<object, object>>.ToString
	|
	|-RVA: 0x8207708 Offset: 0x8207708 VA: 0x8207708
	|-KeyValuePair<ulong, bool>.ToString
	|
	|-RVA: 0x82078C4 Offset: 0x82078C4 VA: 0x82078C4
	|-KeyValuePair<ulong, byte>.ToString
	|
	|-RVA: 0x8207AB8 Offset: 0x8207AB8 VA: 0x8207AB8
	|-KeyValuePair<ulong, HMGPJFPFGNN>.ToString
	|
	|-RVA: 0x8207C44 Offset: 0x8207C44 VA: 0x8207C44
	|-KeyValuePair<ulong, int>.ToString
	|
	|-RVA: 0x8207DF8 Offset: 0x8207DF8 VA: 0x8207DF8
	|-KeyValuePair<ulong, long>.ToString
	|
	|-RVA: 0x8207FBC Offset: 0x8207FBC VA: 0x8207FBC
	|-KeyValuePair<ulong, object>.ToString
	|
	|-RVA: 0x8208104 Offset: 0x8208104 VA: 0x8208104
	|-KeyValuePair<ulong, float>.ToString
	|
	|-RVA: 0x82082C0 Offset: 0x82082C0 VA: 0x82082C0
	|-KeyValuePair<ulong, uint>.ToString
	|
	|-RVA: 0x8208474 Offset: 0x8208474 VA: 0x8208474
	|-KeyValuePair<ulong, ulong>.ToString
	|
	|-RVA: 0x8208630 Offset: 0x8208630 VA: 0x8208630
	|-KeyValuePair<Vector2Int, bool>.ToString
	|
	|-RVA: 0x82087F4 Offset: 0x82087F4 VA: 0x82087F4
	|-KeyValuePair<Vector2Int, object>.ToString
	|
	|-RVA: 0x820894C Offset: 0x820894C VA: 0x820894C
	|-KeyValuePair<Vector3, object>.ToString
	|
	|-RVA: 0x8208A6C Offset: 0x8208A6C VA: 0x8208A6C
	|-KeyValuePair<Vector3, float>.ToString
	|
	|-RVA: 0x8208C08 Offset: 0x8208C08 VA: 0x8208C08
	|-KeyValuePair<Vector3, uint>.ToString
	|
	|-RVA: 0x8208DA4 Offset: 0x8208DA4 VA: 0x8208DA4
	|-KeyValuePair<Vector4, object>.ToString
	|
	|-RVA: 0x820947C Offset: 0x820947C VA: 0x820947C
	|-KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	|
	|-RVA: 0x8209868 Offset: 0x8209868 VA: 0x8209868
	|-KeyValuePair<AdminAbuseChatHistoryFeed.LayoutKey, object>.ToString
	|
	|-RVA: 0x8209A40 Offset: 0x8209A40 VA: 0x8209A40
	|-KeyValuePair<Regex.CachedCodeEntryKey, object>.ToString
	*/
}
