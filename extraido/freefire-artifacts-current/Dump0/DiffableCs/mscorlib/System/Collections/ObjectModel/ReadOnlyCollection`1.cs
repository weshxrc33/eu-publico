// Dll : mscorlib.dll
// Namespace: System.Collections.ObjectModel
[DefaultMember("Item")]
[DebuggerTypeProxy]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
public class ReadOnlyCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 41348
{

	// Fields
	private IList<T> list; // 0x0
	private object _syncRoot; // 0x0

	// Properties
	public int Count { get; }
	public T Item { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private T System.Collections.Generic.IList<T>.Item { get; set; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA0E8 Offset: 0x84EA0E8 VA: 0x84EA0E8
	|-ReadOnlyCollection<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x84EB630 Offset: 0x84EB630 VA: 0x84EB630
	|-ReadOnlyCollection<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x84ECC20 Offset: 0x84ECC20 VA: 0x84ECC20
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x84EE1D0 Offset: 0x84EE1D0 VA: 0x84EE1D0
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x84EF6F0 Offset: 0x84EF6F0 VA: 0x84EF6F0
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x84F0CA0 Offset: 0x84F0CA0 VA: 0x84F0CA0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x84F21C0 Offset: 0x84F21C0 VA: 0x84F21C0
	|-ReadOnlyCollection<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x84F36E0 Offset: 0x84F36E0 VA: 0x84F36E0
	|-ReadOnlyCollection<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x84F4C00 Offset: 0x84F4C00 VA: 0x84F4C00
	|-ReadOnlyCollection<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x84F6148 Offset: 0x84F6148 VA: 0x84F6148
	|-ReadOnlyCollection<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x84F7668 Offset: 0x84F7668 VA: 0x84F7668
	|-ReadOnlyCollection<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x84F8BB0 Offset: 0x84F8BB0 VA: 0x84F8BB0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x84FA0F8 Offset: 0x84FA0F8 VA: 0x84FA0F8
	|-ReadOnlyCollection<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x84FB640 Offset: 0x84FB640 VA: 0x84FB640
	|-ReadOnlyCollection<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x84FCB88 Offset: 0x84FCB88 VA: 0x84FCB88
	|-ReadOnlyCollection<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x84FE0D0 Offset: 0x84FE0D0 VA: 0x84FE0D0
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x84FF618 Offset: 0x84FF618 VA: 0x84FF618
	|-ReadOnlyCollection<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x8500B60 Offset: 0x8500B60 VA: 0x8500B60
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x8502080 Offset: 0x8502080 VA: 0x8502080
	|-ReadOnlyCollection<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x85035A0 Offset: 0x85035A0 VA: 0x85035A0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8504AE8 Offset: 0x8504AE8 VA: 0x8504AE8
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8506008 Offset: 0x8506008 VA: 0x8506008
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x85075D0 Offset: 0x85075D0 VA: 0x85075D0
	|-ReadOnlyCollection<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x8508BC0 Offset: 0x8508BC0 VA: 0x8508BC0
	|-ReadOnlyCollection<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x850A0E0 Offset: 0x850A0E0 VA: 0x850A0E0
	|-ReadOnlyCollection<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x850B648 Offset: 0x850B648 VA: 0x850B648
	|-ReadOnlyCollection<BoneWeight>..ctor
	|
	|-RVA: 0x850CBF8 Offset: 0x850CBF8 VA: 0x850CBF8
	|-ReadOnlyCollection<bool>..ctor
	|
	|-RVA: 0x850E118 Offset: 0x850E118 VA: 0x850E118
	|-ReadOnlyCollection<Bounds>..ctor
	|
	|-RVA: 0x850F708 Offset: 0x850F708 VA: 0x850F708
	|-ReadOnlyCollection<byte>..ctor
	|
	|-RVA: 0x8510C28 Offset: 0x8510C28 VA: 0x8510C28
	|-ReadOnlyCollection<char>..ctor
	|
	|-RVA: 0x8512148 Offset: 0x8512148 VA: 0x8512148
	|-ReadOnlyCollection<Color>..ctor
	|
	|-RVA: 0x8553C0C Offset: 0x8553C0C VA: 0x8553C0C
	|-ReadOnlyCollection<Color32>..ctor
	|
	|-RVA: 0x855512C Offset: 0x855512C VA: 0x855512C
	|-ReadOnlyCollection<CombineInstance>..ctor
	|
	|-RVA: 0x85567C4 Offset: 0x85567C4 VA: 0x85567C4
	|-ReadOnlyCollection<ConstraintSource>..ctor
	|
	|-RVA: 0x8557D0C Offset: 0x8557D0C VA: 0x8557D0C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>..ctor
	|
	|-RVA: 0x85592FC Offset: 0x85592FC VA: 0x85592FC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>..ctor
	|
	|-RVA: 0x855A844 Offset: 0x855A844 VA: 0x855A844
	|-ReadOnlyCollection<double>..ctor
	|
	|-RVA: 0x855BD8C Offset: 0x855BD8C VA: 0x855BD8C
	|-ReadOnlyCollection<EntityInfo>..ctor
	|
	|-RVA: 0x855D37C Offset: 0x855D37C VA: 0x855D37C
	|-ReadOnlyCollection<FCoroutine>..ctor
	|
	|-RVA: 0x855E8C4 Offset: 0x855E8C4 VA: 0x855E8C4
	|-ReadOnlyCollection<Frame>..ctor
	|
	|-RVA: 0x855FE74 Offset: 0x855FE74 VA: 0x855FE74
	|-ReadOnlyCollection<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x8561464 Offset: 0x8561464 VA: 0x8561464
	|-ReadOnlyCollection<short>..ctor
	|
	|-RVA: 0x8562984 Offset: 0x8562984 VA: 0x8562984
	|-ReadOnlyCollection<int>..ctor
	|
	|-RVA: 0x8563EA4 Offset: 0x8563EA4 VA: 0x8563EA4
	|-ReadOnlyCollection<Int32Enum>..ctor
	|
	|-RVA: 0x85653C4 Offset: 0x85653C4 VA: 0x85653C4
	|-ReadOnlyCollection<long>..ctor
	|
	|-RVA: 0x85668E4 Offset: 0x85668E4 VA: 0x85668E4
	|-ReadOnlyCollection<IntPtr>..ctor
	|
	|-RVA: 0x8567E04 Offset: 0x8567E04 VA: 0x8567E04
	|-ReadOnlyCollection<IntervalNode>..ctor
	|
	|-RVA: 0x856934C Offset: 0x856934C VA: 0x856934C
	|-ReadOnlyCollection<IntervalTreeNode>..ctor
	|
	|-RVA: 0x856A93C Offset: 0x856A93C VA: 0x856A93C
	|-ReadOnlyCollection<Matrix4x4>..ctor
	|
	|-RVA: 0x856BF2C Offset: 0x856BF2C VA: 0x856BF2C
	|-ReadOnlyCollection<object>..ctor
	|
	|-RVA: 0x856D42C Offset: 0x856D42C VA: 0x856D42C
	|-ReadOnlyCollection<Playable>..ctor
	|
	|-RVA: 0x856E974 Offset: 0x856E974 VA: 0x856E974
	|-ReadOnlyCollection<PlayableBinding>..ctor
	|
	|-RVA: 0x856FF24 Offset: 0x856FF24 VA: 0x856FF24
	|-ReadOnlyCollection<PropertyMetadata>..ctor
	|
	|-RVA: 0x8571514 Offset: 0x8571514 VA: 0x8571514
	|-ReadOnlyCollection<PropertyMetadata>..ctor
	|
	|-RVA: 0x8572B04 Offset: 0x8572B04 VA: 0x8572B04
	|-ReadOnlyCollection<Quaternion>..ctor
	|
	|-RVA: 0x85740CC Offset: 0x85740CC VA: 0x85740CC
	|-ReadOnlyCollection<RaycastHit>..ctor
	|
	|-RVA: 0x85756C4 Offset: 0x85756C4 VA: 0x85756C4
	|-ReadOnlyCollection<RaycastHit2D>..ctor
	|
	|-RVA: 0x8576CBC Offset: 0x8576CBC VA: 0x8576CBC
	|-ReadOnlyCollection<Rect>..ctor
	|
	|-RVA: 0x8578284 Offset: 0x8578284 VA: 0x8578284
	|-ReadOnlyCollection<ResourceID>..ctor
	|
	|-RVA: 0x85797A4 Offset: 0x85797A4 VA: 0x85797A4
	|-ReadOnlyCollection<sbyte>..ctor
	|
	|-RVA: 0x857ACC4 Offset: 0x857ACC4 VA: 0x857ACC4
	|-ReadOnlyCollection<Scene>..ctor
	|
	|-RVA: 0x857C1E4 Offset: 0x857C1E4 VA: 0x857C1E4
	|-ReadOnlyCollection<float>..ctor
	|
	|-RVA: 0x857D72C Offset: 0x857D72C VA: 0x857D72C
	|-ReadOnlyCollection<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x857EDC4 Offset: 0x857EDC4 VA: 0x857EDC4
	|-ReadOnlyCollection<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x85803B4 Offset: 0x85803B4 VA: 0x85803B4
	|-ReadOnlyCollection<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x85819A4 Offset: 0x85819A4 VA: 0x85819A4
	|-ReadOnlyCollection<UIVertex>..ctor
	|
	|-RVA: 0x858303C Offset: 0x858303C VA: 0x858303C
	|-ReadOnlyCollection<UInt128>..ctor
	|
	|-RVA: 0x8584584 Offset: 0x8584584 VA: 0x8584584
	|-ReadOnlyCollection<ushort>..ctor
	|
	|-RVA: 0x8585AA4 Offset: 0x8585AA4 VA: 0x8585AA4
	|-ReadOnlyCollection<uint>..ctor
	|
	|-RVA: 0x8586FC4 Offset: 0x8586FC4 VA: 0x8586FC4
	|-ReadOnlyCollection<UInt32Enum>..ctor
	|
	|-RVA: 0x85884E4 Offset: 0x85884E4 VA: 0x85884E4
	|-ReadOnlyCollection<ulong>..ctor
	|
	|-RVA: 0x8589A04 Offset: 0x8589A04 VA: 0x8589A04
	|-ReadOnlyCollection<Vector2>..ctor
	|
	|-RVA: 0x858AF64 Offset: 0x858AF64 VA: 0x858AF64
	|-ReadOnlyCollection<Vector2Int>..ctor
	|
	|-RVA: 0x858C484 Offset: 0x858C484 VA: 0x858C484
	|-ReadOnlyCollection<Vector3>..ctor
	|
	|-RVA: 0x858DA34 Offset: 0x858DA34 VA: 0x858DA34
	|-ReadOnlyCollection<Vector4>..ctor
	|
	|-RVA: 0x858EFFC Offset: 0x858EFFC VA: 0x858EFFC
	|-ReadOnlyCollection<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8590544 Offset: 0x8590544 VA: 0x8590544
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8592150 Offset: 0x8592150 VA: 0x8592150
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x8593698 Offset: 0x8593698 VA: 0x8593698
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x8594CA8 Offset: 0x8594CA8 VA: 0x8594CA8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x85961F0 Offset: 0x85961F0 VA: 0x85961F0
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x85977E8 Offset: 0x85977E8 VA: 0x85977E8
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x8598D30 Offset: 0x8598D30 VA: 0x8598D30
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x859A278 Offset: 0x859A278 VA: 0x859A278
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x859B798 Offset: 0x859B798 VA: 0x859B798
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x859CD48 Offset: 0x859CD48 VA: 0x859CD48
	|-ReadOnlyCollection<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x859E418 Offset: 0x859E418 VA: 0x859E418
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x859FA08 Offset: 0x859FA08 VA: 0x859FA08
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x85A0F28 Offset: 0x85A0F28 VA: 0x85A0F28
	|-ReadOnlyCollection<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x85A2448 Offset: 0x85A2448 VA: 0x85A2448
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x85A3A38 Offset: 0x85A3A38 VA: 0x85A3A38
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x85A5028 Offset: 0x85A5028 VA: 0x85A5028
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x85A6588 Offset: 0x85A6588 VA: 0x85A6588
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x85A7B38 Offset: 0x85A7B38 VA: 0x85A7B38
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x85A9058 Offset: 0x85A9058 VA: 0x85A9058
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x85AA608 Offset: 0x85AA608 VA: 0x85AA608
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA144 Offset: 0x84EA144 VA: 0x84EA144
	|-ReadOnlyCollection<ArraySegment<byte>>.get_Count
	|
	|-RVA: 0x84EB68C Offset: 0x84EB68C VA: 0x84EB68C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.get_Count
	|
	|-RVA: 0x84ECC7C Offset: 0x84ECC7C VA: 0x84ECC7C
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.get_Count
	|
	|-RVA: 0x84EE22C Offset: 0x84EE22C VA: 0x84EE22C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.get_Count
	|
	|-RVA: 0x84EF74C Offset: 0x84EF74C VA: 0x84EF74C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.get_Count
	|
	|-RVA: 0x84F0CFC Offset: 0x84F0CFC VA: 0x84F0CFC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.get_Count
	|
	|-RVA: 0x84F221C Offset: 0x84F221C VA: 0x84F221C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.get_Count
	|
	|-RVA: 0x84F373C Offset: 0x84F373C VA: 0x84F373C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.get_Count
	|
	|-RVA: 0x84F4C5C Offset: 0x84F4C5C VA: 0x84F4C5C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.get_Count
	|
	|-RVA: 0x84F61A4 Offset: 0x84F61A4 VA: 0x84F61A4
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.get_Count
	|
	|-RVA: 0x84F76C4 Offset: 0x84F76C4 VA: 0x84F76C4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.get_Count
	|
	|-RVA: 0x84F8C0C Offset: 0x84F8C0C VA: 0x84F8C0C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.get_Count
	|
	|-RVA: 0x84FA154 Offset: 0x84FA154 VA: 0x84FA154
	|-ReadOnlyCollection<KeyValuePair<object, int>>.get_Count
	|
	|-RVA: 0x84FB69C Offset: 0x84FB69C VA: 0x84FB69C
	|-ReadOnlyCollection<KeyValuePair<object, long>>.get_Count
	|
	|-RVA: 0x84FCBE4 Offset: 0x84FCBE4 VA: 0x84FCBE4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x84FE12C Offset: 0x84FE12C VA: 0x84FE12C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.get_Count
	|
	|-RVA: 0x84FF674 Offset: 0x84FF674 VA: 0x84FF674
	|-ReadOnlyCollection<KeyValuePair<float, object>>.get_Count
	|
	|-RVA: 0x8500BBC Offset: 0x8500BBC VA: 0x8500BBC
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.get_Count
	|
	|-RVA: 0x85020DC Offset: 0x85020DC VA: 0x85020DC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.get_Count
	|
	|-RVA: 0x85035FC Offset: 0x85035FC VA: 0x85035FC
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.get_Count
	|
	|-RVA: 0x8504B44 Offset: 0x8504B44 VA: 0x8504B44
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.get_Count
	|
	|-RVA: 0x8506064 Offset: 0x8506064 VA: 0x8506064
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.get_Count
	|
	|-RVA: 0x850762C Offset: 0x850762C VA: 0x850762C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.get_Count
	|
	|-RVA: 0x8508C1C Offset: 0x8508C1C VA: 0x8508C1C
	|-ReadOnlyCollection<AnimatorClipInfo>.get_Count
	|
	|-RVA: 0x850A13C Offset: 0x850A13C VA: 0x850A13C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.get_Count
	|
	|-RVA: 0x850B6A4 Offset: 0x850B6A4 VA: 0x850B6A4
	|-ReadOnlyCollection<BoneWeight>.get_Count
	|
	|-RVA: 0x850CC54 Offset: 0x850CC54 VA: 0x850CC54
	|-ReadOnlyCollection<bool>.get_Count
	|
	|-RVA: 0x850E174 Offset: 0x850E174 VA: 0x850E174
	|-ReadOnlyCollection<Bounds>.get_Count
	|
	|-RVA: 0x850F764 Offset: 0x850F764 VA: 0x850F764
	|-ReadOnlyCollection<byte>.get_Count
	|
	|-RVA: 0x8510C84 Offset: 0x8510C84 VA: 0x8510C84
	|-ReadOnlyCollection<char>.get_Count
	|
	|-RVA: 0x85121A4 Offset: 0x85121A4 VA: 0x85121A4
	|-ReadOnlyCollection<Color>.get_Count
	|
	|-RVA: 0x8553C68 Offset: 0x8553C68 VA: 0x8553C68
	|-ReadOnlyCollection<Color32>.get_Count
	|
	|-RVA: 0x8555188 Offset: 0x8555188 VA: 0x8555188
	|-ReadOnlyCollection<CombineInstance>.get_Count
	|
	|-RVA: 0x8556820 Offset: 0x8556820 VA: 0x8556820
	|-ReadOnlyCollection<ConstraintSource>.get_Count
	|
	|-RVA: 0x8557D68 Offset: 0x8557D68 VA: 0x8557D68
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.get_Count
	|
	|-RVA: 0x8559358 Offset: 0x8559358 VA: 0x8559358
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.get_Count
	|
	|-RVA: 0x855A8A0 Offset: 0x855A8A0 VA: 0x855A8A0
	|-ReadOnlyCollection<double>.get_Count
	|
	|-RVA: 0x855BDE8 Offset: 0x855BDE8 VA: 0x855BDE8
	|-ReadOnlyCollection<EntityInfo>.get_Count
	|
	|-RVA: 0x855D3D8 Offset: 0x855D3D8 VA: 0x855D3D8
	|-ReadOnlyCollection<FCoroutine>.get_Count
	|
	|-RVA: 0x855E920 Offset: 0x855E920 VA: 0x855E920
	|-ReadOnlyCollection<Frame>.get_Count
	|
	|-RVA: 0x855FED0 Offset: 0x855FED0 VA: 0x855FED0
	|-ReadOnlyCollection<HMGPJFPFGNN>.get_Count
	|
	|-RVA: 0x85614C0 Offset: 0x85614C0 VA: 0x85614C0
	|-ReadOnlyCollection<short>.get_Count
	|
	|-RVA: 0x85629E0 Offset: 0x85629E0 VA: 0x85629E0
	|-ReadOnlyCollection<int>.get_Count
	|
	|-RVA: 0x8563F00 Offset: 0x8563F00 VA: 0x8563F00
	|-ReadOnlyCollection<Int32Enum>.get_Count
	|
	|-RVA: 0x8565420 Offset: 0x8565420 VA: 0x8565420
	|-ReadOnlyCollection<long>.get_Count
	|
	|-RVA: 0x8566940 Offset: 0x8566940 VA: 0x8566940
	|-ReadOnlyCollection<IntPtr>.get_Count
	|
	|-RVA: 0x8567E60 Offset: 0x8567E60 VA: 0x8567E60
	|-ReadOnlyCollection<IntervalNode>.get_Count
	|
	|-RVA: 0x85693A8 Offset: 0x85693A8 VA: 0x85693A8
	|-ReadOnlyCollection<IntervalTreeNode>.get_Count
	|
	|-RVA: 0x856A998 Offset: 0x856A998 VA: 0x856A998
	|-ReadOnlyCollection<Matrix4x4>.get_Count
	|
	|-RVA: 0x856BF88 Offset: 0x856BF88 VA: 0x856BF88
	|-ReadOnlyCollection<object>.get_Count
	|
	|-RVA: 0x856D488 Offset: 0x856D488 VA: 0x856D488
	|-ReadOnlyCollection<Playable>.get_Count
	|
	|-RVA: 0x856E9D0 Offset: 0x856E9D0 VA: 0x856E9D0
	|-ReadOnlyCollection<PlayableBinding>.get_Count
	|
	|-RVA: 0x856FF80 Offset: 0x856FF80 VA: 0x856FF80
	|-ReadOnlyCollection<PropertyMetadata>.get_Count
	|
	|-RVA: 0x8571570 Offset: 0x8571570 VA: 0x8571570
	|-ReadOnlyCollection<PropertyMetadata>.get_Count
	|
	|-RVA: 0x8572B60 Offset: 0x8572B60 VA: 0x8572B60
	|-ReadOnlyCollection<Quaternion>.get_Count
	|
	|-RVA: 0x8574128 Offset: 0x8574128 VA: 0x8574128
	|-ReadOnlyCollection<RaycastHit>.get_Count
	|
	|-RVA: 0x8575720 Offset: 0x8575720 VA: 0x8575720
	|-ReadOnlyCollection<RaycastHit2D>.get_Count
	|
	|-RVA: 0x8576D18 Offset: 0x8576D18 VA: 0x8576D18
	|-ReadOnlyCollection<Rect>.get_Count
	|
	|-RVA: 0x85782E0 Offset: 0x85782E0 VA: 0x85782E0
	|-ReadOnlyCollection<ResourceID>.get_Count
	|
	|-RVA: 0x8579800 Offset: 0x8579800 VA: 0x8579800
	|-ReadOnlyCollection<sbyte>.get_Count
	|
	|-RVA: 0x857AD20 Offset: 0x857AD20 VA: 0x857AD20
	|-ReadOnlyCollection<Scene>.get_Count
	|
	|-RVA: 0x857C240 Offset: 0x857C240 VA: 0x857C240
	|-ReadOnlyCollection<float>.get_Count
	|
	|-RVA: 0x857D788 Offset: 0x857D788 VA: 0x857D788
	|-ReadOnlyCollection<SphericalHarmonicsL2>.get_Count
	|
	|-RVA: 0x857EE20 Offset: 0x857EE20 VA: 0x857EE20
	|-ReadOnlyCollection<SubMeshDescriptor>.get_Count
	|
	|-RVA: 0x8580410 Offset: 0x8580410 VA: 0x8580410
	|-ReadOnlyCollection<UGCBytecodeInstruction>.get_Count
	|
	|-RVA: 0x8581A00 Offset: 0x8581A00 VA: 0x8581A00
	|-ReadOnlyCollection<UIVertex>.get_Count
	|
	|-RVA: 0x8583098 Offset: 0x8583098 VA: 0x8583098
	|-ReadOnlyCollection<UInt128>.get_Count
	|
	|-RVA: 0x85845E0 Offset: 0x85845E0 VA: 0x85845E0
	|-ReadOnlyCollection<ushort>.get_Count
	|
	|-RVA: 0x8585B00 Offset: 0x8585B00 VA: 0x8585B00
	|-ReadOnlyCollection<uint>.get_Count
	|
	|-RVA: 0x8587020 Offset: 0x8587020 VA: 0x8587020
	|-ReadOnlyCollection<UInt32Enum>.get_Count
	|
	|-RVA: 0x8588540 Offset: 0x8588540 VA: 0x8588540
	|-ReadOnlyCollection<ulong>.get_Count
	|
	|-RVA: 0x8589A60 Offset: 0x8589A60 VA: 0x8589A60
	|-ReadOnlyCollection<Vector2>.get_Count
	|
	|-RVA: 0x858AFC0 Offset: 0x858AFC0 VA: 0x858AFC0
	|-ReadOnlyCollection<Vector2Int>.get_Count
	|
	|-RVA: 0x858C4E0 Offset: 0x858C4E0 VA: 0x858C4E0
	|-ReadOnlyCollection<Vector3>.get_Count
	|
	|-RVA: 0x858DA90 Offset: 0x858DA90 VA: 0x858DA90
	|-ReadOnlyCollection<Vector4>.get_Count
	|
	|-RVA: 0x858F058 Offset: 0x858F058 VA: 0x858F058
	|-ReadOnlyCollection<VertexAttributeDescriptor>.get_Count
	|
	|-RVA: 0x85905A0 Offset: 0x85905A0 VA: 0x85905A0
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x85921AC Offset: 0x85921AC VA: 0x85921AC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.get_Count
	|
	|-RVA: 0x85936F4 Offset: 0x85936F4 VA: 0x85936F4
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.get_Count
	|
	|-RVA: 0x8594D04 Offset: 0x8594D04 VA: 0x8594D04
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.get_Count
	|
	|-RVA: 0x859624C Offset: 0x859624C VA: 0x859624C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.get_Count
	|
	|-RVA: 0x8597844 Offset: 0x8597844 VA: 0x8597844
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.get_Count
	|
	|-RVA: 0x8598D8C Offset: 0x8598D8C VA: 0x8598D8C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.get_Count
	|
	|-RVA: 0x859A2D4 Offset: 0x859A2D4 VA: 0x859A2D4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.get_Count
	|
	|-RVA: 0x859B7F4 Offset: 0x859B7F4 VA: 0x859B7F4
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.get_Count
	|
	|-RVA: 0x859CDA4 Offset: 0x859CDA4 VA: 0x859CDA4
	|-ReadOnlyCollection<ParticleSystem.Particle>.get_Count
	|
	|-RVA: 0x859E474 Offset: 0x859E474 VA: 0x859E474
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.get_Count
	|
	|-RVA: 0x859FA64 Offset: 0x859FA64 VA: 0x859FA64
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.get_Count
	|
	|-RVA: 0x85A0F84 Offset: 0x85A0F84 VA: 0x85A0F84
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.get_Count
	|
	|-RVA: 0x85A24A4 Offset: 0x85A24A4 VA: 0x85A24A4
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.get_Count
	|
	|-RVA: 0x85A3A94 Offset: 0x85A3A94 VA: 0x85A3A94
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.get_Count
	|
	|-RVA: 0x85A5084 Offset: 0x85A5084 VA: 0x85A5084
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Count
	|
	|-RVA: 0x85A65E4 Offset: 0x85A65E4 VA: 0x85A65E4
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.get_Count
	|
	|-RVA: 0x85A7B94 Offset: 0x85A7B94 VA: 0x85A7B94
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.get_Count
	|
	|-RVA: 0x85A90B4 Offset: 0x85A90B4 VA: 0x85A90B4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.get_Count
	|
	|-RVA: 0x85AA664 Offset: 0x85AA664 VA: 0x85AA664
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA23C Offset: 0x84EA23C VA: 0x84EA23C
	|-ReadOnlyCollection<ArraySegment<byte>>.get_Item
	|
	|-RVA: 0x84EB784 Offset: 0x84EB784 VA: 0x84EB784
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.get_Item
	|
	|-RVA: 0x84ECD74 Offset: 0x84ECD74 VA: 0x84ECD74
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.get_Item
	|
	|-RVA: 0x84EE324 Offset: 0x84EE324 VA: 0x84EE324
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.get_Item
	|
	|-RVA: 0x84EF844 Offset: 0x84EF844 VA: 0x84EF844
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.get_Item
	|
	|-RVA: 0x84F0DF4 Offset: 0x84F0DF4 VA: 0x84F0DF4
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.get_Item
	|
	|-RVA: 0x84F2314 Offset: 0x84F2314 VA: 0x84F2314
	|-ReadOnlyCollection<KeyValuePair<int, short>>.get_Item
	|
	|-RVA: 0x84F3834 Offset: 0x84F3834 VA: 0x84F3834
	|-ReadOnlyCollection<KeyValuePair<int, int>>.get_Item
	|
	|-RVA: 0x84F4D54 Offset: 0x84F4D54 VA: 0x84F4D54
	|-ReadOnlyCollection<KeyValuePair<int, object>>.get_Item
	|
	|-RVA: 0x84F629C Offset: 0x84F629C VA: 0x84F629C
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.get_Item
	|
	|-RVA: 0x84F77BC Offset: 0x84F77BC VA: 0x84F77BC
	|-ReadOnlyCollection<KeyValuePair<long, object>>.get_Item
	|
	|-RVA: 0x84F8D04 Offset: 0x84F8D04 VA: 0x84F8D04
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.get_Item
	|
	|-RVA: 0x84FA24C Offset: 0x84FA24C VA: 0x84FA24C
	|-ReadOnlyCollection<KeyValuePair<object, int>>.get_Item
	|
	|-RVA: 0x84FB794 Offset: 0x84FB794 VA: 0x84FB794
	|-ReadOnlyCollection<KeyValuePair<object, long>>.get_Item
	|
	|-RVA: 0x84FCCDC Offset: 0x84FCCDC VA: 0x84FCCDC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x84FE224 Offset: 0x84FE224 VA: 0x84FE224
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.get_Item
	|
	|-RVA: 0x84FF76C Offset: 0x84FF76C VA: 0x84FF76C
	|-ReadOnlyCollection<KeyValuePair<float, object>>.get_Item
	|
	|-RVA: 0x8500CB4 Offset: 0x8500CB4 VA: 0x8500CB4
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.get_Item
	|
	|-RVA: 0x85021D4 Offset: 0x85021D4 VA: 0x85021D4
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.get_Item
	|
	|-RVA: 0x85036F4 Offset: 0x85036F4 VA: 0x85036F4
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.get_Item
	|
	|-RVA: 0x8504C3C Offset: 0x8504C3C VA: 0x8504C3C
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.get_Item
	|
	|-RVA: 0x850615C Offset: 0x850615C VA: 0x850615C
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.get_Item
	|
	|-RVA: 0x8507724 Offset: 0x8507724 VA: 0x8507724
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.get_Item
	|
	|-RVA: 0x8508D14 Offset: 0x8508D14 VA: 0x8508D14
	|-ReadOnlyCollection<AnimatorClipInfo>.get_Item
	|
	|-RVA: 0x850A234 Offset: 0x850A234 VA: 0x850A234
	|-ReadOnlyCollection<AnimatorClipInfoEx>.get_Item
	|
	|-RVA: 0x850B79C Offset: 0x850B79C VA: 0x850B79C
	|-ReadOnlyCollection<BoneWeight>.get_Item
	|
	|-RVA: 0x850CD4C Offset: 0x850CD4C VA: 0x850CD4C
	|-ReadOnlyCollection<bool>.get_Item
	|
	|-RVA: 0x850E26C Offset: 0x850E26C VA: 0x850E26C
	|-ReadOnlyCollection<Bounds>.get_Item
	|
	|-RVA: 0x850F85C Offset: 0x850F85C VA: 0x850F85C
	|-ReadOnlyCollection<byte>.get_Item
	|
	|-RVA: 0x8510D7C Offset: 0x8510D7C VA: 0x8510D7C
	|-ReadOnlyCollection<char>.get_Item
	|
	|-RVA: 0x851229C Offset: 0x851229C VA: 0x851229C
	|-ReadOnlyCollection<Color>.get_Item
	|
	|-RVA: 0x8553D60 Offset: 0x8553D60 VA: 0x8553D60
	|-ReadOnlyCollection<Color32>.get_Item
	|
	|-RVA: 0x8555280 Offset: 0x8555280 VA: 0x8555280
	|-ReadOnlyCollection<CombineInstance>.get_Item
	|
	|-RVA: 0x8556918 Offset: 0x8556918 VA: 0x8556918
	|-ReadOnlyCollection<ConstraintSource>.get_Item
	|
	|-RVA: 0x8557E60 Offset: 0x8557E60 VA: 0x8557E60
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.get_Item
	|
	|-RVA: 0x8559450 Offset: 0x8559450 VA: 0x8559450
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.get_Item
	|
	|-RVA: 0x855A998 Offset: 0x855A998 VA: 0x855A998
	|-ReadOnlyCollection<double>.get_Item
	|
	|-RVA: 0x855BEE0 Offset: 0x855BEE0 VA: 0x855BEE0
	|-ReadOnlyCollection<EntityInfo>.get_Item
	|
	|-RVA: 0x855D4D0 Offset: 0x855D4D0 VA: 0x855D4D0
	|-ReadOnlyCollection<FCoroutine>.get_Item
	|
	|-RVA: 0x855EA18 Offset: 0x855EA18 VA: 0x855EA18
	|-ReadOnlyCollection<Frame>.get_Item
	|
	|-RVA: 0x855FFC8 Offset: 0x855FFC8 VA: 0x855FFC8
	|-ReadOnlyCollection<HMGPJFPFGNN>.get_Item
	|
	|-RVA: 0x85615B8 Offset: 0x85615B8 VA: 0x85615B8
	|-ReadOnlyCollection<short>.get_Item
	|
	|-RVA: 0x8562AD8 Offset: 0x8562AD8 VA: 0x8562AD8
	|-ReadOnlyCollection<int>.get_Item
	|
	|-RVA: 0x8563FF8 Offset: 0x8563FF8 VA: 0x8563FF8
	|-ReadOnlyCollection<Int32Enum>.get_Item
	|
	|-RVA: 0x8565518 Offset: 0x8565518 VA: 0x8565518
	|-ReadOnlyCollection<long>.get_Item
	|
	|-RVA: 0x8566A38 Offset: 0x8566A38 VA: 0x8566A38
	|-ReadOnlyCollection<IntPtr>.get_Item
	|
	|-RVA: 0x8567F58 Offset: 0x8567F58 VA: 0x8567F58
	|-ReadOnlyCollection<IntervalNode>.get_Item
	|
	|-RVA: 0x85694A0 Offset: 0x85694A0 VA: 0x85694A0
	|-ReadOnlyCollection<IntervalTreeNode>.get_Item
	|
	|-RVA: 0x856AA90 Offset: 0x856AA90 VA: 0x856AA90
	|-ReadOnlyCollection<Matrix4x4>.get_Item
	|
	|-RVA: 0x856C080 Offset: 0x856C080 VA: 0x856C080
	|-ReadOnlyCollection<object>.get_Item
	|
	|-RVA: 0x856D580 Offset: 0x856D580 VA: 0x856D580
	|-ReadOnlyCollection<Playable>.get_Item
	|
	|-RVA: 0x856EAC8 Offset: 0x856EAC8 VA: 0x856EAC8
	|-ReadOnlyCollection<PlayableBinding>.get_Item
	|
	|-RVA: 0x8570078 Offset: 0x8570078 VA: 0x8570078
	|-ReadOnlyCollection<PropertyMetadata>.get_Item
	|
	|-RVA: 0x8571668 Offset: 0x8571668 VA: 0x8571668
	|-ReadOnlyCollection<PropertyMetadata>.get_Item
	|
	|-RVA: 0x8572C58 Offset: 0x8572C58 VA: 0x8572C58
	|-ReadOnlyCollection<Quaternion>.get_Item
	|
	|-RVA: 0x8574220 Offset: 0x8574220 VA: 0x8574220
	|-ReadOnlyCollection<RaycastHit>.get_Item
	|
	|-RVA: 0x8575818 Offset: 0x8575818 VA: 0x8575818
	|-ReadOnlyCollection<RaycastHit2D>.get_Item
	|
	|-RVA: 0x8576E10 Offset: 0x8576E10 VA: 0x8576E10
	|-ReadOnlyCollection<Rect>.get_Item
	|
	|-RVA: 0x85783D8 Offset: 0x85783D8 VA: 0x85783D8
	|-ReadOnlyCollection<ResourceID>.get_Item
	|
	|-RVA: 0x85798F8 Offset: 0x85798F8 VA: 0x85798F8
	|-ReadOnlyCollection<sbyte>.get_Item
	|
	|-RVA: 0x857AE18 Offset: 0x857AE18 VA: 0x857AE18
	|-ReadOnlyCollection<Scene>.get_Item
	|
	|-RVA: 0x857C338 Offset: 0x857C338 VA: 0x857C338
	|-ReadOnlyCollection<float>.get_Item
	|
	|-RVA: 0x857D880 Offset: 0x857D880 VA: 0x857D880
	|-ReadOnlyCollection<SphericalHarmonicsL2>.get_Item
	|
	|-RVA: 0x857EF18 Offset: 0x857EF18 VA: 0x857EF18
	|-ReadOnlyCollection<SubMeshDescriptor>.get_Item
	|
	|-RVA: 0x8580508 Offset: 0x8580508 VA: 0x8580508
	|-ReadOnlyCollection<UGCBytecodeInstruction>.get_Item
	|
	|-RVA: 0x8581AF8 Offset: 0x8581AF8 VA: 0x8581AF8
	|-ReadOnlyCollection<UIVertex>.get_Item
	|
	|-RVA: 0x8583190 Offset: 0x8583190 VA: 0x8583190
	|-ReadOnlyCollection<UInt128>.get_Item
	|
	|-RVA: 0x85846D8 Offset: 0x85846D8 VA: 0x85846D8
	|-ReadOnlyCollection<ushort>.get_Item
	|
	|-RVA: 0x8585BF8 Offset: 0x8585BF8 VA: 0x8585BF8
	|-ReadOnlyCollection<uint>.get_Item
	|
	|-RVA: 0x8587118 Offset: 0x8587118 VA: 0x8587118
	|-ReadOnlyCollection<UInt32Enum>.get_Item
	|
	|-RVA: 0x8588638 Offset: 0x8588638 VA: 0x8588638
	|-ReadOnlyCollection<ulong>.get_Item
	|
	|-RVA: 0x8589B58 Offset: 0x8589B58 VA: 0x8589B58
	|-ReadOnlyCollection<Vector2>.get_Item
	|
	|-RVA: 0x858B0B8 Offset: 0x858B0B8 VA: 0x858B0B8
	|-ReadOnlyCollection<Vector2Int>.get_Item
	|
	|-RVA: 0x858C5D8 Offset: 0x858C5D8 VA: 0x858C5D8
	|-ReadOnlyCollection<Vector3>.get_Item
	|
	|-RVA: 0x858DB88 Offset: 0x858DB88 VA: 0x858DB88
	|-ReadOnlyCollection<Vector4>.get_Item
	|
	|-RVA: 0x858F150 Offset: 0x858F150 VA: 0x858F150
	|-ReadOnlyCollection<VertexAttributeDescriptor>.get_Item
	|
	|-RVA: 0x8590698 Offset: 0x8590698 VA: 0x8590698
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Item
	|
	|-RVA: 0x85922A4 Offset: 0x85922A4 VA: 0x85922A4
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.get_Item
	|
	|-RVA: 0x85937EC Offset: 0x85937EC VA: 0x85937EC
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.get_Item
	|
	|-RVA: 0x8594DFC Offset: 0x8594DFC VA: 0x8594DFC
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.get_Item
	|
	|-RVA: 0x8596344 Offset: 0x8596344 VA: 0x8596344
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.get_Item
	|
	|-RVA: 0x859793C Offset: 0x859793C VA: 0x859793C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.get_Item
	|
	|-RVA: 0x8598E84 Offset: 0x8598E84 VA: 0x8598E84
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.get_Item
	|
	|-RVA: 0x859A3CC Offset: 0x859A3CC VA: 0x859A3CC
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.get_Item
	|
	|-RVA: 0x859B8EC Offset: 0x859B8EC VA: 0x859B8EC
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.get_Item
	|
	|-RVA: 0x859CE9C Offset: 0x859CE9C VA: 0x859CE9C
	|-ReadOnlyCollection<ParticleSystem.Particle>.get_Item
	|
	|-RVA: 0x859E56C Offset: 0x859E56C VA: 0x859E56C
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.get_Item
	|
	|-RVA: 0x859FB5C Offset: 0x859FB5C VA: 0x859FB5C
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.get_Item
	|
	|-RVA: 0x85A107C Offset: 0x85A107C VA: 0x85A107C
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.get_Item
	|
	|-RVA: 0x85A259C Offset: 0x85A259C VA: 0x85A259C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.get_Item
	|
	|-RVA: 0x85A3B8C Offset: 0x85A3B8C VA: 0x85A3B8C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.get_Item
	|
	|-RVA: 0x85A517C Offset: 0x85A517C VA: 0x85A517C
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Item
	|
	|-RVA: 0x85A66DC Offset: 0x85A66DC VA: 0x85A66DC
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.get_Item
	|
	|-RVA: 0x85A7C8C Offset: 0x85A7C8C VA: 0x85A7C8C
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.get_Item
	|
	|-RVA: 0x85A91AC Offset: 0x85A91AC VA: 0x85A91AC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.get_Item
	|
	|-RVA: 0x85AA75C Offset: 0x85AA75C VA: 0x85AA75C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA328 Offset: 0x84EA328 VA: 0x84EA328
	|-ReadOnlyCollection<ArraySegment<byte>>.Contains
	|
	|-RVA: 0x84EB880 Offset: 0x84EB880 VA: 0x84EB880
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.Contains
	|
	|-RVA: 0x84ECE70 Offset: 0x84ECE70 VA: 0x84ECE70
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.Contains
	|
	|-RVA: 0x84EE410 Offset: 0x84EE410 VA: 0x84EE410
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.Contains
	|
	|-RVA: 0x84EF940 Offset: 0x84EF940 VA: 0x84EF940
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.Contains
	|
	|-RVA: 0x84F0EE0 Offset: 0x84F0EE0 VA: 0x84F0EE0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.Contains
	|
	|-RVA: 0x84F2400 Offset: 0x84F2400 VA: 0x84F2400
	|-ReadOnlyCollection<KeyValuePair<int, short>>.Contains
	|
	|-RVA: 0x84F3920 Offset: 0x84F3920 VA: 0x84F3920
	|-ReadOnlyCollection<KeyValuePair<int, int>>.Contains
	|
	|-RVA: 0x84F4E40 Offset: 0x84F4E40 VA: 0x84F4E40
	|-ReadOnlyCollection<KeyValuePair<int, object>>.Contains
	|
	|-RVA: 0x84F6388 Offset: 0x84F6388 VA: 0x84F6388
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.Contains
	|
	|-RVA: 0x84F78A8 Offset: 0x84F78A8 VA: 0x84F78A8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.Contains
	|
	|-RVA: 0x84F8DF0 Offset: 0x84F8DF0 VA: 0x84F8DF0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.Contains
	|
	|-RVA: 0x84FA338 Offset: 0x84FA338 VA: 0x84FA338
	|-ReadOnlyCollection<KeyValuePair<object, int>>.Contains
	|
	|-RVA: 0x84FB880 Offset: 0x84FB880 VA: 0x84FB880
	|-ReadOnlyCollection<KeyValuePair<object, long>>.Contains
	|
	|-RVA: 0x84FCDC8 Offset: 0x84FCDC8 VA: 0x84FCDC8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.Contains
	|
	|-RVA: 0x84FE310 Offset: 0x84FE310 VA: 0x84FE310
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.Contains
	|
	|-RVA: 0x84FF858 Offset: 0x84FF858 VA: 0x84FF858
	|-ReadOnlyCollection<KeyValuePair<float, object>>.Contains
	|
	|-RVA: 0x8500DA0 Offset: 0x8500DA0 VA: 0x8500DA0
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.Contains
	|
	|-RVA: 0x85022C0 Offset: 0x85022C0 VA: 0x85022C0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.Contains
	|
	|-RVA: 0x85037E0 Offset: 0x85037E0 VA: 0x85037E0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.Contains
	|
	|-RVA: 0x8504D28 Offset: 0x8504D28 VA: 0x8504D28
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.Contains
	|
	|-RVA: 0x8506248 Offset: 0x8506248 VA: 0x8506248
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.Contains
	|
	|-RVA: 0x8507820 Offset: 0x8507820 VA: 0x8507820
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.Contains
	|
	|-RVA: 0x8508E00 Offset: 0x8508E00 VA: 0x8508E00
	|-ReadOnlyCollection<AnimatorClipInfo>.Contains
	|
	|-RVA: 0x850A328 Offset: 0x850A328 VA: 0x850A328
	|-ReadOnlyCollection<AnimatorClipInfoEx>.Contains
	|
	|-RVA: 0x850B898 Offset: 0x850B898 VA: 0x850B898
	|-ReadOnlyCollection<BoneWeight>.Contains
	|
	|-RVA: 0x850CE38 Offset: 0x850CE38 VA: 0x850CE38
	|-ReadOnlyCollection<bool>.Contains
	|
	|-RVA: 0x850E368 Offset: 0x850E368 VA: 0x850E368
	|-ReadOnlyCollection<Bounds>.Contains
	|
	|-RVA: 0x850F948 Offset: 0x850F948 VA: 0x850F948
	|-ReadOnlyCollection<byte>.Contains
	|
	|-RVA: 0x8510E68 Offset: 0x8510E68 VA: 0x8510E68
	|-ReadOnlyCollection<char>.Contains
	|
	|-RVA: 0x8512388 Offset: 0x8512388 VA: 0x8512388
	|-ReadOnlyCollection<Color>.Contains
	|
	|-RVA: 0x8553E4C Offset: 0x8553E4C VA: 0x8553E4C
	|-ReadOnlyCollection<Color32>.Contains
	|
	|-RVA: 0x855537C Offset: 0x855537C VA: 0x855537C
	|-ReadOnlyCollection<CombineInstance>.Contains
	|
	|-RVA: 0x8556A04 Offset: 0x8556A04 VA: 0x8556A04
	|-ReadOnlyCollection<ConstraintSource>.Contains
	|
	|-RVA: 0x8557F5C Offset: 0x8557F5C VA: 0x8557F5C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.Contains
	|
	|-RVA: 0x855953C Offset: 0x855953C VA: 0x855953C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.Contains
	|
	|-RVA: 0x855AA84 Offset: 0x855AA84 VA: 0x855AA84
	|-ReadOnlyCollection<double>.Contains
	|
	|-RVA: 0x855BFDC Offset: 0x855BFDC VA: 0x855BFDC
	|-ReadOnlyCollection<EntityInfo>.Contains
	|
	|-RVA: 0x855D5BC Offset: 0x855D5BC VA: 0x855D5BC
	|-ReadOnlyCollection<FCoroutine>.Contains
	|
	|-RVA: 0x855EB14 Offset: 0x855EB14 VA: 0x855EB14
	|-ReadOnlyCollection<Frame>.Contains
	|
	|-RVA: 0x85600C4 Offset: 0x85600C4 VA: 0x85600C4
	|-ReadOnlyCollection<HMGPJFPFGNN>.Contains
	|
	|-RVA: 0x85616A4 Offset: 0x85616A4 VA: 0x85616A4
	|-ReadOnlyCollection<short>.Contains
	|
	|-RVA: 0x8562BC4 Offset: 0x8562BC4 VA: 0x8562BC4
	|-ReadOnlyCollection<int>.Contains
	|
	|-RVA: 0x85640E4 Offset: 0x85640E4 VA: 0x85640E4
	|-ReadOnlyCollection<Int32Enum>.Contains
	|
	|-RVA: 0x8565604 Offset: 0x8565604 VA: 0x8565604
	|-ReadOnlyCollection<long>.Contains
	|
	|-RVA: 0x8566B24 Offset: 0x8566B24 VA: 0x8566B24
	|-ReadOnlyCollection<IntPtr>.Contains
	|
	|-RVA: 0x8568044 Offset: 0x8568044 VA: 0x8568044
	|-ReadOnlyCollection<IntervalNode>.Contains
	|
	|-RVA: 0x856959C Offset: 0x856959C VA: 0x856959C
	|-ReadOnlyCollection<IntervalTreeNode>.Contains
	|
	|-RVA: 0x856AB8C Offset: 0x856AB8C VA: 0x856AB8C
	|-ReadOnlyCollection<Matrix4x4>.Contains
	|
	|-RVA: 0x856C16C Offset: 0x856C16C VA: 0x856C16C
	|-ReadOnlyCollection<object>.Contains
	|
	|-RVA: 0x856D66C Offset: 0x856D66C VA: 0x856D66C
	|-ReadOnlyCollection<Playable>.Contains
	|
	|-RVA: 0x856EBC4 Offset: 0x856EBC4 VA: 0x856EBC4
	|-ReadOnlyCollection<PlayableBinding>.Contains
	|
	|-RVA: 0x8570174 Offset: 0x8570174 VA: 0x8570174
	|-ReadOnlyCollection<PropertyMetadata>.Contains
	|
	|-RVA: 0x8571764 Offset: 0x8571764 VA: 0x8571764
	|-ReadOnlyCollection<PropertyMetadata>.Contains
	|
	|-RVA: 0x8572D44 Offset: 0x8572D44 VA: 0x8572D44
	|-ReadOnlyCollection<Quaternion>.Contains
	|
	|-RVA: 0x857431C Offset: 0x857431C VA: 0x857431C
	|-ReadOnlyCollection<RaycastHit>.Contains
	|
	|-RVA: 0x8575914 Offset: 0x8575914 VA: 0x8575914
	|-ReadOnlyCollection<RaycastHit2D>.Contains
	|
	|-RVA: 0x8576EFC Offset: 0x8576EFC VA: 0x8576EFC
	|-ReadOnlyCollection<Rect>.Contains
	|
	|-RVA: 0x85784C4 Offset: 0x85784C4 VA: 0x85784C4
	|-ReadOnlyCollection<ResourceID>.Contains
	|
	|-RVA: 0x85799E4 Offset: 0x85799E4 VA: 0x85799E4
	|-ReadOnlyCollection<sbyte>.Contains
	|
	|-RVA: 0x857AF04 Offset: 0x857AF04 VA: 0x857AF04
	|-ReadOnlyCollection<Scene>.Contains
	|
	|-RVA: 0x857C424 Offset: 0x857C424 VA: 0x857C424
	|-ReadOnlyCollection<float>.Contains
	|
	|-RVA: 0x857D97C Offset: 0x857D97C VA: 0x857D97C
	|-ReadOnlyCollection<SphericalHarmonicsL2>.Contains
	|
	|-RVA: 0x857F014 Offset: 0x857F014 VA: 0x857F014
	|-ReadOnlyCollection<SubMeshDescriptor>.Contains
	|
	|-RVA: 0x8580604 Offset: 0x8580604 VA: 0x8580604
	|-ReadOnlyCollection<UGCBytecodeInstruction>.Contains
	|
	|-RVA: 0x8581BF4 Offset: 0x8581BF4 VA: 0x8581BF4
	|-ReadOnlyCollection<UIVertex>.Contains
	|
	|-RVA: 0x858327C Offset: 0x858327C VA: 0x858327C
	|-ReadOnlyCollection<UInt128>.Contains
	|
	|-RVA: 0x85847C4 Offset: 0x85847C4 VA: 0x85847C4
	|-ReadOnlyCollection<ushort>.Contains
	|
	|-RVA: 0x8585CE4 Offset: 0x8585CE4 VA: 0x8585CE4
	|-ReadOnlyCollection<uint>.Contains
	|
	|-RVA: 0x8587204 Offset: 0x8587204 VA: 0x8587204
	|-ReadOnlyCollection<UInt32Enum>.Contains
	|
	|-RVA: 0x8588724 Offset: 0x8588724 VA: 0x8588724
	|-ReadOnlyCollection<ulong>.Contains
	|
	|-RVA: 0x8589C44 Offset: 0x8589C44 VA: 0x8589C44
	|-ReadOnlyCollection<Vector2>.Contains
	|
	|-RVA: 0x858B1A4 Offset: 0x858B1A4 VA: 0x858B1A4
	|-ReadOnlyCollection<Vector2Int>.Contains
	|
	|-RVA: 0x858C6C4 Offset: 0x858C6C4 VA: 0x858C6C4
	|-ReadOnlyCollection<Vector3>.Contains
	|
	|-RVA: 0x858DC74 Offset: 0x858DC74 VA: 0x858DC74
	|-ReadOnlyCollection<Vector4>.Contains
	|
	|-RVA: 0x858F23C Offset: 0x858F23C VA: 0x858F23C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.Contains
	|
	|-RVA: 0x8590838 Offset: 0x8590838 VA: 0x8590838
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x8592390 Offset: 0x8592390 VA: 0x8592390
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.Contains
	|
	|-RVA: 0x85938E8 Offset: 0x85938E8 VA: 0x85938E8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.Contains
	|
	|-RVA: 0x8594EE8 Offset: 0x8594EE8 VA: 0x8594EE8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.Contains
	|
	|-RVA: 0x8596440 Offset: 0x8596440 VA: 0x8596440
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.Contains
	|
	|-RVA: 0x8597A28 Offset: 0x8597A28 VA: 0x8597A28
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.Contains
	|
	|-RVA: 0x8598F70 Offset: 0x8598F70 VA: 0x8598F70
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.Contains
	|
	|-RVA: 0x859A4B8 Offset: 0x859A4B8 VA: 0x859A4B8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.Contains
	|
	|-RVA: 0x859B9E8 Offset: 0x859B9E8 VA: 0x859B9E8
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.Contains
	|
	|-RVA: 0x859CF98 Offset: 0x859CF98 VA: 0x859CF98
	|-ReadOnlyCollection<ParticleSystem.Particle>.Contains
	|
	|-RVA: 0x859E668 Offset: 0x859E668 VA: 0x859E668
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.Contains
	|
	|-RVA: 0x859FC48 Offset: 0x859FC48 VA: 0x859FC48
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.Contains
	|
	|-RVA: 0x85A1168 Offset: 0x85A1168 VA: 0x85A1168
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.Contains
	|
	|-RVA: 0x85A2698 Offset: 0x85A2698 VA: 0x85A2698
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.Contains
	|
	|-RVA: 0x85A3C88 Offset: 0x85A3C88 VA: 0x85A3C88
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.Contains
	|
	|-RVA: 0x85A5268 Offset: 0x85A5268 VA: 0x85A5268
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Contains
	|
	|-RVA: 0x85A67D8 Offset: 0x85A67D8 VA: 0x85A67D8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.Contains
	|
	|-RVA: 0x85A7D78 Offset: 0x85A7D78 VA: 0x85A7D78
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.Contains
	|
	|-RVA: 0x85A92A8 Offset: 0x85A92A8 VA: 0x85A92A8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.Contains
	|
	|-RVA: 0x85AA858 Offset: 0x85AA858 VA: 0x85AA858
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA428 Offset: 0x84EA428 VA: 0x84EA428
	|-ReadOnlyCollection<ArraySegment<byte>>.CopyTo
	|
	|-RVA: 0x84EB99C Offset: 0x84EB99C VA: 0x84EB99C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x84ECF7C Offset: 0x84ECF7C VA: 0x84ECF7C
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.CopyTo
	|
	|-RVA: 0x84EE500 Offset: 0x84EE500 VA: 0x84EE500
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.CopyTo
	|
	|-RVA: 0x84EFA4C Offset: 0x84EFA4C VA: 0x84EFA4C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.CopyTo
	|
	|-RVA: 0x84F0FD0 Offset: 0x84F0FD0 VA: 0x84F0FD0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.CopyTo
	|
	|-RVA: 0x84F24F0 Offset: 0x84F24F0 VA: 0x84F24F0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x84F3A10 Offset: 0x84F3A10 VA: 0x84F3A10
	|-ReadOnlyCollection<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x84F4F40 Offset: 0x84F4F40 VA: 0x84F4F40
	|-ReadOnlyCollection<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x84F6478 Offset: 0x84F6478 VA: 0x84F6478
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.CopyTo
	|
	|-RVA: 0x84F79A8 Offset: 0x84F79A8 VA: 0x84F79A8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.CopyTo
	|
	|-RVA: 0x84F8EF0 Offset: 0x84F8EF0 VA: 0x84F8EF0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.CopyTo
	|
	|-RVA: 0x84FA438 Offset: 0x84FA438 VA: 0x84FA438
	|-ReadOnlyCollection<KeyValuePair<object, int>>.CopyTo
	|
	|-RVA: 0x84FB980 Offset: 0x84FB980 VA: 0x84FB980
	|-ReadOnlyCollection<KeyValuePair<object, long>>.CopyTo
	|
	|-RVA: 0x84FCEC8 Offset: 0x84FCEC8 VA: 0x84FCEC8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x84FE410 Offset: 0x84FE410 VA: 0x84FE410
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.CopyTo
	|
	|-RVA: 0x84FF958 Offset: 0x84FF958 VA: 0x84FF958
	|-ReadOnlyCollection<KeyValuePair<float, object>>.CopyTo
	|
	|-RVA: 0x8500E90 Offset: 0x8500E90 VA: 0x8500E90
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x85023B0 Offset: 0x85023B0 VA: 0x85023B0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.CopyTo
	|
	|-RVA: 0x85038E0 Offset: 0x85038E0 VA: 0x85038E0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x8504E18 Offset: 0x8504E18 VA: 0x8504E18
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.CopyTo
	|
	|-RVA: 0x8506360 Offset: 0x8506360 VA: 0x8506360
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.CopyTo
	|
	|-RVA: 0x850793C Offset: 0x850793C VA: 0x850793C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.CopyTo
	|
	|-RVA: 0x8508EF0 Offset: 0x8508EF0 VA: 0x8508EF0
	|-ReadOnlyCollection<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x850A428 Offset: 0x850A428 VA: 0x850A428
	|-ReadOnlyCollection<AnimatorClipInfoEx>.CopyTo
	|
	|-RVA: 0x850B9A4 Offset: 0x850B9A4 VA: 0x850B9A4
	|-ReadOnlyCollection<BoneWeight>.CopyTo
	|
	|-RVA: 0x850CF28 Offset: 0x850CF28 VA: 0x850CF28
	|-ReadOnlyCollection<bool>.CopyTo
	|
	|-RVA: 0x850E484 Offset: 0x850E484 VA: 0x850E484
	|-ReadOnlyCollection<Bounds>.CopyTo
	|
	|-RVA: 0x850FA38 Offset: 0x850FA38 VA: 0x850FA38
	|-ReadOnlyCollection<byte>.CopyTo
	|
	|-RVA: 0x8510F58 Offset: 0x8510F58 VA: 0x8510F58
	|-ReadOnlyCollection<char>.CopyTo
	|
	|-RVA: 0x85124A0 Offset: 0x85124A0 VA: 0x85124A0
	|-ReadOnlyCollection<Color>.CopyTo
	|
	|-RVA: 0x8553F3C Offset: 0x8553F3C VA: 0x8553F3C
	|-ReadOnlyCollection<Color32>.CopyTo
	|
	|-RVA: 0x85554B8 Offset: 0x85554B8 VA: 0x85554B8
	|-ReadOnlyCollection<CombineInstance>.CopyTo
	|
	|-RVA: 0x8556B04 Offset: 0x8556B04 VA: 0x8556B04
	|-ReadOnlyCollection<ConstraintSource>.CopyTo
	|
	|-RVA: 0x8558078 Offset: 0x8558078 VA: 0x8558078
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.CopyTo
	|
	|-RVA: 0x855963C Offset: 0x855963C VA: 0x855963C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.CopyTo
	|
	|-RVA: 0x855AB7C Offset: 0x855AB7C VA: 0x855AB7C
	|-ReadOnlyCollection<double>.CopyTo
	|
	|-RVA: 0x855C0F8 Offset: 0x855C0F8 VA: 0x855C0F8
	|-ReadOnlyCollection<EntityInfo>.CopyTo
	|
	|-RVA: 0x855D6BC Offset: 0x855D6BC VA: 0x855D6BC
	|-ReadOnlyCollection<FCoroutine>.CopyTo
	|
	|-RVA: 0x855EC20 Offset: 0x855EC20 VA: 0x855EC20
	|-ReadOnlyCollection<Frame>.CopyTo
	|
	|-RVA: 0x85601E0 Offset: 0x85601E0 VA: 0x85601E0
	|-ReadOnlyCollection<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x8561794 Offset: 0x8561794 VA: 0x8561794
	|-ReadOnlyCollection<short>.CopyTo
	|
	|-RVA: 0x8562CB4 Offset: 0x8562CB4 VA: 0x8562CB4
	|-ReadOnlyCollection<int>.CopyTo
	|
	|-RVA: 0x85641D4 Offset: 0x85641D4 VA: 0x85641D4
	|-ReadOnlyCollection<Int32Enum>.CopyTo
	|
	|-RVA: 0x85656F4 Offset: 0x85656F4 VA: 0x85656F4
	|-ReadOnlyCollection<long>.CopyTo
	|
	|-RVA: 0x8566C14 Offset: 0x8566C14 VA: 0x8566C14
	|-ReadOnlyCollection<IntPtr>.CopyTo
	|
	|-RVA: 0x8568144 Offset: 0x8568144 VA: 0x8568144
	|-ReadOnlyCollection<IntervalNode>.CopyTo
	|
	|-RVA: 0x85696B8 Offset: 0x85696B8 VA: 0x85696B8
	|-ReadOnlyCollection<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x856ACA8 Offset: 0x856ACA8 VA: 0x856ACA8
	|-ReadOnlyCollection<Matrix4x4>.CopyTo
	|
	|-RVA: 0x856C25C Offset: 0x856C25C VA: 0x856C25C
	|-ReadOnlyCollection<object>.CopyTo
	|
	|-RVA: 0x856D76C Offset: 0x856D76C VA: 0x856D76C
	|-ReadOnlyCollection<Playable>.CopyTo
	|
	|-RVA: 0x856ECD0 Offset: 0x856ECD0 VA: 0x856ECD0
	|-ReadOnlyCollection<PlayableBinding>.CopyTo
	|
	|-RVA: 0x8570290 Offset: 0x8570290 VA: 0x8570290
	|-ReadOnlyCollection<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8571880 Offset: 0x8571880 VA: 0x8571880
	|-ReadOnlyCollection<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8572E5C Offset: 0x8572E5C VA: 0x8572E5C
	|-ReadOnlyCollection<Quaternion>.CopyTo
	|
	|-RVA: 0x8574438 Offset: 0x8574438 VA: 0x8574438
	|-ReadOnlyCollection<RaycastHit>.CopyTo
	|
	|-RVA: 0x8575A30 Offset: 0x8575A30 VA: 0x8575A30
	|-ReadOnlyCollection<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x8577014 Offset: 0x8577014 VA: 0x8577014
	|-ReadOnlyCollection<Rect>.CopyTo
	|
	|-RVA: 0x85785B4 Offset: 0x85785B4 VA: 0x85785B4
	|-ReadOnlyCollection<ResourceID>.CopyTo
	|
	|-RVA: 0x8579AD4 Offset: 0x8579AD4 VA: 0x8579AD4
	|-ReadOnlyCollection<sbyte>.CopyTo
	|
	|-RVA: 0x857AFF4 Offset: 0x857AFF4 VA: 0x857AFF4
	|-ReadOnlyCollection<Scene>.CopyTo
	|
	|-RVA: 0x857C51C Offset: 0x857C51C VA: 0x857C51C
	|-ReadOnlyCollection<float>.CopyTo
	|
	|-RVA: 0x857DAB8 Offset: 0x857DAB8 VA: 0x857DAB8
	|-ReadOnlyCollection<SphericalHarmonicsL2>.CopyTo
	|
	|-RVA: 0x857F130 Offset: 0x857F130 VA: 0x857F130
	|-ReadOnlyCollection<SubMeshDescriptor>.CopyTo
	|
	|-RVA: 0x8580720 Offset: 0x8580720 VA: 0x8580720
	|-ReadOnlyCollection<UGCBytecodeInstruction>.CopyTo
	|
	|-RVA: 0x8581D30 Offset: 0x8581D30 VA: 0x8581D30
	|-ReadOnlyCollection<UIVertex>.CopyTo
	|
	|-RVA: 0x858337C Offset: 0x858337C VA: 0x858337C
	|-ReadOnlyCollection<UInt128>.CopyTo
	|
	|-RVA: 0x85848B4 Offset: 0x85848B4 VA: 0x85848B4
	|-ReadOnlyCollection<ushort>.CopyTo
	|
	|-RVA: 0x8585DD4 Offset: 0x8585DD4 VA: 0x8585DD4
	|-ReadOnlyCollection<uint>.CopyTo
	|
	|-RVA: 0x85872F4 Offset: 0x85872F4 VA: 0x85872F4
	|-ReadOnlyCollection<UInt32Enum>.CopyTo
	|
	|-RVA: 0x8588814 Offset: 0x8588814 VA: 0x8588814
	|-ReadOnlyCollection<ulong>.CopyTo
	|
	|-RVA: 0x8589D44 Offset: 0x8589D44 VA: 0x8589D44
	|-ReadOnlyCollection<Vector2>.CopyTo
	|
	|-RVA: 0x858B294 Offset: 0x858B294 VA: 0x858B294
	|-ReadOnlyCollection<Vector2Int>.CopyTo
	|
	|-RVA: 0x858C7D4 Offset: 0x858C7D4 VA: 0x858C7D4
	|-ReadOnlyCollection<Vector3>.CopyTo
	|
	|-RVA: 0x858DD8C Offset: 0x858DD8C VA: 0x858DD8C
	|-ReadOnlyCollection<Vector4>.CopyTo
	|
	|-RVA: 0x858F33C Offset: 0x858F33C VA: 0x858F33C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x8590A4C Offset: 0x8590A4C VA: 0x8590A4C
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x8592490 Offset: 0x8592490 VA: 0x8592490
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.CopyTo
	|
	|-RVA: 0x8593A08 Offset: 0x8593A08 VA: 0x8593A08
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.CopyTo
	|
	|-RVA: 0x8594FE8 Offset: 0x8594FE8 VA: 0x8594FE8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	|
	|-RVA: 0x859655C Offset: 0x859655C VA: 0x859655C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x8597B28 Offset: 0x8597B28 VA: 0x8597B28
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x8599070 Offset: 0x8599070 VA: 0x8599070
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.CopyTo
	|
	|-RVA: 0x859A5A8 Offset: 0x859A5A8 VA: 0x859A5A8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.CopyTo
	|
	|-RVA: 0x859BAF4 Offset: 0x859BAF4 VA: 0x859BAF4
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.CopyTo
	|
	|-RVA: 0x859D0E4 Offset: 0x859D0E4 VA: 0x859D0E4
	|-ReadOnlyCollection<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x859E784 Offset: 0x859E784 VA: 0x859E784
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.CopyTo
	|
	|-RVA: 0x859FD38 Offset: 0x859FD38 VA: 0x859FD38
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.CopyTo
	|
	|-RVA: 0x85A1258 Offset: 0x85A1258 VA: 0x85A1258
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.CopyTo
	|
	|-RVA: 0x85A27B4 Offset: 0x85A27B4 VA: 0x85A27B4
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x85A3DA4 Offset: 0x85A3DA4 VA: 0x85A3DA4
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.CopyTo
	|
	|-RVA: 0x85A5368 Offset: 0x85A5368 VA: 0x85A5368
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CopyTo
	|
	|-RVA: 0x85A68E4 Offset: 0x85A68E4 VA: 0x85A68E4
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.CopyTo
	|
	|-RVA: 0x85A7E68 Offset: 0x85A7E68 VA: 0x85A7E68
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.CopyTo
	|
	|-RVA: 0x85A93B4 Offset: 0x85A93B4 VA: 0x85A93B4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.CopyTo
	|
	|-RVA: 0x85AA974 Offset: 0x85AA974 VA: 0x85AA974
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA528 Offset: 0x84EA528 VA: 0x84EA528
	|-ReadOnlyCollection<ArraySegment<byte>>.GetEnumerator
	|
	|-RVA: 0x84EBA9C Offset: 0x84EBA9C VA: 0x84EBA9C
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.GetEnumerator
	|
	|-RVA: 0x84ED07C Offset: 0x84ED07C VA: 0x84ED07C
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.GetEnumerator
	|
	|-RVA: 0x84EE600 Offset: 0x84EE600 VA: 0x84EE600
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.GetEnumerator
	|
	|-RVA: 0x84EFB4C Offset: 0x84EFB4C VA: 0x84EFB4C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.GetEnumerator
	|
	|-RVA: 0x84F10D0 Offset: 0x84F10D0 VA: 0x84F10D0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.GetEnumerator
	|
	|-RVA: 0x84F25F0 Offset: 0x84F25F0 VA: 0x84F25F0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.GetEnumerator
	|
	|-RVA: 0x84F3B10 Offset: 0x84F3B10 VA: 0x84F3B10
	|-ReadOnlyCollection<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x84F5040 Offset: 0x84F5040 VA: 0x84F5040
	|-ReadOnlyCollection<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x84F6578 Offset: 0x84F6578 VA: 0x84F6578
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.GetEnumerator
	|
	|-RVA: 0x84F7AA8 Offset: 0x84F7AA8 VA: 0x84F7AA8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.GetEnumerator
	|
	|-RVA: 0x84F8FF0 Offset: 0x84F8FF0 VA: 0x84F8FF0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.GetEnumerator
	|
	|-RVA: 0x84FA538 Offset: 0x84FA538 VA: 0x84FA538
	|-ReadOnlyCollection<KeyValuePair<object, int>>.GetEnumerator
	|
	|-RVA: 0x84FBA80 Offset: 0x84FBA80 VA: 0x84FBA80
	|-ReadOnlyCollection<KeyValuePair<object, long>>.GetEnumerator
	|
	|-RVA: 0x84FCFC8 Offset: 0x84FCFC8 VA: 0x84FCFC8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x84FE510 Offset: 0x84FE510 VA: 0x84FE510
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.GetEnumerator
	|
	|-RVA: 0x84FFA58 Offset: 0x84FFA58 VA: 0x84FFA58
	|-ReadOnlyCollection<KeyValuePair<float, object>>.GetEnumerator
	|
	|-RVA: 0x8500F90 Offset: 0x8500F90 VA: 0x8500F90
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.GetEnumerator
	|
	|-RVA: 0x85024B0 Offset: 0x85024B0 VA: 0x85024B0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.GetEnumerator
	|
	|-RVA: 0x85039E0 Offset: 0x85039E0 VA: 0x85039E0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.GetEnumerator
	|
	|-RVA: 0x8504F18 Offset: 0x8504F18 VA: 0x8504F18
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.GetEnumerator
	|
	|-RVA: 0x8506460 Offset: 0x8506460 VA: 0x8506460
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.GetEnumerator
	|
	|-RVA: 0x8507A3C Offset: 0x8507A3C VA: 0x8507A3C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.GetEnumerator
	|
	|-RVA: 0x8508FF0 Offset: 0x8508FF0 VA: 0x8508FF0
	|-ReadOnlyCollection<AnimatorClipInfo>.GetEnumerator
	|
	|-RVA: 0x850A528 Offset: 0x850A528 VA: 0x850A528
	|-ReadOnlyCollection<AnimatorClipInfoEx>.GetEnumerator
	|
	|-RVA: 0x850BAA4 Offset: 0x850BAA4 VA: 0x850BAA4
	|-ReadOnlyCollection<BoneWeight>.GetEnumerator
	|
	|-RVA: 0x850D028 Offset: 0x850D028 VA: 0x850D028
	|-ReadOnlyCollection<bool>.GetEnumerator
	|
	|-RVA: 0x850E584 Offset: 0x850E584 VA: 0x850E584
	|-ReadOnlyCollection<Bounds>.GetEnumerator
	|
	|-RVA: 0x850FB38 Offset: 0x850FB38 VA: 0x850FB38
	|-ReadOnlyCollection<byte>.GetEnumerator
	|
	|-RVA: 0x8511058 Offset: 0x8511058 VA: 0x8511058
	|-ReadOnlyCollection<char>.GetEnumerator
	|
	|-RVA: 0x85125A0 Offset: 0x85125A0 VA: 0x85125A0
	|-ReadOnlyCollection<Color>.GetEnumerator
	|
	|-RVA: 0x855403C Offset: 0x855403C VA: 0x855403C
	|-ReadOnlyCollection<Color32>.GetEnumerator
	|
	|-RVA: 0x85555B8 Offset: 0x85555B8 VA: 0x85555B8
	|-ReadOnlyCollection<CombineInstance>.GetEnumerator
	|
	|-RVA: 0x8556C04 Offset: 0x8556C04 VA: 0x8556C04
	|-ReadOnlyCollection<ConstraintSource>.GetEnumerator
	|
	|-RVA: 0x8558178 Offset: 0x8558178 VA: 0x8558178
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.GetEnumerator
	|
	|-RVA: 0x855973C Offset: 0x855973C VA: 0x855973C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.GetEnumerator
	|
	|-RVA: 0x855AC7C Offset: 0x855AC7C VA: 0x855AC7C
	|-ReadOnlyCollection<double>.GetEnumerator
	|
	|-RVA: 0x855C1F8 Offset: 0x855C1F8 VA: 0x855C1F8
	|-ReadOnlyCollection<EntityInfo>.GetEnumerator
	|
	|-RVA: 0x855D7BC Offset: 0x855D7BC VA: 0x855D7BC
	|-ReadOnlyCollection<FCoroutine>.GetEnumerator
	|
	|-RVA: 0x855ED20 Offset: 0x855ED20 VA: 0x855ED20
	|-ReadOnlyCollection<Frame>.GetEnumerator
	|
	|-RVA: 0x85602E0 Offset: 0x85602E0 VA: 0x85602E0
	|-ReadOnlyCollection<HMGPJFPFGNN>.GetEnumerator
	|
	|-RVA: 0x8561894 Offset: 0x8561894 VA: 0x8561894
	|-ReadOnlyCollection<short>.GetEnumerator
	|
	|-RVA: 0x8562DB4 Offset: 0x8562DB4 VA: 0x8562DB4
	|-ReadOnlyCollection<int>.GetEnumerator
	|
	|-RVA: 0x85642D4 Offset: 0x85642D4 VA: 0x85642D4
	|-ReadOnlyCollection<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x85657F4 Offset: 0x85657F4 VA: 0x85657F4
	|-ReadOnlyCollection<long>.GetEnumerator
	|
	|-RVA: 0x8566D14 Offset: 0x8566D14 VA: 0x8566D14
	|-ReadOnlyCollection<IntPtr>.GetEnumerator
	|
	|-RVA: 0x8568244 Offset: 0x8568244 VA: 0x8568244
	|-ReadOnlyCollection<IntervalNode>.GetEnumerator
	|
	|-RVA: 0x85697B8 Offset: 0x85697B8 VA: 0x85697B8
	|-ReadOnlyCollection<IntervalTreeNode>.GetEnumerator
	|
	|-RVA: 0x856ADA8 Offset: 0x856ADA8 VA: 0x856ADA8
	|-ReadOnlyCollection<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x856C35C Offset: 0x856C35C VA: 0x856C35C
	|-ReadOnlyCollection<object>.GetEnumerator
	|
	|-RVA: 0x856D86C Offset: 0x856D86C VA: 0x856D86C
	|-ReadOnlyCollection<Playable>.GetEnumerator
	|
	|-RVA: 0x856EDD0 Offset: 0x856EDD0 VA: 0x856EDD0
	|-ReadOnlyCollection<PlayableBinding>.GetEnumerator
	|
	|-RVA: 0x8570390 Offset: 0x8570390 VA: 0x8570390
	|-ReadOnlyCollection<PropertyMetadata>.GetEnumerator
	|
	|-RVA: 0x8571980 Offset: 0x8571980 VA: 0x8571980
	|-ReadOnlyCollection<PropertyMetadata>.GetEnumerator
	|
	|-RVA: 0x8572F5C Offset: 0x8572F5C VA: 0x8572F5C
	|-ReadOnlyCollection<Quaternion>.GetEnumerator
	|
	|-RVA: 0x8574538 Offset: 0x8574538 VA: 0x8574538
	|-ReadOnlyCollection<RaycastHit>.GetEnumerator
	|
	|-RVA: 0x8575B30 Offset: 0x8575B30 VA: 0x8575B30
	|-ReadOnlyCollection<RaycastHit2D>.GetEnumerator
	|
	|-RVA: 0x8577114 Offset: 0x8577114 VA: 0x8577114
	|-ReadOnlyCollection<Rect>.GetEnumerator
	|
	|-RVA: 0x85786B4 Offset: 0x85786B4 VA: 0x85786B4
	|-ReadOnlyCollection<ResourceID>.GetEnumerator
	|
	|-RVA: 0x8579BD4 Offset: 0x8579BD4 VA: 0x8579BD4
	|-ReadOnlyCollection<sbyte>.GetEnumerator
	|
	|-RVA: 0x857B0F4 Offset: 0x857B0F4 VA: 0x857B0F4
	|-ReadOnlyCollection<Scene>.GetEnumerator
	|
	|-RVA: 0x857C61C Offset: 0x857C61C VA: 0x857C61C
	|-ReadOnlyCollection<float>.GetEnumerator
	|
	|-RVA: 0x857DBB8 Offset: 0x857DBB8 VA: 0x857DBB8
	|-ReadOnlyCollection<SphericalHarmonicsL2>.GetEnumerator
	|
	|-RVA: 0x857F230 Offset: 0x857F230 VA: 0x857F230
	|-ReadOnlyCollection<SubMeshDescriptor>.GetEnumerator
	|
	|-RVA: 0x8580820 Offset: 0x8580820 VA: 0x8580820
	|-ReadOnlyCollection<UGCBytecodeInstruction>.GetEnumerator
	|
	|-RVA: 0x8581E30 Offset: 0x8581E30 VA: 0x8581E30
	|-ReadOnlyCollection<UIVertex>.GetEnumerator
	|
	|-RVA: 0x858347C Offset: 0x858347C VA: 0x858347C
	|-ReadOnlyCollection<UInt128>.GetEnumerator
	|
	|-RVA: 0x85849B4 Offset: 0x85849B4 VA: 0x85849B4
	|-ReadOnlyCollection<ushort>.GetEnumerator
	|
	|-RVA: 0x8585ED4 Offset: 0x8585ED4 VA: 0x8585ED4
	|-ReadOnlyCollection<uint>.GetEnumerator
	|
	|-RVA: 0x85873F4 Offset: 0x85873F4 VA: 0x85873F4
	|-ReadOnlyCollection<UInt32Enum>.GetEnumerator
	|
	|-RVA: 0x8588914 Offset: 0x8588914 VA: 0x8588914
	|-ReadOnlyCollection<ulong>.GetEnumerator
	|
	|-RVA: 0x8589E44 Offset: 0x8589E44 VA: 0x8589E44
	|-ReadOnlyCollection<Vector2>.GetEnumerator
	|
	|-RVA: 0x858B394 Offset: 0x858B394 VA: 0x858B394
	|-ReadOnlyCollection<Vector2Int>.GetEnumerator
	|
	|-RVA: 0x858C8D4 Offset: 0x858C8D4 VA: 0x858C8D4
	|-ReadOnlyCollection<Vector3>.GetEnumerator
	|
	|-RVA: 0x858DE8C Offset: 0x858DE8C VA: 0x858DE8C
	|-ReadOnlyCollection<Vector4>.GetEnumerator
	|
	|-RVA: 0x858F43C Offset: 0x858F43C VA: 0x858F43C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.GetEnumerator
	|
	|-RVA: 0x8590B4C Offset: 0x8590B4C VA: 0x8590B4C
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x8592590 Offset: 0x8592590 VA: 0x8592590
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.GetEnumerator
	|
	|-RVA: 0x8593B08 Offset: 0x8593B08 VA: 0x8593B08
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.GetEnumerator
	|
	|-RVA: 0x85950E8 Offset: 0x85950E8 VA: 0x85950E8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.GetEnumerator
	|
	|-RVA: 0x859665C Offset: 0x859665C VA: 0x859665C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.GetEnumerator
	|
	|-RVA: 0x8597C28 Offset: 0x8597C28 VA: 0x8597C28
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.GetEnumerator
	|
	|-RVA: 0x8599170 Offset: 0x8599170 VA: 0x8599170
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.GetEnumerator
	|
	|-RVA: 0x859A6A8 Offset: 0x859A6A8 VA: 0x859A6A8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.GetEnumerator
	|
	|-RVA: 0x859BBF4 Offset: 0x859BBF4 VA: 0x859BBF4
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.GetEnumerator
	|
	|-RVA: 0x859D1E4 Offset: 0x859D1E4 VA: 0x859D1E4
	|-ReadOnlyCollection<ParticleSystem.Particle>.GetEnumerator
	|
	|-RVA: 0x859E884 Offset: 0x859E884 VA: 0x859E884
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.GetEnumerator
	|
	|-RVA: 0x859FE38 Offset: 0x859FE38 VA: 0x859FE38
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.GetEnumerator
	|
	|-RVA: 0x85A1358 Offset: 0x85A1358 VA: 0x85A1358
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.GetEnumerator
	|
	|-RVA: 0x85A28B4 Offset: 0x85A28B4 VA: 0x85A28B4
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.GetEnumerator
	|
	|-RVA: 0x85A3EA4 Offset: 0x85A3EA4 VA: 0x85A3EA4
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.GetEnumerator
	|
	|-RVA: 0x85A5468 Offset: 0x85A5468 VA: 0x85A5468
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetEnumerator
	|
	|-RVA: 0x85A69E4 Offset: 0x85A69E4 VA: 0x85A69E4
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.GetEnumerator
	|
	|-RVA: 0x85A7F68 Offset: 0x85A7F68 VA: 0x85A7F68
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.GetEnumerator
	|
	|-RVA: 0x85A94B4 Offset: 0x85A94B4 VA: 0x85A94B4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.GetEnumerator
	|
	|-RVA: 0x85AAA74 Offset: 0x85AAA74 VA: 0x85AAA74
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA620 Offset: 0x84EA620 VA: 0x84EA620
	|-ReadOnlyCollection<ArraySegment<byte>>.IndexOf
	|
	|-RVA: 0x84EBB94 Offset: 0x84EBB94 VA: 0x84EBB94
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x84ED174 Offset: 0x84ED174 VA: 0x84ED174
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.IndexOf
	|
	|-RVA: 0x84EE6F8 Offset: 0x84EE6F8 VA: 0x84EE6F8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.IndexOf
	|
	|-RVA: 0x84EFC44 Offset: 0x84EFC44 VA: 0x84EFC44
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.IndexOf
	|
	|-RVA: 0x84F11C8 Offset: 0x84F11C8 VA: 0x84F11C8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.IndexOf
	|
	|-RVA: 0x84F26E8 Offset: 0x84F26E8 VA: 0x84F26E8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x84F3C08 Offset: 0x84F3C08 VA: 0x84F3C08
	|-ReadOnlyCollection<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x84F5138 Offset: 0x84F5138 VA: 0x84F5138
	|-ReadOnlyCollection<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x84F6670 Offset: 0x84F6670 VA: 0x84F6670
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.IndexOf
	|
	|-RVA: 0x84F7BA0 Offset: 0x84F7BA0 VA: 0x84F7BA0
	|-ReadOnlyCollection<KeyValuePair<long, object>>.IndexOf
	|
	|-RVA: 0x84F90E8 Offset: 0x84F90E8 VA: 0x84F90E8
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.IndexOf
	|
	|-RVA: 0x84FA630 Offset: 0x84FA630 VA: 0x84FA630
	|-ReadOnlyCollection<KeyValuePair<object, int>>.IndexOf
	|
	|-RVA: 0x84FBB78 Offset: 0x84FBB78 VA: 0x84FBB78
	|-ReadOnlyCollection<KeyValuePair<object, long>>.IndexOf
	|
	|-RVA: 0x84FD0C0 Offset: 0x84FD0C0 VA: 0x84FD0C0
	|-ReadOnlyCollection<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x84FE608 Offset: 0x84FE608 VA: 0x84FE608
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.IndexOf
	|
	|-RVA: 0x84FFB50 Offset: 0x84FFB50 VA: 0x84FFB50
	|-ReadOnlyCollection<KeyValuePair<float, object>>.IndexOf
	|
	|-RVA: 0x8501088 Offset: 0x8501088 VA: 0x8501088
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.IndexOf
	|
	|-RVA: 0x85025A8 Offset: 0x85025A8 VA: 0x85025A8
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.IndexOf
	|
	|-RVA: 0x8503AD8 Offset: 0x8503AD8 VA: 0x8503AD8
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.IndexOf
	|
	|-RVA: 0x8505010 Offset: 0x8505010 VA: 0x8505010
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.IndexOf
	|
	|-RVA: 0x8506558 Offset: 0x8506558 VA: 0x8506558
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.IndexOf
	|
	|-RVA: 0x8507B34 Offset: 0x8507B34 VA: 0x8507B34
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.IndexOf
	|
	|-RVA: 0x85090E8 Offset: 0x85090E8 VA: 0x85090E8
	|-ReadOnlyCollection<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x850A620 Offset: 0x850A620 VA: 0x850A620
	|-ReadOnlyCollection<AnimatorClipInfoEx>.IndexOf
	|
	|-RVA: 0x850BB9C Offset: 0x850BB9C VA: 0x850BB9C
	|-ReadOnlyCollection<BoneWeight>.IndexOf
	|
	|-RVA: 0x850D120 Offset: 0x850D120 VA: 0x850D120
	|-ReadOnlyCollection<bool>.IndexOf
	|
	|-RVA: 0x850E67C Offset: 0x850E67C VA: 0x850E67C
	|-ReadOnlyCollection<Bounds>.IndexOf
	|
	|-RVA: 0x850FC30 Offset: 0x850FC30 VA: 0x850FC30
	|-ReadOnlyCollection<byte>.IndexOf
	|
	|-RVA: 0x8511150 Offset: 0x8511150 VA: 0x8511150
	|-ReadOnlyCollection<char>.IndexOf
	|
	|-RVA: 0x8512698 Offset: 0x8512698 VA: 0x8512698
	|-ReadOnlyCollection<Color>.IndexOf
	|
	|-RVA: 0x8554134 Offset: 0x8554134 VA: 0x8554134
	|-ReadOnlyCollection<Color32>.IndexOf
	|
	|-RVA: 0x85556B0 Offset: 0x85556B0 VA: 0x85556B0
	|-ReadOnlyCollection<CombineInstance>.IndexOf
	|
	|-RVA: 0x8556CFC Offset: 0x8556CFC VA: 0x8556CFC
	|-ReadOnlyCollection<ConstraintSource>.IndexOf
	|
	|-RVA: 0x8558270 Offset: 0x8558270 VA: 0x8558270
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.IndexOf
	|
	|-RVA: 0x8559834 Offset: 0x8559834 VA: 0x8559834
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.IndexOf
	|
	|-RVA: 0x855AD74 Offset: 0x855AD74 VA: 0x855AD74
	|-ReadOnlyCollection<double>.IndexOf
	|
	|-RVA: 0x855C2F0 Offset: 0x855C2F0 VA: 0x855C2F0
	|-ReadOnlyCollection<EntityInfo>.IndexOf
	|
	|-RVA: 0x855D8B4 Offset: 0x855D8B4 VA: 0x855D8B4
	|-ReadOnlyCollection<FCoroutine>.IndexOf
	|
	|-RVA: 0x855EE18 Offset: 0x855EE18 VA: 0x855EE18
	|-ReadOnlyCollection<Frame>.IndexOf
	|
	|-RVA: 0x85603D8 Offset: 0x85603D8 VA: 0x85603D8
	|-ReadOnlyCollection<HMGPJFPFGNN>.IndexOf
	|
	|-RVA: 0x856198C Offset: 0x856198C VA: 0x856198C
	|-ReadOnlyCollection<short>.IndexOf
	|
	|-RVA: 0x8562EAC Offset: 0x8562EAC VA: 0x8562EAC
	|-ReadOnlyCollection<int>.IndexOf
	|
	|-RVA: 0x85643CC Offset: 0x85643CC VA: 0x85643CC
	|-ReadOnlyCollection<Int32Enum>.IndexOf
	|
	|-RVA: 0x85658EC Offset: 0x85658EC VA: 0x85658EC
	|-ReadOnlyCollection<long>.IndexOf
	|
	|-RVA: 0x8566E0C Offset: 0x8566E0C VA: 0x8566E0C
	|-ReadOnlyCollection<IntPtr>.IndexOf
	|
	|-RVA: 0x856833C Offset: 0x856833C VA: 0x856833C
	|-ReadOnlyCollection<IntervalNode>.IndexOf
	|
	|-RVA: 0x85698B0 Offset: 0x85698B0 VA: 0x85698B0
	|-ReadOnlyCollection<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x856AEA0 Offset: 0x856AEA0 VA: 0x856AEA0
	|-ReadOnlyCollection<Matrix4x4>.IndexOf
	|
	|-RVA: 0x856C454 Offset: 0x856C454 VA: 0x856C454
	|-ReadOnlyCollection<object>.IndexOf
	|
	|-RVA: 0x856D964 Offset: 0x856D964 VA: 0x856D964
	|-ReadOnlyCollection<Playable>.IndexOf
	|
	|-RVA: 0x856EEC8 Offset: 0x856EEC8 VA: 0x856EEC8
	|-ReadOnlyCollection<PlayableBinding>.IndexOf
	|
	|-RVA: 0x8570488 Offset: 0x8570488 VA: 0x8570488
	|-ReadOnlyCollection<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x8571A78 Offset: 0x8571A78 VA: 0x8571A78
	|-ReadOnlyCollection<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x8573054 Offset: 0x8573054 VA: 0x8573054
	|-ReadOnlyCollection<Quaternion>.IndexOf
	|
	|-RVA: 0x8574630 Offset: 0x8574630 VA: 0x8574630
	|-ReadOnlyCollection<RaycastHit>.IndexOf
	|
	|-RVA: 0x8575C28 Offset: 0x8575C28 VA: 0x8575C28
	|-ReadOnlyCollection<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x857720C Offset: 0x857720C VA: 0x857720C
	|-ReadOnlyCollection<Rect>.IndexOf
	|
	|-RVA: 0x85787AC Offset: 0x85787AC VA: 0x85787AC
	|-ReadOnlyCollection<ResourceID>.IndexOf
	|
	|-RVA: 0x8579CCC Offset: 0x8579CCC VA: 0x8579CCC
	|-ReadOnlyCollection<sbyte>.IndexOf
	|
	|-RVA: 0x857B1EC Offset: 0x857B1EC VA: 0x857B1EC
	|-ReadOnlyCollection<Scene>.IndexOf
	|
	|-RVA: 0x857C714 Offset: 0x857C714 VA: 0x857C714
	|-ReadOnlyCollection<float>.IndexOf
	|
	|-RVA: 0x857DCB0 Offset: 0x857DCB0 VA: 0x857DCB0
	|-ReadOnlyCollection<SphericalHarmonicsL2>.IndexOf
	|
	|-RVA: 0x857F328 Offset: 0x857F328 VA: 0x857F328
	|-ReadOnlyCollection<SubMeshDescriptor>.IndexOf
	|
	|-RVA: 0x8580918 Offset: 0x8580918 VA: 0x8580918
	|-ReadOnlyCollection<UGCBytecodeInstruction>.IndexOf
	|
	|-RVA: 0x8581F28 Offset: 0x8581F28 VA: 0x8581F28
	|-ReadOnlyCollection<UIVertex>.IndexOf
	|
	|-RVA: 0x8583574 Offset: 0x8583574 VA: 0x8583574
	|-ReadOnlyCollection<UInt128>.IndexOf
	|
	|-RVA: 0x8584AAC Offset: 0x8584AAC VA: 0x8584AAC
	|-ReadOnlyCollection<ushort>.IndexOf
	|
	|-RVA: 0x8585FCC Offset: 0x8585FCC VA: 0x8585FCC
	|-ReadOnlyCollection<uint>.IndexOf
	|
	|-RVA: 0x85874EC Offset: 0x85874EC VA: 0x85874EC
	|-ReadOnlyCollection<UInt32Enum>.IndexOf
	|
	|-RVA: 0x8588A0C Offset: 0x8588A0C VA: 0x8588A0C
	|-ReadOnlyCollection<ulong>.IndexOf
	|
	|-RVA: 0x8589F3C Offset: 0x8589F3C VA: 0x8589F3C
	|-ReadOnlyCollection<Vector2>.IndexOf
	|
	|-RVA: 0x858B48C Offset: 0x858B48C VA: 0x858B48C
	|-ReadOnlyCollection<Vector2Int>.IndexOf
	|
	|-RVA: 0x858C9CC Offset: 0x858C9CC VA: 0x858C9CC
	|-ReadOnlyCollection<Vector3>.IndexOf
	|
	|-RVA: 0x858DF84 Offset: 0x858DF84 VA: 0x858DF84
	|-ReadOnlyCollection<Vector4>.IndexOf
	|
	|-RVA: 0x858F534 Offset: 0x858F534 VA: 0x858F534
	|-ReadOnlyCollection<VertexAttributeDescriptor>.IndexOf
	|
	|-RVA: 0x8590C44 Offset: 0x8590C44 VA: 0x8590C44
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x8592688 Offset: 0x8592688 VA: 0x8592688
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.IndexOf
	|
	|-RVA: 0x8593C00 Offset: 0x8593C00 VA: 0x8593C00
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.IndexOf
	|
	|-RVA: 0x85951E0 Offset: 0x85951E0 VA: 0x85951E0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.IndexOf
	|
	|-RVA: 0x8596754 Offset: 0x8596754 VA: 0x8596754
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x8597D20 Offset: 0x8597D20 VA: 0x8597D20
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x8599268 Offset: 0x8599268 VA: 0x8599268
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.IndexOf
	|
	|-RVA: 0x859A7A0 Offset: 0x859A7A0 VA: 0x859A7A0
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.IndexOf
	|
	|-RVA: 0x859BCEC Offset: 0x859BCEC VA: 0x859BCEC
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.IndexOf
	|
	|-RVA: 0x859D2DC Offset: 0x859D2DC VA: 0x859D2DC
	|-ReadOnlyCollection<ParticleSystem.Particle>.IndexOf
	|
	|-RVA: 0x859E97C Offset: 0x859E97C VA: 0x859E97C
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.IndexOf
	|
	|-RVA: 0x859FF30 Offset: 0x859FF30 VA: 0x859FF30
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.IndexOf
	|
	|-RVA: 0x85A1450 Offset: 0x85A1450 VA: 0x85A1450
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.IndexOf
	|
	|-RVA: 0x85A29AC Offset: 0x85A29AC VA: 0x85A29AC
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x85A3F9C Offset: 0x85A3F9C VA: 0x85A3F9C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.IndexOf
	|
	|-RVA: 0x85A5560 Offset: 0x85A5560 VA: 0x85A5560
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IndexOf
	|
	|-RVA: 0x85A6ADC Offset: 0x85A6ADC VA: 0x85A6ADC
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.IndexOf
	|
	|-RVA: 0x85A8060 Offset: 0x85A8060 VA: 0x85A8060
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.IndexOf
	|
	|-RVA: 0x85A95AC Offset: 0x85A95AC VA: 0x85A95AC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.IndexOf
	|
	|-RVA: 0x85AAB6C Offset: 0x85AAB6C VA: 0x85AAB6C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA720 Offset: 0x84EA720 VA: 0x84EA720
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84EBCB0 Offset: 0x84EBCB0 VA: 0x84EBCB0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84ED280 Offset: 0x84ED280 VA: 0x84ED280
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84EE7E8 Offset: 0x84EE7E8 VA: 0x84EE7E8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84EFD50 Offset: 0x84EFD50 VA: 0x84EFD50
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F12B8 Offset: 0x84F12B8 VA: 0x84F12B8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F27D8 Offset: 0x84F27D8 VA: 0x84F27D8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F3CF8 Offset: 0x84F3CF8 VA: 0x84F3CF8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F5238 Offset: 0x84F5238 VA: 0x84F5238
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F6760 Offset: 0x84F6760 VA: 0x84F6760
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F7CA0 Offset: 0x84F7CA0 VA: 0x84F7CA0
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84F91E8 Offset: 0x84F91E8 VA: 0x84F91E8
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84FA730 Offset: 0x84FA730 VA: 0x84FA730
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84FBC78 Offset: 0x84FBC78 VA: 0x84FBC78
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84FD1C0 Offset: 0x84FD1C0 VA: 0x84FD1C0
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84FE708 Offset: 0x84FE708 VA: 0x84FE708
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84FFC50 Offset: 0x84FFC50 VA: 0x84FFC50
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8501178 Offset: 0x8501178 VA: 0x8501178
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8502698 Offset: 0x8502698 VA: 0x8502698
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8503BD8 Offset: 0x8503BD8 VA: 0x8503BD8
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8505100 Offset: 0x8505100 VA: 0x8505100
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8506670 Offset: 0x8506670 VA: 0x8506670
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8507C50 Offset: 0x8507C50 VA: 0x8507C50
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85091D8 Offset: 0x85091D8 VA: 0x85091D8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x850A720 Offset: 0x850A720 VA: 0x850A720
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x850BCA8 Offset: 0x850BCA8 VA: 0x850BCA8
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x850D210 Offset: 0x850D210 VA: 0x850D210
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x850E798 Offset: 0x850E798 VA: 0x850E798
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x850FD20 Offset: 0x850FD20 VA: 0x850FD20
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8511240 Offset: 0x8511240 VA: 0x8511240
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85127B0 Offset: 0x85127B0 VA: 0x85127B0
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8554224 Offset: 0x8554224 VA: 0x8554224
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85557EC Offset: 0x85557EC VA: 0x85557EC
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8556DFC Offset: 0x8556DFC VA: 0x8556DFC
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x855838C Offset: 0x855838C VA: 0x855838C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8559934 Offset: 0x8559934 VA: 0x8559934
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x855AE6C Offset: 0x855AE6C VA: 0x855AE6C
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x855C40C Offset: 0x855C40C VA: 0x855C40C
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x855D9B4 Offset: 0x855D9B4 VA: 0x855D9B4
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x855EF24 Offset: 0x855EF24 VA: 0x855EF24
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85604F4 Offset: 0x85604F4 VA: 0x85604F4
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8561A7C Offset: 0x8561A7C VA: 0x8561A7C
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8562F9C Offset: 0x8562F9C VA: 0x8562F9C
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85644BC Offset: 0x85644BC VA: 0x85644BC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85659DC Offset: 0x85659DC VA: 0x85659DC
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8566EFC Offset: 0x8566EFC VA: 0x8566EFC
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x856843C Offset: 0x856843C VA: 0x856843C
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85699CC Offset: 0x85699CC VA: 0x85699CC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x856AFBC Offset: 0x856AFBC VA: 0x856AFBC
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x856C544 Offset: 0x856C544 VA: 0x856C544
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x856DA64 Offset: 0x856DA64 VA: 0x856DA64
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x856EFD4 Offset: 0x856EFD4 VA: 0x856EFD4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85705A4 Offset: 0x85705A4 VA: 0x85705A4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8571B94 Offset: 0x8571B94 VA: 0x8571B94
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857316C Offset: 0x857316C VA: 0x857316C
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857474C Offset: 0x857474C VA: 0x857474C
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8575D44 Offset: 0x8575D44 VA: 0x8575D44
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8577324 Offset: 0x8577324 VA: 0x8577324
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857889C Offset: 0x857889C VA: 0x857889C
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8579DBC Offset: 0x8579DBC VA: 0x8579DBC
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857B2DC Offset: 0x857B2DC VA: 0x857B2DC
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857C80C Offset: 0x857C80C VA: 0x857C80C
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857DDEC Offset: 0x857DDEC VA: 0x857DDEC
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x857F444 Offset: 0x857F444 VA: 0x857F444
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8580A34 Offset: 0x8580A34 VA: 0x8580A34
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8582064 Offset: 0x8582064 VA: 0x8582064
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8583674 Offset: 0x8583674 VA: 0x8583674
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8584B9C Offset: 0x8584B9C VA: 0x8584B9C
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85860BC Offset: 0x85860BC VA: 0x85860BC
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85875DC Offset: 0x85875DC VA: 0x85875DC
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8588AFC Offset: 0x8588AFC VA: 0x8588AFC
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x858A03C Offset: 0x858A03C VA: 0x858A03C
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x858B57C Offset: 0x858B57C VA: 0x858B57C
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x858CADC Offset: 0x858CADC VA: 0x858CADC
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x858E09C Offset: 0x858E09C VA: 0x858E09C
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x858F634 Offset: 0x858F634 VA: 0x858F634
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8590E58 Offset: 0x8590E58 VA: 0x8590E58
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8592788 Offset: 0x8592788 VA: 0x8592788
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8593D20 Offset: 0x8593D20 VA: 0x8593D20
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85952E0 Offset: 0x85952E0 VA: 0x85952E0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8596870 Offset: 0x8596870 VA: 0x8596870
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8597E20 Offset: 0x8597E20 VA: 0x8597E20
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8599368 Offset: 0x8599368 VA: 0x8599368
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x859A890 Offset: 0x859A890 VA: 0x859A890
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x859BDF8 Offset: 0x859BDF8 VA: 0x859BDF8
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x859D428 Offset: 0x859D428 VA: 0x859D428
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x859EA98 Offset: 0x859EA98 VA: 0x859EA98
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A0020 Offset: 0x85A0020 VA: 0x85A0020
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A1540 Offset: 0x85A1540 VA: 0x85A1540
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A2AC8 Offset: 0x85A2AC8 VA: 0x85A2AC8
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A40B8 Offset: 0x85A40B8 VA: 0x85A40B8
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A5660 Offset: 0x85A5660 VA: 0x85A5660
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A6BE8 Offset: 0x85A6BE8 VA: 0x85A6BE8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A8150 Offset: 0x85A8150 VA: 0x85A8150
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85A96B8 Offset: 0x85A96B8 VA: 0x85A96B8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x85AAC88 Offset: 0x85AAC88 VA: 0x85AAC88
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA728 Offset: 0x84EA728 VA: 0x84EA728
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84EBCB8 Offset: 0x84EBCB8 VA: 0x84EBCB8
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84ED288 Offset: 0x84ED288 VA: 0x84ED288
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84EE7F0 Offset: 0x84EE7F0 VA: 0x84EE7F0
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84EFD58 Offset: 0x84EFD58 VA: 0x84EFD58
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F12C0 Offset: 0x84F12C0 VA: 0x84F12C0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F27E0 Offset: 0x84F27E0 VA: 0x84F27E0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F3D00 Offset: 0x84F3D00 VA: 0x84F3D00
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F5240 Offset: 0x84F5240 VA: 0x84F5240
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F6768 Offset: 0x84F6768 VA: 0x84F6768
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F7CA8 Offset: 0x84F7CA8 VA: 0x84F7CA8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84F91F0 Offset: 0x84F91F0 VA: 0x84F91F0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84FA738 Offset: 0x84FA738 VA: 0x84FA738
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84FBC80 Offset: 0x84FBC80 VA: 0x84FBC80
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84FD1C8 Offset: 0x84FD1C8 VA: 0x84FD1C8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84FE710 Offset: 0x84FE710 VA: 0x84FE710
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x84FFC58 Offset: 0x84FFC58 VA: 0x84FFC58
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8501180 Offset: 0x8501180 VA: 0x8501180
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85026A0 Offset: 0x85026A0 VA: 0x85026A0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8503BE0 Offset: 0x8503BE0 VA: 0x8503BE0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8505108 Offset: 0x8505108 VA: 0x8505108
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8506678 Offset: 0x8506678 VA: 0x8506678
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8507C58 Offset: 0x8507C58 VA: 0x8507C58
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85091E0 Offset: 0x85091E0 VA: 0x85091E0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x850A728 Offset: 0x850A728 VA: 0x850A728
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x850BCB0 Offset: 0x850BCB0 VA: 0x850BCB0
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x850D218 Offset: 0x850D218 VA: 0x850D218
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x850E7A0 Offset: 0x850E7A0 VA: 0x850E7A0
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x850FD28 Offset: 0x850FD28 VA: 0x850FD28
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8511248 Offset: 0x8511248 VA: 0x8511248
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85127B8 Offset: 0x85127B8 VA: 0x85127B8
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855422C Offset: 0x855422C VA: 0x855422C
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85557F4 Offset: 0x85557F4 VA: 0x85557F4
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8556E04 Offset: 0x8556E04 VA: 0x8556E04
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8558394 Offset: 0x8558394 VA: 0x8558394
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855993C Offset: 0x855993C VA: 0x855993C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855AE74 Offset: 0x855AE74 VA: 0x855AE74
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855C414 Offset: 0x855C414 VA: 0x855C414
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855D9BC Offset: 0x855D9BC VA: 0x855D9BC
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x855EF2C Offset: 0x855EF2C VA: 0x855EF2C
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85604FC Offset: 0x85604FC VA: 0x85604FC
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8561A84 Offset: 0x8561A84 VA: 0x8561A84
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8562FA4 Offset: 0x8562FA4 VA: 0x8562FA4
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85644C4 Offset: 0x85644C4 VA: 0x85644C4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85659E4 Offset: 0x85659E4 VA: 0x85659E4
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8566F04 Offset: 0x8566F04 VA: 0x8566F04
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8568444 Offset: 0x8568444 VA: 0x8568444
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85699D4 Offset: 0x85699D4 VA: 0x85699D4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x856AFC4 Offset: 0x856AFC4 VA: 0x856AFC4
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x856C54C Offset: 0x856C54C VA: 0x856C54C
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x856DA6C Offset: 0x856DA6C VA: 0x856DA6C
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x856EFDC Offset: 0x856EFDC VA: 0x856EFDC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85705AC Offset: 0x85705AC VA: 0x85705AC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8571B9C Offset: 0x8571B9C VA: 0x8571B9C
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8573174 Offset: 0x8573174 VA: 0x8573174
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8574754 Offset: 0x8574754 VA: 0x8574754
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8575D4C Offset: 0x8575D4C VA: 0x8575D4C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x857732C Offset: 0x857732C VA: 0x857732C
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85788A4 Offset: 0x85788A4 VA: 0x85788A4
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8579DC4 Offset: 0x8579DC4 VA: 0x8579DC4
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x857B2E4 Offset: 0x857B2E4 VA: 0x857B2E4
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x857C814 Offset: 0x857C814 VA: 0x857C814
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x857DDF4 Offset: 0x857DDF4 VA: 0x857DDF4
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x857F44C Offset: 0x857F44C VA: 0x857F44C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8580A3C Offset: 0x8580A3C VA: 0x8580A3C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858206C Offset: 0x858206C VA: 0x858206C
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858367C Offset: 0x858367C VA: 0x858367C
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8584BA4 Offset: 0x8584BA4 VA: 0x8584BA4
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85860C4 Offset: 0x85860C4 VA: 0x85860C4
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85875E4 Offset: 0x85875E4 VA: 0x85875E4
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8588B04 Offset: 0x8588B04 VA: 0x8588B04
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858A044 Offset: 0x858A044 VA: 0x858A044
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858B584 Offset: 0x858B584 VA: 0x858B584
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858CAE4 Offset: 0x858CAE4 VA: 0x858CAE4
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858E0A4 Offset: 0x858E0A4 VA: 0x858E0A4
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x858F63C Offset: 0x858F63C VA: 0x858F63C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8590E60 Offset: 0x8590E60 VA: 0x8590E60
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8592790 Offset: 0x8592790 VA: 0x8592790
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8593D28 Offset: 0x8593D28 VA: 0x8593D28
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85952E8 Offset: 0x85952E8 VA: 0x85952E8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8596878 Offset: 0x8596878 VA: 0x8596878
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8597E28 Offset: 0x8597E28 VA: 0x8597E28
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x8599370 Offset: 0x8599370 VA: 0x8599370
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x859A898 Offset: 0x859A898 VA: 0x859A898
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x859BE00 Offset: 0x859BE00 VA: 0x859BE00
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x859D430 Offset: 0x859D430 VA: 0x859D430
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x859EAA0 Offset: 0x859EAA0 VA: 0x859EAA0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A0028 Offset: 0x85A0028 VA: 0x85A0028
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A1548 Offset: 0x85A1548 VA: 0x85A1548
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A2AD0 Offset: 0x85A2AD0 VA: 0x85A2AD0
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A40C0 Offset: 0x85A40C0 VA: 0x85A40C0
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A5668 Offset: 0x85A5668 VA: 0x85A5668
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A6BF0 Offset: 0x85A6BF0 VA: 0x85A6BF0
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A8158 Offset: 0x85A8158 VA: 0x85A8158
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85A96C0 Offset: 0x85A96C0 VA: 0x85A96C0
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x85AAC90 Offset: 0x85AAC90 VA: 0x85AAC90
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA814 Offset: 0x84EA814 VA: 0x84EA814
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84EBDB4 Offset: 0x84EBDB4 VA: 0x84EBDB4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84ED384 Offset: 0x84ED384 VA: 0x84ED384
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84EE8DC Offset: 0x84EE8DC VA: 0x84EE8DC
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84EFE54 Offset: 0x84EFE54 VA: 0x84EFE54
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F13AC Offset: 0x84F13AC VA: 0x84F13AC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F28CC Offset: 0x84F28CC VA: 0x84F28CC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F3DEC Offset: 0x84F3DEC VA: 0x84F3DEC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F532C Offset: 0x84F532C VA: 0x84F532C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F6854 Offset: 0x84F6854 VA: 0x84F6854
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F7D94 Offset: 0x84F7D94 VA: 0x84F7D94
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84F92DC Offset: 0x84F92DC VA: 0x84F92DC
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84FA824 Offset: 0x84FA824 VA: 0x84FA824
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84FBD6C Offset: 0x84FBD6C VA: 0x84FBD6C
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84FD2B4 Offset: 0x84FD2B4 VA: 0x84FD2B4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84FE7FC Offset: 0x84FE7FC VA: 0x84FE7FC
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x84FFD44 Offset: 0x84FFD44 VA: 0x84FFD44
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850126C Offset: 0x850126C VA: 0x850126C
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850278C Offset: 0x850278C VA: 0x850278C
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8503CCC Offset: 0x8503CCC VA: 0x8503CCC
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85051F4 Offset: 0x85051F4 VA: 0x85051F4
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8506764 Offset: 0x8506764 VA: 0x8506764
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8507D54 Offset: 0x8507D54 VA: 0x8507D54
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85092CC Offset: 0x85092CC VA: 0x85092CC
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850A81C Offset: 0x850A81C VA: 0x850A81C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850BDAC Offset: 0x850BDAC VA: 0x850BDAC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850D304 Offset: 0x850D304 VA: 0x850D304
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850E89C Offset: 0x850E89C VA: 0x850E89C
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x850FE14 Offset: 0x850FE14 VA: 0x850FE14
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8511334 Offset: 0x8511334 VA: 0x8511334
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85128A4 Offset: 0x85128A4 VA: 0x85128A4
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8554318 Offset: 0x8554318 VA: 0x8554318
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85558F0 Offset: 0x85558F0 VA: 0x85558F0
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8556EF0 Offset: 0x8556EF0 VA: 0x8556EF0
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8558490 Offset: 0x8558490 VA: 0x8558490
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8559A28 Offset: 0x8559A28 VA: 0x8559A28
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x855AF60 Offset: 0x855AF60 VA: 0x855AF60
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x855C510 Offset: 0x855C510 VA: 0x855C510
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x855DAA8 Offset: 0x855DAA8 VA: 0x855DAA8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x855F028 Offset: 0x855F028 VA: 0x855F028
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85605F8 Offset: 0x85605F8 VA: 0x85605F8
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8561B70 Offset: 0x8561B70 VA: 0x8561B70
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8563090 Offset: 0x8563090 VA: 0x8563090
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85645B0 Offset: 0x85645B0 VA: 0x85645B0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8565AD0 Offset: 0x8565AD0 VA: 0x8565AD0
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8566FF0 Offset: 0x8566FF0 VA: 0x8566FF0
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8568530 Offset: 0x8568530 VA: 0x8568530
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8569AD0 Offset: 0x8569AD0 VA: 0x8569AD0
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x856B0C0 Offset: 0x856B0C0 VA: 0x856B0C0
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x856C638 Offset: 0x856C638 VA: 0x856C638
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x856DB58 Offset: 0x856DB58 VA: 0x856DB58
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x856F0D8 Offset: 0x856F0D8 VA: 0x856F0D8
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85706A8 Offset: 0x85706A8 VA: 0x85706A8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8571C98 Offset: 0x8571C98 VA: 0x8571C98
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8573260 Offset: 0x8573260 VA: 0x8573260
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8574850 Offset: 0x8574850 VA: 0x8574850
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8575E48 Offset: 0x8575E48 VA: 0x8575E48
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8577418 Offset: 0x8577418 VA: 0x8577418
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8578990 Offset: 0x8578990 VA: 0x8578990
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8579EB0 Offset: 0x8579EB0 VA: 0x8579EB0
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x857B3D0 Offset: 0x857B3D0 VA: 0x857B3D0
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x857C900 Offset: 0x857C900 VA: 0x857C900
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x857DEF0 Offset: 0x857DEF0 VA: 0x857DEF0
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x857F548 Offset: 0x857F548 VA: 0x857F548
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8580B38 Offset: 0x8580B38 VA: 0x8580B38
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8582168 Offset: 0x8582168 VA: 0x8582168
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8583768 Offset: 0x8583768 VA: 0x8583768
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8584C90 Offset: 0x8584C90 VA: 0x8584C90
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85861B0 Offset: 0x85861B0 VA: 0x85861B0
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85876D0 Offset: 0x85876D0 VA: 0x85876D0
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8588BF0 Offset: 0x8588BF0 VA: 0x8588BF0
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x858A130 Offset: 0x858A130 VA: 0x858A130
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x858B670 Offset: 0x858B670 VA: 0x858B670
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x858CBD0 Offset: 0x858CBD0 VA: 0x858CBD0
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x858E190 Offset: 0x858E190 VA: 0x858E190
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x858F728 Offset: 0x858F728 VA: 0x858F728
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8591000 Offset: 0x8591000 VA: 0x8591000
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859287C Offset: 0x859287C VA: 0x859287C
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8593E24 Offset: 0x8593E24 VA: 0x8593E24
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85953D4 Offset: 0x85953D4 VA: 0x85953D4
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8596974 Offset: 0x8596974 VA: 0x8596974
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x8597F14 Offset: 0x8597F14 VA: 0x8597F14
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859945C Offset: 0x859945C VA: 0x859945C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859A984 Offset: 0x859A984 VA: 0x859A984
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859BEFC Offset: 0x859BEFC VA: 0x859BEFC
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859D52C Offset: 0x859D52C VA: 0x859D52C
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x859EB9C Offset: 0x859EB9C VA: 0x859EB9C
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A0114 Offset: 0x85A0114 VA: 0x85A0114
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A1634 Offset: 0x85A1634 VA: 0x85A1634
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A2BCC Offset: 0x85A2BCC VA: 0x85A2BCC
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A41BC Offset: 0x85A41BC VA: 0x85A41BC
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A5754 Offset: 0x85A5754 VA: 0x85A5754
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A6CEC Offset: 0x85A6CEC VA: 0x85A6CEC
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A8244 Offset: 0x85A8244 VA: 0x85A8244
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85A97BC Offset: 0x85A97BC VA: 0x85A97BC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x85AAD8C Offset: 0x85AAD8C VA: 0x85AAD8C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private void System.Collections.Generic.ICollection<T>.Add(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA820 Offset: 0x84EA820 VA: 0x84EA820
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84EBDC0 Offset: 0x84EBDC0 VA: 0x84EBDC0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84ED390 Offset: 0x84ED390 VA: 0x84ED390
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84EE8E8 Offset: 0x84EE8E8 VA: 0x84EE8E8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84EFE60 Offset: 0x84EFE60 VA: 0x84EFE60
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F13B8 Offset: 0x84F13B8 VA: 0x84F13B8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F28D8 Offset: 0x84F28D8 VA: 0x84F28D8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F3DF8 Offset: 0x84F3DF8 VA: 0x84F3DF8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F5338 Offset: 0x84F5338 VA: 0x84F5338
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F6860 Offset: 0x84F6860 VA: 0x84F6860
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F7DA0 Offset: 0x84F7DA0 VA: 0x84F7DA0
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84F92E8 Offset: 0x84F92E8 VA: 0x84F92E8
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84FA830 Offset: 0x84FA830 VA: 0x84FA830
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84FBD78 Offset: 0x84FBD78 VA: 0x84FBD78
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84FD2C0 Offset: 0x84FD2C0 VA: 0x84FD2C0
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84FE808 Offset: 0x84FE808 VA: 0x84FE808
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x84FFD50 Offset: 0x84FFD50 VA: 0x84FFD50
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8501278 Offset: 0x8501278 VA: 0x8501278
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8502798 Offset: 0x8502798 VA: 0x8502798
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8503CD8 Offset: 0x8503CD8 VA: 0x8503CD8
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8505200 Offset: 0x8505200 VA: 0x8505200
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8506770 Offset: 0x8506770 VA: 0x8506770
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8507D60 Offset: 0x8507D60 VA: 0x8507D60
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85092D8 Offset: 0x85092D8 VA: 0x85092D8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x850A828 Offset: 0x850A828 VA: 0x850A828
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x850BDB8 Offset: 0x850BDB8 VA: 0x850BDB8
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x850D310 Offset: 0x850D310 VA: 0x850D310
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x850E8A8 Offset: 0x850E8A8 VA: 0x850E8A8
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x850FE20 Offset: 0x850FE20 VA: 0x850FE20
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8511340 Offset: 0x8511340 VA: 0x8511340
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85128B0 Offset: 0x85128B0 VA: 0x85128B0
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8554324 Offset: 0x8554324 VA: 0x8554324
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85558FC Offset: 0x85558FC VA: 0x85558FC
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8556EFC Offset: 0x8556EFC VA: 0x8556EFC
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x855849C Offset: 0x855849C VA: 0x855849C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8559A34 Offset: 0x8559A34 VA: 0x8559A34
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x855AF6C Offset: 0x855AF6C VA: 0x855AF6C
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x855C51C Offset: 0x855C51C VA: 0x855C51C
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x855DAB4 Offset: 0x855DAB4 VA: 0x855DAB4
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x855F034 Offset: 0x855F034 VA: 0x855F034
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8560604 Offset: 0x8560604 VA: 0x8560604
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8561B7C Offset: 0x8561B7C VA: 0x8561B7C
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856309C Offset: 0x856309C VA: 0x856309C
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85645BC Offset: 0x85645BC VA: 0x85645BC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8565ADC Offset: 0x8565ADC VA: 0x8565ADC
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8566FFC Offset: 0x8566FFC VA: 0x8566FFC
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856853C Offset: 0x856853C VA: 0x856853C
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8569ADC Offset: 0x8569ADC VA: 0x8569ADC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856B0CC Offset: 0x856B0CC VA: 0x856B0CC
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856C644 Offset: 0x856C644 VA: 0x856C644
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856DB64 Offset: 0x856DB64 VA: 0x856DB64
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x856F0E4 Offset: 0x856F0E4 VA: 0x856F0E4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85706B4 Offset: 0x85706B4 VA: 0x85706B4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8571CA4 Offset: 0x8571CA4 VA: 0x8571CA4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857326C Offset: 0x857326C VA: 0x857326C
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857485C Offset: 0x857485C VA: 0x857485C
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8575E54 Offset: 0x8575E54 VA: 0x8575E54
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8577424 Offset: 0x8577424 VA: 0x8577424
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857899C Offset: 0x857899C VA: 0x857899C
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8579EBC Offset: 0x8579EBC VA: 0x8579EBC
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857B3DC Offset: 0x857B3DC VA: 0x857B3DC
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857C90C Offset: 0x857C90C VA: 0x857C90C
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857DEFC Offset: 0x857DEFC VA: 0x857DEFC
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x857F554 Offset: 0x857F554 VA: 0x857F554
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8580B44 Offset: 0x8580B44 VA: 0x8580B44
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8582174 Offset: 0x8582174 VA: 0x8582174
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8583774 Offset: 0x8583774 VA: 0x8583774
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8584C9C Offset: 0x8584C9C VA: 0x8584C9C
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85861BC Offset: 0x85861BC VA: 0x85861BC
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85876DC Offset: 0x85876DC VA: 0x85876DC
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8588BFC Offset: 0x8588BFC VA: 0x8588BFC
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x858A13C Offset: 0x858A13C VA: 0x858A13C
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x858B67C Offset: 0x858B67C VA: 0x858B67C
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x858CBDC Offset: 0x858CBDC VA: 0x858CBDC
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x858E19C Offset: 0x858E19C VA: 0x858E19C
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x858F734 Offset: 0x858F734 VA: 0x858F734
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x859100C Offset: 0x859100C VA: 0x859100C
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8592888 Offset: 0x8592888 VA: 0x8592888
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8593E30 Offset: 0x8593E30 VA: 0x8593E30
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85953E0 Offset: 0x85953E0 VA: 0x85953E0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8596980 Offset: 0x8596980 VA: 0x8596980
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8597F20 Offset: 0x8597F20 VA: 0x8597F20
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8599468 Offset: 0x8599468 VA: 0x8599468
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x859A990 Offset: 0x859A990 VA: 0x859A990
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x859BF08 Offset: 0x859BF08 VA: 0x859BF08
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x859D538 Offset: 0x859D538 VA: 0x859D538
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x859EBA8 Offset: 0x859EBA8 VA: 0x859EBA8
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A0120 Offset: 0x85A0120 VA: 0x85A0120
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A1640 Offset: 0x85A1640 VA: 0x85A1640
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A2BD8 Offset: 0x85A2BD8 VA: 0x85A2BD8
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A41C8 Offset: 0x85A41C8 VA: 0x85A41C8
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A5760 Offset: 0x85A5760 VA: 0x85A5760
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A6CF8 Offset: 0x85A6CF8 VA: 0x85A6CF8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A8250 Offset: 0x85A8250 VA: 0x85A8250
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85A97C8 Offset: 0x85A97C8 VA: 0x85A97C8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x85AAD98 Offset: 0x85AAD98 VA: 0x85AAD98
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private void System.Collections.Generic.ICollection<T>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA82C Offset: 0x84EA82C VA: 0x84EA82C
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84EBDCC Offset: 0x84EBDCC VA: 0x84EBDCC
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84ED39C Offset: 0x84ED39C VA: 0x84ED39C
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84EE8F4 Offset: 0x84EE8F4 VA: 0x84EE8F4
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84EFE6C Offset: 0x84EFE6C VA: 0x84EFE6C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F13C4 Offset: 0x84F13C4 VA: 0x84F13C4
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F28E4 Offset: 0x84F28E4 VA: 0x84F28E4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F3E04 Offset: 0x84F3E04 VA: 0x84F3E04
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F5344 Offset: 0x84F5344 VA: 0x84F5344
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F686C Offset: 0x84F686C VA: 0x84F686C
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F7DAC Offset: 0x84F7DAC VA: 0x84F7DAC
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84F92F4 Offset: 0x84F92F4 VA: 0x84F92F4
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84FA83C Offset: 0x84FA83C VA: 0x84FA83C
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84FBD84 Offset: 0x84FBD84 VA: 0x84FBD84
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84FD2CC Offset: 0x84FD2CC VA: 0x84FD2CC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84FE814 Offset: 0x84FE814 VA: 0x84FE814
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x84FFD5C Offset: 0x84FFD5C VA: 0x84FFD5C
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8501284 Offset: 0x8501284 VA: 0x8501284
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85027A4 Offset: 0x85027A4 VA: 0x85027A4
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8503CE4 Offset: 0x8503CE4 VA: 0x8503CE4
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850520C Offset: 0x850520C VA: 0x850520C
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850677C Offset: 0x850677C VA: 0x850677C
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8507D6C Offset: 0x8507D6C VA: 0x8507D6C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85092E4 Offset: 0x85092E4 VA: 0x85092E4
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850A834 Offset: 0x850A834 VA: 0x850A834
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850BDC4 Offset: 0x850BDC4 VA: 0x850BDC4
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850D31C Offset: 0x850D31C VA: 0x850D31C
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850E8B4 Offset: 0x850E8B4 VA: 0x850E8B4
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x850FE2C Offset: 0x850FE2C VA: 0x850FE2C
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x851134C Offset: 0x851134C VA: 0x851134C
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85128BC Offset: 0x85128BC VA: 0x85128BC
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8554330 Offset: 0x8554330 VA: 0x8554330
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8555908 Offset: 0x8555908 VA: 0x8555908
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8556F08 Offset: 0x8556F08 VA: 0x8556F08
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85584A8 Offset: 0x85584A8 VA: 0x85584A8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8559A40 Offset: 0x8559A40 VA: 0x8559A40
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x855AF78 Offset: 0x855AF78 VA: 0x855AF78
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x855C528 Offset: 0x855C528 VA: 0x855C528
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x855DAC0 Offset: 0x855DAC0 VA: 0x855DAC0
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x855F040 Offset: 0x855F040 VA: 0x855F040
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8560610 Offset: 0x8560610 VA: 0x8560610
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8561B88 Offset: 0x8561B88 VA: 0x8561B88
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85630A8 Offset: 0x85630A8 VA: 0x85630A8
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85645C8 Offset: 0x85645C8 VA: 0x85645C8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8565AE8 Offset: 0x8565AE8 VA: 0x8565AE8
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8567008 Offset: 0x8567008 VA: 0x8567008
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8568548 Offset: 0x8568548 VA: 0x8568548
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8569AE8 Offset: 0x8569AE8 VA: 0x8569AE8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x856B0D8 Offset: 0x856B0D8 VA: 0x856B0D8
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x856C650 Offset: 0x856C650 VA: 0x856C650
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x856DB70 Offset: 0x856DB70 VA: 0x856DB70
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x856F0F0 Offset: 0x856F0F0 VA: 0x856F0F0
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85706C0 Offset: 0x85706C0 VA: 0x85706C0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8571CB0 Offset: 0x8571CB0 VA: 0x8571CB0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8573278 Offset: 0x8573278 VA: 0x8573278
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8574868 Offset: 0x8574868 VA: 0x8574868
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8575E60 Offset: 0x8575E60 VA: 0x8575E60
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8577430 Offset: 0x8577430 VA: 0x8577430
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85789A8 Offset: 0x85789A8 VA: 0x85789A8
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8579EC8 Offset: 0x8579EC8 VA: 0x8579EC8
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x857B3E8 Offset: 0x857B3E8 VA: 0x857B3E8
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x857C918 Offset: 0x857C918 VA: 0x857C918
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x857DF08 Offset: 0x857DF08 VA: 0x857DF08
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x857F560 Offset: 0x857F560 VA: 0x857F560
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8580B50 Offset: 0x8580B50 VA: 0x8580B50
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8582180 Offset: 0x8582180 VA: 0x8582180
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8583780 Offset: 0x8583780 VA: 0x8583780
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8584CA8 Offset: 0x8584CA8 VA: 0x8584CA8
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85861C8 Offset: 0x85861C8 VA: 0x85861C8
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85876E8 Offset: 0x85876E8 VA: 0x85876E8
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8588C08 Offset: 0x8588C08 VA: 0x8588C08
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x858A148 Offset: 0x858A148 VA: 0x858A148
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x858B688 Offset: 0x858B688 VA: 0x858B688
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x858CBE8 Offset: 0x858CBE8 VA: 0x858CBE8
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x858E1A8 Offset: 0x858E1A8 VA: 0x858E1A8
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x858F740 Offset: 0x858F740 VA: 0x858F740
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8591018 Offset: 0x8591018 VA: 0x8591018
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8592894 Offset: 0x8592894 VA: 0x8592894
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8593E3C Offset: 0x8593E3C VA: 0x8593E3C
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85953EC Offset: 0x85953EC VA: 0x85953EC
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x859698C Offset: 0x859698C VA: 0x859698C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8597F2C Offset: 0x8597F2C VA: 0x8597F2C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x8599474 Offset: 0x8599474 VA: 0x8599474
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x859A99C Offset: 0x859A99C VA: 0x859A99C
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x859BF14 Offset: 0x859BF14 VA: 0x859BF14
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x859D544 Offset: 0x859D544 VA: 0x859D544
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x859EBB4 Offset: 0x859EBB4 VA: 0x859EBB4
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A012C Offset: 0x85A012C VA: 0x85A012C
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A164C Offset: 0x85A164C VA: 0x85A164C
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A2BE4 Offset: 0x85A2BE4 VA: 0x85A2BE4
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A41D4 Offset: 0x85A41D4 VA: 0x85A41D4
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A576C Offset: 0x85A576C VA: 0x85A576C
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A6D04 Offset: 0x85A6D04 VA: 0x85A6D04
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A825C Offset: 0x85A825C VA: 0x85A825C
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85A97D4 Offset: 0x85A97D4 VA: 0x85A97D4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x85AADA4 Offset: 0x85AADA4 VA: 0x85AADA4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.IList<T>.Insert(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA838 Offset: 0x84EA838 VA: 0x84EA838
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84EBDD8 Offset: 0x84EBDD8 VA: 0x84EBDD8
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84ED3A8 Offset: 0x84ED3A8 VA: 0x84ED3A8
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84EE900 Offset: 0x84EE900 VA: 0x84EE900
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84EFE78 Offset: 0x84EFE78 VA: 0x84EFE78
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F13D0 Offset: 0x84F13D0 VA: 0x84F13D0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F28F0 Offset: 0x84F28F0 VA: 0x84F28F0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F3E10 Offset: 0x84F3E10 VA: 0x84F3E10
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F5350 Offset: 0x84F5350 VA: 0x84F5350
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F6878 Offset: 0x84F6878 VA: 0x84F6878
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F7DB8 Offset: 0x84F7DB8 VA: 0x84F7DB8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84F9300 Offset: 0x84F9300 VA: 0x84F9300
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84FA848 Offset: 0x84FA848 VA: 0x84FA848
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84FBD90 Offset: 0x84FBD90 VA: 0x84FBD90
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84FD2D8 Offset: 0x84FD2D8 VA: 0x84FD2D8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84FE820 Offset: 0x84FE820 VA: 0x84FE820
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x84FFD68 Offset: 0x84FFD68 VA: 0x84FFD68
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8501290 Offset: 0x8501290 VA: 0x8501290
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85027B0 Offset: 0x85027B0 VA: 0x85027B0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8503CF0 Offset: 0x8503CF0 VA: 0x8503CF0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8505218 Offset: 0x8505218 VA: 0x8505218
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8506788 Offset: 0x8506788 VA: 0x8506788
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8507D78 Offset: 0x8507D78 VA: 0x8507D78
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85092F0 Offset: 0x85092F0 VA: 0x85092F0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x850A840 Offset: 0x850A840 VA: 0x850A840
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x850BDD0 Offset: 0x850BDD0 VA: 0x850BDD0
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x850D328 Offset: 0x850D328 VA: 0x850D328
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x850E8C0 Offset: 0x850E8C0 VA: 0x850E8C0
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x850FE38 Offset: 0x850FE38 VA: 0x850FE38
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8511358 Offset: 0x8511358 VA: 0x8511358
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85128C8 Offset: 0x85128C8 VA: 0x85128C8
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x855433C Offset: 0x855433C VA: 0x855433C
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8555914 Offset: 0x8555914 VA: 0x8555914
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8556F14 Offset: 0x8556F14 VA: 0x8556F14
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85584B4 Offset: 0x85584B4 VA: 0x85584B4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8559A4C Offset: 0x8559A4C VA: 0x8559A4C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x855AF84 Offset: 0x855AF84 VA: 0x855AF84
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x855C534 Offset: 0x855C534 VA: 0x855C534
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x855DACC Offset: 0x855DACC VA: 0x855DACC
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x855F04C Offset: 0x855F04C VA: 0x855F04C
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x856061C Offset: 0x856061C VA: 0x856061C
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8561B94 Offset: 0x8561B94 VA: 0x8561B94
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85630B4 Offset: 0x85630B4 VA: 0x85630B4
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85645D4 Offset: 0x85645D4 VA: 0x85645D4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8565AF4 Offset: 0x8565AF4 VA: 0x8565AF4
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8567014 Offset: 0x8567014 VA: 0x8567014
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8568554 Offset: 0x8568554 VA: 0x8568554
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8569AF4 Offset: 0x8569AF4 VA: 0x8569AF4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x856B0E4 Offset: 0x856B0E4 VA: 0x856B0E4
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x856C65C Offset: 0x856C65C VA: 0x856C65C
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x856DB7C Offset: 0x856DB7C VA: 0x856DB7C
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x856F0FC Offset: 0x856F0FC VA: 0x856F0FC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85706CC Offset: 0x85706CC VA: 0x85706CC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8571CBC Offset: 0x8571CBC VA: 0x8571CBC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8573284 Offset: 0x8573284 VA: 0x8573284
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8574874 Offset: 0x8574874 VA: 0x8574874
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8575E6C Offset: 0x8575E6C VA: 0x8575E6C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x857743C Offset: 0x857743C VA: 0x857743C
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85789B4 Offset: 0x85789B4 VA: 0x85789B4
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8579ED4 Offset: 0x8579ED4 VA: 0x8579ED4
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x857B3F4 Offset: 0x857B3F4 VA: 0x857B3F4
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x857C924 Offset: 0x857C924 VA: 0x857C924
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x857DF14 Offset: 0x857DF14 VA: 0x857DF14
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x857F56C Offset: 0x857F56C VA: 0x857F56C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8580B5C Offset: 0x8580B5C VA: 0x8580B5C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858218C Offset: 0x858218C VA: 0x858218C
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858378C Offset: 0x858378C VA: 0x858378C
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8584CB4 Offset: 0x8584CB4 VA: 0x8584CB4
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85861D4 Offset: 0x85861D4 VA: 0x85861D4
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85876F4 Offset: 0x85876F4 VA: 0x85876F4
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8588C14 Offset: 0x8588C14 VA: 0x8588C14
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858A154 Offset: 0x858A154 VA: 0x858A154
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858B694 Offset: 0x858B694 VA: 0x858B694
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858CBF4 Offset: 0x858CBF4 VA: 0x858CBF4
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858E1B4 Offset: 0x858E1B4 VA: 0x858E1B4
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x858F74C Offset: 0x858F74C VA: 0x858F74C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8591024 Offset: 0x8591024 VA: 0x8591024
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85928A0 Offset: 0x85928A0 VA: 0x85928A0
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8593E48 Offset: 0x8593E48 VA: 0x8593E48
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85953F8 Offset: 0x85953F8 VA: 0x85953F8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8596998 Offset: 0x8596998 VA: 0x8596998
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8597F38 Offset: 0x8597F38 VA: 0x8597F38
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x8599480 Offset: 0x8599480 VA: 0x8599480
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x859A9A8 Offset: 0x859A9A8 VA: 0x859A9A8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x859BF20 Offset: 0x859BF20 VA: 0x859BF20
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x859D550 Offset: 0x859D550 VA: 0x859D550
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x859EBC0 Offset: 0x859EBC0 VA: 0x859EBC0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A0138 Offset: 0x85A0138 VA: 0x85A0138
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A1658 Offset: 0x85A1658 VA: 0x85A1658
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A2BF0 Offset: 0x85A2BF0 VA: 0x85A2BF0
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A41E0 Offset: 0x85A41E0 VA: 0x85A41E0
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A5778 Offset: 0x85A5778 VA: 0x85A5778
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A6D10 Offset: 0x85A6D10 VA: 0x85A6D10
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A8268 Offset: 0x85A8268 VA: 0x85A8268
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85A97E0 Offset: 0x85A97E0 VA: 0x85A97E0
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x85AADB0 Offset: 0x85AADB0 VA: 0x85AADB0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private bool System.Collections.Generic.ICollection<T>.Remove(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA844 Offset: 0x84EA844 VA: 0x84EA844
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84EBDE4 Offset: 0x84EBDE4 VA: 0x84EBDE4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84ED3B4 Offset: 0x84ED3B4 VA: 0x84ED3B4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84EE90C Offset: 0x84EE90C VA: 0x84EE90C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84EFE84 Offset: 0x84EFE84 VA: 0x84EFE84
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F13DC Offset: 0x84F13DC VA: 0x84F13DC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F28FC Offset: 0x84F28FC VA: 0x84F28FC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F3E1C Offset: 0x84F3E1C VA: 0x84F3E1C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F535C Offset: 0x84F535C VA: 0x84F535C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F6884 Offset: 0x84F6884 VA: 0x84F6884
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F7DC4 Offset: 0x84F7DC4 VA: 0x84F7DC4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84F930C Offset: 0x84F930C VA: 0x84F930C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84FA854 Offset: 0x84FA854 VA: 0x84FA854
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84FBD9C Offset: 0x84FBD9C VA: 0x84FBD9C
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84FD2E4 Offset: 0x84FD2E4 VA: 0x84FD2E4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84FE82C Offset: 0x84FE82C VA: 0x84FE82C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x84FFD74 Offset: 0x84FFD74 VA: 0x84FFD74
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850129C Offset: 0x850129C VA: 0x850129C
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85027BC Offset: 0x85027BC VA: 0x85027BC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8503CFC Offset: 0x8503CFC VA: 0x8503CFC
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8505224 Offset: 0x8505224 VA: 0x8505224
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8506794 Offset: 0x8506794 VA: 0x8506794
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8507D84 Offset: 0x8507D84 VA: 0x8507D84
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85092FC Offset: 0x85092FC VA: 0x85092FC
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850A84C Offset: 0x850A84C VA: 0x850A84C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850BDDC Offset: 0x850BDDC VA: 0x850BDDC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850D334 Offset: 0x850D334 VA: 0x850D334
	|-ReadOnlyCollection<bool>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850E8CC Offset: 0x850E8CC VA: 0x850E8CC
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x850FE44 Offset: 0x850FE44 VA: 0x850FE44
	|-ReadOnlyCollection<byte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8511364 Offset: 0x8511364 VA: 0x8511364
	|-ReadOnlyCollection<char>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85128D4 Offset: 0x85128D4 VA: 0x85128D4
	|-ReadOnlyCollection<Color>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8554348 Offset: 0x8554348 VA: 0x8554348
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8555920 Offset: 0x8555920 VA: 0x8555920
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8556F20 Offset: 0x8556F20 VA: 0x8556F20
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85584C0 Offset: 0x85584C0 VA: 0x85584C0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8559A58 Offset: 0x8559A58 VA: 0x8559A58
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x855AF90 Offset: 0x855AF90 VA: 0x855AF90
	|-ReadOnlyCollection<double>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x855C540 Offset: 0x855C540 VA: 0x855C540
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x855DAD8 Offset: 0x855DAD8 VA: 0x855DAD8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x855F058 Offset: 0x855F058 VA: 0x855F058
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8560628 Offset: 0x8560628 VA: 0x8560628
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8561BA0 Offset: 0x8561BA0 VA: 0x8561BA0
	|-ReadOnlyCollection<short>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85630C0 Offset: 0x85630C0 VA: 0x85630C0
	|-ReadOnlyCollection<int>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85645E0 Offset: 0x85645E0 VA: 0x85645E0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8565B00 Offset: 0x8565B00 VA: 0x8565B00
	|-ReadOnlyCollection<long>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8567020 Offset: 0x8567020 VA: 0x8567020
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8568560 Offset: 0x8568560 VA: 0x8568560
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8569B00 Offset: 0x8569B00 VA: 0x8569B00
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x856B0F0 Offset: 0x856B0F0 VA: 0x856B0F0
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x856C668 Offset: 0x856C668 VA: 0x856C668
	|-ReadOnlyCollection<object>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x856DB88 Offset: 0x856DB88 VA: 0x856DB88
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x856F108 Offset: 0x856F108 VA: 0x856F108
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85706D8 Offset: 0x85706D8 VA: 0x85706D8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8571CC8 Offset: 0x8571CC8 VA: 0x8571CC8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8573290 Offset: 0x8573290 VA: 0x8573290
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8574880 Offset: 0x8574880 VA: 0x8574880
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8575E78 Offset: 0x8575E78 VA: 0x8575E78
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8577448 Offset: 0x8577448 VA: 0x8577448
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85789C0 Offset: 0x85789C0 VA: 0x85789C0
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8579EE0 Offset: 0x8579EE0 VA: 0x8579EE0
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x857B400 Offset: 0x857B400 VA: 0x857B400
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x857C930 Offset: 0x857C930 VA: 0x857C930
	|-ReadOnlyCollection<float>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x857DF20 Offset: 0x857DF20 VA: 0x857DF20
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x857F578 Offset: 0x857F578 VA: 0x857F578
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8580B68 Offset: 0x8580B68 VA: 0x8580B68
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8582198 Offset: 0x8582198 VA: 0x8582198
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8583798 Offset: 0x8583798 VA: 0x8583798
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8584CC0 Offset: 0x8584CC0 VA: 0x8584CC0
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85861E0 Offset: 0x85861E0 VA: 0x85861E0
	|-ReadOnlyCollection<uint>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8587700 Offset: 0x8587700 VA: 0x8587700
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8588C20 Offset: 0x8588C20 VA: 0x8588C20
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x858A160 Offset: 0x858A160 VA: 0x858A160
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x858B6A0 Offset: 0x858B6A0 VA: 0x858B6A0
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x858CC00 Offset: 0x858CC00 VA: 0x858CC00
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x858E1C0 Offset: 0x858E1C0 VA: 0x858E1C0
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x858F758 Offset: 0x858F758 VA: 0x858F758
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8591030 Offset: 0x8591030 VA: 0x8591030
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85928AC Offset: 0x85928AC VA: 0x85928AC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8593E54 Offset: 0x8593E54 VA: 0x8593E54
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8595404 Offset: 0x8595404 VA: 0x8595404
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85969A4 Offset: 0x85969A4 VA: 0x85969A4
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x8597F44 Offset: 0x8597F44 VA: 0x8597F44
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x859948C Offset: 0x859948C VA: 0x859948C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x859A9B4 Offset: 0x859A9B4 VA: 0x859A9B4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x859BF2C Offset: 0x859BF2C VA: 0x859BF2C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x859D55C Offset: 0x859D55C VA: 0x859D55C
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x859EBCC Offset: 0x859EBCC VA: 0x859EBCC
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A0144 Offset: 0x85A0144 VA: 0x85A0144
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A1664 Offset: 0x85A1664 VA: 0x85A1664
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A2BFC Offset: 0x85A2BFC VA: 0x85A2BFC
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A41EC Offset: 0x85A41EC VA: 0x85A41EC
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A5784 Offset: 0x85A5784 VA: 0x85A5784
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A6D1C Offset: 0x85A6D1C VA: 0x85A6D1C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A8274 Offset: 0x85A8274 VA: 0x85A8274
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85A97EC Offset: 0x85A97EC VA: 0x85A97EC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x85AADBC Offset: 0x85AADBC VA: 0x85AADBC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA864 Offset: 0x84EA864 VA: 0x84EA864
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84EBE04 Offset: 0x84EBE04 VA: 0x84EBE04
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84ED3D4 Offset: 0x84ED3D4 VA: 0x84ED3D4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84EE92C Offset: 0x84EE92C VA: 0x84EE92C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84EFEA4 Offset: 0x84EFEA4 VA: 0x84EFEA4
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F13FC Offset: 0x84F13FC VA: 0x84F13FC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F291C Offset: 0x84F291C VA: 0x84F291C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F3E3C Offset: 0x84F3E3C VA: 0x84F3E3C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F537C Offset: 0x84F537C VA: 0x84F537C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F68A4 Offset: 0x84F68A4 VA: 0x84F68A4
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F7DE4 Offset: 0x84F7DE4 VA: 0x84F7DE4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84F932C Offset: 0x84F932C VA: 0x84F932C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84FA874 Offset: 0x84FA874 VA: 0x84FA874
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84FBDBC Offset: 0x84FBDBC VA: 0x84FBDBC
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84FD304 Offset: 0x84FD304 VA: 0x84FD304
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84FE84C Offset: 0x84FE84C VA: 0x84FE84C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x84FFD94 Offset: 0x84FFD94 VA: 0x84FFD94
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85012BC Offset: 0x85012BC VA: 0x85012BC
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85027DC Offset: 0x85027DC VA: 0x85027DC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8503D1C Offset: 0x8503D1C VA: 0x8503D1C
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8505244 Offset: 0x8505244 VA: 0x8505244
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85067B4 Offset: 0x85067B4 VA: 0x85067B4
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8507DA4 Offset: 0x8507DA4 VA: 0x8507DA4
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850931C Offset: 0x850931C VA: 0x850931C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850A86C Offset: 0x850A86C VA: 0x850A86C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850BDFC Offset: 0x850BDFC VA: 0x850BDFC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850D354 Offset: 0x850D354 VA: 0x850D354
	|-ReadOnlyCollection<bool>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850E8EC Offset: 0x850E8EC VA: 0x850E8EC
	|-ReadOnlyCollection<Bounds>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x850FE64 Offset: 0x850FE64 VA: 0x850FE64
	|-ReadOnlyCollection<byte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8511384 Offset: 0x8511384 VA: 0x8511384
	|-ReadOnlyCollection<char>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85128F4 Offset: 0x85128F4 VA: 0x85128F4
	|-ReadOnlyCollection<Color>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8554368 Offset: 0x8554368 VA: 0x8554368
	|-ReadOnlyCollection<Color32>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8555940 Offset: 0x8555940 VA: 0x8555940
	|-ReadOnlyCollection<CombineInstance>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8556F40 Offset: 0x8556F40 VA: 0x8556F40
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85584E0 Offset: 0x85584E0 VA: 0x85584E0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8559A78 Offset: 0x8559A78 VA: 0x8559A78
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x855AFB0 Offset: 0x855AFB0 VA: 0x855AFB0
	|-ReadOnlyCollection<double>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x855C560 Offset: 0x855C560 VA: 0x855C560
	|-ReadOnlyCollection<EntityInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x855DAF8 Offset: 0x855DAF8 VA: 0x855DAF8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x855F078 Offset: 0x855F078 VA: 0x855F078
	|-ReadOnlyCollection<Frame>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8560648 Offset: 0x8560648 VA: 0x8560648
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8561BC0 Offset: 0x8561BC0 VA: 0x8561BC0
	|-ReadOnlyCollection<short>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85630E0 Offset: 0x85630E0 VA: 0x85630E0
	|-ReadOnlyCollection<int>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8564600 Offset: 0x8564600 VA: 0x8564600
	|-ReadOnlyCollection<Int32Enum>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8565B20 Offset: 0x8565B20 VA: 0x8565B20
	|-ReadOnlyCollection<long>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8567040 Offset: 0x8567040 VA: 0x8567040
	|-ReadOnlyCollection<IntPtr>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8568580 Offset: 0x8568580 VA: 0x8568580
	|-ReadOnlyCollection<IntervalNode>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8569B20 Offset: 0x8569B20 VA: 0x8569B20
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x856B110 Offset: 0x856B110 VA: 0x856B110
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x856C688 Offset: 0x856C688 VA: 0x856C688
	|-ReadOnlyCollection<object>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x856DBA8 Offset: 0x856DBA8 VA: 0x856DBA8
	|-ReadOnlyCollection<Playable>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x856F128 Offset: 0x856F128 VA: 0x856F128
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85706F8 Offset: 0x85706F8 VA: 0x85706F8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8571CE8 Offset: 0x8571CE8 VA: 0x8571CE8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85732B0 Offset: 0x85732B0 VA: 0x85732B0
	|-ReadOnlyCollection<Quaternion>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85748A0 Offset: 0x85748A0 VA: 0x85748A0
	|-ReadOnlyCollection<RaycastHit>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8575E98 Offset: 0x8575E98 VA: 0x8575E98
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8577468 Offset: 0x8577468 VA: 0x8577468
	|-ReadOnlyCollection<Rect>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85789E0 Offset: 0x85789E0 VA: 0x85789E0
	|-ReadOnlyCollection<ResourceID>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8579F00 Offset: 0x8579F00 VA: 0x8579F00
	|-ReadOnlyCollection<sbyte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x857B420 Offset: 0x857B420 VA: 0x857B420
	|-ReadOnlyCollection<Scene>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x857C950 Offset: 0x857C950 VA: 0x857C950
	|-ReadOnlyCollection<float>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x857DF40 Offset: 0x857DF40 VA: 0x857DF40
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x857F598 Offset: 0x857F598 VA: 0x857F598
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8580B88 Offset: 0x8580B88 VA: 0x8580B88
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85821B8 Offset: 0x85821B8 VA: 0x85821B8
	|-ReadOnlyCollection<UIVertex>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85837B8 Offset: 0x85837B8 VA: 0x85837B8
	|-ReadOnlyCollection<UInt128>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8584CE0 Offset: 0x8584CE0 VA: 0x8584CE0
	|-ReadOnlyCollection<ushort>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8586200 Offset: 0x8586200 VA: 0x8586200
	|-ReadOnlyCollection<uint>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8587720 Offset: 0x8587720 VA: 0x8587720
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8588C40 Offset: 0x8588C40 VA: 0x8588C40
	|-ReadOnlyCollection<ulong>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x858A180 Offset: 0x858A180 VA: 0x858A180
	|-ReadOnlyCollection<Vector2>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x858B6C0 Offset: 0x858B6C0 VA: 0x858B6C0
	|-ReadOnlyCollection<Vector2Int>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x858CC20 Offset: 0x858CC20 VA: 0x858CC20
	|-ReadOnlyCollection<Vector3>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x858E1E0 Offset: 0x858E1E0 VA: 0x858E1E0
	|-ReadOnlyCollection<Vector4>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x858F778 Offset: 0x858F778 VA: 0x858F778
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8591050 Offset: 0x8591050 VA: 0x8591050
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85928CC Offset: 0x85928CC VA: 0x85928CC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8593E74 Offset: 0x8593E74 VA: 0x8593E74
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8595424 Offset: 0x8595424 VA: 0x8595424
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85969C4 Offset: 0x85969C4 VA: 0x85969C4
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x8597F64 Offset: 0x8597F64 VA: 0x8597F64
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85994AC Offset: 0x85994AC VA: 0x85994AC
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x859A9D4 Offset: 0x859A9D4 VA: 0x859A9D4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x859BF4C Offset: 0x859BF4C VA: 0x859BF4C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x859D57C Offset: 0x859D57C VA: 0x859D57C
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x859EBEC Offset: 0x859EBEC VA: 0x859EBEC
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A0164 Offset: 0x85A0164 VA: 0x85A0164
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A1684 Offset: 0x85A1684 VA: 0x85A1684
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A2C1C Offset: 0x85A2C1C VA: 0x85A2C1C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A420C Offset: 0x85A420C VA: 0x85A420C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A57A4 Offset: 0x85A57A4 VA: 0x85A57A4
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A6D3C Offset: 0x85A6D3C VA: 0x85A6D3C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A8294 Offset: 0x85A8294 VA: 0x85A8294
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85A980C Offset: 0x85A980C VA: 0x85A980C
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x85AADDC Offset: 0x85AADDC VA: 0x85AADDC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IList<T>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA870 Offset: 0x84EA870 VA: 0x84EA870
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84EBE10 Offset: 0x84EBE10 VA: 0x84EBE10
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84ED3E0 Offset: 0x84ED3E0 VA: 0x84ED3E0
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84EE938 Offset: 0x84EE938 VA: 0x84EE938
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84EFEB0 Offset: 0x84EFEB0 VA: 0x84EFEB0
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F1408 Offset: 0x84F1408 VA: 0x84F1408
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F2928 Offset: 0x84F2928 VA: 0x84F2928
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F3E48 Offset: 0x84F3E48 VA: 0x84F3E48
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F5388 Offset: 0x84F5388 VA: 0x84F5388
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F68B0 Offset: 0x84F68B0 VA: 0x84F68B0
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F7DF0 Offset: 0x84F7DF0 VA: 0x84F7DF0
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84F9338 Offset: 0x84F9338 VA: 0x84F9338
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84FA880 Offset: 0x84FA880 VA: 0x84FA880
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84FBDC8 Offset: 0x84FBDC8 VA: 0x84FBDC8
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84FD310 Offset: 0x84FD310 VA: 0x84FD310
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84FE858 Offset: 0x84FE858 VA: 0x84FE858
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84FFDA0 Offset: 0x84FFDA0 VA: 0x84FFDA0
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85012C8 Offset: 0x85012C8 VA: 0x85012C8
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85027E8 Offset: 0x85027E8 VA: 0x85027E8
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8503D28 Offset: 0x8503D28 VA: 0x8503D28
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8505250 Offset: 0x8505250 VA: 0x8505250
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85067C0 Offset: 0x85067C0 VA: 0x85067C0
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8507DB0 Offset: 0x8507DB0 VA: 0x8507DB0
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8509328 Offset: 0x8509328 VA: 0x8509328
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x850A878 Offset: 0x850A878 VA: 0x850A878
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x850BE08 Offset: 0x850BE08 VA: 0x850BE08
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x850D360 Offset: 0x850D360 VA: 0x850D360
	|-ReadOnlyCollection<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x850E8F8 Offset: 0x850E8F8 VA: 0x850E8F8
	|-ReadOnlyCollection<Bounds>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x850FE70 Offset: 0x850FE70 VA: 0x850FE70
	|-ReadOnlyCollection<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8511390 Offset: 0x8511390 VA: 0x8511390
	|-ReadOnlyCollection<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8512900 Offset: 0x8512900 VA: 0x8512900
	|-ReadOnlyCollection<Color>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8554374 Offset: 0x8554374 VA: 0x8554374
	|-ReadOnlyCollection<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x855594C Offset: 0x855594C VA: 0x855594C
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8556F4C Offset: 0x8556F4C VA: 0x8556F4C
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85584EC Offset: 0x85584EC VA: 0x85584EC
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8559A84 Offset: 0x8559A84 VA: 0x8559A84
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x855AFBC Offset: 0x855AFBC VA: 0x855AFBC
	|-ReadOnlyCollection<double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x855C56C Offset: 0x855C56C VA: 0x855C56C
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x855DB04 Offset: 0x855DB04 VA: 0x855DB04
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x855F084 Offset: 0x855F084 VA: 0x855F084
	|-ReadOnlyCollection<Frame>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8560654 Offset: 0x8560654 VA: 0x8560654
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8561BCC Offset: 0x8561BCC VA: 0x8561BCC
	|-ReadOnlyCollection<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85630EC Offset: 0x85630EC VA: 0x85630EC
	|-ReadOnlyCollection<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856460C Offset: 0x856460C VA: 0x856460C
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8565B2C Offset: 0x8565B2C VA: 0x8565B2C
	|-ReadOnlyCollection<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856704C Offset: 0x856704C VA: 0x856704C
	|-ReadOnlyCollection<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856858C Offset: 0x856858C VA: 0x856858C
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8569B2C Offset: 0x8569B2C VA: 0x8569B2C
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856B11C Offset: 0x856B11C VA: 0x856B11C
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856C694 Offset: 0x856C694 VA: 0x856C694
	|-ReadOnlyCollection<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856DBB4 Offset: 0x856DBB4 VA: 0x856DBB4
	|-ReadOnlyCollection<Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x856F134 Offset: 0x856F134 VA: 0x856F134
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8570704 Offset: 0x8570704 VA: 0x8570704
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8571CF4 Offset: 0x8571CF4 VA: 0x8571CF4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85732BC Offset: 0x85732BC VA: 0x85732BC
	|-ReadOnlyCollection<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85748AC Offset: 0x85748AC VA: 0x85748AC
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8575EA4 Offset: 0x8575EA4 VA: 0x8575EA4
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8577474 Offset: 0x8577474 VA: 0x8577474
	|-ReadOnlyCollection<Rect>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85789EC Offset: 0x85789EC VA: 0x85789EC
	|-ReadOnlyCollection<ResourceID>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8579F0C Offset: 0x8579F0C VA: 0x8579F0C
	|-ReadOnlyCollection<sbyte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x857B42C Offset: 0x857B42C VA: 0x857B42C
	|-ReadOnlyCollection<Scene>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x857C95C Offset: 0x857C95C VA: 0x857C95C
	|-ReadOnlyCollection<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x857DF4C Offset: 0x857DF4C VA: 0x857DF4C
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x857F5A4 Offset: 0x857F5A4 VA: 0x857F5A4
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8580B94 Offset: 0x8580B94 VA: 0x8580B94
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85821C4 Offset: 0x85821C4 VA: 0x85821C4
	|-ReadOnlyCollection<UIVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85837C4 Offset: 0x85837C4 VA: 0x85837C4
	|-ReadOnlyCollection<UInt128>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8584CEC Offset: 0x8584CEC VA: 0x8584CEC
	|-ReadOnlyCollection<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858620C Offset: 0x858620C VA: 0x858620C
	|-ReadOnlyCollection<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858772C Offset: 0x858772C VA: 0x858772C
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8588C4C Offset: 0x8588C4C VA: 0x8588C4C
	|-ReadOnlyCollection<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858A18C Offset: 0x858A18C VA: 0x858A18C
	|-ReadOnlyCollection<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858B6CC Offset: 0x858B6CC VA: 0x858B6CC
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858CC2C Offset: 0x858CC2C VA: 0x858CC2C
	|-ReadOnlyCollection<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858E1EC Offset: 0x858E1EC VA: 0x858E1EC
	|-ReadOnlyCollection<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x858F784 Offset: 0x858F784 VA: 0x858F784
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x859105C Offset: 0x859105C VA: 0x859105C
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85928D8 Offset: 0x85928D8 VA: 0x85928D8
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8593E80 Offset: 0x8593E80 VA: 0x8593E80
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8595430 Offset: 0x8595430 VA: 0x8595430
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85969D0 Offset: 0x85969D0 VA: 0x85969D0
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8597F70 Offset: 0x8597F70 VA: 0x8597F70
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85994B8 Offset: 0x85994B8 VA: 0x85994B8
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x859A9E0 Offset: 0x859A9E0 VA: 0x859A9E0
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x859BF58 Offset: 0x859BF58 VA: 0x859BF58
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x859D588 Offset: 0x859D588 VA: 0x859D588
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x859EBF8 Offset: 0x859EBF8 VA: 0x859EBF8
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A0170 Offset: 0x85A0170 VA: 0x85A0170
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A1690 Offset: 0x85A1690 VA: 0x85A1690
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A2C28 Offset: 0x85A2C28 VA: 0x85A2C28
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A4218 Offset: 0x85A4218 VA: 0x85A4218
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A57B0 Offset: 0x85A57B0 VA: 0x85A57B0
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A6D48 Offset: 0x85A6D48 VA: 0x85A6D48
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A82A0 Offset: 0x85A82A0 VA: 0x85A82A0
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85A9818 Offset: 0x85A9818 VA: 0x85A9818
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85AADE8 Offset: 0x85AADE8 VA: 0x85AADE8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA93C Offset: 0x84EA93C VA: 0x84EA93C
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84EBEDC Offset: 0x84EBEDC VA: 0x84EBEDC
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84ED4AC Offset: 0x84ED4AC VA: 0x84ED4AC
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84EEA04 Offset: 0x84EEA04 VA: 0x84EEA04
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84EFF7C Offset: 0x84EFF7C VA: 0x84EFF7C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F14D4 Offset: 0x84F14D4 VA: 0x84F14D4
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F29F4 Offset: 0x84F29F4 VA: 0x84F29F4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F3F14 Offset: 0x84F3F14 VA: 0x84F3F14
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F5454 Offset: 0x84F5454 VA: 0x84F5454
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F697C Offset: 0x84F697C VA: 0x84F697C
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F7EBC Offset: 0x84F7EBC VA: 0x84F7EBC
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84F9404 Offset: 0x84F9404 VA: 0x84F9404
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84FA94C Offset: 0x84FA94C VA: 0x84FA94C
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84FBE94 Offset: 0x84FBE94 VA: 0x84FBE94
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84FD3DC Offset: 0x84FD3DC VA: 0x84FD3DC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84FE924 Offset: 0x84FE924 VA: 0x84FE924
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84FFE6C Offset: 0x84FFE6C VA: 0x84FFE6C
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8501394 Offset: 0x8501394 VA: 0x8501394
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85028B4 Offset: 0x85028B4 VA: 0x85028B4
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8503DF4 Offset: 0x8503DF4 VA: 0x8503DF4
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850531C Offset: 0x850531C VA: 0x850531C
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850688C Offset: 0x850688C VA: 0x850688C
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8507E7C Offset: 0x8507E7C VA: 0x8507E7C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85093F4 Offset: 0x85093F4 VA: 0x85093F4
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850A944 Offset: 0x850A944 VA: 0x850A944
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850BED4 Offset: 0x850BED4 VA: 0x850BED4
	|-ReadOnlyCollection<BoneWeight>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850D42C Offset: 0x850D42C VA: 0x850D42C
	|-ReadOnlyCollection<bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850E9C4 Offset: 0x850E9C4 VA: 0x850E9C4
	|-ReadOnlyCollection<Bounds>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x850FF3C Offset: 0x850FF3C VA: 0x850FF3C
	|-ReadOnlyCollection<byte>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x851145C Offset: 0x851145C VA: 0x851145C
	|-ReadOnlyCollection<char>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85129CC Offset: 0x85129CC VA: 0x85129CC
	|-ReadOnlyCollection<Color>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8554440 Offset: 0x8554440 VA: 0x8554440
	|-ReadOnlyCollection<Color32>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8555A18 Offset: 0x8555A18 VA: 0x8555A18
	|-ReadOnlyCollection<CombineInstance>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8557018 Offset: 0x8557018 VA: 0x8557018
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85585B8 Offset: 0x85585B8 VA: 0x85585B8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8559B50 Offset: 0x8559B50 VA: 0x8559B50
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x855B088 Offset: 0x855B088 VA: 0x855B088
	|-ReadOnlyCollection<double>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x855C638 Offset: 0x855C638 VA: 0x855C638
	|-ReadOnlyCollection<EntityInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x855DBD0 Offset: 0x855DBD0 VA: 0x855DBD0
	|-ReadOnlyCollection<FCoroutine>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x855F150 Offset: 0x855F150 VA: 0x855F150
	|-ReadOnlyCollection<Frame>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8560720 Offset: 0x8560720 VA: 0x8560720
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8561C98 Offset: 0x8561C98 VA: 0x8561C98
	|-ReadOnlyCollection<short>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85631B8 Offset: 0x85631B8 VA: 0x85631B8
	|-ReadOnlyCollection<int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85646D8 Offset: 0x85646D8 VA: 0x85646D8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8565BF8 Offset: 0x8565BF8 VA: 0x8565BF8
	|-ReadOnlyCollection<long>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8567118 Offset: 0x8567118 VA: 0x8567118
	|-ReadOnlyCollection<IntPtr>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8568658 Offset: 0x8568658 VA: 0x8568658
	|-ReadOnlyCollection<IntervalNode>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8569BF8 Offset: 0x8569BF8 VA: 0x8569BF8
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x856B1E8 Offset: 0x856B1E8 VA: 0x856B1E8
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x856C760 Offset: 0x856C760 VA: 0x856C760
	|-ReadOnlyCollection<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x856DC80 Offset: 0x856DC80 VA: 0x856DC80
	|-ReadOnlyCollection<Playable>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x856F200 Offset: 0x856F200 VA: 0x856F200
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85707D0 Offset: 0x85707D0 VA: 0x85707D0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8571DC0 Offset: 0x8571DC0 VA: 0x8571DC0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8573388 Offset: 0x8573388 VA: 0x8573388
	|-ReadOnlyCollection<Quaternion>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8574978 Offset: 0x8574978 VA: 0x8574978
	|-ReadOnlyCollection<RaycastHit>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8575F70 Offset: 0x8575F70 VA: 0x8575F70
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8577540 Offset: 0x8577540 VA: 0x8577540
	|-ReadOnlyCollection<Rect>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8578AB8 Offset: 0x8578AB8 VA: 0x8578AB8
	|-ReadOnlyCollection<ResourceID>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8579FD8 Offset: 0x8579FD8 VA: 0x8579FD8
	|-ReadOnlyCollection<sbyte>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x857B4F8 Offset: 0x857B4F8 VA: 0x857B4F8
	|-ReadOnlyCollection<Scene>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x857CA28 Offset: 0x857CA28 VA: 0x857CA28
	|-ReadOnlyCollection<float>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x857E018 Offset: 0x857E018 VA: 0x857E018
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x857F670 Offset: 0x857F670 VA: 0x857F670
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8580C60 Offset: 0x8580C60 VA: 0x8580C60
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8582290 Offset: 0x8582290 VA: 0x8582290
	|-ReadOnlyCollection<UIVertex>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8583890 Offset: 0x8583890 VA: 0x8583890
	|-ReadOnlyCollection<UInt128>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8584DB8 Offset: 0x8584DB8 VA: 0x8584DB8
	|-ReadOnlyCollection<ushort>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85862D8 Offset: 0x85862D8 VA: 0x85862D8
	|-ReadOnlyCollection<uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85877F8 Offset: 0x85877F8 VA: 0x85877F8
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8588D18 Offset: 0x8588D18 VA: 0x8588D18
	|-ReadOnlyCollection<ulong>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x858A258 Offset: 0x858A258 VA: 0x858A258
	|-ReadOnlyCollection<Vector2>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x858B798 Offset: 0x858B798 VA: 0x858B798
	|-ReadOnlyCollection<Vector2Int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x858CCF8 Offset: 0x858CCF8 VA: 0x858CCF8
	|-ReadOnlyCollection<Vector3>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x858E2B8 Offset: 0x858E2B8 VA: 0x858E2B8
	|-ReadOnlyCollection<Vector4>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x858F850 Offset: 0x858F850 VA: 0x858F850
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8591128 Offset: 0x8591128 VA: 0x8591128
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85929A4 Offset: 0x85929A4 VA: 0x85929A4
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8593F4C Offset: 0x8593F4C VA: 0x8593F4C
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85954FC Offset: 0x85954FC VA: 0x85954FC
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8596A9C Offset: 0x8596A9C VA: 0x8596A9C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x859803C Offset: 0x859803C VA: 0x859803C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8599584 Offset: 0x8599584 VA: 0x8599584
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x859AAAC Offset: 0x859AAAC VA: 0x859AAAC
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x859C024 Offset: 0x859C024 VA: 0x859C024
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x859D654 Offset: 0x859D654 VA: 0x859D654
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x859ECC4 Offset: 0x859ECC4 VA: 0x859ECC4
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A023C Offset: 0x85A023C VA: 0x85A023C
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A175C Offset: 0x85A175C VA: 0x85A175C
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A2CF4 Offset: 0x85A2CF4 VA: 0x85A2CF4
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A42E4 Offset: 0x85A42E4 VA: 0x85A42E4
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A587C Offset: 0x85A587C VA: 0x85A587C
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A6E14 Offset: 0x85A6E14 VA: 0x85A6E14
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A836C Offset: 0x85A836C VA: 0x85A836C
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85A98E4 Offset: 0x85A98E4 VA: 0x85A98E4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85AAEB4 Offset: 0x85AAEB4 VA: 0x85AAEB4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EA944 Offset: 0x84EA944 VA: 0x84EA944
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84EBEE4 Offset: 0x84EBEE4 VA: 0x84EBEE4
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84ED4B4 Offset: 0x84ED4B4 VA: 0x84ED4B4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84EEA0C Offset: 0x84EEA0C VA: 0x84EEA0C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84EFF84 Offset: 0x84EFF84 VA: 0x84EFF84
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F14DC Offset: 0x84F14DC VA: 0x84F14DC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F29FC Offset: 0x84F29FC VA: 0x84F29FC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F3F1C Offset: 0x84F3F1C VA: 0x84F3F1C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F545C Offset: 0x84F545C VA: 0x84F545C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F6984 Offset: 0x84F6984 VA: 0x84F6984
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F7EC4 Offset: 0x84F7EC4 VA: 0x84F7EC4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84F940C Offset: 0x84F940C VA: 0x84F940C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84FA954 Offset: 0x84FA954 VA: 0x84FA954
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84FBE9C Offset: 0x84FBE9C VA: 0x84FBE9C
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84FD3E4 Offset: 0x84FD3E4 VA: 0x84FD3E4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84FE92C Offset: 0x84FE92C VA: 0x84FE92C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84FFE74 Offset: 0x84FFE74 VA: 0x84FFE74
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850139C Offset: 0x850139C VA: 0x850139C
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85028BC Offset: 0x85028BC VA: 0x85028BC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8503DFC Offset: 0x8503DFC VA: 0x8503DFC
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8505324 Offset: 0x8505324 VA: 0x8505324
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8506894 Offset: 0x8506894 VA: 0x8506894
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8507E84 Offset: 0x8507E84 VA: 0x8507E84
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85093FC Offset: 0x85093FC VA: 0x85093FC
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850A94C Offset: 0x850A94C VA: 0x850A94C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850BEDC Offset: 0x850BEDC VA: 0x850BEDC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850D434 Offset: 0x850D434 VA: 0x850D434
	|-ReadOnlyCollection<bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850E9CC Offset: 0x850E9CC VA: 0x850E9CC
	|-ReadOnlyCollection<Bounds>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x850FF44 Offset: 0x850FF44 VA: 0x850FF44
	|-ReadOnlyCollection<byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8511464 Offset: 0x8511464 VA: 0x8511464
	|-ReadOnlyCollection<char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85129D4 Offset: 0x85129D4 VA: 0x85129D4
	|-ReadOnlyCollection<Color>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8554448 Offset: 0x8554448 VA: 0x8554448
	|-ReadOnlyCollection<Color32>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8555A20 Offset: 0x8555A20 VA: 0x8555A20
	|-ReadOnlyCollection<CombineInstance>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8557020 Offset: 0x8557020 VA: 0x8557020
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85585C0 Offset: 0x85585C0 VA: 0x85585C0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8559B58 Offset: 0x8559B58 VA: 0x8559B58
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x855B090 Offset: 0x855B090 VA: 0x855B090
	|-ReadOnlyCollection<double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x855C640 Offset: 0x855C640 VA: 0x855C640
	|-ReadOnlyCollection<EntityInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x855DBD8 Offset: 0x855DBD8 VA: 0x855DBD8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x855F158 Offset: 0x855F158 VA: 0x855F158
	|-ReadOnlyCollection<Frame>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8560728 Offset: 0x8560728 VA: 0x8560728
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8561CA0 Offset: 0x8561CA0 VA: 0x8561CA0
	|-ReadOnlyCollection<short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85631C0 Offset: 0x85631C0 VA: 0x85631C0
	|-ReadOnlyCollection<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85646E0 Offset: 0x85646E0 VA: 0x85646E0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8565C00 Offset: 0x8565C00 VA: 0x8565C00
	|-ReadOnlyCollection<long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8567120 Offset: 0x8567120 VA: 0x8567120
	|-ReadOnlyCollection<IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8568660 Offset: 0x8568660 VA: 0x8568660
	|-ReadOnlyCollection<IntervalNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8569C00 Offset: 0x8569C00 VA: 0x8569C00
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x856B1F0 Offset: 0x856B1F0 VA: 0x856B1F0
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x856C768 Offset: 0x856C768 VA: 0x856C768
	|-ReadOnlyCollection<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x856DC88 Offset: 0x856DC88 VA: 0x856DC88
	|-ReadOnlyCollection<Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x856F208 Offset: 0x856F208 VA: 0x856F208
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85707D8 Offset: 0x85707D8 VA: 0x85707D8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8571DC8 Offset: 0x8571DC8 VA: 0x8571DC8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8573390 Offset: 0x8573390 VA: 0x8573390
	|-ReadOnlyCollection<Quaternion>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8574980 Offset: 0x8574980 VA: 0x8574980
	|-ReadOnlyCollection<RaycastHit>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8575F78 Offset: 0x8575F78 VA: 0x8575F78
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8577548 Offset: 0x8577548 VA: 0x8577548
	|-ReadOnlyCollection<Rect>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8578AC0 Offset: 0x8578AC0 VA: 0x8578AC0
	|-ReadOnlyCollection<ResourceID>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8579FE0 Offset: 0x8579FE0 VA: 0x8579FE0
	|-ReadOnlyCollection<sbyte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x857B500 Offset: 0x857B500 VA: 0x857B500
	|-ReadOnlyCollection<Scene>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x857CA30 Offset: 0x857CA30 VA: 0x857CA30
	|-ReadOnlyCollection<float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x857E020 Offset: 0x857E020 VA: 0x857E020
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x857F678 Offset: 0x857F678 VA: 0x857F678
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8580C68 Offset: 0x8580C68 VA: 0x8580C68
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8582298 Offset: 0x8582298 VA: 0x8582298
	|-ReadOnlyCollection<UIVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8583898 Offset: 0x8583898 VA: 0x8583898
	|-ReadOnlyCollection<UInt128>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8584DC0 Offset: 0x8584DC0 VA: 0x8584DC0
	|-ReadOnlyCollection<ushort>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85862E0 Offset: 0x85862E0 VA: 0x85862E0
	|-ReadOnlyCollection<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8587800 Offset: 0x8587800 VA: 0x8587800
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8588D20 Offset: 0x8588D20 VA: 0x8588D20
	|-ReadOnlyCollection<ulong>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x858A260 Offset: 0x858A260 VA: 0x858A260
	|-ReadOnlyCollection<Vector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x858B7A0 Offset: 0x858B7A0 VA: 0x858B7A0
	|-ReadOnlyCollection<Vector2Int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x858CD00 Offset: 0x858CD00 VA: 0x858CD00
	|-ReadOnlyCollection<Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x858E2C0 Offset: 0x858E2C0 VA: 0x858E2C0
	|-ReadOnlyCollection<Vector4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x858F858 Offset: 0x858F858 VA: 0x858F858
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8591130 Offset: 0x8591130 VA: 0x8591130
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85929AC Offset: 0x85929AC VA: 0x85929AC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8593F54 Offset: 0x8593F54 VA: 0x8593F54
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8595504 Offset: 0x8595504 VA: 0x8595504
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8596AA4 Offset: 0x8596AA4 VA: 0x8596AA4
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8598044 Offset: 0x8598044 VA: 0x8598044
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x859958C Offset: 0x859958C VA: 0x859958C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x859AAB4 Offset: 0x859AAB4 VA: 0x859AAB4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x859C02C Offset: 0x859C02C VA: 0x859C02C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x859D65C Offset: 0x859D65C VA: 0x859D65C
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x859ECCC Offset: 0x859ECCC VA: 0x859ECCC
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A0244 Offset: 0x85A0244 VA: 0x85A0244
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A1764 Offset: 0x85A1764 VA: 0x85A1764
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A2CFC Offset: 0x85A2CFC VA: 0x85A2CFC
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A42EC Offset: 0x85A42EC VA: 0x85A42EC
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A5884 Offset: 0x85A5884 VA: 0x85A5884
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A6E1C Offset: 0x85A6E1C VA: 0x85A6E1C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A8374 Offset: 0x85A8374 VA: 0x85A8374
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85A98EC Offset: 0x85A98EC VA: 0x85A98EC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85AAEBC Offset: 0x85AAEBC VA: 0x85AAEBC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EAA98 Offset: 0x84EAA98 VA: 0x84EAA98
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84EC038 Offset: 0x84EC038 VA: 0x84EC038
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84ED608 Offset: 0x84ED608 VA: 0x84ED608
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84EEB60 Offset: 0x84EEB60 VA: 0x84EEB60
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F00D8 Offset: 0x84F00D8 VA: 0x84F00D8
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F1630 Offset: 0x84F1630 VA: 0x84F1630
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F2B50 Offset: 0x84F2B50 VA: 0x84F2B50
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F4070 Offset: 0x84F4070 VA: 0x84F4070
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F55B0 Offset: 0x84F55B0 VA: 0x84F55B0
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F6AD8 Offset: 0x84F6AD8 VA: 0x84F6AD8
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F8018 Offset: 0x84F8018 VA: 0x84F8018
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84F9560 Offset: 0x84F9560 VA: 0x84F9560
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84FAAA8 Offset: 0x84FAAA8 VA: 0x84FAAA8
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84FBFF0 Offset: 0x84FBFF0 VA: 0x84FBFF0
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84FD538 Offset: 0x84FD538 VA: 0x84FD538
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84FEA80 Offset: 0x84FEA80 VA: 0x84FEA80
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84FFFC8 Offset: 0x84FFFC8 VA: 0x84FFFC8
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85014F0 Offset: 0x85014F0 VA: 0x85014F0
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8502A10 Offset: 0x8502A10 VA: 0x8502A10
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8503F50 Offset: 0x8503F50 VA: 0x8503F50
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8505478 Offset: 0x8505478 VA: 0x8505478
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85069E8 Offset: 0x85069E8 VA: 0x85069E8
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8507FD8 Offset: 0x8507FD8 VA: 0x8507FD8
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8509550 Offset: 0x8509550 VA: 0x8509550
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x850AAA0 Offset: 0x850AAA0 VA: 0x850AAA0
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x850C030 Offset: 0x850C030 VA: 0x850C030
	|-ReadOnlyCollection<BoneWeight>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x850D588 Offset: 0x850D588 VA: 0x850D588
	|-ReadOnlyCollection<bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x850EB20 Offset: 0x850EB20 VA: 0x850EB20
	|-ReadOnlyCollection<Bounds>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8510098 Offset: 0x8510098 VA: 0x8510098
	|-ReadOnlyCollection<byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85115B8 Offset: 0x85115B8 VA: 0x85115B8
	|-ReadOnlyCollection<char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8512B28 Offset: 0x8512B28 VA: 0x8512B28
	|-ReadOnlyCollection<Color>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x855459C Offset: 0x855459C VA: 0x855459C
	|-ReadOnlyCollection<Color32>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8555B74 Offset: 0x8555B74 VA: 0x8555B74
	|-ReadOnlyCollection<CombineInstance>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8557174 Offset: 0x8557174 VA: 0x8557174
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8558714 Offset: 0x8558714 VA: 0x8558714
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8559CAC Offset: 0x8559CAC VA: 0x8559CAC
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x855B1E4 Offset: 0x855B1E4 VA: 0x855B1E4
	|-ReadOnlyCollection<double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x855C794 Offset: 0x855C794 VA: 0x855C794
	|-ReadOnlyCollection<EntityInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x855DD2C Offset: 0x855DD2C VA: 0x855DD2C
	|-ReadOnlyCollection<FCoroutine>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x855F2AC Offset: 0x855F2AC VA: 0x855F2AC
	|-ReadOnlyCollection<Frame>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x856087C Offset: 0x856087C VA: 0x856087C
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8561DF4 Offset: 0x8561DF4 VA: 0x8561DF4
	|-ReadOnlyCollection<short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8563314 Offset: 0x8563314 VA: 0x8563314
	|-ReadOnlyCollection<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8564834 Offset: 0x8564834 VA: 0x8564834
	|-ReadOnlyCollection<Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8565D54 Offset: 0x8565D54 VA: 0x8565D54
	|-ReadOnlyCollection<long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8567274 Offset: 0x8567274 VA: 0x8567274
	|-ReadOnlyCollection<IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85687B4 Offset: 0x85687B4 VA: 0x85687B4
	|-ReadOnlyCollection<IntervalNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8569D54 Offset: 0x8569D54 VA: 0x8569D54
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x856B344 Offset: 0x856B344 VA: 0x856B344
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x856C8BC Offset: 0x856C8BC VA: 0x856C8BC
	|-ReadOnlyCollection<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x856DDDC Offset: 0x856DDDC VA: 0x856DDDC
	|-ReadOnlyCollection<Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x856F35C Offset: 0x856F35C VA: 0x856F35C
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857092C Offset: 0x857092C VA: 0x857092C
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8571F1C Offset: 0x8571F1C VA: 0x8571F1C
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85734E4 Offset: 0x85734E4 VA: 0x85734E4
	|-ReadOnlyCollection<Quaternion>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8574AD4 Offset: 0x8574AD4 VA: 0x8574AD4
	|-ReadOnlyCollection<RaycastHit>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85760CC Offset: 0x85760CC VA: 0x85760CC
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857769C Offset: 0x857769C VA: 0x857769C
	|-ReadOnlyCollection<Rect>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8578C14 Offset: 0x8578C14 VA: 0x8578C14
	|-ReadOnlyCollection<ResourceID>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857A134 Offset: 0x857A134 VA: 0x857A134
	|-ReadOnlyCollection<sbyte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857B654 Offset: 0x857B654 VA: 0x857B654
	|-ReadOnlyCollection<Scene>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857CB84 Offset: 0x857CB84 VA: 0x857CB84
	|-ReadOnlyCollection<float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857E174 Offset: 0x857E174 VA: 0x857E174
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x857F7CC Offset: 0x857F7CC VA: 0x857F7CC
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8580DBC Offset: 0x8580DBC VA: 0x8580DBC
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85823EC Offset: 0x85823EC VA: 0x85823EC
	|-ReadOnlyCollection<UIVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85839EC Offset: 0x85839EC VA: 0x85839EC
	|-ReadOnlyCollection<UInt128>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8584F14 Offset: 0x8584F14 VA: 0x8584F14
	|-ReadOnlyCollection<ushort>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8586434 Offset: 0x8586434 VA: 0x8586434
	|-ReadOnlyCollection<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8587954 Offset: 0x8587954 VA: 0x8587954
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8588E74 Offset: 0x8588E74 VA: 0x8588E74
	|-ReadOnlyCollection<ulong>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x858A3B4 Offset: 0x858A3B4 VA: 0x858A3B4
	|-ReadOnlyCollection<Vector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x858B8F4 Offset: 0x858B8F4 VA: 0x858B8F4
	|-ReadOnlyCollection<Vector2Int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x858CE54 Offset: 0x858CE54 VA: 0x858CE54
	|-ReadOnlyCollection<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x858E414 Offset: 0x858E414 VA: 0x858E414
	|-ReadOnlyCollection<Vector4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x858F9AC Offset: 0x858F9AC VA: 0x858F9AC
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8591284 Offset: 0x8591284 VA: 0x8591284
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8592B00 Offset: 0x8592B00 VA: 0x8592B00
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85940A8 Offset: 0x85940A8 VA: 0x85940A8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8595658 Offset: 0x8595658 VA: 0x8595658
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8596BF8 Offset: 0x8596BF8 VA: 0x8596BF8
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8598198 Offset: 0x8598198 VA: 0x8598198
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85996E0 Offset: 0x85996E0 VA: 0x85996E0
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x859AC08 Offset: 0x859AC08 VA: 0x859AC08
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x859C180 Offset: 0x859C180 VA: 0x859C180
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x859D7B0 Offset: 0x859D7B0 VA: 0x859D7B0
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x859EE20 Offset: 0x859EE20 VA: 0x859EE20
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A0398 Offset: 0x85A0398 VA: 0x85A0398
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A18B8 Offset: 0x85A18B8 VA: 0x85A18B8
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A2E50 Offset: 0x85A2E50 VA: 0x85A2E50
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A4440 Offset: 0x85A4440 VA: 0x85A4440
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A59D8 Offset: 0x85A59D8 VA: 0x85A59D8
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A6F70 Offset: 0x85A6F70 VA: 0x85A6F70
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A84C8 Offset: 0x85A84C8 VA: 0x85A84C8
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85A9A40 Offset: 0x85A9A40 VA: 0x85A9A40
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85AB010 Offset: 0x85AB010 VA: 0x85AB010
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB108 Offset: 0x84EB108 VA: 0x84EB108
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84EC6B8 Offset: 0x84EC6B8 VA: 0x84EC6B8
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84EDC80 Offset: 0x84EDC80 VA: 0x84EDC80
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84EF1D0 Offset: 0x84EF1D0 VA: 0x84EF1D0
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F0750 Offset: 0x84F0750 VA: 0x84F0750
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F1CA0 Offset: 0x84F1CA0 VA: 0x84F1CA0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F31C0 Offset: 0x84F31C0 VA: 0x84F31C0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F46E0 Offset: 0x84F46E0 VA: 0x84F46E0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F5C20 Offset: 0x84F5C20 VA: 0x84F5C20
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F7148 Offset: 0x84F7148 VA: 0x84F7148
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F8688 Offset: 0x84F8688 VA: 0x84F8688
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84F9BD0 Offset: 0x84F9BD0 VA: 0x84F9BD0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84FB118 Offset: 0x84FB118 VA: 0x84FB118
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84FC660 Offset: 0x84FC660 VA: 0x84FC660
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84FDBA8 Offset: 0x84FDBA8 VA: 0x84FDBA8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84FF0F0 Offset: 0x84FF0F0 VA: 0x84FF0F0
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8500638 Offset: 0x8500638 VA: 0x8500638
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8501B60 Offset: 0x8501B60 VA: 0x8501B60
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8503080 Offset: 0x8503080 VA: 0x8503080
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85045C0 Offset: 0x85045C0 VA: 0x85045C0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8505AE8 Offset: 0x8505AE8 VA: 0x8505AE8
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x850705C Offset: 0x850705C VA: 0x850705C
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8508658 Offset: 0x8508658 VA: 0x8508658
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8509BC0 Offset: 0x8509BC0 VA: 0x8509BC0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x850B114 Offset: 0x850B114 VA: 0x850B114
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x850C6A8 Offset: 0x850C6A8 VA: 0x850C6A8
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x850DBF8 Offset: 0x850DBF8 VA: 0x850DBF8
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x850F1A0 Offset: 0x850F1A0 VA: 0x850F1A0
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8510708 Offset: 0x8510708 VA: 0x8510708
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8511C28 Offset: 0x8511C28 VA: 0x8511C28
	|-ReadOnlyCollection<char>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x851319C Offset: 0x851319C VA: 0x851319C
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8554C0C Offset: 0x8554C0C VA: 0x8554C0C
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8556218 Offset: 0x8556218 VA: 0x8556218
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85577E4 Offset: 0x85577E4 VA: 0x85577E4
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8558D94 Offset: 0x8558D94 VA: 0x8558D94
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x855A31C Offset: 0x855A31C VA: 0x855A31C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x855B854 Offset: 0x855B854 VA: 0x855B854
	|-ReadOnlyCollection<double>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x855CE14 Offset: 0x855CE14 VA: 0x855CE14
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x855E39C Offset: 0x855E39C VA: 0x855E39C
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x855F924 Offset: 0x855F924 VA: 0x855F924
	|-ReadOnlyCollection<Frame>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8560EFC Offset: 0x8560EFC VA: 0x8560EFC
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8562464 Offset: 0x8562464 VA: 0x8562464
	|-ReadOnlyCollection<short>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8563984 Offset: 0x8563984 VA: 0x8563984
	|-ReadOnlyCollection<int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8564EA4 Offset: 0x8564EA4 VA: 0x8564EA4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85663C4 Offset: 0x85663C4 VA: 0x85663C4
	|-ReadOnlyCollection<long>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85678E4 Offset: 0x85678E4 VA: 0x85678E4
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8568E24 Offset: 0x8568E24 VA: 0x8568E24
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x856A3D4 Offset: 0x856A3D4 VA: 0x856A3D4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x856B9C4 Offset: 0x856B9C4 VA: 0x856B9C4
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x856CF04 Offset: 0x856CF04 VA: 0x856CF04
	|-ReadOnlyCollection<object>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x856E44C Offset: 0x856E44C VA: 0x856E44C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x856F9D4 Offset: 0x856F9D4 VA: 0x856F9D4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8570FAC Offset: 0x8570FAC VA: 0x8570FAC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857259C Offset: 0x857259C VA: 0x857259C
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8573B58 Offset: 0x8573B58 VA: 0x8573B58
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8575158 Offset: 0x8575158 VA: 0x8575158
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8576750 Offset: 0x8576750 VA: 0x8576750
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8577D10 Offset: 0x8577D10 VA: 0x8577D10
	|-ReadOnlyCollection<Rect>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8579284 Offset: 0x8579284 VA: 0x8579284
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857A7A4 Offset: 0x857A7A4 VA: 0x857A7A4
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857BCC4 Offset: 0x857BCC4 VA: 0x857BCC4
	|-ReadOnlyCollection<Scene>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857D1F4 Offset: 0x857D1F4 VA: 0x857D1F4
	|-ReadOnlyCollection<float>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857E818 Offset: 0x857E818 VA: 0x857E818
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x857FE4C Offset: 0x857FE4C VA: 0x857FE4C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858143C Offset: 0x858143C VA: 0x858143C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8582A90 Offset: 0x8582A90 VA: 0x8582A90
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858405C Offset: 0x858405C VA: 0x858405C
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8585584 Offset: 0x8585584 VA: 0x8585584
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8586AA4 Offset: 0x8586AA4 VA: 0x8586AA4
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8587FC4 Offset: 0x8587FC4 VA: 0x8587FC4
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85894E4 Offset: 0x85894E4 VA: 0x85894E4
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858AA24 Offset: 0x858AA24 VA: 0x858AA24
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858BF64 Offset: 0x858BF64 VA: 0x858BF64
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858D4C8 Offset: 0x858D4C8 VA: 0x858D4C8
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x858EA88 Offset: 0x858EA88 VA: 0x858EA88
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859001C Offset: 0x859001C VA: 0x859001C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85919B8 Offset: 0x85919B8 VA: 0x85919B8
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8593170 Offset: 0x8593170 VA: 0x8593170
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8594728 Offset: 0x8594728 VA: 0x8594728
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8595CC8 Offset: 0x8595CC8 VA: 0x8595CC8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859727C Offset: 0x859727C VA: 0x859727C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8598808 Offset: 0x8598808 VA: 0x8598808
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8599D50 Offset: 0x8599D50 VA: 0x8599D50
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859B278 Offset: 0x859B278 VA: 0x859B278
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859C7F8 Offset: 0x859C7F8 VA: 0x859C7F8
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859DE58 Offset: 0x859DE58 VA: 0x859DE58
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x859F4A0 Offset: 0x859F4A0 VA: 0x859F4A0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A0A08 Offset: 0x85A0A08 VA: 0x85A0A08
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A1F28 Offset: 0x85A1F28 VA: 0x85A1F28
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A34D0 Offset: 0x85A34D0 VA: 0x85A34D0
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A4AC0 Offset: 0x85A4AC0 VA: 0x85A4AC0
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A6048 Offset: 0x85A6048 VA: 0x85A6048
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A75E8 Offset: 0x85A75E8 VA: 0x85A75E8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85A8B38 Offset: 0x85A8B38 VA: 0x85A8B38
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85AA0B8 Offset: 0x85AA0B8 VA: 0x85AA0B8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x85AB690 Offset: 0x85AB690 VA: 0x85AB690
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB110 Offset: 0x84EB110 VA: 0x84EB110
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84EC6C0 Offset: 0x84EC6C0 VA: 0x84EC6C0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84EDC88 Offset: 0x84EDC88 VA: 0x84EDC88
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84EF1D8 Offset: 0x84EF1D8 VA: 0x84EF1D8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F0758 Offset: 0x84F0758 VA: 0x84F0758
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F1CA8 Offset: 0x84F1CA8 VA: 0x84F1CA8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F31C8 Offset: 0x84F31C8 VA: 0x84F31C8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F46E8 Offset: 0x84F46E8 VA: 0x84F46E8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F5C28 Offset: 0x84F5C28 VA: 0x84F5C28
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F7150 Offset: 0x84F7150 VA: 0x84F7150
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F8690 Offset: 0x84F8690 VA: 0x84F8690
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84F9BD8 Offset: 0x84F9BD8 VA: 0x84F9BD8
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84FB120 Offset: 0x84FB120 VA: 0x84FB120
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84FC668 Offset: 0x84FC668 VA: 0x84FC668
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84FDBB0 Offset: 0x84FDBB0 VA: 0x84FDBB0
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84FF0F8 Offset: 0x84FF0F8 VA: 0x84FF0F8
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8500640 Offset: 0x8500640 VA: 0x8500640
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8501B68 Offset: 0x8501B68 VA: 0x8501B68
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8503088 Offset: 0x8503088 VA: 0x8503088
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85045C8 Offset: 0x85045C8 VA: 0x85045C8
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8505AF0 Offset: 0x8505AF0 VA: 0x8505AF0
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8507064 Offset: 0x8507064 VA: 0x8507064
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8508660 Offset: 0x8508660 VA: 0x8508660
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8509BC8 Offset: 0x8509BC8 VA: 0x8509BC8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x850B11C Offset: 0x850B11C VA: 0x850B11C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x850C6B0 Offset: 0x850C6B0 VA: 0x850C6B0
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x850DC00 Offset: 0x850DC00 VA: 0x850DC00
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x850F1A8 Offset: 0x850F1A8 VA: 0x850F1A8
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8510710 Offset: 0x8510710 VA: 0x8510710
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8511C30 Offset: 0x8511C30 VA: 0x8511C30
	|-ReadOnlyCollection<char>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85131A4 Offset: 0x85131A4 VA: 0x85131A4
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8554C14 Offset: 0x8554C14 VA: 0x8554C14
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8556220 Offset: 0x8556220 VA: 0x8556220
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85577EC Offset: 0x85577EC VA: 0x85577EC
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8558D9C Offset: 0x8558D9C VA: 0x8558D9C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x855A324 Offset: 0x855A324 VA: 0x855A324
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x855B85C Offset: 0x855B85C VA: 0x855B85C
	|-ReadOnlyCollection<double>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x855CE1C Offset: 0x855CE1C VA: 0x855CE1C
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x855E3A4 Offset: 0x855E3A4 VA: 0x855E3A4
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x855F92C Offset: 0x855F92C VA: 0x855F92C
	|-ReadOnlyCollection<Frame>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8560F04 Offset: 0x8560F04 VA: 0x8560F04
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856246C Offset: 0x856246C VA: 0x856246C
	|-ReadOnlyCollection<short>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856398C Offset: 0x856398C VA: 0x856398C
	|-ReadOnlyCollection<int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8564EAC Offset: 0x8564EAC VA: 0x8564EAC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85663CC Offset: 0x85663CC VA: 0x85663CC
	|-ReadOnlyCollection<long>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85678EC Offset: 0x85678EC VA: 0x85678EC
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8568E2C Offset: 0x8568E2C VA: 0x8568E2C
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856A3DC Offset: 0x856A3DC VA: 0x856A3DC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856B9CC Offset: 0x856B9CC VA: 0x856B9CC
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856CF0C Offset: 0x856CF0C VA: 0x856CF0C
	|-ReadOnlyCollection<object>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856E454 Offset: 0x856E454 VA: 0x856E454
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x856F9DC Offset: 0x856F9DC VA: 0x856F9DC
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8570FB4 Offset: 0x8570FB4 VA: 0x8570FB4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85725A4 Offset: 0x85725A4 VA: 0x85725A4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8573B60 Offset: 0x8573B60 VA: 0x8573B60
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8575160 Offset: 0x8575160 VA: 0x8575160
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8576758 Offset: 0x8576758 VA: 0x8576758
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8577D18 Offset: 0x8577D18 VA: 0x8577D18
	|-ReadOnlyCollection<Rect>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857928C Offset: 0x857928C VA: 0x857928C
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857A7AC Offset: 0x857A7AC VA: 0x857A7AC
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857BCCC Offset: 0x857BCCC VA: 0x857BCCC
	|-ReadOnlyCollection<Scene>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857D1FC Offset: 0x857D1FC VA: 0x857D1FC
	|-ReadOnlyCollection<float>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857E820 Offset: 0x857E820 VA: 0x857E820
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x857FE54 Offset: 0x857FE54 VA: 0x857FE54
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8581444 Offset: 0x8581444 VA: 0x8581444
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8582A98 Offset: 0x8582A98 VA: 0x8582A98
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8584064 Offset: 0x8584064 VA: 0x8584064
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x858558C Offset: 0x858558C VA: 0x858558C
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8586AAC Offset: 0x8586AAC VA: 0x8586AAC
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8587FCC Offset: 0x8587FCC VA: 0x8587FCC
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85894EC Offset: 0x85894EC VA: 0x85894EC
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x858AA2C Offset: 0x858AA2C VA: 0x858AA2C
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x858BF6C Offset: 0x858BF6C VA: 0x858BF6C
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x858D4D0 Offset: 0x858D4D0 VA: 0x858D4D0
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x858EA90 Offset: 0x858EA90 VA: 0x858EA90
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8590024 Offset: 0x8590024 VA: 0x8590024
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85919C0 Offset: 0x85919C0 VA: 0x85919C0
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8593178 Offset: 0x8593178 VA: 0x8593178
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8594730 Offset: 0x8594730 VA: 0x8594730
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8595CD0 Offset: 0x8595CD0 VA: 0x8595CD0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8597284 Offset: 0x8597284 VA: 0x8597284
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8598810 Offset: 0x8598810 VA: 0x8598810
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8599D58 Offset: 0x8599D58 VA: 0x8599D58
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x859B280 Offset: 0x859B280 VA: 0x859B280
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x859C800 Offset: 0x859C800 VA: 0x859C800
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x859DE60 Offset: 0x859DE60 VA: 0x859DE60
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x859F4A8 Offset: 0x859F4A8 VA: 0x859F4A8
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A0A10 Offset: 0x85A0A10 VA: 0x85A0A10
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A1F30 Offset: 0x85A1F30 VA: 0x85A1F30
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A34D8 Offset: 0x85A34D8 VA: 0x85A34D8
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A4AC8 Offset: 0x85A4AC8 VA: 0x85A4AC8
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A6050 Offset: 0x85A6050 VA: 0x85A6050
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A75F0 Offset: 0x85A75F0 VA: 0x85A75F0
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85A8B40 Offset: 0x85A8B40 VA: 0x85A8B40
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85AA0C0 Offset: 0x85AA0C0 VA: 0x85AA0C0
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x85AB698 Offset: 0x85AB698 VA: 0x85AB698
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB118 Offset: 0x84EB118 VA: 0x84EB118
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84EC6C8 Offset: 0x84EC6C8 VA: 0x84EC6C8
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84EDC90 Offset: 0x84EDC90 VA: 0x84EDC90
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84EF1E0 Offset: 0x84EF1E0 VA: 0x84EF1E0
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F0760 Offset: 0x84F0760 VA: 0x84F0760
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F1CB0 Offset: 0x84F1CB0 VA: 0x84F1CB0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F31D0 Offset: 0x84F31D0 VA: 0x84F31D0
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F46F0 Offset: 0x84F46F0 VA: 0x84F46F0
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F5C30 Offset: 0x84F5C30 VA: 0x84F5C30
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F7158 Offset: 0x84F7158 VA: 0x84F7158
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F8698 Offset: 0x84F8698 VA: 0x84F8698
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84F9BE0 Offset: 0x84F9BE0 VA: 0x84F9BE0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84FB128 Offset: 0x84FB128 VA: 0x84FB128
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84FC670 Offset: 0x84FC670 VA: 0x84FC670
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84FDBB8 Offset: 0x84FDBB8 VA: 0x84FDBB8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84FF100 Offset: 0x84FF100 VA: 0x84FF100
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8500648 Offset: 0x8500648 VA: 0x8500648
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8501B70 Offset: 0x8501B70 VA: 0x8501B70
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8503090 Offset: 0x8503090 VA: 0x8503090
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85045D0 Offset: 0x85045D0 VA: 0x85045D0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8505AF8 Offset: 0x8505AF8 VA: 0x8505AF8
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x850706C Offset: 0x850706C VA: 0x850706C
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8508668 Offset: 0x8508668 VA: 0x8508668
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8509BD0 Offset: 0x8509BD0 VA: 0x8509BD0
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x850B124 Offset: 0x850B124 VA: 0x850B124
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.get_Item
	|
	|-RVA: 0x850C6B8 Offset: 0x850C6B8 VA: 0x850C6B8
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.get_Item
	|
	|-RVA: 0x850DC08 Offset: 0x850DC08 VA: 0x850DC08
	|-ReadOnlyCollection<bool>.System.Collections.IList.get_Item
	|
	|-RVA: 0x850F1B0 Offset: 0x850F1B0 VA: 0x850F1B0
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8510718 Offset: 0x8510718 VA: 0x8510718
	|-ReadOnlyCollection<byte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8511C38 Offset: 0x8511C38 VA: 0x8511C38
	|-ReadOnlyCollection<char>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85131AC Offset: 0x85131AC VA: 0x85131AC
	|-ReadOnlyCollection<Color>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8554C1C Offset: 0x8554C1C VA: 0x8554C1C
	|-ReadOnlyCollection<Color32>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8556228 Offset: 0x8556228 VA: 0x8556228
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85577F4 Offset: 0x85577F4 VA: 0x85577F4
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8558DA4 Offset: 0x8558DA4 VA: 0x8558DA4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.get_Item
	|
	|-RVA: 0x855A32C Offset: 0x855A32C VA: 0x855A32C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.get_Item
	|
	|-RVA: 0x855B864 Offset: 0x855B864 VA: 0x855B864
	|-ReadOnlyCollection<double>.System.Collections.IList.get_Item
	|
	|-RVA: 0x855CE24 Offset: 0x855CE24 VA: 0x855CE24
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x855E3AC Offset: 0x855E3AC VA: 0x855E3AC
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.get_Item
	|
	|-RVA: 0x855F934 Offset: 0x855F934 VA: 0x855F934
	|-ReadOnlyCollection<Frame>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8560F0C Offset: 0x8560F0C VA: 0x8560F0C
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8562474 Offset: 0x8562474 VA: 0x8562474
	|-ReadOnlyCollection<short>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8563994 Offset: 0x8563994 VA: 0x8563994
	|-ReadOnlyCollection<int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8564EB4 Offset: 0x8564EB4 VA: 0x8564EB4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85663D4 Offset: 0x85663D4 VA: 0x85663D4
	|-ReadOnlyCollection<long>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85678F4 Offset: 0x85678F4 VA: 0x85678F4
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8568E34 Offset: 0x8568E34 VA: 0x8568E34
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x856A3E4 Offset: 0x856A3E4 VA: 0x856A3E4
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x856B9D4 Offset: 0x856B9D4 VA: 0x856B9D4
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x856CF14 Offset: 0x856CF14 VA: 0x856CF14
	|-ReadOnlyCollection<object>.System.Collections.IList.get_Item
	|
	|-RVA: 0x856E45C Offset: 0x856E45C VA: 0x856E45C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x856F9E4 Offset: 0x856F9E4 VA: 0x856F9E4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8570FBC Offset: 0x8570FBC VA: 0x8570FBC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85725AC Offset: 0x85725AC VA: 0x85725AC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8573B68 Offset: 0x8573B68 VA: 0x8573B68
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8575168 Offset: 0x8575168 VA: 0x8575168
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8576760 Offset: 0x8576760 VA: 0x8576760
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8577D20 Offset: 0x8577D20 VA: 0x8577D20
	|-ReadOnlyCollection<Rect>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8579294 Offset: 0x8579294 VA: 0x8579294
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.get_Item
	|
	|-RVA: 0x857A7B4 Offset: 0x857A7B4 VA: 0x857A7B4
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x857BCD4 Offset: 0x857BCD4 VA: 0x857BCD4
	|-ReadOnlyCollection<Scene>.System.Collections.IList.get_Item
	|
	|-RVA: 0x857D204 Offset: 0x857D204 VA: 0x857D204
	|-ReadOnlyCollection<float>.System.Collections.IList.get_Item
	|
	|-RVA: 0x857E828 Offset: 0x857E828 VA: 0x857E828
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x857FE5C Offset: 0x857FE5C VA: 0x857FE5C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858144C Offset: 0x858144C VA: 0x858144C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8582AA0 Offset: 0x8582AA0 VA: 0x8582AA0
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858406C Offset: 0x858406C VA: 0x858406C
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8585594 Offset: 0x8585594 VA: 0x8585594
	|-ReadOnlyCollection<ushort>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8586AB4 Offset: 0x8586AB4 VA: 0x8586AB4
	|-ReadOnlyCollection<uint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8587FD4 Offset: 0x8587FD4 VA: 0x8587FD4
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85894F4 Offset: 0x85894F4 VA: 0x85894F4
	|-ReadOnlyCollection<ulong>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858AA34 Offset: 0x858AA34 VA: 0x858AA34
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858BF74 Offset: 0x858BF74 VA: 0x858BF74
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858D4D8 Offset: 0x858D4D8 VA: 0x858D4D8
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x858EA98 Offset: 0x858EA98 VA: 0x858EA98
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859002C Offset: 0x859002C VA: 0x859002C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85919C8 Offset: 0x85919C8 VA: 0x85919C8
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8593180 Offset: 0x8593180 VA: 0x8593180
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8594738 Offset: 0x8594738 VA: 0x8594738
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8595CD8 Offset: 0x8595CD8 VA: 0x8595CD8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859728C Offset: 0x859728C VA: 0x859728C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8598818 Offset: 0x8598818 VA: 0x8598818
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8599D60 Offset: 0x8599D60 VA: 0x8599D60
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859B288 Offset: 0x859B288 VA: 0x859B288
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859C808 Offset: 0x859C808 VA: 0x859C808
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859DE68 Offset: 0x859DE68 VA: 0x859DE68
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.get_Item
	|
	|-RVA: 0x859F4B0 Offset: 0x859F4B0 VA: 0x859F4B0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A0A18 Offset: 0x85A0A18 VA: 0x85A0A18
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A1F38 Offset: 0x85A1F38 VA: 0x85A1F38
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A34E0 Offset: 0x85A34E0 VA: 0x85A34E0
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A4AD0 Offset: 0x85A4AD0 VA: 0x85A4AD0
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A6058 Offset: 0x85A6058 VA: 0x85A6058
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A75F8 Offset: 0x85A75F8 VA: 0x85A75F8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85A8B48 Offset: 0x85A8B48 VA: 0x85A8B48
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85AA0C8 Offset: 0x85AA0C8 VA: 0x85AA0C8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_Item
	|
	|-RVA: 0x85AB6A0 Offset: 0x85AB6A0 VA: 0x85AB6A0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB248 Offset: 0x84EB248 VA: 0x84EB248
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84EC808 Offset: 0x84EC808 VA: 0x84EC808
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84EDDC8 Offset: 0x84EDDC8 VA: 0x84EDDC8
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84EF310 Offset: 0x84EF310 VA: 0x84EF310
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F0898 Offset: 0x84F0898 VA: 0x84F0898
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F1DE0 Offset: 0x84F1DE0 VA: 0x84F1DE0
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F3300 Offset: 0x84F3300 VA: 0x84F3300
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F4820 Offset: 0x84F4820 VA: 0x84F4820
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F5D60 Offset: 0x84F5D60 VA: 0x84F5D60
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F7288 Offset: 0x84F7288 VA: 0x84F7288
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F87C8 Offset: 0x84F87C8 VA: 0x84F87C8
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84F9D10 Offset: 0x84F9D10 VA: 0x84F9D10
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84FB258 Offset: 0x84FB258 VA: 0x84FB258
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84FC7A0 Offset: 0x84FC7A0 VA: 0x84FC7A0
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84FDCE8 Offset: 0x84FDCE8 VA: 0x84FDCE8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84FF230 Offset: 0x84FF230 VA: 0x84FF230
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8500778 Offset: 0x8500778 VA: 0x8500778
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8501CA0 Offset: 0x8501CA0 VA: 0x8501CA0
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85031C0 Offset: 0x85031C0 VA: 0x85031C0
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8504700 Offset: 0x8504700 VA: 0x8504700
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8505C28 Offset: 0x8505C28 VA: 0x8505C28
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85071A0 Offset: 0x85071A0 VA: 0x85071A0
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85087A8 Offset: 0x85087A8 VA: 0x85087A8
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8509D00 Offset: 0x8509D00 VA: 0x8509D00
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x850B258 Offset: 0x850B258 VA: 0x850B258
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.set_Item
	|
	|-RVA: 0x850C7F0 Offset: 0x850C7F0 VA: 0x850C7F0
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.set_Item
	|
	|-RVA: 0x850DD38 Offset: 0x850DD38 VA: 0x850DD38
	|-ReadOnlyCollection<bool>.System.Collections.IList.set_Item
	|
	|-RVA: 0x850F2F0 Offset: 0x850F2F0 VA: 0x850F2F0
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8510848 Offset: 0x8510848 VA: 0x8510848
	|-ReadOnlyCollection<byte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8511D68 Offset: 0x8511D68 VA: 0x8511D68
	|-ReadOnlyCollection<char>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85132E0 Offset: 0x85132E0 VA: 0x85132E0
	|-ReadOnlyCollection<Color>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8554D4C Offset: 0x8554D4C VA: 0x8554D4C
	|-ReadOnlyCollection<Color32>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855638C Offset: 0x855638C VA: 0x855638C
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8557924 Offset: 0x8557924 VA: 0x8557924
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8558EE4 Offset: 0x8558EE4 VA: 0x8558EE4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855A45C Offset: 0x855A45C VA: 0x855A45C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855B994 Offset: 0x855B994 VA: 0x855B994
	|-ReadOnlyCollection<double>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855CF64 Offset: 0x855CF64 VA: 0x855CF64
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855E4DC Offset: 0x855E4DC VA: 0x855E4DC
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.set_Item
	|
	|-RVA: 0x855FA6C Offset: 0x855FA6C VA: 0x855FA6C
	|-ReadOnlyCollection<Frame>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856104C Offset: 0x856104C VA: 0x856104C
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85625A4 Offset: 0x85625A4 VA: 0x85625A4
	|-ReadOnlyCollection<short>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8563AC4 Offset: 0x8563AC4 VA: 0x8563AC4
	|-ReadOnlyCollection<int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8564FE4 Offset: 0x8564FE4 VA: 0x8564FE4
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8566504 Offset: 0x8566504 VA: 0x8566504
	|-ReadOnlyCollection<long>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8567A24 Offset: 0x8567A24 VA: 0x8567A24
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8568F64 Offset: 0x8568F64 VA: 0x8568F64
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856A524 Offset: 0x856A524 VA: 0x856A524
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856BB14 Offset: 0x856BB14 VA: 0x856BB14
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856D000 Offset: 0x856D000 VA: 0x856D000
	|-ReadOnlyCollection<object>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856E58C Offset: 0x856E58C VA: 0x856E58C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x856FB1C Offset: 0x856FB1C VA: 0x856FB1C
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85710FC Offset: 0x85710FC VA: 0x85710FC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85726EC Offset: 0x85726EC VA: 0x85726EC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8573C9C Offset: 0x8573C9C VA: 0x8573C9C
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85752AC Offset: 0x85752AC VA: 0x85752AC
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85768A4 Offset: 0x85768A4 VA: 0x85768A4
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8577E54 Offset: 0x8577E54 VA: 0x8577E54
	|-ReadOnlyCollection<Rect>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85793C4 Offset: 0x85793C4 VA: 0x85793C4
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.set_Item
	|
	|-RVA: 0x857A8E4 Offset: 0x857A8E4 VA: 0x857A8E4
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x857BE04 Offset: 0x857BE04 VA: 0x857BE04
	|-ReadOnlyCollection<Scene>.System.Collections.IList.set_Item
	|
	|-RVA: 0x857D334 Offset: 0x857D334 VA: 0x857D334
	|-ReadOnlyCollection<float>.System.Collections.IList.set_Item
	|
	|-RVA: 0x857E98C Offset: 0x857E98C VA: 0x857E98C
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x857FF9C Offset: 0x857FF9C VA: 0x857FF9C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858158C Offset: 0x858158C VA: 0x858158C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8582C04 Offset: 0x8582C04 VA: 0x8582C04
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858419C Offset: 0x858419C VA: 0x858419C
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85856C4 Offset: 0x85856C4 VA: 0x85856C4
	|-ReadOnlyCollection<ushort>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8586BE4 Offset: 0x8586BE4 VA: 0x8586BE4
	|-ReadOnlyCollection<uint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8588104 Offset: 0x8588104 VA: 0x8588104
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8589624 Offset: 0x8589624 VA: 0x8589624
	|-ReadOnlyCollection<ulong>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858AB64 Offset: 0x858AB64 VA: 0x858AB64
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858C0A4 Offset: 0x858C0A4 VA: 0x858C0A4
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858D60C Offset: 0x858D60C VA: 0x858D60C
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x858EBCC Offset: 0x858EBCC VA: 0x858EBCC
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x859015C Offset: 0x859015C VA: 0x859015C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8591B74 Offset: 0x8591B74 VA: 0x8591B74
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85932B0 Offset: 0x85932B0 VA: 0x85932B0
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8594878 Offset: 0x8594878 VA: 0x8594878
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8595E08 Offset: 0x8595E08 VA: 0x8595E08
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85973D0 Offset: 0x85973D0 VA: 0x85973D0
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8598948 Offset: 0x8598948 VA: 0x8598948
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8599E90 Offset: 0x8599E90 VA: 0x8599E90
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.set_Item
	|
	|-RVA: 0x859B3B8 Offset: 0x859B3B8 VA: 0x859B3B8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x859C940 Offset: 0x859C940 VA: 0x859C940
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x859DFD0 Offset: 0x859DFD0 VA: 0x859DFD0
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.set_Item
	|
	|-RVA: 0x859F5F0 Offset: 0x859F5F0 VA: 0x859F5F0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A0B48 Offset: 0x85A0B48 VA: 0x85A0B48
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A2068 Offset: 0x85A2068 VA: 0x85A2068
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A3620 Offset: 0x85A3620 VA: 0x85A3620
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A4C10 Offset: 0x85A4C10 VA: 0x85A4C10
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A6188 Offset: 0x85A6188 VA: 0x85A6188
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A7730 Offset: 0x85A7730 VA: 0x85A7730
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85A8C78 Offset: 0x85A8C78 VA: 0x85A8C78
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85AA200 Offset: 0x85AA200 VA: 0x85AA200
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.set_Item
	|
	|-RVA: 0x85AB7E0 Offset: 0x85AB7E0 VA: 0x85AB7E0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB254 Offset: 0x84EB254 VA: 0x84EB254
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.Add
	|
	|-RVA: 0x84EC814 Offset: 0x84EC814 VA: 0x84EC814
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84EDDD4 Offset: 0x84EDDD4 VA: 0x84EDDD4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84EF31C Offset: 0x84EF31C VA: 0x84EF31C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F08A4 Offset: 0x84F08A4 VA: 0x84F08A4
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F1DEC Offset: 0x84F1DEC VA: 0x84F1DEC
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F330C Offset: 0x84F330C VA: 0x84F330C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F482C Offset: 0x84F482C VA: 0x84F482C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F5D6C Offset: 0x84F5D6C VA: 0x84F5D6C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F7294 Offset: 0x84F7294 VA: 0x84F7294
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F87D4 Offset: 0x84F87D4 VA: 0x84F87D4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84F9D1C Offset: 0x84F9D1C VA: 0x84F9D1C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x84FB264 Offset: 0x84FB264 VA: 0x84FB264
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x84FC7AC Offset: 0x84FC7AC VA: 0x84FC7AC
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.Add
	|
	|-RVA: 0x84FDCF4 Offset: 0x84FDCF4 VA: 0x84FDCF4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x84FF23C Offset: 0x84FF23C VA: 0x84FF23C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8500784 Offset: 0x8500784 VA: 0x8500784
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8501CAC Offset: 0x8501CAC VA: 0x8501CAC
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x85031CC Offset: 0x85031CC VA: 0x85031CC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x850470C Offset: 0x850470C VA: 0x850470C
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8505C34 Offset: 0x8505C34 VA: 0x8505C34
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x85071AC Offset: 0x85071AC VA: 0x85071AC
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x85087B4 Offset: 0x85087B4 VA: 0x85087B4
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x8509D0C Offset: 0x8509D0C VA: 0x8509D0C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x850B264 Offset: 0x850B264 VA: 0x850B264
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.Add
	|
	|-RVA: 0x850C7FC Offset: 0x850C7FC VA: 0x850C7FC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.Add
	|
	|-RVA: 0x850DD44 Offset: 0x850DD44 VA: 0x850DD44
	|-ReadOnlyCollection<bool>.System.Collections.IList.Add
	|
	|-RVA: 0x850F2FC Offset: 0x850F2FC VA: 0x850F2FC
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.Add
	|
	|-RVA: 0x8510854 Offset: 0x8510854 VA: 0x8510854
	|-ReadOnlyCollection<byte>.System.Collections.IList.Add
	|
	|-RVA: 0x8511D74 Offset: 0x8511D74 VA: 0x8511D74
	|-ReadOnlyCollection<char>.System.Collections.IList.Add
	|
	|-RVA: 0x85132EC Offset: 0x85132EC VA: 0x85132EC
	|-ReadOnlyCollection<Color>.System.Collections.IList.Add
	|
	|-RVA: 0x8554D58 Offset: 0x8554D58 VA: 0x8554D58
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Add
	|
	|-RVA: 0x8556398 Offset: 0x8556398 VA: 0x8556398
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.Add
	|
	|-RVA: 0x8557930 Offset: 0x8557930 VA: 0x8557930
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.Add
	|
	|-RVA: 0x8558EF0 Offset: 0x8558EF0 VA: 0x8558EF0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Add
	|
	|-RVA: 0x855A468 Offset: 0x855A468 VA: 0x855A468
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Add
	|
	|-RVA: 0x855B9A0 Offset: 0x855B9A0 VA: 0x855B9A0
	|-ReadOnlyCollection<double>.System.Collections.IList.Add
	|
	|-RVA: 0x855CF70 Offset: 0x855CF70 VA: 0x855CF70
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x855E4E8 Offset: 0x855E4E8 VA: 0x855E4E8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.Add
	|
	|-RVA: 0x855FA78 Offset: 0x855FA78 VA: 0x855FA78
	|-ReadOnlyCollection<Frame>.System.Collections.IList.Add
	|
	|-RVA: 0x8561058 Offset: 0x8561058 VA: 0x8561058
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.Add
	|
	|-RVA: 0x85625B0 Offset: 0x85625B0 VA: 0x85625B0
	|-ReadOnlyCollection<short>.System.Collections.IList.Add
	|
	|-RVA: 0x8563AD0 Offset: 0x8563AD0 VA: 0x8563AD0
	|-ReadOnlyCollection<int>.System.Collections.IList.Add
	|
	|-RVA: 0x8564FF0 Offset: 0x8564FF0 VA: 0x8564FF0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x8566510 Offset: 0x8566510 VA: 0x8566510
	|-ReadOnlyCollection<long>.System.Collections.IList.Add
	|
	|-RVA: 0x8567A30 Offset: 0x8567A30 VA: 0x8567A30
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Add
	|
	|-RVA: 0x8568F70 Offset: 0x8568F70 VA: 0x8568F70
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.Add
	|
	|-RVA: 0x856A530 Offset: 0x856A530 VA: 0x856A530
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Add
	|
	|-RVA: 0x856BB20 Offset: 0x856BB20 VA: 0x856BB20
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Add
	|
	|-RVA: 0x856D00C Offset: 0x856D00C VA: 0x856D00C
	|-ReadOnlyCollection<object>.System.Collections.IList.Add
	|
	|-RVA: 0x856E598 Offset: 0x856E598 VA: 0x856E598
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Add
	|
	|-RVA: 0x856FB28 Offset: 0x856FB28 VA: 0x856FB28
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Add
	|
	|-RVA: 0x8571108 Offset: 0x8571108 VA: 0x8571108
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Add
	|
	|-RVA: 0x85726F8 Offset: 0x85726F8 VA: 0x85726F8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Add
	|
	|-RVA: 0x8573CA8 Offset: 0x8573CA8 VA: 0x8573CA8
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Add
	|
	|-RVA: 0x85752B8 Offset: 0x85752B8 VA: 0x85752B8
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.Add
	|
	|-RVA: 0x85768B0 Offset: 0x85768B0 VA: 0x85768B0
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Add
	|
	|-RVA: 0x8577E60 Offset: 0x8577E60 VA: 0x8577E60
	|-ReadOnlyCollection<Rect>.System.Collections.IList.Add
	|
	|-RVA: 0x85793D0 Offset: 0x85793D0 VA: 0x85793D0
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.Add
	|
	|-RVA: 0x857A8F0 Offset: 0x857A8F0 VA: 0x857A8F0
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Add
	|
	|-RVA: 0x857BE10 Offset: 0x857BE10 VA: 0x857BE10
	|-ReadOnlyCollection<Scene>.System.Collections.IList.Add
	|
	|-RVA: 0x857D340 Offset: 0x857D340 VA: 0x857D340
	|-ReadOnlyCollection<float>.System.Collections.IList.Add
	|
	|-RVA: 0x857E998 Offset: 0x857E998 VA: 0x857E998
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.Add
	|
	|-RVA: 0x857FFA8 Offset: 0x857FFA8 VA: 0x857FFA8
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.Add
	|
	|-RVA: 0x8581598 Offset: 0x8581598 VA: 0x8581598
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.Add
	|
	|-RVA: 0x8582C10 Offset: 0x8582C10 VA: 0x8582C10
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x85841A8 Offset: 0x85841A8 VA: 0x85841A8
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.Add
	|
	|-RVA: 0x85856D0 Offset: 0x85856D0 VA: 0x85856D0
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Add
	|
	|-RVA: 0x8586BF0 Offset: 0x8586BF0 VA: 0x8586BF0
	|-ReadOnlyCollection<uint>.System.Collections.IList.Add
	|
	|-RVA: 0x8588110 Offset: 0x8588110 VA: 0x8588110
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x8589630 Offset: 0x8589630 VA: 0x8589630
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Add
	|
	|-RVA: 0x858AB70 Offset: 0x858AB70 VA: 0x858AB70
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Add
	|
	|-RVA: 0x858C0B0 Offset: 0x858C0B0 VA: 0x858C0B0
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.Add
	|
	|-RVA: 0x858D618 Offset: 0x858D618 VA: 0x858D618
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Add
	|
	|-RVA: 0x858EBD8 Offset: 0x858EBD8 VA: 0x858EBD8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Add
	|
	|-RVA: 0x8590168 Offset: 0x8590168 VA: 0x8590168
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.Add
	|
	|-RVA: 0x8591B80 Offset: 0x8591B80 VA: 0x8591B80
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.Add
	|
	|-RVA: 0x85932BC Offset: 0x85932BC VA: 0x85932BC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Add
	|
	|-RVA: 0x8594884 Offset: 0x8594884 VA: 0x8594884
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Add
	|
	|-RVA: 0x8595E14 Offset: 0x8595E14 VA: 0x8595E14
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Add
	|
	|-RVA: 0x85973DC Offset: 0x85973DC VA: 0x85973DC
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x8598954 Offset: 0x8598954 VA: 0x8598954
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Add
	|
	|-RVA: 0x8599E9C Offset: 0x8599E9C VA: 0x8599E9C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Add
	|
	|-RVA: 0x859B3C4 Offset: 0x859B3C4 VA: 0x859B3C4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x859C94C Offset: 0x859C94C VA: 0x859C94C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x859DFDC Offset: 0x859DFDC VA: 0x859DFDC
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.Add
	|
	|-RVA: 0x859F5FC Offset: 0x859F5FC VA: 0x859F5FC
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.Add
	|
	|-RVA: 0x85A0B54 Offset: 0x85A0B54 VA: 0x85A0B54
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Add
	|
	|-RVA: 0x85A2074 Offset: 0x85A2074 VA: 0x85A2074
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.Add
	|
	|-RVA: 0x85A362C Offset: 0x85A362C VA: 0x85A362C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x85A4C1C Offset: 0x85A4C1C VA: 0x85A4C1C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Add
	|
	|-RVA: 0x85A6194 Offset: 0x85A6194 VA: 0x85A6194
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Add
	|
	|-RVA: 0x85A773C Offset: 0x85A773C VA: 0x85A773C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x85A8C84 Offset: 0x85A8C84 VA: 0x85A8C84
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Add
	|
	|-RVA: 0x85AA20C Offset: 0x85AA20C VA: 0x85AA20C
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.Add
	|
	|-RVA: 0x85AB7EC Offset: 0x85AB7EC VA: 0x85AB7EC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IList.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB274 Offset: 0x84EB274 VA: 0x84EB274
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84EC834 Offset: 0x84EC834 VA: 0x84EC834
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84EDDF4 Offset: 0x84EDDF4 VA: 0x84EDDF4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84EF33C Offset: 0x84EF33C VA: 0x84EF33C
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F08C4 Offset: 0x84F08C4 VA: 0x84F08C4
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F1E0C Offset: 0x84F1E0C VA: 0x84F1E0C
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F332C Offset: 0x84F332C VA: 0x84F332C
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F484C Offset: 0x84F484C VA: 0x84F484C
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F5D8C Offset: 0x84F5D8C VA: 0x84F5D8C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F72B4 Offset: 0x84F72B4 VA: 0x84F72B4
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F87F4 Offset: 0x84F87F4 VA: 0x84F87F4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84F9D3C Offset: 0x84F9D3C VA: 0x84F9D3C
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84FB284 Offset: 0x84FB284 VA: 0x84FB284
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84FC7CC Offset: 0x84FC7CC VA: 0x84FC7CC
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84FDD14 Offset: 0x84FDD14 VA: 0x84FDD14
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x84FF25C Offset: 0x84FF25C VA: 0x84FF25C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x85007A4 Offset: 0x85007A4 VA: 0x85007A4
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x8501CCC Offset: 0x8501CCC VA: 0x8501CCC
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.Clear
	|
	|-RVA: 0x85031EC Offset: 0x85031EC VA: 0x85031EC
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.Clear
	|
	|-RVA: 0x850472C Offset: 0x850472C VA: 0x850472C
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.Clear
	|
	|-RVA: 0x8505C54 Offset: 0x8505C54 VA: 0x8505C54
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.Clear
	|
	|-RVA: 0x85071CC Offset: 0x85071CC VA: 0x85071CC
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.Clear
	|
	|-RVA: 0x85087D4 Offset: 0x85087D4 VA: 0x85087D4
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.Clear
	|
	|-RVA: 0x8509D2C Offset: 0x8509D2C VA: 0x8509D2C
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x850B284 Offset: 0x850B284 VA: 0x850B284
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.Clear
	|
	|-RVA: 0x850C81C Offset: 0x850C81C VA: 0x850C81C
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.Clear
	|
	|-RVA: 0x850DD64 Offset: 0x850DD64 VA: 0x850DD64
	|-ReadOnlyCollection<bool>.System.Collections.IList.Clear
	|
	|-RVA: 0x850F31C Offset: 0x850F31C VA: 0x850F31C
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.Clear
	|
	|-RVA: 0x8510874 Offset: 0x8510874 VA: 0x8510874
	|-ReadOnlyCollection<byte>.System.Collections.IList.Clear
	|
	|-RVA: 0x8511D94 Offset: 0x8511D94 VA: 0x8511D94
	|-ReadOnlyCollection<char>.System.Collections.IList.Clear
	|
	|-RVA: 0x851330C Offset: 0x851330C VA: 0x851330C
	|-ReadOnlyCollection<Color>.System.Collections.IList.Clear
	|
	|-RVA: 0x8554D78 Offset: 0x8554D78 VA: 0x8554D78
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Clear
	|
	|-RVA: 0x85563B8 Offset: 0x85563B8 VA: 0x85563B8
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.Clear
	|
	|-RVA: 0x8557950 Offset: 0x8557950 VA: 0x8557950
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.Clear
	|
	|-RVA: 0x8558F10 Offset: 0x8558F10 VA: 0x8558F10
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Clear
	|
	|-RVA: 0x855A488 Offset: 0x855A488 VA: 0x855A488
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Clear
	|
	|-RVA: 0x855B9C0 Offset: 0x855B9C0 VA: 0x855B9C0
	|-ReadOnlyCollection<double>.System.Collections.IList.Clear
	|
	|-RVA: 0x855CF90 Offset: 0x855CF90 VA: 0x855CF90
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x855E508 Offset: 0x855E508 VA: 0x855E508
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.Clear
	|
	|-RVA: 0x855FA98 Offset: 0x855FA98 VA: 0x855FA98
	|-ReadOnlyCollection<Frame>.System.Collections.IList.Clear
	|
	|-RVA: 0x8561078 Offset: 0x8561078 VA: 0x8561078
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.Clear
	|
	|-RVA: 0x85625D0 Offset: 0x85625D0 VA: 0x85625D0
	|-ReadOnlyCollection<short>.System.Collections.IList.Clear
	|
	|-RVA: 0x8563AF0 Offset: 0x8563AF0 VA: 0x8563AF0
	|-ReadOnlyCollection<int>.System.Collections.IList.Clear
	|
	|-RVA: 0x8565010 Offset: 0x8565010 VA: 0x8565010
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Clear
	|
	|-RVA: 0x8566530 Offset: 0x8566530 VA: 0x8566530
	|-ReadOnlyCollection<long>.System.Collections.IList.Clear
	|
	|-RVA: 0x8567A50 Offset: 0x8567A50 VA: 0x8567A50
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Clear
	|
	|-RVA: 0x8568F90 Offset: 0x8568F90 VA: 0x8568F90
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.Clear
	|
	|-RVA: 0x856A550 Offset: 0x856A550 VA: 0x856A550
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Clear
	|
	|-RVA: 0x856BB40 Offset: 0x856BB40 VA: 0x856BB40
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Clear
	|
	|-RVA: 0x856D02C Offset: 0x856D02C VA: 0x856D02C
	|-ReadOnlyCollection<object>.System.Collections.IList.Clear
	|
	|-RVA: 0x856E5B8 Offset: 0x856E5B8 VA: 0x856E5B8
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Clear
	|
	|-RVA: 0x856FB48 Offset: 0x856FB48 VA: 0x856FB48
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Clear
	|
	|-RVA: 0x8571128 Offset: 0x8571128 VA: 0x8571128
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Clear
	|
	|-RVA: 0x8572718 Offset: 0x8572718 VA: 0x8572718
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Clear
	|
	|-RVA: 0x8573CC8 Offset: 0x8573CC8 VA: 0x8573CC8
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Clear
	|
	|-RVA: 0x85752D8 Offset: 0x85752D8 VA: 0x85752D8
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.Clear
	|
	|-RVA: 0x85768D0 Offset: 0x85768D0 VA: 0x85768D0
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Clear
	|
	|-RVA: 0x8577E80 Offset: 0x8577E80 VA: 0x8577E80
	|-ReadOnlyCollection<Rect>.System.Collections.IList.Clear
	|
	|-RVA: 0x85793F0 Offset: 0x85793F0 VA: 0x85793F0
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.Clear
	|
	|-RVA: 0x857A910 Offset: 0x857A910 VA: 0x857A910
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Clear
	|
	|-RVA: 0x857BE30 Offset: 0x857BE30 VA: 0x857BE30
	|-ReadOnlyCollection<Scene>.System.Collections.IList.Clear
	|
	|-RVA: 0x857D360 Offset: 0x857D360 VA: 0x857D360
	|-ReadOnlyCollection<float>.System.Collections.IList.Clear
	|
	|-RVA: 0x857E9B8 Offset: 0x857E9B8 VA: 0x857E9B8
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.Clear
	|
	|-RVA: 0x857FFC8 Offset: 0x857FFC8 VA: 0x857FFC8
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.Clear
	|
	|-RVA: 0x85815B8 Offset: 0x85815B8 VA: 0x85815B8
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.Clear
	|
	|-RVA: 0x8582C30 Offset: 0x8582C30 VA: 0x8582C30
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Clear
	|
	|-RVA: 0x85841C8 Offset: 0x85841C8 VA: 0x85841C8
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.Clear
	|
	|-RVA: 0x85856F0 Offset: 0x85856F0 VA: 0x85856F0
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Clear
	|
	|-RVA: 0x8586C10 Offset: 0x8586C10 VA: 0x8586C10
	|-ReadOnlyCollection<uint>.System.Collections.IList.Clear
	|
	|-RVA: 0x8588130 Offset: 0x8588130 VA: 0x8588130
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.Clear
	|
	|-RVA: 0x8589650 Offset: 0x8589650 VA: 0x8589650
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Clear
	|
	|-RVA: 0x858AB90 Offset: 0x858AB90 VA: 0x858AB90
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Clear
	|
	|-RVA: 0x858C0D0 Offset: 0x858C0D0 VA: 0x858C0D0
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.Clear
	|
	|-RVA: 0x858D638 Offset: 0x858D638 VA: 0x858D638
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Clear
	|
	|-RVA: 0x858EBF8 Offset: 0x858EBF8 VA: 0x858EBF8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Clear
	|
	|-RVA: 0x8590188 Offset: 0x8590188 VA: 0x8590188
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.Clear
	|
	|-RVA: 0x8591BA0 Offset: 0x8591BA0 VA: 0x8591BA0
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.Clear
	|
	|-RVA: 0x85932DC Offset: 0x85932DC VA: 0x85932DC
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Clear
	|
	|-RVA: 0x85948A4 Offset: 0x85948A4 VA: 0x85948A4
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Clear
	|
	|-RVA: 0x8595E34 Offset: 0x8595E34 VA: 0x8595E34
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Clear
	|
	|-RVA: 0x85973FC Offset: 0x85973FC VA: 0x85973FC
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x8598974 Offset: 0x8598974 VA: 0x8598974
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Clear
	|
	|-RVA: 0x8599EBC Offset: 0x8599EBC VA: 0x8599EBC
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Clear
	|
	|-RVA: 0x859B3E4 Offset: 0x859B3E4 VA: 0x859B3E4
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x859C96C Offset: 0x859C96C VA: 0x859C96C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.Clear
	|
	|-RVA: 0x859DFFC Offset: 0x859DFFC VA: 0x859DFFC
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.Clear
	|
	|-RVA: 0x859F61C Offset: 0x859F61C VA: 0x859F61C
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A0B74 Offset: 0x85A0B74 VA: 0x85A0B74
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A2094 Offset: 0x85A2094 VA: 0x85A2094
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A364C Offset: 0x85A364C VA: 0x85A364C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A4C3C Offset: 0x85A4C3C VA: 0x85A4C3C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A61B4 Offset: 0x85A61B4 VA: 0x85A61B4
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A775C Offset: 0x85A775C VA: 0x85A775C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Clear
	|
	|-RVA: 0x85A8CA4 Offset: 0x85A8CA4 VA: 0x85A8CA4
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Clear
	|
	|-RVA: 0x85AA22C Offset: 0x85AA22C VA: 0x85AA22C
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.Clear
	|
	|-RVA: 0x85AB80C Offset: 0x85AB80C VA: 0x85AB80C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Clear
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB280 Offset: 0x84EB280 VA: 0x84EB280
	|-ReadOnlyCollection<ArraySegment<byte>>.IsCompatibleObject
	|
	|-RVA: 0x84EC840 Offset: 0x84EC840 VA: 0x84EC840
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.IsCompatibleObject
	|
	|-RVA: 0x84EDE00 Offset: 0x84EDE00 VA: 0x84EDE00
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.IsCompatibleObject
	|
	|-RVA: 0x84EF348 Offset: 0x84EF348 VA: 0x84EF348
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.IsCompatibleObject
	|
	|-RVA: 0x84F08D0 Offset: 0x84F08D0 VA: 0x84F08D0
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.IsCompatibleObject
	|
	|-RVA: 0x84F1E18 Offset: 0x84F1E18 VA: 0x84F1E18
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.IsCompatibleObject
	|
	|-RVA: 0x84F3338 Offset: 0x84F3338 VA: 0x84F3338
	|-ReadOnlyCollection<KeyValuePair<int, short>>.IsCompatibleObject
	|
	|-RVA: 0x84F4858 Offset: 0x84F4858 VA: 0x84F4858
	|-ReadOnlyCollection<KeyValuePair<int, int>>.IsCompatibleObject
	|
	|-RVA: 0x84F5D98 Offset: 0x84F5D98 VA: 0x84F5D98
	|-ReadOnlyCollection<KeyValuePair<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x84F72C0 Offset: 0x84F72C0 VA: 0x84F72C0
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.IsCompatibleObject
	|
	|-RVA: 0x84F8800 Offset: 0x84F8800 VA: 0x84F8800
	|-ReadOnlyCollection<KeyValuePair<long, object>>.IsCompatibleObject
	|
	|-RVA: 0x84F9D48 Offset: 0x84F9D48 VA: 0x84F9D48
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.IsCompatibleObject
	|
	|-RVA: 0x84FB290 Offset: 0x84FB290 VA: 0x84FB290
	|-ReadOnlyCollection<KeyValuePair<object, int>>.IsCompatibleObject
	|
	|-RVA: 0x84FC7D8 Offset: 0x84FC7D8 VA: 0x84FC7D8
	|-ReadOnlyCollection<KeyValuePair<object, long>>.IsCompatibleObject
	|
	|-RVA: 0x84FDD20 Offset: 0x84FDD20 VA: 0x84FDD20
	|-ReadOnlyCollection<KeyValuePair<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x84FF268 Offset: 0x84FF268 VA: 0x84FF268
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.IsCompatibleObject
	|
	|-RVA: 0x85007B0 Offset: 0x85007B0 VA: 0x85007B0
	|-ReadOnlyCollection<KeyValuePair<float, object>>.IsCompatibleObject
	|
	|-RVA: 0x8501CD8 Offset: 0x8501CD8 VA: 0x8501CD8
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.IsCompatibleObject
	|
	|-RVA: 0x85031F8 Offset: 0x85031F8 VA: 0x85031F8
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.IsCompatibleObject
	|
	|-RVA: 0x8504738 Offset: 0x8504738 VA: 0x8504738
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.IsCompatibleObject
	|
	|-RVA: 0x8505C60 Offset: 0x8505C60 VA: 0x8505C60
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.IsCompatibleObject
	|
	|-RVA: 0x85071D8 Offset: 0x85071D8 VA: 0x85071D8
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.IsCompatibleObject
	|
	|-RVA: 0x85087E0 Offset: 0x85087E0 VA: 0x85087E0
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.IsCompatibleObject
	|
	|-RVA: 0x8509D38 Offset: 0x8509D38 VA: 0x8509D38
	|-ReadOnlyCollection<AnimatorClipInfo>.IsCompatibleObject
	|
	|-RVA: 0x850B290 Offset: 0x850B290 VA: 0x850B290
	|-ReadOnlyCollection<AnimatorClipInfoEx>.IsCompatibleObject
	|
	|-RVA: 0x850C828 Offset: 0x850C828 VA: 0x850C828
	|-ReadOnlyCollection<BoneWeight>.IsCompatibleObject
	|
	|-RVA: 0x850DD70 Offset: 0x850DD70 VA: 0x850DD70
	|-ReadOnlyCollection<bool>.IsCompatibleObject
	|
	|-RVA: 0x850F328 Offset: 0x850F328 VA: 0x850F328
	|-ReadOnlyCollection<Bounds>.IsCompatibleObject
	|
	|-RVA: 0x8510880 Offset: 0x8510880 VA: 0x8510880
	|-ReadOnlyCollection<byte>.IsCompatibleObject
	|
	|-RVA: 0x8511DA0 Offset: 0x8511DA0 VA: 0x8511DA0
	|-ReadOnlyCollection<char>.IsCompatibleObject
	|
	|-RVA: 0x8513318 Offset: 0x8513318 VA: 0x8513318
	|-ReadOnlyCollection<Color>.IsCompatibleObject
	|
	|-RVA: 0x8554D84 Offset: 0x8554D84 VA: 0x8554D84
	|-ReadOnlyCollection<Color32>.IsCompatibleObject
	|
	|-RVA: 0x85563C4 Offset: 0x85563C4 VA: 0x85563C4
	|-ReadOnlyCollection<CombineInstance>.IsCompatibleObject
	|
	|-RVA: 0x855795C Offset: 0x855795C VA: 0x855795C
	|-ReadOnlyCollection<ConstraintSource>.IsCompatibleObject
	|
	|-RVA: 0x8558F1C Offset: 0x8558F1C VA: 0x8558F1C
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.IsCompatibleObject
	|
	|-RVA: 0x855A494 Offset: 0x855A494 VA: 0x855A494
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.IsCompatibleObject
	|
	|-RVA: 0x855B9CC Offset: 0x855B9CC VA: 0x855B9CC
	|-ReadOnlyCollection<double>.IsCompatibleObject
	|
	|-RVA: 0x855CF9C Offset: 0x855CF9C VA: 0x855CF9C
	|-ReadOnlyCollection<EntityInfo>.IsCompatibleObject
	|
	|-RVA: 0x855E514 Offset: 0x855E514 VA: 0x855E514
	|-ReadOnlyCollection<FCoroutine>.IsCompatibleObject
	|
	|-RVA: 0x855FAA4 Offset: 0x855FAA4 VA: 0x855FAA4
	|-ReadOnlyCollection<Frame>.IsCompatibleObject
	|
	|-RVA: 0x8561084 Offset: 0x8561084 VA: 0x8561084
	|-ReadOnlyCollection<HMGPJFPFGNN>.IsCompatibleObject
	|
	|-RVA: 0x85625DC Offset: 0x85625DC VA: 0x85625DC
	|-ReadOnlyCollection<short>.IsCompatibleObject
	|
	|-RVA: 0x8563AFC Offset: 0x8563AFC VA: 0x8563AFC
	|-ReadOnlyCollection<int>.IsCompatibleObject
	|
	|-RVA: 0x856501C Offset: 0x856501C VA: 0x856501C
	|-ReadOnlyCollection<Int32Enum>.IsCompatibleObject
	|
	|-RVA: 0x856653C Offset: 0x856653C VA: 0x856653C
	|-ReadOnlyCollection<long>.IsCompatibleObject
	|
	|-RVA: 0x8567A5C Offset: 0x8567A5C VA: 0x8567A5C
	|-ReadOnlyCollection<IntPtr>.IsCompatibleObject
	|
	|-RVA: 0x8568F9C Offset: 0x8568F9C VA: 0x8568F9C
	|-ReadOnlyCollection<IntervalNode>.IsCompatibleObject
	|
	|-RVA: 0x856A55C Offset: 0x856A55C VA: 0x856A55C
	|-ReadOnlyCollection<IntervalTreeNode>.IsCompatibleObject
	|
	|-RVA: 0x856BB4C Offset: 0x856BB4C VA: 0x856BB4C
	|-ReadOnlyCollection<Matrix4x4>.IsCompatibleObject
	|
	|-RVA: 0x856D038 Offset: 0x856D038 VA: 0x856D038
	|-ReadOnlyCollection<object>.IsCompatibleObject
	|
	|-RVA: 0x856E5C4 Offset: 0x856E5C4 VA: 0x856E5C4
	|-ReadOnlyCollection<Playable>.IsCompatibleObject
	|
	|-RVA: 0x856FB54 Offset: 0x856FB54 VA: 0x856FB54
	|-ReadOnlyCollection<PlayableBinding>.IsCompatibleObject
	|
	|-RVA: 0x8571134 Offset: 0x8571134 VA: 0x8571134
	|-ReadOnlyCollection<PropertyMetadata>.IsCompatibleObject
	|
	|-RVA: 0x8572724 Offset: 0x8572724 VA: 0x8572724
	|-ReadOnlyCollection<PropertyMetadata>.IsCompatibleObject
	|
	|-RVA: 0x8573CD4 Offset: 0x8573CD4 VA: 0x8573CD4
	|-ReadOnlyCollection<Quaternion>.IsCompatibleObject
	|
	|-RVA: 0x85752E4 Offset: 0x85752E4 VA: 0x85752E4
	|-ReadOnlyCollection<RaycastHit>.IsCompatibleObject
	|
	|-RVA: 0x85768DC Offset: 0x85768DC VA: 0x85768DC
	|-ReadOnlyCollection<RaycastHit2D>.IsCompatibleObject
	|
	|-RVA: 0x8577E8C Offset: 0x8577E8C VA: 0x8577E8C
	|-ReadOnlyCollection<Rect>.IsCompatibleObject
	|
	|-RVA: 0x85793FC Offset: 0x85793FC VA: 0x85793FC
	|-ReadOnlyCollection<ResourceID>.IsCompatibleObject
	|
	|-RVA: 0x857A91C Offset: 0x857A91C VA: 0x857A91C
	|-ReadOnlyCollection<sbyte>.IsCompatibleObject
	|
	|-RVA: 0x857BE3C Offset: 0x857BE3C VA: 0x857BE3C
	|-ReadOnlyCollection<Scene>.IsCompatibleObject
	|
	|-RVA: 0x857D36C Offset: 0x857D36C VA: 0x857D36C
	|-ReadOnlyCollection<float>.IsCompatibleObject
	|
	|-RVA: 0x857E9C4 Offset: 0x857E9C4 VA: 0x857E9C4
	|-ReadOnlyCollection<SphericalHarmonicsL2>.IsCompatibleObject
	|
	|-RVA: 0x857FFD4 Offset: 0x857FFD4 VA: 0x857FFD4
	|-ReadOnlyCollection<SubMeshDescriptor>.IsCompatibleObject
	|
	|-RVA: 0x85815C4 Offset: 0x85815C4 VA: 0x85815C4
	|-ReadOnlyCollection<UGCBytecodeInstruction>.IsCompatibleObject
	|
	|-RVA: 0x8582C3C Offset: 0x8582C3C VA: 0x8582C3C
	|-ReadOnlyCollection<UIVertex>.IsCompatibleObject
	|
	|-RVA: 0x85841D4 Offset: 0x85841D4 VA: 0x85841D4
	|-ReadOnlyCollection<UInt128>.IsCompatibleObject
	|
	|-RVA: 0x85856FC Offset: 0x85856FC VA: 0x85856FC
	|-ReadOnlyCollection<ushort>.IsCompatibleObject
	|
	|-RVA: 0x8586C1C Offset: 0x8586C1C VA: 0x8586C1C
	|-ReadOnlyCollection<uint>.IsCompatibleObject
	|
	|-RVA: 0x858813C Offset: 0x858813C VA: 0x858813C
	|-ReadOnlyCollection<UInt32Enum>.IsCompatibleObject
	|
	|-RVA: 0x858965C Offset: 0x858965C VA: 0x858965C
	|-ReadOnlyCollection<ulong>.IsCompatibleObject
	|
	|-RVA: 0x858AB9C Offset: 0x858AB9C VA: 0x858AB9C
	|-ReadOnlyCollection<Vector2>.IsCompatibleObject
	|
	|-RVA: 0x858C0DC Offset: 0x858C0DC VA: 0x858C0DC
	|-ReadOnlyCollection<Vector2Int>.IsCompatibleObject
	|
	|-RVA: 0x858D644 Offset: 0x858D644 VA: 0x858D644
	|-ReadOnlyCollection<Vector3>.IsCompatibleObject
	|
	|-RVA: 0x858EC04 Offset: 0x858EC04 VA: 0x858EC04
	|-ReadOnlyCollection<Vector4>.IsCompatibleObject
	|
	|-RVA: 0x8590194 Offset: 0x8590194 VA: 0x8590194
	|-ReadOnlyCollection<VertexAttributeDescriptor>.IsCompatibleObject
	|
	|-RVA: 0x8591BAC Offset: 0x8591BAC VA: 0x8591BAC
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.IsCompatibleObject
	|
	|-RVA: 0x85932E8 Offset: 0x85932E8 VA: 0x85932E8
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.IsCompatibleObject
	|
	|-RVA: 0x85948B0 Offset: 0x85948B0 VA: 0x85948B0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.IsCompatibleObject
	|
	|-RVA: 0x8595E40 Offset: 0x8595E40 VA: 0x8595E40
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.IsCompatibleObject
	|
	|-RVA: 0x8597408 Offset: 0x8597408 VA: 0x8597408
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.IsCompatibleObject
	|
	|-RVA: 0x8598980 Offset: 0x8598980 VA: 0x8598980
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.IsCompatibleObject
	|
	|-RVA: 0x8599EC8 Offset: 0x8599EC8 VA: 0x8599EC8
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.IsCompatibleObject
	|
	|-RVA: 0x859B3F0 Offset: 0x859B3F0 VA: 0x859B3F0
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.IsCompatibleObject
	|
	|-RVA: 0x859C978 Offset: 0x859C978 VA: 0x859C978
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.IsCompatibleObject
	|
	|-RVA: 0x859E008 Offset: 0x859E008 VA: 0x859E008
	|-ReadOnlyCollection<ParticleSystem.Particle>.IsCompatibleObject
	|
	|-RVA: 0x859F628 Offset: 0x859F628 VA: 0x859F628
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.IsCompatibleObject
	|
	|-RVA: 0x85A0B80 Offset: 0x85A0B80 VA: 0x85A0B80
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.IsCompatibleObject
	|
	|-RVA: 0x85A20A0 Offset: 0x85A20A0 VA: 0x85A20A0
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.IsCompatibleObject
	|
	|-RVA: 0x85A3658 Offset: 0x85A3658 VA: 0x85A3658
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.IsCompatibleObject
	|
	|-RVA: 0x85A4C48 Offset: 0x85A4C48 VA: 0x85A4C48
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.IsCompatibleObject
	|
	|-RVA: 0x85A61C0 Offset: 0x85A61C0 VA: 0x85A61C0
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IsCompatibleObject
	|
	|-RVA: 0x85A7768 Offset: 0x85A7768 VA: 0x85A7768
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.IsCompatibleObject
	|
	|-RVA: 0x85A8CB0 Offset: 0x85A8CB0 VA: 0x85A8CB0
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.IsCompatibleObject
	|
	|-RVA: 0x85AA238 Offset: 0x85AA238 VA: 0x85AA238
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.IsCompatibleObject
	|
	|-RVA: 0x85AB818 Offset: 0x85AB818 VA: 0x85AB818
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB310 Offset: 0x84EB310 VA: 0x84EB310
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84EC8D0 Offset: 0x84EC8D0 VA: 0x84EC8D0
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84EDE90 Offset: 0x84EDE90 VA: 0x84EDE90
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84EF3D8 Offset: 0x84EF3D8 VA: 0x84EF3D8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F0960 Offset: 0x84F0960 VA: 0x84F0960
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F1EA8 Offset: 0x84F1EA8 VA: 0x84F1EA8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F33C8 Offset: 0x84F33C8 VA: 0x84F33C8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F48E8 Offset: 0x84F48E8 VA: 0x84F48E8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F5E28 Offset: 0x84F5E28 VA: 0x84F5E28
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F7350 Offset: 0x84F7350 VA: 0x84F7350
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F8890 Offset: 0x84F8890 VA: 0x84F8890
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84F9DD8 Offset: 0x84F9DD8 VA: 0x84F9DD8
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84FB320 Offset: 0x84FB320 VA: 0x84FB320
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84FC868 Offset: 0x84FC868 VA: 0x84FC868
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84FDDB0 Offset: 0x84FDDB0 VA: 0x84FDDB0
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x84FF2F8 Offset: 0x84FF2F8 VA: 0x84FF2F8
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8500840 Offset: 0x8500840 VA: 0x8500840
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8501D68 Offset: 0x8501D68 VA: 0x8501D68
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8503288 Offset: 0x8503288 VA: 0x8503288
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x85047C8 Offset: 0x85047C8 VA: 0x85047C8
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8505CF0 Offset: 0x8505CF0 VA: 0x8505CF0
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8507268 Offset: 0x8507268 VA: 0x8507268
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8508870 Offset: 0x8508870 VA: 0x8508870
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8509DC8 Offset: 0x8509DC8 VA: 0x8509DC8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x850B320 Offset: 0x850B320 VA: 0x850B320
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.Contains
	|
	|-RVA: 0x850C8B8 Offset: 0x850C8B8 VA: 0x850C8B8
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.Contains
	|
	|-RVA: 0x850DE00 Offset: 0x850DE00 VA: 0x850DE00
	|-ReadOnlyCollection<bool>.System.Collections.IList.Contains
	|
	|-RVA: 0x850F3B8 Offset: 0x850F3B8 VA: 0x850F3B8
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.Contains
	|
	|-RVA: 0x8510910 Offset: 0x8510910 VA: 0x8510910
	|-ReadOnlyCollection<byte>.System.Collections.IList.Contains
	|
	|-RVA: 0x8511E30 Offset: 0x8511E30 VA: 0x8511E30
	|-ReadOnlyCollection<char>.System.Collections.IList.Contains
	|
	|-RVA: 0x85133A8 Offset: 0x85133A8 VA: 0x85133A8
	|-ReadOnlyCollection<Color>.System.Collections.IList.Contains
	|
	|-RVA: 0x8554E14 Offset: 0x8554E14 VA: 0x8554E14
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Contains
	|
	|-RVA: 0x8556454 Offset: 0x8556454 VA: 0x8556454
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.Contains
	|
	|-RVA: 0x85579EC Offset: 0x85579EC VA: 0x85579EC
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.Contains
	|
	|-RVA: 0x8558FAC Offset: 0x8558FAC VA: 0x8558FAC
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Contains
	|
	|-RVA: 0x855A524 Offset: 0x855A524 VA: 0x855A524
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Contains
	|
	|-RVA: 0x855BA5C Offset: 0x855BA5C VA: 0x855BA5C
	|-ReadOnlyCollection<double>.System.Collections.IList.Contains
	|
	|-RVA: 0x855D02C Offset: 0x855D02C VA: 0x855D02C
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x855E5A4 Offset: 0x855E5A4 VA: 0x855E5A4
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.Contains
	|
	|-RVA: 0x855FB34 Offset: 0x855FB34 VA: 0x855FB34
	|-ReadOnlyCollection<Frame>.System.Collections.IList.Contains
	|
	|-RVA: 0x8561114 Offset: 0x8561114 VA: 0x8561114
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.Contains
	|
	|-RVA: 0x856266C Offset: 0x856266C VA: 0x856266C
	|-ReadOnlyCollection<short>.System.Collections.IList.Contains
	|
	|-RVA: 0x8563B8C Offset: 0x8563B8C VA: 0x8563B8C
	|-ReadOnlyCollection<int>.System.Collections.IList.Contains
	|
	|-RVA: 0x85650AC Offset: 0x85650AC VA: 0x85650AC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x85665CC Offset: 0x85665CC VA: 0x85665CC
	|-ReadOnlyCollection<long>.System.Collections.IList.Contains
	|
	|-RVA: 0x8567AEC Offset: 0x8567AEC VA: 0x8567AEC
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Contains
	|
	|-RVA: 0x856902C Offset: 0x856902C VA: 0x856902C
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x856A5EC Offset: 0x856A5EC VA: 0x856A5EC
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x856BBDC Offset: 0x856BBDC VA: 0x856BBDC
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Contains
	|
	|-RVA: 0x856D0CC Offset: 0x856D0CC VA: 0x856D0CC
	|-ReadOnlyCollection<object>.System.Collections.IList.Contains
	|
	|-RVA: 0x856E654 Offset: 0x856E654 VA: 0x856E654
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Contains
	|
	|-RVA: 0x856FBE4 Offset: 0x856FBE4 VA: 0x856FBE4
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Contains
	|
	|-RVA: 0x85711C4 Offset: 0x85711C4 VA: 0x85711C4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Contains
	|
	|-RVA: 0x85727B4 Offset: 0x85727B4 VA: 0x85727B4
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Contains
	|
	|-RVA: 0x8573D64 Offset: 0x8573D64 VA: 0x8573D64
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Contains
	|
	|-RVA: 0x8575374 Offset: 0x8575374 VA: 0x8575374
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.Contains
	|
	|-RVA: 0x857696C Offset: 0x857696C VA: 0x857696C
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Contains
	|
	|-RVA: 0x8577F1C Offset: 0x8577F1C VA: 0x8577F1C
	|-ReadOnlyCollection<Rect>.System.Collections.IList.Contains
	|
	|-RVA: 0x857948C Offset: 0x857948C VA: 0x857948C
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.Contains
	|
	|-RVA: 0x857A9AC Offset: 0x857A9AC VA: 0x857A9AC
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Contains
	|
	|-RVA: 0x857BECC Offset: 0x857BECC VA: 0x857BECC
	|-ReadOnlyCollection<Scene>.System.Collections.IList.Contains
	|
	|-RVA: 0x857D3FC Offset: 0x857D3FC VA: 0x857D3FC
	|-ReadOnlyCollection<float>.System.Collections.IList.Contains
	|
	|-RVA: 0x857EA54 Offset: 0x857EA54 VA: 0x857EA54
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.Contains
	|
	|-RVA: 0x8580064 Offset: 0x8580064 VA: 0x8580064
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.Contains
	|
	|-RVA: 0x8581654 Offset: 0x8581654 VA: 0x8581654
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.Contains
	|
	|-RVA: 0x8582CCC Offset: 0x8582CCC VA: 0x8582CCC
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x8584264 Offset: 0x8584264 VA: 0x8584264
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.Contains
	|
	|-RVA: 0x858578C Offset: 0x858578C VA: 0x858578C
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Contains
	|
	|-RVA: 0x8586CAC Offset: 0x8586CAC VA: 0x8586CAC
	|-ReadOnlyCollection<uint>.System.Collections.IList.Contains
	|
	|-RVA: 0x85881CC Offset: 0x85881CC VA: 0x85881CC
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x85896EC Offset: 0x85896EC VA: 0x85896EC
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Contains
	|
	|-RVA: 0x858AC2C Offset: 0x858AC2C VA: 0x858AC2C
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x858C16C Offset: 0x858C16C VA: 0x858C16C
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.Contains
	|
	|-RVA: 0x858D6D4 Offset: 0x858D6D4 VA: 0x858D6D4
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x858EC94 Offset: 0x858EC94 VA: 0x858EC94
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Contains
	|
	|-RVA: 0x8590224 Offset: 0x8590224 VA: 0x8590224
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.Contains
	|
	|-RVA: 0x8591D58 Offset: 0x8591D58 VA: 0x8591D58
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.Contains
	|
	|-RVA: 0x8593378 Offset: 0x8593378 VA: 0x8593378
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Contains
	|
	|-RVA: 0x8594940 Offset: 0x8594940 VA: 0x8594940
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Contains
	|
	|-RVA: 0x8595ED0 Offset: 0x8595ED0 VA: 0x8595ED0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x8597498 Offset: 0x8597498 VA: 0x8597498
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x8598A10 Offset: 0x8598A10 VA: 0x8598A10
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Contains
	|
	|-RVA: 0x8599F58 Offset: 0x8599F58 VA: 0x8599F58
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Contains
	|
	|-RVA: 0x859B480 Offset: 0x859B480 VA: 0x859B480
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x859CA08 Offset: 0x859CA08 VA: 0x859CA08
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x859E098 Offset: 0x859E098 VA: 0x859E098
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.Contains
	|
	|-RVA: 0x859F6B8 Offset: 0x859F6B8 VA: 0x859F6B8
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A0C10 Offset: 0x85A0C10 VA: 0x85A0C10
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A2130 Offset: 0x85A2130 VA: 0x85A2130
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A36E8 Offset: 0x85A36E8 VA: 0x85A36E8
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A4CD8 Offset: 0x85A4CD8 VA: 0x85A4CD8
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A6250 Offset: 0x85A6250 VA: 0x85A6250
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A77F8 Offset: 0x85A77F8 VA: 0x85A77F8
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x85A8D40 Offset: 0x85A8D40 VA: 0x85A8D40
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Contains
	|
	|-RVA: 0x85AA2C8 Offset: 0x85AA2C8 VA: 0x85AA2C8
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.Contains
	|
	|-RVA: 0x85AB8A8 Offset: 0x85AB8A8 VA: 0x85AB8A8
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB48C Offset: 0x84EB48C VA: 0x84EB48C
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84ECA64 Offset: 0x84ECA64 VA: 0x84ECA64
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84EE01C Offset: 0x84EE01C VA: 0x84EE01C
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84EF550 Offset: 0x84EF550 VA: 0x84EF550
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F0AEC Offset: 0x84F0AEC VA: 0x84F0AEC
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F2020 Offset: 0x84F2020 VA: 0x84F2020
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F3540 Offset: 0x84F3540 VA: 0x84F3540
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F4A60 Offset: 0x84F4A60 VA: 0x84F4A60
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F5FA4 Offset: 0x84F5FA4 VA: 0x84F5FA4
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F74C8 Offset: 0x84F74C8 VA: 0x84F74C8
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F8A0C Offset: 0x84F8A0C VA: 0x84F8A0C
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84F9F54 Offset: 0x84F9F54 VA: 0x84F9F54
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84FB49C Offset: 0x84FB49C VA: 0x84FB49C
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84FC9E4 Offset: 0x84FC9E4 VA: 0x84FC9E4
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84FDF2C Offset: 0x84FDF2C VA: 0x84FDF2C
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x84FF474 Offset: 0x84FF474 VA: 0x84FF474
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85009BC Offset: 0x85009BC VA: 0x85009BC
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8501EE0 Offset: 0x8501EE0 VA: 0x8501EE0
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8503400 Offset: 0x8503400 VA: 0x8503400
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8504944 Offset: 0x8504944 VA: 0x8504944
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8505E68 Offset: 0x8505E68 VA: 0x8505E68
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8507408 Offset: 0x8507408 VA: 0x8507408
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8508A04 Offset: 0x8508A04 VA: 0x8508A04
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8509F40 Offset: 0x8509F40 VA: 0x8509F40
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x850B4A0 Offset: 0x850B4A0 VA: 0x850B4A0
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x850CA44 Offset: 0x850CA44 VA: 0x850CA44
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x850DF78 Offset: 0x850DF78 VA: 0x850DF78
	|-ReadOnlyCollection<bool>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x850F54C Offset: 0x850F54C VA: 0x850F54C
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8510A88 Offset: 0x8510A88 VA: 0x8510A88
	|-ReadOnlyCollection<byte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8511FA8 Offset: 0x8511FA8 VA: 0x8511FA8
	|-ReadOnlyCollection<char>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8513548 Offset: 0x8513548 VA: 0x8513548
	|-ReadOnlyCollection<Color>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8554F8C Offset: 0x8554F8C VA: 0x8554F8C
	|-ReadOnlyCollection<Color32>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85565F8 Offset: 0x85565F8 VA: 0x85565F8
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8557B68 Offset: 0x8557B68 VA: 0x8557B68
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8559140 Offset: 0x8559140 VA: 0x8559140
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x855A6A0 Offset: 0x855A6A0 VA: 0x855A6A0
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x855BBE0 Offset: 0x855BBE0 VA: 0x855BBE0
	|-ReadOnlyCollection<double>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x855D1C0 Offset: 0x855D1C0 VA: 0x855D1C0
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x855E720 Offset: 0x855E720 VA: 0x855E720
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x855FCC0 Offset: 0x855FCC0 VA: 0x855FCC0
	|-ReadOnlyCollection<Frame>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85612A8 Offset: 0x85612A8 VA: 0x85612A8
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85627E4 Offset: 0x85627E4 VA: 0x85627E4
	|-ReadOnlyCollection<short>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8563D04 Offset: 0x8563D04 VA: 0x8563D04
	|-ReadOnlyCollection<int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8565224 Offset: 0x8565224 VA: 0x8565224
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8566744 Offset: 0x8566744 VA: 0x8566744
	|-ReadOnlyCollection<long>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8567C64 Offset: 0x8567C64 VA: 0x8567C64
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85691A8 Offset: 0x85691A8 VA: 0x85691A8
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x856A780 Offset: 0x856A780 VA: 0x856A780
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x856BD70 Offset: 0x856BD70 VA: 0x856BD70
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x856D268 Offset: 0x856D268 VA: 0x856D268
	|-ReadOnlyCollection<object>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x856E7D0 Offset: 0x856E7D0 VA: 0x856E7D0
	|-ReadOnlyCollection<Playable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x856FD70 Offset: 0x856FD70 VA: 0x856FD70
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8571358 Offset: 0x8571358 VA: 0x8571358
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8572948 Offset: 0x8572948 VA: 0x8572948
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8573F04 Offset: 0x8573F04 VA: 0x8573F04
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8575508 Offset: 0x8575508 VA: 0x8575508
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8576B00 Offset: 0x8576B00 VA: 0x8576B00
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85780BC Offset: 0x85780BC VA: 0x85780BC
	|-ReadOnlyCollection<Rect>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8579604 Offset: 0x8579604 VA: 0x8579604
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x857AB24 Offset: 0x857AB24 VA: 0x857AB24
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x857C044 Offset: 0x857C044 VA: 0x857C044
	|-ReadOnlyCollection<Scene>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x857D580 Offset: 0x857D580 VA: 0x857D580
	|-ReadOnlyCollection<float>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x857EBF8 Offset: 0x857EBF8 VA: 0x857EBF8
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85801F8 Offset: 0x85801F8 VA: 0x85801F8
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85817E8 Offset: 0x85817E8 VA: 0x85817E8
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8582E70 Offset: 0x8582E70 VA: 0x8582E70
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85843E0 Offset: 0x85843E0 VA: 0x85843E0
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8585904 Offset: 0x8585904 VA: 0x8585904
	|-ReadOnlyCollection<ushort>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8586E24 Offset: 0x8586E24 VA: 0x8586E24
	|-ReadOnlyCollection<uint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8588344 Offset: 0x8588344 VA: 0x8588344
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8589864 Offset: 0x8589864 VA: 0x8589864
	|-ReadOnlyCollection<ulong>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x858ADB4 Offset: 0x858ADB4 VA: 0x858ADB4
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x858C2E4 Offset: 0x858C2E4 VA: 0x858C2E4
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x858D870 Offset: 0x858D870 VA: 0x858D870
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x858EE34 Offset: 0x858EE34 VA: 0x858EE34
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85903A0 Offset: 0x85903A0 VA: 0x85903A0
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8591F44 Offset: 0x8591F44 VA: 0x8591F44
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85934F4 Offset: 0x85934F4 VA: 0x85934F4
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8594AE0 Offset: 0x8594AE0 VA: 0x8594AE0
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859604C Offset: 0x859604C VA: 0x859604C
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859762C Offset: 0x859762C VA: 0x859762C
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8598B8C Offset: 0x8598B8C VA: 0x8598B8C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859A0D4 Offset: 0x859A0D4 VA: 0x859A0D4
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859B5F8 Offset: 0x859B5F8 VA: 0x859B5F8
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859CB94 Offset: 0x859CB94 VA: 0x859CB94
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859E244 Offset: 0x859E244 VA: 0x859E244
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x859F84C Offset: 0x859F84C VA: 0x859F84C
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A0D88 Offset: 0x85A0D88 VA: 0x85A0D88
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A22A8 Offset: 0x85A22A8 VA: 0x85A22A8
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A387C Offset: 0x85A387C VA: 0x85A387C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A4E6C Offset: 0x85A4E6C VA: 0x85A4E6C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A63D8 Offset: 0x85A63D8 VA: 0x85A63D8
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A7984 Offset: 0x85A7984 VA: 0x85A7984
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85A8EB8 Offset: 0x85A8EB8 VA: 0x85A8EB8
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85AA454 Offset: 0x85AA454 VA: 0x85AA454
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x85ABA3C Offset: 0x85ABA3C VA: 0x85ABA3C
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB60C Offset: 0x84EB60C VA: 0x84EB60C
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84ECBFC Offset: 0x84ECBFC VA: 0x84ECBFC
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84EE1AC Offset: 0x84EE1AC VA: 0x84EE1AC
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84EF6CC Offset: 0x84EF6CC VA: 0x84EF6CC
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F0C7C Offset: 0x84F0C7C VA: 0x84F0C7C
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F219C Offset: 0x84F219C VA: 0x84F219C
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F36BC Offset: 0x84F36BC VA: 0x84F36BC
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F4BDC Offset: 0x84F4BDC VA: 0x84F4BDC
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F6124 Offset: 0x84F6124 VA: 0x84F6124
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F7644 Offset: 0x84F7644 VA: 0x84F7644
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84F8B8C Offset: 0x84F8B8C VA: 0x84F8B8C
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84FA0D4 Offset: 0x84FA0D4 VA: 0x84FA0D4
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84FB61C Offset: 0x84FB61C VA: 0x84FB61C
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84FCB64 Offset: 0x84FCB64 VA: 0x84FCB64
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84FE0AC Offset: 0x84FE0AC VA: 0x84FE0AC
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x84FF5F4 Offset: 0x84FF5F4 VA: 0x84FF5F4
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8500B3C Offset: 0x8500B3C VA: 0x8500B3C
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x850205C Offset: 0x850205C VA: 0x850205C
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x850357C Offset: 0x850357C VA: 0x850357C
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8504AC4 Offset: 0x8504AC4 VA: 0x8504AC4
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8505FE4 Offset: 0x8505FE4 VA: 0x8505FE4
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x85075AC Offset: 0x85075AC VA: 0x85075AC
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8508B9C Offset: 0x8508B9C VA: 0x8508B9C
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x850A0BC Offset: 0x850A0BC VA: 0x850A0BC
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x850B624 Offset: 0x850B624 VA: 0x850B624
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.Insert
	|
	|-RVA: 0x850CBD4 Offset: 0x850CBD4 VA: 0x850CBD4
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.Insert
	|
	|-RVA: 0x850E0F4 Offset: 0x850E0F4 VA: 0x850E0F4
	|-ReadOnlyCollection<bool>.System.Collections.IList.Insert
	|
	|-RVA: 0x850F6E4 Offset: 0x850F6E4 VA: 0x850F6E4
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.Insert
	|
	|-RVA: 0x8510C04 Offset: 0x8510C04 VA: 0x8510C04
	|-ReadOnlyCollection<byte>.System.Collections.IList.Insert
	|
	|-RVA: 0x8512124 Offset: 0x8512124 VA: 0x8512124
	|-ReadOnlyCollection<char>.System.Collections.IList.Insert
	|
	|-RVA: 0x85136EC Offset: 0x85136EC VA: 0x85136EC
	|-ReadOnlyCollection<Color>.System.Collections.IList.Insert
	|
	|-RVA: 0x8555108 Offset: 0x8555108 VA: 0x8555108
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Insert
	|
	|-RVA: 0x85567A0 Offset: 0x85567A0 VA: 0x85567A0
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.Insert
	|
	|-RVA: 0x8557CE8 Offset: 0x8557CE8 VA: 0x8557CE8
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.Insert
	|
	|-RVA: 0x85592D8 Offset: 0x85592D8 VA: 0x85592D8
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Insert
	|
	|-RVA: 0x855A820 Offset: 0x855A820 VA: 0x855A820
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Insert
	|
	|-RVA: 0x855BD68 Offset: 0x855BD68 VA: 0x855BD68
	|-ReadOnlyCollection<double>.System.Collections.IList.Insert
	|
	|-RVA: 0x855D358 Offset: 0x855D358 VA: 0x855D358
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x855E8A0 Offset: 0x855E8A0 VA: 0x855E8A0
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.Insert
	|
	|-RVA: 0x855FE50 Offset: 0x855FE50 VA: 0x855FE50
	|-ReadOnlyCollection<Frame>.System.Collections.IList.Insert
	|
	|-RVA: 0x8561440 Offset: 0x8561440 VA: 0x8561440
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.Insert
	|
	|-RVA: 0x8562960 Offset: 0x8562960 VA: 0x8562960
	|-ReadOnlyCollection<short>.System.Collections.IList.Insert
	|
	|-RVA: 0x8563E80 Offset: 0x8563E80 VA: 0x8563E80
	|-ReadOnlyCollection<int>.System.Collections.IList.Insert
	|
	|-RVA: 0x85653A0 Offset: 0x85653A0 VA: 0x85653A0
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x85668C0 Offset: 0x85668C0 VA: 0x85668C0
	|-ReadOnlyCollection<long>.System.Collections.IList.Insert
	|
	|-RVA: 0x8567DE0 Offset: 0x8567DE0 VA: 0x8567DE0
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Insert
	|
	|-RVA: 0x8569328 Offset: 0x8569328 VA: 0x8569328
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x856A918 Offset: 0x856A918 VA: 0x856A918
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x856BF08 Offset: 0x856BF08 VA: 0x856BF08
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Insert
	|
	|-RVA: 0x856D408 Offset: 0x856D408 VA: 0x856D408
	|-ReadOnlyCollection<object>.System.Collections.IList.Insert
	|
	|-RVA: 0x856E950 Offset: 0x856E950 VA: 0x856E950
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Insert
	|
	|-RVA: 0x856FF00 Offset: 0x856FF00 VA: 0x856FF00
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Insert
	|
	|-RVA: 0x85714F0 Offset: 0x85714F0 VA: 0x85714F0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Insert
	|
	|-RVA: 0x8572AE0 Offset: 0x8572AE0 VA: 0x8572AE0
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Insert
	|
	|-RVA: 0x85740A8 Offset: 0x85740A8 VA: 0x85740A8
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Insert
	|
	|-RVA: 0x85756A0 Offset: 0x85756A0 VA: 0x85756A0
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.Insert
	|
	|-RVA: 0x8576C98 Offset: 0x8576C98 VA: 0x8576C98
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Insert
	|
	|-RVA: 0x8578260 Offset: 0x8578260 VA: 0x8578260
	|-ReadOnlyCollection<Rect>.System.Collections.IList.Insert
	|
	|-RVA: 0x8579780 Offset: 0x8579780 VA: 0x8579780
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.Insert
	|
	|-RVA: 0x857ACA0 Offset: 0x857ACA0 VA: 0x857ACA0
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Insert
	|
	|-RVA: 0x857C1C0 Offset: 0x857C1C0 VA: 0x857C1C0
	|-ReadOnlyCollection<Scene>.System.Collections.IList.Insert
	|
	|-RVA: 0x857D708 Offset: 0x857D708 VA: 0x857D708
	|-ReadOnlyCollection<float>.System.Collections.IList.Insert
	|
	|-RVA: 0x857EDA0 Offset: 0x857EDA0 VA: 0x857EDA0
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.Insert
	|
	|-RVA: 0x8580390 Offset: 0x8580390 VA: 0x8580390
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.Insert
	|
	|-RVA: 0x8581980 Offset: 0x8581980 VA: 0x8581980
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.Insert
	|
	|-RVA: 0x8583018 Offset: 0x8583018 VA: 0x8583018
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x8584560 Offset: 0x8584560 VA: 0x8584560
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.Insert
	|
	|-RVA: 0x8585A80 Offset: 0x8585A80 VA: 0x8585A80
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Insert
	|
	|-RVA: 0x8586FA0 Offset: 0x8586FA0 VA: 0x8586FA0
	|-ReadOnlyCollection<uint>.System.Collections.IList.Insert
	|
	|-RVA: 0x85884C0 Offset: 0x85884C0 VA: 0x85884C0
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x85899E0 Offset: 0x85899E0 VA: 0x85899E0
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Insert
	|
	|-RVA: 0x858AF40 Offset: 0x858AF40 VA: 0x858AF40
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x858C460 Offset: 0x858C460 VA: 0x858C460
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.Insert
	|
	|-RVA: 0x858DA10 Offset: 0x858DA10 VA: 0x858DA10
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x858EFD8 Offset: 0x858EFD8 VA: 0x858EFD8
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Insert
	|
	|-RVA: 0x8590520 Offset: 0x8590520 VA: 0x8590520
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.Insert
	|
	|-RVA: 0x859212C Offset: 0x859212C VA: 0x859212C
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.Insert
	|
	|-RVA: 0x8593674 Offset: 0x8593674 VA: 0x8593674
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Insert
	|
	|-RVA: 0x8594C84 Offset: 0x8594C84 VA: 0x8594C84
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Insert
	|
	|-RVA: 0x85961CC Offset: 0x85961CC VA: 0x85961CC
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x85977C4 Offset: 0x85977C4 VA: 0x85977C4
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x8598D0C Offset: 0x8598D0C VA: 0x8598D0C
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Insert
	|
	|-RVA: 0x859A254 Offset: 0x859A254 VA: 0x859A254
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Insert
	|
	|-RVA: 0x859B774 Offset: 0x859B774 VA: 0x859B774
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x859CD24 Offset: 0x859CD24 VA: 0x859CD24
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x859E3F4 Offset: 0x859E3F4 VA: 0x859E3F4
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.Insert
	|
	|-RVA: 0x859F9E4 Offset: 0x859F9E4 VA: 0x859F9E4
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A0F04 Offset: 0x85A0F04 VA: 0x85A0F04
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A2424 Offset: 0x85A2424 VA: 0x85A2424
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A3A14 Offset: 0x85A3A14 VA: 0x85A3A14
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A5004 Offset: 0x85A5004 VA: 0x85A5004
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A6564 Offset: 0x85A6564 VA: 0x85A6564
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A7B14 Offset: 0x85A7B14 VA: 0x85A7B14
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x85A9034 Offset: 0x85A9034 VA: 0x85A9034
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Insert
	|
	|-RVA: 0x85AA5E4 Offset: 0x85AA5E4 VA: 0x85AA5E4
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.Insert
	|
	|-RVA: 0x85ABBD4 Offset: 0x85ABBD4 VA: 0x85ABBD4
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB618 Offset: 0x84EB618 VA: 0x84EB618
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84ECC08 Offset: 0x84ECC08 VA: 0x84ECC08
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84EE1B8 Offset: 0x84EE1B8 VA: 0x84EE1B8
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84EF6D8 Offset: 0x84EF6D8 VA: 0x84EF6D8
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F0C88 Offset: 0x84F0C88 VA: 0x84F0C88
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F21A8 Offset: 0x84F21A8 VA: 0x84F21A8
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F36C8 Offset: 0x84F36C8 VA: 0x84F36C8
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F4BE8 Offset: 0x84F4BE8 VA: 0x84F4BE8
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F6130 Offset: 0x84F6130 VA: 0x84F6130
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F7650 Offset: 0x84F7650 VA: 0x84F7650
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84F8B98 Offset: 0x84F8B98 VA: 0x84F8B98
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84FA0E0 Offset: 0x84FA0E0 VA: 0x84FA0E0
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84FB628 Offset: 0x84FB628 VA: 0x84FB628
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84FCB70 Offset: 0x84FCB70 VA: 0x84FCB70
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84FE0B8 Offset: 0x84FE0B8 VA: 0x84FE0B8
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x84FF600 Offset: 0x84FF600 VA: 0x84FF600
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8500B48 Offset: 0x8500B48 VA: 0x8500B48
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8502068 Offset: 0x8502068 VA: 0x8502068
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8503588 Offset: 0x8503588 VA: 0x8503588
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8504AD0 Offset: 0x8504AD0 VA: 0x8504AD0
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8505FF0 Offset: 0x8505FF0 VA: 0x8505FF0
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x85075B8 Offset: 0x85075B8 VA: 0x85075B8
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8508BA8 Offset: 0x8508BA8 VA: 0x8508BA8
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x850A0C8 Offset: 0x850A0C8 VA: 0x850A0C8
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x850B630 Offset: 0x850B630 VA: 0x850B630
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.Remove
	|
	|-RVA: 0x850CBE0 Offset: 0x850CBE0 VA: 0x850CBE0
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.Remove
	|
	|-RVA: 0x850E100 Offset: 0x850E100 VA: 0x850E100
	|-ReadOnlyCollection<bool>.System.Collections.IList.Remove
	|
	|-RVA: 0x850F6F0 Offset: 0x850F6F0 VA: 0x850F6F0
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.Remove
	|
	|-RVA: 0x8510C10 Offset: 0x8510C10 VA: 0x8510C10
	|-ReadOnlyCollection<byte>.System.Collections.IList.Remove
	|
	|-RVA: 0x8512130 Offset: 0x8512130 VA: 0x8512130
	|-ReadOnlyCollection<char>.System.Collections.IList.Remove
	|
	|-RVA: 0x85136F8 Offset: 0x85136F8 VA: 0x85136F8
	|-ReadOnlyCollection<Color>.System.Collections.IList.Remove
	|
	|-RVA: 0x8555114 Offset: 0x8555114 VA: 0x8555114
	|-ReadOnlyCollection<Color32>.System.Collections.IList.Remove
	|
	|-RVA: 0x85567AC Offset: 0x85567AC VA: 0x85567AC
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.Remove
	|
	|-RVA: 0x8557CF4 Offset: 0x8557CF4 VA: 0x8557CF4
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.Remove
	|
	|-RVA: 0x85592E4 Offset: 0x85592E4 VA: 0x85592E4
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.Remove
	|
	|-RVA: 0x855A82C Offset: 0x855A82C VA: 0x855A82C
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.Remove
	|
	|-RVA: 0x855BD74 Offset: 0x855BD74 VA: 0x855BD74
	|-ReadOnlyCollection<double>.System.Collections.IList.Remove
	|
	|-RVA: 0x855D364 Offset: 0x855D364 VA: 0x855D364
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x855E8AC Offset: 0x855E8AC VA: 0x855E8AC
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.Remove
	|
	|-RVA: 0x855FE5C Offset: 0x855FE5C VA: 0x855FE5C
	|-ReadOnlyCollection<Frame>.System.Collections.IList.Remove
	|
	|-RVA: 0x856144C Offset: 0x856144C VA: 0x856144C
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.Remove
	|
	|-RVA: 0x856296C Offset: 0x856296C VA: 0x856296C
	|-ReadOnlyCollection<short>.System.Collections.IList.Remove
	|
	|-RVA: 0x8563E8C Offset: 0x8563E8C VA: 0x8563E8C
	|-ReadOnlyCollection<int>.System.Collections.IList.Remove
	|
	|-RVA: 0x85653AC Offset: 0x85653AC VA: 0x85653AC
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x85668CC Offset: 0x85668CC VA: 0x85668CC
	|-ReadOnlyCollection<long>.System.Collections.IList.Remove
	|
	|-RVA: 0x8567DEC Offset: 0x8567DEC VA: 0x8567DEC
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.Remove
	|
	|-RVA: 0x8569334 Offset: 0x8569334 VA: 0x8569334
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x856A924 Offset: 0x856A924 VA: 0x856A924
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x856BF14 Offset: 0x856BF14 VA: 0x856BF14
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.Remove
	|
	|-RVA: 0x856D414 Offset: 0x856D414 VA: 0x856D414
	|-ReadOnlyCollection<object>.System.Collections.IList.Remove
	|
	|-RVA: 0x856E95C Offset: 0x856E95C VA: 0x856E95C
	|-ReadOnlyCollection<Playable>.System.Collections.IList.Remove
	|
	|-RVA: 0x856FF0C Offset: 0x856FF0C VA: 0x856FF0C
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.Remove
	|
	|-RVA: 0x85714FC Offset: 0x85714FC VA: 0x85714FC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Remove
	|
	|-RVA: 0x8572AEC Offset: 0x8572AEC VA: 0x8572AEC
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.Remove
	|
	|-RVA: 0x85740B4 Offset: 0x85740B4 VA: 0x85740B4
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.Remove
	|
	|-RVA: 0x85756AC Offset: 0x85756AC VA: 0x85756AC
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.Remove
	|
	|-RVA: 0x8576CA4 Offset: 0x8576CA4 VA: 0x8576CA4
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.Remove
	|
	|-RVA: 0x857826C Offset: 0x857826C VA: 0x857826C
	|-ReadOnlyCollection<Rect>.System.Collections.IList.Remove
	|
	|-RVA: 0x857978C Offset: 0x857978C VA: 0x857978C
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.Remove
	|
	|-RVA: 0x857ACAC Offset: 0x857ACAC VA: 0x857ACAC
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.Remove
	|
	|-RVA: 0x857C1CC Offset: 0x857C1CC VA: 0x857C1CC
	|-ReadOnlyCollection<Scene>.System.Collections.IList.Remove
	|
	|-RVA: 0x857D714 Offset: 0x857D714 VA: 0x857D714
	|-ReadOnlyCollection<float>.System.Collections.IList.Remove
	|
	|-RVA: 0x857EDAC Offset: 0x857EDAC VA: 0x857EDAC
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.Remove
	|
	|-RVA: 0x858039C Offset: 0x858039C VA: 0x858039C
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.Remove
	|
	|-RVA: 0x858198C Offset: 0x858198C VA: 0x858198C
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.Remove
	|
	|-RVA: 0x8583024 Offset: 0x8583024 VA: 0x8583024
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x858456C Offset: 0x858456C VA: 0x858456C
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.Remove
	|
	|-RVA: 0x8585A8C Offset: 0x8585A8C VA: 0x8585A8C
	|-ReadOnlyCollection<ushort>.System.Collections.IList.Remove
	|
	|-RVA: 0x8586FAC Offset: 0x8586FAC VA: 0x8586FAC
	|-ReadOnlyCollection<uint>.System.Collections.IList.Remove
	|
	|-RVA: 0x85884CC Offset: 0x85884CC VA: 0x85884CC
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x85899EC Offset: 0x85899EC VA: 0x85899EC
	|-ReadOnlyCollection<ulong>.System.Collections.IList.Remove
	|
	|-RVA: 0x858AF4C Offset: 0x858AF4C VA: 0x858AF4C
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x858C46C Offset: 0x858C46C VA: 0x858C46C
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.Remove
	|
	|-RVA: 0x858DA1C Offset: 0x858DA1C VA: 0x858DA1C
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x858EFE4 Offset: 0x858EFE4 VA: 0x858EFE4
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.Remove
	|
	|-RVA: 0x859052C Offset: 0x859052C VA: 0x859052C
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.Remove
	|
	|-RVA: 0x8592138 Offset: 0x8592138 VA: 0x8592138
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.Remove
	|
	|-RVA: 0x8593680 Offset: 0x8593680 VA: 0x8593680
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Remove
	|
	|-RVA: 0x8594C90 Offset: 0x8594C90 VA: 0x8594C90
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Remove
	|
	|-RVA: 0x85961D8 Offset: 0x85961D8 VA: 0x85961D8
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x85977D0 Offset: 0x85977D0 VA: 0x85977D0
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x8598D18 Offset: 0x8598D18 VA: 0x8598D18
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Remove
	|
	|-RVA: 0x859A260 Offset: 0x859A260 VA: 0x859A260
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Remove
	|
	|-RVA: 0x859B780 Offset: 0x859B780 VA: 0x859B780
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x859CD30 Offset: 0x859CD30 VA: 0x859CD30
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x859E400 Offset: 0x859E400 VA: 0x859E400
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.Remove
	|
	|-RVA: 0x859F9F0 Offset: 0x859F9F0 VA: 0x859F9F0
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A0F10 Offset: 0x85A0F10 VA: 0x85A0F10
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A2430 Offset: 0x85A2430 VA: 0x85A2430
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A3A20 Offset: 0x85A3A20 VA: 0x85A3A20
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A5010 Offset: 0x85A5010 VA: 0x85A5010
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A6570 Offset: 0x85A6570 VA: 0x85A6570
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A7B20 Offset: 0x85A7B20 VA: 0x85A7B20
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x85A9040 Offset: 0x85A9040 VA: 0x85A9040
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Remove
	|
	|-RVA: 0x85AA5F0 Offset: 0x85AA5F0 VA: 0x85AA5F0
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.Remove
	|
	|-RVA: 0x85ABBE0 Offset: 0x85ABBE0 VA: 0x85ABBE0
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private void System.Collections.IList.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84EB624 Offset: 0x84EB624 VA: 0x84EB624
	|-ReadOnlyCollection<ArraySegment<byte>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84ECC14 Offset: 0x84ECC14 VA: 0x84ECC14
	|-ReadOnlyCollection<IntervalTree.Entry<object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84EE1C4 Offset: 0x84EE1C4 VA: 0x84EE1C4
	|-ReadOnlyCollection<KeyValuePair<Bounds, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84EF6E4 Offset: 0x84EF6E4 VA: 0x84EF6E4
	|-ReadOnlyCollection<KeyValuePair<byte, uint>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F0C94 Offset: 0x84F0C94 VA: 0x84F0C94
	|-ReadOnlyCollection<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F21B4 Offset: 0x84F21B4 VA: 0x84F21B4
	|-ReadOnlyCollection<KeyValuePair<int, bool>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F36D4 Offset: 0x84F36D4 VA: 0x84F36D4
	|-ReadOnlyCollection<KeyValuePair<int, short>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F4BF4 Offset: 0x84F4BF4 VA: 0x84F4BF4
	|-ReadOnlyCollection<KeyValuePair<int, int>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F613C Offset: 0x84F613C VA: 0x84F613C
	|-ReadOnlyCollection<KeyValuePair<int, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F765C Offset: 0x84F765C VA: 0x84F765C
	|-ReadOnlyCollection<KeyValuePair<int, uint>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84F8BA4 Offset: 0x84F8BA4 VA: 0x84F8BA4
	|-ReadOnlyCollection<KeyValuePair<long, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84FA0EC Offset: 0x84FA0EC VA: 0x84FA0EC
	|-ReadOnlyCollection<KeyValuePair<object, bool>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84FB634 Offset: 0x84FB634 VA: 0x84FB634
	|-ReadOnlyCollection<KeyValuePair<object, int>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84FCB7C Offset: 0x84FCB7C VA: 0x84FCB7C
	|-ReadOnlyCollection<KeyValuePair<object, long>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84FE0C4 Offset: 0x84FE0C4 VA: 0x84FE0C4
	|-ReadOnlyCollection<KeyValuePair<object, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x84FF60C Offset: 0x84FF60C VA: 0x84FF60C
	|-ReadOnlyCollection<KeyValuePair<ResourceID, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8500B54 Offset: 0x8500B54 VA: 0x8500B54
	|-ReadOnlyCollection<KeyValuePair<float, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8502074 Offset: 0x8502074 VA: 0x8502074
	|-ReadOnlyCollection<KeyValuePair<uint, bool>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8503594 Offset: 0x8503594 VA: 0x8503594
	|-ReadOnlyCollection<KeyValuePair<uint, int>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8504ADC Offset: 0x8504ADC VA: 0x8504ADC
	|-ReadOnlyCollection<KeyValuePair<uint, object>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8505FFC Offset: 0x8505FFC VA: 0x8505FFC
	|-ReadOnlyCollection<KeyValuePair<uint, uint>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85075C4 Offset: 0x85075C4 VA: 0x85075C4
	|-ReadOnlyCollection<KeyValuePair<Vector3, float>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8508BB4 Offset: 0x8508BB4 VA: 0x8508BB4
	|-ReadOnlyCollection<ValueTuple<object, object, float>>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x850A0D4 Offset: 0x850A0D4 VA: 0x850A0D4
	|-ReadOnlyCollection<AnimatorClipInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x850B63C Offset: 0x850B63C VA: 0x850B63C
	|-ReadOnlyCollection<AnimatorClipInfoEx>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x850CBEC Offset: 0x850CBEC VA: 0x850CBEC
	|-ReadOnlyCollection<BoneWeight>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x850E10C Offset: 0x850E10C VA: 0x850E10C
	|-ReadOnlyCollection<bool>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x850F6FC Offset: 0x850F6FC VA: 0x850F6FC
	|-ReadOnlyCollection<Bounds>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8510C1C Offset: 0x8510C1C VA: 0x8510C1C
	|-ReadOnlyCollection<byte>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x851213C Offset: 0x851213C VA: 0x851213C
	|-ReadOnlyCollection<char>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8513704 Offset: 0x8513704 VA: 0x8513704
	|-ReadOnlyCollection<Color>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8555120 Offset: 0x8555120 VA: 0x8555120
	|-ReadOnlyCollection<Color32>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85567B8 Offset: 0x85567B8 VA: 0x85567B8
	|-ReadOnlyCollection<CombineInstance>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8557D00 Offset: 0x8557D00 VA: 0x8557D00
	|-ReadOnlyCollection<ConstraintSource>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85592F0 Offset: 0x85592F0 VA: 0x85592F0
	|-ReadOnlyCollection<CustomAttributeNamedArgument>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x855A838 Offset: 0x855A838 VA: 0x855A838
	|-ReadOnlyCollection<CustomAttributeTypedArgument>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x855BD80 Offset: 0x855BD80 VA: 0x855BD80
	|-ReadOnlyCollection<double>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x855D370 Offset: 0x855D370 VA: 0x855D370
	|-ReadOnlyCollection<EntityInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x855E8B8 Offset: 0x855E8B8 VA: 0x855E8B8
	|-ReadOnlyCollection<FCoroutine>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x855FE68 Offset: 0x855FE68 VA: 0x855FE68
	|-ReadOnlyCollection<Frame>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8561458 Offset: 0x8561458 VA: 0x8561458
	|-ReadOnlyCollection<HMGPJFPFGNN>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8562978 Offset: 0x8562978 VA: 0x8562978
	|-ReadOnlyCollection<short>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8563E98 Offset: 0x8563E98 VA: 0x8563E98
	|-ReadOnlyCollection<int>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85653B8 Offset: 0x85653B8 VA: 0x85653B8
	|-ReadOnlyCollection<Int32Enum>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85668D8 Offset: 0x85668D8 VA: 0x85668D8
	|-ReadOnlyCollection<long>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8567DF8 Offset: 0x8567DF8 VA: 0x8567DF8
	|-ReadOnlyCollection<IntPtr>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8569340 Offset: 0x8569340 VA: 0x8569340
	|-ReadOnlyCollection<IntervalNode>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x856A930 Offset: 0x856A930 VA: 0x856A930
	|-ReadOnlyCollection<IntervalTreeNode>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x856BF20 Offset: 0x856BF20 VA: 0x856BF20
	|-ReadOnlyCollection<Matrix4x4>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x856D420 Offset: 0x856D420 VA: 0x856D420
	|-ReadOnlyCollection<object>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x856E968 Offset: 0x856E968 VA: 0x856E968
	|-ReadOnlyCollection<Playable>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x856FF18 Offset: 0x856FF18 VA: 0x856FF18
	|-ReadOnlyCollection<PlayableBinding>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8571508 Offset: 0x8571508 VA: 0x8571508
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8572AF8 Offset: 0x8572AF8 VA: 0x8572AF8
	|-ReadOnlyCollection<PropertyMetadata>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85740C0 Offset: 0x85740C0 VA: 0x85740C0
	|-ReadOnlyCollection<Quaternion>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85756B8 Offset: 0x85756B8 VA: 0x85756B8
	|-ReadOnlyCollection<RaycastHit>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8576CB0 Offset: 0x8576CB0 VA: 0x8576CB0
	|-ReadOnlyCollection<RaycastHit2D>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8578278 Offset: 0x8578278 VA: 0x8578278
	|-ReadOnlyCollection<Rect>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8579798 Offset: 0x8579798 VA: 0x8579798
	|-ReadOnlyCollection<ResourceID>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x857ACB8 Offset: 0x857ACB8 VA: 0x857ACB8
	|-ReadOnlyCollection<sbyte>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x857C1D8 Offset: 0x857C1D8 VA: 0x857C1D8
	|-ReadOnlyCollection<Scene>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x857D720 Offset: 0x857D720 VA: 0x857D720
	|-ReadOnlyCollection<float>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x857EDB8 Offset: 0x857EDB8 VA: 0x857EDB8
	|-ReadOnlyCollection<SphericalHarmonicsL2>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85803A8 Offset: 0x85803A8 VA: 0x85803A8
	|-ReadOnlyCollection<SubMeshDescriptor>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8581998 Offset: 0x8581998 VA: 0x8581998
	|-ReadOnlyCollection<UGCBytecodeInstruction>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8583030 Offset: 0x8583030 VA: 0x8583030
	|-ReadOnlyCollection<UIVertex>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8584578 Offset: 0x8584578 VA: 0x8584578
	|-ReadOnlyCollection<UInt128>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8585A98 Offset: 0x8585A98 VA: 0x8585A98
	|-ReadOnlyCollection<ushort>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8586FB8 Offset: 0x8586FB8 VA: 0x8586FB8
	|-ReadOnlyCollection<uint>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85884D8 Offset: 0x85884D8 VA: 0x85884D8
	|-ReadOnlyCollection<UInt32Enum>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85899F8 Offset: 0x85899F8 VA: 0x85899F8
	|-ReadOnlyCollection<ulong>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x858AF58 Offset: 0x858AF58 VA: 0x858AF58
	|-ReadOnlyCollection<Vector2>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x858C478 Offset: 0x858C478 VA: 0x858C478
	|-ReadOnlyCollection<Vector2Int>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x858DA28 Offset: 0x858DA28 VA: 0x858DA28
	|-ReadOnlyCollection<Vector3>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x858EFF0 Offset: 0x858EFF0 VA: 0x858EFF0
	|-ReadOnlyCollection<Vector4>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8590538 Offset: 0x8590538 VA: 0x8590538
	|-ReadOnlyCollection<VertexAttributeDescriptor>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8592144 Offset: 0x8592144 VA: 0x8592144
	|-ReadOnlyCollection<__Il2CppFullySharedGenericType>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859368C Offset: 0x859368C VA: 0x859368C
	|-ReadOnlyCollection<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8594C9C Offset: 0x8594C9C VA: 0x8594C9C
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85961E4 Offset: 0x85961E4 VA: 0x85961E4
	|-ReadOnlyCollection<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85977DC Offset: 0x85977DC VA: 0x85977DC
	|-ReadOnlyCollection<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x8598D24 Offset: 0x8598D24 VA: 0x8598D24
	|-ReadOnlyCollection<BeforeRenderHelper.OrderBlock>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859A26C Offset: 0x859A26C VA: 0x859A26C
	|-ReadOnlyCollection<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859B78C Offset: 0x859B78C VA: 0x859B78C
	|-ReadOnlyCollection<GrassSystem.GrassBufferInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859CD3C Offset: 0x859CD3C VA: 0x859CD3C
	|-ReadOnlyCollection<LightmapStorage.RendererInfo>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859E40C Offset: 0x859E40C VA: 0x859E40C
	|-ReadOnlyCollection<ParticleSystem.Particle>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x859F9FC Offset: 0x859F9FC VA: 0x859F9FC
	|-ReadOnlyCollection<Player.MHCOMBHKKMK>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A0F1C Offset: 0x85A0F1C VA: 0x85A0F1C
	|-ReadOnlyCollection<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A243C Offset: 0x85A243C VA: 0x85A243C
	|-ReadOnlyCollection<RegexCharClass.SingleRange>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A3A2C Offset: 0x85A3A2C VA: 0x85A3A2C
	|-ReadOnlyCollection<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A501C Offset: 0x85A501C VA: 0x85A501C
	|-ReadOnlyCollection<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A657C Offset: 0x85A657C VA: 0x85A657C
	|-ReadOnlyCollection<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A7B2C Offset: 0x85A7B2C VA: 0x85A7B2C
	|-ReadOnlyCollection<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85A904C Offset: 0x85A904C VA: 0x85A904C
	|-ReadOnlyCollection<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85AA5FC Offset: 0x85AA5FC VA: 0x85AA5FC
	|-ReadOnlyCollection<UIPanel.NativeDrawCallRange>.System.Collections.IList.RemoveAt
	|
	|-RVA: 0x85ABBEC Offset: 0x85ABBEC VA: 0x85ABBEC
	|-ReadOnlyCollection<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.RemoveAt
	*/
}
