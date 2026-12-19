// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
public static class RuntimeHelpers // TypeDefIndex: 40946
{

	// Properties
	public static int OffsetToStringData { get; }

	// Methods

	// RVA: 0x8A5E7BC Offset: 0x8A5E7BC VA: 0x8A5E7BC
	private static void InitializeArray(Array array, IntPtr fldHandle) { }

	// RVA: 0x8A5E7C0 Offset: 0x8A5E7C0 VA: 0x8A5E7C0
	public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle) { }

	// RVA: 0x8A5A68C Offset: 0x8A5A68C VA: 0x8A5A68C
	public static int get_OffsetToStringData() { }

	// RVA: 0x8A5E834 Offset: 0x8A5E834 VA: 0x8A5E834
	public static int GetHashCode(object o) { }

	// RVA: 0x8A5E83C Offset: 0x8A5E83C VA: 0x8A5E83C
	private static void RunClassConstructor(IntPtr type) { }

	// RVA: 0x8A5E840 Offset: 0x8A5E840 VA: 0x8A5E840
	public static void RunClassConstructor(RuntimeTypeHandle type) { }

	// RVA: 0x8A5E8CC Offset: 0x8A5E8CC VA: 0x8A5E8CC
	private static bool SufficientExecutionStack() { }

	// RVA: 0x8A5E8D0 Offset: 0x8A5E8D0 VA: 0x8A5E8D0
	public static bool TryEnsureSufficientExecutionStack() { }

	[ReliabilityContract]
	// RVA: 0x8A5E8D4 Offset: 0x8A5E8D4 VA: 0x8A5E8D4
	public static void PrepareConstrainedRegions() { }

	// RVA: -1 Offset: -1
	public static bool IsReferenceOrContainsReferences<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7999884 Offset: 0x7999884 VA: 0x7999884
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ArraySegment<byte>>
	|
	|-RVA: 0x7999A2C Offset: 0x7999A2C VA: 0x7999A2C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<IntervalTree.Entry<object>>
	|
	|-RVA: 0x7999BD4 Offset: 0x7999BD4 VA: 0x7999BD4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<Bounds, object>>
	|
	|-RVA: 0x7999D7C Offset: 0x7999D7C VA: 0x7999D7C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<byte, uint>>
	|
	|-RVA: 0x7999F24 Offset: 0x7999F24 VA: 0x7999F24
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<HMGPJFPFGNN, object>>
	|
	|-RVA: 0x799A0CC Offset: 0x799A0CC VA: 0x799A0CC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, bool>>
	|
	|-RVA: 0x799A274 Offset: 0x799A274 VA: 0x799A274
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, short>>
	|
	|-RVA: 0x799A41C Offset: 0x799A41C VA: 0x799A41C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, int>>
	|
	|-RVA: 0x799A5C4 Offset: 0x799A5C4 VA: 0x799A5C4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, object>>
	|
	|-RVA: 0x799A76C Offset: 0x799A76C VA: 0x799A76C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, ResourceID>>
	|
	|-RVA: 0x799A914 Offset: 0x799A914 VA: 0x799A914
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<int, uint>>
	|
	|-RVA: 0x799AABC Offset: 0x799AABC VA: 0x799AABC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<long, object>>
	|
	|-RVA: 0x799AC64 Offset: 0x799AC64 VA: 0x799AC64
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<IntPtr, int>>
	|
	|-RVA: 0x799AE0C Offset: 0x799AE0C VA: 0x799AE0C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<object, bool>>
	|
	|-RVA: 0x799AFB4 Offset: 0x799AFB4 VA: 0x799AFB4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<object, int>>
	|
	|-RVA: 0x799B15C Offset: 0x799B15C VA: 0x799B15C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<object, long>>
	|
	|-RVA: 0x799B304 Offset: 0x799B304 VA: 0x799B304
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<object, object>>
	|
	|-RVA: 0x799B4AC Offset: 0x799B4AC VA: 0x799B4AC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<object, uint>>
	|
	|-RVA: 0x799B654 Offset: 0x799B654 VA: 0x799B654
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<ResourceID, object>>
	|
	|-RVA: 0x799B7FC Offset: 0x799B7FC VA: 0x799B7FC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<float, object>>
	|
	|-RVA: 0x799B9A4 Offset: 0x799B9A4 VA: 0x799B9A4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<uint, bool>>
	|
	|-RVA: 0x799BB4C Offset: 0x799BB4C VA: 0x799BB4C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<uint, int>>
	|
	|-RVA: 0x799BCF4 Offset: 0x799BCF4 VA: 0x799BCF4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<uint, object>>
	|
	|-RVA: 0x799BE9C Offset: 0x799BE9C VA: 0x799BE9C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<uint, uint>>
	|
	|-RVA: 0x799C044 Offset: 0x799C044 VA: 0x799C044
	|-RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<Vector3, float>>
	|
	|-RVA: 0x799C1EC Offset: 0x799C1EC VA: 0x799C1EC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Nullable<bool>>
	|
	|-RVA: 0x799C394 Offset: 0x799C394 VA: 0x799C394
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Nullable<Vector3>>
	|
	|-RVA: 0x799C53C Offset: 0x799C53C VA: 0x799C53C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Pair<uint, Int32Enum>>
	|
	|-RVA: 0x799C6E4 Offset: 0x799C6E4 VA: 0x799C6E4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Pair<uint, object>>
	|
	|-RVA: 0x799C88C Offset: 0x799C88C VA: 0x799C88C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Pair<uint, uint>>
	|
	|-RVA: 0x799CA34 Offset: 0x799CA34 VA: 0x799CA34
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<object, object>>
	|
	|-RVA: 0x799CBDC Offset: 0x799CBDC VA: 0x799CBDC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<object, object, float>>
	|
	|-RVA: 0x799CD84 Offset: 0x799CD84 VA: 0x799CD84
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AnimatorClipInfo>
	|
	|-RVA: 0x799CF2C Offset: 0x799CF2C VA: 0x799CF2C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AnimatorClipInfoEx>
	|
	|-RVA: 0x799D0D4 Offset: 0x799D0D4 VA: 0x799D0D4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ArrayMetadata>
	|
	|-RVA: 0x799D27C Offset: 0x799D27C VA: 0x799D27C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ArrayMetadata>
	|
	|-RVA: 0x799D424 Offset: 0x799D424 VA: 0x799D424
	|-RuntimeHelpers.IsReferenceOrContainsReferences<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x799D5CC Offset: 0x799D5CC VA: 0x799D5CC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<BoneWeight>
	|
	|-RVA: 0x799D774 Offset: 0x799D774 VA: 0x799D774
	|-RuntimeHelpers.IsReferenceOrContainsReferences<BoneWeight1>
	|
	|-RVA: 0x799D91C Offset: 0x799D91C VA: 0x799D91C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<BoneWeight2>
	|
	|-RVA: 0x799DAC4 Offset: 0x799DAC4 VA: 0x799DAC4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<bool>
	|
	|-RVA: 0x799DC6C Offset: 0x799DC6C VA: 0x799DC6C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Bounds>
	|
	|-RVA: 0x799DE14 Offset: 0x799DE14 VA: 0x799DE14
	|-RuntimeHelpers.IsReferenceOrContainsReferences<byte>
	|
	|-RVA: 0x799DFBC Offset: 0x799DFBC VA: 0x799DFBC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<char>
	|
	|-RVA: 0x799E164 Offset: 0x799E164 VA: 0x799E164
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Color>
	|
	|-RVA: 0x799E30C Offset: 0x799E30C VA: 0x799E30C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Color32>
	|
	|-RVA: 0x799E4B4 Offset: 0x799E4B4 VA: 0x799E4B4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<CombineInstance>
	|
	|-RVA: 0x799E65C Offset: 0x799E65C VA: 0x799E65C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ConstraintSource>
	|
	|-RVA: 0x799E804 Offset: 0x799E804 VA: 0x799E804
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ContactPairHeader>
	|
	|-RVA: 0x799E9AC Offset: 0x799E9AC VA: 0x799E9AC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<CullingSplit>
	|
	|-RVA: 0x799EB54 Offset: 0x799EB54 VA: 0x799EB54
	|-RuntimeHelpers.IsReferenceOrContainsReferences<double>
	|
	|-RVA: 0x799ECFC Offset: 0x799ECFC VA: 0x799ECFC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<EntityInfo>
	|
	|-RVA: 0x799EEA4 Offset: 0x799EEA4 VA: 0x799EEA4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<FCoroutine>
	|
	|-RVA: 0x799F04C Offset: 0x799F04C VA: 0x799F04C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Frame>
	|
	|-RVA: 0x799F1F4 Offset: 0x799F1F4 VA: 0x799F1F4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<GCHandle>
	|
	|-RVA: 0x799F39C Offset: 0x799F39C VA: 0x799F39C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<HMGPJFPFGNN>
	|
	|-RVA: 0x799F544 Offset: 0x799F544 VA: 0x799F544
	|-RuntimeHelpers.IsReferenceOrContainsReferences<short>
	|
	|-RVA: 0x799F6EC Offset: 0x799F6EC VA: 0x799F6EC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<int>
	|
	|-RVA: 0x799F894 Offset: 0x799F894 VA: 0x799F894
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Int32Enum>
	|
	|-RVA: 0x799FA3C Offset: 0x799FA3C VA: 0x799FA3C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<long>
	|
	|-RVA: 0x799FBE4 Offset: 0x799FBE4 VA: 0x799FBE4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<IntPtr>
	|
	|-RVA: 0x799FD8C Offset: 0x799FD8C VA: 0x799FD8C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<IntervalNode>
	|
	|-RVA: 0x799FF34 Offset: 0x799FF34 VA: 0x799FF34
	|-RuntimeHelpers.IsReferenceOrContainsReferences<IntervalTreeNode>
	|
	|-RVA: 0x79A00DC Offset: 0x79A00DC VA: 0x79A00DC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<LightDataGI>
	|
	|-RVA: 0x79A0284 Offset: 0x79A0284 VA: 0x79A0284
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Matrix4x4>
	|
	|-RVA: 0x79A042C Offset: 0x79A042C VA: 0x79A042C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ModifiableContactPair>
	|
	|-RVA: 0x79A05D4 Offset: 0x79A05D4 VA: 0x79A05D4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<object>
	|
	|-RVA: 0x79A077C Offset: 0x79A077C VA: 0x79A077C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ObjectMetadata>
	|
	|-RVA: 0x79A0924 Offset: 0x79A0924 VA: 0x79A0924
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ObjectMetadata>
	|
	|-RVA: 0x79A0ACC Offset: 0x79A0ACC VA: 0x79A0ACC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Plane>
	|
	|-RVA: 0x79A0C74 Offset: 0x79A0C74 VA: 0x79A0C74
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Playable>
	|
	|-RVA: 0x79A0E1C Offset: 0x79A0E1C VA: 0x79A0E1C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<PlayableBinding>
	|
	|-RVA: 0x79A0FC4 Offset: 0x79A0FC4 VA: 0x79A0FC4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<PlayableGraph>
	|
	|-RVA: 0x79A116C Offset: 0x79A116C VA: 0x79A116C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<PropertyMetadata>
	|
	|-RVA: 0x79A1314 Offset: 0x79A1314 VA: 0x79A1314
	|-RuntimeHelpers.IsReferenceOrContainsReferences<PropertyMetadata>
	|
	|-RVA: 0x79A14BC Offset: 0x79A14BC VA: 0x79A14BC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Quaternion>
	|
	|-RVA: 0x79A1664 Offset: 0x79A1664 VA: 0x79A1664
	|-RuntimeHelpers.IsReferenceOrContainsReferences<RaycastHit>
	|
	|-RVA: 0x79A180C Offset: 0x79A180C VA: 0x79A180C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<RaycastHit2D>
	|
	|-RVA: 0x79A19B4 Offset: 0x79A19B4 VA: 0x79A19B4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Rect>
	|
	|-RVA: 0x79A1B5C Offset: 0x79A1B5C VA: 0x79A1B5C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<RenderInstancedDataLayout>
	|
	|-RVA: 0x79A1D04 Offset: 0x79A1D04 VA: 0x79A1D04
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ResourceID>
	|
	|-RVA: 0x79A1EAC Offset: 0x79A1EAC VA: 0x79A1EAC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ResourceLocator>
	|
	|-RVA: 0x79A2054 Offset: 0x79A2054 VA: 0x79A2054
	|-RuntimeHelpers.IsReferenceOrContainsReferences<sbyte>
	|
	|-RVA: 0x79A21FC Offset: 0x79A21FC VA: 0x79A21FC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Scene>
	|
	|-RVA: 0x79A23A4 Offset: 0x79A23A4 VA: 0x79A23A4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<float>
	|
	|-RVA: 0x79A254C Offset: 0x79A254C VA: 0x79A254C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<SphericalHarmonicsL2>
	|
	|-RVA: 0x79A26F4 Offset: 0x79A26F4 VA: 0x79A26F4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<StringSlice>
	|
	|-RVA: 0x79A289C Offset: 0x79A289C VA: 0x79A289C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<SubMeshDescriptor>
	|
	|-RVA: 0x79A2A44 Offset: 0x79A2A44 VA: 0x79A2A44
	|-RuntimeHelpers.IsReferenceOrContainsReferences<TerrainTileCoord>
	|
	|-RVA: 0x79A2BEC Offset: 0x79A2BEC VA: 0x79A2BEC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UGCBytecodeInstruction>
	|
	|-RVA: 0x79A2D94 Offset: 0x79A2D94 VA: 0x79A2D94
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIVertex>
	|
	|-RVA: 0x79A2F3C Offset: 0x79A2F3C VA: 0x79A2F3C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UInt128>
	|
	|-RVA: 0x79A30E4 Offset: 0x79A30E4 VA: 0x79A30E4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ushort>
	|
	|-RVA: 0x79A328C Offset: 0x79A328C VA: 0x79A328C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<uint>
	|
	|-RVA: 0x79A3434 Offset: 0x79A3434 VA: 0x79A3434
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UInt32Enum>
	|
	|-RVA: 0x79A35DC Offset: 0x79A35DC VA: 0x79A35DC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ulong>
	|
	|-RVA: 0x79A3784 Offset: 0x79A3784 VA: 0x79A3784
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Vector2>
	|
	|-RVA: 0x79A392C Offset: 0x79A392C VA: 0x79A392C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Vector2Int>
	|
	|-RVA: 0x79A3AD4 Offset: 0x79A3AD4 VA: 0x79A3AD4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Vector3>
	|
	|-RVA: 0x79A3C7C Offset: 0x79A3C7C VA: 0x79A3C7C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Vector4>
	|
	|-RVA: 0x79A3E24 Offset: 0x79A3E24 VA: 0x79A3E24
	|-RuntimeHelpers.IsReferenceOrContainsReferences<VertexAttributeDescriptor>
	|
	|-RVA: 0x79A3FCC Offset: 0x79A3FCC VA: 0x79A3FCC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x79A4174 Offset: 0x79A4174 VA: 0x79A4174
	|-RuntimeHelpers.IsReferenceOrContainsReferences<jvalue>
	|
	|-RVA: 0x79A431C Offset: 0x79A431C VA: 0x79A431C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AFDNBPBJHOH.GEIKFMLBKKG>
	|
	|-RVA: 0x79A44C4 Offset: 0x79A44C4 VA: 0x79A44C4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AdminAbuseChatHistoryFeed.LayoutKey>
	|
	|-RVA: 0x79A466C Offset: 0x79A466C VA: 0x79A466C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AdminAbuseChatHistoryFeed.RenderedRow>
	|
	|-RVA: 0x79A4814 Offset: 0x79A4814 VA: 0x79A4814
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AdminAbuseChatHistoryFeed.StableKey>
	|
	|-RVA: 0x79A49BC Offset: 0x79A49BC VA: 0x79A49BC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<AnimationOutputWeightProcessor.WeightInfo>
	|
	|-RVA: 0x79A4B64 Offset: 0x79A4B64 VA: 0x79A4B64
	|-RuntimeHelpers.IsReferenceOrContainsReferences<BeforeRenderHelper.OrderBlock>
	|
	|-RVA: 0x79A4D0C Offset: 0x79A4D0C VA: 0x79A4D0C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<EIMAALJNGEE.OGFAFDHKNNM>
	|
	|-RVA: 0x79A4EB4 Offset: 0x79A4EB4 VA: 0x79A4EB4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<GrassSystem.GrassBufferInfo>
	|
	|-RVA: 0x79A505C Offset: 0x79A505C VA: 0x79A505C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<GrassSystem.GrassInstSimInfo>
	|
	|-RVA: 0x79A5204 Offset: 0x79A5204 VA: 0x79A5204
	|-RuntimeHelpers.IsReferenceOrContainsReferences<HGLGCJPLLHH.MJDOPGJPFFE>
	|
	|-RVA: 0x79A53AC Offset: 0x79A53AC VA: 0x79A53AC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<IngameQuickChatV2Manager.PendingMarkVoiceData>
	|
	|-RVA: 0x79A5554 Offset: 0x79A5554 VA: 0x79A5554
	|-RuntimeHelpers.IsReferenceOrContainsReferences<LevelAirdrop.IFMCJJLPJIF>
	|
	|-RVA: 0x79A56FC Offset: 0x79A56FC VA: 0x79A56FC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<LightmapStorage.RendererInfo>
	|
	|-RVA: 0x79A58A4 Offset: 0x79A58A4 VA: 0x79A58A4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<MeteorEffectController.MeteorShowerTime>
	|
	|-RVA: 0x79A5A4C Offset: 0x79A5A4C VA: 0x79A5A4C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ParticleSystem.MinMaxCurve>
	|
	|-RVA: 0x79A5BF4 Offset: 0x79A5BF4 VA: 0x79A5BF4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<ParticleSystem.Particle>
	|
	|-RVA: 0x79A5D9C Offset: 0x79A5D9C VA: 0x79A5D9C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Player.MHCOMBHKKMK>
	|
	|-RVA: 0x79A5F44 Offset: 0x79A5F44 VA: 0x79A5F44
	|-RuntimeHelpers.IsReferenceOrContainsReferences<PlayerAudioComponent.LACMABJNPLK>
	|
	|-RVA: 0x79A60EC Offset: 0x79A60EC VA: 0x79A60EC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<Regex.CachedCodeEntryKey>
	|
	|-RVA: 0x79A6294 Offset: 0x79A6294 VA: 0x79A6294
	|-RuntimeHelpers.IsReferenceOrContainsReferences<RegexCharClass.SingleRange>
	|
	|-RVA: 0x79A643C Offset: 0x79A643C VA: 0x79A643C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x79A65E4 Offset: 0x79A65E4 VA: 0x79A65E4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<SkinnedMeshCombiner.HotVertexNoTangent>
	|
	|-RVA: 0x79A678C Offset: 0x79A678C VA: 0x79A678C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<TimeNotificationBehaviour.NotificationEntry>
	|
	|-RVA: 0x79A6934 Offset: 0x79A6934 VA: 0x79A6934
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UGCAssetProviderStore.IndexFileCandidate>
	|
	|-RVA: 0x79A6ADC Offset: 0x79A6ADC VA: 0x79A6ADC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UGCAvatarMaterialOverride.DefaultMaterialSnapshot>
	|
	|-RVA: 0x79A6C84 Offset: 0x79A6C84 VA: 0x79A6C84
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UGCEditorManager.ExportPendingCallback>
	|
	|-RVA: 0x79A6E2C Offset: 0x79A6E2C VA: 0x79A6E2C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UGCReusableEntityPoolContext.AcquireRequest>
	|
	|-RVA: 0x79A6FD4 Offset: 0x79A6FD4 VA: 0x79A6FD4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIAnniversary10CollectionRingProgressHelper.MaskWindow>
	|
	|-RVA: 0x79A717C Offset: 0x79A717C VA: 0x79A717C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIFlashStoreNavigation.UICommonGuideData>
	|
	|-RVA: 0x79A7324 Offset: 0x79A7324 VA: 0x79A7324
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIHudNameEnemyController.DamageLabelRequest>
	|
	|-RVA: 0x79A74CC Offset: 0x79A74CC VA: 0x79A74CC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIHudOBCountController.LikeDisplayData>
	|
	|-RVA: 0x79A7674 Offset: 0x79A7674 VA: 0x79A7674
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIHudSkillShowPanelController.DetectiveScanReadBarState>
	|
	|-RVA: 0x79A781C Offset: 0x79A781C VA: 0x79A781C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIInGameScene.ItemMarkOverlapEntry>
	|
	|-RVA: 0x79A79C4 Offset: 0x79A79C4 VA: 0x79A79C4
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIModelAdminAbuse.PlayerStateBuff>
	|
	|-RVA: 0x79A7B6C Offset: 0x79A7B6C VA: 0x79A7B6C
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UINIP26SYSStarBoardController.BoardSound>
	|
	|-RVA: 0x79A7D14 Offset: 0x79A7D14 VA: 0x79A7D14
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UIPanel.NativeDrawCallRange>
	|
	|-RVA: 0x79A7EBC Offset: 0x79A7EBC VA: 0x79A7EBC
	|-RuntimeHelpers.IsReferenceOrContainsReferences<UnitySynchronizationContext.WorkRequest>
	|
	|-RVA: 0x79A8064 Offset: 0x79A8064 VA: 0x79A8064
	|-RuntimeHelpers.IsReferenceOrContainsReferences<EventLogger.EventFPS_RuntimeData.JankTime>
	*/
}
