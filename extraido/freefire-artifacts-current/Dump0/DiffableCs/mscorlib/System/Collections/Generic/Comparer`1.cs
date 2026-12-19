// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[TypeDependency("System.Collections.Generic.ObjectComparer`1")]
[Serializable]
public abstract class Comparer<T> : IComparer, IComparer<T> // TypeDefIndex: 41396
{

	// Fields
	private static Comparer<T> defaultComparer; // 0x0

	// Properties
	public static Comparer<T> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static Comparer<T> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85141A0 Offset: 0x85141A0 VA: 0x85141A0
	|-Comparer<ArraySegment<byte>>.get_Default
	|
	|-RVA: 0x8514BD4 Offset: 0x8514BD4 VA: 0x8514BD4
	|-Comparer<IntervalTree.Entry<object>>.get_Default
	|
	|-RVA: 0x8515654 Offset: 0x8515654 VA: 0x8515654
	|-Comparer<KeyValuePair<Bounds, object>>.get_Default
	|
	|-RVA: 0x85160B4 Offset: 0x85160B4 VA: 0x85160B4
	|-Comparer<KeyValuePair<byte, uint>>.get_Default
	|
	|-RVA: 0x8516AE0 Offset: 0x8516AE0 VA: 0x8516AE0
	|-Comparer<KeyValuePair<HMGPJFPFGNN, object>>.get_Default
	|
	|-RVA: 0x8517540 Offset: 0x8517540 VA: 0x8517540
	|-Comparer<KeyValuePair<int, bool>>.get_Default
	|
	|-RVA: 0x8517F6C Offset: 0x8517F6C VA: 0x8517F6C
	|-Comparer<KeyValuePair<int, short>>.get_Default
	|
	|-RVA: 0x8518998 Offset: 0x8518998 VA: 0x8518998
	|-Comparer<KeyValuePair<int, int>>.get_Default
	|
	|-RVA: 0x85193C4 Offset: 0x85193C4 VA: 0x85193C4
	|-Comparer<KeyValuePair<int, object>>.get_Default
	|
	|-RVA: 0x8519DF8 Offset: 0x8519DF8 VA: 0x8519DF8
	|-Comparer<KeyValuePair<int, uint>>.get_Default
	|
	|-RVA: 0x851A824 Offset: 0x851A824 VA: 0x851A824
	|-Comparer<KeyValuePair<long, object>>.get_Default
	|
	|-RVA: 0x851B258 Offset: 0x851B258 VA: 0x851B258
	|-Comparer<KeyValuePair<object, bool>>.get_Default
	|
	|-RVA: 0x851BC8C Offset: 0x851BC8C VA: 0x851BC8C
	|-Comparer<KeyValuePair<object, int>>.get_Default
	|
	|-RVA: 0x851C6C0 Offset: 0x851C6C0 VA: 0x851C6C0
	|-Comparer<KeyValuePair<object, long>>.get_Default
	|
	|-RVA: 0x851D0F4 Offset: 0x851D0F4 VA: 0x851D0F4
	|-Comparer<KeyValuePair<object, object>>.get_Default
	|
	|-RVA: 0x851DB28 Offset: 0x851DB28 VA: 0x851DB28
	|-Comparer<KeyValuePair<ResourceID, object>>.get_Default
	|
	|-RVA: 0x851E55C Offset: 0x851E55C VA: 0x851E55C
	|-Comparer<KeyValuePair<float, object>>.get_Default
	|
	|-RVA: 0x851EF90 Offset: 0x851EF90 VA: 0x851EF90
	|-Comparer<KeyValuePair<uint, bool>>.get_Default
	|
	|-RVA: 0x851F9BC Offset: 0x851F9BC VA: 0x851F9BC
	|-Comparer<KeyValuePair<uint, int>>.get_Default
	|
	|-RVA: 0x85203E8 Offset: 0x85203E8 VA: 0x85203E8
	|-Comparer<KeyValuePair<uint, object>>.get_Default
	|
	|-RVA: 0x8520E1C Offset: 0x8520E1C VA: 0x8520E1C
	|-Comparer<KeyValuePair<uint, uint>>.get_Default
	|
	|-RVA: 0x8521848 Offset: 0x8521848 VA: 0x8521848
	|-Comparer<KeyValuePair<Vector3, float>>.get_Default
	|
	|-RVA: 0x85222A4 Offset: 0x85222A4 VA: 0x85222A4
	|-Comparer<ValueTuple<bool>>.get_Default
	|
	|-RVA: 0x8522CD0 Offset: 0x8522CD0 VA: 0x8522CD0
	|-Comparer<ValueTuple<object, object, float>>.get_Default
	|
	|-RVA: 0x8523750 Offset: 0x8523750 VA: 0x8523750
	|-Comparer<AnimatorClipInfo>.get_Default
	|
	|-RVA: 0x852417C Offset: 0x852417C VA: 0x852417C
	|-Comparer<AnimatorClipInfoEx>.get_Default
	|
	|-RVA: 0x8524BB8 Offset: 0x8524BB8 VA: 0x8524BB8
	|-Comparer<BoneWeight>.get_Default
	|
	|-RVA: 0x8525618 Offset: 0x8525618 VA: 0x8525618
	|-Comparer<bool>.get_Default
	|
	|-RVA: 0x8526044 Offset: 0x8526044 VA: 0x8526044
	|-Comparer<Bounds>.get_Default
	|
	|-RVA: 0x8526AC4 Offset: 0x8526AC4 VA: 0x8526AC4
	|-Comparer<byte>.get_Default
	|
	|-RVA: 0x85274F0 Offset: 0x85274F0 VA: 0x85274F0
	|-Comparer<char>.get_Default
	|
	|-RVA: 0x8527F1C Offset: 0x8527F1C VA: 0x8527F1C
	|-Comparer<Color>.get_Default
	|
	|-RVA: 0x8528978 Offset: 0x8528978 VA: 0x8528978
	|-Comparer<Color32>.get_Default
	|
	|-RVA: 0x85293A4 Offset: 0x85293A4 VA: 0x85293A4
	|-Comparer<CombineInstance>.get_Default
	|
	|-RVA: 0x8529E64 Offset: 0x8529E64 VA: 0x8529E64
	|-Comparer<ConstraintSource>.get_Default
	|
	|-RVA: 0x852A898 Offset: 0x852A898 VA: 0x852A898
	|-Comparer<DateTime>.get_Default
	|
	|-RVA: 0x852B2C4 Offset: 0x852B2C4 VA: 0x852B2C4
	|-Comparer<double>.get_Default
	|
	|-RVA: 0x852BD04 Offset: 0x852BD04 VA: 0x852BD04
	|-Comparer<EntityInfo>.get_Default
	|
	|-RVA: 0x852C784 Offset: 0x852C784 VA: 0x852C784
	|-Comparer<FCoroutine>.get_Default
	|
	|-RVA: 0x852D1B8 Offset: 0x852D1B8 VA: 0x852D1B8
	|-Comparer<Frame>.get_Default
	|
	|-RVA: 0x852DC18 Offset: 0x852DC18 VA: 0x852DC18
	|-Comparer<HMGPJFPFGNN>.get_Default
	|
	|-RVA: 0x852E698 Offset: 0x852E698 VA: 0x852E698
	|-Comparer<short>.get_Default
	|
	|-RVA: 0x852F0C4 Offset: 0x852F0C4 VA: 0x852F0C4
	|-Comparer<int>.get_Default
	|
	|-RVA: 0x852FAF0 Offset: 0x852FAF0 VA: 0x852FAF0
	|-Comparer<Int32Enum>.get_Default
	|
	|-RVA: 0x853051C Offset: 0x853051C VA: 0x853051C
	|-Comparer<long>.get_Default
	|
	|-RVA: 0x8530F48 Offset: 0x8530F48 VA: 0x8530F48
	|-Comparer<IntPtr>.get_Default
	|
	|-RVA: 0x8531974 Offset: 0x8531974 VA: 0x8531974
	|-Comparer<IntervalNode>.get_Default
	|
	|-RVA: 0x85323A8 Offset: 0x85323A8 VA: 0x85323A8
	|-Comparer<IntervalTreeNode>.get_Default
	|
	|-RVA: 0x8532E28 Offset: 0x8532E28 VA: 0x8532E28
	|-Comparer<Matrix4x4>.get_Default
	|
	|-RVA: 0x85338A8 Offset: 0x85338A8 VA: 0x85338A8
	|-Comparer<object>.get_Default
	|
	|-RVA: 0x85342BC Offset: 0x85342BC VA: 0x85342BC
	|-Comparer<Playable>.get_Default
	|
	|-RVA: 0x8534CF0 Offset: 0x8534CF0 VA: 0x8534CF0
	|-Comparer<PlayableBinding>.get_Default
	|
	|-RVA: 0x8535750 Offset: 0x8535750 VA: 0x8535750
	|-Comparer<PropertyMetadata>.get_Default
	|
	|-RVA: 0x85361D0 Offset: 0x85361D0 VA: 0x85361D0
	|-Comparer<PropertyMetadata>.get_Default
	|
	|-RVA: 0x8536C50 Offset: 0x8536C50 VA: 0x8536C50
	|-Comparer<Quaternion>.get_Default
	|
	|-RVA: 0x85376AC Offset: 0x85376AC VA: 0x85376AC
	|-Comparer<RaycastHit>.get_Default
	|
	|-RVA: 0x853812C Offset: 0x853812C VA: 0x853812C
	|-Comparer<RaycastHit2D>.get_Default
	|
	|-RVA: 0x8538BAC Offset: 0x8538BAC VA: 0x8538BAC
	|-Comparer<Rect>.get_Default
	|
	|-RVA: 0x8539608 Offset: 0x8539608 VA: 0x8539608
	|-Comparer<ResourceID>.get_Default
	|
	|-RVA: 0x853A034 Offset: 0x853A034 VA: 0x853A034
	|-Comparer<sbyte>.get_Default
	|
	|-RVA: 0x853AA60 Offset: 0x853AA60 VA: 0x853AA60
	|-Comparer<Scene>.get_Default
	|
	|-RVA: 0x853B48C Offset: 0x853B48C VA: 0x853B48C
	|-Comparer<float>.get_Default
	|
	|-RVA: 0x853BECC Offset: 0x853BECC VA: 0x853BECC
	|-Comparer<SphericalHarmonicsL2>.get_Default
	|
	|-RVA: 0x853C994 Offset: 0x853C994 VA: 0x853C994
	|-Comparer<SubMeshDescriptor>.get_Default
	|
	|-RVA: 0x853D414 Offset: 0x853D414 VA: 0x853D414
	|-Comparer<SubmeshInstruction>.get_Default
	|
	|-RVA: 0x853DE94 Offset: 0x853DE94 VA: 0x853DE94
	|-Comparer<UGCBytecodeInstruction>.get_Default
	|
	|-RVA: 0x853E914 Offset: 0x853E914 VA: 0x853E914
	|-Comparer<UIVertex>.get_Default
	|
	|-RVA: 0x853F3DC Offset: 0x853F3DC VA: 0x853F3DC
	|-Comparer<UInt128>.get_Default
	|
	|-RVA: 0x853FE10 Offset: 0x853FE10 VA: 0x853FE10
	|-Comparer<ushort>.get_Default
	|
	|-RVA: 0x854083C Offset: 0x854083C VA: 0x854083C
	|-Comparer<uint>.get_Default
	|
	|-RVA: 0x8541268 Offset: 0x8541268 VA: 0x8541268
	|-Comparer<UInt32Enum>.get_Default
	|
	|-RVA: 0x8541C94 Offset: 0x8541C94 VA: 0x8541C94
	|-Comparer<ulong>.get_Default
	|
	|-RVA: 0x85426C0 Offset: 0x85426C0 VA: 0x85426C0
	|-Comparer<Vector2>.get_Default
	|
	|-RVA: 0x85430EC Offset: 0x85430EC VA: 0x85430EC
	|-Comparer<Vector2Int>.get_Default
	|
	|-RVA: 0x8543B18 Offset: 0x8543B18 VA: 0x8543B18
	|-Comparer<Vector3>.get_Default
	|
	|-RVA: 0x8544560 Offset: 0x8544560 VA: 0x8544560
	|-Comparer<Vector4>.get_Default
	|
	|-RVA: 0x8544FBC Offset: 0x8544FBC VA: 0x8544FBC
	|-Comparer<VertexAttributeDescriptor>.get_Default
	|
	|-RVA: 0x85459F0 Offset: 0x85459F0 VA: 0x85459F0
	|-Comparer<__Il2CppFullySharedGenericType>.get_Default
	|
	|-RVA: 0x8546514 Offset: 0x8546514 VA: 0x8546514
	|-Comparer<AFDNBPBJHOH.GEIKFMLBKKG>.get_Default
	|
	|-RVA: 0x8546F48 Offset: 0x8546F48 VA: 0x8546F48
	|-Comparer<AdminAbuseChatHistoryFeed.RenderedRow>.get_Default
	|
	|-RVA: 0x85479C8 Offset: 0x85479C8 VA: 0x85479C8
	|-Comparer<AdminAbuseChatHistoryFeed.StableKey>.get_Default
	|
	|-RVA: 0x85483FC Offset: 0x85483FC VA: 0x85483FC
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.get_Default
	|
	|-RVA: 0x8548E7C Offset: 0x8548E7C VA: 0x8548E7C
	|-Comparer<BeforeRenderHelper.OrderBlock>.get_Default
	|
	|-RVA: 0x85498B0 Offset: 0x85498B0 VA: 0x85498B0
	|-Comparer<EIMAALJNGEE.OGFAFDHKNNM>.get_Default
	|
	|-RVA: 0x854A2E4 Offset: 0x854A2E4 VA: 0x854A2E4
	|-Comparer<GrassSystem.GrassBufferInfo>.get_Default
	|
	|-RVA: 0x854AD10 Offset: 0x854AD10 VA: 0x854AD10
	|-Comparer<LightmapStorage.RendererInfo>.get_Default
	|
	|-RVA: 0x854B770 Offset: 0x854B770 VA: 0x854B770
	|-Comparer<ParticleSystem.Particle>.get_Default
	|
	|-RVA: 0x854C250 Offset: 0x854C250 VA: 0x854C250
	|-Comparer<Player.MHCOMBHKKMK>.get_Default
	|
	|-RVA: 0x854CCD0 Offset: 0x854CCD0 VA: 0x854CCD0
	|-Comparer<PlayerAudioComponent.LACMABJNPLK>.get_Default
	|
	|-RVA: 0x854D6FC Offset: 0x854D6FC VA: 0x854D6FC
	|-Comparer<RegexCharClass.SingleRange>.get_Default
	|
	|-RVA: 0x854E128 Offset: 0x854E128 VA: 0x854E128
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.get_Default
	|
	|-RVA: 0x854EBA8 Offset: 0x854EBA8 VA: 0x854EBA8
	|-Comparer<UGCAssetProviderStore.IndexFileCandidate>.get_Default
	|
	|-RVA: 0x854F628 Offset: 0x854F628 VA: 0x854F628
	|-Comparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Default
	|
	|-RVA: 0x8550054 Offset: 0x8550054 VA: 0x8550054
	|-Comparer<UIInGameScene.ItemMarkOverlapEntry>.get_Default
	|
	|-RVA: 0x8550AB4 Offset: 0x8550AB4 VA: 0x8550AB4
	|-Comparer<UIModelAdminAbuse.PlayerStateBuff>.get_Default
	|
	|-RVA: 0x85514E0 Offset: 0x85514E0 VA: 0x85514E0
	|-Comparer<UIPanel.NativeDrawCallRange>.get_Default
	|
	|-RVA: 0x8551F40 Offset: 0x8551F40 VA: 0x8551F40
	|-Comparer<UnitySynchronizationContext.WorkRequest>.get_Default
	*/

