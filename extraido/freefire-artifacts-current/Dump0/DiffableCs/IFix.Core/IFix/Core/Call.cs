// Dll : IFix.Core.dll
// Namespace: IFix.Core
public struct Call // TypeDefIndex: 43936
{

	// Fields
	internal Value* argumentBase; // 0x0
	internal Value* evaluationStackBase; // 0x8
	internal object[] managedStack; // 0x10
	internal Value* currentTop; // 0x18
	internal Value** topWriteBack; // 0x20

	// Methods

	// RVA: 0x87E9358 Offset: 0x87E9358 VA: 0x87E9358
	public static Call Begin() { }

	// RVA: 0x87ED680 Offset: 0x87ED680 VA: 0x87ED680
	internal static Call BeginForStack(ThreadStackInfo stack) { }

	// RVA: 0x87ED6F8 Offset: 0x87ED6F8 VA: 0x87ED6F8
	public void PushBoolean(bool b) { }

	// RVA: 0x87E94E8 Offset: 0x87E94E8 VA: 0x87E94E8
	public bool GetBoolean(int offset = 0) { }

	// RVA: 0x87ED764 Offset: 0x87ED764 VA: 0x87ED764
	public void PushByte(byte b) { }

	// RVA: 0x87ED7C4 Offset: 0x87ED7C4 VA: 0x87ED7C4
	public byte GetByte(int offset = 0) { }

	// RVA: 0x87ED80C Offset: 0x87ED80C VA: 0x87ED80C
	public void PushSByte(sbyte sb) { }

	// RVA: 0x87ED84C Offset: 0x87ED84C VA: 0x87ED84C
	public sbyte GetSByte(int offset = 0) { }

	// RVA: 0x87ED894 Offset: 0x87ED894 VA: 0x87ED894
	public void PushInt16(short s) { }

	// RVA: 0x87ED8D4 Offset: 0x87ED8D4 VA: 0x87ED8D4
	public short GetInt16(int offset = 0) { }

	// RVA: 0x87ED91C Offset: 0x87ED91C VA: 0x87ED91C
	public void PushChar(char c) { }

	// RVA: 0x87ED95C Offset: 0x87ED95C VA: 0x87ED95C
	public char GetChar(int offset = 0) { }

	// RVA: 0x87ED9A4 Offset: 0x87ED9A4 VA: 0x87ED9A4
	public void PushUInt16(ushort us) { }

	// RVA: 0x87ED9E4 Offset: 0x87ED9E4 VA: 0x87ED9E4
	public ushort GetUInt16(int offset = 0) { }

	// RVA: 0x87ED784 Offset: 0x87ED784 VA: 0x87ED784
	public void PushInt32(int i) { }

	// RVA: 0x87E95B4 Offset: 0x87E95B4 VA: 0x87E95B4
	public int GetInt32(int offset = 0) { }

	// RVA: 0x87EDA70 Offset: 0x87EDA70 VA: 0x87EDA70
	public void PushUInt32(uint ui) { }

	// RVA: 0x87EDAB0 Offset: 0x87EDAB0 VA: 0x87EDAB0
	public uint GetUInt32(int offset = 0) { }

	// RVA: 0x87EDAF8 Offset: 0x87EDAF8 VA: 0x87EDAF8
	public void PushInt64(long i) { }

	// RVA: 0x87EDB48 Offset: 0x87EDB48 VA: 0x87EDB48
	public long GetInt64(int offset = 0) { }

	// RVA: 0x87EDB90 Offset: 0x87EDB90 VA: 0x87EDB90
	public void PushUInt64(ulong i) { }

	// RVA: 0x87EDBE0 Offset: 0x87EDBE0 VA: 0x87EDBE0
	public ulong GetUInt64(int offset = 0) { }

	// RVA: 0x87EDC28 Offset: 0x87EDC28 VA: 0x87EDC28
	public void PushSingle(float f) { }

	// RVA: 0x87EDC78 Offset: 0x87EDC78 VA: 0x87EDC78
	public float GetSingle(int offset = 0) { }

	// RVA: 0x87EDCC0 Offset: 0x87EDCC0 VA: 0x87EDCC0
	public void PushDouble(double d) { }

	// RVA: 0x87EDD10 Offset: 0x87EDD10 VA: 0x87EDD10
	public double GetDouble(int offset = 0) { }