	// RVA: -1 Offset: -1
	private static Comparer<T> CreateComparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x851436C Offset: 0x851436C VA: 0x851436C
	|-Comparer<ArraySegment<byte>>.CreateComparer
	|
	|-RVA: 0x8514DA0 Offset: 0x8514DA0 VA: 0x8514DA0
	|-Comparer<IntervalTree.Entry<object>>.CreateComparer
	|
	|-RVA: 0x8515820 Offset: 0x8515820 VA: 0x8515820
	|-Comparer<KeyValuePair<Bounds, object>>.CreateComparer
	|
	|-RVA: 0x8516280 Offset: 0x8516280 VA: 0x8516280
	|-Comparer<KeyValuePair<byte, uint>>.CreateComparer
	|
	|-RVA: 0x8516CAC Offset: 0x8516CAC VA: 0x8516CAC
	|-Comparer<KeyValuePair<HMGPJFPFGNN, object>>.CreateComparer
	|
	|-RVA: 0x851770C Offset: 0x851770C VA: 0x851770C
	|-Comparer<KeyValuePair<int, bool>>.CreateComparer
	|
	|-RVA: 0x8518138 Offset: 0x8518138 VA: 0x8518138
	|-Comparer<KeyValuePair<int, short>>.CreateComparer
	|
	|-RVA: 0x8518B64 Offset: 0x8518B64 VA: 0x8518B64
	|-Comparer<KeyValuePair<int, int>>.CreateComparer
	|
	|-RVA: 0x8519590 Offset: 0x8519590 VA: 0x8519590
	|-Comparer<KeyValuePair<int, object>>.CreateComparer
	|
	|-RVA: 0x8519FC4 Offset: 0x8519FC4 VA: 0x8519FC4
	|-Comparer<KeyValuePair<int, uint>>.CreateComparer
	|
	|-RVA: 0x851A9F0 Offset: 0x851A9F0 VA: 0x851A9F0
	|-Comparer<KeyValuePair<long, object>>.CreateComparer
	|
	|-RVA: 0x851B424 Offset: 0x851B424 VA: 0x851B424
	|-Comparer<KeyValuePair<object, bool>>.CreateComparer
	|
	|-RVA: 0x851BE58 Offset: 0x851BE58 VA: 0x851BE58
	|-Comparer<KeyValuePair<object, int>>.CreateComparer
	|
	|-RVA: 0x851C88C Offset: 0x851C88C VA: 0x851C88C
	|-Comparer<KeyValuePair<object, long>>.CreateComparer
	|
	|-RVA: 0x851D2C0 Offset: 0x851D2C0 VA: 0x851D2C0
	|-Comparer<KeyValuePair<object, object>>.CreateComparer
	|
	|-RVA: 0x851DCF4 Offset: 0x851DCF4 VA: 0x851DCF4
	|-Comparer<KeyValuePair<ResourceID, object>>.CreateComparer
	|
	|-RVA: 0x851E728 Offset: 0x851E728 VA: 0x851E728
	|-Comparer<KeyValuePair<float, object>>.CreateComparer
	|
	|-RVA: 0x851F15C Offset: 0x851F15C VA: 0x851F15C
	|-Comparer<KeyValuePair<uint, bool>>.CreateComparer
	|
	|-RVA: 0x851FB88 Offset: 0x851FB88 VA: 0x851FB88
	|-Comparer<KeyValuePair<uint, int>>.CreateComparer
	|
	|-RVA: 0x85205B4 Offset: 0x85205B4 VA: 0x85205B4
	|-Comparer<KeyValuePair<uint, object>>.CreateComparer
	|
	|-RVA: 0x8520FE8 Offset: 0x8520FE8 VA: 0x8520FE8
	|-Comparer<KeyValuePair<uint, uint>>.CreateComparer
	|
	|-RVA: 0x8521A14 Offset: 0x8521A14 VA: 0x8521A14
	|-Comparer<KeyValuePair<Vector3, float>>.CreateComparer
	|
	|-RVA: 0x8522470 Offset: 0x8522470 VA: 0x8522470
	|-Comparer<ValueTuple<bool>>.CreateComparer
	|
	|-RVA: 0x8522E9C Offset: 0x8522E9C VA: 0x8522E9C
	|-Comparer<ValueTuple<object, object, float>>.CreateComparer
	|
	|-RVA: 0x852391C Offset: 0x852391C VA: 0x852391C
	|-Comparer<AnimatorClipInfo>.CreateComparer
	|
	|-RVA: 0x8524348 Offset: 0x8524348 VA: 0x8524348
	|-Comparer<AnimatorClipInfoEx>.CreateComparer
	|
	|-RVA: 0x8524D84 Offset: 0x8524D84 VA: 0x8524D84
	|-Comparer<BoneWeight>.CreateComparer
	|
	|-RVA: 0x85257E4 Offset: 0x85257E4 VA: 0x85257E4
	|-Comparer<bool>.CreateComparer
	|
	|-RVA: 0x8526210 Offset: 0x8526210 VA: 0x8526210
	|-Comparer<Bounds>.CreateComparer
	|
	|-RVA: 0x8526C90 Offset: 0x8526C90 VA: 0x8526C90
	|-Comparer<byte>.CreateComparer
	|
	|-RVA: 0x85276BC Offset: 0x85276BC VA: 0x85276BC
	|-Comparer<char>.CreateComparer
	|
	|-RVA: 0x85280E8 Offset: 0x85280E8 VA: 0x85280E8
	|-Comparer<Color>.CreateComparer
	|
	|-RVA: 0x8528B44 Offset: 0x8528B44 VA: 0x8528B44
	|-Comparer<Color32>.CreateComparer
	|
	|-RVA: 0x8529570 Offset: 0x8529570 VA: 0x8529570
	|-Comparer<CombineInstance>.CreateComparer
	|
	|-RVA: 0x852A030 Offset: 0x852A030 VA: 0x852A030
	|-Comparer<ConstraintSource>.CreateComparer
	|
	|-RVA: 0x852AA64 Offset: 0x852AA64 VA: 0x852AA64
	|-Comparer<DateTime>.CreateComparer
	|
	|-RVA: 0x852B490 Offset: 0x852B490 VA: 0x852B490
	|-Comparer<double>.CreateComparer
	|
	|-RVA: 0x852BED0 Offset: 0x852BED0 VA: 0x852BED0
	|-Comparer<EntityInfo>.CreateComparer
	|
	|-RVA: 0x852C950 Offset: 0x852C950 VA: 0x852C950
	|-Comparer<FCoroutine>.CreateComparer
	|
	|-RVA: 0x852D384 Offset: 0x852D384 VA: 0x852D384
	|-Comparer<Frame>.CreateComparer
	|
	|-RVA: 0x852DDE4 Offset: 0x852DDE4 VA: 0x852DDE4
	|-Comparer<HMGPJFPFGNN>.CreateComparer
	|
	|-RVA: 0x852E864 Offset: 0x852E864 VA: 0x852E864
	|-Comparer<short>.CreateComparer
	|
	|-RVA: 0x852F290 Offset: 0x852F290 VA: 0x852F290
	|-Comparer<int>.CreateComparer
	|
	|-RVA: 0x852FCBC Offset: 0x852FCBC VA: 0x852FCBC
	|-Comparer<Int32Enum>.CreateComparer
	|
	|-RVA: 0x85306E8 Offset: 0x85306E8 VA: 0x85306E8
	|-Comparer<long>.CreateComparer
	|
	|-RVA: 0x8531114 Offset: 0x8531114 VA: 0x8531114
	|-Comparer<IntPtr>.CreateComparer
	|
	|-RVA: 0x8531B40 Offset: 0x8531B40 VA: 0x8531B40
	|-Comparer<IntervalNode>.CreateComparer
	|
	|-RVA: 0x8532574 Offset: 0x8532574 VA: 0x8532574
	|-Comparer<IntervalTreeNode>.CreateComparer
	|
	|-RVA: 0x8532FF4 Offset: 0x8532FF4 VA: 0x8532FF4
	|-Comparer<Matrix4x4>.CreateComparer
	|
	|-RVA: 0x8533A74 Offset: 0x8533A74 VA: 0x8533A74
	|-Comparer<object>.CreateComparer
	|
	|-RVA: 0x8534488 Offset: 0x8534488 VA: 0x8534488
	|-Comparer<Playable>.CreateComparer
	|
	|-RVA: 0x8534EBC Offset: 0x8534EBC VA: 0x8534EBC
	|-Comparer<PlayableBinding>.CreateComparer
	|
	|-RVA: 0x853591C Offset: 0x853591C VA: 0x853591C
	|-Comparer<PropertyMetadata>.CreateComparer
	|
	|-RVA: 0x853639C Offset: 0x853639C VA: 0x853639C
	|-Comparer<PropertyMetadata>.CreateComparer
	|
	|-RVA: 0x8536E1C Offset: 0x8536E1C VA: 0x8536E1C
	|-Comparer<Quaternion>.CreateComparer
	|
	|-RVA: 0x8537878 Offset: 0x8537878 VA: 0x8537878
	|-Comparer<RaycastHit>.CreateComparer
	|
	|-RVA: 0x85382F8 Offset: 0x85382F8 VA: 0x85382F8
	|-Comparer<RaycastHit2D>.CreateComparer
	|
	|-RVA: 0x8538D78 Offset: 0x8538D78 VA: 0x8538D78
	|-Comparer<Rect>.CreateComparer
	|
	|-RVA: 0x85397D4 Offset: 0x85397D4 VA: 0x85397D4
	|-Comparer<ResourceID>.CreateComparer
	|
	|-RVA: 0x853A200 Offset: 0x853A200 VA: 0x853A200
	|-Comparer<sbyte>.CreateComparer
	|
	|-RVA: 0x853AC2C Offset: 0x853AC2C VA: 0x853AC2C
	|-Comparer<Scene>.CreateComparer
	|
	|-RVA: 0x853B658 Offset: 0x853B658 VA: 0x853B658
	|-Comparer<float>.CreateComparer
	|
	|-RVA: 0x853C098 Offset: 0x853C098 VA: 0x853C098
	|-Comparer<SphericalHarmonicsL2>.CreateComparer
	|
	|-RVA: 0x853CB60 Offset: 0x853CB60 VA: 0x853CB60
	|-Comparer<SubMeshDescriptor>.CreateComparer
	|
	|-RVA: 0x853D5E0 Offset: 0x853D5E0 VA: 0x853D5E0
	|-Comparer<SubmeshInstruction>.CreateComparer
	|
	|-RVA: 0x853E060 Offset: 0x853E060 VA: 0x853E060
	|-Comparer<UGCBytecodeInstruction>.CreateComparer
	|
	|-RVA: 0x853EAE0 Offset: 0x853EAE0 VA: 0x853EAE0
	|-Comparer<UIVertex>.CreateComparer
	|
	|-RVA: 0x853F5A8 Offset: 0x853F5A8 VA: 0x853F5A8
	|-Comparer<UInt128>.CreateComparer
	|
	|-RVA: 0x853FFDC Offset: 0x853FFDC VA: 0x853FFDC
	|-Comparer<ushort>.CreateComparer
	|
	|-RVA: 0x8540A08 Offset: 0x8540A08 VA: 0x8540A08
	|-Comparer<uint>.CreateComparer
	|
	|-RVA: 0x8541434 Offset: 0x8541434 VA: 0x8541434
	|-Comparer<UInt32Enum>.CreateComparer
	|
	|-RVA: 0x8541E60 Offset: 0x8541E60 VA: 0x8541E60
	|-Comparer<ulong>.CreateComparer
	|
	|-RVA: 0x854288C Offset: 0x854288C VA: 0x854288C
	|-Comparer<Vector2>.CreateComparer
	|
	|-RVA: 0x85432B8 Offset: 0x85432B8 VA: 0x85432B8
	|-Comparer<Vector2Int>.CreateComparer
	|
	|-RVA: 0x8543CE4 Offset: 0x8543CE4 VA: 0x8543CE4
	|-Comparer<Vector3>.CreateComparer
	|
	|-RVA: 0x854472C Offset: 0x854472C VA: 0x854472C
	|-Comparer<Vector4>.CreateComparer
	|
	|-RVA: 0x8545188 Offset: 0x8545188 VA: 0x8545188
	|-Comparer<VertexAttributeDescriptor>.CreateComparer
	|
	|-RVA: 0x8545C1C Offset: 0x8545C1C VA: 0x8545C1C
	|-Comparer<__Il2CppFullySharedGenericType>.CreateComparer
	|
	|-RVA: 0x85466E0 Offset: 0x85466E0 VA: 0x85466E0
	|-Comparer<AFDNBPBJHOH.GEIKFMLBKKG>.CreateComparer
	|
	|-RVA: 0x8547114 Offset: 0x8547114 VA: 0x8547114
	|-Comparer<AdminAbuseChatHistoryFeed.RenderedRow>.CreateComparer
	|
	|-RVA: 0x8547B94 Offset: 0x8547B94 VA: 0x8547B94
	|-Comparer<AdminAbuseChatHistoryFeed.StableKey>.CreateComparer
	|
	|-RVA: 0x85485C8 Offset: 0x85485C8 VA: 0x85485C8
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.CreateComparer
	|
	|-RVA: 0x8549048 Offset: 0x8549048 VA: 0x8549048
	|-Comparer<BeforeRenderHelper.OrderBlock>.CreateComparer
	|
	|-RVA: 0x8549A7C Offset: 0x8549A7C VA: 0x8549A7C
	|-Comparer<EIMAALJNGEE.OGFAFDHKNNM>.CreateComparer
	|
	|-RVA: 0x854A4B0 Offset: 0x854A4B0 VA: 0x854A4B0
	|-Comparer<GrassSystem.GrassBufferInfo>.CreateComparer
	|
	|-RVA: 0x854AEDC Offset: 0x854AEDC VA: 0x854AEDC
	|-Comparer<LightmapStorage.RendererInfo>.CreateComparer
	|
	|-RVA: 0x854B93C Offset: 0x854B93C VA: 0x854B93C
	|-Comparer<ParticleSystem.Particle>.CreateComparer
	|
	|-RVA: 0x854C41C Offset: 0x854C41C VA: 0x854C41C
	|-Comparer<Player.MHCOMBHKKMK>.CreateComparer
	|
	|-RVA: 0x854CE9C Offset: 0x854CE9C VA: 0x854CE9C
	|-Comparer<PlayerAudioComponent.LACMABJNPLK>.CreateComparer
	|
	|-RVA: 0x854D8C8 Offset: 0x854D8C8 VA: 0x854D8C8
	|-Comparer<RegexCharClass.SingleRange>.CreateComparer
	|
	|-RVA: 0x854E2F4 Offset: 0x854E2F4 VA: 0x854E2F4
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.CreateComparer
	|
	|-RVA: 0x854ED74 Offset: 0x854ED74 VA: 0x854ED74
	|-Comparer<UGCAssetProviderStore.IndexFileCandidate>.CreateComparer
	|
	|-RVA: 0x854F7F4 Offset: 0x854F7F4 VA: 0x854F7F4
	|-Comparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CreateComparer
	|
	|-RVA: 0x8550220 Offset: 0x8550220 VA: 0x8550220
	|-Comparer<UIInGameScene.ItemMarkOverlapEntry>.CreateComparer
	|
	|-RVA: 0x8550C80 Offset: 0x8550C80 VA: 0x8550C80
	|-Comparer<UIModelAdminAbuse.PlayerStateBuff>.CreateComparer
	|
	|-RVA: 0x85516AC Offset: 0x85516AC VA: 0x85516AC
	|-Comparer<UIPanel.NativeDrawCallRange>.CreateComparer
	|
	|-RVA: 0x855210C Offset: 0x855210C VA: 0x855210C
	|-Comparer<UnitySynchronizationContext.WorkRequest>.CreateComparer
	*/