	// RVA: 0x87EDD58 Offset: 0x87EDD58 VA: 0x87EDD58
	public void PushIntPtr(IntPtr i) { }

	// RVA: 0x87EDDF8 Offset: 0x87EDDF8 VA: 0x87EDDF8
	public IntPtr GetIntPtr(int offset = 0) { }

	// RVA: 0x87E9438 Offset: 0x87E9438 VA: 0x87E9438
	public void PushObject(object o) { }

	// RVA: 0x87EDE88 Offset: 0x87EDE88 VA: 0x87EDE88
	public void PushValueType(object o) { }

	// RVA: 0x87EDF40 Offset: 0x87EDF40 VA: 0x87EDF40
	public object GetObject(int offset = 0) { }

	// RVA: -1 Offset: -1
	public T GetAsType<T>(int offset = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E0F54 Offset: 0x78E0F54 VA: 0x78E0F54
	|-Call.GetAsType<CSVAsyncDataMap.Enumerator<uint, object>>
	|
	|-RVA: 0x78E1044 Offset: 0x78E1044 VA: 0x78E1044
	|-Call.GetAsType<KeyValuePair<byte, uint>>
	|
	|-RVA: 0x78E1124 Offset: 0x78E1124 VA: 0x78E1124
	|-Call.GetAsType<KeyValuePair<IntPtr, int>>
	|
	|-RVA: 0x78E1208 Offset: 0x78E1208 VA: 0x78E1208
	|-Call.GetAsType<KeyValuePair<object, object>>
	|
	|-RVA: 0x78E12EC Offset: 0x78E12EC VA: 0x78E12EC
	|-Call.GetAsType<Nullable<bool>>
	|
	|-RVA: 0x78E13C8 Offset: 0x78E13C8 VA: 0x78E13C8
	|-Call.GetAsType<Nullable<Bounds>>
	|
	|-RVA: 0x78E14E4 Offset: 0x78E14E4 VA: 0x78E14E4
	|-Call.GetAsType<Nullable<Color>>
	|
	|-RVA: 0x78E1600 Offset: 0x78E1600 VA: 0x78E1600
	|-Call.GetAsType<Nullable<DateTime>>
	|
	|-RVA: 0x78E170C Offset: 0x78E170C VA: 0x78E170C
	|-Call.GetAsType<Nullable<DateTimeOffset>>
	|
	|-RVA: 0x78E17F0 Offset: 0x78E17F0 VA: 0x78E17F0
	|-Call.GetAsType<Nullable<int>>
	|
	|-RVA: 0x78E18FC Offset: 0x78E18FC VA: 0x78E18FC
	|-Call.GetAsType<Nullable<Int32Enum>>
	|
	|-RVA: 0x78E1A08 Offset: 0x78E1A08 VA: 0x78E1A08
	|-Call.GetAsType<Nullable<long>>
	|
	|-RVA: 0x78E1B14 Offset: 0x78E1B14 VA: 0x78E1B14
	|-Call.GetAsType<Nullable<float>>
	|
	|-RVA: 0x78E1C20 Offset: 0x78E1C20 VA: 0x78E1C20
	|-Call.GetAsType<Nullable<uint>>
	|
	|-RVA: 0x78E1D2C Offset: 0x78E1D2C VA: 0x78E1D2C
	|-Call.GetAsType<Nullable<Vector2>>
	|
	|-RVA: 0x78E1E50 Offset: 0x78E1E50 VA: 0x78E1E50
	|-Call.GetAsType<Nullable<Vector3>>
	|
	|-RVA: 0x78E1F5C Offset: 0x78E1F5C VA: 0x78E1F5C
	|-Call.GetAsType<Nullable<Vector4>>
	|
	|-RVA: 0x78E2078 Offset: 0x78E2078 VA: 0x78E2078
	|-Call.GetAsType<Pair<uint, object>>
	|
	|-RVA: 0x78E215C Offset: 0x78E215C VA: 0x78E215C
	|-Call.GetAsType<Pair<uint, uint>>
	|
	|-RVA: 0x78E223C Offset: 0x78E223C VA: 0x78E223C
	|-Call.GetAsType<Tuple2<bool, bool>>
	|
	|-RVA: 0x78E231C Offset: 0x78E231C VA: 0x78E231C
	|-Call.GetAsType<Tuple2<bool, ulong>>
	|
	|-RVA: 0x78E2400 Offset: 0x78E2400 VA: 0x78E2400
	|-Call.GetAsType<Tuple2<int, bool>>
	|
	|-RVA: 0x78E24E0 Offset: 0x78E24E0 VA: 0x78E24E0
	|-Call.GetAsType<Tuple2<long, bool>>
	|
	|-RVA: 0x78E25C4 Offset: 0x78E25C4 VA: 0x78E25C4
	|-Call.GetAsType<Tuple2<object, bool>>
	|
	|-RVA: 0x78E26A8 Offset: 0x78E26A8 VA: 0x78E26A8
	|-Call.GetAsType<Tuple2<object, int>>
	|
	|-RVA: 0x78E278C Offset: 0x78E278C VA: 0x78E278C
	|-Call.GetAsType<Tuple2<Quaternion, bool>>
	|
	|-RVA: 0x78E287C Offset: 0x78E287C VA: 0x78E287C
	|-Call.GetAsType<Tuple2<float, bool>>
	|
	|-RVA: 0x78E295C Offset: 0x78E295C VA: 0x78E295C
	|-Call.GetAsType<Tuple2<Vector2, bool>>
	|
	|-RVA: 0x78E2A58 Offset: 0x78E2A58 VA: 0x78E2A58
	|-Call.GetAsType<Tuple2<Vector3, bool>>
	|
	|-RVA: 0x78E2B3C Offset: 0x78E2B3C VA: 0x78E2B3C
	|-Call.GetAsType<Tuple<object, uint, object>>
	|
	|-RVA: 0x78E2C2C Offset: 0x78E2C2C VA: 0x78E2C2C
	|-Call.GetAsType<ABHKOFHDAHM>
	|
	|-RVA: 0x78E2D1C Offset: 0x78E2D1C VA: 0x78E2D1C
	|-Call.GetAsType<AnimationID>
	|
	|-RVA: 0x78E2DFC Offset: 0x78E2DFC VA: 0x78E2DFC
	|-Call.GetAsType<Bounds>
	|
	|-RVA: 0x78E2EEC Offset: 0x78E2EEC VA: 0x78E2EEC
	|-Call.GetAsType<CKPLHKHCOHA>
	|
	|-RVA: 0x78E2FDC Offset: 0x78E2FDC VA: 0x78E2FDC
	|-Call.GetAsType<CPDMBDFPHML>
	|
	|-RVA: 0x78E30CC Offset: 0x78E30CC VA: 0x78E30CC
	|-Call.GetAsType<Color>
	|
	|-RVA: 0x78E31B0 Offset: 0x78E31B0 VA: 0x78E31B0
	|-Call.GetAsType<Color32>
	|
	|-RVA: 0x78E3290 Offset: 0x78E3290 VA: 0x78E3290
	|-Call.GetAsType<CombineScreenshotData>
	|
	|-RVA: 0x78E3370 Offset: 0x78E3370 VA: 0x78E3370
	|-Call.GetAsType<CustomWeaponParams>
	|
	|-RVA: 0x78E3480 Offset: 0x78E3480 VA: 0x78E3480
	|-Call.GetAsType<DBOHKFGAMLF>
	|
	|-RVA: 0x78E3578 Offset: 0x78E3578 VA: 0x78E3578
	|-Call.GetAsType<DateTime>
	|
	|-RVA: 0x78E3658 Offset: 0x78E3658 VA: 0x78E3658
	|-Call.GetAsType<DateTimeOffset>
	|
	|-RVA: 0x78E373C Offset: 0x78E373C VA: 0x78E373C
	|-Call.GetAsType<Decimal>
	|
	|-RVA: 0x78E3820 Offset: 0x78E3820 VA: 0x78E3820
	|-Call.GetAsType<EntityIndex>
	|
	|-RVA: 0x78E3904 Offset: 0x78E3904 VA: 0x78E3904
	|-Call.GetAsType<EntityInfo>
	|
	|-RVA: 0x78E39F4 Offset: 0x78E39F4 VA: 0x78E39F4
	|-Call.GetAsType<EvoGunPrivilegeArcContext>
	|
	|-RVA: 0x78E3AE4 Offset: 0x78E3AE4 VA: 0x78E3AE4
	|-Call.GetAsType<ExactNumber>
	|
	|-RVA: 0x78E3BC8 Offset: 0x78E3BC8 VA: 0x78E3BC8
	|-Call.GetAsType<FOBIGIBBABL>
	|
	|-RVA: 0x78E3CC0 Offset: 0x78E3CC0 VA: 0x78E3CC0
	|-Call.GetAsType<GameModeBanKey>
	|
	|-RVA: 0x78E3DA0 Offset: 0x78E3DA0 VA: 0x78E3DA0
	|-Call.GetAsType<HIBFJMNHGBJ>
	|
	|-RVA: 0x78E3E90 Offset: 0x78E3E90 VA: 0x78E3E90
	|-Call.GetAsType<HMGPJFPFGNN>
	|
	|-RVA: 0x78E3F80 Offset: 0x78E3F80 VA: 0x78E3F80
	|-Call.GetAsType<HippoCrisisDragOperationResult>
	|
	|-RVA: 0x78E4070 Offset: 0x78E4070 VA: 0x78E4070
	|-Call.GetAsType<HippoCrisisDragSourceInfo>
	|
	|-RVA: 0x78E4160 Offset: 0x78E4160 VA: 0x78E4160
	|-Call.GetAsType<HsvColor>
	|
	|-RVA: 0x78E4244 Offset: 0x78E4244 VA: 0x78E4244
	|-Call.GetAsType<IEENLDJGIML>
	|
	|-RVA: 0x78E4324 Offset: 0x78E4324 VA: 0x78E4324
	|-Call.GetAsType<KDBounds>
	|
	|-RVA: 0x78E4414 Offset: 0x78E4414 VA: 0x78E4414
	|-Call.GetAsType<KGNPKNKGOPF>
	|
	|-RVA: 0x78E4514 Offset: 0x78E4514 VA: 0x78E4514
	|-Call.GetAsType<LatestRankInfo>
	|
	|-RVA: 0x78E45FC Offset: 0x78E45FC VA: 0x78E45FC
	|-Call.GetAsType<LeaderBoardTitleShowingParams>
	|
	|-RVA: 0x78E46F4 Offset: 0x78E46F4 VA: 0x78E46F4
	|-Call.GetAsType<MEPCKBHEGLC>
	|
	|-RVA: 0x78E47E0 Offset: 0x78E47E0 VA: 0x78E47E0
	|-Call.GetAsType<MOANDLNFJLM>
	|
	|-RVA: 0x78E48D0 Offset: 0x78E48D0 VA: 0x78E48D0
	|-Call.GetAsType<Matrix4x4>
	|
	|-RVA: 0x78E49C0 Offset: 0x78E49C0 VA: 0x78E49C0
	|-Call.GetAsType<NHMHOBLNLBN>
	|
	|-RVA: 0x78E4AB0 Offset: 0x78E4AB0 VA: 0x78E4AB0
	|-Call.GetAsType<NMKKGNMIJEJ>
	|
	|-RVA: 0x78E4B9C Offset: 0x78E4B9C VA: 0x78E4B9C
	|-Call.GetAsType<NPGKLIBNPJI>
	|
	|-RVA: 0x78E4C94 Offset: 0x78E4C94 VA: 0x78E4C94
	|-Call.GetAsType<OJAGNJIPKKN>
	|
	|-RVA: 0x78E4D94 Offset: 0x78E4D94 VA: 0x78E4D94
	|-Call.GetAsType<OONPOOBGJNF>
	|
	|-RVA: 0x78E4EA4 Offset: 0x78E4EA4 VA: 0x78E4EA4
	|-Call.GetAsType<object>
	|
	|-RVA: 0x78E4F8C Offset: 0x78E4F8C VA: 0x78E4F8C
	|-Call.GetAsType<OverrideExportReport>
	|
	|-RVA: 0x78E506C Offset: 0x78E506C VA: 0x78E506C
	|-Call.GetAsType<Pcm16Frame>
	|
	|-RVA: 0x78E515C Offset: 0x78E515C VA: 0x78E515C
	|-Call.GetAsType<PetConfigInfo>
	|
	|-RVA: 0x78E5254 Offset: 0x78E5254 VA: 0x78E5254
	|-Call.GetAsType<Playable>
	|
	|-RVA: 0x78E5338 Offset: 0x78E5338 VA: 0x78E5338
	|-Call.GetAsType<PlayableGraph>
	|
	|-RVA: 0x78E541C Offset: 0x78E541C VA: 0x78E541C
	|-Call.GetAsType<PreviewShowAvatarParams>
	|
	|-RVA: 0x78E551C Offset: 0x78E551C VA: 0x78E551C
	|-Call.GetAsType<PreviewShowItemParams>
	|
	|-RVA: 0x78E5618 Offset: 0x78E5618 VA: 0x78E5618
	|-Call.GetAsType<PrivilegeKey>
	|
	|-RVA: 0x78E56F8 Offset: 0x78E56F8 VA: 0x78E56F8
	|-Call.GetAsType<Quaternion>
	|
	|-RVA: 0x78E57DC Offset: 0x78E57DC VA: 0x78E57DC
	|-Call.GetAsType<RSAParameters>
	|
	|-RVA: 0x78E58CC Offset: 0x78E58CC VA: 0x78E58CC
	|-Call.GetAsType<Ray>
	|
	|-RVA: 0x78E59BC Offset: 0x78E59BC VA: 0x78E59BC
	|-Call.GetAsType<RaycastHit>
	|
	|-RVA: 0x78E5AAC Offset: 0x78E5AAC VA: 0x78E5AAC
	|-Call.GetAsType<Rect>
	|
	|-RVA: 0x78E5B90 Offset: 0x78E5B90 VA: 0x78E5B90
	|-Call.GetAsType<ReplayCamState>
	|
	|-RVA: 0x78E5C80 Offset: 0x78E5C80 VA: 0x78E5C80
	|-Call.GetAsType<ResourceID>
	|
	|-RVA: 0x78E5D60 Offset: 0x78E5D60 VA: 0x78E5D60
	|-Call.GetAsType<TeamTotalStats>
	|
	|-RVA: 0x78E5E50 Offset: 0x78E5E50 VA: 0x78E5E50
	|-Call.GetAsType<TimeSpan>
	|
	|-RVA: 0x78E5F30 Offset: 0x78E5F30 VA: 0x78E5F30
	|-Call.GetAsType<TypeInfo>
	|
	|-RVA: 0x78E6010 Offset: 0x78E6010 VA: 0x78E6010
	|-Call.GetAsType<UGCGameDataCreatorTrace>
	|
	|-RVA: 0x78E6100 Offset: 0x78E6100 VA: 0x78E6100
	|-Call.GetAsType<UGCReusableEntityPoolKey>
	|
	|-RVA: 0x78E61E4 Offset: 0x78E61E4 VA: 0x78E61E4
	|-Call.GetAsType<UInt128>
	|
	|-RVA: 0x78E62C8 Offset: 0x78E62C8 VA: 0x78E62C8
	|-Call.GetAsType<Vector2>
	|
	|-RVA: 0x78E63A8 Offset: 0x78E63A8 VA: 0x78E63A8
	|-Call.GetAsType<Vector2Int>
	|
	|-RVA: 0x78E6488 Offset: 0x78E6488 VA: 0x78E6488
	|-Call.GetAsType<Vector3>
	|
	|-RVA: 0x78E656C Offset: 0x78E656C VA: 0x78E656C
	|-Call.GetAsType<Vector3Int>
	|
	|-RVA: 0x78E6668 Offset: 0x78E6668 VA: 0x78E6668
	|-Call.GetAsType<Vector4>
	|
	|-RVA: 0x78E674C Offset: 0x78E674C VA: 0x78E674C
	|-Call.GetAsType<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x78E6874 Offset: 0x78E6874 VA: 0x78E6874
	|-Call.GetAsType<AdminAbuseChatHistoryFeed.LayoutKey>
	|
	|-RVA: 0x78E6994 Offset: 0x78E6994 VA: 0x78E6994
	|-Call.GetAsType<AdminAbuseChatHistoryFeed.StableKey>
	|
	|-RVA: 0x78E6A78 Offset: 0x78E6A78 VA: 0x78E6A78
	|-Call.GetAsType<ExactNumber.BinaryBuffer>
	|
	|-RVA: 0x78E6B80 Offset: 0x78E6B80 VA: 0x78E6B80
	|-Call.GetAsType<ExactNumber.Wide>
	|
	|-RVA: 0x78E6C64 Offset: 0x78E6C64 VA: 0x78E6C64
	|-Call.GetAsType<GPSManager.LocationPermissionSnapshot>
	|
	|-RVA: 0x78E6D48 Offset: 0x78E6D48 VA: 0x78E6D48
	|-Call.GetAsType<GlobalShaderWarmupManager.ShaderWarmupState>
	|
	|-RVA: 0x78E6E30 Offset: 0x78E6E30 VA: 0x78E6E30
	|-Call.GetAsType<HGDGHGAGLMP.IGJNGNENDCL>
	|
	|-RVA: 0x78E6F14 Offset: 0x78E6F14 VA: 0x78E6F14
	|-Call.GetAsType<LevelProjectile.EJGDMMFDIOC>
	|
	|-RVA: 0x78E7024 Offset: 0x78E7024 VA: 0x78E7024
	|-Call.GetAsType<MHCJPPCFDGM.GHPBNCHELGE>
	|
	|-RVA: 0x78E7134 Offset: 0x78E7134 VA: 0x78E7134
	|-Call.GetAsType<ParticleSystem.MinMaxCurve>
	|
	|-RVA: 0x78E721C Offset: 0x78E721C VA: 0x78E721C
	|-Call.GetAsType<Player.DCOMLFDLHPO>
	|
	|-RVA: 0x78E730C Offset: 0x78E730C VA: 0x78E730C
	|-Call.GetAsType<Player.DLKANKDOOGB>
	|
	|-RVA: 0x78E73F4 Offset: 0x78E73F4 VA: 0x78E73F4
	|-Call.GetAsType<Player.GHGGJEBFBGP>
	|
	|-RVA: 0x78E74E4 Offset: 0x78E74E4 VA: 0x78E74E4
	|-Call.GetAsType<Player.MPHEGMEDPAI>
	|
	|-RVA: 0x78E75DC Offset: 0x78E75DC VA: 0x78E75DC
	|-Call.GetAsType<Player.NHNPBDJMBEC>
	|
	|-RVA: 0x78E76CC Offset: 0x78E76CC VA: 0x78E76CC
	|-Call.GetAsType<Player.NMODMHBLNCH>
	|
	|-RVA: 0x78E77BC Offset: 0x78E77BC VA: 0x78E77BC
	|-Call.GetAsType<QRCodeMgr.StreamingMemoryStats>
	|
	|-RVA: 0x78E789C Offset: 0x78E789C VA: 0x78E789C
	|-Call.GetAsType<SA_GPFlagSpawnPoint.DGOOBPHJBFB>
	|
	|-RVA: 0x78E798C Offset: 0x78E798C VA: 0x78E798C
	|-Call.GetAsType<SA_GPFlagSpawnPoint.LANMMAPHLFB>
	|
	|-RVA: 0x78E7A7C Offset: 0x78E7A7C VA: 0x78E7A7C
	|-Call.GetAsType<SparkPetDisplaySettings.DuoShareSideSettings>
	|
	|-RVA: 0x78E7B6C Offset: 0x78E7B6C VA: 0x78E7B6C
	|-Call.GetAsType<SparkPetPositionHelper.SparkPetScreenOffsets>
	|
	|-RVA: 0x78E7C50 Offset: 0x78E7C50 VA: 0x78E7C50
	|-Call.GetAsType<UGCAssetProviderStore.IndexFileCandidate>
	|
	|-RVA: 0x78E7D40 Offset: 0x78E7D40 VA: 0x78E7D40
	|-Call.GetAsType<UGCSerializer.VersionControlFileFieldInfo>
	|
	|-RVA: 0x78E7E30 Offset: 0x78E7E30 VA: 0x78E7E30
	|-Call.GetAsType<UIActivityOperationCdnController.OperationCdnGo>
	|
	|-RVA: 0x78E7F38 Offset: 0x78E7F38 VA: 0x78E7F38
	|-Call.GetAsType<UIAdminAbuseChatHistoryItemController.FontEnvironment>
	|
	|-RVA: 0x78E8028 Offset: 0x78E8028 VA: 0x78E8028
	|-Call.GetAsType<UIAdminAbuseChatHistoryItemController.LayoutEnvironment>
	|
	|-RVA: 0x78E8138 Offset: 0x78E8138 VA: 0x78E8138
	|-Call.GetAsType<UIAntiHackLiveSettingController.LiveProtectSettingSnapshot>
	|
	|-RVA: 0x78E8228 Offset: 0x78E8228 VA: 0x78E8228
	|-Call.GetAsType<UIBigEvent_CustomCardReceiveWndController.ProfileInfoShowStatusData>
	|
	|-RVA: 0x78E8310 Offset: 0x78E8310 VA: 0x78E8310
	|-Call.GetAsType<UIDrawShopBuyBtnBaseController.DiscountDisplayInfo>
	|
	|-RVA: 0x78E8400 Offset: 0x78E8400 VA: 0x78E8400
	|-Call.GetAsType<UIFlashStoreNavigation.UICommonGuideData>
	|
	|-RVA: 0x78E84F8 Offset: 0x78E84F8 VA: 0x78E84F8
	|-Call.GetAsType<UIHUDUGC_DevDebugController.UGCGSConnectInfo>
	|
	|-RVA: 0x78E85E8 Offset: 0x78E85E8 VA: 0x78E85E8
	|-Call.GetAsType<UIHudItemRequsetBtnController.ResolvedObjectMark>
	|
	|-RVA: 0x78E86D8 Offset: 0x78E86D8 VA: 0x78E86D8
	|-Call.GetAsType<UIHudOBCountController.LikeDisplayData>
	|
	|-RVA: 0x78E87BC Offset: 0x78E87BC VA: 0x78E87BC
	|-Call.GetAsType<UIHudSceneEditSkyBoxPanelController.FloatRange>
	|
	|-RVA: 0x78E889C Offset: 0x78E889C VA: 0x78E889C
	|-Call.GetAsType<UIHudSkillShowPanelController.DetectiveScanReadBarState>
	|
	|-RVA: 0x78E8984 Offset: 0x78E8984 VA: 0x78E8984
	|-Call.GetAsType<UIHyperBookContentNavigationController.HyperBookContentNavigationData>
	|
	|-RVA: 0x78E8A80 Offset: 0x78E8A80 VA: 0x78E8A80
	|-Call.GetAsType<UIModelBigEventTemplate.LabelEffect>
	|
	|-RVA: 0x78E8B68 Offset: 0x78E8B68 VA: 0x78E8B68
	|-Call.GetAsType<UIModelBigEventTemplate.LabelGradient>
	|
	|-RVA: 0x78E8C58 Offset: 0x78E8C58 VA: 0x78E8C58
	|-Call.GetAsType<UIModelDrawShop.UnlimitedDiscountResult>
	|
	|-RVA: 0x78E8D48 Offset: 0x78E8D48 VA: 0x78E8D48
	|-Call.GetAsType<UIModelDrawShop.UnlimitedMixedPurchaseResult>
	|
	|-RVA: 0x78E8E38 Offset: 0x78E8E38 VA: 0x78E8E38
	|-Call.GetAsType<UIModelGroup.NewbieRecruitCalcResult>
	|
	|-RVA: 0x78E8F34 Offset: 0x78E8F34 VA: 0x78E8F34
	|-Call.GetAsType<UIModelIchis.IchisDiscountResult>
	|
	|-RVA: 0x78E9024 Offset: 0x78E9024 VA: 0x78E9024
	|-Call.GetAsType<UIMysteryShopLuckyTaskController.ContainerVisualState>
	|
	|-RVA: 0x78E9114 Offset: 0x78E9114 VA: 0x78E9114
	|-Call.GetAsType<UINIP26SYSStarBoardSim.FlightTune>
	|
	|-RVA: 0x78E920C Offset: 0x78E920C VA: 0x78E920C
	|-Call.GetAsType<UINIP26SYSStarPickSimulator.HitPopup>
	|
	|-RVA: 0x78E9308 Offset: 0x78E9308 VA: 0x78E9308
	|-Call.GetAsType<UIUGCHudWidgetAttributeTransformController.TransformData>
	|
	|-RVA: 0x78E93F8 Offset: 0x78E93F8 VA: 0x78E93F8
	|-Call.GetAsType<UIUnBlockOtherHudScript.DepthEntry>
	|
	|-RVA: 0x78E94F0 Offset: 0x78E94F0 VA: 0x78E94F0
	|-Call.GetAsType<Utils.CompareOperand>
	|
	|-RVA: 0x78E95E8 Offset: 0x78E95E8 VA: 0x78E95E8
	|-Call.GetAsType<LevelForceField.HLLJBFLMINA.FNIGKLHMFBG>
	*/

	// RVA: 0x87EBBBC Offset: 0x87EBBBC VA: 0x87EBBBC
	public void PushObjectAsResult(object obj, Type type) { }

	// RVA: 0x87EE040 Offset: 0x87EE040 VA: 0x87EE040
	public void PushRef(int offset) { }

	// RVA: 0x87EBAF4 Offset: 0x87EBAF4 VA: 0x87EBAF4
	public void UpdateReference(int offset, object obj, VirtualMachine virtualMachine, Type type) { }
}