	//  Slot: 6
	public abstract int Compare(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Comparer<__Il2CppFullySharedGenericType>.Compare
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private int System.Collections.IComparer.Compare(object x, object y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8514954 Offset: 0x8514954 VA: 0x8514954
	|-Comparer<ArraySegment<byte>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8515388 Offset: 0x8515388 VA: 0x8515388
	|-Comparer<IntervalTree.Entry<object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8515E08 Offset: 0x8515E08 VA: 0x8515E08
	|-Comparer<KeyValuePair<Bounds, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8516868 Offset: 0x8516868 VA: 0x8516868
	|-Comparer<KeyValuePair<byte, uint>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8517294 Offset: 0x8517294 VA: 0x8517294
	|-Comparer<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8517CF4 Offset: 0x8517CF4 VA: 0x8517CF4
	|-Comparer<KeyValuePair<int, bool>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8518720 Offset: 0x8518720 VA: 0x8518720
	|-Comparer<KeyValuePair<int, short>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851914C Offset: 0x851914C VA: 0x851914C
	|-Comparer<KeyValuePair<int, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8519B78 Offset: 0x8519B78 VA: 0x8519B78
	|-Comparer<KeyValuePair<int, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851A5AC Offset: 0x851A5AC VA: 0x851A5AC
	|-Comparer<KeyValuePair<int, uint>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851AFD8 Offset: 0x851AFD8 VA: 0x851AFD8
	|-Comparer<KeyValuePair<long, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851BA0C Offset: 0x851BA0C VA: 0x851BA0C
	|-Comparer<KeyValuePair<object, bool>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851C440 Offset: 0x851C440 VA: 0x851C440
	|-Comparer<KeyValuePair<object, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851CE74 Offset: 0x851CE74 VA: 0x851CE74
	|-Comparer<KeyValuePair<object, long>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851D8A8 Offset: 0x851D8A8 VA: 0x851D8A8
	|-Comparer<KeyValuePair<object, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851E2DC Offset: 0x851E2DC VA: 0x851E2DC
	|-Comparer<KeyValuePair<ResourceID, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851ED10 Offset: 0x851ED10 VA: 0x851ED10
	|-Comparer<KeyValuePair<float, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x851F744 Offset: 0x851F744 VA: 0x851F744
	|-Comparer<KeyValuePair<uint, bool>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8520170 Offset: 0x8520170 VA: 0x8520170
	|-Comparer<KeyValuePair<uint, int>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8520B9C Offset: 0x8520B9C VA: 0x8520B9C
	|-Comparer<KeyValuePair<uint, object>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85215D0 Offset: 0x85215D0 VA: 0x85215D0
	|-Comparer<KeyValuePair<uint, uint>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8521FFC Offset: 0x8521FFC VA: 0x8521FFC
	|-Comparer<KeyValuePair<Vector3, float>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8522A58 Offset: 0x8522A58 VA: 0x8522A58
	|-Comparer<ValueTuple<bool>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8523484 Offset: 0x8523484 VA: 0x8523484
	|-Comparer<ValueTuple<object, object, float>>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8523F04 Offset: 0x8523F04 VA: 0x8523F04
	|-Comparer<AnimatorClipInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8524930 Offset: 0x8524930 VA: 0x8524930
	|-Comparer<AnimatorClipInfoEx>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852536C Offset: 0x852536C VA: 0x852536C
	|-Comparer<BoneWeight>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8525DCC Offset: 0x8525DCC VA: 0x8525DCC
	|-Comparer<bool>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85267F8 Offset: 0x85267F8 VA: 0x85267F8
	|-Comparer<Bounds>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8527278 Offset: 0x8527278 VA: 0x8527278
	|-Comparer<byte>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8527CA4 Offset: 0x8527CA4 VA: 0x8527CA4
	|-Comparer<char>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85286D0 Offset: 0x85286D0 VA: 0x85286D0
	|-Comparer<Color>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852912C Offset: 0x852912C VA: 0x852912C
	|-Comparer<Color32>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8529B58 Offset: 0x8529B58 VA: 0x8529B58
	|-Comparer<CombineInstance>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852A618 Offset: 0x852A618 VA: 0x852A618
	|-Comparer<ConstraintSource>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852B04C Offset: 0x852B04C VA: 0x852B04C
	|-Comparer<DateTime>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852BA78 Offset: 0x852BA78 VA: 0x852BA78
	|-Comparer<double>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852C4B8 Offset: 0x852C4B8 VA: 0x852C4B8
	|-Comparer<EntityInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852CF38 Offset: 0x852CF38 VA: 0x852CF38
	|-Comparer<FCoroutine>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852D96C Offset: 0x852D96C VA: 0x852D96C
	|-Comparer<Frame>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852E3CC Offset: 0x852E3CC VA: 0x852E3CC
	|-Comparer<HMGPJFPFGNN>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852EE4C Offset: 0x852EE4C VA: 0x852EE4C
	|-Comparer<short>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x852F878 Offset: 0x852F878 VA: 0x852F878
	|-Comparer<int>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85302A4 Offset: 0x85302A4 VA: 0x85302A4
	|-Comparer<Int32Enum>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8530CD0 Offset: 0x8530CD0 VA: 0x8530CD0
	|-Comparer<long>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85316FC Offset: 0x85316FC VA: 0x85316FC
	|-Comparer<IntPtr>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8532128 Offset: 0x8532128 VA: 0x8532128
	|-Comparer<IntervalNode>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8532B5C Offset: 0x8532B5C VA: 0x8532B5C
	|-Comparer<IntervalTreeNode>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85335DC Offset: 0x85335DC VA: 0x85335DC
	|-Comparer<Matrix4x4>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853405C Offset: 0x853405C VA: 0x853405C
	|-Comparer<object>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8534A70 Offset: 0x8534A70 VA: 0x8534A70
	|-Comparer<Playable>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85354A4 Offset: 0x85354A4 VA: 0x85354A4
	|-Comparer<PlayableBinding>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8535F04 Offset: 0x8535F04 VA: 0x8535F04
	|-Comparer<PropertyMetadata>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8536984 Offset: 0x8536984 VA: 0x8536984
	|-Comparer<PropertyMetadata>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8537404 Offset: 0x8537404 VA: 0x8537404
	|-Comparer<Quaternion>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8537E60 Offset: 0x8537E60 VA: 0x8537E60
	|-Comparer<RaycastHit>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85388E0 Offset: 0x85388E0 VA: 0x85388E0
	|-Comparer<RaycastHit2D>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8539360 Offset: 0x8539360 VA: 0x8539360
	|-Comparer<Rect>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8539DBC Offset: 0x8539DBC VA: 0x8539DBC
	|-Comparer<ResourceID>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853A7E8 Offset: 0x853A7E8 VA: 0x853A7E8
	|-Comparer<sbyte>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853B214 Offset: 0x853B214 VA: 0x853B214
	|-Comparer<Scene>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853BC40 Offset: 0x853BC40 VA: 0x853BC40
	|-Comparer<float>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853C680 Offset: 0x853C680 VA: 0x853C680
	|-Comparer<SphericalHarmonicsL2>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853D148 Offset: 0x853D148 VA: 0x853D148
	|-Comparer<SubMeshDescriptor>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853DBC8 Offset: 0x853DBC8 VA: 0x853DBC8
	|-Comparer<SubmeshInstruction>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853E648 Offset: 0x853E648 VA: 0x853E648
	|-Comparer<UGCBytecodeInstruction>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853F0C8 Offset: 0x853F0C8 VA: 0x853F0C8
	|-Comparer<UIVertex>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x853FB90 Offset: 0x853FB90 VA: 0x853FB90
	|-Comparer<UInt128>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85405C4 Offset: 0x85405C4 VA: 0x85405C4
	|-Comparer<ushort>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8540FF0 Offset: 0x8540FF0 VA: 0x8540FF0
	|-Comparer<uint>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8541A1C Offset: 0x8541A1C VA: 0x8541A1C
	|-Comparer<UInt32Enum>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8542448 Offset: 0x8542448 VA: 0x8542448
	|-Comparer<ulong>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8542E74 Offset: 0x8542E74 VA: 0x8542E74
	|-Comparer<Vector2>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85438A0 Offset: 0x85438A0 VA: 0x85438A0
	|-Comparer<Vector2Int>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85442CC Offset: 0x85442CC VA: 0x85442CC
	|-Comparer<Vector3>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8544D14 Offset: 0x8544D14 VA: 0x8544D14
	|-Comparer<Vector4>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8545770 Offset: 0x8545770 VA: 0x8545770
	|-Comparer<VertexAttributeDescriptor>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8546254 Offset: 0x8546254 VA: 0x8546254
	|-Comparer<__Il2CppFullySharedGenericType>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8546CC8 Offset: 0x8546CC8 VA: 0x8546CC8
	|-Comparer<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85476FC Offset: 0x85476FC VA: 0x85476FC
	|-Comparer<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854817C Offset: 0x854817C VA: 0x854817C
	|-Comparer<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8548BB0 Offset: 0x8548BB0 VA: 0x8548BB0
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8549630 Offset: 0x8549630 VA: 0x8549630
	|-Comparer<BeforeRenderHelper.OrderBlock>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854A064 Offset: 0x854A064 VA: 0x854A064
	|-Comparer<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854AA98 Offset: 0x854AA98 VA: 0x854AA98
	|-Comparer<GrassSystem.GrassBufferInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854B4C4 Offset: 0x854B4C4 VA: 0x854B4C4
	|-Comparer<LightmapStorage.RendererInfo>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854BF24 Offset: 0x854BF24 VA: 0x854BF24
	|-Comparer<ParticleSystem.Particle>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854CA04 Offset: 0x854CA04 VA: 0x854CA04
	|-Comparer<Player.MHCOMBHKKMK>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854D484 Offset: 0x854D484 VA: 0x854D484
	|-Comparer<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854DEB0 Offset: 0x854DEB0 VA: 0x854DEB0
	|-Comparer<RegexCharClass.SingleRange>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854E8DC Offset: 0x854E8DC VA: 0x854E8DC
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854F35C Offset: 0x854F35C VA: 0x854F35C
	|-Comparer<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x854FDDC Offset: 0x854FDDC VA: 0x854FDDC
	|-Comparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8550808 Offset: 0x8550808 VA: 0x8550808
	|-Comparer<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8551268 Offset: 0x8551268 VA: 0x8551268
	|-Comparer<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x8551C94 Offset: 0x8551C94 VA: 0x8551C94
	|-Comparer<UIPanel.NativeDrawCallRange>.System.Collections.IComparer.Compare
	|
	|-RVA: 0x85526F4 Offset: 0x85526F4 VA: 0x85526F4
	|-Comparer<UnitySynchronizationContext.WorkRequest>.System.Collections.IComparer.Compare
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8514BCC Offset: 0x8514BCC VA: 0x8514BCC
	|-Comparer<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x851564C Offset: 0x851564C VA: 0x851564C
	|-Comparer<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x85160AC Offset: 0x85160AC VA: 0x85160AC
	|-Comparer<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x8516AD8 Offset: 0x8516AD8 VA: 0x8516AD8
	|-Comparer<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x8517538 Offset: 0x8517538 VA: 0x8517538
	|-Comparer<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x8517F64 Offset: 0x8517F64 VA: 0x8517F64
	|-Comparer<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x8518990 Offset: 0x8518990 VA: 0x8518990
	|-Comparer<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x85193BC Offset: 0x85193BC VA: 0x85193BC
	|-Comparer<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x8519DF0 Offset: 0x8519DF0 VA: 0x8519DF0
	|-Comparer<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x851A81C Offset: 0x851A81C VA: 0x851A81C
	|-Comparer<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x851B250 Offset: 0x851B250 VA: 0x851B250
	|-Comparer<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x851BC84 Offset: 0x851BC84 VA: 0x851BC84
	|-Comparer<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x851C6B8 Offset: 0x851C6B8 VA: 0x851C6B8
	|-Comparer<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x851D0EC Offset: 0x851D0EC VA: 0x851D0EC
	|-Comparer<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x851DB20 Offset: 0x851DB20 VA: 0x851DB20
	|-Comparer<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x851E554 Offset: 0x851E554 VA: 0x851E554
	|-Comparer<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x851EF88 Offset: 0x851EF88 VA: 0x851EF88
	|-Comparer<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x851F9B4 Offset: 0x851F9B4 VA: 0x851F9B4
	|-Comparer<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x85203E0 Offset: 0x85203E0 VA: 0x85203E0
	|-Comparer<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x8520E14 Offset: 0x8520E14 VA: 0x8520E14
	|-Comparer<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8521840 Offset: 0x8521840 VA: 0x8521840
	|-Comparer<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x852229C Offset: 0x852229C VA: 0x852229C
	|-Comparer<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x8522CC8 Offset: 0x8522CC8 VA: 0x8522CC8
	|-Comparer<ValueTuple<bool>>..ctor
	|
	|-RVA: 0x8523748 Offset: 0x8523748 VA: 0x8523748
	|-Comparer<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x8524174 Offset: 0x8524174 VA: 0x8524174
	|-Comparer<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x8524BB0 Offset: 0x8524BB0 VA: 0x8524BB0
	|-Comparer<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x8525610 Offset: 0x8525610 VA: 0x8525610
	|-Comparer<BoneWeight>..ctor
	|
	|-RVA: 0x852603C Offset: 0x852603C VA: 0x852603C
	|-Comparer<bool>..ctor
	|
	|-RVA: 0x8526ABC Offset: 0x8526ABC VA: 0x8526ABC
	|-Comparer<Bounds>..ctor
	|
	|-RVA: 0x85274E8 Offset: 0x85274E8 VA: 0x85274E8
	|-Comparer<byte>..ctor
	|
	|-RVA: 0x8527F14 Offset: 0x8527F14 VA: 0x8527F14
	|-Comparer<char>..ctor
	|
	|-RVA: 0x8528970 Offset: 0x8528970 VA: 0x8528970
	|-Comparer<Color>..ctor
	|
	|-RVA: 0x852939C Offset: 0x852939C VA: 0x852939C
	|-Comparer<Color32>..ctor
	|
	|-RVA: 0x8529E5C Offset: 0x8529E5C VA: 0x8529E5C
	|-Comparer<CombineInstance>..ctor
	|
	|-RVA: 0x852A890 Offset: 0x852A890 VA: 0x852A890
	|-Comparer<ConstraintSource>..ctor
	|
	|-RVA: 0x852B2BC Offset: 0x852B2BC VA: 0x852B2BC
	|-Comparer<DateTime>..ctor
	|
	|-RVA: 0x852BCFC Offset: 0x852BCFC VA: 0x852BCFC
	|-Comparer<double>..ctor
	|
	|-RVA: 0x852C77C Offset: 0x852C77C VA: 0x852C77C
	|-Comparer<EntityInfo>..ctor
	|
	|-RVA: 0x852D1B0 Offset: 0x852D1B0 VA: 0x852D1B0
	|-Comparer<FCoroutine>..ctor
	|
	|-RVA: 0x852DC10 Offset: 0x852DC10 VA: 0x852DC10
	|-Comparer<Frame>..ctor
	|
	|-RVA: 0x852E690 Offset: 0x852E690 VA: 0x852E690
	|-Comparer<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x852F0BC Offset: 0x852F0BC VA: 0x852F0BC
	|-Comparer<short>..ctor
	|
	|-RVA: 0x852FAE8 Offset: 0x852FAE8 VA: 0x852FAE8
	|-Comparer<int>..ctor
	|
	|-RVA: 0x8530514 Offset: 0x8530514 VA: 0x8530514
	|-Comparer<Int32Enum>..ctor
	|
	|-RVA: 0x8530F40 Offset: 0x8530F40 VA: 0x8530F40
	|-Comparer<long>..ctor
	|
	|-RVA: 0x853196C Offset: 0x853196C VA: 0x853196C
	|-Comparer<IntPtr>..ctor
	|
	|-RVA: 0x85323A0 Offset: 0x85323A0 VA: 0x85323A0
	|-Comparer<IntervalNode>..ctor
	|
	|-RVA: 0x8532E20 Offset: 0x8532E20 VA: 0x8532E20
	|-Comparer<IntervalTreeNode>..ctor
	|
	|-RVA: 0x85338A0 Offset: 0x85338A0 VA: 0x85338A0
	|-Comparer<Matrix4x4>..ctor
	|
	|-RVA: 0x85342B4 Offset: 0x85342B4 VA: 0x85342B4
	|-Comparer<object>..ctor
	|
	|-RVA: 0x8534CE8 Offset: 0x8534CE8 VA: 0x8534CE8
	|-Comparer<Playable>..ctor
	|
	|-RVA: 0x8535748 Offset: 0x8535748 VA: 0x8535748
	|-Comparer<PlayableBinding>..ctor
	|
	|-RVA: 0x85361C8 Offset: 0x85361C8 VA: 0x85361C8
	|-Comparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x8536C48 Offset: 0x8536C48 VA: 0x8536C48
	|-Comparer<PropertyMetadata>..ctor
	|
	|-RVA: 0x85376A4 Offset: 0x85376A4 VA: 0x85376A4
	|-Comparer<Quaternion>..ctor
	|
	|-RVA: 0x8538124 Offset: 0x8538124 VA: 0x8538124
	|-Comparer<RaycastHit>..ctor
	|
	|-RVA: 0x8538BA4 Offset: 0x8538BA4 VA: 0x8538BA4
	|-Comparer<RaycastHit2D>..ctor
	|
	|-RVA: 0x8539600 Offset: 0x8539600 VA: 0x8539600
	|-Comparer<Rect>..ctor
	|
	|-RVA: 0x853A02C Offset: 0x853A02C VA: 0x853A02C
	|-Comparer<ResourceID>..ctor
	|
	|-RVA: 0x853AA58 Offset: 0x853AA58 VA: 0x853AA58
	|-Comparer<sbyte>..ctor
	|
	|-RVA: 0x853B484 Offset: 0x853B484 VA: 0x853B484
	|-Comparer<Scene>..ctor
	|
	|-RVA: 0x853BEC4 Offset: 0x853BEC4 VA: 0x853BEC4
	|-Comparer<float>..ctor
	|
	|-RVA: 0x853C98C Offset: 0x853C98C VA: 0x853C98C
	|-Comparer<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x853D40C Offset: 0x853D40C VA: 0x853D40C
	|-Comparer<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x853DE8C Offset: 0x853DE8C VA: 0x853DE8C
	|-Comparer<SubmeshInstruction>..ctor
	|
	|-RVA: 0x853E90C Offset: 0x853E90C VA: 0x853E90C
	|-Comparer<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x853F3D4 Offset: 0x853F3D4 VA: 0x853F3D4
	|-Comparer<UIVertex>..ctor
	|
	|-RVA: 0x853FE08 Offset: 0x853FE08 VA: 0x853FE08
	|-Comparer<UInt128>..ctor
	|
	|-RVA: 0x8540834 Offset: 0x8540834 VA: 0x8540834
	|-Comparer<ushort>..ctor
	|
	|-RVA: 0x8541260 Offset: 0x8541260 VA: 0x8541260
	|-Comparer<uint>..ctor
	|
	|-RVA: 0x8541C8C Offset: 0x8541C8C VA: 0x8541C8C
	|-Comparer<UInt32Enum>..ctor
	|
	|-RVA: 0x85426B8 Offset: 0x85426B8 VA: 0x85426B8
	|-Comparer<ulong>..ctor
	|
	|-RVA: 0x85430E4 Offset: 0x85430E4 VA: 0x85430E4
	|-Comparer<Vector2>..ctor
	|
	|-RVA: 0x8543B10 Offset: 0x8543B10 VA: 0x8543B10
	|-Comparer<Vector2Int>..ctor
	|
	|-RVA: 0x8544558 Offset: 0x8544558 VA: 0x8544558
	|-Comparer<Vector3>..ctor
	|
	|-RVA: 0x8544FB4 Offset: 0x8544FB4 VA: 0x8544FB4
	|-Comparer<Vector4>..ctor
	|
	|-RVA: 0x85459E8 Offset: 0x85459E8 VA: 0x85459E8
	|-Comparer<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x854650C Offset: 0x854650C VA: 0x854650C
	|-Comparer<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8546F40 Offset: 0x8546F40 VA: 0x8546F40
	|-Comparer<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x85479C0 Offset: 0x85479C0 VA: 0x85479C0
	|-Comparer<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x85483F4 Offset: 0x85483F4 VA: 0x85483F4
	|-Comparer<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x8548E74 Offset: 0x8548E74 VA: 0x8548E74
	|-Comparer<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x85498A8 Offset: 0x85498A8 VA: 0x85498A8
	|-Comparer<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x854A2DC Offset: 0x854A2DC VA: 0x854A2DC
	|-Comparer<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x854AD08 Offset: 0x854AD08 VA: 0x854AD08
	|-Comparer<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x854B768 Offset: 0x854B768 VA: 0x854B768
	|-Comparer<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x854C248 Offset: 0x854C248 VA: 0x854C248
	|-Comparer<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x854CCC8 Offset: 0x854CCC8 VA: 0x854CCC8
	|-Comparer<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x854D6F4 Offset: 0x854D6F4 VA: 0x854D6F4
	|-Comparer<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x854E120 Offset: 0x854E120 VA: 0x854E120
	|-Comparer<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x854EBA0 Offset: 0x854EBA0 VA: 0x854EBA0
	|-Comparer<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x854F620 Offset: 0x854F620 VA: 0x854F620
	|-Comparer<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x855004C Offset: 0x855004C VA: 0x855004C
	|-Comparer<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x8550AAC Offset: 0x8550AAC VA: 0x8550AAC
	|-Comparer<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x85514D8 Offset: 0x85514D8 VA: 0x85514D8
	|-Comparer<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x8551F38 Offset: 0x8551F38 VA: 0x8551F38
	|-Comparer<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x85529B8 Offset: 0x85529B8 VA: 0x85529B8
	|-Comparer<UnitySynchronizationContext.WorkRequest>..ctor
	*/
}
