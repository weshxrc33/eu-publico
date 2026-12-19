// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
public class List<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 41375
{

	// Fields
	private const int DefaultCapacity = 4;
	private T[] _items; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0
	private static readonly T[] s_emptyArray; // 0x0

	// Properties
	public int Capacity { get; set; }
	public int Count { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public T Item { get; set; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227680 Offset: 0x8227680 VA: 0x8227680
	|-List<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x822C018 Offset: 0x822C018 VA: 0x822C018
	|-List<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x8230C8C Offset: 0x8230C8C VA: 0x8230C8C
	|-List<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x8235718 Offset: 0x8235718 VA: 0x8235718
	|-List<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x8239F04 Offset: 0x8239F04 VA: 0x8239F04
	|-List<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x823E990 Offset: 0x823E990 VA: 0x823E990
	|-List<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x824317C Offset: 0x824317C VA: 0x824317C
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x8247968 Offset: 0x8247968 VA: 0x8247968
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x824C154 Offset: 0x824C154 VA: 0x824C154
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x8250B10 Offset: 0x8250B10 VA: 0x8250B10
	|-List<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x82552FC Offset: 0x82552FC VA: 0x82552FC
	|-List<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x8259CB8 Offset: 0x8259CB8 VA: 0x8259CB8
	|-List<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x825E650 Offset: 0x825E650 VA: 0x825E650
	|-List<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x8262FE8 Offset: 0x8262FE8 VA: 0x8262FE8
	|-List<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x8267980 Offset: 0x8267980 VA: 0x8267980
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x826C318 Offset: 0x826C318 VA: 0x826C318
	|-List<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x8270CD4 Offset: 0x8270CD4 VA: 0x8270CD4
	|-List<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x8275690 Offset: 0x8275690 VA: 0x8275690
	|-List<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x8279E7C Offset: 0x8279E7C VA: 0x8279E7C
	|-List<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x827E668 Offset: 0x827E668 VA: 0x827E668
	|-List<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8283024 Offset: 0x8283024 VA: 0x8283024
	|-List<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8287810 Offset: 0x8287810 VA: 0x8287810
	|-List<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x828C40C Offset: 0x828C40C VA: 0x828C40C
	|-List<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x829109C Offset: 0x829109C VA: 0x829109C
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x8295888 Offset: 0x8295888 VA: 0x8295888
	|-List<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x829A284 Offset: 0x829A284 VA: 0x829A284
	|-List<BoneWeight>..ctor
	|
	|-RVA: 0x829ECB0 Offset: 0x829ECB0 VA: 0x829ECB0
	|-List<bool>..ctor
	|
	|-RVA: 0x82A3488 Offset: 0x82A3488 VA: 0x82A3488
	|-List<Bounds>..ctor
	|
	|-RVA: 0x82A80BC Offset: 0x82A80BC VA: 0x82A80BC
	|-List<byte>..ctor
	|
	|-RVA: 0x82AC8A0 Offset: 0x82AC8A0 VA: 0x82AC8A0
	|-List<char>..ctor
	|
	|-RVA: 0x82B1084 Offset: 0x82B1084 VA: 0x82B1084
	|-List<Color>..ctor
	|
	|-RVA: 0x82B5C80 Offset: 0x82B5C80 VA: 0x82B5C80
	|-List<Color32>..ctor
	|
	|-RVA: 0x82BA480 Offset: 0x82BA480 VA: 0x82BA480
	|-List<CombineInstance>..ctor
	|
	|-RVA: 0x82BF53C Offset: 0x82BF53C VA: 0x82BF53C
	|-List<ConstraintSource>..ctor
	|
	|-RVA: 0x82C3ED4 Offset: 0x82C3ED4 VA: 0x82C3ED4
	|-List<double>..ctor
	|
	|-RVA: 0x82C8780 Offset: 0x82C8780 VA: 0x82C8780
	|-List<EntityInfo>..ctor
	|
	|-RVA: 0x82CD3F4 Offset: 0x82CD3F4 VA: 0x82CD3F4
	|-List<FCoroutine>..ctor
	|
	|-RVA: 0x82D1D8C Offset: 0x82D1D8C VA: 0x82D1D8C
	|-List<Frame>..ctor
	|
	|-RVA: 0x82D6810 Offset: 0x82D6810 VA: 0x82D6810
	|-List<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x82DB444 Offset: 0x82DB444 VA: 0x82DB444
	|-List<short>..ctor
	|
	|-RVA: 0x82DFC20 Offset: 0x82DFC20 VA: 0x82DFC20
	|-List<int>..ctor
	|
	|-RVA: 0x82E4408 Offset: 0x82E4408 VA: 0x82E4408
	|-List<Int32Enum>..ctor
	|
	|-RVA: 0x82E8BF0 Offset: 0x82E8BF0 VA: 0x82E8BF0
	|-List<long>..ctor
	|
	|-RVA: 0x82ED3D4 Offset: 0x82ED3D4 VA: 0x82ED3D4
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x82F1BB8 Offset: 0x82F1BB8 VA: 0x82F1BB8
	|-List<IntervalNode>..ctor
	|
	|-RVA: 0x82F6514 Offset: 0x82F6514 VA: 0x82F6514
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x82FB148 Offset: 0x82FB148 VA: 0x82FB148
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x82FFD90 Offset: 0x82FFD90 VA: 0x82FFD90
	|-List<object>..ctor
	|
	|-RVA: 0x8304610 Offset: 0x8304610 VA: 0x8304610
	|-List<Playable>..ctor
	|
	|-RVA: 0x8308F6C Offset: 0x8308F6C VA: 0x8308F6C
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x830D9F0 Offset: 0x830D9F0 VA: 0x830D9F0
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x8312680 Offset: 0x8312680 VA: 0x8312680
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x8317310 Offset: 0x8317310 VA: 0x8317310
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x831BF0C Offset: 0x831BF0C VA: 0x831BF0C
	|-List<RaycastHit>..ctor
	|
	|-RVA: 0x8320B88 Offset: 0x8320B88 VA: 0x8320B88
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x83257EC Offset: 0x83257EC VA: 0x83257EC
	|-List<Rect>..ctor
	|
	|-RVA: 0x832A3E8 Offset: 0x832A3E8 VA: 0x832A3E8
	|-List<ResourceID>..ctor
	|
	|-RVA: 0x832EBE8 Offset: 0x832EBE8 VA: 0x832EBE8
	|-List<sbyte>..ctor
	|
	|-RVA: 0x83333C4 Offset: 0x83333C4 VA: 0x83333C4
	|-List<Scene>..ctor
	|
	|-RVA: 0x8337BC4 Offset: 0x8337BC4 VA: 0x8337BC4
	|-List<float>..ctor
	|
	|-RVA: 0x833C470 Offset: 0x833C470 VA: 0x833C470
	|-List<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x834153C Offset: 0x834153C VA: 0x834153C
	|-List<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x83799F8 Offset: 0x83799F8 VA: 0x83799F8
	|-List<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x837E62C Offset: 0x837E62C VA: 0x837E62C
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x83836F8 Offset: 0x83836F8 VA: 0x83836F8
	|-List<UInt128>..ctor
	|
	|-RVA: 0x8388050 Offset: 0x8388050 VA: 0x8388050
	|-List<ushort>..ctor
	|
	|-RVA: 0x838C834 Offset: 0x838C834 VA: 0x838C834
	|-List<uint>..ctor
	|
	|-RVA: 0x839101C Offset: 0x839101C VA: 0x839101C
	|-List<UInt32Enum>..ctor
	|
	|-RVA: 0x8395804 Offset: 0x8395804 VA: 0x8395804
	|-List<ulong>..ctor
	|
	|-RVA: 0x8399FE8 Offset: 0x8399FE8 VA: 0x8399FE8
	|-List<Vector2>..ctor
	|
	|-RVA: 0x839E9A4 Offset: 0x839E9A4 VA: 0x839E9A4
	|-List<Vector2Int>..ctor
	|
	|-RVA: 0x83A3190 Offset: 0x83A3190 VA: 0x83A3190
	|-List<Vector3>..ctor
	|
	|-RVA: 0x83A7D54 Offset: 0x83A7D54 VA: 0x83A7D54
	|-List<Vector4>..ctor
	|
	|-RVA: 0x83AC950 Offset: 0x83AC950 VA: 0x83AC950
	|-List<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x83B12AC Offset: 0x83B12AC VA: 0x83B12AC
	|-List<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x83B8060 Offset: 0x83B8060 VA: 0x83B8060
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x83BCA1C Offset: 0x83BCA1C VA: 0x83BCA1C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x83C1828 Offset: 0x83C1828 VA: 0x83C1828
	|-List<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x83C6184 Offset: 0x83C6184 VA: 0x83C6184
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x83CADE8 Offset: 0x83CADE8 VA: 0x83CADE8
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x83CF7A4 Offset: 0x83CF7A4 VA: 0x83CF7A4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x83D413C Offset: 0x83D413C VA: 0x83D413C
	|-List<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x83D8928 Offset: 0x83D8928 VA: 0x83D8928
	|-List<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x83DD3AC Offset: 0x83DD3AC VA: 0x83DD3AC
	|-List<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x83E267C Offset: 0x83E267C VA: 0x83E267C
	|-List<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x83E731C Offset: 0x83E731C VA: 0x83E731C
	|-List<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x83EBB1C Offset: 0x83EBB1C VA: 0x83EBB1C
	|-List<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x83F0310 Offset: 0x83F0310 VA: 0x83F0310
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x83F4FA8 Offset: 0x83F4FA8 VA: 0x83F4FA8
	|-List<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x83F9C38 Offset: 0x83F9C38 VA: 0x83F9C38
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x83FE5F4 Offset: 0x83FE5F4 VA: 0x83FE5F4
	|-List<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x8403078 Offset: 0x8403078 VA: 0x8403078
	|-List<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x8407864 Offset: 0x8407864 VA: 0x8407864
	|-List<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x840C2E8 Offset: 0x840C2E8 VA: 0x840C2E8
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227760 Offset: 0x8227760 VA: 0x8227760
	|-List<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x822C0F8 Offset: 0x822C0F8 VA: 0x822C0F8
	|-List<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x8230D6C Offset: 0x8230D6C VA: 0x8230D6C
	|-List<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x82357F8 Offset: 0x82357F8 VA: 0x82357F8
	|-List<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x8239FE4 Offset: 0x8239FE4 VA: 0x8239FE4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x823EA70 Offset: 0x823EA70 VA: 0x823EA70
	|-List<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x824325C Offset: 0x824325C VA: 0x824325C
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x8247A48 Offset: 0x8247A48 VA: 0x8247A48
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x824C234 Offset: 0x824C234 VA: 0x824C234
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x8250BF0 Offset: 0x8250BF0 VA: 0x8250BF0
	|-List<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x82553DC Offset: 0x82553DC VA: 0x82553DC
	|-List<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x8259D98 Offset: 0x8259D98 VA: 0x8259D98
	|-List<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x825E730 Offset: 0x825E730 VA: 0x825E730
	|-List<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x82630C8 Offset: 0x82630C8 VA: 0x82630C8
	|-List<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x8267A60 Offset: 0x8267A60 VA: 0x8267A60
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x826C3F8 Offset: 0x826C3F8 VA: 0x826C3F8
	|-List<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x8270DB4 Offset: 0x8270DB4 VA: 0x8270DB4
	|-List<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x8275770 Offset: 0x8275770 VA: 0x8275770
	|-List<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x8279F5C Offset: 0x8279F5C VA: 0x8279F5C
	|-List<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x827E748 Offset: 0x827E748 VA: 0x827E748
	|-List<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8283104 Offset: 0x8283104 VA: 0x8283104
	|-List<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x82878F0 Offset: 0x82878F0 VA: 0x82878F0
	|-List<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x828C4EC Offset: 0x828C4EC VA: 0x828C4EC
	|-List<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x829117C Offset: 0x829117C VA: 0x829117C
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x8295968 Offset: 0x8295968 VA: 0x8295968
	|-List<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x829A364 Offset: 0x829A364 VA: 0x829A364
	|-List<BoneWeight>..ctor
	|
	|-RVA: 0x829ED90 Offset: 0x829ED90 VA: 0x829ED90
	|-List<bool>..ctor
	|
	|-RVA: 0x82A3568 Offset: 0x82A3568 VA: 0x82A3568
	|-List<Bounds>..ctor
	|
	|-RVA: 0x82A819C Offset: 0x82A819C VA: 0x82A819C
	|-List<byte>..ctor
	|
	|-RVA: 0x82AC980 Offset: 0x82AC980 VA: 0x82AC980
	|-List<char>..ctor
	|
	|-RVA: 0x82B1164 Offset: 0x82B1164 VA: 0x82B1164
	|-List<Color>..ctor
	|
	|-RVA: 0x82B5D60 Offset: 0x82B5D60 VA: 0x82B5D60
	|-List<Color32>..ctor
	|
	|-RVA: 0x82BA560 Offset: 0x82BA560 VA: 0x82BA560
	|-List<CombineInstance>..ctor
	|
	|-RVA: 0x82BF61C Offset: 0x82BF61C VA: 0x82BF61C
	|-List<ConstraintSource>..ctor
	|
	|-RVA: 0x82C3FB4 Offset: 0x82C3FB4 VA: 0x82C3FB4
	|-List<double>..ctor
	|
	|-RVA: 0x82C8860 Offset: 0x82C8860 VA: 0x82C8860
	|-List<EntityInfo>..ctor
	|
	|-RVA: 0x82CD4D4 Offset: 0x82CD4D4 VA: 0x82CD4D4
	|-List<FCoroutine>..ctor
	|
	|-RVA: 0x82D1E6C Offset: 0x82D1E6C VA: 0x82D1E6C
	|-List<Frame>..ctor
	|
	|-RVA: 0x82D68F0 Offset: 0x82D68F0 VA: 0x82D68F0
	|-List<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x82DB524 Offset: 0x82DB524 VA: 0x82DB524
	|-List<short>..ctor
	|
	|-RVA: 0x82DFD00 Offset: 0x82DFD00 VA: 0x82DFD00
	|-List<int>..ctor
	|
	|-RVA: 0x82E44E8 Offset: 0x82E44E8 VA: 0x82E44E8
	|-List<Int32Enum>..ctor
	|
	|-RVA: 0x82E8CD0 Offset: 0x82E8CD0 VA: 0x82E8CD0
	|-List<long>..ctor
	|
	|-RVA: 0x82ED4B4 Offset: 0x82ED4B4 VA: 0x82ED4B4
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x82F1C98 Offset: 0x82F1C98 VA: 0x82F1C98
	|-List<IntervalNode>..ctor
	|
	|-RVA: 0x82F65F4 Offset: 0x82F65F4 VA: 0x82F65F4
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x82FB228 Offset: 0x82FB228 VA: 0x82FB228
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x82FFE70 Offset: 0x82FFE70 VA: 0x82FFE70
	|-List<object>..ctor
	|
	|-RVA: 0x83046F0 Offset: 0x83046F0 VA: 0x83046F0
	|-List<Playable>..ctor
	|
	|-RVA: 0x830904C Offset: 0x830904C VA: 0x830904C
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x830DAD0 Offset: 0x830DAD0 VA: 0x830DAD0
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x8312760 Offset: 0x8312760 VA: 0x8312760
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x83173F0 Offset: 0x83173F0 VA: 0x83173F0
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x831BFEC Offset: 0x831BFEC VA: 0x831BFEC
	|-List<RaycastHit>..ctor
	|
	|-RVA: 0x8320C68 Offset: 0x8320C68 VA: 0x8320C68
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x83258CC Offset: 0x83258CC VA: 0x83258CC
	|-List<Rect>..ctor
	|
	|-RVA: 0x832A4C8 Offset: 0x832A4C8 VA: 0x832A4C8
	|-List<ResourceID>..ctor
	|
	|-RVA: 0x832ECC8 Offset: 0x832ECC8 VA: 0x832ECC8
	|-List<sbyte>..ctor
	|
	|-RVA: 0x83334A4 Offset: 0x83334A4 VA: 0x83334A4
	|-List<Scene>..ctor
	|
	|-RVA: 0x8337CA4 Offset: 0x8337CA4 VA: 0x8337CA4
	|-List<float>..ctor
	|
	|-RVA: 0x833C550 Offset: 0x833C550 VA: 0x833C550
	|-List<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x834161C Offset: 0x834161C VA: 0x834161C
	|-List<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x8379AD8 Offset: 0x8379AD8 VA: 0x8379AD8
	|-List<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x837E70C Offset: 0x837E70C VA: 0x837E70C
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x83837D8 Offset: 0x83837D8 VA: 0x83837D8
	|-List<UInt128>..ctor
	|
	|-RVA: 0x8388130 Offset: 0x8388130 VA: 0x8388130
	|-List<ushort>..ctor
	|
	|-RVA: 0x838C914 Offset: 0x838C914 VA: 0x838C914
	|-List<uint>..ctor
	|
	|-RVA: 0x83910FC Offset: 0x83910FC VA: 0x83910FC
	|-List<UInt32Enum>..ctor
	|
	|-RVA: 0x83958E4 Offset: 0x83958E4 VA: 0x83958E4
	|-List<ulong>..ctor
	|
	|-RVA: 0x839A0C8 Offset: 0x839A0C8 VA: 0x839A0C8
	|-List<Vector2>..ctor
	|
	|-RVA: 0x839EA84 Offset: 0x839EA84 VA: 0x839EA84
	|-List<Vector2Int>..ctor
	|
	|-RVA: 0x83A3270 Offset: 0x83A3270 VA: 0x83A3270
	|-List<Vector3>..ctor
	|
	|-RVA: 0x83A7E34 Offset: 0x83A7E34 VA: 0x83A7E34
	|-List<Vector4>..ctor
	|
	|-RVA: 0x83ACA30 Offset: 0x83ACA30 VA: 0x83ACA30
	|-List<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x83B138C Offset: 0x83B138C VA: 0x83B138C
	|-List<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x83B8140 Offset: 0x83B8140 VA: 0x83B8140
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x83BCAFC Offset: 0x83BCAFC VA: 0x83BCAFC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x83C1908 Offset: 0x83C1908 VA: 0x83C1908
	|-List<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x83C6264 Offset: 0x83C6264 VA: 0x83C6264
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x83CAEC8 Offset: 0x83CAEC8 VA: 0x83CAEC8
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x83CF884 Offset: 0x83CF884 VA: 0x83CF884
	|-List<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x83D421C Offset: 0x83D421C VA: 0x83D421C
	|-List<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x83D8A08 Offset: 0x83D8A08 VA: 0x83D8A08
	|-List<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x83DD48C Offset: 0x83DD48C VA: 0x83DD48C
	|-List<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x83E275C Offset: 0x83E275C VA: 0x83E275C
	|-List<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x83E73FC Offset: 0x83E73FC VA: 0x83E73FC
	|-List<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x83EBBFC Offset: 0x83EBBFC VA: 0x83EBBFC
	|-List<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x83F03F0 Offset: 0x83F03F0 VA: 0x83F03F0
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x83F5088 Offset: 0x83F5088 VA: 0x83F5088
	|-List<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x83F9D18 Offset: 0x83F9D18 VA: 0x83F9D18
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x83FE6D4 Offset: 0x83FE6D4 VA: 0x83FE6D4
	|-List<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x8403158 Offset: 0x8403158 VA: 0x8403158
	|-List<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x8407944 Offset: 0x8407944 VA: 0x8407944
	|-List<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x840C3C8 Offset: 0x840C3C8 VA: 0x840C3C8
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82278B0 Offset: 0x82278B0 VA: 0x82278B0
	|-List<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x822C248 Offset: 0x822C248 VA: 0x822C248
	|-List<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x8230EBC Offset: 0x8230EBC VA: 0x8230EBC
	|-List<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x8235948 Offset: 0x8235948 VA: 0x8235948
	|-List<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x823A134 Offset: 0x823A134 VA: 0x823A134
	|-List<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x823EBC0 Offset: 0x823EBC0 VA: 0x823EBC0
	|-List<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x82433AC Offset: 0x82433AC VA: 0x82433AC
	|-List<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x8247B98 Offset: 0x8247B98 VA: 0x8247B98
	|-List<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x824C384 Offset: 0x824C384 VA: 0x824C384
	|-List<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x8250D40 Offset: 0x8250D40 VA: 0x8250D40
	|-List<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x825552C Offset: 0x825552C VA: 0x825552C
	|-List<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x8259EE8 Offset: 0x8259EE8 VA: 0x8259EE8
	|-List<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x825E880 Offset: 0x825E880 VA: 0x825E880
	|-List<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x8263218 Offset: 0x8263218 VA: 0x8263218
	|-List<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x8267BB0 Offset: 0x8267BB0 VA: 0x8267BB0
	|-List<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x826C548 Offset: 0x826C548 VA: 0x826C548
	|-List<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x8270F04 Offset: 0x8270F04 VA: 0x8270F04
	|-List<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x82758C0 Offset: 0x82758C0 VA: 0x82758C0
	|-List<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x827A0AC Offset: 0x827A0AC VA: 0x827A0AC
	|-List<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x827E898 Offset: 0x827E898 VA: 0x827E898
	|-List<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x8283254 Offset: 0x8283254 VA: 0x8283254
	|-List<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x8287A40 Offset: 0x8287A40 VA: 0x8287A40
	|-List<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x828C63C Offset: 0x828C63C VA: 0x828C63C
	|-List<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x82912CC Offset: 0x82912CC VA: 0x82912CC
	|-List<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x8295AB8 Offset: 0x8295AB8 VA: 0x8295AB8
	|-List<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x829A4B4 Offset: 0x829A4B4 VA: 0x829A4B4
	|-List<BoneWeight>..ctor
	|
	|-RVA: 0x829EEE0 Offset: 0x829EEE0 VA: 0x829EEE0
	|-List<bool>..ctor
	|
	|-RVA: 0x82A36B8 Offset: 0x82A36B8 VA: 0x82A36B8
	|-List<Bounds>..ctor
	|
	|-RVA: 0x82A82EC Offset: 0x82A82EC VA: 0x82A82EC
	|-List<byte>..ctor
	|
	|-RVA: 0x82ACAD0 Offset: 0x82ACAD0 VA: 0x82ACAD0
	|-List<char>..ctor
	|
	|-RVA: 0x82B12B4 Offset: 0x82B12B4 VA: 0x82B12B4
	|-List<Color>..ctor
	|
	|-RVA: 0x82B5EB0 Offset: 0x82B5EB0 VA: 0x82B5EB0
	|-List<Color32>..ctor
	|
	|-RVA: 0x82BA6B0 Offset: 0x82BA6B0 VA: 0x82BA6B0
	|-List<CombineInstance>..ctor
	|
	|-RVA: 0x82BF76C Offset: 0x82BF76C VA: 0x82BF76C
	|-List<ConstraintSource>..ctor
	|
	|-RVA: 0x82C4104 Offset: 0x82C4104 VA: 0x82C4104
	|-List<double>..ctor
	|
	|-RVA: 0x82C89B0 Offset: 0x82C89B0 VA: 0x82C89B0
	|-List<EntityInfo>..ctor
	|
	|-RVA: 0x82CD624 Offset: 0x82CD624 VA: 0x82CD624
	|-List<FCoroutine>..ctor
	|
	|-RVA: 0x82D1FBC Offset: 0x82D1FBC VA: 0x82D1FBC
	|-List<Frame>..ctor
	|
	|-RVA: 0x82D6A40 Offset: 0x82D6A40 VA: 0x82D6A40
	|-List<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x82DB674 Offset: 0x82DB674 VA: 0x82DB674
	|-List<short>..ctor
	|
	|-RVA: 0x82DFE50 Offset: 0x82DFE50 VA: 0x82DFE50
	|-List<int>..ctor
	|
	|-RVA: 0x82E4638 Offset: 0x82E4638 VA: 0x82E4638
	|-List<Int32Enum>..ctor
	|
	|-RVA: 0x82E8E20 Offset: 0x82E8E20 VA: 0x82E8E20
	|-List<long>..ctor
	|
	|-RVA: 0x82ED604 Offset: 0x82ED604 VA: 0x82ED604
	|-List<IntPtr>..ctor
	|
	|-RVA: 0x82F1DE8 Offset: 0x82F1DE8 VA: 0x82F1DE8
	|-List<IntervalNode>..ctor
	|
	|-RVA: 0x82F6744 Offset: 0x82F6744 VA: 0x82F6744
	|-List<IntervalTreeNode>..ctor
	|
	|-RVA: 0x82FB378 Offset: 0x82FB378 VA: 0x82FB378
	|-List<Matrix4x4>..ctor
	|
	|-RVA: 0x82FFFC0 Offset: 0x82FFFC0 VA: 0x82FFFC0
	|-List<object>..ctor
	|
	|-RVA: 0x8304840 Offset: 0x8304840 VA: 0x8304840
	|-List<Playable>..ctor
	|
	|-RVA: 0x830919C Offset: 0x830919C VA: 0x830919C
	|-List<PlayableBinding>..ctor
	|
	|-RVA: 0x830DC20 Offset: 0x830DC20 VA: 0x830DC20
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x83128B0 Offset: 0x83128B0 VA: 0x83128B0
	|-List<PropertyMetadata>..ctor
	|
	|-RVA: 0x8317540 Offset: 0x8317540 VA: 0x8317540
	|-List<Quaternion>..ctor
	|
	|-RVA: 0x831C13C Offset: 0x831C13C VA: 0x831C13C
	|-List<RaycastHit>..ctor
	|
	|-RVA: 0x8320DB8 Offset: 0x8320DB8 VA: 0x8320DB8
	|-List<RaycastHit2D>..ctor
	|
	|-RVA: 0x8325A1C Offset: 0x8325A1C VA: 0x8325A1C
	|-List<Rect>..ctor
	|
	|-RVA: 0x832A618 Offset: 0x832A618 VA: 0x832A618
	|-List<ResourceID>..ctor
	|
	|-RVA: 0x832EE18 Offset: 0x832EE18 VA: 0x832EE18
	|-List<sbyte>..ctor
	|
	|-RVA: 0x83335F4 Offset: 0x83335F4 VA: 0x83335F4
	|-List<Scene>..ctor
	|
	|-RVA: 0x8337DF4 Offset: 0x8337DF4 VA: 0x8337DF4
	|-List<float>..ctor
	|
	|-RVA: 0x833C6A0 Offset: 0x833C6A0 VA: 0x833C6A0
	|-List<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x834176C Offset: 0x834176C VA: 0x834176C
	|-List<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x8379C28 Offset: 0x8379C28 VA: 0x8379C28
	|-List<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x837E85C Offset: 0x837E85C VA: 0x837E85C
	|-List<UIVertex>..ctor
	|
	|-RVA: 0x8383928 Offset: 0x8383928 VA: 0x8383928
	|-List<UInt128>..ctor
	|
	|-RVA: 0x8388280 Offset: 0x8388280 VA: 0x8388280
	|-List<ushort>..ctor
	|
	|-RVA: 0x838CA64 Offset: 0x838CA64 VA: 0x838CA64
	|-List<uint>..ctor
	|
	|-RVA: 0x839124C Offset: 0x839124C VA: 0x839124C
	|-List<UInt32Enum>..ctor
	|
	|-RVA: 0x8395A34 Offset: 0x8395A34 VA: 0x8395A34
	|-List<ulong>..ctor
	|
	|-RVA: 0x839A218 Offset: 0x839A218 VA: 0x839A218
	|-List<Vector2>..ctor
	|
	|-RVA: 0x839EBD4 Offset: 0x839EBD4 VA: 0x839EBD4
	|-List<Vector2Int>..ctor
	|
	|-RVA: 0x83A33C0 Offset: 0x83A33C0 VA: 0x83A33C0
	|-List<Vector3>..ctor
	|
	|-RVA: 0x83A7F84 Offset: 0x83A7F84 VA: 0x83A7F84
	|-List<Vector4>..ctor
	|
	|-RVA: 0x83ACB80 Offset: 0x83ACB80 VA: 0x83ACB80
	|-List<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x83B14DC Offset: 0x83B14DC VA: 0x83B14DC
	|-List<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x83B8290 Offset: 0x83B8290 VA: 0x83B8290
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x83BCC4C Offset: 0x83BCC4C VA: 0x83BCC4C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x83C1A58 Offset: 0x83C1A58 VA: 0x83C1A58
	|-List<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x83C63B4 Offset: 0x83C63B4 VA: 0x83C63B4
	|-List<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x83CB018 Offset: 0x83CB018 VA: 0x83CB018
	|-List<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x83CF9D4 Offset: 0x83CF9D4 VA: 0x83CF9D4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x83D436C Offset: 0x83D436C VA: 0x83D436C
	|-List<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x83D8B58 Offset: 0x83D8B58 VA: 0x83D8B58
	|-List<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x83DD5DC Offset: 0x83DD5DC VA: 0x83DD5DC
	|-List<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x83E28AC Offset: 0x83E28AC VA: 0x83E28AC
	|-List<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x83E754C Offset: 0x83E754C VA: 0x83E754C
	|-List<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x83EBD4C Offset: 0x83EBD4C VA: 0x83EBD4C
	|-List<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x83F0540 Offset: 0x83F0540 VA: 0x83F0540
	|-List<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x83F51D8 Offset: 0x83F51D8 VA: 0x83F51D8
	|-List<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x83F9E68 Offset: 0x83F9E68 VA: 0x83F9E68
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x83FE824 Offset: 0x83FE824 VA: 0x83FE824
	|-List<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x84032A8 Offset: 0x84032A8 VA: 0x84032A8
	|-List<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x8407A94 Offset: 0x8407A94 VA: 0x8407A94
	|-List<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x840C518 Offset: 0x840C518 VA: 0x840C518
	|-List<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227D0C Offset: 0x8227D0C VA: 0x8227D0C
	|-List<ArraySegment<byte>>.get_Capacity
	|
	|-RVA: 0x822C6A4 Offset: 0x822C6A4 VA: 0x822C6A4
	|-List<IntervalTree.Entry<object>>.get_Capacity
	|
	|-RVA: 0x8231318 Offset: 0x8231318 VA: 0x8231318
	|-List<KeyValuePair<Bounds, object>>.get_Capacity
	|
	|-RVA: 0x8235DA4 Offset: 0x8235DA4 VA: 0x8235DA4
	|-List<KeyValuePair<byte, uint>>.get_Capacity
	|
	|-RVA: 0x823A590 Offset: 0x823A590 VA: 0x823A590
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.get_Capacity
	|
	|-RVA: 0x823F01C Offset: 0x823F01C VA: 0x823F01C
	|-List<KeyValuePair<int, bool>>.get_Capacity
	|
	|-RVA: 0x8243808 Offset: 0x8243808 VA: 0x8243808
	|-List<KeyValuePair<int, short>>.get_Capacity
	|
	|-RVA: 0x8247FF4 Offset: 0x8247FF4 VA: 0x8247FF4
	|-List<KeyValuePair<int, int>>.get_Capacity
	|
	|-RVA: 0x824C7E0 Offset: 0x824C7E0 VA: 0x824C7E0
	|-List<KeyValuePair<int, object>>.get_Capacity
	|
	|-RVA: 0x825119C Offset: 0x825119C VA: 0x825119C
	|-List<KeyValuePair<int, uint>>.get_Capacity
	|
	|-RVA: 0x8255988 Offset: 0x8255988 VA: 0x8255988
	|-List<KeyValuePair<long, object>>.get_Capacity
	|
	|-RVA: 0x825A344 Offset: 0x825A344 VA: 0x825A344
	|-List<KeyValuePair<object, bool>>.get_Capacity
	|
	|-RVA: 0x825ECDC Offset: 0x825ECDC VA: 0x825ECDC
	|-List<KeyValuePair<object, int>>.get_Capacity
	|
	|-RVA: 0x8263674 Offset: 0x8263674 VA: 0x8263674
	|-List<KeyValuePair<object, long>>.get_Capacity
	|
	|-RVA: 0x826800C Offset: 0x826800C VA: 0x826800C
	|-List<KeyValuePair<object, object>>.get_Capacity
	|
	|-RVA: 0x826C9A4 Offset: 0x826C9A4 VA: 0x826C9A4
	|-List<KeyValuePair<ResourceID, object>>.get_Capacity
	|
	|-RVA: 0x8271360 Offset: 0x8271360 VA: 0x8271360
	|-List<KeyValuePair<float, object>>.get_Capacity
	|
	|-RVA: 0x8275D1C Offset: 0x8275D1C VA: 0x8275D1C
	|-List<KeyValuePair<uint, bool>>.get_Capacity
	|
	|-RVA: 0x827A508 Offset: 0x827A508 VA: 0x827A508
	|-List<KeyValuePair<uint, int>>.get_Capacity
	|
	|-RVA: 0x827ECF4 Offset: 0x827ECF4 VA: 0x827ECF4
	|-List<KeyValuePair<uint, object>>.get_Capacity
	|
	|-RVA: 0x82836B0 Offset: 0x82836B0 VA: 0x82836B0
	|-List<KeyValuePair<uint, uint>>.get_Capacity
	|
	|-RVA: 0x8287E9C Offset: 0x8287E9C VA: 0x8287E9C
	|-List<KeyValuePair<Vector3, float>>.get_Capacity
	|
	|-RVA: 0x828CA98 Offset: 0x828CA98 VA: 0x828CA98
	|-List<ValueTuple<object, object, float>>.get_Capacity
	|
	|-RVA: 0x8291728 Offset: 0x8291728 VA: 0x8291728
	|-List<AnimatorClipInfo>.get_Capacity
	|
	|-RVA: 0x8295F14 Offset: 0x8295F14 VA: 0x8295F14
	|-List<AnimatorClipInfoEx>.get_Capacity
	|
	|-RVA: 0x829A910 Offset: 0x829A910 VA: 0x829A910
	|-List<BoneWeight>.get_Capacity
	|
	|-RVA: 0x829F33C Offset: 0x829F33C VA: 0x829F33C
	|-List<bool>.get_Capacity
	|
	|-RVA: 0x82A3B14 Offset: 0x82A3B14 VA: 0x82A3B14
	|-List<Bounds>.get_Capacity
	|
	|-RVA: 0x82A8748 Offset: 0x82A8748 VA: 0x82A8748
	|-List<byte>.get_Capacity
	|
	|-RVA: 0x82ACF2C Offset: 0x82ACF2C VA: 0x82ACF2C
	|-List<char>.get_Capacity
	|
	|-RVA: 0x82B1710 Offset: 0x82B1710 VA: 0x82B1710
	|-List<Color>.get_Capacity
	|
	|-RVA: 0x82B630C Offset: 0x82B630C VA: 0x82B630C
	|-List<Color32>.get_Capacity
	|
	|-RVA: 0x82BAB0C Offset: 0x82BAB0C VA: 0x82BAB0C
	|-List<CombineInstance>.get_Capacity
	|
	|-RVA: 0x82BFBC8 Offset: 0x82BFBC8 VA: 0x82BFBC8
	|-List<ConstraintSource>.get_Capacity
	|
	|-RVA: 0x82C4560 Offset: 0x82C4560 VA: 0x82C4560
	|-List<double>.get_Capacity
	|
	|-RVA: 0x82C8E0C Offset: 0x82C8E0C VA: 0x82C8E0C
	|-List<EntityInfo>.get_Capacity
	|
	|-RVA: 0x82CDA80 Offset: 0x82CDA80 VA: 0x82CDA80
	|-List<FCoroutine>.get_Capacity
	|
	|-RVA: 0x82D2418 Offset: 0x82D2418 VA: 0x82D2418
	|-List<Frame>.get_Capacity
	|
	|-RVA: 0x82D6E9C Offset: 0x82D6E9C VA: 0x82D6E9C
	|-List<HMGPJFPFGNN>.get_Capacity
	|
	|-RVA: 0x82DBAD0 Offset: 0x82DBAD0 VA: 0x82DBAD0
	|-List<short>.get_Capacity
	|
	|-RVA: 0x82E02AC Offset: 0x82E02AC VA: 0x82E02AC
	|-List<int>.get_Capacity
	|
	|-RVA: 0x82E4A94 Offset: 0x82E4A94 VA: 0x82E4A94
	|-List<Int32Enum>.get_Capacity
	|
	|-RVA: 0x82E927C Offset: 0x82E927C VA: 0x82E927C
	|-List<long>.get_Capacity
	|
	|-RVA: 0x82EDA60 Offset: 0x82EDA60 VA: 0x82EDA60
	|-List<IntPtr>.get_Capacity
	|
	|-RVA: 0x82F2244 Offset: 0x82F2244 VA: 0x82F2244
	|-List<IntervalNode>.get_Capacity
	|
	|-RVA: 0x82F6BA0 Offset: 0x82F6BA0 VA: 0x82F6BA0
	|-List<IntervalTreeNode>.get_Capacity
	|
	|-RVA: 0x82FB7D4 Offset: 0x82FB7D4 VA: 0x82FB7D4
	|-List<Matrix4x4>.get_Capacity
	|
	|-RVA: 0x830041C Offset: 0x830041C VA: 0x830041C
	|-List<object>.get_Capacity
	|
	|-RVA: 0x8304C9C Offset: 0x8304C9C VA: 0x8304C9C
	|-List<Playable>.get_Capacity
	|
	|-RVA: 0x83095F8 Offset: 0x83095F8 VA: 0x83095F8
	|-List<PlayableBinding>.get_Capacity
	|
	|-RVA: 0x830E07C Offset: 0x830E07C VA: 0x830E07C
	|-List<PropertyMetadata>.get_Capacity
	|
	|-RVA: 0x8312D0C Offset: 0x8312D0C VA: 0x8312D0C
	|-List<PropertyMetadata>.get_Capacity
	|
	|-RVA: 0x831799C Offset: 0x831799C VA: 0x831799C
	|-List<Quaternion>.get_Capacity
	|
	|-RVA: 0x831C598 Offset: 0x831C598 VA: 0x831C598
	|-List<RaycastHit>.get_Capacity
	|
	|-RVA: 0x8321214 Offset: 0x8321214 VA: 0x8321214
	|-List<RaycastHit2D>.get_Capacity
	|
	|-RVA: 0x8325E78 Offset: 0x8325E78 VA: 0x8325E78
	|-List<Rect>.get_Capacity
	|
	|-RVA: 0x832AA74 Offset: 0x832AA74 VA: 0x832AA74
	|-List<ResourceID>.get_Capacity
	|
	|-RVA: 0x832F274 Offset: 0x832F274 VA: 0x832F274
	|-List<sbyte>.get_Capacity
	|
	|-RVA: 0x8333A50 Offset: 0x8333A50 VA: 0x8333A50
	|-List<Scene>.get_Capacity
	|
	|-RVA: 0x8338250 Offset: 0x8338250 VA: 0x8338250
	|-List<float>.get_Capacity
	|
	|-RVA: 0x833CAFC Offset: 0x833CAFC VA: 0x833CAFC
	|-List<SphericalHarmonicsL2>.get_Capacity
	|
	|-RVA: 0x8341BC8 Offset: 0x8341BC8 VA: 0x8341BC8
	|-List<SubMeshDescriptor>.get_Capacity
	|
	|-RVA: 0x837A084 Offset: 0x837A084 VA: 0x837A084
	|-List<UGCBytecodeInstruction>.get_Capacity
	|
	|-RVA: 0x837ECB8 Offset: 0x837ECB8 VA: 0x837ECB8
	|-List<UIVertex>.get_Capacity
	|
	|-RVA: 0x8383D84 Offset: 0x8383D84 VA: 0x8383D84
	|-List<UInt128>.get_Capacity
	|
	|-RVA: 0x83886DC Offset: 0x83886DC VA: 0x83886DC
	|-List<ushort>.get_Capacity
	|
	|-RVA: 0x838CEC0 Offset: 0x838CEC0 VA: 0x838CEC0
	|-List<uint>.get_Capacity
	|
	|-RVA: 0x83916A8 Offset: 0x83916A8 VA: 0x83916A8
	|-List<UInt32Enum>.get_Capacity
	|
	|-RVA: 0x8395E90 Offset: 0x8395E90 VA: 0x8395E90
	|-List<ulong>.get_Capacity
	|
	|-RVA: 0x839A674 Offset: 0x839A674 VA: 0x839A674
	|-List<Vector2>.get_Capacity
	|
	|-RVA: 0x839F030 Offset: 0x839F030 VA: 0x839F030
	|-List<Vector2Int>.get_Capacity
	|
	|-RVA: 0x83A381C Offset: 0x83A381C VA: 0x83A381C
	|-List<Vector3>.get_Capacity
	|
	|-RVA: 0x83A83E0 Offset: 0x83A83E0 VA: 0x83A83E0
	|-List<Vector4>.get_Capacity
	|
	|-RVA: 0x83ACFDC Offset: 0x83ACFDC VA: 0x83ACFDC
	|-List<VertexAttributeDescriptor>.get_Capacity
	|
	|-RVA: 0x83B197C Offset: 0x83B197C VA: 0x83B197C
	|-List<__Il2CppFullySharedGenericType>.get_Capacity
	|
	|-RVA: 0x83B86EC Offset: 0x83B86EC VA: 0x83B86EC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.get_Capacity
	|
	|-RVA: 0x83BD0A8 Offset: 0x83BD0A8 VA: 0x83BD0A8
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.get_Capacity
	|
	|-RVA: 0x83C1EB4 Offset: 0x83C1EB4 VA: 0x83C1EB4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.get_Capacity
	|
	|-RVA: 0x83C6810 Offset: 0x83C6810 VA: 0x83C6810
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Capacity
	|
	|-RVA: 0x83CB474 Offset: 0x83CB474 VA: 0x83CB474
	|-List<BeforeRenderHelper.OrderBlock>.get_Capacity
	|
	|-RVA: 0x83CFE30 Offset: 0x83CFE30 VA: 0x83CFE30
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.get_Capacity
	|
	|-RVA: 0x83D47C8 Offset: 0x83D47C8 VA: 0x83D47C8
	|-List<GrassSystem.GrassBufferInfo>.get_Capacity
	|
	|-RVA: 0x83D8FB4 Offset: 0x83D8FB4 VA: 0x83D8FB4
	|-List<LightmapStorage.RendererInfo>.get_Capacity
	|
	|-RVA: 0x83DDA38 Offset: 0x83DDA38 VA: 0x83DDA38
	|-List<ParticleSystem.Particle>.get_Capacity
	|
	|-RVA: 0x83E2D08 Offset: 0x83E2D08 VA: 0x83E2D08
	|-List<Player.MHCOMBHKKMK>.get_Capacity
	|
	|-RVA: 0x83E79A8 Offset: 0x83E79A8 VA: 0x83E79A8
	|-List<PlayerAudioComponent.LACMABJNPLK>.get_Capacity
	|
	|-RVA: 0x83EC1A8 Offset: 0x83EC1A8 VA: 0x83EC1A8
	|-List<RegexCharClass.SingleRange>.get_Capacity
	|
	|-RVA: 0x83F099C Offset: 0x83F099C VA: 0x83F099C
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Capacity
	|
	|-RVA: 0x83F5634 Offset: 0x83F5634 VA: 0x83F5634
	|-List<UGCAssetProviderStore.IndexFileCandidate>.get_Capacity
	|
	|-RVA: 0x83FA2C4 Offset: 0x83FA2C4 VA: 0x83FA2C4
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Capacity
	|
	|-RVA: 0x83FEC80 Offset: 0x83FEC80 VA: 0x83FEC80
	|-List<UIInGameScene.ItemMarkOverlapEntry>.get_Capacity
	|
	|-RVA: 0x8403704 Offset: 0x8403704 VA: 0x8403704
	|-List<UIModelAdminAbuse.PlayerStateBuff>.get_Capacity
	|
	|-RVA: 0x8407EF0 Offset: 0x8407EF0 VA: 0x8407EF0
	|-List<UIPanel.NativeDrawCallRange>.get_Capacity
	|
	|-RVA: 0x840C974 Offset: 0x840C974 VA: 0x840C974
	|-List<UnitySynchronizationContext.WorkRequest>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227D28 Offset: 0x8227D28 VA: 0x8227D28
	|-List<ArraySegment<byte>>.set_Capacity
	|
	|-RVA: 0x822C6C0 Offset: 0x822C6C0 VA: 0x822C6C0
	|-List<IntervalTree.Entry<object>>.set_Capacity
	|
	|-RVA: 0x8231334 Offset: 0x8231334 VA: 0x8231334
	|-List<KeyValuePair<Bounds, object>>.set_Capacity
	|
	|-RVA: 0x8235DC0 Offset: 0x8235DC0 VA: 0x8235DC0
	|-List<KeyValuePair<byte, uint>>.set_Capacity
	|
	|-RVA: 0x823A5AC Offset: 0x823A5AC VA: 0x823A5AC
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.set_Capacity
	|
	|-RVA: 0x823F038 Offset: 0x823F038 VA: 0x823F038
	|-List<KeyValuePair<int, bool>>.set_Capacity
	|
	|-RVA: 0x8243824 Offset: 0x8243824 VA: 0x8243824
	|-List<KeyValuePair<int, short>>.set_Capacity
	|
	|-RVA: 0x8248010 Offset: 0x8248010 VA: 0x8248010
	|-List<KeyValuePair<int, int>>.set_Capacity
	|
	|-RVA: 0x824C7FC Offset: 0x824C7FC VA: 0x824C7FC
	|-List<KeyValuePair<int, object>>.set_Capacity
	|
	|-RVA: 0x82511B8 Offset: 0x82511B8 VA: 0x82511B8
	|-List<KeyValuePair<int, uint>>.set_Capacity
	|
	|-RVA: 0x82559A4 Offset: 0x82559A4 VA: 0x82559A4
	|-List<KeyValuePair<long, object>>.set_Capacity
	|
	|-RVA: 0x825A360 Offset: 0x825A360 VA: 0x825A360
	|-List<KeyValuePair<object, bool>>.set_Capacity
	|
	|-RVA: 0x825ECF8 Offset: 0x825ECF8 VA: 0x825ECF8
	|-List<KeyValuePair<object, int>>.set_Capacity
	|
	|-RVA: 0x8263690 Offset: 0x8263690 VA: 0x8263690
	|-List<KeyValuePair<object, long>>.set_Capacity
	|
	|-RVA: 0x8268028 Offset: 0x8268028 VA: 0x8268028
	|-List<KeyValuePair<object, object>>.set_Capacity
	|
	|-RVA: 0x826C9C0 Offset: 0x826C9C0 VA: 0x826C9C0
	|-List<KeyValuePair<ResourceID, object>>.set_Capacity
	|
	|-RVA: 0x827137C Offset: 0x827137C VA: 0x827137C
	|-List<KeyValuePair<float, object>>.set_Capacity
	|
	|-RVA: 0x8275D38 Offset: 0x8275D38 VA: 0x8275D38
	|-List<KeyValuePair<uint, bool>>.set_Capacity
	|
	|-RVA: 0x827A524 Offset: 0x827A524 VA: 0x827A524
	|-List<KeyValuePair<uint, int>>.set_Capacity
	|
	|-RVA: 0x827ED10 Offset: 0x827ED10 VA: 0x827ED10
	|-List<KeyValuePair<uint, object>>.set_Capacity
	|
	|-RVA: 0x82836CC Offset: 0x82836CC VA: 0x82836CC
	|-List<KeyValuePair<uint, uint>>.set_Capacity
	|
	|-RVA: 0x8287EB8 Offset: 0x8287EB8 VA: 0x8287EB8
	|-List<KeyValuePair<Vector3, float>>.set_Capacity
	|
	|-RVA: 0x828CAB4 Offset: 0x828CAB4 VA: 0x828CAB4
	|-List<ValueTuple<object, object, float>>.set_Capacity
	|
	|-RVA: 0x8291744 Offset: 0x8291744 VA: 0x8291744
	|-List<AnimatorClipInfo>.set_Capacity
	|
	|-RVA: 0x8295F30 Offset: 0x8295F30 VA: 0x8295F30
	|-List<AnimatorClipInfoEx>.set_Capacity
	|
	|-RVA: 0x829A92C Offset: 0x829A92C VA: 0x829A92C
	|-List<BoneWeight>.set_Capacity
	|
	|-RVA: 0x829F358 Offset: 0x829F358 VA: 0x829F358
	|-List<bool>.set_Capacity
	|
	|-RVA: 0x82A3B30 Offset: 0x82A3B30 VA: 0x82A3B30
	|-List<Bounds>.set_Capacity
	|
	|-RVA: 0x82A8764 Offset: 0x82A8764 VA: 0x82A8764
	|-List<byte>.set_Capacity
	|
	|-RVA: 0x82ACF48 Offset: 0x82ACF48 VA: 0x82ACF48
	|-List<char>.set_Capacity
	|
	|-RVA: 0x82B172C Offset: 0x82B172C VA: 0x82B172C
	|-List<Color>.set_Capacity
	|
	|-RVA: 0x82B6328 Offset: 0x82B6328 VA: 0x82B6328
	|-List<Color32>.set_Capacity
	|
	|-RVA: 0x82BAB28 Offset: 0x82BAB28 VA: 0x82BAB28
	|-List<CombineInstance>.set_Capacity
	|
	|-RVA: 0x82BFBE4 Offset: 0x82BFBE4 VA: 0x82BFBE4
	|-List<ConstraintSource>.set_Capacity
	|
	|-RVA: 0x82C457C Offset: 0x82C457C VA: 0x82C457C
	|-List<double>.set_Capacity
	|
	|-RVA: 0x82C8E28 Offset: 0x82C8E28 VA: 0x82C8E28
	|-List<EntityInfo>.set_Capacity
	|
	|-RVA: 0x82CDA9C Offset: 0x82CDA9C VA: 0x82CDA9C
	|-List<FCoroutine>.set_Capacity
	|
	|-RVA: 0x82D2434 Offset: 0x82D2434 VA: 0x82D2434
	|-List<Frame>.set_Capacity
	|
	|-RVA: 0x82D6EB8 Offset: 0x82D6EB8 VA: 0x82D6EB8
	|-List<HMGPJFPFGNN>.set_Capacity
	|
	|-RVA: 0x82DBAEC Offset: 0x82DBAEC VA: 0x82DBAEC
	|-List<short>.set_Capacity
	|
	|-RVA: 0x82E02C8 Offset: 0x82E02C8 VA: 0x82E02C8
	|-List<int>.set_Capacity
	|
	|-RVA: 0x82E4AB0 Offset: 0x82E4AB0 VA: 0x82E4AB0
	|-List<Int32Enum>.set_Capacity
	|
	|-RVA: 0x82E9298 Offset: 0x82E9298 VA: 0x82E9298
	|-List<long>.set_Capacity
	|
	|-RVA: 0x82EDA7C Offset: 0x82EDA7C VA: 0x82EDA7C
	|-List<IntPtr>.set_Capacity
	|
	|-RVA: 0x82F2260 Offset: 0x82F2260 VA: 0x82F2260
	|-List<IntervalNode>.set_Capacity
	|
	|-RVA: 0x82F6BBC Offset: 0x82F6BBC VA: 0x82F6BBC
	|-List<IntervalTreeNode>.set_Capacity
	|
	|-RVA: 0x82FB7F0 Offset: 0x82FB7F0 VA: 0x82FB7F0
	|-List<Matrix4x4>.set_Capacity
	|
	|-RVA: 0x8300438 Offset: 0x8300438 VA: 0x8300438
	|-List<object>.set_Capacity
	|
	|-RVA: 0x8304CB8 Offset: 0x8304CB8 VA: 0x8304CB8
	|-List<Playable>.set_Capacity
	|
	|-RVA: 0x8309614 Offset: 0x8309614 VA: 0x8309614
	|-List<PlayableBinding>.set_Capacity
	|
	|-RVA: 0x830E098 Offset: 0x830E098 VA: 0x830E098
	|-List<PropertyMetadata>.set_Capacity
	|
	|-RVA: 0x8312D28 Offset: 0x8312D28 VA: 0x8312D28
	|-List<PropertyMetadata>.set_Capacity
	|
	|-RVA: 0x83179B8 Offset: 0x83179B8 VA: 0x83179B8
	|-List<Quaternion>.set_Capacity
	|
	|-RVA: 0x831C5B4 Offset: 0x831C5B4 VA: 0x831C5B4
	|-List<RaycastHit>.set_Capacity
	|
	|-RVA: 0x8321230 Offset: 0x8321230 VA: 0x8321230
	|-List<RaycastHit2D>.set_Capacity
	|
	|-RVA: 0x8325E94 Offset: 0x8325E94 VA: 0x8325E94
	|-List<Rect>.set_Capacity
	|
	|-RVA: 0x832AA90 Offset: 0x832AA90 VA: 0x832AA90
	|-List<ResourceID>.set_Capacity
	|
	|-RVA: 0x832F290 Offset: 0x832F290 VA: 0x832F290
	|-List<sbyte>.set_Capacity
	|
	|-RVA: 0x8333A6C Offset: 0x8333A6C VA: 0x8333A6C
	|-List<Scene>.set_Capacity
	|
	|-RVA: 0x833826C Offset: 0x833826C VA: 0x833826C
	|-List<float>.set_Capacity
	|
	|-RVA: 0x833CB18 Offset: 0x833CB18 VA: 0x833CB18
	|-List<SphericalHarmonicsL2>.set_Capacity
	|
	|-RVA: 0x8341BE4 Offset: 0x8341BE4 VA: 0x8341BE4
	|-List<SubMeshDescriptor>.set_Capacity
	|
	|-RVA: 0x837A0A0 Offset: 0x837A0A0 VA: 0x837A0A0
	|-List<UGCBytecodeInstruction>.set_Capacity
	|
	|-RVA: 0x837ECD4 Offset: 0x837ECD4 VA: 0x837ECD4
	|-List<UIVertex>.set_Capacity
	|
	|-RVA: 0x8383DA0 Offset: 0x8383DA0 VA: 0x8383DA0
	|-List<UInt128>.set_Capacity
	|
	|-RVA: 0x83886F8 Offset: 0x83886F8 VA: 0x83886F8
	|-List<ushort>.set_Capacity
	|
	|-RVA: 0x838CEDC Offset: 0x838CEDC VA: 0x838CEDC
	|-List<uint>.set_Capacity
	|
	|-RVA: 0x83916C4 Offset: 0x83916C4 VA: 0x83916C4
	|-List<UInt32Enum>.set_Capacity
	|
	|-RVA: 0x8395EAC Offset: 0x8395EAC VA: 0x8395EAC
	|-List<ulong>.set_Capacity
	|
	|-RVA: 0x839A690 Offset: 0x839A690 VA: 0x839A690
	|-List<Vector2>.set_Capacity
	|
	|-RVA: 0x839F04C Offset: 0x839F04C VA: 0x839F04C
	|-List<Vector2Int>.set_Capacity
	|
	|-RVA: 0x83A3838 Offset: 0x83A3838 VA: 0x83A3838
	|-List<Vector3>.set_Capacity
	|
	|-RVA: 0x83A83FC Offset: 0x83A83FC VA: 0x83A83FC
	|-List<Vector4>.set_Capacity
	|
	|-RVA: 0x83ACFF8 Offset: 0x83ACFF8 VA: 0x83ACFF8
	|-List<VertexAttributeDescriptor>.set_Capacity
	|
	|-RVA: 0x83B1998 Offset: 0x83B1998 VA: 0x83B1998
	|-List<__Il2CppFullySharedGenericType>.set_Capacity
	|
	|-RVA: 0x83B8708 Offset: 0x83B8708 VA: 0x83B8708
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.set_Capacity
	|
	|-RVA: 0x83BD0C4 Offset: 0x83BD0C4 VA: 0x83BD0C4
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.set_Capacity
	|
	|-RVA: 0x83C1ED0 Offset: 0x83C1ED0 VA: 0x83C1ED0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.set_Capacity
	|
	|-RVA: 0x83C682C Offset: 0x83C682C VA: 0x83C682C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.set_Capacity
	|
	|-RVA: 0x83CB490 Offset: 0x83CB490 VA: 0x83CB490
	|-List<BeforeRenderHelper.OrderBlock>.set_Capacity
	|
	|-RVA: 0x83CFE4C Offset: 0x83CFE4C VA: 0x83CFE4C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.set_Capacity
	|
	|-RVA: 0x83D47E4 Offset: 0x83D47E4 VA: 0x83D47E4
	|-List<GrassSystem.GrassBufferInfo>.set_Capacity
	|
	|-RVA: 0x83D8FD0 Offset: 0x83D8FD0 VA: 0x83D8FD0
	|-List<LightmapStorage.RendererInfo>.set_Capacity
	|
	|-RVA: 0x83DDA54 Offset: 0x83DDA54 VA: 0x83DDA54
	|-List<ParticleSystem.Particle>.set_Capacity
	|
	|-RVA: 0x83E2D24 Offset: 0x83E2D24 VA: 0x83E2D24
	|-List<Player.MHCOMBHKKMK>.set_Capacity
	|
	|-RVA: 0x83E79C4 Offset: 0x83E79C4 VA: 0x83E79C4
	|-List<PlayerAudioComponent.LACMABJNPLK>.set_Capacity
	|
	|-RVA: 0x83EC1C4 Offset: 0x83EC1C4 VA: 0x83EC1C4
	|-List<RegexCharClass.SingleRange>.set_Capacity
	|
	|-RVA: 0x83F09B8 Offset: 0x83F09B8 VA: 0x83F09B8
	|-List<TimeNotificationBehaviour.NotificationEntry>.set_Capacity
	|
	|-RVA: 0x83F5650 Offset: 0x83F5650 VA: 0x83F5650
	|-List<UGCAssetProviderStore.IndexFileCandidate>.set_Capacity
	|
	|-RVA: 0x83FA2E0 Offset: 0x83FA2E0 VA: 0x83FA2E0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.set_Capacity
	|
	|-RVA: 0x83FEC9C Offset: 0x83FEC9C VA: 0x83FEC9C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.set_Capacity
	|
	|-RVA: 0x8403720 Offset: 0x8403720 VA: 0x8403720
	|-List<UIModelAdminAbuse.PlayerStateBuff>.set_Capacity
	|
	|-RVA: 0x8407F0C Offset: 0x8407F0C VA: 0x8407F0C
	|-List<UIPanel.NativeDrawCallRange>.set_Capacity
	|
	|-RVA: 0x840C990 Offset: 0x840C990 VA: 0x840C990
	|-List<UnitySynchronizationContext.WorkRequest>.set_Capacity
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227EE8 Offset: 0x8227EE8 VA: 0x8227EE8
	|-List<ArraySegment<byte>>.get_Count
	|
	|-RVA: 0x822C880 Offset: 0x822C880 VA: 0x822C880
	|-List<IntervalTree.Entry<object>>.get_Count
	|
	|-RVA: 0x82314F4 Offset: 0x82314F4 VA: 0x82314F4
	|-List<KeyValuePair<Bounds, object>>.get_Count
	|
	|-RVA: 0x8235F80 Offset: 0x8235F80 VA: 0x8235F80
	|-List<KeyValuePair<byte, uint>>.get_Count
	|
	|-RVA: 0x823A76C Offset: 0x823A76C VA: 0x823A76C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.get_Count
	|
	|-RVA: 0x823F1F8 Offset: 0x823F1F8 VA: 0x823F1F8
	|-List<KeyValuePair<int, bool>>.get_Count
	|
	|-RVA: 0x82439E4 Offset: 0x82439E4 VA: 0x82439E4
	|-List<KeyValuePair<int, short>>.get_Count
	|
	|-RVA: 0x82481D0 Offset: 0x82481D0 VA: 0x82481D0
	|-List<KeyValuePair<int, int>>.get_Count
	|
	|-RVA: 0x824C9BC Offset: 0x824C9BC VA: 0x824C9BC
	|-List<KeyValuePair<int, object>>.get_Count
	|
	|-RVA: 0x8251378 Offset: 0x8251378 VA: 0x8251378
	|-List<KeyValuePair<int, uint>>.get_Count
	|
	|-RVA: 0x8255B64 Offset: 0x8255B64 VA: 0x8255B64
	|-List<KeyValuePair<long, object>>.get_Count
	|
	|-RVA: 0x825A520 Offset: 0x825A520 VA: 0x825A520
	|-List<KeyValuePair<object, bool>>.get_Count
	|
	|-RVA: 0x825EEB8 Offset: 0x825EEB8 VA: 0x825EEB8
	|-List<KeyValuePair<object, int>>.get_Count
	|
	|-RVA: 0x8263850 Offset: 0x8263850 VA: 0x8263850
	|-List<KeyValuePair<object, long>>.get_Count
	|
	|-RVA: 0x82681E8 Offset: 0x82681E8 VA: 0x82681E8
	|-List<KeyValuePair<object, object>>.get_Count
	|
	|-RVA: 0x826CB80 Offset: 0x826CB80 VA: 0x826CB80
	|-List<KeyValuePair<ResourceID, object>>.get_Count
	|
	|-RVA: 0x827153C Offset: 0x827153C VA: 0x827153C
	|-List<KeyValuePair<float, object>>.get_Count
	|
	|-RVA: 0x8275EF8 Offset: 0x8275EF8 VA: 0x8275EF8
	|-List<KeyValuePair<uint, bool>>.get_Count
	|
	|-RVA: 0x827A6E4 Offset: 0x827A6E4 VA: 0x827A6E4
	|-List<KeyValuePair<uint, int>>.get_Count
	|
	|-RVA: 0x827EED0 Offset: 0x827EED0 VA: 0x827EED0
	|-List<KeyValuePair<uint, object>>.get_Count
	|
	|-RVA: 0x828388C Offset: 0x828388C VA: 0x828388C
	|-List<KeyValuePair<uint, uint>>.get_Count
	|
	|-RVA: 0x8288078 Offset: 0x8288078 VA: 0x8288078
	|-List<KeyValuePair<Vector3, float>>.get_Count
	|
	|-RVA: 0x828CC74 Offset: 0x828CC74 VA: 0x828CC74
	|-List<ValueTuple<object, object, float>>.get_Count
	|
	|-RVA: 0x8291904 Offset: 0x8291904 VA: 0x8291904
	|-List<AnimatorClipInfo>.get_Count
	|
	|-RVA: 0x82960F0 Offset: 0x82960F0 VA: 0x82960F0
	|-List<AnimatorClipInfoEx>.get_Count
	|
	|-RVA: 0x829AAEC Offset: 0x829AAEC VA: 0x829AAEC
	|-List<BoneWeight>.get_Count
	|
	|-RVA: 0x829F518 Offset: 0x829F518 VA: 0x829F518
	|-List<bool>.get_Count
	|
	|-RVA: 0x82A3CF0 Offset: 0x82A3CF0 VA: 0x82A3CF0
	|-List<Bounds>.get_Count
	|
	|-RVA: 0x82A8924 Offset: 0x82A8924 VA: 0x82A8924
	|-List<byte>.get_Count
	|
	|-RVA: 0x82AD108 Offset: 0x82AD108 VA: 0x82AD108
	|-List<char>.get_Count
	|
	|-RVA: 0x82B18EC Offset: 0x82B18EC VA: 0x82B18EC
	|-List<Color>.get_Count
	|
	|-RVA: 0x82B64E8 Offset: 0x82B64E8 VA: 0x82B64E8
	|-List<Color32>.get_Count
	|
	|-RVA: 0x82BACE8 Offset: 0x82BACE8 VA: 0x82BACE8
	|-List<CombineInstance>.get_Count
	|
	|-RVA: 0x82BFDA4 Offset: 0x82BFDA4 VA: 0x82BFDA4
	|-List<ConstraintSource>.get_Count
	|
	|-RVA: 0x82C473C Offset: 0x82C473C VA: 0x82C473C
	|-List<double>.get_Count
	|
	|-RVA: 0x82C8FE8 Offset: 0x82C8FE8 VA: 0x82C8FE8
	|-List<EntityInfo>.get_Count
	|
	|-RVA: 0x82CDC5C Offset: 0x82CDC5C VA: 0x82CDC5C
	|-List<FCoroutine>.get_Count
	|
	|-RVA: 0x82D25F4 Offset: 0x82D25F4 VA: 0x82D25F4
	|-List<Frame>.get_Count
	|
	|-RVA: 0x82D7078 Offset: 0x82D7078 VA: 0x82D7078
	|-List<HMGPJFPFGNN>.get_Count
	|
	|-RVA: 0x82DBCAC Offset: 0x82DBCAC VA: 0x82DBCAC
	|-List<short>.get_Count
	|
	|-RVA: 0x82E0488 Offset: 0x82E0488 VA: 0x82E0488
	|-List<int>.get_Count
	|
	|-RVA: 0x82E4C70 Offset: 0x82E4C70 VA: 0x82E4C70
	|-List<Int32Enum>.get_Count
	|
	|-RVA: 0x82E9458 Offset: 0x82E9458 VA: 0x82E9458
	|-List<long>.get_Count
	|
	|-RVA: 0x82EDC3C Offset: 0x82EDC3C VA: 0x82EDC3C
	|-List<IntPtr>.get_Count
	|
	|-RVA: 0x82F2420 Offset: 0x82F2420 VA: 0x82F2420
	|-List<IntervalNode>.get_Count
	|
	|-RVA: 0x82F6D7C Offset: 0x82F6D7C VA: 0x82F6D7C
	|-List<IntervalTreeNode>.get_Count
	|
	|-RVA: 0x82FB9B0 Offset: 0x82FB9B0 VA: 0x82FB9B0
	|-List<Matrix4x4>.get_Count
	|
	|-RVA: 0x83005F8 Offset: 0x83005F8 VA: 0x83005F8
	|-List<object>.get_Count
	|
	|-RVA: 0x8304E78 Offset: 0x8304E78 VA: 0x8304E78
	|-List<Playable>.get_Count
	|
	|-RVA: 0x83097D4 Offset: 0x83097D4 VA: 0x83097D4
	|-List<PlayableBinding>.get_Count
	|
	|-RVA: 0x830E258 Offset: 0x830E258 VA: 0x830E258
	|-List<PropertyMetadata>.get_Count
	|
	|-RVA: 0x8312EE8 Offset: 0x8312EE8 VA: 0x8312EE8
	|-List<PropertyMetadata>.get_Count
	|
	|-RVA: 0x8317B78 Offset: 0x8317B78 VA: 0x8317B78
	|-List<Quaternion>.get_Count
	|
	|-RVA: 0x831C774 Offset: 0x831C774 VA: 0x831C774
	|-List<RaycastHit>.get_Count
	|
	|-RVA: 0x83213F0 Offset: 0x83213F0 VA: 0x83213F0
	|-List<RaycastHit2D>.get_Count
	|
	|-RVA: 0x8326054 Offset: 0x8326054 VA: 0x8326054
	|-List<Rect>.get_Count
	|
	|-RVA: 0x832AC50 Offset: 0x832AC50 VA: 0x832AC50
	|-List<ResourceID>.get_Count
	|
	|-RVA: 0x832F450 Offset: 0x832F450 VA: 0x832F450
	|-List<sbyte>.get_Count
	|
	|-RVA: 0x8333C2C Offset: 0x8333C2C VA: 0x8333C2C
	|-List<Scene>.get_Count
	|
	|-RVA: 0x833842C Offset: 0x833842C VA: 0x833842C
	|-List<float>.get_Count
	|
	|-RVA: 0x833CCD8 Offset: 0x833CCD8 VA: 0x833CCD8
	|-List<SphericalHarmonicsL2>.get_Count
	|
	|-RVA: 0x8341DA4 Offset: 0x8341DA4 VA: 0x8341DA4
	|-List<SubMeshDescriptor>.get_Count
	|
	|-RVA: 0x837A260 Offset: 0x837A260 VA: 0x837A260
	|-List<UGCBytecodeInstruction>.get_Count
	|
	|-RVA: 0x837EE94 Offset: 0x837EE94 VA: 0x837EE94
	|-List<UIVertex>.get_Count
	|
	|-RVA: 0x8383F60 Offset: 0x8383F60 VA: 0x8383F60
	|-List<UInt128>.get_Count
	|
	|-RVA: 0x83888B8 Offset: 0x83888B8 VA: 0x83888B8
	|-List<ushort>.get_Count
	|
	|-RVA: 0x838D09C Offset: 0x838D09C VA: 0x838D09C
	|-List<uint>.get_Count
	|
	|-RVA: 0x8391884 Offset: 0x8391884 VA: 0x8391884
	|-List<UInt32Enum>.get_Count
	|
	|-RVA: 0x839606C Offset: 0x839606C VA: 0x839606C
	|-List<ulong>.get_Count
	|
	|-RVA: 0x839A850 Offset: 0x839A850 VA: 0x839A850
	|-List<Vector2>.get_Count
	|
	|-RVA: 0x839F20C Offset: 0x839F20C VA: 0x839F20C
	|-List<Vector2Int>.get_Count
	|
	|-RVA: 0x83A39F8 Offset: 0x83A39F8 VA: 0x83A39F8
	|-List<Vector3>.get_Count
	|
	|-RVA: 0x83A85BC Offset: 0x83A85BC VA: 0x83A85BC
	|-List<Vector4>.get_Count
	|
	|-RVA: 0x83AD1B8 Offset: 0x83AD1B8 VA: 0x83AD1B8
	|-List<VertexAttributeDescriptor>.get_Count
	|
	|-RVA: 0x83B1B58 Offset: 0x83B1B58 VA: 0x83B1B58
	|-List<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x83B88C8 Offset: 0x83B88C8 VA: 0x83B88C8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.get_Count
	|
	|-RVA: 0x83BD284 Offset: 0x83BD284 VA: 0x83BD284
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.get_Count
	|
	|-RVA: 0x83C2090 Offset: 0x83C2090 VA: 0x83C2090
	|-List<AdminAbuseChatHistoryFeed.StableKey>.get_Count
	|
	|-RVA: 0x83C69EC Offset: 0x83C69EC VA: 0x83C69EC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Count
	|
	|-RVA: 0x83CB650 Offset: 0x83CB650 VA: 0x83CB650
	|-List<BeforeRenderHelper.OrderBlock>.get_Count
	|
	|-RVA: 0x83D000C Offset: 0x83D000C VA: 0x83D000C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.get_Count
	|
	|-RVA: 0x83D49A4 Offset: 0x83D49A4 VA: 0x83D49A4
	|-List<GrassSystem.GrassBufferInfo>.get_Count
	|
	|-RVA: 0x83D9190 Offset: 0x83D9190 VA: 0x83D9190
	|-List<LightmapStorage.RendererInfo>.get_Count
	|
	|-RVA: 0x83DDC14 Offset: 0x83DDC14 VA: 0x83DDC14
	|-List<ParticleSystem.Particle>.get_Count
	|
	|-RVA: 0x83E2EE4 Offset: 0x83E2EE4 VA: 0x83E2EE4
	|-List<Player.MHCOMBHKKMK>.get_Count
	|
	|-RVA: 0x83E7B84 Offset: 0x83E7B84 VA: 0x83E7B84
	|-List<PlayerAudioComponent.LACMABJNPLK>.get_Count
	|
	|-RVA: 0x83EC384 Offset: 0x83EC384 VA: 0x83EC384
	|-List<RegexCharClass.SingleRange>.get_Count
	|
	|-RVA: 0x83F0B78 Offset: 0x83F0B78 VA: 0x83F0B78
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Count
	|
	|-RVA: 0x83F5810 Offset: 0x83F5810 VA: 0x83F5810
	|-List<UGCAssetProviderStore.IndexFileCandidate>.get_Count
	|
	|-RVA: 0x83FA4A0 Offset: 0x83FA4A0 VA: 0x83FA4A0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Count
	|
	|-RVA: 0x83FEE5C Offset: 0x83FEE5C VA: 0x83FEE5C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.get_Count
	|
	|-RVA: 0x84038E0 Offset: 0x84038E0 VA: 0x84038E0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.get_Count
	|
	|-RVA: 0x84080CC Offset: 0x84080CC VA: 0x84080CC
	|-List<UIPanel.NativeDrawCallRange>.get_Count
	|
	|-RVA: 0x840CB50 Offset: 0x840CB50 VA: 0x840CB50
	|-List<UnitySynchronizationContext.WorkRequest>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227EF0 Offset: 0x8227EF0 VA: 0x8227EF0
	|-List<ArraySegment<byte>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x822C888 Offset: 0x822C888 VA: 0x822C888
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82314FC Offset: 0x82314FC VA: 0x82314FC
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8235F88 Offset: 0x8235F88 VA: 0x8235F88
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x823A774 Offset: 0x823A774 VA: 0x823A774
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x823F200 Offset: 0x823F200 VA: 0x823F200
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82439EC Offset: 0x82439EC VA: 0x82439EC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82481D8 Offset: 0x82481D8 VA: 0x82481D8
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x824C9C4 Offset: 0x824C9C4 VA: 0x824C9C4
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8251380 Offset: 0x8251380 VA: 0x8251380
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8255B6C Offset: 0x8255B6C VA: 0x8255B6C
	|-List<KeyValuePair<long, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x825A528 Offset: 0x825A528 VA: 0x825A528
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x825EEC0 Offset: 0x825EEC0 VA: 0x825EEC0
	|-List<KeyValuePair<object, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8263858 Offset: 0x8263858 VA: 0x8263858
	|-List<KeyValuePair<object, long>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82681F0 Offset: 0x82681F0 VA: 0x82681F0
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x826CB88 Offset: 0x826CB88 VA: 0x826CB88
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8271544 Offset: 0x8271544 VA: 0x8271544
	|-List<KeyValuePair<float, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8275F00 Offset: 0x8275F00 VA: 0x8275F00
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x827A6EC Offset: 0x827A6EC VA: 0x827A6EC
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x827EED8 Offset: 0x827EED8 VA: 0x827EED8
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8283894 Offset: 0x8283894 VA: 0x8283894
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8288080 Offset: 0x8288080 VA: 0x8288080
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x828CC7C Offset: 0x828CC7C VA: 0x828CC7C
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x829190C Offset: 0x829190C VA: 0x829190C
	|-List<AnimatorClipInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82960F8 Offset: 0x82960F8 VA: 0x82960F8
	|-List<AnimatorClipInfoEx>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x829AAF4 Offset: 0x829AAF4 VA: 0x829AAF4
	|-List<BoneWeight>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x829F520 Offset: 0x829F520 VA: 0x829F520
	|-List<bool>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82A3CF8 Offset: 0x82A3CF8 VA: 0x82A3CF8
	|-List<Bounds>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82A892C Offset: 0x82A892C VA: 0x82A892C
	|-List<byte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82AD110 Offset: 0x82AD110 VA: 0x82AD110
	|-List<char>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82B18F4 Offset: 0x82B18F4 VA: 0x82B18F4
	|-List<Color>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82B64F0 Offset: 0x82B64F0 VA: 0x82B64F0
	|-List<Color32>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82BACF0 Offset: 0x82BACF0 VA: 0x82BACF0
	|-List<CombineInstance>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82BFDAC Offset: 0x82BFDAC VA: 0x82BFDAC
	|-List<ConstraintSource>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82C4744 Offset: 0x82C4744 VA: 0x82C4744
	|-List<double>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82C8FF0 Offset: 0x82C8FF0 VA: 0x82C8FF0
	|-List<EntityInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82CDC64 Offset: 0x82CDC64 VA: 0x82CDC64
	|-List<FCoroutine>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82D25FC Offset: 0x82D25FC VA: 0x82D25FC
	|-List<Frame>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82D7080 Offset: 0x82D7080 VA: 0x82D7080
	|-List<HMGPJFPFGNN>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82DBCB4 Offset: 0x82DBCB4 VA: 0x82DBCB4
	|-List<short>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82E0490 Offset: 0x82E0490 VA: 0x82E0490
	|-List<int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82E4C78 Offset: 0x82E4C78 VA: 0x82E4C78
	|-List<Int32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82E9460 Offset: 0x82E9460 VA: 0x82E9460
	|-List<long>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82EDC44 Offset: 0x82EDC44 VA: 0x82EDC44
	|-List<IntPtr>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82F2428 Offset: 0x82F2428 VA: 0x82F2428
	|-List<IntervalNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82F6D84 Offset: 0x82F6D84 VA: 0x82F6D84
	|-List<IntervalTreeNode>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x82FB9B8 Offset: 0x82FB9B8 VA: 0x82FB9B8
	|-List<Matrix4x4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8300600 Offset: 0x8300600 VA: 0x8300600
	|-List<object>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8304E80 Offset: 0x8304E80 VA: 0x8304E80
	|-List<Playable>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83097DC Offset: 0x83097DC VA: 0x83097DC
	|-List<PlayableBinding>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x830E260 Offset: 0x830E260 VA: 0x830E260
	|-List<PropertyMetadata>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8312EF0 Offset: 0x8312EF0 VA: 0x8312EF0
	|-List<PropertyMetadata>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8317B80 Offset: 0x8317B80 VA: 0x8317B80
	|-List<Quaternion>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x831C77C Offset: 0x831C77C VA: 0x831C77C
	|-List<RaycastHit>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83213F8 Offset: 0x83213F8 VA: 0x83213F8
	|-List<RaycastHit2D>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x832605C Offset: 0x832605C VA: 0x832605C
	|-List<Rect>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x832AC58 Offset: 0x832AC58 VA: 0x832AC58
	|-List<ResourceID>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x832F458 Offset: 0x832F458 VA: 0x832F458
	|-List<sbyte>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8333C34 Offset: 0x8333C34 VA: 0x8333C34
	|-List<Scene>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8338434 Offset: 0x8338434 VA: 0x8338434
	|-List<float>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x833CCE0 Offset: 0x833CCE0 VA: 0x833CCE0
	|-List<SphericalHarmonicsL2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8341DAC Offset: 0x8341DAC VA: 0x8341DAC
	|-List<SubMeshDescriptor>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x837A268 Offset: 0x837A268 VA: 0x837A268
	|-List<UGCBytecodeInstruction>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x837EE9C Offset: 0x837EE9C VA: 0x837EE9C
	|-List<UIVertex>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8383F68 Offset: 0x8383F68 VA: 0x8383F68
	|-List<UInt128>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83888C0 Offset: 0x83888C0 VA: 0x83888C0
	|-List<ushort>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x838D0A4 Offset: 0x838D0A4 VA: 0x838D0A4
	|-List<uint>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x839188C Offset: 0x839188C VA: 0x839188C
	|-List<UInt32Enum>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8396074 Offset: 0x8396074 VA: 0x8396074
	|-List<ulong>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x839A858 Offset: 0x839A858 VA: 0x839A858
	|-List<Vector2>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x839F214 Offset: 0x839F214 VA: 0x839F214
	|-List<Vector2Int>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83A3A00 Offset: 0x83A3A00 VA: 0x83A3A00
	|-List<Vector3>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83A85C4 Offset: 0x83A85C4 VA: 0x83A85C4
	|-List<Vector4>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83AD1C0 Offset: 0x83AD1C0 VA: 0x83AD1C0
	|-List<VertexAttributeDescriptor>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83B1B60 Offset: 0x83B1B60 VA: 0x83B1B60
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83B88D0 Offset: 0x83B88D0 VA: 0x83B88D0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83BD28C Offset: 0x83BD28C VA: 0x83BD28C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83C2098 Offset: 0x83C2098 VA: 0x83C2098
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83C69F4 Offset: 0x83C69F4 VA: 0x83C69F4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83CB658 Offset: 0x83CB658 VA: 0x83CB658
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83D0014 Offset: 0x83D0014 VA: 0x83D0014
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83D49AC Offset: 0x83D49AC VA: 0x83D49AC
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83D9198 Offset: 0x83D9198 VA: 0x83D9198
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83DDC1C Offset: 0x83DDC1C VA: 0x83DDC1C
	|-List<ParticleSystem.Particle>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83E2EEC Offset: 0x83E2EEC VA: 0x83E2EEC
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83E7B8C Offset: 0x83E7B8C VA: 0x83E7B8C
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83EC38C Offset: 0x83EC38C VA: 0x83EC38C
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83F0B80 Offset: 0x83F0B80 VA: 0x83F0B80
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83F5818 Offset: 0x83F5818 VA: 0x83F5818
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83FA4A8 Offset: 0x83FA4A8 VA: 0x83FA4A8
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x83FEE64 Offset: 0x83FEE64 VA: 0x83FEE64
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84038E8 Offset: 0x84038E8 VA: 0x84038E8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x84080D4 Offset: 0x84080D4 VA: 0x84080D4
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x840CB58 Offset: 0x840CB58 VA: 0x840CB58
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227EF8 Offset: 0x8227EF8 VA: 0x8227EF8
	|-List<ArraySegment<byte>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x822C890 Offset: 0x822C890 VA: 0x822C890
	|-List<IntervalTree.Entry<object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8231504 Offset: 0x8231504 VA: 0x8231504
	|-List<KeyValuePair<Bounds, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8235F90 Offset: 0x8235F90 VA: 0x8235F90
	|-List<KeyValuePair<byte, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x823A77C Offset: 0x823A77C VA: 0x823A77C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x823F208 Offset: 0x823F208 VA: 0x823F208
	|-List<KeyValuePair<int, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82439F4 Offset: 0x82439F4 VA: 0x82439F4
	|-List<KeyValuePair<int, short>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82481E0 Offset: 0x82481E0 VA: 0x82481E0
	|-List<KeyValuePair<int, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x824C9CC Offset: 0x824C9CC VA: 0x824C9CC
	|-List<KeyValuePair<int, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8251388 Offset: 0x8251388 VA: 0x8251388
	|-List<KeyValuePair<int, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8255B74 Offset: 0x8255B74 VA: 0x8255B74
	|-List<KeyValuePair<long, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x825A530 Offset: 0x825A530 VA: 0x825A530
	|-List<KeyValuePair<object, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x825EEC8 Offset: 0x825EEC8 VA: 0x825EEC8
	|-List<KeyValuePair<object, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8263860 Offset: 0x8263860 VA: 0x8263860
	|-List<KeyValuePair<object, long>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82681F8 Offset: 0x82681F8 VA: 0x82681F8
	|-List<KeyValuePair<object, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x826CB90 Offset: 0x826CB90 VA: 0x826CB90
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x827154C Offset: 0x827154C VA: 0x827154C
	|-List<KeyValuePair<float, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8275F08 Offset: 0x8275F08 VA: 0x8275F08
	|-List<KeyValuePair<uint, bool>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x827A6F4 Offset: 0x827A6F4 VA: 0x827A6F4
	|-List<KeyValuePair<uint, int>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x827EEE0 Offset: 0x827EEE0 VA: 0x827EEE0
	|-List<KeyValuePair<uint, object>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x828389C Offset: 0x828389C VA: 0x828389C
	|-List<KeyValuePair<uint, uint>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8288088 Offset: 0x8288088 VA: 0x8288088
	|-List<KeyValuePair<Vector3, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x828CC84 Offset: 0x828CC84 VA: 0x828CC84
	|-List<ValueTuple<object, object, float>>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8291914 Offset: 0x8291914 VA: 0x8291914
	|-List<AnimatorClipInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8296100 Offset: 0x8296100 VA: 0x8296100
	|-List<AnimatorClipInfoEx>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x829AAFC Offset: 0x829AAFC VA: 0x829AAFC
	|-List<BoneWeight>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x829F528 Offset: 0x829F528 VA: 0x829F528
	|-List<bool>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82A3D00 Offset: 0x82A3D00 VA: 0x82A3D00
	|-List<Bounds>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82A8934 Offset: 0x82A8934 VA: 0x82A8934
	|-List<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82AD118 Offset: 0x82AD118 VA: 0x82AD118
	|-List<char>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82B18FC Offset: 0x82B18FC VA: 0x82B18FC
	|-List<Color>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82B64F8 Offset: 0x82B64F8 VA: 0x82B64F8
	|-List<Color32>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82BACF8 Offset: 0x82BACF8 VA: 0x82BACF8
	|-List<CombineInstance>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82BFDB4 Offset: 0x82BFDB4 VA: 0x82BFDB4
	|-List<ConstraintSource>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82C474C Offset: 0x82C474C VA: 0x82C474C
	|-List<double>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82C8FF8 Offset: 0x82C8FF8 VA: 0x82C8FF8
	|-List<EntityInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82CDC6C Offset: 0x82CDC6C VA: 0x82CDC6C
	|-List<FCoroutine>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82D2604 Offset: 0x82D2604 VA: 0x82D2604
	|-List<Frame>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82D7088 Offset: 0x82D7088 VA: 0x82D7088
	|-List<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82DBCBC Offset: 0x82DBCBC VA: 0x82DBCBC
	|-List<short>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82E0498 Offset: 0x82E0498 VA: 0x82E0498
	|-List<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82E4C80 Offset: 0x82E4C80 VA: 0x82E4C80
	|-List<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82E9468 Offset: 0x82E9468 VA: 0x82E9468
	|-List<long>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82EDC4C Offset: 0x82EDC4C VA: 0x82EDC4C
	|-List<IntPtr>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82F2430 Offset: 0x82F2430 VA: 0x82F2430
	|-List<IntervalNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82F6D8C Offset: 0x82F6D8C VA: 0x82F6D8C
	|-List<IntervalTreeNode>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x82FB9C0 Offset: 0x82FB9C0 VA: 0x82FB9C0
	|-List<Matrix4x4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8300608 Offset: 0x8300608 VA: 0x8300608
	|-List<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8304E88 Offset: 0x8304E88 VA: 0x8304E88
	|-List<Playable>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83097E4 Offset: 0x83097E4 VA: 0x83097E4
	|-List<PlayableBinding>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x830E268 Offset: 0x830E268 VA: 0x830E268
	|-List<PropertyMetadata>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8312EF8 Offset: 0x8312EF8 VA: 0x8312EF8
	|-List<PropertyMetadata>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8317B88 Offset: 0x8317B88 VA: 0x8317B88
	|-List<Quaternion>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x831C784 Offset: 0x831C784 VA: 0x831C784
	|-List<RaycastHit>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8321400 Offset: 0x8321400 VA: 0x8321400
	|-List<RaycastHit2D>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8326064 Offset: 0x8326064 VA: 0x8326064
	|-List<Rect>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x832AC60 Offset: 0x832AC60 VA: 0x832AC60
	|-List<ResourceID>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x832F460 Offset: 0x832F460 VA: 0x832F460
	|-List<sbyte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8333C3C Offset: 0x8333C3C VA: 0x8333C3C
	|-List<Scene>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x833843C Offset: 0x833843C VA: 0x833843C
	|-List<float>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x833CCE8 Offset: 0x833CCE8 VA: 0x833CCE8
	|-List<SphericalHarmonicsL2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8341DB4 Offset: 0x8341DB4 VA: 0x8341DB4
	|-List<SubMeshDescriptor>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x837A270 Offset: 0x837A270 VA: 0x837A270
	|-List<UGCBytecodeInstruction>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x837EEA4 Offset: 0x837EEA4 VA: 0x837EEA4
	|-List<UIVertex>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8383F70 Offset: 0x8383F70 VA: 0x8383F70
	|-List<UInt128>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83888C8 Offset: 0x83888C8 VA: 0x83888C8
	|-List<ushort>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x838D0AC Offset: 0x838D0AC VA: 0x838D0AC
	|-List<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8391894 Offset: 0x8391894 VA: 0x8391894
	|-List<UInt32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x839607C Offset: 0x839607C VA: 0x839607C
	|-List<ulong>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x839A860 Offset: 0x839A860 VA: 0x839A860
	|-List<Vector2>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x839F21C Offset: 0x839F21C VA: 0x839F21C
	|-List<Vector2Int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83A3A08 Offset: 0x83A3A08 VA: 0x83A3A08
	|-List<Vector3>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83A85CC Offset: 0x83A85CC VA: 0x83A85CC
	|-List<Vector4>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83AD1C8 Offset: 0x83AD1C8 VA: 0x83AD1C8
	|-List<VertexAttributeDescriptor>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83B1B68 Offset: 0x83B1B68 VA: 0x83B1B68
	|-List<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83B88D8 Offset: 0x83B88D8 VA: 0x83B88D8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83BD294 Offset: 0x83BD294 VA: 0x83BD294
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83C20A0 Offset: 0x83C20A0 VA: 0x83C20A0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83C69FC Offset: 0x83C69FC VA: 0x83C69FC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83CB660 Offset: 0x83CB660 VA: 0x83CB660
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83D001C Offset: 0x83D001C VA: 0x83D001C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83D49B4 Offset: 0x83D49B4 VA: 0x83D49B4
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83D91A0 Offset: 0x83D91A0 VA: 0x83D91A0
	|-List<LightmapStorage.RendererInfo>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83DDC24 Offset: 0x83DDC24 VA: 0x83DDC24
	|-List<ParticleSystem.Particle>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83E2EF4 Offset: 0x83E2EF4 VA: 0x83E2EF4
	|-List<Player.MHCOMBHKKMK>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83E7B94 Offset: 0x83E7B94 VA: 0x83E7B94
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83EC394 Offset: 0x83EC394 VA: 0x83EC394
	|-List<RegexCharClass.SingleRange>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83F0B88 Offset: 0x83F0B88 VA: 0x83F0B88
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83F5820 Offset: 0x83F5820 VA: 0x83F5820
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83FA4B0 Offset: 0x83FA4B0 VA: 0x83FA4B0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x83FEE6C Offset: 0x83FEE6C VA: 0x83FEE6C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84038F0 Offset: 0x84038F0 VA: 0x84038F0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x84080DC Offset: 0x84080DC VA: 0x84080DC
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x840CB60 Offset: 0x840CB60 VA: 0x840CB60
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227F00 Offset: 0x8227F00 VA: 0x8227F00
	|-List<ArraySegment<byte>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x822C898 Offset: 0x822C898 VA: 0x822C898
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x823150C Offset: 0x823150C VA: 0x823150C
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8235F98 Offset: 0x8235F98 VA: 0x8235F98
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x823A784 Offset: 0x823A784 VA: 0x823A784
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x823F210 Offset: 0x823F210 VA: 0x823F210
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82439FC Offset: 0x82439FC VA: 0x82439FC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82481E8 Offset: 0x82481E8 VA: 0x82481E8
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x824C9D4 Offset: 0x824C9D4 VA: 0x824C9D4
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8251390 Offset: 0x8251390 VA: 0x8251390
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8255B7C Offset: 0x8255B7C VA: 0x8255B7C
	|-List<KeyValuePair<long, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x825A538 Offset: 0x825A538 VA: 0x825A538
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x825EED0 Offset: 0x825EED0 VA: 0x825EED0
	|-List<KeyValuePair<object, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8263868 Offset: 0x8263868 VA: 0x8263868
	|-List<KeyValuePair<object, long>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8268200 Offset: 0x8268200 VA: 0x8268200
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x826CB98 Offset: 0x826CB98 VA: 0x826CB98
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8271554 Offset: 0x8271554 VA: 0x8271554
	|-List<KeyValuePair<float, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8275F10 Offset: 0x8275F10 VA: 0x8275F10
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x827A6FC Offset: 0x827A6FC VA: 0x827A6FC
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x827EEE8 Offset: 0x827EEE8 VA: 0x827EEE8
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82838A4 Offset: 0x82838A4 VA: 0x82838A4
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8288090 Offset: 0x8288090 VA: 0x8288090
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x828CC8C Offset: 0x828CC8C VA: 0x828CC8C
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x829191C Offset: 0x829191C VA: 0x829191C
	|-List<AnimatorClipInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8296108 Offset: 0x8296108 VA: 0x8296108
	|-List<AnimatorClipInfoEx>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x829AB04 Offset: 0x829AB04 VA: 0x829AB04
	|-List<BoneWeight>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x829F530 Offset: 0x829F530 VA: 0x829F530
	|-List<bool>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82A3D08 Offset: 0x82A3D08 VA: 0x82A3D08
	|-List<Bounds>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82A893C Offset: 0x82A893C VA: 0x82A893C
	|-List<byte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82AD120 Offset: 0x82AD120 VA: 0x82AD120
	|-List<char>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82B1904 Offset: 0x82B1904 VA: 0x82B1904
	|-List<Color>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82B6500 Offset: 0x82B6500 VA: 0x82B6500
	|-List<Color32>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82BAD00 Offset: 0x82BAD00 VA: 0x82BAD00
	|-List<CombineInstance>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82BFDBC Offset: 0x82BFDBC VA: 0x82BFDBC
	|-List<ConstraintSource>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82C4754 Offset: 0x82C4754 VA: 0x82C4754
	|-List<double>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82C9000 Offset: 0x82C9000 VA: 0x82C9000
	|-List<EntityInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82CDC74 Offset: 0x82CDC74 VA: 0x82CDC74
	|-List<FCoroutine>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82D260C Offset: 0x82D260C VA: 0x82D260C
	|-List<Frame>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82D7090 Offset: 0x82D7090 VA: 0x82D7090
	|-List<HMGPJFPFGNN>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82DBCC4 Offset: 0x82DBCC4 VA: 0x82DBCC4
	|-List<short>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82E04A0 Offset: 0x82E04A0 VA: 0x82E04A0
	|-List<int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82E4C88 Offset: 0x82E4C88 VA: 0x82E4C88
	|-List<Int32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82E9470 Offset: 0x82E9470 VA: 0x82E9470
	|-List<long>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82EDC54 Offset: 0x82EDC54 VA: 0x82EDC54
	|-List<IntPtr>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82F2438 Offset: 0x82F2438 VA: 0x82F2438
	|-List<IntervalNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82F6D94 Offset: 0x82F6D94 VA: 0x82F6D94
	|-List<IntervalTreeNode>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x82FB9C8 Offset: 0x82FB9C8 VA: 0x82FB9C8
	|-List<Matrix4x4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8300610 Offset: 0x8300610 VA: 0x8300610
	|-List<object>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8304E90 Offset: 0x8304E90 VA: 0x8304E90
	|-List<Playable>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83097EC Offset: 0x83097EC VA: 0x83097EC
	|-List<PlayableBinding>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x830E270 Offset: 0x830E270 VA: 0x830E270
	|-List<PropertyMetadata>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8312F00 Offset: 0x8312F00 VA: 0x8312F00
	|-List<PropertyMetadata>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8317B90 Offset: 0x8317B90 VA: 0x8317B90
	|-List<Quaternion>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x831C78C Offset: 0x831C78C VA: 0x831C78C
	|-List<RaycastHit>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8321408 Offset: 0x8321408 VA: 0x8321408
	|-List<RaycastHit2D>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x832606C Offset: 0x832606C VA: 0x832606C
	|-List<Rect>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x832AC68 Offset: 0x832AC68 VA: 0x832AC68
	|-List<ResourceID>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x832F468 Offset: 0x832F468 VA: 0x832F468
	|-List<sbyte>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8333C44 Offset: 0x8333C44 VA: 0x8333C44
	|-List<Scene>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8338444 Offset: 0x8338444 VA: 0x8338444
	|-List<float>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x833CCF0 Offset: 0x833CCF0 VA: 0x833CCF0
	|-List<SphericalHarmonicsL2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8341DBC Offset: 0x8341DBC VA: 0x8341DBC
	|-List<SubMeshDescriptor>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x837A278 Offset: 0x837A278 VA: 0x837A278
	|-List<UGCBytecodeInstruction>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x837EEAC Offset: 0x837EEAC VA: 0x837EEAC
	|-List<UIVertex>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8383F78 Offset: 0x8383F78 VA: 0x8383F78
	|-List<UInt128>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83888D0 Offset: 0x83888D0 VA: 0x83888D0
	|-List<ushort>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x838D0B4 Offset: 0x838D0B4 VA: 0x838D0B4
	|-List<uint>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x839189C Offset: 0x839189C VA: 0x839189C
	|-List<UInt32Enum>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8396084 Offset: 0x8396084 VA: 0x8396084
	|-List<ulong>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x839A868 Offset: 0x839A868 VA: 0x839A868
	|-List<Vector2>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x839F224 Offset: 0x839F224 VA: 0x839F224
	|-List<Vector2Int>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83A3A10 Offset: 0x83A3A10 VA: 0x83A3A10
	|-List<Vector3>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83A85D4 Offset: 0x83A85D4 VA: 0x83A85D4
	|-List<Vector4>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83AD1D0 Offset: 0x83AD1D0 VA: 0x83AD1D0
	|-List<VertexAttributeDescriptor>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83B1B70 Offset: 0x83B1B70 VA: 0x83B1B70
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83B88E0 Offset: 0x83B88E0 VA: 0x83B88E0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83BD29C Offset: 0x83BD29C VA: 0x83BD29C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83C20A8 Offset: 0x83C20A8 VA: 0x83C20A8
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83C6A04 Offset: 0x83C6A04 VA: 0x83C6A04
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83CB668 Offset: 0x83CB668 VA: 0x83CB668
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83D0024 Offset: 0x83D0024 VA: 0x83D0024
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83D49BC Offset: 0x83D49BC VA: 0x83D49BC
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83D91A8 Offset: 0x83D91A8 VA: 0x83D91A8
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83DDC2C Offset: 0x83DDC2C VA: 0x83DDC2C
	|-List<ParticleSystem.Particle>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83E2EFC Offset: 0x83E2EFC VA: 0x83E2EFC
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83E7B9C Offset: 0x83E7B9C VA: 0x83E7B9C
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83EC39C Offset: 0x83EC39C VA: 0x83EC39C
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83F0B90 Offset: 0x83F0B90 VA: 0x83F0B90
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83F5828 Offset: 0x83F5828 VA: 0x83F5828
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83FA4B8 Offset: 0x83FA4B8 VA: 0x83FA4B8
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x83FEE74 Offset: 0x83FEE74 VA: 0x83FEE74
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84038F8 Offset: 0x84038F8 VA: 0x84038F8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x84080E4 Offset: 0x84080E4 VA: 0x84080E4
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x840CB68 Offset: 0x840CB68 VA: 0x840CB68
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227F08 Offset: 0x8227F08 VA: 0x8227F08
	|-List<ArraySegment<byte>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x822C8A0 Offset: 0x822C8A0 VA: 0x822C8A0
	|-List<IntervalTree.Entry<object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8231514 Offset: 0x8231514 VA: 0x8231514
	|-List<KeyValuePair<Bounds, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8235FA0 Offset: 0x8235FA0 VA: 0x8235FA0
	|-List<KeyValuePair<byte, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x823A78C Offset: 0x823A78C VA: 0x823A78C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x823F218 Offset: 0x823F218 VA: 0x823F218
	|-List<KeyValuePair<int, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8243A04 Offset: 0x8243A04 VA: 0x8243A04
	|-List<KeyValuePair<int, short>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82481F0 Offset: 0x82481F0 VA: 0x82481F0
	|-List<KeyValuePair<int, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x824C9DC Offset: 0x824C9DC VA: 0x824C9DC
	|-List<KeyValuePair<int, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8251398 Offset: 0x8251398 VA: 0x8251398
	|-List<KeyValuePair<int, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8255B84 Offset: 0x8255B84 VA: 0x8255B84
	|-List<KeyValuePair<long, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x825A540 Offset: 0x825A540 VA: 0x825A540
	|-List<KeyValuePair<object, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x825EED8 Offset: 0x825EED8 VA: 0x825EED8
	|-List<KeyValuePair<object, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8263870 Offset: 0x8263870 VA: 0x8263870
	|-List<KeyValuePair<object, long>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8268208 Offset: 0x8268208 VA: 0x8268208
	|-List<KeyValuePair<object, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x826CBA0 Offset: 0x826CBA0 VA: 0x826CBA0
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x827155C Offset: 0x827155C VA: 0x827155C
	|-List<KeyValuePair<float, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8275F18 Offset: 0x8275F18 VA: 0x8275F18
	|-List<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x827A704 Offset: 0x827A704 VA: 0x827A704
	|-List<KeyValuePair<uint, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x827EEF0 Offset: 0x827EEF0 VA: 0x827EEF0
	|-List<KeyValuePair<uint, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82838AC Offset: 0x82838AC VA: 0x82838AC
	|-List<KeyValuePair<uint, uint>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8288098 Offset: 0x8288098 VA: 0x8288098
	|-List<KeyValuePair<Vector3, float>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x828CC94 Offset: 0x828CC94 VA: 0x828CC94
	|-List<ValueTuple<object, object, float>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8291924 Offset: 0x8291924 VA: 0x8291924
	|-List<AnimatorClipInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8296110 Offset: 0x8296110 VA: 0x8296110
	|-List<AnimatorClipInfoEx>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x829AB0C Offset: 0x829AB0C VA: 0x829AB0C
	|-List<BoneWeight>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x829F538 Offset: 0x829F538 VA: 0x829F538
	|-List<bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82A3D10 Offset: 0x82A3D10 VA: 0x82A3D10
	|-List<Bounds>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82A8944 Offset: 0x82A8944 VA: 0x82A8944
	|-List<byte>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82AD128 Offset: 0x82AD128 VA: 0x82AD128
	|-List<char>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82B190C Offset: 0x82B190C VA: 0x82B190C
	|-List<Color>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82B6508 Offset: 0x82B6508 VA: 0x82B6508
	|-List<Color32>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82BAD08 Offset: 0x82BAD08 VA: 0x82BAD08
	|-List<CombineInstance>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82BFDC4 Offset: 0x82BFDC4 VA: 0x82BFDC4
	|-List<ConstraintSource>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82C475C Offset: 0x82C475C VA: 0x82C475C
	|-List<double>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82C9008 Offset: 0x82C9008 VA: 0x82C9008
	|-List<EntityInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82CDC7C Offset: 0x82CDC7C VA: 0x82CDC7C
	|-List<FCoroutine>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82D2614 Offset: 0x82D2614 VA: 0x82D2614
	|-List<Frame>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82D7098 Offset: 0x82D7098 VA: 0x82D7098
	|-List<HMGPJFPFGNN>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82DBCCC Offset: 0x82DBCCC VA: 0x82DBCCC
	|-List<short>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82E04A8 Offset: 0x82E04A8 VA: 0x82E04A8
	|-List<int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82E4C90 Offset: 0x82E4C90 VA: 0x82E4C90
	|-List<Int32Enum>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82E9478 Offset: 0x82E9478 VA: 0x82E9478
	|-List<long>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82EDC5C Offset: 0x82EDC5C VA: 0x82EDC5C
	|-List<IntPtr>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82F2440 Offset: 0x82F2440 VA: 0x82F2440
	|-List<IntervalNode>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82F6D9C Offset: 0x82F6D9C VA: 0x82F6D9C
	|-List<IntervalTreeNode>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x82FB9D0 Offset: 0x82FB9D0 VA: 0x82FB9D0
	|-List<Matrix4x4>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8300618 Offset: 0x8300618 VA: 0x8300618
	|-List<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8304E98 Offset: 0x8304E98 VA: 0x8304E98
	|-List<Playable>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83097F4 Offset: 0x83097F4 VA: 0x83097F4
	|-List<PlayableBinding>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x830E278 Offset: 0x830E278 VA: 0x830E278
	|-List<PropertyMetadata>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8312F08 Offset: 0x8312F08 VA: 0x8312F08
	|-List<PropertyMetadata>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8317B98 Offset: 0x8317B98 VA: 0x8317B98
	|-List<Quaternion>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x831C794 Offset: 0x831C794 VA: 0x831C794
	|-List<RaycastHit>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8321410 Offset: 0x8321410 VA: 0x8321410
	|-List<RaycastHit2D>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8326074 Offset: 0x8326074 VA: 0x8326074
	|-List<Rect>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x832AC70 Offset: 0x832AC70 VA: 0x832AC70
	|-List<ResourceID>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x832F470 Offset: 0x832F470 VA: 0x832F470
	|-List<sbyte>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8333C4C Offset: 0x8333C4C VA: 0x8333C4C
	|-List<Scene>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x833844C Offset: 0x833844C VA: 0x833844C
	|-List<float>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x833CCF8 Offset: 0x833CCF8 VA: 0x833CCF8
	|-List<SphericalHarmonicsL2>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8341DC4 Offset: 0x8341DC4 VA: 0x8341DC4
	|-List<SubMeshDescriptor>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x837A280 Offset: 0x837A280 VA: 0x837A280
	|-List<UGCBytecodeInstruction>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x837EEB4 Offset: 0x837EEB4 VA: 0x837EEB4
	|-List<UIVertex>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8383F80 Offset: 0x8383F80 VA: 0x8383F80
	|-List<UInt128>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83888D8 Offset: 0x83888D8 VA: 0x83888D8
	|-List<ushort>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x838D0BC Offset: 0x838D0BC VA: 0x838D0BC
	|-List<uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83918A4 Offset: 0x83918A4 VA: 0x83918A4
	|-List<UInt32Enum>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x839608C Offset: 0x839608C VA: 0x839608C
	|-List<ulong>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x839A870 Offset: 0x839A870 VA: 0x839A870
	|-List<Vector2>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x839F22C Offset: 0x839F22C VA: 0x839F22C
	|-List<Vector2Int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83A3A18 Offset: 0x83A3A18 VA: 0x83A3A18
	|-List<Vector3>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83A85DC Offset: 0x83A85DC VA: 0x83A85DC
	|-List<Vector4>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83AD1D8 Offset: 0x83AD1D8 VA: 0x83AD1D8
	|-List<VertexAttributeDescriptor>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83B1B78 Offset: 0x83B1B78 VA: 0x83B1B78
	|-List<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83B88E8 Offset: 0x83B88E8 VA: 0x83B88E8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83BD2A4 Offset: 0x83BD2A4 VA: 0x83BD2A4
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83C20B0 Offset: 0x83C20B0 VA: 0x83C20B0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83C6A0C Offset: 0x83C6A0C VA: 0x83C6A0C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83CB670 Offset: 0x83CB670 VA: 0x83CB670
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83D002C Offset: 0x83D002C VA: 0x83D002C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83D49C4 Offset: 0x83D49C4 VA: 0x83D49C4
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83D91B0 Offset: 0x83D91B0 VA: 0x83D91B0
	|-List<LightmapStorage.RendererInfo>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83DDC34 Offset: 0x83DDC34 VA: 0x83DDC34
	|-List<ParticleSystem.Particle>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83E2F04 Offset: 0x83E2F04 VA: 0x83E2F04
	|-List<Player.MHCOMBHKKMK>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83E7BA4 Offset: 0x83E7BA4 VA: 0x83E7BA4
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83EC3A4 Offset: 0x83EC3A4 VA: 0x83EC3A4
	|-List<RegexCharClass.SingleRange>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83F0B98 Offset: 0x83F0B98 VA: 0x83F0B98
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83F5830 Offset: 0x83F5830 VA: 0x83F5830
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83FA4C0 Offset: 0x83FA4C0 VA: 0x83FA4C0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x83FEE7C Offset: 0x83FEE7C VA: 0x83FEE7C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8403900 Offset: 0x8403900 VA: 0x8403900
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84080EC Offset: 0x84080EC VA: 0x84080EC
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x840CB70 Offset: 0x840CB70 VA: 0x840CB70
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227F10 Offset: 0x8227F10 VA: 0x8227F10
	|-List<ArraySegment<byte>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x822C8A8 Offset: 0x822C8A8 VA: 0x822C8A8
	|-List<IntervalTree.Entry<object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x823151C Offset: 0x823151C VA: 0x823151C
	|-List<KeyValuePair<Bounds, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8235FA8 Offset: 0x8235FA8 VA: 0x8235FA8
	|-List<KeyValuePair<byte, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x823A794 Offset: 0x823A794 VA: 0x823A794
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x823F220 Offset: 0x823F220 VA: 0x823F220
	|-List<KeyValuePair<int, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8243A0C Offset: 0x8243A0C VA: 0x8243A0C
	|-List<KeyValuePair<int, short>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82481F8 Offset: 0x82481F8 VA: 0x82481F8
	|-List<KeyValuePair<int, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x824C9E4 Offset: 0x824C9E4 VA: 0x824C9E4
	|-List<KeyValuePair<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82513A0 Offset: 0x82513A0 VA: 0x82513A0
	|-List<KeyValuePair<int, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8255B8C Offset: 0x8255B8C VA: 0x8255B8C
	|-List<KeyValuePair<long, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x825A548 Offset: 0x825A548 VA: 0x825A548
	|-List<KeyValuePair<object, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x825EEE0 Offset: 0x825EEE0 VA: 0x825EEE0
	|-List<KeyValuePair<object, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8263878 Offset: 0x8263878 VA: 0x8263878
	|-List<KeyValuePair<object, long>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8268210 Offset: 0x8268210 VA: 0x8268210
	|-List<KeyValuePair<object, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x826CBA8 Offset: 0x826CBA8 VA: 0x826CBA8
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8271564 Offset: 0x8271564 VA: 0x8271564
	|-List<KeyValuePair<float, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8275F20 Offset: 0x8275F20 VA: 0x8275F20
	|-List<KeyValuePair<uint, bool>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x827A70C Offset: 0x827A70C VA: 0x827A70C
	|-List<KeyValuePair<uint, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x827EEF8 Offset: 0x827EEF8 VA: 0x827EEF8
	|-List<KeyValuePair<uint, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82838B4 Offset: 0x82838B4 VA: 0x82838B4
	|-List<KeyValuePair<uint, uint>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82880A0 Offset: 0x82880A0 VA: 0x82880A0
	|-List<KeyValuePair<Vector3, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x828CC9C Offset: 0x828CC9C VA: 0x828CC9C
	|-List<ValueTuple<object, object, float>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x829192C Offset: 0x829192C VA: 0x829192C
	|-List<AnimatorClipInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8296118 Offset: 0x8296118 VA: 0x8296118
	|-List<AnimatorClipInfoEx>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x829AB14 Offset: 0x829AB14 VA: 0x829AB14
	|-List<BoneWeight>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x829F540 Offset: 0x829F540 VA: 0x829F540
	|-List<bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82A3D18 Offset: 0x82A3D18 VA: 0x82A3D18
	|-List<Bounds>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82A894C Offset: 0x82A894C VA: 0x82A894C
	|-List<byte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82AD130 Offset: 0x82AD130 VA: 0x82AD130
	|-List<char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82B1914 Offset: 0x82B1914 VA: 0x82B1914
	|-List<Color>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82B6510 Offset: 0x82B6510 VA: 0x82B6510
	|-List<Color32>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82BAD10 Offset: 0x82BAD10 VA: 0x82BAD10
	|-List<CombineInstance>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82BFDCC Offset: 0x82BFDCC VA: 0x82BFDCC
	|-List<ConstraintSource>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82C4764 Offset: 0x82C4764 VA: 0x82C4764
	|-List<double>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82C9010 Offset: 0x82C9010 VA: 0x82C9010
	|-List<EntityInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82CDC84 Offset: 0x82CDC84 VA: 0x82CDC84
	|-List<FCoroutine>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82D261C Offset: 0x82D261C VA: 0x82D261C
	|-List<Frame>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82D70A0 Offset: 0x82D70A0 VA: 0x82D70A0
	|-List<HMGPJFPFGNN>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82DBCD4 Offset: 0x82DBCD4 VA: 0x82DBCD4
	|-List<short>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82E04B0 Offset: 0x82E04B0 VA: 0x82E04B0
	|-List<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82E4C98 Offset: 0x82E4C98 VA: 0x82E4C98
	|-List<Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82E9480 Offset: 0x82E9480 VA: 0x82E9480
	|-List<long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82EDC64 Offset: 0x82EDC64 VA: 0x82EDC64
	|-List<IntPtr>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82F2448 Offset: 0x82F2448 VA: 0x82F2448
	|-List<IntervalNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82F6DA4 Offset: 0x82F6DA4 VA: 0x82F6DA4
	|-List<IntervalTreeNode>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x82FB9D8 Offset: 0x82FB9D8 VA: 0x82FB9D8
	|-List<Matrix4x4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8300620 Offset: 0x8300620 VA: 0x8300620
	|-List<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8304EA0 Offset: 0x8304EA0 VA: 0x8304EA0
	|-List<Playable>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83097FC Offset: 0x83097FC VA: 0x83097FC
	|-List<PlayableBinding>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x830E280 Offset: 0x830E280 VA: 0x830E280
	|-List<PropertyMetadata>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8312F10 Offset: 0x8312F10 VA: 0x8312F10
	|-List<PropertyMetadata>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8317BA0 Offset: 0x8317BA0 VA: 0x8317BA0
	|-List<Quaternion>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x831C79C Offset: 0x831C79C VA: 0x831C79C
	|-List<RaycastHit>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8321418 Offset: 0x8321418 VA: 0x8321418
	|-List<RaycastHit2D>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x832607C Offset: 0x832607C VA: 0x832607C
	|-List<Rect>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x832AC78 Offset: 0x832AC78 VA: 0x832AC78
	|-List<ResourceID>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x832F478 Offset: 0x832F478 VA: 0x832F478
	|-List<sbyte>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8333C54 Offset: 0x8333C54 VA: 0x8333C54
	|-List<Scene>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8338454 Offset: 0x8338454 VA: 0x8338454
	|-List<float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x833CD00 Offset: 0x833CD00 VA: 0x833CD00
	|-List<SphericalHarmonicsL2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8341DCC Offset: 0x8341DCC VA: 0x8341DCC
	|-List<SubMeshDescriptor>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x837A288 Offset: 0x837A288 VA: 0x837A288
	|-List<UGCBytecodeInstruction>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x837EEBC Offset: 0x837EEBC VA: 0x837EEBC
	|-List<UIVertex>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8383F88 Offset: 0x8383F88 VA: 0x8383F88
	|-List<UInt128>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83888E0 Offset: 0x83888E0 VA: 0x83888E0
	|-List<ushort>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x838D0C4 Offset: 0x838D0C4 VA: 0x838D0C4
	|-List<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83918AC Offset: 0x83918AC VA: 0x83918AC
	|-List<UInt32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8396094 Offset: 0x8396094 VA: 0x8396094
	|-List<ulong>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x839A878 Offset: 0x839A878 VA: 0x839A878
	|-List<Vector2>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x839F234 Offset: 0x839F234 VA: 0x839F234
	|-List<Vector2Int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83A3A20 Offset: 0x83A3A20 VA: 0x83A3A20
	|-List<Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83A85E4 Offset: 0x83A85E4 VA: 0x83A85E4
	|-List<Vector4>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83AD1E0 Offset: 0x83AD1E0 VA: 0x83AD1E0
	|-List<VertexAttributeDescriptor>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83B1B80 Offset: 0x83B1B80 VA: 0x83B1B80
	|-List<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83B88F0 Offset: 0x83B88F0 VA: 0x83B88F0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83BD2AC Offset: 0x83BD2AC VA: 0x83BD2AC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83C20B8 Offset: 0x83C20B8 VA: 0x83C20B8
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83C6A14 Offset: 0x83C6A14 VA: 0x83C6A14
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83CB678 Offset: 0x83CB678 VA: 0x83CB678
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83D0034 Offset: 0x83D0034 VA: 0x83D0034
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83D49CC Offset: 0x83D49CC VA: 0x83D49CC
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83D91B8 Offset: 0x83D91B8 VA: 0x83D91B8
	|-List<LightmapStorage.RendererInfo>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83DDC3C Offset: 0x83DDC3C VA: 0x83DDC3C
	|-List<ParticleSystem.Particle>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83E2F0C Offset: 0x83E2F0C VA: 0x83E2F0C
	|-List<Player.MHCOMBHKKMK>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83E7BAC Offset: 0x83E7BAC VA: 0x83E7BAC
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83EC3AC Offset: 0x83EC3AC VA: 0x83EC3AC
	|-List<RegexCharClass.SingleRange>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83F0BA0 Offset: 0x83F0BA0 VA: 0x83F0BA0
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83F5838 Offset: 0x83F5838 VA: 0x83F5838
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83FA4C8 Offset: 0x83FA4C8 VA: 0x83FA4C8
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x83FEE84 Offset: 0x83FEE84 VA: 0x83FEE84
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8403908 Offset: 0x8403908 VA: 0x8403908
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84080F4 Offset: 0x84080F4 VA: 0x84080F4
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x840CB78 Offset: 0x840CB78 VA: 0x840CB78
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227F98 Offset: 0x8227F98 VA: 0x8227F98
	|-List<ArraySegment<byte>>.get_Item
	|
	|-RVA: 0x822C930 Offset: 0x822C930 VA: 0x822C930
	|-List<IntervalTree.Entry<object>>.get_Item
	|
	|-RVA: 0x82315A4 Offset: 0x82315A4 VA: 0x82315A4
	|-List<KeyValuePair<Bounds, object>>.get_Item
	|
	|-RVA: 0x8236030 Offset: 0x8236030 VA: 0x8236030
	|-List<KeyValuePair<byte, uint>>.get_Item
	|
	|-RVA: 0x823A81C Offset: 0x823A81C VA: 0x823A81C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.get_Item
	|
	|-RVA: 0x823F2A8 Offset: 0x823F2A8 VA: 0x823F2A8
	|-List<KeyValuePair<int, bool>>.get_Item
	|
	|-RVA: 0x8243A94 Offset: 0x8243A94 VA: 0x8243A94
	|-List<KeyValuePair<int, short>>.get_Item
	|
	|-RVA: 0x8248280 Offset: 0x8248280 VA: 0x8248280
	|-List<KeyValuePair<int, int>>.get_Item
	|
	|-RVA: 0x824CA6C Offset: 0x824CA6C VA: 0x824CA6C
	|-List<KeyValuePair<int, object>>.get_Item
	|
	|-RVA: 0x8251428 Offset: 0x8251428 VA: 0x8251428
	|-List<KeyValuePair<int, uint>>.get_Item
	|
	|-RVA: 0x8255C14 Offset: 0x8255C14 VA: 0x8255C14
	|-List<KeyValuePair<long, object>>.get_Item
	|
	|-RVA: 0x825A5D0 Offset: 0x825A5D0 VA: 0x825A5D0
	|-List<KeyValuePair<object, bool>>.get_Item
	|
	|-RVA: 0x825EF68 Offset: 0x825EF68 VA: 0x825EF68
	|-List<KeyValuePair<object, int>>.get_Item
	|
	|-RVA: 0x8263900 Offset: 0x8263900 VA: 0x8263900
	|-List<KeyValuePair<object, long>>.get_Item
	|
	|-RVA: 0x8268298 Offset: 0x8268298 VA: 0x8268298
	|-List<KeyValuePair<object, object>>.get_Item
	|
	|-RVA: 0x826CC30 Offset: 0x826CC30 VA: 0x826CC30
	|-List<KeyValuePair<ResourceID, object>>.get_Item
	|
	|-RVA: 0x82715EC Offset: 0x82715EC VA: 0x82715EC
	|-List<KeyValuePair<float, object>>.get_Item
	|
	|-RVA: 0x8275FA8 Offset: 0x8275FA8 VA: 0x8275FA8
	|-List<KeyValuePair<uint, bool>>.get_Item
	|
	|-RVA: 0x827A794 Offset: 0x827A794 VA: 0x827A794
	|-List<KeyValuePair<uint, int>>.get_Item
	|
	|-RVA: 0x827EF80 Offset: 0x827EF80 VA: 0x827EF80
	|-List<KeyValuePair<uint, object>>.get_Item
	|
	|-RVA: 0x828393C Offset: 0x828393C VA: 0x828393C
	|-List<KeyValuePair<uint, uint>>.get_Item
	|
	|-RVA: 0x8288128 Offset: 0x8288128 VA: 0x8288128
	|-List<KeyValuePair<Vector3, float>>.get_Item
	|
	|-RVA: 0x828CD24 Offset: 0x828CD24 VA: 0x828CD24
	|-List<ValueTuple<object, object, float>>.get_Item
	|
	|-RVA: 0x82919B4 Offset: 0x82919B4 VA: 0x82919B4
	|-List<AnimatorClipInfo>.get_Item
	|
	|-RVA: 0x82961A0 Offset: 0x82961A0 VA: 0x82961A0
	|-List<AnimatorClipInfoEx>.get_Item
	|
	|-RVA: 0x829AB9C Offset: 0x829AB9C VA: 0x829AB9C
	|-List<BoneWeight>.get_Item
	|
	|-RVA: 0x829F5C8 Offset: 0x829F5C8 VA: 0x829F5C8
	|-List<bool>.get_Item
	|
	|-RVA: 0x82A3DA0 Offset: 0x82A3DA0 VA: 0x82A3DA0
	|-List<Bounds>.get_Item
	|
	|-RVA: 0x82A89D4 Offset: 0x82A89D4 VA: 0x82A89D4
	|-List<byte>.get_Item
	|
	|-RVA: 0x82AD1B8 Offset: 0x82AD1B8 VA: 0x82AD1B8
	|-List<char>.get_Item
	|
	|-RVA: 0x82B199C Offset: 0x82B199C VA: 0x82B199C
	|-List<Color>.get_Item
	|
	|-RVA: 0x82B6598 Offset: 0x82B6598 VA: 0x82B6598
	|-List<Color32>.get_Item
	|
	|-RVA: 0x82BAD98 Offset: 0x82BAD98 VA: 0x82BAD98
	|-List<CombineInstance>.get_Item
	|
	|-RVA: 0x82BFE54 Offset: 0x82BFE54 VA: 0x82BFE54
	|-List<ConstraintSource>.get_Item
	|
	|-RVA: 0x82C47EC Offset: 0x82C47EC VA: 0x82C47EC
	|-List<double>.get_Item
	|
	|-RVA: 0x82C9098 Offset: 0x82C9098 VA: 0x82C9098
	|-List<EntityInfo>.get_Item
	|
	|-RVA: 0x82CDD0C Offset: 0x82CDD0C VA: 0x82CDD0C
	|-List<FCoroutine>.get_Item
	|
	|-RVA: 0x82D26A4 Offset: 0x82D26A4 VA: 0x82D26A4
	|-List<Frame>.get_Item
	|
	|-RVA: 0x82D7128 Offset: 0x82D7128 VA: 0x82D7128
	|-List<HMGPJFPFGNN>.get_Item
	|
	|-RVA: 0x82DBD5C Offset: 0x82DBD5C VA: 0x82DBD5C
	|-List<short>.get_Item
	|
	|-RVA: 0x82E0538 Offset: 0x82E0538 VA: 0x82E0538
	|-List<int>.get_Item
	|
	|-RVA: 0x82E4D20 Offset: 0x82E4D20 VA: 0x82E4D20
	|-List<Int32Enum>.get_Item
	|
	|-RVA: 0x82E9508 Offset: 0x82E9508 VA: 0x82E9508
	|-List<long>.get_Item
	|
	|-RVA: 0x82EDCEC Offset: 0x82EDCEC VA: 0x82EDCEC
	|-List<IntPtr>.get_Item
	|
	|-RVA: 0x82F24D0 Offset: 0x82F24D0 VA: 0x82F24D0
	|-List<IntervalNode>.get_Item
	|
	|-RVA: 0x82F6E2C Offset: 0x82F6E2C VA: 0x82F6E2C
	|-List<IntervalTreeNode>.get_Item
	|
	|-RVA: 0x82FBA60 Offset: 0x82FBA60 VA: 0x82FBA60
	|-List<Matrix4x4>.get_Item
	|
	|-RVA: 0x83006A8 Offset: 0x83006A8 VA: 0x83006A8
	|-List<object>.get_Item
	|
	|-RVA: 0x8304F28 Offset: 0x8304F28 VA: 0x8304F28
	|-List<Playable>.get_Item
	|
	|-RVA: 0x8309884 Offset: 0x8309884 VA: 0x8309884
	|-List<PlayableBinding>.get_Item
	|
	|-RVA: 0x830E308 Offset: 0x830E308 VA: 0x830E308
	|-List<PropertyMetadata>.get_Item
	|
	|-RVA: 0x8312F98 Offset: 0x8312F98 VA: 0x8312F98
	|-List<PropertyMetadata>.get_Item
	|
	|-RVA: 0x8317C28 Offset: 0x8317C28 VA: 0x8317C28
	|-List<Quaternion>.get_Item
	|
	|-RVA: 0x831C824 Offset: 0x831C824 VA: 0x831C824
	|-List<RaycastHit>.get_Item
	|
	|-RVA: 0x83214A0 Offset: 0x83214A0 VA: 0x83214A0
	|-List<RaycastHit2D>.get_Item
	|
	|-RVA: 0x8326104 Offset: 0x8326104 VA: 0x8326104
	|-List<Rect>.get_Item
	|
	|-RVA: 0x832AD00 Offset: 0x832AD00 VA: 0x832AD00
	|-List<ResourceID>.get_Item
	|
	|-RVA: 0x832F500 Offset: 0x832F500 VA: 0x832F500
	|-List<sbyte>.get_Item
	|
	|-RVA: 0x8333CDC Offset: 0x8333CDC VA: 0x8333CDC
	|-List<Scene>.get_Item
	|
	|-RVA: 0x83384DC Offset: 0x83384DC VA: 0x83384DC
	|-List<float>.get_Item
	|
	|-RVA: 0x833CD88 Offset: 0x833CD88 VA: 0x833CD88
	|-List<SphericalHarmonicsL2>.get_Item
	|
	|-RVA: 0x8341E54 Offset: 0x8341E54 VA: 0x8341E54
	|-List<SubMeshDescriptor>.get_Item
	|
	|-RVA: 0x837A310 Offset: 0x837A310 VA: 0x837A310
	|-List<UGCBytecodeInstruction>.get_Item
	|
	|-RVA: 0x837EF44 Offset: 0x837EF44 VA: 0x837EF44
	|-List<UIVertex>.get_Item
	|
	|-RVA: 0x8384010 Offset: 0x8384010 VA: 0x8384010
	|-List<UInt128>.get_Item
	|
	|-RVA: 0x8388968 Offset: 0x8388968 VA: 0x8388968
	|-List<ushort>.get_Item
	|
	|-RVA: 0x838D14C Offset: 0x838D14C VA: 0x838D14C
	|-List<uint>.get_Item
	|
	|-RVA: 0x8391934 Offset: 0x8391934 VA: 0x8391934
	|-List<UInt32Enum>.get_Item
	|
	|-RVA: 0x839611C Offset: 0x839611C VA: 0x839611C
	|-List<ulong>.get_Item
	|
	|-RVA: 0x839A900 Offset: 0x839A900 VA: 0x839A900
	|-List<Vector2>.get_Item
	|
	|-RVA: 0x839F2BC Offset: 0x839F2BC VA: 0x839F2BC
	|-List<Vector2Int>.get_Item
	|
	|-RVA: 0x83A3AA8 Offset: 0x83A3AA8 VA: 0x83A3AA8
	|-List<Vector3>.get_Item
	|
	|-RVA: 0x83A866C Offset: 0x83A866C VA: 0x83A866C
	|-List<Vector4>.get_Item
	|
	|-RVA: 0x83AD268 Offset: 0x83AD268 VA: 0x83AD268
	|-List<VertexAttributeDescriptor>.get_Item
	|
	|-RVA: 0x83B1C08 Offset: 0x83B1C08 VA: 0x83B1C08
	|-List<__Il2CppFullySharedGenericType>.get_Item
	|
	|-RVA: 0x83B8978 Offset: 0x83B8978 VA: 0x83B8978
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.get_Item
	|
	|-RVA: 0x83BD334 Offset: 0x83BD334 VA: 0x83BD334
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.get_Item
	|
	|-RVA: 0x83C2140 Offset: 0x83C2140 VA: 0x83C2140
	|-List<AdminAbuseChatHistoryFeed.StableKey>.get_Item
	|
	|-RVA: 0x83C6A9C Offset: 0x83C6A9C VA: 0x83C6A9C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.get_Item
	|
	|-RVA: 0x83CB700 Offset: 0x83CB700 VA: 0x83CB700
	|-List<BeforeRenderHelper.OrderBlock>.get_Item
	|
	|-RVA: 0x83D00BC Offset: 0x83D00BC VA: 0x83D00BC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.get_Item
	|
	|-RVA: 0x83D4A54 Offset: 0x83D4A54 VA: 0x83D4A54
	|-List<GrassSystem.GrassBufferInfo>.get_Item
	|
	|-RVA: 0x83D9240 Offset: 0x83D9240 VA: 0x83D9240
	|-List<LightmapStorage.RendererInfo>.get_Item
	|
	|-RVA: 0x83DDCC4 Offset: 0x83DDCC4 VA: 0x83DDCC4
	|-List<ParticleSystem.Particle>.get_Item
	|
	|-RVA: 0x83E2F94 Offset: 0x83E2F94 VA: 0x83E2F94
	|-List<Player.MHCOMBHKKMK>.get_Item
	|
	|-RVA: 0x83E7C34 Offset: 0x83E7C34 VA: 0x83E7C34
	|-List<PlayerAudioComponent.LACMABJNPLK>.get_Item
	|
	|-RVA: 0x83EC434 Offset: 0x83EC434 VA: 0x83EC434
	|-List<RegexCharClass.SingleRange>.get_Item
	|
	|-RVA: 0x83F0C28 Offset: 0x83F0C28 VA: 0x83F0C28
	|-List<TimeNotificationBehaviour.NotificationEntry>.get_Item
	|
	|-RVA: 0x83F58C0 Offset: 0x83F58C0 VA: 0x83F58C0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.get_Item
	|
	|-RVA: 0x83FA550 Offset: 0x83FA550 VA: 0x83FA550
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Item
	|
	|-RVA: 0x83FEF0C Offset: 0x83FEF0C VA: 0x83FEF0C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.get_Item
	|
	|-RVA: 0x8403990 Offset: 0x8403990 VA: 0x8403990
	|-List<UIModelAdminAbuse.PlayerStateBuff>.get_Item
	|
	|-RVA: 0x840817C Offset: 0x840817C VA: 0x840817C
	|-List<UIPanel.NativeDrawCallRange>.get_Item
	|
	|-RVA: 0x840CC00 Offset: 0x840CC00 VA: 0x840CC00
	|-List<UnitySynchronizationContext.WorkRequest>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8227FF0 Offset: 0x8227FF0 VA: 0x8227FF0
	|-List<ArraySegment<byte>>.set_Item
	|
	|-RVA: 0x822C9A4 Offset: 0x822C9A4 VA: 0x822C9A4
	|-List<IntervalTree.Entry<object>>.set_Item
	|
	|-RVA: 0x8231610 Offset: 0x8231610 VA: 0x8231610
	|-List<KeyValuePair<Bounds, object>>.set_Item
	|
	|-RVA: 0x8236088 Offset: 0x8236088 VA: 0x8236088
	|-List<KeyValuePair<byte, uint>>.set_Item
	|
	|-RVA: 0x823A888 Offset: 0x823A888 VA: 0x823A888
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.set_Item
	|
	|-RVA: 0x823F300 Offset: 0x823F300 VA: 0x823F300
	|-List<KeyValuePair<int, bool>>.set_Item
	|
	|-RVA: 0x8243AEC Offset: 0x8243AEC VA: 0x8243AEC
	|-List<KeyValuePair<int, short>>.set_Item
	|
	|-RVA: 0x82482D8 Offset: 0x82482D8 VA: 0x82482D8
	|-List<KeyValuePair<int, int>>.set_Item
	|
	|-RVA: 0x824CAC4 Offset: 0x824CAC4 VA: 0x824CAC4
	|-List<KeyValuePair<int, object>>.set_Item
	|
	|-RVA: 0x8251480 Offset: 0x8251480 VA: 0x8251480
	|-List<KeyValuePair<int, uint>>.set_Item
	|
	|-RVA: 0x8255C6C Offset: 0x8255C6C VA: 0x8255C6C
	|-List<KeyValuePair<long, object>>.set_Item
	|
	|-RVA: 0x825A628 Offset: 0x825A628 VA: 0x825A628
	|-List<KeyValuePair<object, bool>>.set_Item
	|
	|-RVA: 0x825EFC0 Offset: 0x825EFC0 VA: 0x825EFC0
	|-List<KeyValuePair<object, int>>.set_Item
	|
	|-RVA: 0x8263958 Offset: 0x8263958 VA: 0x8263958
	|-List<KeyValuePair<object, long>>.set_Item
	|
	|-RVA: 0x82682F0 Offset: 0x82682F0 VA: 0x82682F0
	|-List<KeyValuePair<object, object>>.set_Item
	|
	|-RVA: 0x826CC88 Offset: 0x826CC88 VA: 0x826CC88
	|-List<KeyValuePair<ResourceID, object>>.set_Item
	|
	|-RVA: 0x8271644 Offset: 0x8271644 VA: 0x8271644
	|-List<KeyValuePair<float, object>>.set_Item
	|
	|-RVA: 0x8276000 Offset: 0x8276000 VA: 0x8276000
	|-List<KeyValuePair<uint, bool>>.set_Item
	|
	|-RVA: 0x827A7EC Offset: 0x827A7EC VA: 0x827A7EC
	|-List<KeyValuePair<uint, int>>.set_Item
	|
	|-RVA: 0x827EFD8 Offset: 0x827EFD8 VA: 0x827EFD8
	|-List<KeyValuePair<uint, object>>.set_Item
	|
	|-RVA: 0x8283994 Offset: 0x8283994 VA: 0x8283994
	|-List<KeyValuePair<uint, uint>>.set_Item
	|
	|-RVA: 0x8288184 Offset: 0x8288184 VA: 0x8288184
	|-List<KeyValuePair<Vector3, float>>.set_Item
	|
	|-RVA: 0x828CD98 Offset: 0x828CD98 VA: 0x828CD98
	|-List<ValueTuple<object, object, float>>.set_Item
	|
	|-RVA: 0x8291A0C Offset: 0x8291A0C VA: 0x8291A0C
	|-List<AnimatorClipInfo>.set_Item
	|
	|-RVA: 0x8296200 Offset: 0x8296200 VA: 0x8296200
	|-List<AnimatorClipInfoEx>.set_Item
	|
	|-RVA: 0x829AC08 Offset: 0x829AC08 VA: 0x829AC08
	|-List<BoneWeight>.set_Item
	|
	|-RVA: 0x829F620 Offset: 0x829F620 VA: 0x829F620
	|-List<bool>.set_Item
	|
	|-RVA: 0x82A3E14 Offset: 0x82A3E14 VA: 0x82A3E14
	|-List<Bounds>.set_Item
	|
	|-RVA: 0x82A8A2C Offset: 0x82A8A2C VA: 0x82A8A2C
	|-List<byte>.set_Item
	|
	|-RVA: 0x82AD210 Offset: 0x82AD210 VA: 0x82AD210
	|-List<char>.set_Item
	|
	|-RVA: 0x82B19F8 Offset: 0x82B19F8 VA: 0x82B19F8
	|-List<Color>.set_Item
	|
	|-RVA: 0x82B65F0 Offset: 0x82B65F0 VA: 0x82B65F0
	|-List<Color32>.set_Item
	|
	|-RVA: 0x82BAE1C Offset: 0x82BAE1C VA: 0x82BAE1C
	|-List<CombineInstance>.set_Item
	|
	|-RVA: 0x82BFEAC Offset: 0x82BFEAC VA: 0x82BFEAC
	|-List<ConstraintSource>.set_Item
	|
	|-RVA: 0x82C4844 Offset: 0x82C4844 VA: 0x82C4844
	|-List<double>.set_Item
	|
	|-RVA: 0x82C910C Offset: 0x82C910C VA: 0x82C910C
	|-List<EntityInfo>.set_Item
	|
	|-RVA: 0x82CDD64 Offset: 0x82CDD64 VA: 0x82CDD64
	|-List<FCoroutine>.set_Item
	|
	|-RVA: 0x82D2710 Offset: 0x82D2710 VA: 0x82D2710
	|-List<Frame>.set_Item
	|
	|-RVA: 0x82D719C Offset: 0x82D719C VA: 0x82D719C
	|-List<HMGPJFPFGNN>.set_Item
	|
	|-RVA: 0x82DBDB4 Offset: 0x82DBDB4 VA: 0x82DBDB4
	|-List<short>.set_Item
	|
	|-RVA: 0x82E0590 Offset: 0x82E0590 VA: 0x82E0590
	|-List<int>.set_Item
	|
	|-RVA: 0x82E4D78 Offset: 0x82E4D78 VA: 0x82E4D78
	|-List<Int32Enum>.set_Item
	|
	|-RVA: 0x82E9560 Offset: 0x82E9560 VA: 0x82E9560
	|-List<long>.set_Item
	|
	|-RVA: 0x82EDD44 Offset: 0x82EDD44 VA: 0x82EDD44
	|-List<IntPtr>.set_Item
	|
	|-RVA: 0x82F2528 Offset: 0x82F2528 VA: 0x82F2528
	|-List<IntervalNode>.set_Item
	|
	|-RVA: 0x82F6EA0 Offset: 0x82F6EA0 VA: 0x82F6EA0
	|-List<IntervalTreeNode>.set_Item
	|
	|-RVA: 0x82FBAD4 Offset: 0x82FBAD4 VA: 0x82FBAD4
	|-List<Matrix4x4>.set_Item
	|
	|-RVA: 0x8300700 Offset: 0x8300700 VA: 0x8300700
	|-List<object>.set_Item
	|
	|-RVA: 0x8304F80 Offset: 0x8304F80 VA: 0x8304F80
	|-List<Playable>.set_Item
	|
	|-RVA: 0x83098F0 Offset: 0x83098F0 VA: 0x83098F0
	|-List<PlayableBinding>.set_Item
	|
	|-RVA: 0x830E37C Offset: 0x830E37C VA: 0x830E37C
	|-List<PropertyMetadata>.set_Item
	|
	|-RVA: 0x831300C Offset: 0x831300C VA: 0x831300C
	|-List<PropertyMetadata>.set_Item
	|
	|-RVA: 0x8317C84 Offset: 0x8317C84 VA: 0x8317C84
	|-List<Quaternion>.set_Item
	|
	|-RVA: 0x831C898 Offset: 0x831C898 VA: 0x831C898
	|-List<RaycastHit>.set_Item
	|
	|-RVA: 0x8321514 Offset: 0x8321514 VA: 0x8321514
	|-List<RaycastHit2D>.set_Item
	|
	|-RVA: 0x8326160 Offset: 0x8326160 VA: 0x8326160
	|-List<Rect>.set_Item
	|
	|-RVA: 0x832AD58 Offset: 0x832AD58 VA: 0x832AD58
	|-List<ResourceID>.set_Item
	|
	|-RVA: 0x832F558 Offset: 0x832F558 VA: 0x832F558
	|-List<sbyte>.set_Item
	|
	|-RVA: 0x8333D34 Offset: 0x8333D34 VA: 0x8333D34
	|-List<Scene>.set_Item
	|
	|-RVA: 0x8338534 Offset: 0x8338534 VA: 0x8338534
	|-List<float>.set_Item
	|
	|-RVA: 0x833CE0C Offset: 0x833CE0C VA: 0x833CE0C
	|-List<SphericalHarmonicsL2>.set_Item
	|
	|-RVA: 0x8341EC8 Offset: 0x8341EC8 VA: 0x8341EC8
	|-List<SubMeshDescriptor>.set_Item
	|
	|-RVA: 0x837A384 Offset: 0x837A384 VA: 0x837A384
	|-List<UGCBytecodeInstruction>.set_Item
	|
	|-RVA: 0x837EFC8 Offset: 0x837EFC8 VA: 0x837EFC8
	|-List<UIVertex>.set_Item
	|
	|-RVA: 0x8384068 Offset: 0x8384068 VA: 0x8384068
	|-List<UInt128>.set_Item
	|
	|-RVA: 0x83889C0 Offset: 0x83889C0 VA: 0x83889C0
	|-List<ushort>.set_Item
	|
	|-RVA: 0x838D1A4 Offset: 0x838D1A4 VA: 0x838D1A4
	|-List<uint>.set_Item
	|
	|-RVA: 0x839198C Offset: 0x839198C VA: 0x839198C
	|-List<UInt32Enum>.set_Item
	|
	|-RVA: 0x8396174 Offset: 0x8396174 VA: 0x8396174
	|-List<ulong>.set_Item
	|
	|-RVA: 0x839A958 Offset: 0x839A958 VA: 0x839A958
	|-List<Vector2>.set_Item
	|
	|-RVA: 0x839F314 Offset: 0x839F314 VA: 0x839F314
	|-List<Vector2Int>.set_Item
	|
	|-RVA: 0x83A3B08 Offset: 0x83A3B08 VA: 0x83A3B08
	|-List<Vector3>.set_Item
	|
	|-RVA: 0x83A86C8 Offset: 0x83A86C8 VA: 0x83A86C8
	|-List<Vector4>.set_Item
	|
	|-RVA: 0x83AD2C0 Offset: 0x83AD2C0 VA: 0x83AD2C0
	|-List<VertexAttributeDescriptor>.set_Item
	|
	|-RVA: 0x83B1CBC Offset: 0x83B1CBC VA: 0x83B1CBC
	|-List<__Il2CppFullySharedGenericType>.set_Item
	|
	|-RVA: 0x83B89D0 Offset: 0x83B89D0 VA: 0x83B89D0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.set_Item
	|
	|-RVA: 0x83BD3A4 Offset: 0x83BD3A4 VA: 0x83BD3A4
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.set_Item
	|
	|-RVA: 0x83C2198 Offset: 0x83C2198 VA: 0x83C2198
	|-List<AdminAbuseChatHistoryFeed.StableKey>.set_Item
	|
	|-RVA: 0x83C6B10 Offset: 0x83C6B10 VA: 0x83C6B10
	|-List<AnimationOutputWeightProcessor.WeightInfo>.set_Item
	|
	|-RVA: 0x83CB758 Offset: 0x83CB758 VA: 0x83CB758
	|-List<BeforeRenderHelper.OrderBlock>.set_Item
	|
	|-RVA: 0x83D0114 Offset: 0x83D0114 VA: 0x83D0114
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.set_Item
	|
	|-RVA: 0x83D4AAC Offset: 0x83D4AAC VA: 0x83D4AAC
	|-List<GrassSystem.GrassBufferInfo>.set_Item
	|
	|-RVA: 0x83D92AC Offset: 0x83D92AC VA: 0x83D92AC
	|-List<LightmapStorage.RendererInfo>.set_Item
	|
	|-RVA: 0x83DDD50 Offset: 0x83DDD50 VA: 0x83DDD50
	|-List<ParticleSystem.Particle>.set_Item
	|
	|-RVA: 0x83E3008 Offset: 0x83E3008 VA: 0x83E3008
	|-List<Player.MHCOMBHKKMK>.set_Item
	|
	|-RVA: 0x83E7C8C Offset: 0x83E7C8C VA: 0x83E7C8C
	|-List<PlayerAudioComponent.LACMABJNPLK>.set_Item
	|
	|-RVA: 0x83EC48C Offset: 0x83EC48C VA: 0x83EC48C
	|-List<RegexCharClass.SingleRange>.set_Item
	|
	|-RVA: 0x83F0C9C Offset: 0x83F0C9C VA: 0x83F0C9C
	|-List<TimeNotificationBehaviour.NotificationEntry>.set_Item
	|
	|-RVA: 0x83F5934 Offset: 0x83F5934 VA: 0x83F5934
	|-List<UGCAssetProviderStore.IndexFileCandidate>.set_Item
	|
	|-RVA: 0x83FA5A8 Offset: 0x83FA5A8 VA: 0x83FA5A8
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.set_Item
	|
	|-RVA: 0x83FEF78 Offset: 0x83FEF78 VA: 0x83FEF78
	|-List<UIInGameScene.ItemMarkOverlapEntry>.set_Item
	|
	|-RVA: 0x84039E8 Offset: 0x84039E8 VA: 0x84039E8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.set_Item
	|
	|-RVA: 0x84081E8 Offset: 0x84081E8 VA: 0x84081E8
	|-List<UIPanel.NativeDrawCallRange>.set_Item
	|
	|-RVA: 0x840CC74 Offset: 0x840CC74 VA: 0x840CC74
	|-List<UnitySynchronizationContext.WorkRequest>.set_Item
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822806C Offset: 0x822806C VA: 0x822806C
	|-List<ArraySegment<byte>>.IsCompatibleObject
	|
	|-RVA: 0x822CA2C Offset: 0x822CA2C VA: 0x822CA2C
	|-List<IntervalTree.Entry<object>>.IsCompatibleObject
	|
	|-RVA: 0x8231694 Offset: 0x8231694 VA: 0x8231694
	|-List<KeyValuePair<Bounds, object>>.IsCompatibleObject
	|
	|-RVA: 0x82360F8 Offset: 0x82360F8 VA: 0x82360F8
	|-List<KeyValuePair<byte, uint>>.IsCompatibleObject
	|
	|-RVA: 0x823A90C Offset: 0x823A90C VA: 0x823A90C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.IsCompatibleObject
	|
	|-RVA: 0x823F370 Offset: 0x823F370 VA: 0x823F370
	|-List<KeyValuePair<int, bool>>.IsCompatibleObject
	|
	|-RVA: 0x8243B5C Offset: 0x8243B5C VA: 0x8243B5C
	|-List<KeyValuePair<int, short>>.IsCompatibleObject
	|
	|-RVA: 0x8248348 Offset: 0x8248348 VA: 0x8248348
	|-List<KeyValuePair<int, int>>.IsCompatibleObject
	|
	|-RVA: 0x824CB44 Offset: 0x824CB44 VA: 0x824CB44
	|-List<KeyValuePair<int, object>>.IsCompatibleObject
	|
	|-RVA: 0x82514F0 Offset: 0x82514F0 VA: 0x82514F0
	|-List<KeyValuePair<int, uint>>.IsCompatibleObject
	|
	|-RVA: 0x8255CEC Offset: 0x8255CEC VA: 0x8255CEC
	|-List<KeyValuePair<long, object>>.IsCompatibleObject
	|
	|-RVA: 0x825A6A4 Offset: 0x825A6A4 VA: 0x825A6A4
	|-List<KeyValuePair<object, bool>>.IsCompatibleObject
	|
	|-RVA: 0x825F03C Offset: 0x825F03C VA: 0x825F03C
	|-List<KeyValuePair<object, int>>.IsCompatibleObject
	|
	|-RVA: 0x82639D4 Offset: 0x82639D4 VA: 0x82639D4
	|-List<KeyValuePair<object, long>>.IsCompatibleObject
	|
	|-RVA: 0x826836C Offset: 0x826836C VA: 0x826836C
	|-List<KeyValuePair<object, object>>.IsCompatibleObject
	|
	|-RVA: 0x826CD08 Offset: 0x826CD08 VA: 0x826CD08
	|-List<KeyValuePair<ResourceID, object>>.IsCompatibleObject
	|
	|-RVA: 0x82716C4 Offset: 0x82716C4 VA: 0x82716C4
	|-List<KeyValuePair<float, object>>.IsCompatibleObject
	|
	|-RVA: 0x8276070 Offset: 0x8276070 VA: 0x8276070
	|-List<KeyValuePair<uint, bool>>.IsCompatibleObject
	|
	|-RVA: 0x827A85C Offset: 0x827A85C VA: 0x827A85C
	|-List<KeyValuePair<uint, int>>.IsCompatibleObject
	|
	|-RVA: 0x827F058 Offset: 0x827F058 VA: 0x827F058
	|-List<KeyValuePair<uint, object>>.IsCompatibleObject
	|
	|-RVA: 0x8283A04 Offset: 0x8283A04 VA: 0x8283A04
	|-List<KeyValuePair<uint, uint>>.IsCompatibleObject
	|
	|-RVA: 0x828820C Offset: 0x828820C VA: 0x828820C
	|-List<KeyValuePair<Vector3, float>>.IsCompatibleObject
	|
	|-RVA: 0x828CE24 Offset: 0x828CE24 VA: 0x828CE24
	|-List<ValueTuple<object, object, float>>.IsCompatibleObject
	|
	|-RVA: 0x8291A7C Offset: 0x8291A7C VA: 0x8291A7C
	|-List<AnimatorClipInfo>.IsCompatibleObject
	|
	|-RVA: 0x829627C Offset: 0x829627C VA: 0x829627C
	|-List<AnimatorClipInfoEx>.IsCompatibleObject
	|
	|-RVA: 0x829AC80 Offset: 0x829AC80 VA: 0x829AC80
	|-List<BoneWeight>.IsCompatibleObject
	|
	|-RVA: 0x829F690 Offset: 0x829F690 VA: 0x829F690
	|-List<bool>.IsCompatibleObject
	|
	|-RVA: 0x82A3E94 Offset: 0x82A3E94 VA: 0x82A3E94
	|-List<Bounds>.IsCompatibleObject
	|
	|-RVA: 0x82A8A9C Offset: 0x82A8A9C VA: 0x82A8A9C
	|-List<byte>.IsCompatibleObject
	|
	|-RVA: 0x82AD280 Offset: 0x82AD280 VA: 0x82AD280
	|-List<char>.IsCompatibleObject
	|
	|-RVA: 0x82B1A80 Offset: 0x82B1A80 VA: 0x82B1A80
	|-List<Color>.IsCompatibleObject
	|
	|-RVA: 0x82B6660 Offset: 0x82B6660 VA: 0x82B6660
	|-List<Color32>.IsCompatibleObject
	|
	|-RVA: 0x82BAE9C Offset: 0x82BAE9C VA: 0x82BAE9C
	|-List<CombineInstance>.IsCompatibleObject
	|
	|-RVA: 0x82BFF28 Offset: 0x82BFF28 VA: 0x82BFF28
	|-List<ConstraintSource>.IsCompatibleObject
	|
	|-RVA: 0x82C48B4 Offset: 0x82C48B4 VA: 0x82C48B4
	|-List<double>.IsCompatibleObject
	|
	|-RVA: 0x82C9194 Offset: 0x82C9194 VA: 0x82C9194
	|-List<EntityInfo>.IsCompatibleObject
	|
	|-RVA: 0x82CDDE0 Offset: 0x82CDDE0 VA: 0x82CDDE0
	|-List<FCoroutine>.IsCompatibleObject
	|
	|-RVA: 0x82D2794 Offset: 0x82D2794 VA: 0x82D2794
	|-List<Frame>.IsCompatibleObject
	|
	|-RVA: 0x82D721C Offset: 0x82D721C VA: 0x82D721C
	|-List<HMGPJFPFGNN>.IsCompatibleObject
	|
	|-RVA: 0x82DBE24 Offset: 0x82DBE24 VA: 0x82DBE24
	|-List<short>.IsCompatibleObject
	|
	|-RVA: 0x82E0600 Offset: 0x82E0600 VA: 0x82E0600
	|-List<int>.IsCompatibleObject
	|
	|-RVA: 0x82E4DE8 Offset: 0x82E4DE8 VA: 0x82E4DE8
	|-List<Int32Enum>.IsCompatibleObject
	|
	|-RVA: 0x82E95D0 Offset: 0x82E95D0 VA: 0x82E95D0
	|-List<long>.IsCompatibleObject
	|
	|-RVA: 0x82EDDB4 Offset: 0x82EDDB4 VA: 0x82EDDB4
	|-List<IntPtr>.IsCompatibleObject
	|
	|-RVA: 0x82F259C Offset: 0x82F259C VA: 0x82F259C
	|-List<IntervalNode>.IsCompatibleObject
	|
	|-RVA: 0x82F6F20 Offset: 0x82F6F20 VA: 0x82F6F20
	|-List<IntervalTreeNode>.IsCompatibleObject
	|
	|-RVA: 0x82FBB54 Offset: 0x82FBB54 VA: 0x82FBB54
	|-List<Matrix4x4>.IsCompatibleObject
	|
	|-RVA: 0x8300778 Offset: 0x8300778 VA: 0x8300778
	|-List<object>.IsCompatibleObject
	|
	|-RVA: 0x8304FF4 Offset: 0x8304FF4 VA: 0x8304FF4
	|-List<Playable>.IsCompatibleObject
	|
	|-RVA: 0x8309974 Offset: 0x8309974 VA: 0x8309974
	|-List<PlayableBinding>.IsCompatibleObject
	|
	|-RVA: 0x830E408 Offset: 0x830E408 VA: 0x830E408
	|-List<PropertyMetadata>.IsCompatibleObject
	|
	|-RVA: 0x8313098 Offset: 0x8313098 VA: 0x8313098
	|-List<PropertyMetadata>.IsCompatibleObject
	|
	|-RVA: 0x8317D0C Offset: 0x8317D0C VA: 0x8317D0C
	|-List<Quaternion>.IsCompatibleObject
	|
	|-RVA: 0x831C920 Offset: 0x831C920 VA: 0x831C920
	|-List<RaycastHit>.IsCompatibleObject
	|
	|-RVA: 0x8321594 Offset: 0x8321594 VA: 0x8321594
	|-List<RaycastHit2D>.IsCompatibleObject
	|
	|-RVA: 0x83261E8 Offset: 0x83261E8 VA: 0x83261E8
	|-List<Rect>.IsCompatibleObject
	|
	|-RVA: 0x832ADC8 Offset: 0x832ADC8 VA: 0x832ADC8
	|-List<ResourceID>.IsCompatibleObject
	|
	|-RVA: 0x832F5C8 Offset: 0x832F5C8 VA: 0x832F5C8
	|-List<sbyte>.IsCompatibleObject
	|
	|-RVA: 0x8333DA4 Offset: 0x8333DA4 VA: 0x8333DA4
	|-List<Scene>.IsCompatibleObject
	|
	|-RVA: 0x83385A4 Offset: 0x83385A4 VA: 0x83385A4
	|-List<float>.IsCompatibleObject
	|
	|-RVA: 0x833CE8C Offset: 0x833CE8C VA: 0x833CE8C
	|-List<SphericalHarmonicsL2>.IsCompatibleObject
	|
	|-RVA: 0x8341F48 Offset: 0x8341F48 VA: 0x8341F48
	|-List<SubMeshDescriptor>.IsCompatibleObject
	|
	|-RVA: 0x837A404 Offset: 0x837A404 VA: 0x837A404
	|-List<UGCBytecodeInstruction>.IsCompatibleObject
	|
	|-RVA: 0x837F048 Offset: 0x837F048 VA: 0x837F048
	|-List<UIVertex>.IsCompatibleObject
	|
	|-RVA: 0x83840DC Offset: 0x83840DC VA: 0x83840DC
	|-List<UInt128>.IsCompatibleObject
	|
	|-RVA: 0x8388A30 Offset: 0x8388A30 VA: 0x8388A30
	|-List<ushort>.IsCompatibleObject
	|
	|-RVA: 0x838D214 Offset: 0x838D214 VA: 0x838D214
	|-List<uint>.IsCompatibleObject
	|
	|-RVA: 0x83919FC Offset: 0x83919FC VA: 0x83919FC
	|-List<UInt32Enum>.IsCompatibleObject
	|
	|-RVA: 0x83961E4 Offset: 0x83961E4 VA: 0x83961E4
	|-List<ulong>.IsCompatibleObject
	|
	|-RVA: 0x839A9CC Offset: 0x839A9CC VA: 0x839A9CC
	|-List<Vector2>.IsCompatibleObject
	|
	|-RVA: 0x839F384 Offset: 0x839F384 VA: 0x839F384
	|-List<Vector2Int>.IsCompatibleObject
	|
	|-RVA: 0x83A3B90 Offset: 0x83A3B90 VA: 0x83A3B90
	|-List<Vector3>.IsCompatibleObject
	|
	|-RVA: 0x83A8750 Offset: 0x83A8750 VA: 0x83A8750
	|-List<Vector4>.IsCompatibleObject
	|
	|-RVA: 0x83AD334 Offset: 0x83AD334 VA: 0x83AD334
	|-List<VertexAttributeDescriptor>.IsCompatibleObject
	|
	|-RVA: 0x83B1E78 Offset: 0x83B1E78 VA: 0x83B1E78
	|-List<__Il2CppFullySharedGenericType>.IsCompatibleObject
	|
	|-RVA: 0x83B8A50 Offset: 0x83B8A50 VA: 0x83B8A50
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.IsCompatibleObject
	|
	|-RVA: 0x83BD430 Offset: 0x83BD430 VA: 0x83BD430
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.IsCompatibleObject
	|
	|-RVA: 0x83C220C Offset: 0x83C220C VA: 0x83C220C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.IsCompatibleObject
	|
	|-RVA: 0x83C6B90 Offset: 0x83C6B90 VA: 0x83C6B90
	|-List<AnimationOutputWeightProcessor.WeightInfo>.IsCompatibleObject
	|
	|-RVA: 0x83CB7D8 Offset: 0x83CB7D8 VA: 0x83CB7D8
	|-List<BeforeRenderHelper.OrderBlock>.IsCompatibleObject
	|
	|-RVA: 0x83D0190 Offset: 0x83D0190 VA: 0x83D0190
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.IsCompatibleObject
	|
	|-RVA: 0x83D4B1C Offset: 0x83D4B1C VA: 0x83D4B1C
	|-List<GrassSystem.GrassBufferInfo>.IsCompatibleObject
	|
	|-RVA: 0x83D9330 Offset: 0x83D9330 VA: 0x83D9330
	|-List<LightmapStorage.RendererInfo>.IsCompatibleObject
	|
	|-RVA: 0x83DDDD0 Offset: 0x83DDDD0 VA: 0x83DDDD0
	|-List<ParticleSystem.Particle>.IsCompatibleObject
	|
	|-RVA: 0x83E3094 Offset: 0x83E3094 VA: 0x83E3094
	|-List<Player.MHCOMBHKKMK>.IsCompatibleObject
	|
	|-RVA: 0x83E7CFC Offset: 0x83E7CFC VA: 0x83E7CFC
	|-List<PlayerAudioComponent.LACMABJNPLK>.IsCompatibleObject
	|
	|-RVA: 0x83EC4FC Offset: 0x83EC4FC VA: 0x83EC4FC
	|-List<RegexCharClass.SingleRange>.IsCompatibleObject
	|
	|-RVA: 0x83F0D28 Offset: 0x83F0D28 VA: 0x83F0D28
	|-List<TimeNotificationBehaviour.NotificationEntry>.IsCompatibleObject
	|
	|-RVA: 0x83F59C0 Offset: 0x83F59C0 VA: 0x83F59C0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.IsCompatibleObject
	|
	|-RVA: 0x83FA61C Offset: 0x83FA61C VA: 0x83FA61C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IsCompatibleObject
	|
	|-RVA: 0x83FEFFC Offset: 0x83FEFFC VA: 0x83FEFFC
	|-List<UIInGameScene.ItemMarkOverlapEntry>.IsCompatibleObject
	|
	|-RVA: 0x8403A58 Offset: 0x8403A58 VA: 0x8403A58
	|-List<UIModelAdminAbuse.PlayerStateBuff>.IsCompatibleObject
	|
	|-RVA: 0x840826C Offset: 0x840826C VA: 0x840826C
	|-List<UIPanel.NativeDrawCallRange>.IsCompatibleObject
	|
	|-RVA: 0x840CD00 Offset: 0x840CD00 VA: 0x840CD00
	|-List<UnitySynchronizationContext.WorkRequest>.IsCompatibleObject
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82280FC Offset: 0x82280FC VA: 0x82280FC
	|-List<ArraySegment<byte>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x822CABC Offset: 0x822CABC VA: 0x822CABC
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8231724 Offset: 0x8231724 VA: 0x8231724
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8236188 Offset: 0x8236188 VA: 0x8236188
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x823A99C Offset: 0x823A99C VA: 0x823A99C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x823F400 Offset: 0x823F400 VA: 0x823F400
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8243BEC Offset: 0x8243BEC VA: 0x8243BEC
	|-List<KeyValuePair<int, short>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82483D8 Offset: 0x82483D8 VA: 0x82483D8
	|-List<KeyValuePair<int, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x824CBD4 Offset: 0x824CBD4 VA: 0x824CBD4
	|-List<KeyValuePair<int, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8251580 Offset: 0x8251580 VA: 0x8251580
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8255D7C Offset: 0x8255D7C VA: 0x8255D7C
	|-List<KeyValuePair<long, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x825A734 Offset: 0x825A734 VA: 0x825A734
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x825F0CC Offset: 0x825F0CC VA: 0x825F0CC
	|-List<KeyValuePair<object, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8263A64 Offset: 0x8263A64 VA: 0x8263A64
	|-List<KeyValuePair<object, long>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82683FC Offset: 0x82683FC VA: 0x82683FC
	|-List<KeyValuePair<object, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x826CD98 Offset: 0x826CD98 VA: 0x826CD98
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8271754 Offset: 0x8271754 VA: 0x8271754
	|-List<KeyValuePair<float, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8276100 Offset: 0x8276100 VA: 0x8276100
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x827A8EC Offset: 0x827A8EC VA: 0x827A8EC
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x827F0E8 Offset: 0x827F0E8 VA: 0x827F0E8
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8283A94 Offset: 0x8283A94 VA: 0x8283A94
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x828829C Offset: 0x828829C VA: 0x828829C
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x828CEB4 Offset: 0x828CEB4 VA: 0x828CEB4
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8291B0C Offset: 0x8291B0C VA: 0x8291B0C
	|-List<AnimatorClipInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x829630C Offset: 0x829630C VA: 0x829630C
	|-List<AnimatorClipInfoEx>.System.Collections.IList.get_Item
	|
	|-RVA: 0x829AD10 Offset: 0x829AD10 VA: 0x829AD10
	|-List<BoneWeight>.System.Collections.IList.get_Item
	|
	|-RVA: 0x829F720 Offset: 0x829F720 VA: 0x829F720
	|-List<bool>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82A3F24 Offset: 0x82A3F24 VA: 0x82A3F24
	|-List<Bounds>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82A8B2C Offset: 0x82A8B2C VA: 0x82A8B2C
	|-List<byte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82AD310 Offset: 0x82AD310 VA: 0x82AD310
	|-List<char>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82B1B10 Offset: 0x82B1B10 VA: 0x82B1B10
	|-List<Color>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82B66F0 Offset: 0x82B66F0 VA: 0x82B66F0
	|-List<Color32>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82BAF2C Offset: 0x82BAF2C VA: 0x82BAF2C
	|-List<CombineInstance>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82BFFB8 Offset: 0x82BFFB8 VA: 0x82BFFB8
	|-List<ConstraintSource>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82C4944 Offset: 0x82C4944 VA: 0x82C4944
	|-List<double>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82C9224 Offset: 0x82C9224 VA: 0x82C9224
	|-List<EntityInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82CDE70 Offset: 0x82CDE70 VA: 0x82CDE70
	|-List<FCoroutine>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82D2824 Offset: 0x82D2824 VA: 0x82D2824
	|-List<Frame>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82D72AC Offset: 0x82D72AC VA: 0x82D72AC
	|-List<HMGPJFPFGNN>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82DBEB4 Offset: 0x82DBEB4 VA: 0x82DBEB4
	|-List<short>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82E0690 Offset: 0x82E0690 VA: 0x82E0690
	|-List<int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82E4E78 Offset: 0x82E4E78 VA: 0x82E4E78
	|-List<Int32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82E9660 Offset: 0x82E9660 VA: 0x82E9660
	|-List<long>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82EDE44 Offset: 0x82EDE44 VA: 0x82EDE44
	|-List<IntPtr>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82F262C Offset: 0x82F262C VA: 0x82F262C
	|-List<IntervalNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82F6FB0 Offset: 0x82F6FB0 VA: 0x82F6FB0
	|-List<IntervalTreeNode>.System.Collections.IList.get_Item
	|
	|-RVA: 0x82FBBE4 Offset: 0x82FBBE4 VA: 0x82FBBE4
	|-List<Matrix4x4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x830080C Offset: 0x830080C VA: 0x830080C
	|-List<object>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8305084 Offset: 0x8305084 VA: 0x8305084
	|-List<Playable>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8309A04 Offset: 0x8309A04 VA: 0x8309A04
	|-List<PlayableBinding>.System.Collections.IList.get_Item
	|
	|-RVA: 0x830E498 Offset: 0x830E498 VA: 0x830E498
	|-List<PropertyMetadata>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8313128 Offset: 0x8313128 VA: 0x8313128
	|-List<PropertyMetadata>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8317D9C Offset: 0x8317D9C VA: 0x8317D9C
	|-List<Quaternion>.System.Collections.IList.get_Item
	|
	|-RVA: 0x831C9B0 Offset: 0x831C9B0 VA: 0x831C9B0
	|-List<RaycastHit>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8321624 Offset: 0x8321624 VA: 0x8321624
	|-List<RaycastHit2D>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8326278 Offset: 0x8326278 VA: 0x8326278
	|-List<Rect>.System.Collections.IList.get_Item
	|
	|-RVA: 0x832AE58 Offset: 0x832AE58 VA: 0x832AE58
	|-List<ResourceID>.System.Collections.IList.get_Item
	|
	|-RVA: 0x832F658 Offset: 0x832F658 VA: 0x832F658
	|-List<sbyte>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8333E34 Offset: 0x8333E34 VA: 0x8333E34
	|-List<Scene>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8338634 Offset: 0x8338634 VA: 0x8338634
	|-List<float>.System.Collections.IList.get_Item
	|
	|-RVA: 0x833CF1C Offset: 0x833CF1C VA: 0x833CF1C
	|-List<SphericalHarmonicsL2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8341FD8 Offset: 0x8341FD8 VA: 0x8341FD8
	|-List<SubMeshDescriptor>.System.Collections.IList.get_Item
	|
	|-RVA: 0x837A494 Offset: 0x837A494 VA: 0x837A494
	|-List<UGCBytecodeInstruction>.System.Collections.IList.get_Item
	|
	|-RVA: 0x837F0D8 Offset: 0x837F0D8 VA: 0x837F0D8
	|-List<UIVertex>.System.Collections.IList.get_Item
	|
	|-RVA: 0x838416C Offset: 0x838416C VA: 0x838416C
	|-List<UInt128>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8388AC0 Offset: 0x8388AC0 VA: 0x8388AC0
	|-List<ushort>.System.Collections.IList.get_Item
	|
	|-RVA: 0x838D2A4 Offset: 0x838D2A4 VA: 0x838D2A4
	|-List<uint>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8391A8C Offset: 0x8391A8C VA: 0x8391A8C
	|-List<UInt32Enum>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8396274 Offset: 0x8396274 VA: 0x8396274
	|-List<ulong>.System.Collections.IList.get_Item
	|
	|-RVA: 0x839AA5C Offset: 0x839AA5C VA: 0x839AA5C
	|-List<Vector2>.System.Collections.IList.get_Item
	|
	|-RVA: 0x839F414 Offset: 0x839F414 VA: 0x839F414
	|-List<Vector2Int>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83A3C20 Offset: 0x83A3C20 VA: 0x83A3C20
	|-List<Vector3>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83A87E0 Offset: 0x83A87E0 VA: 0x83A87E0
	|-List<Vector4>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83AD3C4 Offset: 0x83AD3C4 VA: 0x83AD3C4
	|-List<VertexAttributeDescriptor>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83B2024 Offset: 0x83B2024 VA: 0x83B2024
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83B8AE0 Offset: 0x83B8AE0 VA: 0x83B8AE0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83BD4C0 Offset: 0x83BD4C0 VA: 0x83BD4C0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83C229C Offset: 0x83C229C VA: 0x83C229C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83C6C20 Offset: 0x83C6C20 VA: 0x83C6C20
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83CB868 Offset: 0x83CB868 VA: 0x83CB868
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83D0220 Offset: 0x83D0220 VA: 0x83D0220
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83D4BAC Offset: 0x83D4BAC VA: 0x83D4BAC
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83D93C0 Offset: 0x83D93C0 VA: 0x83D93C0
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83DDE60 Offset: 0x83DDE60 VA: 0x83DDE60
	|-List<ParticleSystem.Particle>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83E3124 Offset: 0x83E3124 VA: 0x83E3124
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83E7D8C Offset: 0x83E7D8C VA: 0x83E7D8C
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83EC58C Offset: 0x83EC58C VA: 0x83EC58C
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83F0DB8 Offset: 0x83F0DB8 VA: 0x83F0DB8
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83F5A50 Offset: 0x83F5A50 VA: 0x83F5A50
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83FA6AC Offset: 0x83FA6AC VA: 0x83FA6AC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83FF08C Offset: 0x83FF08C VA: 0x83FF08C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.get_Item
	|
	|-RVA: 0x8403AE8 Offset: 0x8403AE8 VA: 0x8403AE8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.get_Item
	|
	|-RVA: 0x84082FC Offset: 0x84082FC VA: 0x84082FC
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.get_Item
	|
	|-RVA: 0x840CD90 Offset: 0x840CD90 VA: 0x840CD90
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82281C0 Offset: 0x82281C0 VA: 0x82281C0
	|-List<ArraySegment<byte>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x822CB94 Offset: 0x822CB94 VA: 0x822CB94
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82317F0 Offset: 0x82317F0 VA: 0x82317F0
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x823624C Offset: 0x823624C VA: 0x823624C
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x823AA68 Offset: 0x823AA68 VA: 0x823AA68
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x823F4C4 Offset: 0x823F4C4 VA: 0x823F4C4
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8243CB0 Offset: 0x8243CB0 VA: 0x8243CB0
	|-List<KeyValuePair<int, short>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x824849C Offset: 0x824849C VA: 0x824849C
	|-List<KeyValuePair<int, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x824CC98 Offset: 0x824CC98 VA: 0x824CC98
	|-List<KeyValuePair<int, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8251644 Offset: 0x8251644 VA: 0x8251644
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8255E40 Offset: 0x8255E40 VA: 0x8255E40
	|-List<KeyValuePair<long, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x825A7F8 Offset: 0x825A7F8 VA: 0x825A7F8
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x825F190 Offset: 0x825F190 VA: 0x825F190
	|-List<KeyValuePair<object, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8263B28 Offset: 0x8263B28 VA: 0x8263B28
	|-List<KeyValuePair<object, long>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82684C0 Offset: 0x82684C0 VA: 0x82684C0
	|-List<KeyValuePair<object, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x826CE5C Offset: 0x826CE5C VA: 0x826CE5C
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8271818 Offset: 0x8271818 VA: 0x8271818
	|-List<KeyValuePair<float, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82761C4 Offset: 0x82761C4 VA: 0x82761C4
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x827A9B0 Offset: 0x827A9B0 VA: 0x827A9B0
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x827F1AC Offset: 0x827F1AC VA: 0x827F1AC
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8283B58 Offset: 0x8283B58 VA: 0x8283B58
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8288360 Offset: 0x8288360 VA: 0x8288360
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x828CF8C Offset: 0x828CF8C VA: 0x828CF8C
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8291BD0 Offset: 0x8291BD0 VA: 0x8291BD0
	|-List<AnimatorClipInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82963DC Offset: 0x82963DC VA: 0x82963DC
	|-List<AnimatorClipInfoEx>.System.Collections.IList.set_Item
	|
	|-RVA: 0x829ADDC Offset: 0x829ADDC VA: 0x829ADDC
	|-List<BoneWeight>.System.Collections.IList.set_Item
	|
	|-RVA: 0x829F7E4 Offset: 0x829F7E4 VA: 0x829F7E4
	|-List<bool>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82A3FFC Offset: 0x82A3FFC VA: 0x82A3FFC
	|-List<Bounds>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82A8BF0 Offset: 0x82A8BF0 VA: 0x82A8BF0
	|-List<byte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82AD3D4 Offset: 0x82AD3D4 VA: 0x82AD3D4
	|-List<char>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82B1BD4 Offset: 0x82B1BD4 VA: 0x82B1BD4
	|-List<Color>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82B67B4 Offset: 0x82B67B4 VA: 0x82B67B4
	|-List<Color32>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82BB01C Offset: 0x82BB01C VA: 0x82BB01C
	|-List<CombineInstance>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82C007C Offset: 0x82C007C VA: 0x82C007C
	|-List<ConstraintSource>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82C4A08 Offset: 0x82C4A08 VA: 0x82C4A08
	|-List<double>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82C92FC Offset: 0x82C92FC VA: 0x82C92FC
	|-List<EntityInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82CDF34 Offset: 0x82CDF34 VA: 0x82CDF34
	|-List<FCoroutine>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82D28F0 Offset: 0x82D28F0 VA: 0x82D28F0
	|-List<Frame>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82D7384 Offset: 0x82D7384 VA: 0x82D7384
	|-List<HMGPJFPFGNN>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82DBF78 Offset: 0x82DBF78 VA: 0x82DBF78
	|-List<short>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82E0754 Offset: 0x82E0754 VA: 0x82E0754
	|-List<int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82E4F3C Offset: 0x82E4F3C VA: 0x82E4F3C
	|-List<Int32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82E9724 Offset: 0x82E9724 VA: 0x82E9724
	|-List<long>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82EDF08 Offset: 0x82EDF08 VA: 0x82EDF08
	|-List<IntPtr>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82F26F0 Offset: 0x82F26F0 VA: 0x82F26F0
	|-List<IntervalNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82F7088 Offset: 0x82F7088 VA: 0x82F7088
	|-List<IntervalTreeNode>.System.Collections.IList.set_Item
	|
	|-RVA: 0x82FBCBC Offset: 0x82FBCBC VA: 0x82FBCBC
	|-List<Matrix4x4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8300890 Offset: 0x8300890 VA: 0x8300890
	|-List<object>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8305148 Offset: 0x8305148 VA: 0x8305148
	|-List<Playable>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8309AD0 Offset: 0x8309AD0 VA: 0x8309AD0
	|-List<PlayableBinding>.System.Collections.IList.set_Item
	|
	|-RVA: 0x830E570 Offset: 0x830E570 VA: 0x830E570
	|-List<PropertyMetadata>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8313200 Offset: 0x8313200 VA: 0x8313200
	|-List<PropertyMetadata>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8317E60 Offset: 0x8317E60 VA: 0x8317E60
	|-List<Quaternion>.System.Collections.IList.set_Item
	|
	|-RVA: 0x831CA90 Offset: 0x831CA90 VA: 0x831CA90
	|-List<RaycastHit>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83216FC Offset: 0x83216FC VA: 0x83216FC
	|-List<RaycastHit2D>.System.Collections.IList.set_Item
	|
	|-RVA: 0x832633C Offset: 0x832633C VA: 0x832633C
	|-List<Rect>.System.Collections.IList.set_Item
	|
	|-RVA: 0x832AF1C Offset: 0x832AF1C VA: 0x832AF1C
	|-List<ResourceID>.System.Collections.IList.set_Item
	|
	|-RVA: 0x832F71C Offset: 0x832F71C VA: 0x832F71C
	|-List<sbyte>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8333EF8 Offset: 0x8333EF8 VA: 0x8333EF8
	|-List<Scene>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83386F8 Offset: 0x83386F8 VA: 0x83386F8
	|-List<float>.System.Collections.IList.set_Item
	|
	|-RVA: 0x833D018 Offset: 0x833D018 VA: 0x833D018
	|-List<SphericalHarmonicsL2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83420B0 Offset: 0x83420B0 VA: 0x83420B0
	|-List<SubMeshDescriptor>.System.Collections.IList.set_Item
	|
	|-RVA: 0x837A56C Offset: 0x837A56C VA: 0x837A56C
	|-List<UGCBytecodeInstruction>.System.Collections.IList.set_Item
	|
	|-RVA: 0x837F1D4 Offset: 0x837F1D4 VA: 0x837F1D4
	|-List<UIVertex>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8384230 Offset: 0x8384230 VA: 0x8384230
	|-List<UInt128>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8388B84 Offset: 0x8388B84 VA: 0x8388B84
	|-List<ushort>.System.Collections.IList.set_Item
	|
	|-RVA: 0x838D368 Offset: 0x838D368 VA: 0x838D368
	|-List<uint>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8391B50 Offset: 0x8391B50 VA: 0x8391B50
	|-List<UInt32Enum>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8396338 Offset: 0x8396338 VA: 0x8396338
	|-List<ulong>.System.Collections.IList.set_Item
	|
	|-RVA: 0x839AB20 Offset: 0x839AB20 VA: 0x839AB20
	|-List<Vector2>.System.Collections.IList.set_Item
	|
	|-RVA: 0x839F4D8 Offset: 0x839F4D8 VA: 0x839F4D8
	|-List<Vector2Int>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83A3CF0 Offset: 0x83A3CF0 VA: 0x83A3CF0
	|-List<Vector3>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83A88A4 Offset: 0x83A88A4 VA: 0x83A88A4
	|-List<Vector4>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83AD488 Offset: 0x83AD488 VA: 0x83AD488
	|-List<VertexAttributeDescriptor>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83B2158 Offset: 0x83B2158 VA: 0x83B2158
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83B8BA4 Offset: 0x83B8BA4 VA: 0x83B8BA4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83BD5A0 Offset: 0x83BD5A0 VA: 0x83BD5A0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83C2360 Offset: 0x83C2360 VA: 0x83C2360
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83C6CF8 Offset: 0x83C6CF8 VA: 0x83C6CF8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83CB92C Offset: 0x83CB92C VA: 0x83CB92C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83D02E4 Offset: 0x83D02E4 VA: 0x83D02E4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83D4C70 Offset: 0x83D4C70 VA: 0x83D4C70
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83D948C Offset: 0x83D948C VA: 0x83D948C
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83DDF6C Offset: 0x83DDF6C VA: 0x83DDF6C
	|-List<ParticleSystem.Particle>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83E31FC Offset: 0x83E31FC VA: 0x83E31FC
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83E7E50 Offset: 0x83E7E50 VA: 0x83E7E50
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83EC650 Offset: 0x83EC650 VA: 0x83EC650
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83F0E90 Offset: 0x83F0E90 VA: 0x83F0E90
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83F5B28 Offset: 0x83F5B28 VA: 0x83F5B28
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83FA770 Offset: 0x83FA770 VA: 0x83FA770
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83FF158 Offset: 0x83FF158 VA: 0x83FF158
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.set_Item
	|
	|-RVA: 0x8403BAC Offset: 0x8403BAC VA: 0x8403BAC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.set_Item
	|
	|-RVA: 0x84083C8 Offset: 0x84083C8 VA: 0x84083C8
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.set_Item
	|
	|-RVA: 0x840CE68 Offset: 0x840CE68 VA: 0x840CE68
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82283D8 Offset: 0x82283D8 VA: 0x82283D8
	|-List<ArraySegment<byte>>.Add
	|
	|-RVA: 0x822CDC0 Offset: 0x822CDC0 VA: 0x822CDC0
	|-List<IntervalTree.Entry<object>>.Add
	|
	|-RVA: 0x8231A10 Offset: 0x8231A10 VA: 0x8231A10
	|-List<KeyValuePair<Bounds, object>>.Add
	|
	|-RVA: 0x8236448 Offset: 0x8236448 VA: 0x8236448
	|-List<KeyValuePair<byte, uint>>.Add
	|
	|-RVA: 0x823AC88 Offset: 0x823AC88 VA: 0x823AC88
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Add
	|
	|-RVA: 0x823F6C0 Offset: 0x823F6C0 VA: 0x823F6C0
	|-List<KeyValuePair<int, bool>>.Add
	|
	|-RVA: 0x8243EAC Offset: 0x8243EAC VA: 0x8243EAC
	|-List<KeyValuePair<int, short>>.Add
	|
	|-RVA: 0x8248698 Offset: 0x8248698 VA: 0x8248698
	|-List<KeyValuePair<int, int>>.Add
	|
	|-RVA: 0x824CEB4 Offset: 0x824CEB4 VA: 0x824CEB4
	|-List<KeyValuePair<int, object>>.Add
	|
	|-RVA: 0x8251840 Offset: 0x8251840 VA: 0x8251840
	|-List<KeyValuePair<int, uint>>.Add
	|
	|-RVA: 0x825605C Offset: 0x825605C VA: 0x825605C
	|-List<KeyValuePair<long, object>>.Add
	|
	|-RVA: 0x825AA10 Offset: 0x825AA10 VA: 0x825AA10
	|-List<KeyValuePair<object, bool>>.Add
	|
	|-RVA: 0x825F3A8 Offset: 0x825F3A8 VA: 0x825F3A8
	|-List<KeyValuePair<object, int>>.Add
	|
	|-RVA: 0x8263D40 Offset: 0x8263D40 VA: 0x8263D40
	|-List<KeyValuePair<object, long>>.Add
	|
	|-RVA: 0x82686D8 Offset: 0x82686D8 VA: 0x82686D8
	|-List<KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x826D078 Offset: 0x826D078 VA: 0x826D078
	|-List<KeyValuePair<ResourceID, object>>.Add
	|
	|-RVA: 0x8271A34 Offset: 0x8271A34 VA: 0x8271A34
	|-List<KeyValuePair<float, object>>.Add
	|
	|-RVA: 0x82763C0 Offset: 0x82763C0 VA: 0x82763C0
	|-List<KeyValuePair<uint, bool>>.Add
	|
	|-RVA: 0x827ABAC Offset: 0x827ABAC VA: 0x827ABAC
	|-List<KeyValuePair<uint, int>>.Add
	|
	|-RVA: 0x827F3C8 Offset: 0x827F3C8 VA: 0x827F3C8
	|-List<KeyValuePair<uint, object>>.Add
	|
	|-RVA: 0x8283D54 Offset: 0x8283D54 VA: 0x8283D54
	|-List<KeyValuePair<uint, uint>>.Add
	|
	|-RVA: 0x8288570 Offset: 0x8288570 VA: 0x8288570
	|-List<KeyValuePair<Vector3, float>>.Add
	|
	|-RVA: 0x828D1BC Offset: 0x828D1BC VA: 0x828D1BC
	|-List<ValueTuple<object, object, float>>.Add
	|
	|-RVA: 0x8291DCC Offset: 0x8291DCC VA: 0x8291DCC
	|-List<AnimatorClipInfo>.Add
	|
	|-RVA: 0x82965E4 Offset: 0x82965E4 VA: 0x82965E4
	|-List<AnimatorClipInfoEx>.Add
	|
	|-RVA: 0x829AFF0 Offset: 0x829AFF0 VA: 0x829AFF0
	|-List<BoneWeight>.Add
	|
	|-RVA: 0x829F9E0 Offset: 0x829F9E0 VA: 0x829F9E0
	|-List<bool>.Add
	|
	|-RVA: 0x82A4220 Offset: 0x82A4220 VA: 0x82A4220
	|-List<Bounds>.Add
	|
	|-RVA: 0x82A8DEC Offset: 0x82A8DEC VA: 0x82A8DEC
	|-List<byte>.Add
	|
	|-RVA: 0x82AD5D0 Offset: 0x82AD5D0 VA: 0x82AD5D0
	|-List<char>.Add
	|
	|-RVA: 0x82B1DE4 Offset: 0x82B1DE4 VA: 0x82B1DE4
	|-List<Color>.Add
	|
	|-RVA: 0x82B69B0 Offset: 0x82B69B0 VA: 0x82B69B0
	|-List<Color32>.Add
	|
	|-RVA: 0x82BB260 Offset: 0x82BB260 VA: 0x82BB260
	|-List<CombineInstance>.Add
	|
	|-RVA: 0x82C0294 Offset: 0x82C0294 VA: 0x82C0294
	|-List<ConstraintSource>.Add
	|
	|-RVA: 0x82C4C10 Offset: 0x82C4C10 VA: 0x82C4C10
	|-List<double>.Add
	|
	|-RVA: 0x82C9528 Offset: 0x82C9528 VA: 0x82C9528
	|-List<EntityInfo>.Add
	|
	|-RVA: 0x82CE14C Offset: 0x82CE14C VA: 0x82CE14C
	|-List<FCoroutine>.Add
	|
	|-RVA: 0x82D2B10 Offset: 0x82D2B10 VA: 0x82D2B10
	|-List<Frame>.Add
	|
	|-RVA: 0x82D75A8 Offset: 0x82D75A8 VA: 0x82D75A8
	|-List<HMGPJFPFGNN>.Add
	|
	|-RVA: 0x82DC174 Offset: 0x82DC174 VA: 0x82DC174
	|-List<short>.Add
	|
	|-RVA: 0x82E0950 Offset: 0x82E0950 VA: 0x82E0950
	|-List<int>.Add
	|
	|-RVA: 0x82E5138 Offset: 0x82E5138 VA: 0x82E5138
	|-List<Int32Enum>.Add
	|
	|-RVA: 0x82E9920 Offset: 0x82E9920 VA: 0x82E9920
	|-List<long>.Add
	|
	|-RVA: 0x82EE104 Offset: 0x82EE104 VA: 0x82EE104
	|-List<IntPtr>.Add
	|
	|-RVA: 0x82F2900 Offset: 0x82F2900 VA: 0x82F2900
	|-List<IntervalNode>.Add
	|
	|-RVA: 0x82F72AC Offset: 0x82F72AC VA: 0x82F72AC
	|-List<IntervalTreeNode>.Add
	|
	|-RVA: 0x82FBEE0 Offset: 0x82FBEE0 VA: 0x82FBEE0
	|-List<Matrix4x4>.Add
	|
	|-RVA: 0x8300AA4 Offset: 0x8300AA4 VA: 0x8300AA4
	|-List<object>.Add
	|
	|-RVA: 0x8305358 Offset: 0x8305358 VA: 0x8305358
	|-List<Playable>.Add
	|
	|-RVA: 0x8309CF0 Offset: 0x8309CF0 VA: 0x8309CF0
	|-List<PlayableBinding>.Add
	|
	|-RVA: 0x830E7A0 Offset: 0x830E7A0 VA: 0x830E7A0
	|-List<PropertyMetadata>.Add
	|
	|-RVA: 0x8313430 Offset: 0x8313430 VA: 0x8313430
	|-List<PropertyMetadata>.Add
	|
	|-RVA: 0x8318070 Offset: 0x8318070 VA: 0x8318070
	|-List<Quaternion>.Add
	|
	|-RVA: 0x831CCB4 Offset: 0x831CCB4 VA: 0x831CCB4
	|-List<RaycastHit>.Add
	|
	|-RVA: 0x8321920 Offset: 0x8321920 VA: 0x8321920
	|-List<RaycastHit2D>.Add
	|
	|-RVA: 0x832654C Offset: 0x832654C VA: 0x832654C
	|-List<Rect>.Add
	|
	|-RVA: 0x832B118 Offset: 0x832B118 VA: 0x832B118
	|-List<ResourceID>.Add
	|
	|-RVA: 0x832F918 Offset: 0x832F918 VA: 0x832F918
	|-List<sbyte>.Add
	|
	|-RVA: 0x83340F4 Offset: 0x83340F4 VA: 0x83340F4
	|-List<Scene>.Add
	|
	|-RVA: 0x8338900 Offset: 0x8338900 VA: 0x8338900
	|-List<float>.Add
	|
	|-RVA: 0x833D25C Offset: 0x833D25C VA: 0x833D25C
	|-List<SphericalHarmonicsL2>.Add
	|
	|-RVA: 0x83422D4 Offset: 0x83422D4 VA: 0x83422D4
	|-List<SubMeshDescriptor>.Add
	|
	|-RVA: 0x837A790 Offset: 0x837A790 VA: 0x837A790
	|-List<UGCBytecodeInstruction>.Add
	|
	|-RVA: 0x837F418 Offset: 0x837F418 VA: 0x837F418
	|-List<UIVertex>.Add
	|
	|-RVA: 0x8384440 Offset: 0x8384440 VA: 0x8384440
	|-List<UInt128>.Add
	|
	|-RVA: 0x8388D80 Offset: 0x8388D80 VA: 0x8388D80
	|-List<ushort>.Add
	|
	|-RVA: 0x838D564 Offset: 0x838D564 VA: 0x838D564
	|-List<uint>.Add
	|
	|-RVA: 0x8391D4C Offset: 0x8391D4C VA: 0x8391D4C
	|-List<UInt32Enum>.Add
	|
	|-RVA: 0x8396534 Offset: 0x8396534 VA: 0x8396534
	|-List<ulong>.Add
	|
	|-RVA: 0x839AD28 Offset: 0x839AD28 VA: 0x839AD28
	|-List<Vector2>.Add
	|
	|-RVA: 0x839F6D4 Offset: 0x839F6D4 VA: 0x839F6D4
	|-List<Vector2Int>.Add
	|
	|-RVA: 0x83A3F04 Offset: 0x83A3F04 VA: 0x83A3F04
	|-List<Vector3>.Add
	|
	|-RVA: 0x83A8AB4 Offset: 0x83A8AB4 VA: 0x83A8AB4
	|-List<Vector4>.Add
	|
	|-RVA: 0x83AD698 Offset: 0x83AD698 VA: 0x83AD698
	|-List<VertexAttributeDescriptor>.Add
	|
	|-RVA: 0x83B2428 Offset: 0x83B2428 VA: 0x83B2428
	|-List<__Il2CppFullySharedGenericType>.Add
	|
	|-RVA: 0x83B8DC0 Offset: 0x83B8DC0 VA: 0x83B8DC0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Add
	|
	|-RVA: 0x83BD7D0 Offset: 0x83BD7D0 VA: 0x83BD7D0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Add
	|
	|-RVA: 0x83C2570 Offset: 0x83C2570 VA: 0x83C2570
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Add
	|
	|-RVA: 0x83C6F1C Offset: 0x83C6F1C VA: 0x83C6F1C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Add
	|
	|-RVA: 0x83CBB48 Offset: 0x83CBB48 VA: 0x83CBB48
	|-List<BeforeRenderHelper.OrderBlock>.Add
	|
	|-RVA: 0x83D04FC Offset: 0x83D04FC VA: 0x83D04FC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Add
	|
	|-RVA: 0x83D4E6C Offset: 0x83D4E6C VA: 0x83D4E6C
	|-List<GrassSystem.GrassBufferInfo>.Add
	|
	|-RVA: 0x83D96AC Offset: 0x83D96AC VA: 0x83D96AC
	|-List<LightmapStorage.RendererInfo>.Add
	|
	|-RVA: 0x83DE1C0 Offset: 0x83DE1C0 VA: 0x83DE1C0
	|-List<ParticleSystem.Particle>.Add
	|
	|-RVA: 0x83E342C Offset: 0x83E342C VA: 0x83E342C
	|-List<Player.MHCOMBHKKMK>.Add
	|
	|-RVA: 0x83E804C Offset: 0x83E804C VA: 0x83E804C
	|-List<PlayerAudioComponent.LACMABJNPLK>.Add
	|
	|-RVA: 0x83EC84C Offset: 0x83EC84C VA: 0x83EC84C
	|-List<RegexCharClass.SingleRange>.Add
	|
	|-RVA: 0x83F10C0 Offset: 0x83F10C0 VA: 0x83F10C0
	|-List<TimeNotificationBehaviour.NotificationEntry>.Add
	|
	|-RVA: 0x83F5D58 Offset: 0x83F5D58 VA: 0x83F5D58
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Add
	|
	|-RVA: 0x83FA978 Offset: 0x83FA978 VA: 0x83FA978
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Add
	|
	|-RVA: 0x83FF378 Offset: 0x83FF378 VA: 0x83FF378
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Add
	|
	|-RVA: 0x8403DA8 Offset: 0x8403DA8 VA: 0x8403DA8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Add
	|
	|-RVA: 0x84085E8 Offset: 0x84085E8 VA: 0x84085E8
	|-List<UIPanel.NativeDrawCallRange>.Add
	|
	|-RVA: 0x840D098 Offset: 0x840D098 VA: 0x840D098
	|-List<UnitySynchronizationContext.WorkRequest>.Add
	*/

	// RVA: -1 Offset: -1
	private void AddWithResize(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822847C Offset: 0x822847C VA: 0x822847C
	|-List<ArraySegment<byte>>.AddWithResize
	|
	|-RVA: 0x822CE7C Offset: 0x822CE7C VA: 0x822CE7C
	|-List<IntervalTree.Entry<object>>.AddWithResize
	|
	|-RVA: 0x8231ABC Offset: 0x8231ABC VA: 0x8231ABC
	|-List<KeyValuePair<Bounds, object>>.AddWithResize
	|
	|-RVA: 0x82364D4 Offset: 0x82364D4 VA: 0x82364D4
	|-List<KeyValuePair<byte, uint>>.AddWithResize
	|
	|-RVA: 0x823AD34 Offset: 0x823AD34 VA: 0x823AD34
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.AddWithResize
	|
	|-RVA: 0x823F74C Offset: 0x823F74C VA: 0x823F74C
	|-List<KeyValuePair<int, bool>>.AddWithResize
	|
	|-RVA: 0x8243F38 Offset: 0x8243F38 VA: 0x8243F38
	|-List<KeyValuePair<int, short>>.AddWithResize
	|
	|-RVA: 0x8248724 Offset: 0x8248724 VA: 0x8248724
	|-List<KeyValuePair<int, int>>.AddWithResize
	|
	|-RVA: 0x824CF5C Offset: 0x824CF5C VA: 0x824CF5C
	|-List<KeyValuePair<int, object>>.AddWithResize
	|
	|-RVA: 0x82518CC Offset: 0x82518CC VA: 0x82518CC
	|-List<KeyValuePair<int, uint>>.AddWithResize
	|
	|-RVA: 0x8256104 Offset: 0x8256104 VA: 0x8256104
	|-List<KeyValuePair<long, object>>.AddWithResize
	|
	|-RVA: 0x825AAB4 Offset: 0x825AAB4 VA: 0x825AAB4
	|-List<KeyValuePair<object, bool>>.AddWithResize
	|
	|-RVA: 0x825F44C Offset: 0x825F44C VA: 0x825F44C
	|-List<KeyValuePair<object, int>>.AddWithResize
	|
	|-RVA: 0x8263DE4 Offset: 0x8263DE4 VA: 0x8263DE4
	|-List<KeyValuePair<object, long>>.AddWithResize
	|
	|-RVA: 0x826877C Offset: 0x826877C VA: 0x826877C
	|-List<KeyValuePair<object, object>>.AddWithResize
	|
	|-RVA: 0x826D120 Offset: 0x826D120 VA: 0x826D120
	|-List<KeyValuePair<ResourceID, object>>.AddWithResize
	|
	|-RVA: 0x8271ADC Offset: 0x8271ADC VA: 0x8271ADC
	|-List<KeyValuePair<float, object>>.AddWithResize
	|
	|-RVA: 0x827644C Offset: 0x827644C VA: 0x827644C
	|-List<KeyValuePair<uint, bool>>.AddWithResize
	|
	|-RVA: 0x827AC38 Offset: 0x827AC38 VA: 0x827AC38
	|-List<KeyValuePair<uint, int>>.AddWithResize
	|
	|-RVA: 0x827F470 Offset: 0x827F470 VA: 0x827F470
	|-List<KeyValuePair<uint, object>>.AddWithResize
	|
	|-RVA: 0x8283DE0 Offset: 0x8283DE0 VA: 0x8283DE0
	|-List<KeyValuePair<uint, uint>>.AddWithResize
	|
	|-RVA: 0x8288630 Offset: 0x8288630 VA: 0x8288630
	|-List<KeyValuePair<Vector3, float>>.AddWithResize
	|
	|-RVA: 0x828D27C Offset: 0x828D27C VA: 0x828D27C
	|-List<ValueTuple<object, object, float>>.AddWithResize
	|
	|-RVA: 0x8291E58 Offset: 0x8291E58 VA: 0x8291E58
	|-List<AnimatorClipInfo>.AddWithResize
	|
	|-RVA: 0x8296690 Offset: 0x8296690 VA: 0x8296690
	|-List<AnimatorClipInfoEx>.AddWithResize
	|
	|-RVA: 0x829B094 Offset: 0x829B094 VA: 0x829B094
	|-List<BoneWeight>.AddWithResize
	|
	|-RVA: 0x829FA6C Offset: 0x829FA6C VA: 0x829FA6C
	|-List<bool>.AddWithResize
	|
	|-RVA: 0x82A42D8 Offset: 0x82A42D8 VA: 0x82A42D8
	|-List<Bounds>.AddWithResize
	|
	|-RVA: 0x82A8E78 Offset: 0x82A8E78 VA: 0x82A8E78
	|-List<byte>.AddWithResize
	|
	|-RVA: 0x82AD65C Offset: 0x82AD65C VA: 0x82AD65C
	|-List<char>.AddWithResize
	|
	|-RVA: 0x82B1EA4 Offset: 0x82B1EA4 VA: 0x82B1EA4
	|-List<Color>.AddWithResize
	|
	|-RVA: 0x82B6A40 Offset: 0x82B6A40 VA: 0x82B6A40
	|-List<Color32>.AddWithResize
	|
	|-RVA: 0x82BB320 Offset: 0x82BB320 VA: 0x82BB320
	|-List<CombineInstance>.AddWithResize
	|
	|-RVA: 0x82C0338 Offset: 0x82C0338 VA: 0x82C0338
	|-List<ConstraintSource>.AddWithResize
	|
	|-RVA: 0x82C4CA8 Offset: 0x82C4CA8 VA: 0x82C4CA8
	|-List<double>.AddWithResize
	|
	|-RVA: 0x82C95E4 Offset: 0x82C95E4 VA: 0x82C95E4
	|-List<EntityInfo>.AddWithResize
	|
	|-RVA: 0x82CE1F0 Offset: 0x82CE1F0 VA: 0x82CE1F0
	|-List<FCoroutine>.AddWithResize
	|
	|-RVA: 0x82D2BBC Offset: 0x82D2BBC VA: 0x82D2BBC
	|-List<Frame>.AddWithResize
	|
	|-RVA: 0x82D7660 Offset: 0x82D7660 VA: 0x82D7660
	|-List<HMGPJFPFGNN>.AddWithResize
	|
	|-RVA: 0x82DC200 Offset: 0x82DC200 VA: 0x82DC200
	|-List<short>.AddWithResize
	|
	|-RVA: 0x82E09DC Offset: 0x82E09DC VA: 0x82E09DC
	|-List<int>.AddWithResize
	|
	|-RVA: 0x82E51C4 Offset: 0x82E51C4 VA: 0x82E51C4
	|-List<Int32Enum>.AddWithResize
	|
	|-RVA: 0x82E99AC Offset: 0x82E99AC VA: 0x82E99AC
	|-List<long>.AddWithResize
	|
	|-RVA: 0x82EE190 Offset: 0x82EE190 VA: 0x82EE190
	|-List<IntPtr>.AddWithResize
	|
	|-RVA: 0x82F29A0 Offset: 0x82F29A0 VA: 0x82F29A0
	|-List<IntervalNode>.AddWithResize
	|
	|-RVA: 0x82F7364 Offset: 0x82F7364 VA: 0x82F7364
	|-List<IntervalTreeNode>.AddWithResize
	|
	|-RVA: 0x82FBF94 Offset: 0x82FBF94 VA: 0x82FBF94
	|-List<Matrix4x4>.AddWithResize
	|
	|-RVA: 0x8300B30 Offset: 0x8300B30 VA: 0x8300B30
	|-List<object>.AddWithResize
	|
	|-RVA: 0x83053F8 Offset: 0x83053F8 VA: 0x83053F8
	|-List<Playable>.AddWithResize
	|
	|-RVA: 0x8309D9C Offset: 0x8309D9C VA: 0x8309D9C
	|-List<PlayableBinding>.AddWithResize
	|
	|-RVA: 0x830E860 Offset: 0x830E860 VA: 0x830E860
	|-List<PropertyMetadata>.AddWithResize
	|
	|-RVA: 0x83134F0 Offset: 0x83134F0 VA: 0x83134F0
	|-List<PropertyMetadata>.AddWithResize
	|
	|-RVA: 0x8318130 Offset: 0x8318130 VA: 0x8318130
	|-List<Quaternion>.AddWithResize
	|
	|-RVA: 0x831CD74 Offset: 0x831CD74 VA: 0x831CD74
	|-List<RaycastHit>.AddWithResize
	|
	|-RVA: 0x83219D8 Offset: 0x83219D8 VA: 0x83219D8
	|-List<RaycastHit2D>.AddWithResize
	|
	|-RVA: 0x832660C Offset: 0x832660C VA: 0x832660C
	|-List<Rect>.AddWithResize
	|
	|-RVA: 0x832B1A8 Offset: 0x832B1A8 VA: 0x832B1A8
	|-List<ResourceID>.AddWithResize
	|
	|-RVA: 0x832F9A4 Offset: 0x832F9A4 VA: 0x832F9A4
	|-List<sbyte>.AddWithResize
	|
	|-RVA: 0x8334184 Offset: 0x8334184 VA: 0x8334184
	|-List<Scene>.AddWithResize
	|
	|-RVA: 0x8338998 Offset: 0x8338998 VA: 0x8338998
	|-List<float>.AddWithResize
	|
	|-RVA: 0x833D31C Offset: 0x833D31C VA: 0x833D31C
	|-List<SphericalHarmonicsL2>.AddWithResize
	|
	|-RVA: 0x834238C Offset: 0x834238C VA: 0x834238C
	|-List<SubMeshDescriptor>.AddWithResize
	|
	|-RVA: 0x837A848 Offset: 0x837A848 VA: 0x837A848
	|-List<UGCBytecodeInstruction>.AddWithResize
	|
	|-RVA: 0x837F4D8 Offset: 0x837F4D8 VA: 0x837F4D8
	|-List<UIVertex>.AddWithResize
	|
	|-RVA: 0x83844E0 Offset: 0x83844E0 VA: 0x83844E0
	|-List<UInt128>.AddWithResize
	|
	|-RVA: 0x8388E0C Offset: 0x8388E0C VA: 0x8388E0C
	|-List<ushort>.AddWithResize
	|
	|-RVA: 0x838D5F0 Offset: 0x838D5F0 VA: 0x838D5F0
	|-List<uint>.AddWithResize
	|
	|-RVA: 0x8391DD8 Offset: 0x8391DD8 VA: 0x8391DD8
	|-List<UInt32Enum>.AddWithResize
	|
	|-RVA: 0x83965C0 Offset: 0x83965C0 VA: 0x83965C0
	|-List<ulong>.AddWithResize
	|
	|-RVA: 0x839ADC8 Offset: 0x839ADC8 VA: 0x839ADC8
	|-List<Vector2>.AddWithResize
	|
	|-RVA: 0x839F760 Offset: 0x839F760 VA: 0x839F760
	|-List<Vector2Int>.AddWithResize
	|
	|-RVA: 0x83A3FC0 Offset: 0x83A3FC0 VA: 0x83A3FC0
	|-List<Vector3>.AddWithResize
	|
	|-RVA: 0x83A8B74 Offset: 0x83A8B74 VA: 0x83A8B74
	|-List<Vector4>.AddWithResize
	|
	|-RVA: 0x83AD738 Offset: 0x83AD738 VA: 0x83AD738
	|-List<VertexAttributeDescriptor>.AddWithResize
	|
	|-RVA: 0x83B26B8 Offset: 0x83B26B8 VA: 0x83B26B8
	|-List<__Il2CppFullySharedGenericType>.AddWithResize
	|
	|-RVA: 0x83B8E68 Offset: 0x83B8E68 VA: 0x83B8E68
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.AddWithResize
	|
	|-RVA: 0x83BD894 Offset: 0x83BD894 VA: 0x83BD894
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.AddWithResize
	|
	|-RVA: 0x83C2610 Offset: 0x83C2610 VA: 0x83C2610
	|-List<AdminAbuseChatHistoryFeed.StableKey>.AddWithResize
	|
	|-RVA: 0x83C6FD4 Offset: 0x83C6FD4 VA: 0x83C6FD4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AddWithResize
	|
	|-RVA: 0x83CBBF0 Offset: 0x83CBBF0 VA: 0x83CBBF0
	|-List<BeforeRenderHelper.OrderBlock>.AddWithResize
	|
	|-RVA: 0x83D05A0 Offset: 0x83D05A0 VA: 0x83D05A0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.AddWithResize
	|
	|-RVA: 0x83D4EF8 Offset: 0x83D4EF8 VA: 0x83D4EF8
	|-List<GrassSystem.GrassBufferInfo>.AddWithResize
	|
	|-RVA: 0x83D9758 Offset: 0x83D9758 VA: 0x83D9758
	|-List<LightmapStorage.RendererInfo>.AddWithResize
	|
	|-RVA: 0x83DE288 Offset: 0x83DE288 VA: 0x83DE288
	|-List<ParticleSystem.Particle>.AddWithResize
	|
	|-RVA: 0x83E34EC Offset: 0x83E34EC VA: 0x83E34EC
	|-List<Player.MHCOMBHKKMK>.AddWithResize
	|
	|-RVA: 0x83E80DC Offset: 0x83E80DC VA: 0x83E80DC
	|-List<PlayerAudioComponent.LACMABJNPLK>.AddWithResize
	|
	|-RVA: 0x83EC8DC Offset: 0x83EC8DC VA: 0x83EC8DC
	|-List<RegexCharClass.SingleRange>.AddWithResize
	|
	|-RVA: 0x83F1180 Offset: 0x83F1180 VA: 0x83F1180
	|-List<TimeNotificationBehaviour.NotificationEntry>.AddWithResize
	|
	|-RVA: 0x83F5E18 Offset: 0x83F5E18 VA: 0x83F5E18
	|-List<UGCAssetProviderStore.IndexFileCandidate>.AddWithResize
	|
	|-RVA: 0x83FAA18 Offset: 0x83FAA18 VA: 0x83FAA18
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.AddWithResize
	|
	|-RVA: 0x83FF424 Offset: 0x83FF424 VA: 0x83FF424
	|-List<UIInGameScene.ItemMarkOverlapEntry>.AddWithResize
	|
	|-RVA: 0x8403E34 Offset: 0x8403E34 VA: 0x8403E34
	|-List<UIModelAdminAbuse.PlayerStateBuff>.AddWithResize
	|
	|-RVA: 0x8408694 Offset: 0x8408694 VA: 0x8408694
	|-List<UIPanel.NativeDrawCallRange>.AddWithResize
	|
	|-RVA: 0x840D158 Offset: 0x840D158 VA: 0x840D158
	|-List<UnitySynchronizationContext.WorkRequest>.AddWithResize
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228564 Offset: 0x8228564 VA: 0x8228564
	|-List<ArraySegment<byte>>.System.Collections.IList.Add
	|
	|-RVA: 0x822CF98 Offset: 0x822CF98 VA: 0x822CF98
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8231BC0 Offset: 0x8231BC0 VA: 0x8231BC0
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x82365B4 Offset: 0x82365B4 VA: 0x82365B4
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x823AE38 Offset: 0x823AE38 VA: 0x823AE38
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x823F82C Offset: 0x823F82C VA: 0x823F82C
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x8244018 Offset: 0x8244018 VA: 0x8244018
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Add
	|
	|-RVA: 0x8248804 Offset: 0x8248804 VA: 0x8248804
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x824D048 Offset: 0x824D048 VA: 0x824D048
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x82519AC Offset: 0x82519AC VA: 0x82519AC
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x82561F0 Offset: 0x82561F0 VA: 0x82561F0
	|-List<KeyValuePair<long, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x825AB9C Offset: 0x825AB9C VA: 0x825AB9C
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x825F534 Offset: 0x825F534 VA: 0x825F534
	|-List<KeyValuePair<object, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x8263ECC Offset: 0x8263ECC VA: 0x8263ECC
	|-List<KeyValuePair<object, long>>.System.Collections.IList.Add
	|
	|-RVA: 0x8268864 Offset: 0x8268864 VA: 0x8268864
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x826D20C Offset: 0x826D20C VA: 0x826D20C
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8271BC8 Offset: 0x8271BC8 VA: 0x8271BC8
	|-List<KeyValuePair<float, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x827652C Offset: 0x827652C VA: 0x827652C
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.Add
	|
	|-RVA: 0x827AD18 Offset: 0x827AD18 VA: 0x827AD18
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.Add
	|
	|-RVA: 0x827F55C Offset: 0x827F55C VA: 0x827F55C
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.Add
	|
	|-RVA: 0x8283EC0 Offset: 0x8283EC0 VA: 0x8283EC0
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.Add
	|
	|-RVA: 0x8288728 Offset: 0x8288728 VA: 0x8288728
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x828D39C Offset: 0x828D39C VA: 0x828D39C
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.Add
	|
	|-RVA: 0x8291F38 Offset: 0x8291F38 VA: 0x8291F38
	|-List<AnimatorClipInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x829677C Offset: 0x829677C VA: 0x829677C
	|-List<AnimatorClipInfoEx>.System.Collections.IList.Add
	|
	|-RVA: 0x829B190 Offset: 0x829B190 VA: 0x829B190
	|-List<BoneWeight>.System.Collections.IList.Add
	|
	|-RVA: 0x829FB4C Offset: 0x829FB4C VA: 0x829FB4C
	|-List<bool>.System.Collections.IList.Add
	|
	|-RVA: 0x82A43F0 Offset: 0x82A43F0 VA: 0x82A43F0
	|-List<Bounds>.System.Collections.IList.Add
	|
	|-RVA: 0x82A8F58 Offset: 0x82A8F58 VA: 0x82A8F58
	|-List<byte>.System.Collections.IList.Add
	|
	|-RVA: 0x82AD73C Offset: 0x82AD73C VA: 0x82AD73C
	|-List<char>.System.Collections.IList.Add
	|
	|-RVA: 0x82B1F9C Offset: 0x82B1F9C VA: 0x82B1F9C
	|-List<Color>.System.Collections.IList.Add
	|
	|-RVA: 0x82B6B20 Offset: 0x82B6B20 VA: 0x82B6B20
	|-List<Color32>.System.Collections.IList.Add
	|
	|-RVA: 0x82BB468 Offset: 0x82BB468 VA: 0x82BB468
	|-List<CombineInstance>.System.Collections.IList.Add
	|
	|-RVA: 0x82C0420 Offset: 0x82C0420 VA: 0x82C0420
	|-List<ConstraintSource>.System.Collections.IList.Add
	|
	|-RVA: 0x82C4D88 Offset: 0x82C4D88 VA: 0x82C4D88
	|-List<double>.System.Collections.IList.Add
	|
	|-RVA: 0x82C9700 Offset: 0x82C9700 VA: 0x82C9700
	|-List<EntityInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x82CE2D8 Offset: 0x82CE2D8 VA: 0x82CE2D8
	|-List<FCoroutine>.System.Collections.IList.Add
	|
	|-RVA: 0x82D2CC0 Offset: 0x82D2CC0 VA: 0x82D2CC0
	|-List<Frame>.System.Collections.IList.Add
	|
	|-RVA: 0x82D7778 Offset: 0x82D7778 VA: 0x82D7778
	|-List<HMGPJFPFGNN>.System.Collections.IList.Add
	|
	|-RVA: 0x82DC2E0 Offset: 0x82DC2E0 VA: 0x82DC2E0
	|-List<short>.System.Collections.IList.Add
	|
	|-RVA: 0x82E0ABC Offset: 0x82E0ABC VA: 0x82E0ABC
	|-List<int>.System.Collections.IList.Add
	|
	|-RVA: 0x82E52A4 Offset: 0x82E52A4 VA: 0x82E52A4
	|-List<Int32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x82E9A8C Offset: 0x82E9A8C VA: 0x82E9A8C
	|-List<long>.System.Collections.IList.Add
	|
	|-RVA: 0x82EE270 Offset: 0x82EE270 VA: 0x82EE270
	|-List<IntPtr>.System.Collections.IList.Add
	|
	|-RVA: 0x82F2A84 Offset: 0x82F2A84 VA: 0x82F2A84
	|-List<IntervalNode>.System.Collections.IList.Add
	|
	|-RVA: 0x82F747C Offset: 0x82F747C VA: 0x82F747C
	|-List<IntervalTreeNode>.System.Collections.IList.Add
	|
	|-RVA: 0x82FC0A8 Offset: 0x82FC0A8 VA: 0x82FC0A8
	|-List<Matrix4x4>.System.Collections.IList.Add
	|
	|-RVA: 0x8300C14 Offset: 0x8300C14 VA: 0x8300C14
	|-List<object>.System.Collections.IList.Add
	|
	|-RVA: 0x83054DC Offset: 0x83054DC VA: 0x83054DC
	|-List<Playable>.System.Collections.IList.Add
	|
	|-RVA: 0x8309EA0 Offset: 0x8309EA0 VA: 0x8309EA0
	|-List<PlayableBinding>.System.Collections.IList.Add
	|
	|-RVA: 0x830E980 Offset: 0x830E980 VA: 0x830E980
	|-List<PropertyMetadata>.System.Collections.IList.Add
	|
	|-RVA: 0x8313610 Offset: 0x8313610 VA: 0x8313610
	|-List<PropertyMetadata>.System.Collections.IList.Add
	|
	|-RVA: 0x8318228 Offset: 0x8318228 VA: 0x8318228
	|-List<Quaternion>.System.Collections.IList.Add
	|
	|-RVA: 0x831CE8C Offset: 0x831CE8C VA: 0x831CE8C
	|-List<RaycastHit>.System.Collections.IList.Add
	|
	|-RVA: 0x8321AF0 Offset: 0x8321AF0 VA: 0x8321AF0
	|-List<RaycastHit2D>.System.Collections.IList.Add
	|
	|-RVA: 0x8326704 Offset: 0x8326704 VA: 0x8326704
	|-List<Rect>.System.Collections.IList.Add
	|
	|-RVA: 0x832B288 Offset: 0x832B288 VA: 0x832B288
	|-List<ResourceID>.System.Collections.IList.Add
	|
	|-RVA: 0x832FA84 Offset: 0x832FA84 VA: 0x832FA84
	|-List<sbyte>.System.Collections.IList.Add
	|
	|-RVA: 0x8334264 Offset: 0x8334264 VA: 0x8334264
	|-List<Scene>.System.Collections.IList.Add
	|
	|-RVA: 0x8338A78 Offset: 0x8338A78 VA: 0x8338A78
	|-List<float>.System.Collections.IList.Add
	|
	|-RVA: 0x833D464 Offset: 0x833D464 VA: 0x833D464
	|-List<SphericalHarmonicsL2>.System.Collections.IList.Add
	|
	|-RVA: 0x83424A4 Offset: 0x83424A4 VA: 0x83424A4
	|-List<SubMeshDescriptor>.System.Collections.IList.Add
	|
	|-RVA: 0x837A960 Offset: 0x837A960 VA: 0x837A960
	|-List<UGCBytecodeInstruction>.System.Collections.IList.Add
	|
	|-RVA: 0x837F620 Offset: 0x837F620 VA: 0x837F620
	|-List<UIVertex>.System.Collections.IList.Add
	|
	|-RVA: 0x83845C4 Offset: 0x83845C4 VA: 0x83845C4
	|-List<UInt128>.System.Collections.IList.Add
	|
	|-RVA: 0x8388EEC Offset: 0x8388EEC VA: 0x8388EEC
	|-List<ushort>.System.Collections.IList.Add
	|
	|-RVA: 0x838D6D0 Offset: 0x838D6D0 VA: 0x838D6D0
	|-List<uint>.System.Collections.IList.Add
	|
	|-RVA: 0x8391EB8 Offset: 0x8391EB8 VA: 0x8391EB8
	|-List<UInt32Enum>.System.Collections.IList.Add
	|
	|-RVA: 0x83966A0 Offset: 0x83966A0 VA: 0x83966A0
	|-List<ulong>.System.Collections.IList.Add
	|
	|-RVA: 0x839AEAC Offset: 0x839AEAC VA: 0x839AEAC
	|-List<Vector2>.System.Collections.IList.Add
	|
	|-RVA: 0x839F840 Offset: 0x839F840 VA: 0x839F840
	|-List<Vector2Int>.System.Collections.IList.Add
	|
	|-RVA: 0x83A40B8 Offset: 0x83A40B8 VA: 0x83A40B8
	|-List<Vector3>.System.Collections.IList.Add
	|
	|-RVA: 0x83A8C6C Offset: 0x83A8C6C VA: 0x83A8C6C
	|-List<Vector4>.System.Collections.IList.Add
	|
	|-RVA: 0x83AD81C Offset: 0x83AD81C VA: 0x83AD81C
	|-List<VertexAttributeDescriptor>.System.Collections.IList.Add
	|
	|-RVA: 0x83B28A8 Offset: 0x83B28A8 VA: 0x83B28A8
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.Add
	|
	|-RVA: 0x83B8F54 Offset: 0x83B8F54 VA: 0x83B8F54
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Add
	|
	|-RVA: 0x83BD9B4 Offset: 0x83BD9B4 VA: 0x83BD9B4
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Add
	|
	|-RVA: 0x83C26F4 Offset: 0x83C26F4 VA: 0x83C26F4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Add
	|
	|-RVA: 0x83C70EC Offset: 0x83C70EC VA: 0x83C70EC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x83CBCDC Offset: 0x83CBCDC VA: 0x83CBCDC
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Add
	|
	|-RVA: 0x83D0688 Offset: 0x83D0688 VA: 0x83D0688
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Add
	|
	|-RVA: 0x83D4FD8 Offset: 0x83D4FD8 VA: 0x83D4FD8
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x83D985C Offset: 0x83D985C VA: 0x83D985C
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.Add
	|
	|-RVA: 0x83DE3E8 Offset: 0x83DE3E8 VA: 0x83DE3E8
	|-List<ParticleSystem.Particle>.System.Collections.IList.Add
	|
	|-RVA: 0x83E360C Offset: 0x83E360C VA: 0x83E360C
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.Add
	|
	|-RVA: 0x83E81BC Offset: 0x83E81BC VA: 0x83E81BC
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Add
	|
	|-RVA: 0x83EC9BC Offset: 0x83EC9BC VA: 0x83EC9BC
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.Add
	|
	|-RVA: 0x83F12A0 Offset: 0x83F12A0 VA: 0x83F12A0
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x83F5F38 Offset: 0x83F5F38 VA: 0x83F5F38
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Add
	|
	|-RVA: 0x83FAAFC Offset: 0x83FAAFC VA: 0x83FAAFC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Add
	|
	|-RVA: 0x83FF528 Offset: 0x83FF528 VA: 0x83FF528
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Add
	|
	|-RVA: 0x8403F14 Offset: 0x8403F14 VA: 0x8403F14
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Add
	|
	|-RVA: 0x8408798 Offset: 0x8408798 VA: 0x8408798
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.Add
	|
	|-RVA: 0x840D278 Offset: 0x840D278 VA: 0x840D278
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82287B8 Offset: 0x82287B8 VA: 0x82287B8
	|-List<ArraySegment<byte>>.AddRange
	|
	|-RVA: 0x822D208 Offset: 0x822D208 VA: 0x822D208
	|-List<IntervalTree.Entry<object>>.AddRange
	|
	|-RVA: 0x8231E18 Offset: 0x8231E18 VA: 0x8231E18
	|-List<KeyValuePair<Bounds, object>>.AddRange
	|
	|-RVA: 0x82367F8 Offset: 0x82367F8 VA: 0x82367F8
	|-List<KeyValuePair<byte, uint>>.AddRange
	|
	|-RVA: 0x823B090 Offset: 0x823B090 VA: 0x823B090
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.AddRange
	|
	|-RVA: 0x823FA70 Offset: 0x823FA70 VA: 0x823FA70
	|-List<KeyValuePair<int, bool>>.AddRange
	|
	|-RVA: 0x824425C Offset: 0x824425C VA: 0x824425C
	|-List<KeyValuePair<int, short>>.AddRange
	|
	|-RVA: 0x8248A48 Offset: 0x8248A48 VA: 0x8248A48
	|-List<KeyValuePair<int, int>>.AddRange
	|
	|-RVA: 0x824D2A0 Offset: 0x824D2A0 VA: 0x824D2A0
	|-List<KeyValuePair<int, object>>.AddRange
	|
	|-RVA: 0x8251BF0 Offset: 0x8251BF0 VA: 0x8251BF0
	|-List<KeyValuePair<int, uint>>.AddRange
	|
	|-RVA: 0x8256448 Offset: 0x8256448 VA: 0x8256448
	|-List<KeyValuePair<long, object>>.AddRange
	|
	|-RVA: 0x825ADF0 Offset: 0x825ADF0 VA: 0x825ADF0
	|-List<KeyValuePair<object, bool>>.AddRange
	|
	|-RVA: 0x825F788 Offset: 0x825F788 VA: 0x825F788
	|-List<KeyValuePair<object, int>>.AddRange
	|
	|-RVA: 0x8264120 Offset: 0x8264120 VA: 0x8264120
	|-List<KeyValuePair<object, long>>.AddRange
	|
	|-RVA: 0x8268AB8 Offset: 0x8268AB8 VA: 0x8268AB8
	|-List<KeyValuePair<object, object>>.AddRange
	|
	|-RVA: 0x826D464 Offset: 0x826D464 VA: 0x826D464
	|-List<KeyValuePair<ResourceID, object>>.AddRange
	|
	|-RVA: 0x8271E20 Offset: 0x8271E20 VA: 0x8271E20
	|-List<KeyValuePair<float, object>>.AddRange
	|
	|-RVA: 0x8276770 Offset: 0x8276770 VA: 0x8276770
	|-List<KeyValuePair<uint, bool>>.AddRange
	|
	|-RVA: 0x827AF5C Offset: 0x827AF5C VA: 0x827AF5C
	|-List<KeyValuePair<uint, int>>.AddRange
	|
	|-RVA: 0x827F7B4 Offset: 0x827F7B4 VA: 0x827F7B4
	|-List<KeyValuePair<uint, object>>.AddRange
	|
	|-RVA: 0x8284104 Offset: 0x8284104 VA: 0x8284104
	|-List<KeyValuePair<uint, uint>>.AddRange
	|
	|-RVA: 0x8288988 Offset: 0x8288988 VA: 0x8288988
	|-List<KeyValuePair<Vector3, float>>.AddRange
	|
	|-RVA: 0x828D610 Offset: 0x828D610 VA: 0x828D610
	|-List<ValueTuple<object, object, float>>.AddRange
	|
	|-RVA: 0x829217C Offset: 0x829217C VA: 0x829217C
	|-List<AnimatorClipInfo>.AddRange
	|
	|-RVA: 0x82969D8 Offset: 0x82969D8 VA: 0x82969D8
	|-List<AnimatorClipInfoEx>.AddRange
	|
	|-RVA: 0x829B3EC Offset: 0x829B3EC VA: 0x829B3EC
	|-List<BoneWeight>.AddRange
	|
	|-RVA: 0x829FD90 Offset: 0x829FD90 VA: 0x829FD90
	|-List<bool>.AddRange
	|
	|-RVA: 0x82A4668 Offset: 0x82A4668 VA: 0x82A4668
	|-List<Bounds>.AddRange
	|
	|-RVA: 0x82A919C Offset: 0x82A919C VA: 0x82A919C
	|-List<byte>.AddRange
	|
	|-RVA: 0x82AD980 Offset: 0x82AD980 VA: 0x82AD980
	|-List<char>.AddRange
	|
	|-RVA: 0x82B21FC Offset: 0x82B21FC VA: 0x82B21FC
	|-List<Color>.AddRange
	|
	|-RVA: 0x82B6D64 Offset: 0x82B6D64 VA: 0x82B6D64
	|-List<Color32>.AddRange
	|
	|-RVA: 0x82BB718 Offset: 0x82BB718 VA: 0x82BB718
	|-List<CombineInstance>.AddRange
	|
	|-RVA: 0x82C0674 Offset: 0x82C0674 VA: 0x82C0674
	|-List<ConstraintSource>.AddRange
	|
	|-RVA: 0x82C4FD4 Offset: 0x82C4FD4 VA: 0x82C4FD4
	|-List<double>.AddRange
	|
	|-RVA: 0x82C9970 Offset: 0x82C9970 VA: 0x82C9970
	|-List<EntityInfo>.AddRange
	|
	|-RVA: 0x82CE52C Offset: 0x82CE52C VA: 0x82CE52C
	|-List<FCoroutine>.AddRange
	|
	|-RVA: 0x82D2F18 Offset: 0x82D2F18 VA: 0x82D2F18
	|-List<Frame>.AddRange
	|
	|-RVA: 0x82D79F0 Offset: 0x82D79F0 VA: 0x82D79F0
	|-List<HMGPJFPFGNN>.AddRange
	|
	|-RVA: 0x82DC524 Offset: 0x82DC524 VA: 0x82DC524
	|-List<short>.AddRange
	|
	|-RVA: 0x82E0D00 Offset: 0x82E0D00 VA: 0x82E0D00
	|-List<int>.AddRange
	|
	|-RVA: 0x82E54E8 Offset: 0x82E54E8 VA: 0x82E54E8
	|-List<Int32Enum>.AddRange
	|
	|-RVA: 0x82E9CD0 Offset: 0x82E9CD0 VA: 0x82E9CD0
	|-List<long>.AddRange
	|
	|-RVA: 0x82EE4B4 Offset: 0x82EE4B4 VA: 0x82EE4B4
	|-List<IntPtr>.AddRange
	|
	|-RVA: 0x82F2CE0 Offset: 0x82F2CE0 VA: 0x82F2CE0
	|-List<IntervalNode>.AddRange
	|
	|-RVA: 0x82F76F4 Offset: 0x82F76F4 VA: 0x82F76F4
	|-List<IntervalTreeNode>.AddRange
	|
	|-RVA: 0x82FC31C Offset: 0x82FC31C VA: 0x82FC31C
	|-List<Matrix4x4>.AddRange
	|
	|-RVA: 0x8300E68 Offset: 0x8300E68 VA: 0x8300E68
	|-List<object>.AddRange
	|
	|-RVA: 0x8305738 Offset: 0x8305738 VA: 0x8305738
	|-List<Playable>.AddRange
	|
	|-RVA: 0x830A0F8 Offset: 0x830A0F8 VA: 0x830A0F8
	|-List<PlayableBinding>.AddRange
	|
	|-RVA: 0x830EBF4 Offset: 0x830EBF4 VA: 0x830EBF4
	|-List<PropertyMetadata>.AddRange
	|
	|-RVA: 0x8313884 Offset: 0x8313884 VA: 0x8313884
	|-List<PropertyMetadata>.AddRange
	|
	|-RVA: 0x8318488 Offset: 0x8318488 VA: 0x8318488
	|-List<Quaternion>.AddRange
	|
	|-RVA: 0x831D104 Offset: 0x831D104 VA: 0x831D104
	|-List<RaycastHit>.AddRange
	|
	|-RVA: 0x8321D68 Offset: 0x8321D68 VA: 0x8321D68
	|-List<RaycastHit2D>.AddRange
	|
	|-RVA: 0x8326964 Offset: 0x8326964 VA: 0x8326964
	|-List<Rect>.AddRange
	|
	|-RVA: 0x832B4CC Offset: 0x832B4CC VA: 0x832B4CC
	|-List<ResourceID>.AddRange
	|
	|-RVA: 0x832FCC8 Offset: 0x832FCC8 VA: 0x832FCC8
	|-List<sbyte>.AddRange
	|
	|-RVA: 0x83344A8 Offset: 0x83344A8 VA: 0x83344A8
	|-List<Scene>.AddRange
	|
	|-RVA: 0x8338CC4 Offset: 0x8338CC4 VA: 0x8338CC4
	|-List<float>.AddRange
	|
	|-RVA: 0x833D714 Offset: 0x833D714 VA: 0x833D714
	|-List<SphericalHarmonicsL2>.AddRange
	|
	|-RVA: 0x834271C Offset: 0x834271C VA: 0x834271C
	|-List<SubMeshDescriptor>.AddRange
	|
	|-RVA: 0x837ABD8 Offset: 0x837ABD8 VA: 0x837ABD8
	|-List<UGCBytecodeInstruction>.AddRange
	|
	|-RVA: 0x837F8D0 Offset: 0x837F8D0 VA: 0x837F8D0
	|-List<UIVertex>.AddRange
	|
	|-RVA: 0x8384820 Offset: 0x8384820 VA: 0x8384820
	|-List<UInt128>.AddRange
	|
	|-RVA: 0x8389130 Offset: 0x8389130 VA: 0x8389130
	|-List<ushort>.AddRange
	|
	|-RVA: 0x838D914 Offset: 0x838D914 VA: 0x838D914
	|-List<uint>.AddRange
	|
	|-RVA: 0x83920FC Offset: 0x83920FC VA: 0x83920FC
	|-List<UInt32Enum>.AddRange
	|
	|-RVA: 0x83968E4 Offset: 0x83968E4 VA: 0x83968E4
	|-List<ulong>.AddRange
	|
	|-RVA: 0x839B104 Offset: 0x839B104 VA: 0x839B104
	|-List<Vector2>.AddRange
	|
	|-RVA: 0x839FA84 Offset: 0x839FA84 VA: 0x839FA84
	|-List<Vector2Int>.AddRange
	|
	|-RVA: 0x83A4320 Offset: 0x83A4320 VA: 0x83A4320
	|-List<Vector3>.AddRange
	|
	|-RVA: 0x83A8ECC Offset: 0x83A8ECC VA: 0x83A8ECC
	|-List<Vector4>.AddRange
	|
	|-RVA: 0x83ADA78 Offset: 0x83ADA78 VA: 0x83ADA78
	|-List<VertexAttributeDescriptor>.AddRange
	|
	|-RVA: 0x83B2BC0 Offset: 0x83B2BC0 VA: 0x83B2BC0
	|-List<__Il2CppFullySharedGenericType>.AddRange
	|
	|-RVA: 0x83B91AC Offset: 0x83B91AC VA: 0x83B91AC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.AddRange
	|
	|-RVA: 0x83BDC30 Offset: 0x83BDC30 VA: 0x83BDC30
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.AddRange
	|
	|-RVA: 0x83C2950 Offset: 0x83C2950 VA: 0x83C2950
	|-List<AdminAbuseChatHistoryFeed.StableKey>.AddRange
	|
	|-RVA: 0x83C7364 Offset: 0x83C7364 VA: 0x83C7364
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AddRange
	|
	|-RVA: 0x83CBF34 Offset: 0x83CBF34 VA: 0x83CBF34
	|-List<BeforeRenderHelper.OrderBlock>.AddRange
	|
	|-RVA: 0x83D08DC Offset: 0x83D08DC VA: 0x83D08DC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.AddRange
	|
	|-RVA: 0x83D521C Offset: 0x83D521C VA: 0x83D521C
	|-List<GrassSystem.GrassBufferInfo>.AddRange
	|
	|-RVA: 0x83D9AB4 Offset: 0x83D9AB4 VA: 0x83D9AB4
	|-List<LightmapStorage.RendererInfo>.AddRange
	|
	|-RVA: 0x83DE6B0 Offset: 0x83DE6B0 VA: 0x83DE6B0
	|-List<ParticleSystem.Particle>.AddRange
	|
	|-RVA: 0x83E3880 Offset: 0x83E3880 VA: 0x83E3880
	|-List<Player.MHCOMBHKKMK>.AddRange
	|
	|-RVA: 0x83E8400 Offset: 0x83E8400 VA: 0x83E8400
	|-List<PlayerAudioComponent.LACMABJNPLK>.AddRange
	|
	|-RVA: 0x83ECC00 Offset: 0x83ECC00 VA: 0x83ECC00
	|-List<RegexCharClass.SingleRange>.AddRange
	|
	|-RVA: 0x83F1514 Offset: 0x83F1514 VA: 0x83F1514
	|-List<TimeNotificationBehaviour.NotificationEntry>.AddRange
	|
	|-RVA: 0x83F61AC Offset: 0x83F61AC VA: 0x83F61AC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.AddRange
	|
	|-RVA: 0x83FAD54 Offset: 0x83FAD54 VA: 0x83FAD54
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.AddRange
	|
	|-RVA: 0x83FF780 Offset: 0x83FF780 VA: 0x83FF780
	|-List<UIInGameScene.ItemMarkOverlapEntry>.AddRange
	|
	|-RVA: 0x8404158 Offset: 0x8404158 VA: 0x8404158
	|-List<UIModelAdminAbuse.PlayerStateBuff>.AddRange
	|
	|-RVA: 0x84089F0 Offset: 0x84089F0 VA: 0x84089F0
	|-List<UIPanel.NativeDrawCallRange>.AddRange
	|
	|-RVA: 0x840D4EC Offset: 0x840D4EC VA: 0x840D4EC
	|-List<UnitySynchronizationContext.WorkRequest>.AddRange
	*/

	// RVA: -1 Offset: -1
	public ReadOnlyCollection<T> AsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228810 Offset: 0x8228810 VA: 0x8228810
	|-List<ArraySegment<byte>>.AsReadOnly
	|
	|-RVA: 0x822D260 Offset: 0x822D260 VA: 0x822D260
	|-List<IntervalTree.Entry<object>>.AsReadOnly
	|
	|-RVA: 0x8231E70 Offset: 0x8231E70 VA: 0x8231E70
	|-List<KeyValuePair<Bounds, object>>.AsReadOnly
	|
	|-RVA: 0x8236850 Offset: 0x8236850 VA: 0x8236850
	|-List<KeyValuePair<byte, uint>>.AsReadOnly
	|
	|-RVA: 0x823B0E8 Offset: 0x823B0E8 VA: 0x823B0E8
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.AsReadOnly
	|
	|-RVA: 0x823FAC8 Offset: 0x823FAC8 VA: 0x823FAC8
	|-List<KeyValuePair<int, bool>>.AsReadOnly
	|
	|-RVA: 0x82442B4 Offset: 0x82442B4 VA: 0x82442B4
	|-List<KeyValuePair<int, short>>.AsReadOnly
	|
	|-RVA: 0x8248AA0 Offset: 0x8248AA0 VA: 0x8248AA0
	|-List<KeyValuePair<int, int>>.AsReadOnly
	|
	|-RVA: 0x824D2F8 Offset: 0x824D2F8 VA: 0x824D2F8
	|-List<KeyValuePair<int, object>>.AsReadOnly
	|
	|-RVA: 0x8251C48 Offset: 0x8251C48 VA: 0x8251C48
	|-List<KeyValuePair<int, uint>>.AsReadOnly
	|
	|-RVA: 0x82564A0 Offset: 0x82564A0 VA: 0x82564A0
	|-List<KeyValuePair<long, object>>.AsReadOnly
	|
	|-RVA: 0x825AE48 Offset: 0x825AE48 VA: 0x825AE48
	|-List<KeyValuePair<object, bool>>.AsReadOnly
	|
	|-RVA: 0x825F7E0 Offset: 0x825F7E0 VA: 0x825F7E0
	|-List<KeyValuePair<object, int>>.AsReadOnly
	|
	|-RVA: 0x8264178 Offset: 0x8264178 VA: 0x8264178
	|-List<KeyValuePair<object, long>>.AsReadOnly
	|
	|-RVA: 0x8268B10 Offset: 0x8268B10 VA: 0x8268B10
	|-List<KeyValuePair<object, object>>.AsReadOnly
	|
	|-RVA: 0x826D4BC Offset: 0x826D4BC VA: 0x826D4BC
	|-List<KeyValuePair<ResourceID, object>>.AsReadOnly
	|
	|-RVA: 0x8271E78 Offset: 0x8271E78 VA: 0x8271E78
	|-List<KeyValuePair<float, object>>.AsReadOnly
	|
	|-RVA: 0x82767C8 Offset: 0x82767C8 VA: 0x82767C8
	|-List<KeyValuePair<uint, bool>>.AsReadOnly
	|
	|-RVA: 0x827AFB4 Offset: 0x827AFB4 VA: 0x827AFB4
	|-List<KeyValuePair<uint, int>>.AsReadOnly
	|
	|-RVA: 0x827F80C Offset: 0x827F80C VA: 0x827F80C
	|-List<KeyValuePair<uint, object>>.AsReadOnly
	|
	|-RVA: 0x828415C Offset: 0x828415C VA: 0x828415C
	|-List<KeyValuePair<uint, uint>>.AsReadOnly
	|
	|-RVA: 0x82889E0 Offset: 0x82889E0 VA: 0x82889E0
	|-List<KeyValuePair<Vector3, float>>.AsReadOnly
	|
	|-RVA: 0x828D668 Offset: 0x828D668 VA: 0x828D668
	|-List<ValueTuple<object, object, float>>.AsReadOnly
	|
	|-RVA: 0x82921D4 Offset: 0x82921D4 VA: 0x82921D4
	|-List<AnimatorClipInfo>.AsReadOnly
	|
	|-RVA: 0x8296A30 Offset: 0x8296A30 VA: 0x8296A30
	|-List<AnimatorClipInfoEx>.AsReadOnly
	|
	|-RVA: 0x829B444 Offset: 0x829B444 VA: 0x829B444
	|-List<BoneWeight>.AsReadOnly
	|
	|-RVA: 0x829FDE8 Offset: 0x829FDE8 VA: 0x829FDE8
	|-List<bool>.AsReadOnly
	|
	|-RVA: 0x82A46C0 Offset: 0x82A46C0 VA: 0x82A46C0
	|-List<Bounds>.AsReadOnly
	|
	|-RVA: 0x82A91F4 Offset: 0x82A91F4 VA: 0x82A91F4
	|-List<byte>.AsReadOnly
	|
	|-RVA: 0x82AD9D8 Offset: 0x82AD9D8 VA: 0x82AD9D8
	|-List<char>.AsReadOnly
	|
	|-RVA: 0x82B2254 Offset: 0x82B2254 VA: 0x82B2254
	|-List<Color>.AsReadOnly
	|
	|-RVA: 0x82B6DBC Offset: 0x82B6DBC VA: 0x82B6DBC
	|-List<Color32>.AsReadOnly
	|
	|-RVA: 0x82BB770 Offset: 0x82BB770 VA: 0x82BB770
	|-List<CombineInstance>.AsReadOnly
	|
	|-RVA: 0x82C06CC Offset: 0x82C06CC VA: 0x82C06CC
	|-List<ConstraintSource>.AsReadOnly
	|
	|-RVA: 0x82C502C Offset: 0x82C502C VA: 0x82C502C
	|-List<double>.AsReadOnly
	|
	|-RVA: 0x82C99C8 Offset: 0x82C99C8 VA: 0x82C99C8
	|-List<EntityInfo>.AsReadOnly
	|
	|-RVA: 0x82CE584 Offset: 0x82CE584 VA: 0x82CE584
	|-List<FCoroutine>.AsReadOnly
	|
	|-RVA: 0x82D2F70 Offset: 0x82D2F70 VA: 0x82D2F70
	|-List<Frame>.AsReadOnly
	|
	|-RVA: 0x82D7A48 Offset: 0x82D7A48 VA: 0x82D7A48
	|-List<HMGPJFPFGNN>.AsReadOnly
	|
	|-RVA: 0x82DC57C Offset: 0x82DC57C VA: 0x82DC57C
	|-List<short>.AsReadOnly
	|
	|-RVA: 0x82E0D58 Offset: 0x82E0D58 VA: 0x82E0D58
	|-List<int>.AsReadOnly
	|
	|-RVA: 0x82E5540 Offset: 0x82E5540 VA: 0x82E5540
	|-List<Int32Enum>.AsReadOnly
	|
	|-RVA: 0x82E9D28 Offset: 0x82E9D28 VA: 0x82E9D28
	|-List<long>.AsReadOnly
	|
	|-RVA: 0x82EE50C Offset: 0x82EE50C VA: 0x82EE50C
	|-List<IntPtr>.AsReadOnly
	|
	|-RVA: 0x82F2D38 Offset: 0x82F2D38 VA: 0x82F2D38
	|-List<IntervalNode>.AsReadOnly
	|
	|-RVA: 0x82F774C Offset: 0x82F774C VA: 0x82F774C
	|-List<IntervalTreeNode>.AsReadOnly
	|
	|-RVA: 0x82FC374 Offset: 0x82FC374 VA: 0x82FC374
	|-List<Matrix4x4>.AsReadOnly
	|
	|-RVA: 0x8300EC0 Offset: 0x8300EC0 VA: 0x8300EC0
	|-List<object>.AsReadOnly
	|
	|-RVA: 0x8305790 Offset: 0x8305790 VA: 0x8305790
	|-List<Playable>.AsReadOnly
	|
	|-RVA: 0x830A150 Offset: 0x830A150 VA: 0x830A150
	|-List<PlayableBinding>.AsReadOnly
	|
	|-RVA: 0x830EC4C Offset: 0x830EC4C VA: 0x830EC4C
	|-List<PropertyMetadata>.AsReadOnly
	|
	|-RVA: 0x83138DC Offset: 0x83138DC VA: 0x83138DC
	|-List<PropertyMetadata>.AsReadOnly
	|
	|-RVA: 0x83184E0 Offset: 0x83184E0 VA: 0x83184E0
	|-List<Quaternion>.AsReadOnly
	|
	|-RVA: 0x831D15C Offset: 0x831D15C VA: 0x831D15C
	|-List<RaycastHit>.AsReadOnly
	|
	|-RVA: 0x8321DC0 Offset: 0x8321DC0 VA: 0x8321DC0
	|-List<RaycastHit2D>.AsReadOnly
	|
	|-RVA: 0x83269BC Offset: 0x83269BC VA: 0x83269BC
	|-List<Rect>.AsReadOnly
	|
	|-RVA: 0x832B524 Offset: 0x832B524 VA: 0x832B524
	|-List<ResourceID>.AsReadOnly
	|
	|-RVA: 0x832FD20 Offset: 0x832FD20 VA: 0x832FD20
	|-List<sbyte>.AsReadOnly
	|
	|-RVA: 0x8334500 Offset: 0x8334500 VA: 0x8334500
	|-List<Scene>.AsReadOnly
	|
	|-RVA: 0x8338D1C Offset: 0x8338D1C VA: 0x8338D1C
	|-List<float>.AsReadOnly
	|
	|-RVA: 0x833D76C Offset: 0x833D76C VA: 0x833D76C
	|-List<SphericalHarmonicsL2>.AsReadOnly
	|
	|-RVA: 0x8342774 Offset: 0x8342774 VA: 0x8342774
	|-List<SubMeshDescriptor>.AsReadOnly
	|
	|-RVA: 0x837AC30 Offset: 0x837AC30 VA: 0x837AC30
	|-List<UGCBytecodeInstruction>.AsReadOnly
	|
	|-RVA: 0x837F928 Offset: 0x837F928 VA: 0x837F928
	|-List<UIVertex>.AsReadOnly
	|
	|-RVA: 0x8384878 Offset: 0x8384878 VA: 0x8384878
	|-List<UInt128>.AsReadOnly
	|
	|-RVA: 0x8389188 Offset: 0x8389188 VA: 0x8389188
	|-List<ushort>.AsReadOnly
	|
	|-RVA: 0x838D96C Offset: 0x838D96C VA: 0x838D96C
	|-List<uint>.AsReadOnly
	|
	|-RVA: 0x8392154 Offset: 0x8392154 VA: 0x8392154
	|-List<UInt32Enum>.AsReadOnly
	|
	|-RVA: 0x839693C Offset: 0x839693C VA: 0x839693C
	|-List<ulong>.AsReadOnly
	|
	|-RVA: 0x839B15C Offset: 0x839B15C VA: 0x839B15C
	|-List<Vector2>.AsReadOnly
	|
	|-RVA: 0x839FADC Offset: 0x839FADC VA: 0x839FADC
	|-List<Vector2Int>.AsReadOnly
	|
	|-RVA: 0x83A4378 Offset: 0x83A4378 VA: 0x83A4378
	|-List<Vector3>.AsReadOnly
	|
	|-RVA: 0x83A8F24 Offset: 0x83A8F24 VA: 0x83A8F24
	|-List<Vector4>.AsReadOnly
	|
	|-RVA: 0x83ADAD0 Offset: 0x83ADAD0 VA: 0x83ADAD0
	|-List<VertexAttributeDescriptor>.AsReadOnly
	|
	|-RVA: 0x83B2C54 Offset: 0x83B2C54 VA: 0x83B2C54
	|-List<__Il2CppFullySharedGenericType>.AsReadOnly
	|
	|-RVA: 0x83B9204 Offset: 0x83B9204 VA: 0x83B9204
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.AsReadOnly
	|
	|-RVA: 0x83BDC88 Offset: 0x83BDC88 VA: 0x83BDC88
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.AsReadOnly
	|
	|-RVA: 0x83C29A8 Offset: 0x83C29A8 VA: 0x83C29A8
	|-List<AdminAbuseChatHistoryFeed.StableKey>.AsReadOnly
	|
	|-RVA: 0x83C73BC Offset: 0x83C73BC VA: 0x83C73BC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AsReadOnly
	|
	|-RVA: 0x83CBF8C Offset: 0x83CBF8C VA: 0x83CBF8C
	|-List<BeforeRenderHelper.OrderBlock>.AsReadOnly
	|
	|-RVA: 0x83D0934 Offset: 0x83D0934 VA: 0x83D0934
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.AsReadOnly
	|
	|-RVA: 0x83D5274 Offset: 0x83D5274 VA: 0x83D5274
	|-List<GrassSystem.GrassBufferInfo>.AsReadOnly
	|
	|-RVA: 0x83D9B0C Offset: 0x83D9B0C VA: 0x83D9B0C
	|-List<LightmapStorage.RendererInfo>.AsReadOnly
	|
	|-RVA: 0x83DE708 Offset: 0x83DE708 VA: 0x83DE708
	|-List<ParticleSystem.Particle>.AsReadOnly
	|
	|-RVA: 0x83E38D8 Offset: 0x83E38D8 VA: 0x83E38D8
	|-List<Player.MHCOMBHKKMK>.AsReadOnly
	|
	|-RVA: 0x83E8458 Offset: 0x83E8458 VA: 0x83E8458
	|-List<PlayerAudioComponent.LACMABJNPLK>.AsReadOnly
	|
	|-RVA: 0x83ECC58 Offset: 0x83ECC58 VA: 0x83ECC58
	|-List<RegexCharClass.SingleRange>.AsReadOnly
	|
	|-RVA: 0x83F156C Offset: 0x83F156C VA: 0x83F156C
	|-List<TimeNotificationBehaviour.NotificationEntry>.AsReadOnly
	|
	|-RVA: 0x83F6204 Offset: 0x83F6204 VA: 0x83F6204
	|-List<UGCAssetProviderStore.IndexFileCandidate>.AsReadOnly
	|
	|-RVA: 0x83FADAC Offset: 0x83FADAC VA: 0x83FADAC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.AsReadOnly
	|
	|-RVA: 0x83FF7D8 Offset: 0x83FF7D8 VA: 0x83FF7D8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.AsReadOnly
	|
	|-RVA: 0x84041B0 Offset: 0x84041B0 VA: 0x84041B0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.AsReadOnly
	|
	|-RVA: 0x8408A48 Offset: 0x8408A48 VA: 0x8408A48
	|-List<UIPanel.NativeDrawCallRange>.AsReadOnly
	|
	|-RVA: 0x840D544 Offset: 0x840D544 VA: 0x840D544
	|-List<UnitySynchronizationContext.WorkRequest>.AsReadOnly
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82288C4 Offset: 0x82288C4 VA: 0x82288C4
	|-List<ArraySegment<byte>>.BinarySearch
	|
	|-RVA: 0x822D314 Offset: 0x822D314 VA: 0x822D314
	|-List<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x8231F24 Offset: 0x8231F24 VA: 0x8231F24
	|-List<KeyValuePair<Bounds, object>>.BinarySearch
	|
	|-RVA: 0x8236904 Offset: 0x8236904 VA: 0x8236904
	|-List<KeyValuePair<byte, uint>>.BinarySearch
	|
	|-RVA: 0x823B19C Offset: 0x823B19C VA: 0x823B19C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.BinarySearch
	|
	|-RVA: 0x823FB7C Offset: 0x823FB7C VA: 0x823FB7C
	|-List<KeyValuePair<int, bool>>.BinarySearch
	|
	|-RVA: 0x8244368 Offset: 0x8244368 VA: 0x8244368
	|-List<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x8248B54 Offset: 0x8248B54 VA: 0x8248B54
	|-List<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x824D3AC Offset: 0x824D3AC VA: 0x824D3AC
	|-List<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x8251CFC Offset: 0x8251CFC VA: 0x8251CFC
	|-List<KeyValuePair<int, uint>>.BinarySearch
	|
	|-RVA: 0x8256554 Offset: 0x8256554 VA: 0x8256554
	|-List<KeyValuePair<long, object>>.BinarySearch
	|
	|-RVA: 0x825AEFC Offset: 0x825AEFC VA: 0x825AEFC
	|-List<KeyValuePair<object, bool>>.BinarySearch
	|
	|-RVA: 0x825F894 Offset: 0x825F894 VA: 0x825F894
	|-List<KeyValuePair<object, int>>.BinarySearch
	|
	|-RVA: 0x826422C Offset: 0x826422C VA: 0x826422C
	|-List<KeyValuePair<object, long>>.BinarySearch
	|
	|-RVA: 0x8268BC4 Offset: 0x8268BC4 VA: 0x8268BC4
	|-List<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x826D570 Offset: 0x826D570 VA: 0x826D570
	|-List<KeyValuePair<ResourceID, object>>.BinarySearch
	|
	|-RVA: 0x8271F2C Offset: 0x8271F2C VA: 0x8271F2C
	|-List<KeyValuePair<float, object>>.BinarySearch
	|
	|-RVA: 0x827687C Offset: 0x827687C VA: 0x827687C
	|-List<KeyValuePair<uint, bool>>.BinarySearch
	|
	|-RVA: 0x827B068 Offset: 0x827B068 VA: 0x827B068
	|-List<KeyValuePair<uint, int>>.BinarySearch
	|
	|-RVA: 0x827F8C0 Offset: 0x827F8C0 VA: 0x827F8C0
	|-List<KeyValuePair<uint, object>>.BinarySearch
	|
	|-RVA: 0x8284210 Offset: 0x8284210 VA: 0x8284210
	|-List<KeyValuePair<uint, uint>>.BinarySearch
	|
	|-RVA: 0x8288A94 Offset: 0x8288A94 VA: 0x8288A94
	|-List<KeyValuePair<Vector3, float>>.BinarySearch
	|
	|-RVA: 0x828D71C Offset: 0x828D71C VA: 0x828D71C
	|-List<ValueTuple<object, object, float>>.BinarySearch
	|
	|-RVA: 0x8292288 Offset: 0x8292288 VA: 0x8292288
	|-List<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x8296AE4 Offset: 0x8296AE4 VA: 0x8296AE4
	|-List<AnimatorClipInfoEx>.BinarySearch
	|
	|-RVA: 0x829B4F8 Offset: 0x829B4F8 VA: 0x829B4F8
	|-List<BoneWeight>.BinarySearch
	|
	|-RVA: 0x829FE9C Offset: 0x829FE9C VA: 0x829FE9C
	|-List<bool>.BinarySearch
	|
	|-RVA: 0x82A4774 Offset: 0x82A4774 VA: 0x82A4774
	|-List<Bounds>.BinarySearch
	|
	|-RVA: 0x82A92A8 Offset: 0x82A92A8 VA: 0x82A92A8
	|-List<byte>.BinarySearch
	|
	|-RVA: 0x82ADA8C Offset: 0x82ADA8C VA: 0x82ADA8C
	|-List<char>.BinarySearch
	|
	|-RVA: 0x82B2308 Offset: 0x82B2308 VA: 0x82B2308
	|-List<Color>.BinarySearch
	|
	|-RVA: 0x82B6E70 Offset: 0x82B6E70 VA: 0x82B6E70
	|-List<Color32>.BinarySearch
	|
	|-RVA: 0x82BB824 Offset: 0x82BB824 VA: 0x82BB824
	|-List<CombineInstance>.BinarySearch
	|
	|-RVA: 0x82C0780 Offset: 0x82C0780 VA: 0x82C0780
	|-List<ConstraintSource>.BinarySearch
	|
	|-RVA: 0x82C50E0 Offset: 0x82C50E0 VA: 0x82C50E0
	|-List<double>.BinarySearch
	|
	|-RVA: 0x82C9A7C Offset: 0x82C9A7C VA: 0x82C9A7C
	|-List<EntityInfo>.BinarySearch
	|
	|-RVA: 0x82CE638 Offset: 0x82CE638 VA: 0x82CE638
	|-List<FCoroutine>.BinarySearch
	|
	|-RVA: 0x82D3024 Offset: 0x82D3024 VA: 0x82D3024
	|-List<Frame>.BinarySearch
	|
	|-RVA: 0x82D7AFC Offset: 0x82D7AFC VA: 0x82D7AFC
	|-List<HMGPJFPFGNN>.BinarySearch
	|
	|-RVA: 0x82DC630 Offset: 0x82DC630 VA: 0x82DC630
	|-List<short>.BinarySearch
	|
	|-RVA: 0x82E0E0C Offset: 0x82E0E0C VA: 0x82E0E0C
	|-List<int>.BinarySearch
	|
	|-RVA: 0x82E55F4 Offset: 0x82E55F4 VA: 0x82E55F4
	|-List<Int32Enum>.BinarySearch
	|
	|-RVA: 0x82E9DDC Offset: 0x82E9DDC VA: 0x82E9DDC
	|-List<long>.BinarySearch
	|
	|-RVA: 0x82EE5C0 Offset: 0x82EE5C0 VA: 0x82EE5C0
	|-List<IntPtr>.BinarySearch
	|
	|-RVA: 0x82F2DEC Offset: 0x82F2DEC VA: 0x82F2DEC
	|-List<IntervalNode>.BinarySearch
	|
	|-RVA: 0x82F7800 Offset: 0x82F7800 VA: 0x82F7800
	|-List<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x82FC428 Offset: 0x82FC428 VA: 0x82FC428
	|-List<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x8300F74 Offset: 0x8300F74 VA: 0x8300F74
	|-List<object>.BinarySearch
	|
	|-RVA: 0x8305844 Offset: 0x8305844 VA: 0x8305844
	|-List<Playable>.BinarySearch
	|
	|-RVA: 0x830A204 Offset: 0x830A204 VA: 0x830A204
	|-List<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x830ED00 Offset: 0x830ED00 VA: 0x830ED00
	|-List<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x8313990 Offset: 0x8313990 VA: 0x8313990
	|-List<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x8318594 Offset: 0x8318594 VA: 0x8318594
	|-List<Quaternion>.BinarySearch
	|
	|-RVA: 0x831D210 Offset: 0x831D210 VA: 0x831D210
	|-List<RaycastHit>.BinarySearch
	|
	|-RVA: 0x8321E74 Offset: 0x8321E74 VA: 0x8321E74
	|-List<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x8326A70 Offset: 0x8326A70 VA: 0x8326A70
	|-List<Rect>.BinarySearch
	|
	|-RVA: 0x832B5D8 Offset: 0x832B5D8 VA: 0x832B5D8
	|-List<ResourceID>.BinarySearch
	|
	|-RVA: 0x832FDD4 Offset: 0x832FDD4 VA: 0x832FDD4
	|-List<sbyte>.BinarySearch
	|
	|-RVA: 0x83345B4 Offset: 0x83345B4 VA: 0x83345B4
	|-List<Scene>.BinarySearch
	|
	|-RVA: 0x8338DD0 Offset: 0x8338DD0 VA: 0x8338DD0
	|-List<float>.BinarySearch
	|
	|-RVA: 0x833D820 Offset: 0x833D820 VA: 0x833D820
	|-List<SphericalHarmonicsL2>.BinarySearch
	|
	|-RVA: 0x8342828 Offset: 0x8342828 VA: 0x8342828
	|-List<SubMeshDescriptor>.BinarySearch
	|
	|-RVA: 0x837ACE4 Offset: 0x837ACE4 VA: 0x837ACE4
	|-List<UGCBytecodeInstruction>.BinarySearch
	|
	|-RVA: 0x837F9DC Offset: 0x837F9DC VA: 0x837F9DC
	|-List<UIVertex>.BinarySearch
	|
	|-RVA: 0x838492C Offset: 0x838492C VA: 0x838492C
	|-List<UInt128>.BinarySearch
	|
	|-RVA: 0x838923C Offset: 0x838923C VA: 0x838923C
	|-List<ushort>.BinarySearch
	|
	|-RVA: 0x838DA20 Offset: 0x838DA20 VA: 0x838DA20
	|-List<uint>.BinarySearch
	|
	|-RVA: 0x8392208 Offset: 0x8392208 VA: 0x8392208
	|-List<UInt32Enum>.BinarySearch
	|
	|-RVA: 0x83969F0 Offset: 0x83969F0 VA: 0x83969F0
	|-List<ulong>.BinarySearch
	|
	|-RVA: 0x839B210 Offset: 0x839B210 VA: 0x839B210
	|-List<Vector2>.BinarySearch
	|
	|-RVA: 0x839FB90 Offset: 0x839FB90 VA: 0x839FB90
	|-List<Vector2Int>.BinarySearch
	|
	|-RVA: 0x83A442C Offset: 0x83A442C VA: 0x83A442C
	|-List<Vector3>.BinarySearch
	|
	|-RVA: 0x83A8FD8 Offset: 0x83A8FD8 VA: 0x83A8FD8
	|-List<Vector4>.BinarySearch
	|
	|-RVA: 0x83ADB84 Offset: 0x83ADB84 VA: 0x83ADB84
	|-List<VertexAttributeDescriptor>.BinarySearch
	|
	|-RVA: 0x83B2D30 Offset: 0x83B2D30 VA: 0x83B2D30
	|-List<__Il2CppFullySharedGenericType>.BinarySearch
	|
	|-RVA: 0x83B92B8 Offset: 0x83B92B8 VA: 0x83B92B8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.BinarySearch
	|
	|-RVA: 0x83BDD3C Offset: 0x83BDD3C VA: 0x83BDD3C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.BinarySearch
	|
	|-RVA: 0x83C2A5C Offset: 0x83C2A5C VA: 0x83C2A5C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.BinarySearch
	|
	|-RVA: 0x83C7470 Offset: 0x83C7470 VA: 0x83C7470
	|-List<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x83CC040 Offset: 0x83CC040 VA: 0x83CC040
	|-List<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x83D09E8 Offset: 0x83D09E8 VA: 0x83D09E8
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.BinarySearch
	|
	|-RVA: 0x83D5328 Offset: 0x83D5328 VA: 0x83D5328
	|-List<GrassSystem.GrassBufferInfo>.BinarySearch
	|
	|-RVA: 0x83D9BC0 Offset: 0x83D9BC0 VA: 0x83D9BC0
	|-List<LightmapStorage.RendererInfo>.BinarySearch
	|
	|-RVA: 0x83DE7BC Offset: 0x83DE7BC VA: 0x83DE7BC
	|-List<ParticleSystem.Particle>.BinarySearch
	|
	|-RVA: 0x83E398C Offset: 0x83E398C VA: 0x83E398C
	|-List<Player.MHCOMBHKKMK>.BinarySearch
	|
	|-RVA: 0x83E850C Offset: 0x83E850C VA: 0x83E850C
	|-List<PlayerAudioComponent.LACMABJNPLK>.BinarySearch
	|
	|-RVA: 0x83ECD0C Offset: 0x83ECD0C VA: 0x83ECD0C
	|-List<RegexCharClass.SingleRange>.BinarySearch
	|
	|-RVA: 0x83F1620 Offset: 0x83F1620 VA: 0x83F1620
	|-List<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x83F62B8 Offset: 0x83F62B8 VA: 0x83F62B8
	|-List<UGCAssetProviderStore.IndexFileCandidate>.BinarySearch
	|
	|-RVA: 0x83FAE60 Offset: 0x83FAE60 VA: 0x83FAE60
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.BinarySearch
	|
	|-RVA: 0x83FF88C Offset: 0x83FF88C VA: 0x83FF88C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.BinarySearch
	|
	|-RVA: 0x8404264 Offset: 0x8404264 VA: 0x8404264
	|-List<UIModelAdminAbuse.PlayerStateBuff>.BinarySearch
	|
	|-RVA: 0x8408AFC Offset: 0x8408AFC VA: 0x8408AFC
	|-List<UIPanel.NativeDrawCallRange>.BinarySearch
	|
	|-RVA: 0x840D5F8 Offset: 0x840D5F8 VA: 0x840D5F8
	|-List<UnitySynchronizationContext.WorkRequest>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82289B0 Offset: 0x82289B0 VA: 0x82289B0
	|-List<ArraySegment<byte>>.BinarySearch
	|
	|-RVA: 0x822D408 Offset: 0x822D408 VA: 0x822D408
	|-List<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x8232008 Offset: 0x8232008 VA: 0x8232008
	|-List<KeyValuePair<Bounds, object>>.BinarySearch
	|
	|-RVA: 0x82369E0 Offset: 0x82369E0 VA: 0x82369E0
	|-List<KeyValuePair<byte, uint>>.BinarySearch
	|
	|-RVA: 0x823B280 Offset: 0x823B280 VA: 0x823B280
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.BinarySearch
	|
	|-RVA: 0x823FC58 Offset: 0x823FC58 VA: 0x823FC58
	|-List<KeyValuePair<int, bool>>.BinarySearch
	|
	|-RVA: 0x8244444 Offset: 0x8244444 VA: 0x8244444
	|-List<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x8248C30 Offset: 0x8248C30 VA: 0x8248C30
	|-List<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x824D498 Offset: 0x824D498 VA: 0x824D498
	|-List<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x8251DD8 Offset: 0x8251DD8 VA: 0x8251DD8
	|-List<KeyValuePair<int, uint>>.BinarySearch
	|
	|-RVA: 0x8256640 Offset: 0x8256640 VA: 0x8256640
	|-List<KeyValuePair<long, object>>.BinarySearch
	|
	|-RVA: 0x825AFE8 Offset: 0x825AFE8 VA: 0x825AFE8
	|-List<KeyValuePair<object, bool>>.BinarySearch
	|
	|-RVA: 0x825F980 Offset: 0x825F980 VA: 0x825F980
	|-List<KeyValuePair<object, int>>.BinarySearch
	|
	|-RVA: 0x8264318 Offset: 0x8264318 VA: 0x8264318
	|-List<KeyValuePair<object, long>>.BinarySearch
	|
	|-RVA: 0x8268CB0 Offset: 0x8268CB0 VA: 0x8268CB0
	|-List<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x826D65C Offset: 0x826D65C VA: 0x826D65C
	|-List<KeyValuePair<ResourceID, object>>.BinarySearch
	|
	|-RVA: 0x8272018 Offset: 0x8272018 VA: 0x8272018
	|-List<KeyValuePair<float, object>>.BinarySearch
	|
	|-RVA: 0x8276958 Offset: 0x8276958 VA: 0x8276958
	|-List<KeyValuePair<uint, bool>>.BinarySearch
	|
	|-RVA: 0x827B144 Offset: 0x827B144 VA: 0x827B144
	|-List<KeyValuePair<uint, int>>.BinarySearch
	|
	|-RVA: 0x827F9AC Offset: 0x827F9AC VA: 0x827F9AC
	|-List<KeyValuePair<uint, object>>.BinarySearch
	|
	|-RVA: 0x82842EC Offset: 0x82842EC VA: 0x82842EC
	|-List<KeyValuePair<uint, uint>>.BinarySearch
	|
	|-RVA: 0x8288B98 Offset: 0x8288B98 VA: 0x8288B98
	|-List<KeyValuePair<Vector3, float>>.BinarySearch
	|
	|-RVA: 0x828D810 Offset: 0x828D810 VA: 0x828D810
	|-List<ValueTuple<object, object, float>>.BinarySearch
	|
	|-RVA: 0x8292364 Offset: 0x8292364 VA: 0x8292364
	|-List<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x8296BD0 Offset: 0x8296BD0 VA: 0x8296BD0
	|-List<AnimatorClipInfoEx>.BinarySearch
	|
	|-RVA: 0x829B5DC Offset: 0x829B5DC VA: 0x829B5DC
	|-List<BoneWeight>.BinarySearch
	|
	|-RVA: 0x829FF78 Offset: 0x829FF78 VA: 0x829FF78
	|-List<bool>.BinarySearch
	|
	|-RVA: 0x82A4868 Offset: 0x82A4868 VA: 0x82A4868
	|-List<Bounds>.BinarySearch
	|
	|-RVA: 0x82A9384 Offset: 0x82A9384 VA: 0x82A9384
	|-List<byte>.BinarySearch
	|
	|-RVA: 0x82ADB68 Offset: 0x82ADB68 VA: 0x82ADB68
	|-List<char>.BinarySearch
	|
	|-RVA: 0x82B240C Offset: 0x82B240C VA: 0x82B240C
	|-List<Color>.BinarySearch
	|
	|-RVA: 0x82B6F4C Offset: 0x82B6F4C VA: 0x82B6F4C
	|-List<Color32>.BinarySearch
	|
	|-RVA: 0x82BB940 Offset: 0x82BB940 VA: 0x82BB940
	|-List<CombineInstance>.BinarySearch
	|
	|-RVA: 0x82C086C Offset: 0x82C086C VA: 0x82C086C
	|-List<ConstraintSource>.BinarySearch
	|
	|-RVA: 0x82C51C4 Offset: 0x82C51C4 VA: 0x82C51C4
	|-List<double>.BinarySearch
	|
	|-RVA: 0x82C9B70 Offset: 0x82C9B70 VA: 0x82C9B70
	|-List<EntityInfo>.BinarySearch
	|
	|-RVA: 0x82CE724 Offset: 0x82CE724 VA: 0x82CE724
	|-List<FCoroutine>.BinarySearch
	|
	|-RVA: 0x82D3108 Offset: 0x82D3108 VA: 0x82D3108
	|-List<Frame>.BinarySearch
	|
	|-RVA: 0x82D7BF0 Offset: 0x82D7BF0 VA: 0x82D7BF0
	|-List<HMGPJFPFGNN>.BinarySearch
	|
	|-RVA: 0x82DC70C Offset: 0x82DC70C VA: 0x82DC70C
	|-List<short>.BinarySearch
	|
	|-RVA: 0x82E0EE8 Offset: 0x82E0EE8 VA: 0x82E0EE8
	|-List<int>.BinarySearch
	|
	|-RVA: 0x82E56D0 Offset: 0x82E56D0 VA: 0x82E56D0
	|-List<Int32Enum>.BinarySearch
	|
	|-RVA: 0x82E9EB8 Offset: 0x82E9EB8 VA: 0x82E9EB8
	|-List<long>.BinarySearch
	|
	|-RVA: 0x82EE69C Offset: 0x82EE69C VA: 0x82EE69C
	|-List<IntPtr>.BinarySearch
	|
	|-RVA: 0x82F2ED8 Offset: 0x82F2ED8 VA: 0x82F2ED8
	|-List<IntervalNode>.BinarySearch
	|
	|-RVA: 0x82F78F4 Offset: 0x82F78F4 VA: 0x82F78F4
	|-List<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x82FC51C Offset: 0x82FC51C VA: 0x82FC51C
	|-List<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x8301050 Offset: 0x8301050 VA: 0x8301050
	|-List<object>.BinarySearch
	|
	|-RVA: 0x8305930 Offset: 0x8305930 VA: 0x8305930
	|-List<Playable>.BinarySearch
	|
	|-RVA: 0x830A2E8 Offset: 0x830A2E8 VA: 0x830A2E8
	|-List<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x830EDF4 Offset: 0x830EDF4 VA: 0x830EDF4
	|-List<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x8313A84 Offset: 0x8313A84 VA: 0x8313A84
	|-List<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x8318698 Offset: 0x8318698 VA: 0x8318698
	|-List<Quaternion>.BinarySearch
	|
	|-RVA: 0x831D304 Offset: 0x831D304 VA: 0x831D304
	|-List<RaycastHit>.BinarySearch
	|
	|-RVA: 0x8321F68 Offset: 0x8321F68 VA: 0x8321F68
	|-List<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x8326B74 Offset: 0x8326B74 VA: 0x8326B74
	|-List<Rect>.BinarySearch
	|
	|-RVA: 0x832B6B4 Offset: 0x832B6B4 VA: 0x832B6B4
	|-List<ResourceID>.BinarySearch
	|
	|-RVA: 0x832FEB0 Offset: 0x832FEB0 VA: 0x832FEB0
	|-List<sbyte>.BinarySearch
	|
	|-RVA: 0x8334690 Offset: 0x8334690 VA: 0x8334690
	|-List<Scene>.BinarySearch
	|
	|-RVA: 0x8338EB4 Offset: 0x8338EB4 VA: 0x8338EB4
	|-List<float>.BinarySearch
	|
	|-RVA: 0x833D93C Offset: 0x833D93C VA: 0x833D93C
	|-List<SphericalHarmonicsL2>.BinarySearch
	|
	|-RVA: 0x834291C Offset: 0x834291C VA: 0x834291C
	|-List<SubMeshDescriptor>.BinarySearch
	|
	|-RVA: 0x837ADD8 Offset: 0x837ADD8 VA: 0x837ADD8
	|-List<UGCBytecodeInstruction>.BinarySearch
	|
	|-RVA: 0x837FAF8 Offset: 0x837FAF8 VA: 0x837FAF8
	|-List<UIVertex>.BinarySearch
	|
	|-RVA: 0x8384A18 Offset: 0x8384A18 VA: 0x8384A18
	|-List<UInt128>.BinarySearch
	|
	|-RVA: 0x8389318 Offset: 0x8389318 VA: 0x8389318
	|-List<ushort>.BinarySearch
	|
	|-RVA: 0x838DAFC Offset: 0x838DAFC VA: 0x838DAFC
	|-List<uint>.BinarySearch
	|
	|-RVA: 0x83922E4 Offset: 0x83922E4 VA: 0x83922E4
	|-List<UInt32Enum>.BinarySearch
	|
	|-RVA: 0x8396ACC Offset: 0x8396ACC VA: 0x8396ACC
	|-List<ulong>.BinarySearch
	|
	|-RVA: 0x839B2FC Offset: 0x839B2FC VA: 0x839B2FC
	|-List<Vector2>.BinarySearch
	|
	|-RVA: 0x839FC6C Offset: 0x839FC6C VA: 0x839FC6C
	|-List<Vector2Int>.BinarySearch
	|
	|-RVA: 0x83A4528 Offset: 0x83A4528 VA: 0x83A4528
	|-List<Vector3>.BinarySearch
	|
	|-RVA: 0x83A90DC Offset: 0x83A90DC VA: 0x83A90DC
	|-List<Vector4>.BinarySearch
	|
	|-RVA: 0x83ADC70 Offset: 0x83ADC70 VA: 0x83ADC70
	|-List<VertexAttributeDescriptor>.BinarySearch
	|
	|-RVA: 0x83B2F54 Offset: 0x83B2F54 VA: 0x83B2F54
	|-List<__Il2CppFullySharedGenericType>.BinarySearch
	|
	|-RVA: 0x83B93A4 Offset: 0x83B93A4 VA: 0x83B93A4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.BinarySearch
	|
	|-RVA: 0x83BDE3C Offset: 0x83BDE3C VA: 0x83BDE3C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.BinarySearch
	|
	|-RVA: 0x83C2B48 Offset: 0x83C2B48 VA: 0x83C2B48
	|-List<AdminAbuseChatHistoryFeed.StableKey>.BinarySearch
	|
	|-RVA: 0x83C7564 Offset: 0x83C7564 VA: 0x83C7564
	|-List<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x83CC12C Offset: 0x83CC12C VA: 0x83CC12C
	|-List<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x83D0AD4 Offset: 0x83D0AD4 VA: 0x83D0AD4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.BinarySearch
	|
	|-RVA: 0x83D5404 Offset: 0x83D5404 VA: 0x83D5404
	|-List<GrassSystem.GrassBufferInfo>.BinarySearch
	|
	|-RVA: 0x83D9CA4 Offset: 0x83D9CA4 VA: 0x83D9CA4
	|-List<LightmapStorage.RendererInfo>.BinarySearch
	|
	|-RVA: 0x83DE8E8 Offset: 0x83DE8E8 VA: 0x83DE8E8
	|-List<ParticleSystem.Particle>.BinarySearch
	|
	|-RVA: 0x83E3A80 Offset: 0x83E3A80 VA: 0x83E3A80
	|-List<Player.MHCOMBHKKMK>.BinarySearch
	|
	|-RVA: 0x83E85E8 Offset: 0x83E85E8 VA: 0x83E85E8
	|-List<PlayerAudioComponent.LACMABJNPLK>.BinarySearch
	|
	|-RVA: 0x83ECDE8 Offset: 0x83ECDE8 VA: 0x83ECDE8
	|-List<RegexCharClass.SingleRange>.BinarySearch
	|
	|-RVA: 0x83F1714 Offset: 0x83F1714 VA: 0x83F1714
	|-List<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x83F63AC Offset: 0x83F63AC VA: 0x83F63AC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.BinarySearch
	|
	|-RVA: 0x83FAF4C Offset: 0x83FAF4C VA: 0x83FAF4C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.BinarySearch
	|
	|-RVA: 0x83FF970 Offset: 0x83FF970 VA: 0x83FF970
	|-List<UIInGameScene.ItemMarkOverlapEntry>.BinarySearch
	|
	|-RVA: 0x8404340 Offset: 0x8404340 VA: 0x8404340
	|-List<UIModelAdminAbuse.PlayerStateBuff>.BinarySearch
	|
	|-RVA: 0x8408BE0 Offset: 0x8408BE0 VA: 0x8408BE0
	|-List<UIPanel.NativeDrawCallRange>.BinarySearch
	|
	|-RVA: 0x840D6EC Offset: 0x840D6EC VA: 0x840D6EC
	|-List<UnitySynchronizationContext.WorkRequest>.BinarySearch
	*/

	// RVA: -1 Offset: -1 Slot: 22
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228AB8 Offset: 0x8228AB8 VA: 0x8228AB8
	|-List<ArraySegment<byte>>.Clear
	|
	|-RVA: 0x822D520 Offset: 0x822D520 VA: 0x822D520
	|-List<IntervalTree.Entry<object>>.Clear
	|
	|-RVA: 0x8232124 Offset: 0x8232124 VA: 0x8232124
	|-List<KeyValuePair<Bounds, object>>.Clear
	|
	|-RVA: 0x8236AD8 Offset: 0x8236AD8 VA: 0x8236AD8
	|-List<KeyValuePair<byte, uint>>.Clear
	|
	|-RVA: 0x823B39C Offset: 0x823B39C VA: 0x823B39C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Clear
	|
	|-RVA: 0x823FD50 Offset: 0x823FD50 VA: 0x823FD50
	|-List<KeyValuePair<int, bool>>.Clear
	|
	|-RVA: 0x824453C Offset: 0x824453C VA: 0x824453C
	|-List<KeyValuePair<int, short>>.Clear
	|
	|-RVA: 0x8248D28 Offset: 0x8248D28 VA: 0x8248D28
	|-List<KeyValuePair<int, int>>.Clear
	|
	|-RVA: 0x824D5A0 Offset: 0x824D5A0 VA: 0x824D5A0
	|-List<KeyValuePair<int, object>>.Clear
	|
	|-RVA: 0x8251ED0 Offset: 0x8251ED0 VA: 0x8251ED0
	|-List<KeyValuePair<int, uint>>.Clear
	|
	|-RVA: 0x8256748 Offset: 0x8256748 VA: 0x8256748
	|-List<KeyValuePair<long, object>>.Clear
	|
	|-RVA: 0x825B0F0 Offset: 0x825B0F0 VA: 0x825B0F0
	|-List<KeyValuePair<object, bool>>.Clear
	|
	|-RVA: 0x825FA88 Offset: 0x825FA88 VA: 0x825FA88
	|-List<KeyValuePair<object, int>>.Clear
	|
	|-RVA: 0x8264420 Offset: 0x8264420 VA: 0x8264420
	|-List<KeyValuePair<object, long>>.Clear
	|
	|-RVA: 0x8268DB8 Offset: 0x8268DB8 VA: 0x8268DB8
	|-List<KeyValuePair<object, object>>.Clear
	|
	|-RVA: 0x826D764 Offset: 0x826D764 VA: 0x826D764
	|-List<KeyValuePair<ResourceID, object>>.Clear
	|
	|-RVA: 0x8272120 Offset: 0x8272120 VA: 0x8272120
	|-List<KeyValuePair<float, object>>.Clear
	|
	|-RVA: 0x8276A50 Offset: 0x8276A50 VA: 0x8276A50
	|-List<KeyValuePair<uint, bool>>.Clear
	|
	|-RVA: 0x827B23C Offset: 0x827B23C VA: 0x827B23C
	|-List<KeyValuePair<uint, int>>.Clear
	|
	|-RVA: 0x827FAB4 Offset: 0x827FAB4 VA: 0x827FAB4
	|-List<KeyValuePair<uint, object>>.Clear
	|
	|-RVA: 0x82843E4 Offset: 0x82843E4 VA: 0x82843E4
	|-List<KeyValuePair<uint, uint>>.Clear
	|
	|-RVA: 0x8288CB8 Offset: 0x8288CB8 VA: 0x8288CB8
	|-List<KeyValuePair<Vector3, float>>.Clear
	|
	|-RVA: 0x828D928 Offset: 0x828D928 VA: 0x828D928
	|-List<ValueTuple<object, object, float>>.Clear
	|
	|-RVA: 0x829245C Offset: 0x829245C VA: 0x829245C
	|-List<AnimatorClipInfo>.Clear
	|
	|-RVA: 0x8296CD8 Offset: 0x8296CD8 VA: 0x8296CD8
	|-List<AnimatorClipInfoEx>.Clear
	|
	|-RVA: 0x829B6F8 Offset: 0x829B6F8 VA: 0x829B6F8
	|-List<BoneWeight>.Clear
	|
	|-RVA: 0x82A0070 Offset: 0x82A0070 VA: 0x82A0070
	|-List<bool>.Clear
	|
	|-RVA: 0x82A4980 Offset: 0x82A4980 VA: 0x82A4980
	|-List<Bounds>.Clear
	|
	|-RVA: 0x82A947C Offset: 0x82A947C VA: 0x82A947C
	|-List<byte>.Clear
	|
	|-RVA: 0x82ADC60 Offset: 0x82ADC60 VA: 0x82ADC60
	|-List<char>.Clear
	|
	|-RVA: 0x82B252C Offset: 0x82B252C VA: 0x82B252C
	|-List<Color>.Clear
	|
	|-RVA: 0x82B7044 Offset: 0x82B7044 VA: 0x82B7044
	|-List<Color32>.Clear
	|
	|-RVA: 0x82BBA78 Offset: 0x82BBA78 VA: 0x82BBA78
	|-List<CombineInstance>.Clear
	|
	|-RVA: 0x82C0974 Offset: 0x82C0974 VA: 0x82C0974
	|-List<ConstraintSource>.Clear
	|
	|-RVA: 0x82C52C4 Offset: 0x82C52C4 VA: 0x82C52C4
	|-List<double>.Clear
	|
	|-RVA: 0x82C9C88 Offset: 0x82C9C88 VA: 0x82C9C88
	|-List<EntityInfo>.Clear
	|
	|-RVA: 0x82CE82C Offset: 0x82CE82C VA: 0x82CE82C
	|-List<FCoroutine>.Clear
	|
	|-RVA: 0x82D3224 Offset: 0x82D3224 VA: 0x82D3224
	|-List<Frame>.Clear
	|
	|-RVA: 0x82D7D08 Offset: 0x82D7D08 VA: 0x82D7D08
	|-List<HMGPJFPFGNN>.Clear
	|
	|-RVA: 0x82DC804 Offset: 0x82DC804 VA: 0x82DC804
	|-List<short>.Clear
	|
	|-RVA: 0x82E0FE0 Offset: 0x82E0FE0 VA: 0x82E0FE0
	|-List<int>.Clear
	|
	|-RVA: 0x82E57C8 Offset: 0x82E57C8 VA: 0x82E57C8
	|-List<Int32Enum>.Clear
	|
	|-RVA: 0x82E9FB0 Offset: 0x82E9FB0 VA: 0x82E9FB0
	|-List<long>.Clear
	|
	|-RVA: 0x82EE794 Offset: 0x82EE794 VA: 0x82EE794
	|-List<IntPtr>.Clear
	|
	|-RVA: 0x82F2FE0 Offset: 0x82F2FE0 VA: 0x82F2FE0
	|-List<IntervalNode>.Clear
	|
	|-RVA: 0x82F7A0C Offset: 0x82F7A0C VA: 0x82F7A0C
	|-List<IntervalTreeNode>.Clear
	|
	|-RVA: 0x82FC634 Offset: 0x82FC634 VA: 0x82FC634
	|-List<Matrix4x4>.Clear
	|
	|-RVA: 0x8301148 Offset: 0x8301148 VA: 0x8301148
	|-List<object>.Clear
	|
	|-RVA: 0x8305A38 Offset: 0x8305A38 VA: 0x8305A38
	|-List<Playable>.Clear
	|
	|-RVA: 0x830A404 Offset: 0x830A404 VA: 0x830A404
	|-List<PlayableBinding>.Clear
	|
	|-RVA: 0x830EF0C Offset: 0x830EF0C VA: 0x830EF0C
	|-List<PropertyMetadata>.Clear
	|
	|-RVA: 0x8313B9C Offset: 0x8313B9C VA: 0x8313B9C
	|-List<PropertyMetadata>.Clear
	|
	|-RVA: 0x83187B8 Offset: 0x83187B8 VA: 0x83187B8
	|-List<Quaternion>.Clear
	|
	|-RVA: 0x831D41C Offset: 0x831D41C VA: 0x831D41C
	|-List<RaycastHit>.Clear
	|
	|-RVA: 0x8322080 Offset: 0x8322080 VA: 0x8322080
	|-List<RaycastHit2D>.Clear
	|
	|-RVA: 0x8326C94 Offset: 0x8326C94 VA: 0x8326C94
	|-List<Rect>.Clear
	|
	|-RVA: 0x832B7AC Offset: 0x832B7AC VA: 0x832B7AC
	|-List<ResourceID>.Clear
	|
	|-RVA: 0x832FFA8 Offset: 0x832FFA8 VA: 0x832FFA8
	|-List<sbyte>.Clear
	|
	|-RVA: 0x8334788 Offset: 0x8334788 VA: 0x8334788
	|-List<Scene>.Clear
	|
	|-RVA: 0x8338FB4 Offset: 0x8338FB4 VA: 0x8338FB4
	|-List<float>.Clear
	|
	|-RVA: 0x833DA74 Offset: 0x833DA74 VA: 0x833DA74
	|-List<SphericalHarmonicsL2>.Clear
	|
	|-RVA: 0x8342A34 Offset: 0x8342A34 VA: 0x8342A34
	|-List<SubMeshDescriptor>.Clear
	|
	|-RVA: 0x837AEF0 Offset: 0x837AEF0 VA: 0x837AEF0
	|-List<UGCBytecodeInstruction>.Clear
	|
	|-RVA: 0x837FC30 Offset: 0x837FC30 VA: 0x837FC30
	|-List<UIVertex>.Clear
	|
	|-RVA: 0x8384B20 Offset: 0x8384B20 VA: 0x8384B20
	|-List<UInt128>.Clear
	|
	|-RVA: 0x8389410 Offset: 0x8389410 VA: 0x8389410
	|-List<ushort>.Clear
	|
	|-RVA: 0x838DBF4 Offset: 0x838DBF4 VA: 0x838DBF4
	|-List<uint>.Clear
	|
	|-RVA: 0x83923DC Offset: 0x83923DC VA: 0x83923DC
	|-List<UInt32Enum>.Clear
	|
	|-RVA: 0x8396BC4 Offset: 0x8396BC4 VA: 0x8396BC4
	|-List<ulong>.Clear
	|
	|-RVA: 0x839B404 Offset: 0x839B404 VA: 0x839B404
	|-List<Vector2>.Clear
	|
	|-RVA: 0x839FD64 Offset: 0x839FD64 VA: 0x839FD64
	|-List<Vector2Int>.Clear
	|
	|-RVA: 0x83A4640 Offset: 0x83A4640 VA: 0x83A4640
	|-List<Vector3>.Clear
	|
	|-RVA: 0x83A91FC Offset: 0x83A91FC VA: 0x83A91FC
	|-List<Vector4>.Clear
	|
	|-RVA: 0x83ADD78 Offset: 0x83ADD78 VA: 0x83ADD78
	|-List<VertexAttributeDescriptor>.Clear
	|
	|-RVA: 0x83B3148 Offset: 0x83B3148 VA: 0x83B3148
	|-List<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x83B94AC Offset: 0x83B94AC VA: 0x83B94AC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Clear
	|
	|-RVA: 0x83BDF80 Offset: 0x83BDF80 VA: 0x83BDF80
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Clear
	|
	|-RVA: 0x83C2C50 Offset: 0x83C2C50 VA: 0x83C2C50
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Clear
	|
	|-RVA: 0x83C767C Offset: 0x83C767C VA: 0x83C767C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Clear
	|
	|-RVA: 0x83CC234 Offset: 0x83CC234 VA: 0x83CC234
	|-List<BeforeRenderHelper.OrderBlock>.Clear
	|
	|-RVA: 0x83D0BDC Offset: 0x83D0BDC VA: 0x83D0BDC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Clear
	|
	|-RVA: 0x83D54FC Offset: 0x83D54FC VA: 0x83D54FC
	|-List<GrassSystem.GrassBufferInfo>.Clear
	|
	|-RVA: 0x83D9DC0 Offset: 0x83D9DC0 VA: 0x83D9DC0
	|-List<LightmapStorage.RendererInfo>.Clear
	|
	|-RVA: 0x83DEA30 Offset: 0x83DEA30 VA: 0x83DEA30
	|-List<ParticleSystem.Particle>.Clear
	|
	|-RVA: 0x83E3B98 Offset: 0x83E3B98 VA: 0x83E3B98
	|-List<Player.MHCOMBHKKMK>.Clear
	|
	|-RVA: 0x83E86E0 Offset: 0x83E86E0 VA: 0x83E86E0
	|-List<PlayerAudioComponent.LACMABJNPLK>.Clear
	|
	|-RVA: 0x83ECEE0 Offset: 0x83ECEE0 VA: 0x83ECEE0
	|-List<RegexCharClass.SingleRange>.Clear
	|
	|-RVA: 0x83F182C Offset: 0x83F182C VA: 0x83F182C
	|-List<TimeNotificationBehaviour.NotificationEntry>.Clear
	|
	|-RVA: 0x83F64C4 Offset: 0x83F64C4 VA: 0x83F64C4
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Clear
	|
	|-RVA: 0x83FB054 Offset: 0x83FB054 VA: 0x83FB054
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Clear
	|
	|-RVA: 0x83FFA8C Offset: 0x83FFA8C VA: 0x83FFA8C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Clear
	|
	|-RVA: 0x8404438 Offset: 0x8404438 VA: 0x8404438
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Clear
	|
	|-RVA: 0x8408CFC Offset: 0x8408CFC VA: 0x8408CFC
	|-List<UIPanel.NativeDrawCallRange>.Clear
	|
	|-RVA: 0x840D804 Offset: 0x840D804 VA: 0x840D804
	|-List<UnitySynchronizationContext.WorkRequest>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228AE0 Offset: 0x8228AE0 VA: 0x8228AE0
	|-List<ArraySegment<byte>>.Contains
	|
	|-RVA: 0x822D548 Offset: 0x822D548 VA: 0x822D548
	|-List<IntervalTree.Entry<object>>.Contains
	|
	|-RVA: 0x823214C Offset: 0x823214C VA: 0x823214C
	|-List<KeyValuePair<Bounds, object>>.Contains
	|
	|-RVA: 0x8236AE8 Offset: 0x8236AE8 VA: 0x8236AE8
	|-List<KeyValuePair<byte, uint>>.Contains
	|
	|-RVA: 0x823B3C4 Offset: 0x823B3C4 VA: 0x823B3C4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Contains
	|
	|-RVA: 0x823FD60 Offset: 0x823FD60 VA: 0x823FD60
	|-List<KeyValuePair<int, bool>>.Contains
	|
	|-RVA: 0x824454C Offset: 0x824454C VA: 0x824454C
	|-List<KeyValuePair<int, short>>.Contains
	|
	|-RVA: 0x8248D38 Offset: 0x8248D38 VA: 0x8248D38
	|-List<KeyValuePair<int, int>>.Contains
	|
	|-RVA: 0x824D5C8 Offset: 0x824D5C8 VA: 0x824D5C8
	|-List<KeyValuePair<int, object>>.Contains
	|
	|-RVA: 0x8251EE0 Offset: 0x8251EE0 VA: 0x8251EE0
	|-List<KeyValuePair<int, uint>>.Contains
	|
	|-RVA: 0x8256770 Offset: 0x8256770 VA: 0x8256770
	|-List<KeyValuePair<long, object>>.Contains
	|
	|-RVA: 0x825B118 Offset: 0x825B118 VA: 0x825B118
	|-List<KeyValuePair<object, bool>>.Contains
	|
	|-RVA: 0x825FAB0 Offset: 0x825FAB0 VA: 0x825FAB0
	|-List<KeyValuePair<object, int>>.Contains
	|
	|-RVA: 0x8264448 Offset: 0x8264448 VA: 0x8264448
	|-List<KeyValuePair<object, long>>.Contains
	|
	|-RVA: 0x8268DE0 Offset: 0x8268DE0 VA: 0x8268DE0
	|-List<KeyValuePair<object, object>>.Contains
	|
	|-RVA: 0x826D78C Offset: 0x826D78C VA: 0x826D78C
	|-List<KeyValuePair<ResourceID, object>>.Contains
	|
	|-RVA: 0x8272148 Offset: 0x8272148 VA: 0x8272148
	|-List<KeyValuePair<float, object>>.Contains
	|
	|-RVA: 0x8276A60 Offset: 0x8276A60 VA: 0x8276A60
	|-List<KeyValuePair<uint, bool>>.Contains
	|
	|-RVA: 0x827B24C Offset: 0x827B24C VA: 0x827B24C
	|-List<KeyValuePair<uint, int>>.Contains
	|
	|-RVA: 0x827FADC Offset: 0x827FADC VA: 0x827FADC
	|-List<KeyValuePair<uint, object>>.Contains
	|
	|-RVA: 0x82843F4 Offset: 0x82843F4 VA: 0x82843F4
	|-List<KeyValuePair<uint, uint>>.Contains
	|
	|-RVA: 0x8288CC8 Offset: 0x8288CC8 VA: 0x8288CC8
	|-List<KeyValuePair<Vector3, float>>.Contains
	|
	|-RVA: 0x828D950 Offset: 0x828D950 VA: 0x828D950
	|-List<ValueTuple<object, object, float>>.Contains
	|
	|-RVA: 0x829246C Offset: 0x829246C VA: 0x829246C
	|-List<AnimatorClipInfo>.Contains
	|
	|-RVA: 0x8296CE8 Offset: 0x8296CE8 VA: 0x8296CE8
	|-List<AnimatorClipInfoEx>.Contains
	|
	|-RVA: 0x829B708 Offset: 0x829B708 VA: 0x829B708
	|-List<BoneWeight>.Contains
	|
	|-RVA: 0x82A0080 Offset: 0x82A0080 VA: 0x82A0080
	|-List<bool>.Contains
	|
	|-RVA: 0x82A4990 Offset: 0x82A4990 VA: 0x82A4990
	|-List<Bounds>.Contains
	|
	|-RVA: 0x82A948C Offset: 0x82A948C VA: 0x82A948C
	|-List<byte>.Contains
	|
	|-RVA: 0x82ADC70 Offset: 0x82ADC70 VA: 0x82ADC70
	|-List<char>.Contains
	|
	|-RVA: 0x82B253C Offset: 0x82B253C VA: 0x82B253C
	|-List<Color>.Contains
	|
	|-RVA: 0x82B7054 Offset: 0x82B7054 VA: 0x82B7054
	|-List<Color32>.Contains
	|
	|-RVA: 0x82BBA88 Offset: 0x82BBA88 VA: 0x82BBA88
	|-List<CombineInstance>.Contains
	|
	|-RVA: 0x82C099C Offset: 0x82C099C VA: 0x82C099C
	|-List<ConstraintSource>.Contains
	|
	|-RVA: 0x82C52D4 Offset: 0x82C52D4 VA: 0x82C52D4
	|-List<double>.Contains
	|
	|-RVA: 0x82C9CB0 Offset: 0x82C9CB0 VA: 0x82C9CB0
	|-List<EntityInfo>.Contains
	|
	|-RVA: 0x82CE854 Offset: 0x82CE854 VA: 0x82CE854
	|-List<FCoroutine>.Contains
	|
	|-RVA: 0x82D324C Offset: 0x82D324C VA: 0x82D324C
	|-List<Frame>.Contains
	|
	|-RVA: 0x82D7D18 Offset: 0x82D7D18 VA: 0x82D7D18
	|-List<HMGPJFPFGNN>.Contains
	|
	|-RVA: 0x82DC814 Offset: 0x82DC814 VA: 0x82DC814
	|-List<short>.Contains
	|
	|-RVA: 0x82E0FF0 Offset: 0x82E0FF0 VA: 0x82E0FF0
	|-List<int>.Contains
	|
	|-RVA: 0x82E57D8 Offset: 0x82E57D8 VA: 0x82E57D8
	|-List<Int32Enum>.Contains
	|
	|-RVA: 0x82E9FC0 Offset: 0x82E9FC0 VA: 0x82E9FC0
	|-List<long>.Contains
	|
	|-RVA: 0x82EE7A4 Offset: 0x82EE7A4 VA: 0x82EE7A4
	|-List<IntPtr>.Contains
	|
	|-RVA: 0x82F2FF0 Offset: 0x82F2FF0 VA: 0x82F2FF0
	|-List<IntervalNode>.Contains
	|
	|-RVA: 0x82F7A1C Offset: 0x82F7A1C VA: 0x82F7A1C
	|-List<IntervalTreeNode>.Contains
	|
	|-RVA: 0x82FC644 Offset: 0x82FC644 VA: 0x82FC644
	|-List<Matrix4x4>.Contains
	|
	|-RVA: 0x8301170 Offset: 0x8301170 VA: 0x8301170
	|-List<object>.Contains
	|
	|-RVA: 0x8305A48 Offset: 0x8305A48 VA: 0x8305A48
	|-List<Playable>.Contains
	|
	|-RVA: 0x830A42C Offset: 0x830A42C VA: 0x830A42C
	|-List<PlayableBinding>.Contains
	|
	|-RVA: 0x830EF34 Offset: 0x830EF34 VA: 0x830EF34
	|-List<PropertyMetadata>.Contains
	|
	|-RVA: 0x8313BC4 Offset: 0x8313BC4 VA: 0x8313BC4
	|-List<PropertyMetadata>.Contains
	|
	|-RVA: 0x83187C8 Offset: 0x83187C8 VA: 0x83187C8
	|-List<Quaternion>.Contains
	|
	|-RVA: 0x831D42C Offset: 0x831D42C VA: 0x831D42C
	|-List<RaycastHit>.Contains
	|
	|-RVA: 0x8322090 Offset: 0x8322090 VA: 0x8322090
	|-List<RaycastHit2D>.Contains
	|
	|-RVA: 0x8326CA4 Offset: 0x8326CA4 VA: 0x8326CA4
	|-List<Rect>.Contains
	|
	|-RVA: 0x832B7BC Offset: 0x832B7BC VA: 0x832B7BC
	|-List<ResourceID>.Contains
	|
	|-RVA: 0x832FFB8 Offset: 0x832FFB8 VA: 0x832FFB8
	|-List<sbyte>.Contains
	|
	|-RVA: 0x8334798 Offset: 0x8334798 VA: 0x8334798
	|-List<Scene>.Contains
	|
	|-RVA: 0x8338FC4 Offset: 0x8338FC4 VA: 0x8338FC4
	|-List<float>.Contains
	|
	|-RVA: 0x833DA84 Offset: 0x833DA84 VA: 0x833DA84
	|-List<SphericalHarmonicsL2>.Contains
	|
	|-RVA: 0x8342A44 Offset: 0x8342A44 VA: 0x8342A44
	|-List<SubMeshDescriptor>.Contains
	|
	|-RVA: 0x837AF00 Offset: 0x837AF00 VA: 0x837AF00
	|-List<UGCBytecodeInstruction>.Contains
	|
	|-RVA: 0x837FC40 Offset: 0x837FC40 VA: 0x837FC40
	|-List<UIVertex>.Contains
	|
	|-RVA: 0x8384B30 Offset: 0x8384B30 VA: 0x8384B30
	|-List<UInt128>.Contains
	|
	|-RVA: 0x8389420 Offset: 0x8389420 VA: 0x8389420
	|-List<ushort>.Contains
	|
	|-RVA: 0x838DC04 Offset: 0x838DC04 VA: 0x838DC04
	|-List<uint>.Contains
	|
	|-RVA: 0x83923EC Offset: 0x83923EC VA: 0x83923EC
	|-List<UInt32Enum>.Contains
	|
	|-RVA: 0x8396BD4 Offset: 0x8396BD4 VA: 0x8396BD4
	|-List<ulong>.Contains
	|
	|-RVA: 0x839B414 Offset: 0x839B414 VA: 0x839B414
	|-List<Vector2>.Contains
	|
	|-RVA: 0x839FD74 Offset: 0x839FD74 VA: 0x839FD74
	|-List<Vector2Int>.Contains
	|
	|-RVA: 0x83A4650 Offset: 0x83A4650 VA: 0x83A4650
	|-List<Vector3>.Contains
	|
	|-RVA: 0x83A920C Offset: 0x83A920C VA: 0x83A920C
	|-List<Vector4>.Contains
	|
	|-RVA: 0x83ADD88 Offset: 0x83ADD88 VA: 0x83ADD88
	|-List<VertexAttributeDescriptor>.Contains
	|
	|-RVA: 0x83B31C0 Offset: 0x83B31C0 VA: 0x83B31C0
	|-List<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x83B94D4 Offset: 0x83B94D4 VA: 0x83B94D4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Contains
	|
	|-RVA: 0x83BDFA8 Offset: 0x83BDFA8 VA: 0x83BDFA8
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Contains
	|
	|-RVA: 0x83C2C60 Offset: 0x83C2C60 VA: 0x83C2C60
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Contains
	|
	|-RVA: 0x83C768C Offset: 0x83C768C VA: 0x83C768C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Contains
	|
	|-RVA: 0x83CC25C Offset: 0x83CC25C VA: 0x83CC25C
	|-List<BeforeRenderHelper.OrderBlock>.Contains
	|
	|-RVA: 0x83D0C04 Offset: 0x83D0C04 VA: 0x83D0C04
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Contains
	|
	|-RVA: 0x83D550C Offset: 0x83D550C VA: 0x83D550C
	|-List<GrassSystem.GrassBufferInfo>.Contains
	|
	|-RVA: 0x83D9DE8 Offset: 0x83D9DE8 VA: 0x83D9DE8
	|-List<LightmapStorage.RendererInfo>.Contains
	|
	|-RVA: 0x83DEA40 Offset: 0x83DEA40 VA: 0x83DEA40
	|-List<ParticleSystem.Particle>.Contains
	|
	|-RVA: 0x83E3BC0 Offset: 0x83E3BC0 VA: 0x83E3BC0
	|-List<Player.MHCOMBHKKMK>.Contains
	|
	|-RVA: 0x83E86F0 Offset: 0x83E86F0 VA: 0x83E86F0
	|-List<PlayerAudioComponent.LACMABJNPLK>.Contains
	|
	|-RVA: 0x83ECEF0 Offset: 0x83ECEF0 VA: 0x83ECEF0
	|-List<RegexCharClass.SingleRange>.Contains
	|
	|-RVA: 0x83F1854 Offset: 0x83F1854 VA: 0x83F1854
	|-List<TimeNotificationBehaviour.NotificationEntry>.Contains
	|
	|-RVA: 0x83F64EC Offset: 0x83F64EC VA: 0x83F64EC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Contains
	|
	|-RVA: 0x83FB064 Offset: 0x83FB064 VA: 0x83FB064
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Contains
	|
	|-RVA: 0x83FFAB4 Offset: 0x83FFAB4 VA: 0x83FFAB4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Contains
	|
	|-RVA: 0x8404448 Offset: 0x8404448 VA: 0x8404448
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Contains
	|
	|-RVA: 0x8408D24 Offset: 0x8408D24 VA: 0x8408D24
	|-List<UIPanel.NativeDrawCallRange>.Contains
	|
	|-RVA: 0x840D82C Offset: 0x840D82C VA: 0x840D82C
	|-List<UnitySynchronizationContext.WorkRequest>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228B90 Offset: 0x8228B90 VA: 0x8228B90
	|-List<ArraySegment<byte>>.System.Collections.IList.Contains
	|
	|-RVA: 0x822D60C Offset: 0x822D60C VA: 0x822D60C
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8232200 Offset: 0x8232200 VA: 0x8232200
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8236B90 Offset: 0x8236B90 VA: 0x8236B90
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x823B478 Offset: 0x823B478 VA: 0x823B478
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x823FE08 Offset: 0x823FE08 VA: 0x823FE08
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x82445F4 Offset: 0x82445F4 VA: 0x82445F4
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8248DE0 Offset: 0x8248DE0 VA: 0x8248DE0
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x824D678 Offset: 0x824D678 VA: 0x824D678
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8251F88 Offset: 0x8251F88 VA: 0x8251F88
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8256820 Offset: 0x8256820 VA: 0x8256820
	|-List<KeyValuePair<long, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x825B1C8 Offset: 0x825B1C8 VA: 0x825B1C8
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x825FB60 Offset: 0x825FB60 VA: 0x825FB60
	|-List<KeyValuePair<object, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x82644F8 Offset: 0x82644F8 VA: 0x82644F8
	|-List<KeyValuePair<object, long>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8268E90 Offset: 0x8268E90 VA: 0x8268E90
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x826D83C Offset: 0x826D83C VA: 0x826D83C
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x82721F8 Offset: 0x82721F8 VA: 0x82721F8
	|-List<KeyValuePair<float, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8276B08 Offset: 0x8276B08 VA: 0x8276B08
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.Contains
	|
	|-RVA: 0x827B2F4 Offset: 0x827B2F4 VA: 0x827B2F4
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.Contains
	|
	|-RVA: 0x827FB8C Offset: 0x827FB8C VA: 0x827FB8C
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.Contains
	|
	|-RVA: 0x828449C Offset: 0x828449C VA: 0x828449C
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8288D94 Offset: 0x8288D94 VA: 0x8288D94
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x828DA14 Offset: 0x828DA14 VA: 0x828DA14
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.Contains
	|
	|-RVA: 0x8292514 Offset: 0x8292514 VA: 0x8292514
	|-List<AnimatorClipInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x8296DA0 Offset: 0x8296DA0 VA: 0x8296DA0
	|-List<AnimatorClipInfoEx>.System.Collections.IList.Contains
	|
	|-RVA: 0x829B7BC Offset: 0x829B7BC VA: 0x829B7BC
	|-List<BoneWeight>.System.Collections.IList.Contains
	|
	|-RVA: 0x82A0128 Offset: 0x82A0128 VA: 0x82A0128
	|-List<bool>.System.Collections.IList.Contains
	|
	|-RVA: 0x82A4A54 Offset: 0x82A4A54 VA: 0x82A4A54
	|-List<Bounds>.System.Collections.IList.Contains
	|
	|-RVA: 0x82A9534 Offset: 0x82A9534 VA: 0x82A9534
	|-List<byte>.System.Collections.IList.Contains
	|
	|-RVA: 0x82ADD18 Offset: 0x82ADD18 VA: 0x82ADD18
	|-List<char>.System.Collections.IList.Contains
	|
	|-RVA: 0x82B2608 Offset: 0x82B2608 VA: 0x82B2608
	|-List<Color>.System.Collections.IList.Contains
	|
	|-RVA: 0x82B7104 Offset: 0x82B7104 VA: 0x82B7104
	|-List<Color32>.System.Collections.IList.Contains
	|
	|-RVA: 0x82BBB78 Offset: 0x82BBB78 VA: 0x82BBB78
	|-List<CombineInstance>.System.Collections.IList.Contains
	|
	|-RVA: 0x82C0A4C Offset: 0x82C0A4C VA: 0x82C0A4C
	|-List<ConstraintSource>.System.Collections.IList.Contains
	|
	|-RVA: 0x82C537C Offset: 0x82C537C VA: 0x82C537C
	|-List<double>.System.Collections.IList.Contains
	|
	|-RVA: 0x82C9D74 Offset: 0x82C9D74 VA: 0x82C9D74
	|-List<EntityInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x82CE904 Offset: 0x82CE904 VA: 0x82CE904
	|-List<FCoroutine>.System.Collections.IList.Contains
	|
	|-RVA: 0x82D3300 Offset: 0x82D3300 VA: 0x82D3300
	|-List<Frame>.System.Collections.IList.Contains
	|
	|-RVA: 0x82D7DDC Offset: 0x82D7DDC VA: 0x82D7DDC
	|-List<HMGPJFPFGNN>.System.Collections.IList.Contains
	|
	|-RVA: 0x82DC8BC Offset: 0x82DC8BC VA: 0x82DC8BC
	|-List<short>.System.Collections.IList.Contains
	|
	|-RVA: 0x82E1098 Offset: 0x82E1098 VA: 0x82E1098
	|-List<int>.System.Collections.IList.Contains
	|
	|-RVA: 0x82E5880 Offset: 0x82E5880 VA: 0x82E5880
	|-List<Int32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x82EA068 Offset: 0x82EA068 VA: 0x82EA068
	|-List<long>.System.Collections.IList.Contains
	|
	|-RVA: 0x82EE84C Offset: 0x82EE84C VA: 0x82EE84C
	|-List<IntPtr>.System.Collections.IList.Contains
	|
	|-RVA: 0x82F30A0 Offset: 0x82F30A0 VA: 0x82F30A0
	|-List<IntervalNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x82F7AE0 Offset: 0x82F7AE0 VA: 0x82F7AE0
	|-List<IntervalTreeNode>.System.Collections.IList.Contains
	|
	|-RVA: 0x82FC708 Offset: 0x82FC708 VA: 0x82FC708
	|-List<Matrix4x4>.System.Collections.IList.Contains
	|
	|-RVA: 0x8301218 Offset: 0x8301218 VA: 0x8301218
	|-List<object>.System.Collections.IList.Contains
	|
	|-RVA: 0x8305AF8 Offset: 0x8305AF8 VA: 0x8305AF8
	|-List<Playable>.System.Collections.IList.Contains
	|
	|-RVA: 0x830A4E0 Offset: 0x830A4E0 VA: 0x830A4E0
	|-List<PlayableBinding>.System.Collections.IList.Contains
	|
	|-RVA: 0x830EFF8 Offset: 0x830EFF8 VA: 0x830EFF8
	|-List<PropertyMetadata>.System.Collections.IList.Contains
	|
	|-RVA: 0x8313C88 Offset: 0x8313C88 VA: 0x8313C88
	|-List<PropertyMetadata>.System.Collections.IList.Contains
	|
	|-RVA: 0x8318894 Offset: 0x8318894 VA: 0x8318894
	|-List<Quaternion>.System.Collections.IList.Contains
	|
	|-RVA: 0x831D4F0 Offset: 0x831D4F0 VA: 0x831D4F0
	|-List<RaycastHit>.System.Collections.IList.Contains
	|
	|-RVA: 0x8322154 Offset: 0x8322154 VA: 0x8322154
	|-List<RaycastHit2D>.System.Collections.IList.Contains
	|
	|-RVA: 0x8326D70 Offset: 0x8326D70 VA: 0x8326D70
	|-List<Rect>.System.Collections.IList.Contains
	|
	|-RVA: 0x832B86C Offset: 0x832B86C VA: 0x832B86C
	|-List<ResourceID>.System.Collections.IList.Contains
	|
	|-RVA: 0x8330060 Offset: 0x8330060 VA: 0x8330060
	|-List<sbyte>.System.Collections.IList.Contains
	|
	|-RVA: 0x8334848 Offset: 0x8334848 VA: 0x8334848
	|-List<Scene>.System.Collections.IList.Contains
	|
	|-RVA: 0x833906C Offset: 0x833906C VA: 0x833906C
	|-List<float>.System.Collections.IList.Contains
	|
	|-RVA: 0x833DB74 Offset: 0x833DB74 VA: 0x833DB74
	|-List<SphericalHarmonicsL2>.System.Collections.IList.Contains
	|
	|-RVA: 0x8342B08 Offset: 0x8342B08 VA: 0x8342B08
	|-List<SubMeshDescriptor>.System.Collections.IList.Contains
	|
	|-RVA: 0x837AFC4 Offset: 0x837AFC4 VA: 0x837AFC4
	|-List<UGCBytecodeInstruction>.System.Collections.IList.Contains
	|
	|-RVA: 0x837FD30 Offset: 0x837FD30 VA: 0x837FD30
	|-List<UIVertex>.System.Collections.IList.Contains
	|
	|-RVA: 0x8384BE0 Offset: 0x8384BE0 VA: 0x8384BE0
	|-List<UInt128>.System.Collections.IList.Contains
	|
	|-RVA: 0x83894C8 Offset: 0x83894C8 VA: 0x83894C8
	|-List<ushort>.System.Collections.IList.Contains
	|
	|-RVA: 0x838DCAC Offset: 0x838DCAC VA: 0x838DCAC
	|-List<uint>.System.Collections.IList.Contains
	|
	|-RVA: 0x8392494 Offset: 0x8392494 VA: 0x8392494
	|-List<UInt32Enum>.System.Collections.IList.Contains
	|
	|-RVA: 0x8396C7C Offset: 0x8396C7C VA: 0x8396C7C
	|-List<ulong>.System.Collections.IList.Contains
	|
	|-RVA: 0x839B4C4 Offset: 0x839B4C4 VA: 0x839B4C4
	|-List<Vector2>.System.Collections.IList.Contains
	|
	|-RVA: 0x839FE1C Offset: 0x839FE1C VA: 0x839FE1C
	|-List<Vector2Int>.System.Collections.IList.Contains
	|
	|-RVA: 0x83A4714 Offset: 0x83A4714 VA: 0x83A4714
	|-List<Vector3>.System.Collections.IList.Contains
	|
	|-RVA: 0x83A92D8 Offset: 0x83A92D8 VA: 0x83A92D8
	|-List<Vector4>.System.Collections.IList.Contains
	|
	|-RVA: 0x83ADE38 Offset: 0x83ADE38 VA: 0x83ADE38
	|-List<VertexAttributeDescriptor>.System.Collections.IList.Contains
	|
	|-RVA: 0x83B3360 Offset: 0x83B3360 VA: 0x83B3360
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.Contains
	|
	|-RVA: 0x83B9584 Offset: 0x83B9584 VA: 0x83B9584
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Contains
	|
	|-RVA: 0x83BE074 Offset: 0x83BE074 VA: 0x83BE074
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Contains
	|
	|-RVA: 0x83C2D10 Offset: 0x83C2D10 VA: 0x83C2D10
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Contains
	|
	|-RVA: 0x83C7750 Offset: 0x83C7750 VA: 0x83C7750
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x83CC30C Offset: 0x83CC30C VA: 0x83CC30C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Contains
	|
	|-RVA: 0x83D0CB4 Offset: 0x83D0CB4 VA: 0x83D0CB4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Contains
	|
	|-RVA: 0x83D55B4 Offset: 0x83D55B4 VA: 0x83D55B4
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x83D9E9C Offset: 0x83D9E9C VA: 0x83D9E9C
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.Contains
	|
	|-RVA: 0x83DEB40 Offset: 0x83DEB40 VA: 0x83DEB40
	|-List<ParticleSystem.Particle>.System.Collections.IList.Contains
	|
	|-RVA: 0x83E3C84 Offset: 0x83E3C84 VA: 0x83E3C84
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.Contains
	|
	|-RVA: 0x83E87A0 Offset: 0x83E87A0 VA: 0x83E87A0
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Contains
	|
	|-RVA: 0x83ECFA0 Offset: 0x83ECFA0 VA: 0x83ECFA0
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.Contains
	|
	|-RVA: 0x83F1918 Offset: 0x83F1918 VA: 0x83F1918
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x83F65B0 Offset: 0x83F65B0 VA: 0x83F65B0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Contains
	|
	|-RVA: 0x83FB114 Offset: 0x83FB114 VA: 0x83FB114
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Contains
	|
	|-RVA: 0x83FFB68 Offset: 0x83FFB68 VA: 0x83FFB68
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Contains
	|
	|-RVA: 0x84044F0 Offset: 0x84044F0 VA: 0x84044F0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Contains
	|
	|-RVA: 0x8408DD8 Offset: 0x8408DD8 VA: 0x8408DD8
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.Contains
	|
	|-RVA: 0x840D8F0 Offset: 0x840D8F0 VA: 0x840D8F0
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1
	public List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7849914 Offset: 0x7849914 VA: 0x7849914
	|-List<KeyValuePair<int, int>>.ConvertAll<object>
	|
	|-RVA: 0x7849AD0 Offset: 0x7849AD0 VA: 0x7849AD0
	|-List<KeyValuePair<object, bool>>.ConvertAll<object>
	|
	|-RVA: 0x7849CA8 Offset: 0x7849CA8 VA: 0x7849CA8
	|-List<KeyValuePair<uint, uint>>.ConvertAll<uint>
	|
	|-RVA: 0x7849E5C Offset: 0x7849E5C VA: 0x7849E5C
	|-List<byte>.ConvertAll<object>
	|
	|-RVA: 0x784A020 Offset: 0x784A020 VA: 0x784A020
	|-List<int>.ConvertAll<object>
	|
	|-RVA: 0x784A1E4 Offset: 0x784A1E4 VA: 0x784A1E4
	|-List<Int32Enum>.ConvertAll<uint>
	|
	|-RVA: 0x784A398 Offset: 0x784A398 VA: 0x784A398
	|-List<long>.ConvertAll<object>
	|
	|-RVA: 0x784A554 Offset: 0x784A554 VA: 0x784A554
	|-List<object>.ConvertAll<byte>
	|
	|-RVA: 0x784A708 Offset: 0x784A708 VA: 0x784A708
	|-List<object>.ConvertAll<int>
	|
	|-RVA: 0x784A8BC Offset: 0x784A8BC VA: 0x784A8BC
	|-List<object>.ConvertAll<long>
	|
	|-RVA: 0x784AA70 Offset: 0x784AA70 VA: 0x784AA70
	|-List<object>.ConvertAll<object>
	|
	|-RVA: 0x784AC2C Offset: 0x784AC2C VA: 0x784AC2C
	|-List<object>.ConvertAll<uint>
	|
	|-RVA: 0x784ADE0 Offset: 0x784ADE0 VA: 0x784ADE0
	|-List<object>.ConvertAll<ulong>
	|
	|-RVA: 0x784AF94 Offset: 0x784AF94 VA: 0x784AF94
	|-List<object>.ConvertAll<Vector2>
	|
	|-RVA: 0x784B148 Offset: 0x784B148 VA: 0x784B148
	|-List<object>.ConvertAll<Vector3>
	|
	|-RVA: 0x784B308 Offset: 0x784B308 VA: 0x784B308
	|-List<float>.ConvertAll<object>
	|
	|-RVA: 0x784B4D4 Offset: 0x784B4D4 VA: 0x784B4D4
	|-List<uint>.ConvertAll<Int32Enum>
	|
	|-RVA: 0x784B688 Offset: 0x784B688 VA: 0x784B688
	|-List<uint>.ConvertAll<object>
	|
	|-RVA: 0x784B84C Offset: 0x784B84C VA: 0x784B84C
	|-List<ulong>.ConvertAll<object>
	|
	|-RVA: 0x784BA08 Offset: 0x784BA08 VA: 0x784BA08
	|-List<Vector2>.ConvertAll<Vector3>
	|
	|-RVA: 0x784BBDC Offset: 0x784BBDC VA: 0x784BBDC
	|-List<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228DDC Offset: 0x8228DDC VA: 0x8228DDC
	|-List<ArraySegment<byte>>.CopyTo
	|
	|-RVA: 0x822D880 Offset: 0x822D880 VA: 0x822D880
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x8232464 Offset: 0x8232464 VA: 0x8232464
	|-List<KeyValuePair<Bounds, object>>.CopyTo
	|
	|-RVA: 0x8236DD8 Offset: 0x8236DD8 VA: 0x8236DD8
	|-List<KeyValuePair<byte, uint>>.CopyTo
	|
	|-RVA: 0x823B6DC Offset: 0x823B6DC VA: 0x823B6DC
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.CopyTo
	|
	|-RVA: 0x8240050 Offset: 0x8240050 VA: 0x8240050
	|-List<KeyValuePair<int, bool>>.CopyTo
	|
	|-RVA: 0x824483C Offset: 0x824483C VA: 0x824483C
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x8249028 Offset: 0x8249028 VA: 0x8249028
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x824D8C4 Offset: 0x824D8C4 VA: 0x824D8C4
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x82521D0 Offset: 0x82521D0 VA: 0x82521D0
	|-List<KeyValuePair<int, uint>>.CopyTo
	|
	|-RVA: 0x8256A6C Offset: 0x8256A6C VA: 0x8256A6C
	|-List<KeyValuePair<long, object>>.CopyTo
	|
	|-RVA: 0x825B414 Offset: 0x825B414 VA: 0x825B414
	|-List<KeyValuePair<object, bool>>.CopyTo
	|
	|-RVA: 0x825FDAC Offset: 0x825FDAC VA: 0x825FDAC
	|-List<KeyValuePair<object, int>>.CopyTo
	|
	|-RVA: 0x8264744 Offset: 0x8264744 VA: 0x8264744
	|-List<KeyValuePair<object, long>>.CopyTo
	|
	|-RVA: 0x82690DC Offset: 0x82690DC VA: 0x82690DC
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x826DA88 Offset: 0x826DA88 VA: 0x826DA88
	|-List<KeyValuePair<ResourceID, object>>.CopyTo
	|
	|-RVA: 0x8272444 Offset: 0x8272444 VA: 0x8272444
	|-List<KeyValuePair<float, object>>.CopyTo
	|
	|-RVA: 0x8276D50 Offset: 0x8276D50 VA: 0x8276D50
	|-List<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x827B53C Offset: 0x827B53C VA: 0x827B53C
	|-List<KeyValuePair<uint, int>>.CopyTo
	|
	|-RVA: 0x827FDD8 Offset: 0x827FDD8 VA: 0x827FDD8
	|-List<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x82846E4 Offset: 0x82846E4 VA: 0x82846E4
	|-List<KeyValuePair<uint, uint>>.CopyTo
	|
	|-RVA: 0x828900C Offset: 0x828900C VA: 0x828900C
	|-List<KeyValuePair<Vector3, float>>.CopyTo
	|
	|-RVA: 0x828DC88 Offset: 0x828DC88 VA: 0x828DC88
	|-List<ValueTuple<object, object, float>>.CopyTo
	|
	|-RVA: 0x829275C Offset: 0x829275C VA: 0x829275C
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x8296FF0 Offset: 0x8296FF0 VA: 0x8296FF0
	|-List<AnimatorClipInfoEx>.CopyTo
	|
	|-RVA: 0x829BA20 Offset: 0x829BA20 VA: 0x829BA20
	|-List<BoneWeight>.CopyTo
	|
	|-RVA: 0x82A0370 Offset: 0x82A0370 VA: 0x82A0370
	|-List<bool>.CopyTo
	|
	|-RVA: 0x82A4CC8 Offset: 0x82A4CC8 VA: 0x82A4CC8
	|-List<Bounds>.CopyTo
	|
	|-RVA: 0x82A977C Offset: 0x82A977C VA: 0x82A977C
	|-List<byte>.CopyTo
	|
	|-RVA: 0x82ADF60 Offset: 0x82ADF60 VA: 0x82ADF60
	|-List<char>.CopyTo
	|
	|-RVA: 0x82B2880 Offset: 0x82B2880 VA: 0x82B2880
	|-List<Color>.CopyTo
	|
	|-RVA: 0x82B734C Offset: 0x82B734C VA: 0x82B734C
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x82BBE1C Offset: 0x82BBE1C VA: 0x82BBE1C
	|-List<CombineInstance>.CopyTo
	|
	|-RVA: 0x82C0C98 Offset: 0x82C0C98 VA: 0x82C0C98
	|-List<ConstraintSource>.CopyTo
	|
	|-RVA: 0x82C55D4 Offset: 0x82C55D4 VA: 0x82C55D4
	|-List<double>.CopyTo
	|
	|-RVA: 0x82C9FE8 Offset: 0x82C9FE8 VA: 0x82C9FE8
	|-List<EntityInfo>.CopyTo
	|
	|-RVA: 0x82CEB50 Offset: 0x82CEB50 VA: 0x82CEB50
	|-List<FCoroutine>.CopyTo
	|
	|-RVA: 0x82D3564 Offset: 0x82D3564 VA: 0x82D3564
	|-List<Frame>.CopyTo
	|
	|-RVA: 0x82D8050 Offset: 0x82D8050 VA: 0x82D8050
	|-List<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x82DCB04 Offset: 0x82DCB04 VA: 0x82DCB04
	|-List<short>.CopyTo
	|
	|-RVA: 0x82E12E0 Offset: 0x82E12E0 VA: 0x82E12E0
	|-List<int>.CopyTo
	|
	|-RVA: 0x82E5AC8 Offset: 0x82E5AC8 VA: 0x82E5AC8
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x82EA2B0 Offset: 0x82EA2B0 VA: 0x82EA2B0
	|-List<long>.CopyTo
	|
	|-RVA: 0x82EEA94 Offset: 0x82EEA94 VA: 0x82EEA94
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x82F32EC Offset: 0x82F32EC VA: 0x82F32EC
	|-List<IntervalNode>.CopyTo
	|
	|-RVA: 0x82F7D54 Offset: 0x82F7D54 VA: 0x82F7D54
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x82FC97C Offset: 0x82FC97C VA: 0x82FC97C
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x8301488 Offset: 0x8301488 VA: 0x8301488
	|-List<object>.CopyTo
	|
	|-RVA: 0x8305D44 Offset: 0x8305D44 VA: 0x8305D44
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x830A744 Offset: 0x830A744 VA: 0x830A744
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x830F26C Offset: 0x830F26C VA: 0x830F26C
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8313EFC Offset: 0x8313EFC VA: 0x8313EFC
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8318B0C Offset: 0x8318B0C VA: 0x8318B0C
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x831D764 Offset: 0x831D764 VA: 0x831D764
	|-List<RaycastHit>.CopyTo
	|
	|-RVA: 0x83223C8 Offset: 0x83223C8 VA: 0x83223C8
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x8326FE8 Offset: 0x8326FE8 VA: 0x8326FE8
	|-List<Rect>.CopyTo
	|
	|-RVA: 0x832BAB4 Offset: 0x832BAB4 VA: 0x832BAB4
	|-List<ResourceID>.CopyTo
	|
	|-RVA: 0x83302A8 Offset: 0x83302A8 VA: 0x83302A8
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x8334A90 Offset: 0x8334A90 VA: 0x8334A90
	|-List<Scene>.CopyTo
	|
	|-RVA: 0x83392C4 Offset: 0x83392C4 VA: 0x83392C4
	|-List<float>.CopyTo
	|
	|-RVA: 0x833DE18 Offset: 0x833DE18 VA: 0x833DE18
	|-List<SphericalHarmonicsL2>.CopyTo
	|
	|-RVA: 0x8342D7C Offset: 0x8342D7C VA: 0x8342D7C
	|-List<SubMeshDescriptor>.CopyTo
	|
	|-RVA: 0x837B238 Offset: 0x837B238 VA: 0x837B238
	|-List<UGCBytecodeInstruction>.CopyTo
	|
	|-RVA: 0x837FFD4 Offset: 0x837FFD4 VA: 0x837FFD4
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x8384E2C Offset: 0x8384E2C VA: 0x8384E2C
	|-List<UInt128>.CopyTo
	|
	|-RVA: 0x8389710 Offset: 0x8389710 VA: 0x8389710
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x838DEF4 Offset: 0x838DEF4 VA: 0x838DEF4
	|-List<uint>.CopyTo
	|
	|-RVA: 0x83926DC Offset: 0x83926DC VA: 0x83926DC
	|-List<UInt32Enum>.CopyTo
	|
	|-RVA: 0x8396EC4 Offset: 0x8396EC4 VA: 0x8396EC4
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x839B720 Offset: 0x839B720 VA: 0x839B720
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x83A0064 Offset: 0x83A0064 VA: 0x83A0064
	|-List<Vector2Int>.CopyTo
	|
	|-RVA: 0x83A4988 Offset: 0x83A4988 VA: 0x83A4988
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x83A9550 Offset: 0x83A9550 VA: 0x83A9550
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x83AE084 Offset: 0x83AE084 VA: 0x83AE084
	|-List<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x83B35AC Offset: 0x83B35AC VA: 0x83B35AC
	|-List<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x83B97D0 Offset: 0x83B97D0 VA: 0x83B97D0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.CopyTo
	|
	|-RVA: 0x83BE2FC Offset: 0x83BE2FC VA: 0x83BE2FC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.CopyTo
	|
	|-RVA: 0x83C2F5C Offset: 0x83C2F5C VA: 0x83C2F5C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	|
	|-RVA: 0x83C79C4 Offset: 0x83C79C4 VA: 0x83C79C4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x83CC558 Offset: 0x83CC558 VA: 0x83CC558
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x83D0F00 Offset: 0x83D0F00 VA: 0x83D0F00
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.CopyTo
	|
	|-RVA: 0x83D57FC Offset: 0x83D57FC VA: 0x83D57FC
	|-List<GrassSystem.GrassBufferInfo>.CopyTo
	|
	|-RVA: 0x83DA100 Offset: 0x83DA100 VA: 0x83DA100
	|-List<LightmapStorage.RendererInfo>.CopyTo
	|
	|-RVA: 0x83DEDF4 Offset: 0x83DEDF4 VA: 0x83DEDF4
	|-List<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x83E3EF8 Offset: 0x83E3EF8 VA: 0x83E3EF8
	|-List<Player.MHCOMBHKKMK>.CopyTo
	|
	|-RVA: 0x83E89E8 Offset: 0x83E89E8 VA: 0x83E89E8
	|-List<PlayerAudioComponent.LACMABJNPLK>.CopyTo
	|
	|-RVA: 0x83ED1E8 Offset: 0x83ED1E8 VA: 0x83ED1E8
	|-List<RegexCharClass.SingleRange>.CopyTo
	|
	|-RVA: 0x83F1B8C Offset: 0x83F1B8C VA: 0x83F1B8C
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x83F6824 Offset: 0x83F6824 VA: 0x83F6824
	|-List<UGCAssetProviderStore.IndexFileCandidate>.CopyTo
	|
	|-RVA: 0x83FB370 Offset: 0x83FB370 VA: 0x83FB370
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CopyTo
	|
	|-RVA: 0x83FFDCC Offset: 0x83FFDCC VA: 0x83FFDCC
	|-List<UIInGameScene.ItemMarkOverlapEntry>.CopyTo
	|
	|-RVA: 0x8404738 Offset: 0x8404738 VA: 0x8404738
	|-List<UIModelAdminAbuse.PlayerStateBuff>.CopyTo
	|
	|-RVA: 0x840903C Offset: 0x840903C VA: 0x840903C
	|-List<UIPanel.NativeDrawCallRange>.CopyTo
	|
	|-RVA: 0x840DB64 Offset: 0x840DB64 VA: 0x840DB64
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228E2C Offset: 0x8228E2C VA: 0x8228E2C
	|-List<ArraySegment<byte>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x822D8D0 Offset: 0x822D8D0 VA: 0x822D8D0
	|-List<IntervalTree.Entry<object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82324B4 Offset: 0x82324B4 VA: 0x82324B4
	|-List<KeyValuePair<Bounds, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8236E28 Offset: 0x8236E28 VA: 0x8236E28
	|-List<KeyValuePair<byte, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x823B72C Offset: 0x823B72C VA: 0x823B72C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82400A0 Offset: 0x82400A0 VA: 0x82400A0
	|-List<KeyValuePair<int, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x824488C Offset: 0x824488C VA: 0x824488C
	|-List<KeyValuePair<int, short>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8249078 Offset: 0x8249078 VA: 0x8249078
	|-List<KeyValuePair<int, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x824D914 Offset: 0x824D914 VA: 0x824D914
	|-List<KeyValuePair<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8252220 Offset: 0x8252220 VA: 0x8252220
	|-List<KeyValuePair<int, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8256ABC Offset: 0x8256ABC VA: 0x8256ABC
	|-List<KeyValuePair<long, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x825B464 Offset: 0x825B464 VA: 0x825B464
	|-List<KeyValuePair<object, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x825FDFC Offset: 0x825FDFC VA: 0x825FDFC
	|-List<KeyValuePair<object, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8264794 Offset: 0x8264794 VA: 0x8264794
	|-List<KeyValuePair<object, long>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x826912C Offset: 0x826912C VA: 0x826912C
	|-List<KeyValuePair<object, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x826DAD8 Offset: 0x826DAD8 VA: 0x826DAD8
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8272494 Offset: 0x8272494 VA: 0x8272494
	|-List<KeyValuePair<float, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8276DA0 Offset: 0x8276DA0 VA: 0x8276DA0
	|-List<KeyValuePair<uint, bool>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x827B58C Offset: 0x827B58C VA: 0x827B58C
	|-List<KeyValuePair<uint, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x827FE28 Offset: 0x827FE28 VA: 0x827FE28
	|-List<KeyValuePair<uint, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8284734 Offset: 0x8284734 VA: 0x8284734
	|-List<KeyValuePair<uint, uint>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x828905C Offset: 0x828905C VA: 0x828905C
	|-List<KeyValuePair<Vector3, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x828DCD8 Offset: 0x828DCD8 VA: 0x828DCD8
	|-List<ValueTuple<object, object, float>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82927AC Offset: 0x82927AC VA: 0x82927AC
	|-List<AnimatorClipInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8297040 Offset: 0x8297040 VA: 0x8297040
	|-List<AnimatorClipInfoEx>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x829BA70 Offset: 0x829BA70 VA: 0x829BA70
	|-List<BoneWeight>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82A03C0 Offset: 0x82A03C0 VA: 0x82A03C0
	|-List<bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82A4D18 Offset: 0x82A4D18 VA: 0x82A4D18
	|-List<Bounds>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82A97CC Offset: 0x82A97CC VA: 0x82A97CC
	|-List<byte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82ADFB0 Offset: 0x82ADFB0 VA: 0x82ADFB0
	|-List<char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82B28D0 Offset: 0x82B28D0 VA: 0x82B28D0
	|-List<Color>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82B739C Offset: 0x82B739C VA: 0x82B739C
	|-List<Color32>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82BBE6C Offset: 0x82BBE6C VA: 0x82BBE6C
	|-List<CombineInstance>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82C0CE8 Offset: 0x82C0CE8 VA: 0x82C0CE8
	|-List<ConstraintSource>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82C5624 Offset: 0x82C5624 VA: 0x82C5624
	|-List<double>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82CA038 Offset: 0x82CA038 VA: 0x82CA038
	|-List<EntityInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82CEBA0 Offset: 0x82CEBA0 VA: 0x82CEBA0
	|-List<FCoroutine>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82D35B4 Offset: 0x82D35B4 VA: 0x82D35B4
	|-List<Frame>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82D80A0 Offset: 0x82D80A0 VA: 0x82D80A0
	|-List<HMGPJFPFGNN>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82DCB54 Offset: 0x82DCB54 VA: 0x82DCB54
	|-List<short>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82E1330 Offset: 0x82E1330 VA: 0x82E1330
	|-List<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82E5B18 Offset: 0x82E5B18 VA: 0x82E5B18
	|-List<Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82EA300 Offset: 0x82EA300 VA: 0x82EA300
	|-List<long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82EEAE4 Offset: 0x82EEAE4 VA: 0x82EEAE4
	|-List<IntPtr>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82F333C Offset: 0x82F333C VA: 0x82F333C
	|-List<IntervalNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82F7DA4 Offset: 0x82F7DA4 VA: 0x82F7DA4
	|-List<IntervalTreeNode>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x82FC9CC Offset: 0x82FC9CC VA: 0x82FC9CC
	|-List<Matrix4x4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83014D8 Offset: 0x83014D8 VA: 0x83014D8
	|-List<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8305D94 Offset: 0x8305D94 VA: 0x8305D94
	|-List<Playable>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x830A794 Offset: 0x830A794 VA: 0x830A794
	|-List<PlayableBinding>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x830F2BC Offset: 0x830F2BC VA: 0x830F2BC
	|-List<PropertyMetadata>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8313F4C Offset: 0x8313F4C VA: 0x8313F4C
	|-List<PropertyMetadata>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8318B5C Offset: 0x8318B5C VA: 0x8318B5C
	|-List<Quaternion>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x831D7B4 Offset: 0x831D7B4 VA: 0x831D7B4
	|-List<RaycastHit>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8322418 Offset: 0x8322418 VA: 0x8322418
	|-List<RaycastHit2D>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8327038 Offset: 0x8327038 VA: 0x8327038
	|-List<Rect>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x832BB04 Offset: 0x832BB04 VA: 0x832BB04
	|-List<ResourceID>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83302F8 Offset: 0x83302F8 VA: 0x83302F8
	|-List<sbyte>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8334AE0 Offset: 0x8334AE0 VA: 0x8334AE0
	|-List<Scene>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8339314 Offset: 0x8339314 VA: 0x8339314
	|-List<float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x833DE68 Offset: 0x833DE68 VA: 0x833DE68
	|-List<SphericalHarmonicsL2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8342DCC Offset: 0x8342DCC VA: 0x8342DCC
	|-List<SubMeshDescriptor>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x837B288 Offset: 0x837B288 VA: 0x837B288
	|-List<UGCBytecodeInstruction>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8380024 Offset: 0x8380024 VA: 0x8380024
	|-List<UIVertex>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8384E7C Offset: 0x8384E7C VA: 0x8384E7C
	|-List<UInt128>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8389760 Offset: 0x8389760 VA: 0x8389760
	|-List<ushort>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x838DF44 Offset: 0x838DF44 VA: 0x838DF44
	|-List<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x839272C Offset: 0x839272C VA: 0x839272C
	|-List<UInt32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8396F14 Offset: 0x8396F14 VA: 0x8396F14
	|-List<ulong>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x839B770 Offset: 0x839B770 VA: 0x839B770
	|-List<Vector2>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83A00B4 Offset: 0x83A00B4 VA: 0x83A00B4
	|-List<Vector2Int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83A49D8 Offset: 0x83A49D8 VA: 0x83A49D8
	|-List<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83A95A0 Offset: 0x83A95A0 VA: 0x83A95A0
	|-List<Vector4>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83AE0D4 Offset: 0x83AE0D4 VA: 0x83AE0D4
	|-List<VertexAttributeDescriptor>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83B363C Offset: 0x83B363C VA: 0x83B363C
	|-List<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83B9820 Offset: 0x83B9820 VA: 0x83B9820
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83BE34C Offset: 0x83BE34C VA: 0x83BE34C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83C2FAC Offset: 0x83C2FAC VA: 0x83C2FAC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83C7A14 Offset: 0x83C7A14 VA: 0x83C7A14
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83CC5A8 Offset: 0x83CC5A8 VA: 0x83CC5A8
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83D0F50 Offset: 0x83D0F50 VA: 0x83D0F50
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83D584C Offset: 0x83D584C VA: 0x83D584C
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83DA150 Offset: 0x83DA150 VA: 0x83DA150
	|-List<LightmapStorage.RendererInfo>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83DEE44 Offset: 0x83DEE44 VA: 0x83DEE44
	|-List<ParticleSystem.Particle>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83E3F48 Offset: 0x83E3F48 VA: 0x83E3F48
	|-List<Player.MHCOMBHKKMK>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83E8A38 Offset: 0x83E8A38 VA: 0x83E8A38
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83ED238 Offset: 0x83ED238 VA: 0x83ED238
	|-List<RegexCharClass.SingleRange>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83F1BDC Offset: 0x83F1BDC VA: 0x83F1BDC
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83F6874 Offset: 0x83F6874 VA: 0x83F6874
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83FB3C0 Offset: 0x83FB3C0 VA: 0x83FB3C0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x83FFE1C Offset: 0x83FFE1C VA: 0x83FFE1C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8404788 Offset: 0x8404788 VA: 0x8404788
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x840908C Offset: 0x840908C VA: 0x840908C
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x840DBB4 Offset: 0x840DBB4 VA: 0x840DBB4
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(int index, T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228F1C Offset: 0x8228F1C VA: 0x8228F1C
	|-List<ArraySegment<byte>>.CopyTo
	|
	|-RVA: 0x822D9C0 Offset: 0x822D9C0 VA: 0x822D9C0
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x82325A4 Offset: 0x82325A4 VA: 0x82325A4
	|-List<KeyValuePair<Bounds, object>>.CopyTo
	|
	|-RVA: 0x8236F18 Offset: 0x8236F18 VA: 0x8236F18
	|-List<KeyValuePair<byte, uint>>.CopyTo
	|
	|-RVA: 0x823B81C Offset: 0x823B81C VA: 0x823B81C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.CopyTo
	|
	|-RVA: 0x8240190 Offset: 0x8240190 VA: 0x8240190
	|-List<KeyValuePair<int, bool>>.CopyTo
	|
	|-RVA: 0x824497C Offset: 0x824497C VA: 0x824497C
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x8249168 Offset: 0x8249168 VA: 0x8249168
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x824DA04 Offset: 0x824DA04 VA: 0x824DA04
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x8252310 Offset: 0x8252310 VA: 0x8252310
	|-List<KeyValuePair<int, uint>>.CopyTo
	|
	|-RVA: 0x8256BAC Offset: 0x8256BAC VA: 0x8256BAC
	|-List<KeyValuePair<long, object>>.CopyTo
	|
	|-RVA: 0x825B554 Offset: 0x825B554 VA: 0x825B554
	|-List<KeyValuePair<object, bool>>.CopyTo
	|
	|-RVA: 0x825FEEC Offset: 0x825FEEC VA: 0x825FEEC
	|-List<KeyValuePair<object, int>>.CopyTo
	|
	|-RVA: 0x8264884 Offset: 0x8264884 VA: 0x8264884
	|-List<KeyValuePair<object, long>>.CopyTo
	|
	|-RVA: 0x826921C Offset: 0x826921C VA: 0x826921C
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x826DBC8 Offset: 0x826DBC8 VA: 0x826DBC8
	|-List<KeyValuePair<ResourceID, object>>.CopyTo
	|
	|-RVA: 0x8272584 Offset: 0x8272584 VA: 0x8272584
	|-List<KeyValuePair<float, object>>.CopyTo
	|
	|-RVA: 0x8276E90 Offset: 0x8276E90 VA: 0x8276E90
	|-List<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x827B67C Offset: 0x827B67C VA: 0x827B67C
	|-List<KeyValuePair<uint, int>>.CopyTo
	|
	|-RVA: 0x827FF18 Offset: 0x827FF18 VA: 0x827FF18
	|-List<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x8284824 Offset: 0x8284824 VA: 0x8284824
	|-List<KeyValuePair<uint, uint>>.CopyTo
	|
	|-RVA: 0x828914C Offset: 0x828914C VA: 0x828914C
	|-List<KeyValuePair<Vector3, float>>.CopyTo
	|
	|-RVA: 0x828DDC8 Offset: 0x828DDC8 VA: 0x828DDC8
	|-List<ValueTuple<object, object, float>>.CopyTo
	|
	|-RVA: 0x829289C Offset: 0x829289C VA: 0x829289C
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x8297130 Offset: 0x8297130 VA: 0x8297130
	|-List<AnimatorClipInfoEx>.CopyTo
	|
	|-RVA: 0x829BB60 Offset: 0x829BB60 VA: 0x829BB60
	|-List<BoneWeight>.CopyTo
	|
	|-RVA: 0x82A04B0 Offset: 0x82A04B0 VA: 0x82A04B0
	|-List<bool>.CopyTo
	|
	|-RVA: 0x82A4E08 Offset: 0x82A4E08 VA: 0x82A4E08
	|-List<Bounds>.CopyTo
	|
	|-RVA: 0x82A98BC Offset: 0x82A98BC VA: 0x82A98BC
	|-List<byte>.CopyTo
	|
	|-RVA: 0x82AE0A0 Offset: 0x82AE0A0 VA: 0x82AE0A0
	|-List<char>.CopyTo
	|
	|-RVA: 0x82B29C0 Offset: 0x82B29C0 VA: 0x82B29C0
	|-List<Color>.CopyTo
	|
	|-RVA: 0x82B748C Offset: 0x82B748C VA: 0x82B748C
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x82BBF5C Offset: 0x82BBF5C VA: 0x82BBF5C
	|-List<CombineInstance>.CopyTo
	|
	|-RVA: 0x82C0DD8 Offset: 0x82C0DD8 VA: 0x82C0DD8
	|-List<ConstraintSource>.CopyTo
	|
	|-RVA: 0x82C5714 Offset: 0x82C5714 VA: 0x82C5714
	|-List<double>.CopyTo
	|
	|-RVA: 0x82CA128 Offset: 0x82CA128 VA: 0x82CA128
	|-List<EntityInfo>.CopyTo
	|
	|-RVA: 0x82CEC90 Offset: 0x82CEC90 VA: 0x82CEC90
	|-List<FCoroutine>.CopyTo
	|
	|-RVA: 0x82D36A4 Offset: 0x82D36A4 VA: 0x82D36A4
	|-List<Frame>.CopyTo
	|
	|-RVA: 0x82D8190 Offset: 0x82D8190 VA: 0x82D8190
	|-List<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x82DCC44 Offset: 0x82DCC44 VA: 0x82DCC44
	|-List<short>.CopyTo
	|
	|-RVA: 0x82E1420 Offset: 0x82E1420 VA: 0x82E1420
	|-List<int>.CopyTo
	|
	|-RVA: 0x82E5C08 Offset: 0x82E5C08 VA: 0x82E5C08
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x82EA3F0 Offset: 0x82EA3F0 VA: 0x82EA3F0
	|-List<long>.CopyTo
	|
	|-RVA: 0x82EEBD4 Offset: 0x82EEBD4 VA: 0x82EEBD4
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x82F342C Offset: 0x82F342C VA: 0x82F342C
	|-List<IntervalNode>.CopyTo
	|
	|-RVA: 0x82F7E94 Offset: 0x82F7E94 VA: 0x82F7E94
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x82FCABC Offset: 0x82FCABC VA: 0x82FCABC
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x83015C8 Offset: 0x83015C8 VA: 0x83015C8
	|-List<object>.CopyTo
	|
	|-RVA: 0x8305E84 Offset: 0x8305E84 VA: 0x8305E84
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x830A884 Offset: 0x830A884 VA: 0x830A884
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x830F3AC Offset: 0x830F3AC VA: 0x830F3AC
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x831403C Offset: 0x831403C VA: 0x831403C
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8318C4C Offset: 0x8318C4C VA: 0x8318C4C
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x831D8A4 Offset: 0x831D8A4 VA: 0x831D8A4
	|-List<RaycastHit>.CopyTo
	|
	|-RVA: 0x8322508 Offset: 0x8322508 VA: 0x8322508
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x8327128 Offset: 0x8327128 VA: 0x8327128
	|-List<Rect>.CopyTo
	|
	|-RVA: 0x832BBF4 Offset: 0x832BBF4 VA: 0x832BBF4
	|-List<ResourceID>.CopyTo
	|
	|-RVA: 0x83303E8 Offset: 0x83303E8 VA: 0x83303E8
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x8334BD0 Offset: 0x8334BD0 VA: 0x8334BD0
	|-List<Scene>.CopyTo
	|
	|-RVA: 0x8339404 Offset: 0x8339404 VA: 0x8339404
	|-List<float>.CopyTo
	|
	|-RVA: 0x833DF58 Offset: 0x833DF58 VA: 0x833DF58
	|-List<SphericalHarmonicsL2>.CopyTo
	|
	|-RVA: 0x8342EBC Offset: 0x8342EBC VA: 0x8342EBC
	|-List<SubMeshDescriptor>.CopyTo
	|
	|-RVA: 0x837B378 Offset: 0x837B378 VA: 0x837B378
	|-List<UGCBytecodeInstruction>.CopyTo
	|
	|-RVA: 0x8380114 Offset: 0x8380114 VA: 0x8380114
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x8384F6C Offset: 0x8384F6C VA: 0x8384F6C
	|-List<UInt128>.CopyTo
	|
	|-RVA: 0x8389850 Offset: 0x8389850 VA: 0x8389850
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x838E034 Offset: 0x838E034 VA: 0x838E034
	|-List<uint>.CopyTo
	|
	|-RVA: 0x839281C Offset: 0x839281C VA: 0x839281C
	|-List<UInt32Enum>.CopyTo
	|
	|-RVA: 0x8397004 Offset: 0x8397004 VA: 0x8397004
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x839B860 Offset: 0x839B860 VA: 0x839B860
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x83A01A4 Offset: 0x83A01A4 VA: 0x83A01A4
	|-List<Vector2Int>.CopyTo
	|
	|-RVA: 0x83A4AC8 Offset: 0x83A4AC8 VA: 0x83A4AC8
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x83A9690 Offset: 0x83A9690 VA: 0x83A9690
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x83AE1C4 Offset: 0x83AE1C4 VA: 0x83AE1C4
	|-List<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x83B372C Offset: 0x83B372C VA: 0x83B372C
	|-List<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x83B9910 Offset: 0x83B9910 VA: 0x83B9910
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.CopyTo
	|
	|-RVA: 0x83BE43C Offset: 0x83BE43C VA: 0x83BE43C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.CopyTo
	|
	|-RVA: 0x83C309C Offset: 0x83C309C VA: 0x83C309C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	|
	|-RVA: 0x83C7B04 Offset: 0x83C7B04 VA: 0x83C7B04
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x83CC698 Offset: 0x83CC698 VA: 0x83CC698
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x83D1040 Offset: 0x83D1040 VA: 0x83D1040
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.CopyTo
	|
	|-RVA: 0x83D593C Offset: 0x83D593C VA: 0x83D593C
	|-List<GrassSystem.GrassBufferInfo>.CopyTo
	|
	|-RVA: 0x83DA240 Offset: 0x83DA240 VA: 0x83DA240
	|-List<LightmapStorage.RendererInfo>.CopyTo
	|
	|-RVA: 0x83DEF34 Offset: 0x83DEF34 VA: 0x83DEF34
	|-List<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x83E4038 Offset: 0x83E4038 VA: 0x83E4038
	|-List<Player.MHCOMBHKKMK>.CopyTo
	|
	|-RVA: 0x83E8B28 Offset: 0x83E8B28 VA: 0x83E8B28
	|-List<PlayerAudioComponent.LACMABJNPLK>.CopyTo
	|
	|-RVA: 0x83ED328 Offset: 0x83ED328 VA: 0x83ED328
	|-List<RegexCharClass.SingleRange>.CopyTo
	|
	|-RVA: 0x83F1CCC Offset: 0x83F1CCC VA: 0x83F1CCC
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x83F6964 Offset: 0x83F6964 VA: 0x83F6964
	|-List<UGCAssetProviderStore.IndexFileCandidate>.CopyTo
	|
	|-RVA: 0x83FB4B0 Offset: 0x83FB4B0 VA: 0x83FB4B0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CopyTo
	|
	|-RVA: 0x83FFF0C Offset: 0x83FFF0C VA: 0x83FFF0C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.CopyTo
	|
	|-RVA: 0x8404878 Offset: 0x8404878 VA: 0x8404878
	|-List<UIModelAdminAbuse.PlayerStateBuff>.CopyTo
	|
	|-RVA: 0x840917C Offset: 0x840917C VA: 0x840917C
	|-List<UIPanel.NativeDrawCallRange>.CopyTo
	|
	|-RVA: 0x840DCA4 Offset: 0x840DCA4 VA: 0x840DCA4
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228F8C Offset: 0x8228F8C VA: 0x8228F8C
	|-List<ArraySegment<byte>>.CopyTo
	|
	|-RVA: 0x822DA30 Offset: 0x822DA30 VA: 0x822DA30
	|-List<IntervalTree.Entry<object>>.CopyTo
	|
	|-RVA: 0x8232614 Offset: 0x8232614 VA: 0x8232614
	|-List<KeyValuePair<Bounds, object>>.CopyTo
	|
	|-RVA: 0x8236F88 Offset: 0x8236F88 VA: 0x8236F88
	|-List<KeyValuePair<byte, uint>>.CopyTo
	|
	|-RVA: 0x823B88C Offset: 0x823B88C VA: 0x823B88C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.CopyTo
	|
	|-RVA: 0x8240200 Offset: 0x8240200 VA: 0x8240200
	|-List<KeyValuePair<int, bool>>.CopyTo
	|
	|-RVA: 0x82449EC Offset: 0x82449EC VA: 0x82449EC
	|-List<KeyValuePair<int, short>>.CopyTo
	|
	|-RVA: 0x82491D8 Offset: 0x82491D8 VA: 0x82491D8
	|-List<KeyValuePair<int, int>>.CopyTo
	|
	|-RVA: 0x824DA74 Offset: 0x824DA74 VA: 0x824DA74
	|-List<KeyValuePair<int, object>>.CopyTo
	|
	|-RVA: 0x8252380 Offset: 0x8252380 VA: 0x8252380
	|-List<KeyValuePair<int, uint>>.CopyTo
	|
	|-RVA: 0x8256C1C Offset: 0x8256C1C VA: 0x8256C1C
	|-List<KeyValuePair<long, object>>.CopyTo
	|
	|-RVA: 0x825B5C4 Offset: 0x825B5C4 VA: 0x825B5C4
	|-List<KeyValuePair<object, bool>>.CopyTo
	|
	|-RVA: 0x825FF5C Offset: 0x825FF5C VA: 0x825FF5C
	|-List<KeyValuePair<object, int>>.CopyTo
	|
	|-RVA: 0x82648F4 Offset: 0x82648F4 VA: 0x82648F4
	|-List<KeyValuePair<object, long>>.CopyTo
	|
	|-RVA: 0x826928C Offset: 0x826928C VA: 0x826928C
	|-List<KeyValuePair<object, object>>.CopyTo
	|
	|-RVA: 0x826DC38 Offset: 0x826DC38 VA: 0x826DC38
	|-List<KeyValuePair<ResourceID, object>>.CopyTo
	|
	|-RVA: 0x82725F4 Offset: 0x82725F4 VA: 0x82725F4
	|-List<KeyValuePair<float, object>>.CopyTo
	|
	|-RVA: 0x8276F00 Offset: 0x8276F00 VA: 0x8276F00
	|-List<KeyValuePair<uint, bool>>.CopyTo
	|
	|-RVA: 0x827B6EC Offset: 0x827B6EC VA: 0x827B6EC
	|-List<KeyValuePair<uint, int>>.CopyTo
	|
	|-RVA: 0x827FF88 Offset: 0x827FF88 VA: 0x827FF88
	|-List<KeyValuePair<uint, object>>.CopyTo
	|
	|-RVA: 0x8284894 Offset: 0x8284894 VA: 0x8284894
	|-List<KeyValuePair<uint, uint>>.CopyTo
	|
	|-RVA: 0x82891BC Offset: 0x82891BC VA: 0x82891BC
	|-List<KeyValuePair<Vector3, float>>.CopyTo
	|
	|-RVA: 0x828DE38 Offset: 0x828DE38 VA: 0x828DE38
	|-List<ValueTuple<object, object, float>>.CopyTo
	|
	|-RVA: 0x829290C Offset: 0x829290C VA: 0x829290C
	|-List<AnimatorClipInfo>.CopyTo
	|
	|-RVA: 0x82971A0 Offset: 0x82971A0 VA: 0x82971A0
	|-List<AnimatorClipInfoEx>.CopyTo
	|
	|-RVA: 0x829BBD0 Offset: 0x829BBD0 VA: 0x829BBD0
	|-List<BoneWeight>.CopyTo
	|
	|-RVA: 0x82A0520 Offset: 0x82A0520 VA: 0x82A0520
	|-List<bool>.CopyTo
	|
	|-RVA: 0x82A4E78 Offset: 0x82A4E78 VA: 0x82A4E78
	|-List<Bounds>.CopyTo
	|
	|-RVA: 0x82A992C Offset: 0x82A992C VA: 0x82A992C
	|-List<byte>.CopyTo
	|
	|-RVA: 0x82AE110 Offset: 0x82AE110 VA: 0x82AE110
	|-List<char>.CopyTo
	|
	|-RVA: 0x82B2A30 Offset: 0x82B2A30 VA: 0x82B2A30
	|-List<Color>.CopyTo
	|
	|-RVA: 0x82B74FC Offset: 0x82B74FC VA: 0x82B74FC
	|-List<Color32>.CopyTo
	|
	|-RVA: 0x82BBFCC Offset: 0x82BBFCC VA: 0x82BBFCC
	|-List<CombineInstance>.CopyTo
	|
	|-RVA: 0x82C0E48 Offset: 0x82C0E48 VA: 0x82C0E48
	|-List<ConstraintSource>.CopyTo
	|
	|-RVA: 0x82C5784 Offset: 0x82C5784 VA: 0x82C5784
	|-List<double>.CopyTo
	|
	|-RVA: 0x82CA198 Offset: 0x82CA198 VA: 0x82CA198
	|-List<EntityInfo>.CopyTo
	|
	|-RVA: 0x82CED00 Offset: 0x82CED00 VA: 0x82CED00
	|-List<FCoroutine>.CopyTo
	|
	|-RVA: 0x82D3714 Offset: 0x82D3714 VA: 0x82D3714
	|-List<Frame>.CopyTo
	|
	|-RVA: 0x82D8200 Offset: 0x82D8200 VA: 0x82D8200
	|-List<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x82DCCB4 Offset: 0x82DCCB4 VA: 0x82DCCB4
	|-List<short>.CopyTo
	|
	|-RVA: 0x82E1490 Offset: 0x82E1490 VA: 0x82E1490
	|-List<int>.CopyTo
	|
	|-RVA: 0x82E5C78 Offset: 0x82E5C78 VA: 0x82E5C78
	|-List<Int32Enum>.CopyTo
	|
	|-RVA: 0x82EA460 Offset: 0x82EA460 VA: 0x82EA460
	|-List<long>.CopyTo
	|
	|-RVA: 0x82EEC44 Offset: 0x82EEC44 VA: 0x82EEC44
	|-List<IntPtr>.CopyTo
	|
	|-RVA: 0x82F349C Offset: 0x82F349C VA: 0x82F349C
	|-List<IntervalNode>.CopyTo
	|
	|-RVA: 0x82F7F04 Offset: 0x82F7F04 VA: 0x82F7F04
	|-List<IntervalTreeNode>.CopyTo
	|
	|-RVA: 0x82FCB2C Offset: 0x82FCB2C VA: 0x82FCB2C
	|-List<Matrix4x4>.CopyTo
	|
	|-RVA: 0x8301638 Offset: 0x8301638 VA: 0x8301638
	|-List<object>.CopyTo
	|
	|-RVA: 0x8305EF4 Offset: 0x8305EF4 VA: 0x8305EF4
	|-List<Playable>.CopyTo
	|
	|-RVA: 0x830A8F4 Offset: 0x830A8F4 VA: 0x830A8F4
	|-List<PlayableBinding>.CopyTo
	|
	|-RVA: 0x830F41C Offset: 0x830F41C VA: 0x830F41C
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x83140AC Offset: 0x83140AC VA: 0x83140AC
	|-List<PropertyMetadata>.CopyTo
	|
	|-RVA: 0x8318CBC Offset: 0x8318CBC VA: 0x8318CBC
	|-List<Quaternion>.CopyTo
	|
	|-RVA: 0x831D914 Offset: 0x831D914 VA: 0x831D914
	|-List<RaycastHit>.CopyTo
	|
	|-RVA: 0x8322578 Offset: 0x8322578 VA: 0x8322578
	|-List<RaycastHit2D>.CopyTo
	|
	|-RVA: 0x8327198 Offset: 0x8327198 VA: 0x8327198
	|-List<Rect>.CopyTo
	|
	|-RVA: 0x832BC64 Offset: 0x832BC64 VA: 0x832BC64
	|-List<ResourceID>.CopyTo
	|
	|-RVA: 0x8330458 Offset: 0x8330458 VA: 0x8330458
	|-List<sbyte>.CopyTo
	|
	|-RVA: 0x8334C40 Offset: 0x8334C40 VA: 0x8334C40
	|-List<Scene>.CopyTo
	|
	|-RVA: 0x8339474 Offset: 0x8339474 VA: 0x8339474
	|-List<float>.CopyTo
	|
	|-RVA: 0x833DFC8 Offset: 0x833DFC8 VA: 0x833DFC8
	|-List<SphericalHarmonicsL2>.CopyTo
	|
	|-RVA: 0x8342F2C Offset: 0x8342F2C VA: 0x8342F2C
	|-List<SubMeshDescriptor>.CopyTo
	|
	|-RVA: 0x837B3E8 Offset: 0x837B3E8 VA: 0x837B3E8
	|-List<UGCBytecodeInstruction>.CopyTo
	|
	|-RVA: 0x8380184 Offset: 0x8380184 VA: 0x8380184
	|-List<UIVertex>.CopyTo
	|
	|-RVA: 0x8384FDC Offset: 0x8384FDC VA: 0x8384FDC
	|-List<UInt128>.CopyTo
	|
	|-RVA: 0x83898C0 Offset: 0x83898C0 VA: 0x83898C0
	|-List<ushort>.CopyTo
	|
	|-RVA: 0x838E0A4 Offset: 0x838E0A4 VA: 0x838E0A4
	|-List<uint>.CopyTo
	|
	|-RVA: 0x839288C Offset: 0x839288C VA: 0x839288C
	|-List<UInt32Enum>.CopyTo
	|
	|-RVA: 0x8397074 Offset: 0x8397074 VA: 0x8397074
	|-List<ulong>.CopyTo
	|
	|-RVA: 0x839B8D0 Offset: 0x839B8D0 VA: 0x839B8D0
	|-List<Vector2>.CopyTo
	|
	|-RVA: 0x83A0214 Offset: 0x83A0214 VA: 0x83A0214
	|-List<Vector2Int>.CopyTo
	|
	|-RVA: 0x83A4B38 Offset: 0x83A4B38 VA: 0x83A4B38
	|-List<Vector3>.CopyTo
	|
	|-RVA: 0x83A9700 Offset: 0x83A9700 VA: 0x83A9700
	|-List<Vector4>.CopyTo
	|
	|-RVA: 0x83AE234 Offset: 0x83AE234 VA: 0x83AE234
	|-List<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x83B379C Offset: 0x83B379C VA: 0x83B379C
	|-List<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x83B9980 Offset: 0x83B9980 VA: 0x83B9980
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.CopyTo
	|
	|-RVA: 0x83BE4AC Offset: 0x83BE4AC VA: 0x83BE4AC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.CopyTo
	|
	|-RVA: 0x83C310C Offset: 0x83C310C VA: 0x83C310C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	|
	|-RVA: 0x83C7B74 Offset: 0x83C7B74 VA: 0x83C7B74
	|-List<AnimationOutputWeightProcessor.WeightInfo>.CopyTo
	|
	|-RVA: 0x83CC708 Offset: 0x83CC708 VA: 0x83CC708
	|-List<BeforeRenderHelper.OrderBlock>.CopyTo
	|
	|-RVA: 0x83D10B0 Offset: 0x83D10B0 VA: 0x83D10B0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.CopyTo
	|
	|-RVA: 0x83D59AC Offset: 0x83D59AC VA: 0x83D59AC
	|-List<GrassSystem.GrassBufferInfo>.CopyTo
	|
	|-RVA: 0x83DA2B0 Offset: 0x83DA2B0 VA: 0x83DA2B0
	|-List<LightmapStorage.RendererInfo>.CopyTo
	|
	|-RVA: 0x83DEFA4 Offset: 0x83DEFA4 VA: 0x83DEFA4
	|-List<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x83E40A8 Offset: 0x83E40A8 VA: 0x83E40A8
	|-List<Player.MHCOMBHKKMK>.CopyTo
	|
	|-RVA: 0x83E8B98 Offset: 0x83E8B98 VA: 0x83E8B98
	|-List<PlayerAudioComponent.LACMABJNPLK>.CopyTo
	|
	|-RVA: 0x83ED398 Offset: 0x83ED398 VA: 0x83ED398
	|-List<RegexCharClass.SingleRange>.CopyTo
	|
	|-RVA: 0x83F1D3C Offset: 0x83F1D3C VA: 0x83F1D3C
	|-List<TimeNotificationBehaviour.NotificationEntry>.CopyTo
	|
	|-RVA: 0x83F69D4 Offset: 0x83F69D4 VA: 0x83F69D4
	|-List<UGCAssetProviderStore.IndexFileCandidate>.CopyTo
	|
	|-RVA: 0x83FB520 Offset: 0x83FB520 VA: 0x83FB520
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.CopyTo
	|
	|-RVA: 0x83FFF7C Offset: 0x83FFF7C VA: 0x83FFF7C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.CopyTo
	|
	|-RVA: 0x84048E8 Offset: 0x84048E8 VA: 0x84048E8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.CopyTo
	|
	|-RVA: 0x84091EC Offset: 0x84091EC VA: 0x84091EC
	|-List<UIPanel.NativeDrawCallRange>.CopyTo
	|
	|-RVA: 0x840DD14 Offset: 0x840DD14 VA: 0x840DD14
	|-List<UnitySynchronizationContext.WorkRequest>.CopyTo
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8228FAC Offset: 0x8228FAC VA: 0x8228FAC
	|-List<ArraySegment<byte>>.EnsureCapacity
	|
	|-RVA: 0x822DA50 Offset: 0x822DA50 VA: 0x822DA50
	|-List<IntervalTree.Entry<object>>.EnsureCapacity
	|
	|-RVA: 0x8232634 Offset: 0x8232634 VA: 0x8232634
	|-List<KeyValuePair<Bounds, object>>.EnsureCapacity
	|
	|-RVA: 0x8236FA8 Offset: 0x8236FA8 VA: 0x8236FA8
	|-List<KeyValuePair<byte, uint>>.EnsureCapacity
	|
	|-RVA: 0x823B8AC Offset: 0x823B8AC VA: 0x823B8AC
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.EnsureCapacity
	|
	|-RVA: 0x8240220 Offset: 0x8240220 VA: 0x8240220
	|-List<KeyValuePair<int, bool>>.EnsureCapacity
	|
	|-RVA: 0x8244A0C Offset: 0x8244A0C VA: 0x8244A0C
	|-List<KeyValuePair<int, short>>.EnsureCapacity
	|
	|-RVA: 0x82491F8 Offset: 0x82491F8 VA: 0x82491F8
	|-List<KeyValuePair<int, int>>.EnsureCapacity
	|
	|-RVA: 0x824DA94 Offset: 0x824DA94 VA: 0x824DA94
	|-List<KeyValuePair<int, object>>.EnsureCapacity
	|
	|-RVA: 0x82523A0 Offset: 0x82523A0 VA: 0x82523A0
	|-List<KeyValuePair<int, uint>>.EnsureCapacity
	|
	|-RVA: 0x8256C3C Offset: 0x8256C3C VA: 0x8256C3C
	|-List<KeyValuePair<long, object>>.EnsureCapacity
	|
	|-RVA: 0x825B5E4 Offset: 0x825B5E4 VA: 0x825B5E4
	|-List<KeyValuePair<object, bool>>.EnsureCapacity
	|
	|-RVA: 0x825FF7C Offset: 0x825FF7C VA: 0x825FF7C
	|-List<KeyValuePair<object, int>>.EnsureCapacity
	|
	|-RVA: 0x8264914 Offset: 0x8264914 VA: 0x8264914
	|-List<KeyValuePair<object, long>>.EnsureCapacity
	|
	|-RVA: 0x82692AC Offset: 0x82692AC VA: 0x82692AC
	|-List<KeyValuePair<object, object>>.EnsureCapacity
	|
	|-RVA: 0x826DC58 Offset: 0x826DC58 VA: 0x826DC58
	|-List<KeyValuePair<ResourceID, object>>.EnsureCapacity
	|
	|-RVA: 0x8272614 Offset: 0x8272614 VA: 0x8272614
	|-List<KeyValuePair<float, object>>.EnsureCapacity
	|
	|-RVA: 0x8276F20 Offset: 0x8276F20 VA: 0x8276F20
	|-List<KeyValuePair<uint, bool>>.EnsureCapacity
	|
	|-RVA: 0x827B70C Offset: 0x827B70C VA: 0x827B70C
	|-List<KeyValuePair<uint, int>>.EnsureCapacity
	|
	|-RVA: 0x827FFA8 Offset: 0x827FFA8 VA: 0x827FFA8
	|-List<KeyValuePair<uint, object>>.EnsureCapacity
	|
	|-RVA: 0x82848B4 Offset: 0x82848B4 VA: 0x82848B4
	|-List<KeyValuePair<uint, uint>>.EnsureCapacity
	|
	|-RVA: 0x82891DC Offset: 0x82891DC VA: 0x82891DC
	|-List<KeyValuePair<Vector3, float>>.EnsureCapacity
	|
	|-RVA: 0x828DE58 Offset: 0x828DE58 VA: 0x828DE58
	|-List<ValueTuple<object, object, float>>.EnsureCapacity
	|
	|-RVA: 0x829292C Offset: 0x829292C VA: 0x829292C
	|-List<AnimatorClipInfo>.EnsureCapacity
	|
	|-RVA: 0x82971C0 Offset: 0x82971C0 VA: 0x82971C0
	|-List<AnimatorClipInfoEx>.EnsureCapacity
	|
	|-RVA: 0x829BBF0 Offset: 0x829BBF0 VA: 0x829BBF0
	|-List<BoneWeight>.EnsureCapacity
	|
	|-RVA: 0x82A0540 Offset: 0x82A0540 VA: 0x82A0540
	|-List<bool>.EnsureCapacity
	|
	|-RVA: 0x82A4E98 Offset: 0x82A4E98 VA: 0x82A4E98
	|-List<Bounds>.EnsureCapacity
	|
	|-RVA: 0x82A994C Offset: 0x82A994C VA: 0x82A994C
	|-List<byte>.EnsureCapacity
	|
	|-RVA: 0x82AE130 Offset: 0x82AE130 VA: 0x82AE130
	|-List<char>.EnsureCapacity
	|
	|-RVA: 0x82B2A50 Offset: 0x82B2A50 VA: 0x82B2A50
	|-List<Color>.EnsureCapacity
	|
	|-RVA: 0x82B751C Offset: 0x82B751C VA: 0x82B751C
	|-List<Color32>.EnsureCapacity
	|
	|-RVA: 0x82BBFEC Offset: 0x82BBFEC VA: 0x82BBFEC
	|-List<CombineInstance>.EnsureCapacity
	|
	|-RVA: 0x82C0E68 Offset: 0x82C0E68 VA: 0x82C0E68
	|-List<ConstraintSource>.EnsureCapacity
	|
	|-RVA: 0x82C57A4 Offset: 0x82C57A4 VA: 0x82C57A4
	|-List<double>.EnsureCapacity
	|
	|-RVA: 0x82CA1B8 Offset: 0x82CA1B8 VA: 0x82CA1B8
	|-List<EntityInfo>.EnsureCapacity
	|
	|-RVA: 0x82CED20 Offset: 0x82CED20 VA: 0x82CED20
	|-List<FCoroutine>.EnsureCapacity
	|
	|-RVA: 0x82D3734 Offset: 0x82D3734 VA: 0x82D3734
	|-List<Frame>.EnsureCapacity
	|
	|-RVA: 0x82D8220 Offset: 0x82D8220 VA: 0x82D8220
	|-List<HMGPJFPFGNN>.EnsureCapacity
	|
	|-RVA: 0x82DCCD4 Offset: 0x82DCCD4 VA: 0x82DCCD4
	|-List<short>.EnsureCapacity
	|
	|-RVA: 0x82E14B0 Offset: 0x82E14B0 VA: 0x82E14B0
	|-List<int>.EnsureCapacity
	|
	|-RVA: 0x82E5C98 Offset: 0x82E5C98 VA: 0x82E5C98
	|-List<Int32Enum>.EnsureCapacity
	|
	|-RVA: 0x82EA480 Offset: 0x82EA480 VA: 0x82EA480
	|-List<long>.EnsureCapacity
	|
	|-RVA: 0x82EEC64 Offset: 0x82EEC64 VA: 0x82EEC64
	|-List<IntPtr>.EnsureCapacity
	|
	|-RVA: 0x82F34BC Offset: 0x82F34BC VA: 0x82F34BC
	|-List<IntervalNode>.EnsureCapacity
	|
	|-RVA: 0x82F7F24 Offset: 0x82F7F24 VA: 0x82F7F24
	|-List<IntervalTreeNode>.EnsureCapacity
	|
	|-RVA: 0x82FCB4C Offset: 0x82FCB4C VA: 0x82FCB4C
	|-List<Matrix4x4>.EnsureCapacity
	|
	|-RVA: 0x8301658 Offset: 0x8301658 VA: 0x8301658
	|-List<object>.EnsureCapacity
	|
	|-RVA: 0x8305F14 Offset: 0x8305F14 VA: 0x8305F14
	|-List<Playable>.EnsureCapacity
	|
	|-RVA: 0x830A914 Offset: 0x830A914 VA: 0x830A914
	|-List<PlayableBinding>.EnsureCapacity
	|
	|-RVA: 0x830F43C Offset: 0x830F43C VA: 0x830F43C
	|-List<PropertyMetadata>.EnsureCapacity
	|
	|-RVA: 0x83140CC Offset: 0x83140CC VA: 0x83140CC
	|-List<PropertyMetadata>.EnsureCapacity
	|
	|-RVA: 0x8318CDC Offset: 0x8318CDC VA: 0x8318CDC
	|-List<Quaternion>.EnsureCapacity
	|
	|-RVA: 0x831D934 Offset: 0x831D934 VA: 0x831D934
	|-List<RaycastHit>.EnsureCapacity
	|
	|-RVA: 0x8322598 Offset: 0x8322598 VA: 0x8322598
	|-List<RaycastHit2D>.EnsureCapacity
	|
	|-RVA: 0x83271B8 Offset: 0x83271B8 VA: 0x83271B8
	|-List<Rect>.EnsureCapacity
	|
	|-RVA: 0x832BC84 Offset: 0x832BC84 VA: 0x832BC84
	|-List<ResourceID>.EnsureCapacity
	|
	|-RVA: 0x8330478 Offset: 0x8330478 VA: 0x8330478
	|-List<sbyte>.EnsureCapacity
	|
	|-RVA: 0x8334C60 Offset: 0x8334C60 VA: 0x8334C60
	|-List<Scene>.EnsureCapacity
	|
	|-RVA: 0x8339494 Offset: 0x8339494 VA: 0x8339494
	|-List<float>.EnsureCapacity
	|
	|-RVA: 0x833DFE8 Offset: 0x833DFE8 VA: 0x833DFE8
	|-List<SphericalHarmonicsL2>.EnsureCapacity
	|
	|-RVA: 0x8342F4C Offset: 0x8342F4C VA: 0x8342F4C
	|-List<SubMeshDescriptor>.EnsureCapacity
	|
	|-RVA: 0x837B408 Offset: 0x837B408 VA: 0x837B408
	|-List<UGCBytecodeInstruction>.EnsureCapacity
	|
	|-RVA: 0x83801A4 Offset: 0x83801A4 VA: 0x83801A4
	|-List<UIVertex>.EnsureCapacity
	|
	|-RVA: 0x8384FFC Offset: 0x8384FFC VA: 0x8384FFC
	|-List<UInt128>.EnsureCapacity
	|
	|-RVA: 0x83898E0 Offset: 0x83898E0 VA: 0x83898E0
	|-List<ushort>.EnsureCapacity
	|
	|-RVA: 0x838E0C4 Offset: 0x838E0C4 VA: 0x838E0C4
	|-List<uint>.EnsureCapacity
	|
	|-RVA: 0x83928AC Offset: 0x83928AC VA: 0x83928AC
	|-List<UInt32Enum>.EnsureCapacity
	|
	|-RVA: 0x8397094 Offset: 0x8397094 VA: 0x8397094
	|-List<ulong>.EnsureCapacity
	|
	|-RVA: 0x839B8F0 Offset: 0x839B8F0 VA: 0x839B8F0
	|-List<Vector2>.EnsureCapacity
	|
	|-RVA: 0x83A0234 Offset: 0x83A0234 VA: 0x83A0234
	|-List<Vector2Int>.EnsureCapacity
	|
	|-RVA: 0x83A4B58 Offset: 0x83A4B58 VA: 0x83A4B58
	|-List<Vector3>.EnsureCapacity
	|
	|-RVA: 0x83A9720 Offset: 0x83A9720 VA: 0x83A9720
	|-List<Vector4>.EnsureCapacity
	|
	|-RVA: 0x83AE254 Offset: 0x83AE254 VA: 0x83AE254
	|-List<VertexAttributeDescriptor>.EnsureCapacity
	|
	|-RVA: 0x83B37BC Offset: 0x83B37BC VA: 0x83B37BC
	|-List<__Il2CppFullySharedGenericType>.EnsureCapacity
	|
	|-RVA: 0x83B99A0 Offset: 0x83B99A0 VA: 0x83B99A0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.EnsureCapacity
	|
	|-RVA: 0x83BE4CC Offset: 0x83BE4CC VA: 0x83BE4CC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.EnsureCapacity
	|
	|-RVA: 0x83C312C Offset: 0x83C312C VA: 0x83C312C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.EnsureCapacity
	|
	|-RVA: 0x83C7B94 Offset: 0x83C7B94 VA: 0x83C7B94
	|-List<AnimationOutputWeightProcessor.WeightInfo>.EnsureCapacity
	|
	|-RVA: 0x83CC728 Offset: 0x83CC728 VA: 0x83CC728
	|-List<BeforeRenderHelper.OrderBlock>.EnsureCapacity
	|
	|-RVA: 0x83D10D0 Offset: 0x83D10D0 VA: 0x83D10D0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.EnsureCapacity
	|
	|-RVA: 0x83D59CC Offset: 0x83D59CC VA: 0x83D59CC
	|-List<GrassSystem.GrassBufferInfo>.EnsureCapacity
	|
	|-RVA: 0x83DA2D0 Offset: 0x83DA2D0 VA: 0x83DA2D0
	|-List<LightmapStorage.RendererInfo>.EnsureCapacity
	|
	|-RVA: 0x83DEFC4 Offset: 0x83DEFC4 VA: 0x83DEFC4
	|-List<ParticleSystem.Particle>.EnsureCapacity
	|
	|-RVA: 0x83E40C8 Offset: 0x83E40C8 VA: 0x83E40C8
	|-List<Player.MHCOMBHKKMK>.EnsureCapacity
	|
	|-RVA: 0x83E8BB8 Offset: 0x83E8BB8 VA: 0x83E8BB8
	|-List<PlayerAudioComponent.LACMABJNPLK>.EnsureCapacity
	|
	|-RVA: 0x83ED3B8 Offset: 0x83ED3B8 VA: 0x83ED3B8
	|-List<RegexCharClass.SingleRange>.EnsureCapacity
	|
	|-RVA: 0x83F1D5C Offset: 0x83F1D5C VA: 0x83F1D5C
	|-List<TimeNotificationBehaviour.NotificationEntry>.EnsureCapacity
	|
	|-RVA: 0x83F69F4 Offset: 0x83F69F4 VA: 0x83F69F4
	|-List<UGCAssetProviderStore.IndexFileCandidate>.EnsureCapacity
	|
	|-RVA: 0x83FB540 Offset: 0x83FB540 VA: 0x83FB540
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.EnsureCapacity
	|
	|-RVA: 0x83FFF9C Offset: 0x83FFF9C VA: 0x83FFF9C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.EnsureCapacity
	|
	|-RVA: 0x8404908 Offset: 0x8404908 VA: 0x8404908
	|-List<UIModelAdminAbuse.PlayerStateBuff>.EnsureCapacity
	|
	|-RVA: 0x840920C Offset: 0x840920C VA: 0x840920C
	|-List<UIPanel.NativeDrawCallRange>.EnsureCapacity
	|
	|-RVA: 0x840DD34 Offset: 0x840DD34 VA: 0x840DD34
	|-List<UnitySynchronizationContext.WorkRequest>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	public bool Exists(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229038 Offset: 0x8229038 VA: 0x8229038
	|-List<ArraySegment<byte>>.Exists
	|
	|-RVA: 0x822DADC Offset: 0x822DADC VA: 0x822DADC
	|-List<IntervalTree.Entry<object>>.Exists
	|
	|-RVA: 0x82326C0 Offset: 0x82326C0 VA: 0x82326C0
	|-List<KeyValuePair<Bounds, object>>.Exists
	|
	|-RVA: 0x8237034 Offset: 0x8237034 VA: 0x8237034
	|-List<KeyValuePair<byte, uint>>.Exists
	|
	|-RVA: 0x823B938 Offset: 0x823B938 VA: 0x823B938
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Exists
	|
	|-RVA: 0x82402AC Offset: 0x82402AC VA: 0x82402AC
	|-List<KeyValuePair<int, bool>>.Exists
	|
	|-RVA: 0x8244A98 Offset: 0x8244A98 VA: 0x8244A98
	|-List<KeyValuePair<int, short>>.Exists
	|
	|-RVA: 0x8249284 Offset: 0x8249284 VA: 0x8249284
	|-List<KeyValuePair<int, int>>.Exists
	|
	|-RVA: 0x824DB20 Offset: 0x824DB20 VA: 0x824DB20
	|-List<KeyValuePair<int, object>>.Exists
	|
	|-RVA: 0x825242C Offset: 0x825242C VA: 0x825242C
	|-List<KeyValuePair<int, uint>>.Exists
	|
	|-RVA: 0x8256CC8 Offset: 0x8256CC8 VA: 0x8256CC8
	|-List<KeyValuePair<long, object>>.Exists
	|
	|-RVA: 0x825B670 Offset: 0x825B670 VA: 0x825B670
	|-List<KeyValuePair<object, bool>>.Exists
	|
	|-RVA: 0x8260008 Offset: 0x8260008 VA: 0x8260008
	|-List<KeyValuePair<object, int>>.Exists
	|
	|-RVA: 0x82649A0 Offset: 0x82649A0 VA: 0x82649A0
	|-List<KeyValuePair<object, long>>.Exists
	|
	|-RVA: 0x8269338 Offset: 0x8269338 VA: 0x8269338
	|-List<KeyValuePair<object, object>>.Exists
	|
	|-RVA: 0x826DCE4 Offset: 0x826DCE4 VA: 0x826DCE4
	|-List<KeyValuePair<ResourceID, object>>.Exists
	|
	|-RVA: 0x82726A0 Offset: 0x82726A0 VA: 0x82726A0
	|-List<KeyValuePair<float, object>>.Exists
	|
	|-RVA: 0x8276FAC Offset: 0x8276FAC VA: 0x8276FAC
	|-List<KeyValuePair<uint, bool>>.Exists
	|
	|-RVA: 0x827B798 Offset: 0x827B798 VA: 0x827B798
	|-List<KeyValuePair<uint, int>>.Exists
	|
	|-RVA: 0x8280034 Offset: 0x8280034 VA: 0x8280034
	|-List<KeyValuePair<uint, object>>.Exists
	|
	|-RVA: 0x8284940 Offset: 0x8284940 VA: 0x8284940
	|-List<KeyValuePair<uint, uint>>.Exists
	|
	|-RVA: 0x8289268 Offset: 0x8289268 VA: 0x8289268
	|-List<KeyValuePair<Vector3, float>>.Exists
	|
	|-RVA: 0x828DEE4 Offset: 0x828DEE4 VA: 0x828DEE4
	|-List<ValueTuple<object, object, float>>.Exists
	|
	|-RVA: 0x82929B8 Offset: 0x82929B8 VA: 0x82929B8
	|-List<AnimatorClipInfo>.Exists
	|
	|-RVA: 0x829724C Offset: 0x829724C VA: 0x829724C
	|-List<AnimatorClipInfoEx>.Exists
	|
	|-RVA: 0x829BC7C Offset: 0x829BC7C VA: 0x829BC7C
	|-List<BoneWeight>.Exists
	|
	|-RVA: 0x82A05CC Offset: 0x82A05CC VA: 0x82A05CC
	|-List<bool>.Exists
	|
	|-RVA: 0x82A4F24 Offset: 0x82A4F24 VA: 0x82A4F24
	|-List<Bounds>.Exists
	|
	|-RVA: 0x82A99D8 Offset: 0x82A99D8 VA: 0x82A99D8
	|-List<byte>.Exists
	|
	|-RVA: 0x82AE1BC Offset: 0x82AE1BC VA: 0x82AE1BC
	|-List<char>.Exists
	|
	|-RVA: 0x82B2ADC Offset: 0x82B2ADC VA: 0x82B2ADC
	|-List<Color>.Exists
	|
	|-RVA: 0x82B75A8 Offset: 0x82B75A8 VA: 0x82B75A8
	|-List<Color32>.Exists
	|
	|-RVA: 0x82BC078 Offset: 0x82BC078 VA: 0x82BC078
	|-List<CombineInstance>.Exists
	|
	|-RVA: 0x82C0EF4 Offset: 0x82C0EF4 VA: 0x82C0EF4
	|-List<ConstraintSource>.Exists
	|
	|-RVA: 0x82C5830 Offset: 0x82C5830 VA: 0x82C5830
	|-List<double>.Exists
	|
	|-RVA: 0x82CA244 Offset: 0x82CA244 VA: 0x82CA244
	|-List<EntityInfo>.Exists
	|
	|-RVA: 0x82CEDAC Offset: 0x82CEDAC VA: 0x82CEDAC
	|-List<FCoroutine>.Exists
	|
	|-RVA: 0x82D37C0 Offset: 0x82D37C0 VA: 0x82D37C0
	|-List<Frame>.Exists
	|
	|-RVA: 0x82D82AC Offset: 0x82D82AC VA: 0x82D82AC
	|-List<HMGPJFPFGNN>.Exists
	|
	|-RVA: 0x82DCD60 Offset: 0x82DCD60 VA: 0x82DCD60
	|-List<short>.Exists
	|
	|-RVA: 0x82E153C Offset: 0x82E153C VA: 0x82E153C
	|-List<int>.Exists
	|
	|-RVA: 0x82E5D24 Offset: 0x82E5D24 VA: 0x82E5D24
	|-List<Int32Enum>.Exists
	|
	|-RVA: 0x82EA50C Offset: 0x82EA50C VA: 0x82EA50C
	|-List<long>.Exists
	|
	|-RVA: 0x82EECF0 Offset: 0x82EECF0 VA: 0x82EECF0
	|-List<IntPtr>.Exists
	|
	|-RVA: 0x82F3548 Offset: 0x82F3548 VA: 0x82F3548
	|-List<IntervalNode>.Exists
	|
	|-RVA: 0x82F7FB0 Offset: 0x82F7FB0 VA: 0x82F7FB0
	|-List<IntervalTreeNode>.Exists
	|
	|-RVA: 0x82FCBD8 Offset: 0x82FCBD8 VA: 0x82FCBD8
	|-List<Matrix4x4>.Exists
	|
	|-RVA: 0x83016E4 Offset: 0x83016E4 VA: 0x83016E4
	|-List<object>.Exists
	|
	|-RVA: 0x8305FA0 Offset: 0x8305FA0 VA: 0x8305FA0
	|-List<Playable>.Exists
	|
	|-RVA: 0x830A9A0 Offset: 0x830A9A0 VA: 0x830A9A0
	|-List<PlayableBinding>.Exists
	|
	|-RVA: 0x830F4C8 Offset: 0x830F4C8 VA: 0x830F4C8
	|-List<PropertyMetadata>.Exists
	|
	|-RVA: 0x8314158 Offset: 0x8314158 VA: 0x8314158
	|-List<PropertyMetadata>.Exists
	|
	|-RVA: 0x8318D68 Offset: 0x8318D68 VA: 0x8318D68
	|-List<Quaternion>.Exists
	|
	|-RVA: 0x831D9C0 Offset: 0x831D9C0 VA: 0x831D9C0
	|-List<RaycastHit>.Exists
	|
	|-RVA: 0x8322624 Offset: 0x8322624 VA: 0x8322624
	|-List<RaycastHit2D>.Exists
	|
	|-RVA: 0x8327244 Offset: 0x8327244 VA: 0x8327244
	|-List<Rect>.Exists
	|
	|-RVA: 0x832BD10 Offset: 0x832BD10 VA: 0x832BD10
	|-List<ResourceID>.Exists
	|
	|-RVA: 0x8330504 Offset: 0x8330504 VA: 0x8330504
	|-List<sbyte>.Exists
	|
	|-RVA: 0x8334CEC Offset: 0x8334CEC VA: 0x8334CEC
	|-List<Scene>.Exists
	|
	|-RVA: 0x8339520 Offset: 0x8339520 VA: 0x8339520
	|-List<float>.Exists
	|
	|-RVA: 0x833E074 Offset: 0x833E074 VA: 0x833E074
	|-List<SphericalHarmonicsL2>.Exists
	|
	|-RVA: 0x8342FD8 Offset: 0x8342FD8 VA: 0x8342FD8
	|-List<SubMeshDescriptor>.Exists
	|
	|-RVA: 0x837B494 Offset: 0x837B494 VA: 0x837B494
	|-List<UGCBytecodeInstruction>.Exists
	|
	|-RVA: 0x8380230 Offset: 0x8380230 VA: 0x8380230
	|-List<UIVertex>.Exists
	|
	|-RVA: 0x8385088 Offset: 0x8385088 VA: 0x8385088
	|-List<UInt128>.Exists
	|
	|-RVA: 0x838996C Offset: 0x838996C VA: 0x838996C
	|-List<ushort>.Exists
	|
	|-RVA: 0x838E150 Offset: 0x838E150 VA: 0x838E150
	|-List<uint>.Exists
	|
	|-RVA: 0x8392938 Offset: 0x8392938 VA: 0x8392938
	|-List<UInt32Enum>.Exists
	|
	|-RVA: 0x8397120 Offset: 0x8397120 VA: 0x8397120
	|-List<ulong>.Exists
	|
	|-RVA: 0x839B97C Offset: 0x839B97C VA: 0x839B97C
	|-List<Vector2>.Exists
	|
	|-RVA: 0x83A02C0 Offset: 0x83A02C0 VA: 0x83A02C0
	|-List<Vector2Int>.Exists
	|
	|-RVA: 0x83A4BE4 Offset: 0x83A4BE4 VA: 0x83A4BE4
	|-List<Vector3>.Exists
	|
	|-RVA: 0x83A97AC Offset: 0x83A97AC VA: 0x83A97AC
	|-List<Vector4>.Exists
	|
	|-RVA: 0x83AE2E0 Offset: 0x83AE2E0 VA: 0x83AE2E0
	|-List<VertexAttributeDescriptor>.Exists
	|
	|-RVA: 0x83B38A0 Offset: 0x83B38A0 VA: 0x83B38A0
	|-List<__Il2CppFullySharedGenericType>.Exists
	|
	|-RVA: 0x83B9A2C Offset: 0x83B9A2C VA: 0x83B9A2C
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Exists
	|
	|-RVA: 0x83BE558 Offset: 0x83BE558 VA: 0x83BE558
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Exists
	|
	|-RVA: 0x83C31B8 Offset: 0x83C31B8 VA: 0x83C31B8
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Exists
	|
	|-RVA: 0x83C7C20 Offset: 0x83C7C20 VA: 0x83C7C20
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Exists
	|
	|-RVA: 0x83CC7B4 Offset: 0x83CC7B4 VA: 0x83CC7B4
	|-List<BeforeRenderHelper.OrderBlock>.Exists
	|
	|-RVA: 0x83D115C Offset: 0x83D115C VA: 0x83D115C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Exists
	|
	|-RVA: 0x83D5A58 Offset: 0x83D5A58 VA: 0x83D5A58
	|-List<GrassSystem.GrassBufferInfo>.Exists
	|
	|-RVA: 0x83DA35C Offset: 0x83DA35C VA: 0x83DA35C
	|-List<LightmapStorage.RendererInfo>.Exists
	|
	|-RVA: 0x83DF050 Offset: 0x83DF050 VA: 0x83DF050
	|-List<ParticleSystem.Particle>.Exists
	|
	|-RVA: 0x83E4154 Offset: 0x83E4154 VA: 0x83E4154
	|-List<Player.MHCOMBHKKMK>.Exists
	|
	|-RVA: 0x83E8C44 Offset: 0x83E8C44 VA: 0x83E8C44
	|-List<PlayerAudioComponent.LACMABJNPLK>.Exists
	|
	|-RVA: 0x83ED444 Offset: 0x83ED444 VA: 0x83ED444
	|-List<RegexCharClass.SingleRange>.Exists
	|
	|-RVA: 0x83F1DE8 Offset: 0x83F1DE8 VA: 0x83F1DE8
	|-List<TimeNotificationBehaviour.NotificationEntry>.Exists
	|
	|-RVA: 0x83F6A80 Offset: 0x83F6A80 VA: 0x83F6A80
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Exists
	|
	|-RVA: 0x83FB5CC Offset: 0x83FB5CC VA: 0x83FB5CC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Exists
	|
	|-RVA: 0x8400028 Offset: 0x8400028 VA: 0x8400028
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Exists
	|
	|-RVA: 0x8404994 Offset: 0x8404994 VA: 0x8404994
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Exists
	|
	|-RVA: 0x8409298 Offset: 0x8409298 VA: 0x8409298
	|-List<UIPanel.NativeDrawCallRange>.Exists
	|
	|-RVA: 0x840DDC0 Offset: 0x840DDC0 VA: 0x840DDC0
	|-List<UnitySynchronizationContext.WorkRequest>.Exists
	*/

	// RVA: -1 Offset: -1
	public T Find(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82290B8 Offset: 0x82290B8 VA: 0x82290B8
	|-List<ArraySegment<byte>>.Find
	|
	|-RVA: 0x822DB5C Offset: 0x822DB5C VA: 0x822DB5C
	|-List<IntervalTree.Entry<object>>.Find
	|
	|-RVA: 0x8232740 Offset: 0x8232740 VA: 0x8232740
	|-List<KeyValuePair<Bounds, object>>.Find
	|
	|-RVA: 0x82370B4 Offset: 0x82370B4 VA: 0x82370B4
	|-List<KeyValuePair<byte, uint>>.Find
	|
	|-RVA: 0x823B9B8 Offset: 0x823B9B8 VA: 0x823B9B8
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Find
	|
	|-RVA: 0x824032C Offset: 0x824032C VA: 0x824032C
	|-List<KeyValuePair<int, bool>>.Find
	|
	|-RVA: 0x8244B18 Offset: 0x8244B18 VA: 0x8244B18
	|-List<KeyValuePair<int, short>>.Find
	|
	|-RVA: 0x8249304 Offset: 0x8249304 VA: 0x8249304
	|-List<KeyValuePair<int, int>>.Find
	|
	|-RVA: 0x824DBA0 Offset: 0x824DBA0 VA: 0x824DBA0
	|-List<KeyValuePair<int, object>>.Find
	|
	|-RVA: 0x82524AC Offset: 0x82524AC VA: 0x82524AC
	|-List<KeyValuePair<int, uint>>.Find
	|
	|-RVA: 0x8256D48 Offset: 0x8256D48 VA: 0x8256D48
	|-List<KeyValuePair<long, object>>.Find
	|
	|-RVA: 0x825B6F0 Offset: 0x825B6F0 VA: 0x825B6F0
	|-List<KeyValuePair<object, bool>>.Find
	|
	|-RVA: 0x8260088 Offset: 0x8260088 VA: 0x8260088
	|-List<KeyValuePair<object, int>>.Find
	|
	|-RVA: 0x8264A20 Offset: 0x8264A20 VA: 0x8264A20
	|-List<KeyValuePair<object, long>>.Find
	|
	|-RVA: 0x82693B8 Offset: 0x82693B8 VA: 0x82693B8
	|-List<KeyValuePair<object, object>>.Find
	|
	|-RVA: 0x826DD64 Offset: 0x826DD64 VA: 0x826DD64
	|-List<KeyValuePair<ResourceID, object>>.Find
	|
	|-RVA: 0x8272720 Offset: 0x8272720 VA: 0x8272720
	|-List<KeyValuePair<float, object>>.Find
	|
	|-RVA: 0x827702C Offset: 0x827702C VA: 0x827702C
	|-List<KeyValuePair<uint, bool>>.Find
	|
	|-RVA: 0x827B818 Offset: 0x827B818 VA: 0x827B818
	|-List<KeyValuePair<uint, int>>.Find
	|
	|-RVA: 0x82800B4 Offset: 0x82800B4 VA: 0x82800B4
	|-List<KeyValuePair<uint, object>>.Find
	|
	|-RVA: 0x82849C0 Offset: 0x82849C0 VA: 0x82849C0
	|-List<KeyValuePair<uint, uint>>.Find
	|
	|-RVA: 0x82892E8 Offset: 0x82892E8 VA: 0x82892E8
	|-List<KeyValuePair<Vector3, float>>.Find
	|
	|-RVA: 0x828DF64 Offset: 0x828DF64 VA: 0x828DF64
	|-List<ValueTuple<object, object, float>>.Find
	|
	|-RVA: 0x8292A38 Offset: 0x8292A38 VA: 0x8292A38
	|-List<AnimatorClipInfo>.Find
	|
	|-RVA: 0x82972CC Offset: 0x82972CC VA: 0x82972CC
	|-List<AnimatorClipInfoEx>.Find
	|
	|-RVA: 0x829BCFC Offset: 0x829BCFC VA: 0x829BCFC
	|-List<BoneWeight>.Find
	|
	|-RVA: 0x82A064C Offset: 0x82A064C VA: 0x82A064C
	|-List<bool>.Find
	|
	|-RVA: 0x82A4FA4 Offset: 0x82A4FA4 VA: 0x82A4FA4
	|-List<Bounds>.Find
	|
	|-RVA: 0x82A9A58 Offset: 0x82A9A58 VA: 0x82A9A58
	|-List<byte>.Find
	|
	|-RVA: 0x82AE23C Offset: 0x82AE23C VA: 0x82AE23C
	|-List<char>.Find
	|
	|-RVA: 0x82B2B5C Offset: 0x82B2B5C VA: 0x82B2B5C
	|-List<Color>.Find
	|
	|-RVA: 0x82B7628 Offset: 0x82B7628 VA: 0x82B7628
	|-List<Color32>.Find
	|
	|-RVA: 0x82BC0F8 Offset: 0x82BC0F8 VA: 0x82BC0F8
	|-List<CombineInstance>.Find
	|
	|-RVA: 0x82C0F74 Offset: 0x82C0F74 VA: 0x82C0F74
	|-List<ConstraintSource>.Find
	|
	|-RVA: 0x82C58B0 Offset: 0x82C58B0 VA: 0x82C58B0
	|-List<double>.Find
	|
	|-RVA: 0x82CA2C4 Offset: 0x82CA2C4 VA: 0x82CA2C4
	|-List<EntityInfo>.Find
	|
	|-RVA: 0x82CEE2C Offset: 0x82CEE2C VA: 0x82CEE2C
	|-List<FCoroutine>.Find
	|
	|-RVA: 0x82D3840 Offset: 0x82D3840 VA: 0x82D3840
	|-List<Frame>.Find
	|
	|-RVA: 0x82D832C Offset: 0x82D832C VA: 0x82D832C
	|-List<HMGPJFPFGNN>.Find
	|
	|-RVA: 0x82DCDE0 Offset: 0x82DCDE0 VA: 0x82DCDE0
	|-List<short>.Find
	|
	|-RVA: 0x82E15BC Offset: 0x82E15BC VA: 0x82E15BC
	|-List<int>.Find
	|
	|-RVA: 0x82E5DA4 Offset: 0x82E5DA4 VA: 0x82E5DA4
	|-List<Int32Enum>.Find
	|
	|-RVA: 0x82EA58C Offset: 0x82EA58C VA: 0x82EA58C
	|-List<long>.Find
	|
	|-RVA: 0x82EED70 Offset: 0x82EED70 VA: 0x82EED70
	|-List<IntPtr>.Find
	|
	|-RVA: 0x82F35C8 Offset: 0x82F35C8 VA: 0x82F35C8
	|-List<IntervalNode>.Find
	|
	|-RVA: 0x82F8030 Offset: 0x82F8030 VA: 0x82F8030
	|-List<IntervalTreeNode>.Find
	|
	|-RVA: 0x82FCC58 Offset: 0x82FCC58 VA: 0x82FCC58
	|-List<Matrix4x4>.Find
	|
	|-RVA: 0x8301764 Offset: 0x8301764 VA: 0x8301764
	|-List<object>.Find
	|
	|-RVA: 0x8306020 Offset: 0x8306020 VA: 0x8306020
	|-List<Playable>.Find
	|
	|-RVA: 0x830AA20 Offset: 0x830AA20 VA: 0x830AA20
	|-List<PlayableBinding>.Find
	|
	|-RVA: 0x830F548 Offset: 0x830F548 VA: 0x830F548
	|-List<PropertyMetadata>.Find
	|
	|-RVA: 0x83141D8 Offset: 0x83141D8 VA: 0x83141D8
	|-List<PropertyMetadata>.Find
	|
	|-RVA: 0x8318DE8 Offset: 0x8318DE8 VA: 0x8318DE8
	|-List<Quaternion>.Find
	|
	|-RVA: 0x831DA40 Offset: 0x831DA40 VA: 0x831DA40
	|-List<RaycastHit>.Find
	|
	|-RVA: 0x83226A4 Offset: 0x83226A4 VA: 0x83226A4
	|-List<RaycastHit2D>.Find
	|
	|-RVA: 0x83272C4 Offset: 0x83272C4 VA: 0x83272C4
	|-List<Rect>.Find
	|
	|-RVA: 0x832BD90 Offset: 0x832BD90 VA: 0x832BD90
	|-List<ResourceID>.Find
	|
	|-RVA: 0x8330584 Offset: 0x8330584 VA: 0x8330584
	|-List<sbyte>.Find
	|
	|-RVA: 0x8334D6C Offset: 0x8334D6C VA: 0x8334D6C
	|-List<Scene>.Find
	|
	|-RVA: 0x83395A0 Offset: 0x83395A0 VA: 0x83395A0
	|-List<float>.Find
	|
	|-RVA: 0x833E0F4 Offset: 0x833E0F4 VA: 0x833E0F4
	|-List<SphericalHarmonicsL2>.Find
	|
	|-RVA: 0x8343058 Offset: 0x8343058 VA: 0x8343058
	|-List<SubMeshDescriptor>.Find
	|
	|-RVA: 0x837B514 Offset: 0x837B514 VA: 0x837B514
	|-List<UGCBytecodeInstruction>.Find
	|
	|-RVA: 0x83802B0 Offset: 0x83802B0 VA: 0x83802B0
	|-List<UIVertex>.Find
	|
	|-RVA: 0x8385108 Offset: 0x8385108 VA: 0x8385108
	|-List<UInt128>.Find
	|
	|-RVA: 0x83899EC Offset: 0x83899EC VA: 0x83899EC
	|-List<ushort>.Find
	|
	|-RVA: 0x838E1D0 Offset: 0x838E1D0 VA: 0x838E1D0
	|-List<uint>.Find
	|
	|-RVA: 0x83929B8 Offset: 0x83929B8 VA: 0x83929B8
	|-List<UInt32Enum>.Find
	|
	|-RVA: 0x83971A0 Offset: 0x83971A0 VA: 0x83971A0
	|-List<ulong>.Find
	|
	|-RVA: 0x839B9FC Offset: 0x839B9FC VA: 0x839B9FC
	|-List<Vector2>.Find
	|
	|-RVA: 0x83A0340 Offset: 0x83A0340 VA: 0x83A0340
	|-List<Vector2Int>.Find
	|
	|-RVA: 0x83A4C64 Offset: 0x83A4C64 VA: 0x83A4C64
	|-List<Vector3>.Find
	|
	|-RVA: 0x83A982C Offset: 0x83A982C VA: 0x83A982C
	|-List<Vector4>.Find
	|
	|-RVA: 0x83AE360 Offset: 0x83AE360 VA: 0x83AE360
	|-List<VertexAttributeDescriptor>.Find
	|
	|-RVA: 0x83B3928 Offset: 0x83B3928 VA: 0x83B3928
	|-List<__Il2CppFullySharedGenericType>.Find
	|
	|-RVA: 0x83B9AAC Offset: 0x83B9AAC VA: 0x83B9AAC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Find
	|
	|-RVA: 0x83BE5D8 Offset: 0x83BE5D8 VA: 0x83BE5D8
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Find
	|
	|-RVA: 0x83C3238 Offset: 0x83C3238 VA: 0x83C3238
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Find
	|
	|-RVA: 0x83C7CA0 Offset: 0x83C7CA0 VA: 0x83C7CA0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Find
	|
	|-RVA: 0x83CC834 Offset: 0x83CC834 VA: 0x83CC834
	|-List<BeforeRenderHelper.OrderBlock>.Find
	|
	|-RVA: 0x83D11DC Offset: 0x83D11DC VA: 0x83D11DC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Find
	|
	|-RVA: 0x83D5AD8 Offset: 0x83D5AD8 VA: 0x83D5AD8
	|-List<GrassSystem.GrassBufferInfo>.Find
	|
	|-RVA: 0x83DA3DC Offset: 0x83DA3DC VA: 0x83DA3DC
	|-List<LightmapStorage.RendererInfo>.Find
	|
	|-RVA: 0x83DF0D0 Offset: 0x83DF0D0 VA: 0x83DF0D0
	|-List<ParticleSystem.Particle>.Find
	|
	|-RVA: 0x83E41D4 Offset: 0x83E41D4 VA: 0x83E41D4
	|-List<Player.MHCOMBHKKMK>.Find
	|
	|-RVA: 0x83E8CC4 Offset: 0x83E8CC4 VA: 0x83E8CC4
	|-List<PlayerAudioComponent.LACMABJNPLK>.Find
	|
	|-RVA: 0x83ED4C4 Offset: 0x83ED4C4 VA: 0x83ED4C4
	|-List<RegexCharClass.SingleRange>.Find
	|
	|-RVA: 0x83F1E68 Offset: 0x83F1E68 VA: 0x83F1E68
	|-List<TimeNotificationBehaviour.NotificationEntry>.Find
	|
	|-RVA: 0x83F6B00 Offset: 0x83F6B00 VA: 0x83F6B00
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Find
	|
	|-RVA: 0x83FB64C Offset: 0x83FB64C VA: 0x83FB64C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Find
	|
	|-RVA: 0x84000A8 Offset: 0x84000A8 VA: 0x84000A8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Find
	|
	|-RVA: 0x8404A14 Offset: 0x8404A14 VA: 0x8404A14
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Find
	|
	|-RVA: 0x8409318 Offset: 0x8409318 VA: 0x8409318
	|-List<UIPanel.NativeDrawCallRange>.Find
	|
	|-RVA: 0x840DE40 Offset: 0x840DE40 VA: 0x840DE40
	|-List<UnitySynchronizationContext.WorkRequest>.Find
	*/

	// RVA: -1 Offset: -1
	public List<T> FindAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82291DC Offset: 0x82291DC VA: 0x82291DC
	|-List<ArraySegment<byte>>.FindAll
	|
	|-RVA: 0x822DCA8 Offset: 0x822DCA8 VA: 0x822DCA8
	|-List<IntervalTree.Entry<object>>.FindAll
	|
	|-RVA: 0x8232874 Offset: 0x8232874 VA: 0x8232874
	|-List<KeyValuePair<Bounds, object>>.FindAll
	|
	|-RVA: 0x82371BC Offset: 0x82371BC VA: 0x82371BC
	|-List<KeyValuePair<byte, uint>>.FindAll
	|
	|-RVA: 0x823BAEC Offset: 0x823BAEC VA: 0x823BAEC
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindAll
	|
	|-RVA: 0x8240434 Offset: 0x8240434 VA: 0x8240434
	|-List<KeyValuePair<int, bool>>.FindAll
	|
	|-RVA: 0x8244C20 Offset: 0x8244C20 VA: 0x8244C20
	|-List<KeyValuePair<int, short>>.FindAll
	|
	|-RVA: 0x824940C Offset: 0x824940C VA: 0x824940C
	|-List<KeyValuePair<int, int>>.FindAll
	|
	|-RVA: 0x824DCC4 Offset: 0x824DCC4 VA: 0x824DCC4
	|-List<KeyValuePair<int, object>>.FindAll
	|
	|-RVA: 0x82525B4 Offset: 0x82525B4 VA: 0x82525B4
	|-List<KeyValuePair<int, uint>>.FindAll
	|
	|-RVA: 0x8256E6C Offset: 0x8256E6C VA: 0x8256E6C
	|-List<KeyValuePair<long, object>>.FindAll
	|
	|-RVA: 0x825B814 Offset: 0x825B814 VA: 0x825B814
	|-List<KeyValuePair<object, bool>>.FindAll
	|
	|-RVA: 0x82601AC Offset: 0x82601AC VA: 0x82601AC
	|-List<KeyValuePair<object, int>>.FindAll
	|
	|-RVA: 0x8264B44 Offset: 0x8264B44 VA: 0x8264B44
	|-List<KeyValuePair<object, long>>.FindAll
	|
	|-RVA: 0x82694DC Offset: 0x82694DC VA: 0x82694DC
	|-List<KeyValuePair<object, object>>.FindAll
	|
	|-RVA: 0x826DE88 Offset: 0x826DE88 VA: 0x826DE88
	|-List<KeyValuePair<ResourceID, object>>.FindAll
	|
	|-RVA: 0x8272844 Offset: 0x8272844 VA: 0x8272844
	|-List<KeyValuePair<float, object>>.FindAll
	|
	|-RVA: 0x8277134 Offset: 0x8277134 VA: 0x8277134
	|-List<KeyValuePair<uint, bool>>.FindAll
	|
	|-RVA: 0x827B920 Offset: 0x827B920 VA: 0x827B920
	|-List<KeyValuePair<uint, int>>.FindAll
	|
	|-RVA: 0x82801D8 Offset: 0x82801D8 VA: 0x82801D8
	|-List<KeyValuePair<uint, object>>.FindAll
	|
	|-RVA: 0x8284AC8 Offset: 0x8284AC8 VA: 0x8284AC8
	|-List<KeyValuePair<uint, uint>>.FindAll
	|
	|-RVA: 0x8289434 Offset: 0x8289434 VA: 0x8289434
	|-List<KeyValuePair<Vector3, float>>.FindAll
	|
	|-RVA: 0x828E0B0 Offset: 0x828E0B0 VA: 0x828E0B0
	|-List<ValueTuple<object, object, float>>.FindAll
	|
	|-RVA: 0x8292B40 Offset: 0x8292B40 VA: 0x8292B40
	|-List<AnimatorClipInfo>.FindAll
	|
	|-RVA: 0x82973F8 Offset: 0x82973F8 VA: 0x82973F8
	|-List<AnimatorClipInfoEx>.FindAll
	|
	|-RVA: 0x829BE30 Offset: 0x829BE30 VA: 0x829BE30
	|-List<BoneWeight>.FindAll
	|
	|-RVA: 0x82A075C Offset: 0x82A075C VA: 0x82A075C
	|-List<bool>.FindAll
	|
	|-RVA: 0x82A50F0 Offset: 0x82A50F0 VA: 0x82A50F0
	|-List<Bounds>.FindAll
	|
	|-RVA: 0x82A9B60 Offset: 0x82A9B60 VA: 0x82A9B60
	|-List<byte>.FindAll
	|
	|-RVA: 0x82AE344 Offset: 0x82AE344 VA: 0x82AE344
	|-List<char>.FindAll
	|
	|-RVA: 0x82B2CA8 Offset: 0x82B2CA8 VA: 0x82B2CA8
	|-List<Color>.FindAll
	|
	|-RVA: 0x82B7730 Offset: 0x82B7730 VA: 0x82B7730
	|-List<Color32>.FindAll
	|
	|-RVA: 0x82BC274 Offset: 0x82BC274 VA: 0x82BC274
	|-List<CombineInstance>.FindAll
	|
	|-RVA: 0x82C1098 Offset: 0x82C1098 VA: 0x82C1098
	|-List<ConstraintSource>.FindAll
	|
	|-RVA: 0x82C59C4 Offset: 0x82C59C4 VA: 0x82C59C4
	|-List<double>.FindAll
	|
	|-RVA: 0x82CA410 Offset: 0x82CA410 VA: 0x82CA410
	|-List<EntityInfo>.FindAll
	|
	|-RVA: 0x82CEF50 Offset: 0x82CEF50 VA: 0x82CEF50
	|-List<FCoroutine>.FindAll
	|
	|-RVA: 0x82D3974 Offset: 0x82D3974 VA: 0x82D3974
	|-List<Frame>.FindAll
	|
	|-RVA: 0x82D8478 Offset: 0x82D8478 VA: 0x82D8478
	|-List<HMGPJFPFGNN>.FindAll
	|
	|-RVA: 0x82DCEF0 Offset: 0x82DCEF0 VA: 0x82DCEF0
	|-List<short>.FindAll
	|
	|-RVA: 0x82E16C4 Offset: 0x82E16C4 VA: 0x82E16C4
	|-List<int>.FindAll
	|
	|-RVA: 0x82E5EAC Offset: 0x82E5EAC VA: 0x82E5EAC
	|-List<Int32Enum>.FindAll
	|
	|-RVA: 0x82EA694 Offset: 0x82EA694 VA: 0x82EA694
	|-List<long>.FindAll
	|
	|-RVA: 0x82EEE78 Offset: 0x82EEE78 VA: 0x82EEE78
	|-List<IntPtr>.FindAll
	|
	|-RVA: 0x82F36EC Offset: 0x82F36EC VA: 0x82F36EC
	|-List<IntervalNode>.FindAll
	|
	|-RVA: 0x82F817C Offset: 0x82F817C VA: 0x82F817C
	|-List<IntervalTreeNode>.FindAll
	|
	|-RVA: 0x82FCDA8 Offset: 0x82FCDA8 VA: 0x82FCDA8
	|-List<Matrix4x4>.FindAll
	|
	|-RVA: 0x830186C Offset: 0x830186C VA: 0x830186C
	|-List<object>.FindAll
	|
	|-RVA: 0x8306144 Offset: 0x8306144 VA: 0x8306144
	|-List<Playable>.FindAll
	|
	|-RVA: 0x830AB54 Offset: 0x830AB54 VA: 0x830AB54
	|-List<PlayableBinding>.FindAll
	|
	|-RVA: 0x830F694 Offset: 0x830F694 VA: 0x830F694
	|-List<PropertyMetadata>.FindAll
	|
	|-RVA: 0x8314324 Offset: 0x8314324 VA: 0x8314324
	|-List<PropertyMetadata>.FindAll
	|
	|-RVA: 0x8318F34 Offset: 0x8318F34 VA: 0x8318F34
	|-List<Quaternion>.FindAll
	|
	|-RVA: 0x831DB90 Offset: 0x831DB90 VA: 0x831DB90
	|-List<RaycastHit>.FindAll
	|
	|-RVA: 0x83227F4 Offset: 0x83227F4 VA: 0x83227F4
	|-List<RaycastHit2D>.FindAll
	|
	|-RVA: 0x8327410 Offset: 0x8327410 VA: 0x8327410
	|-List<Rect>.FindAll
	|
	|-RVA: 0x832BE98 Offset: 0x832BE98 VA: 0x832BE98
	|-List<ResourceID>.FindAll
	|
	|-RVA: 0x8330694 Offset: 0x8330694 VA: 0x8330694
	|-List<sbyte>.FindAll
	|
	|-RVA: 0x8334E74 Offset: 0x8334E74 VA: 0x8334E74
	|-List<Scene>.FindAll
	|
	|-RVA: 0x83396B4 Offset: 0x83396B4 VA: 0x83396B4
	|-List<float>.FindAll
	|
	|-RVA: 0x833E270 Offset: 0x833E270 VA: 0x833E270
	|-List<SphericalHarmonicsL2>.FindAll
	|
	|-RVA: 0x83431A8 Offset: 0x83431A8 VA: 0x83431A8
	|-List<SubMeshDescriptor>.FindAll
	|
	|-RVA: 0x837B660 Offset: 0x837B660 VA: 0x837B660
	|-List<UGCBytecodeInstruction>.FindAll
	|
	|-RVA: 0x838042C Offset: 0x838042C VA: 0x838042C
	|-List<UIVertex>.FindAll
	|
	|-RVA: 0x838522C Offset: 0x838522C VA: 0x838522C
	|-List<UInt128>.FindAll
	|
	|-RVA: 0x8389AF4 Offset: 0x8389AF4 VA: 0x8389AF4
	|-List<ushort>.FindAll
	|
	|-RVA: 0x838E2D8 Offset: 0x838E2D8 VA: 0x838E2D8
	|-List<uint>.FindAll
	|
	|-RVA: 0x8392AC0 Offset: 0x8392AC0 VA: 0x8392AC0
	|-List<UInt32Enum>.FindAll
	|
	|-RVA: 0x83972A8 Offset: 0x83972A8 VA: 0x83972A8
	|-List<ulong>.FindAll
	|
	|-RVA: 0x839BB20 Offset: 0x839BB20 VA: 0x839BB20
	|-List<Vector2>.FindAll
	|
	|-RVA: 0x83A0448 Offset: 0x83A0448 VA: 0x83A0448
	|-List<Vector2Int>.FindAll
	|
	|-RVA: 0x83A4D9C Offset: 0x83A4D9C VA: 0x83A4D9C
	|-List<Vector3>.FindAll
	|
	|-RVA: 0x83A9978 Offset: 0x83A9978 VA: 0x83A9978
	|-List<Vector4>.FindAll
	|
	|-RVA: 0x83AE484 Offset: 0x83AE484 VA: 0x83AE484
	|-List<VertexAttributeDescriptor>.FindAll
	|
	|-RVA: 0x83B3B7C Offset: 0x83B3B7C VA: 0x83B3B7C
	|-List<__Il2CppFullySharedGenericType>.FindAll
	|
	|-RVA: 0x83B9BD0 Offset: 0x83B9BD0 VA: 0x83B9BD0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindAll
	|
	|-RVA: 0x83BE730 Offset: 0x83BE730 VA: 0x83BE730
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindAll
	|
	|-RVA: 0x83C335C Offset: 0x83C335C VA: 0x83C335C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindAll
	|
	|-RVA: 0x83C7DF0 Offset: 0x83C7DF0 VA: 0x83C7DF0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindAll
	|
	|-RVA: 0x83CC958 Offset: 0x83CC958 VA: 0x83CC958
	|-List<BeforeRenderHelper.OrderBlock>.FindAll
	|
	|-RVA: 0x83D1300 Offset: 0x83D1300 VA: 0x83D1300
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindAll
	|
	|-RVA: 0x83D5BE0 Offset: 0x83D5BE0 VA: 0x83D5BE0
	|-List<GrassSystem.GrassBufferInfo>.FindAll
	|
	|-RVA: 0x83DA510 Offset: 0x83DA510 VA: 0x83DA510
	|-List<LightmapStorage.RendererInfo>.FindAll
	|
	|-RVA: 0x83DF268 Offset: 0x83DF268 VA: 0x83DF268
	|-List<ParticleSystem.Particle>.FindAll
	|
	|-RVA: 0x83E4324 Offset: 0x83E4324 VA: 0x83E4324
	|-List<Player.MHCOMBHKKMK>.FindAll
	|
	|-RVA: 0x83E8DCC Offset: 0x83E8DCC VA: 0x83E8DCC
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindAll
	|
	|-RVA: 0x83ED5CC Offset: 0x83ED5CC VA: 0x83ED5CC
	|-List<RegexCharClass.SingleRange>.FindAll
	|
	|-RVA: 0x83F1FB4 Offset: 0x83F1FB4 VA: 0x83F1FB4
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindAll
	|
	|-RVA: 0x83F6C4C Offset: 0x83F6C4C VA: 0x83F6C4C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindAll
	|
	|-RVA: 0x83FB770 Offset: 0x83FB770 VA: 0x83FB770
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindAll
	|
	|-RVA: 0x84001DC Offset: 0x84001DC VA: 0x84001DC
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindAll
	|
	|-RVA: 0x8404B1C Offset: 0x8404B1C VA: 0x8404B1C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindAll
	|
	|-RVA: 0x840944C Offset: 0x840944C VA: 0x840944C
	|-List<UIPanel.NativeDrawCallRange>.FindAll
	|
	|-RVA: 0x840DF8C Offset: 0x840DF8C VA: 0x840DF8C
	|-List<UnitySynchronizationContext.WorkRequest>.FindAll
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82294A8 Offset: 0x82294A8 VA: 0x82294A8
	|-List<ArraySegment<byte>>.FindIndex
	|
	|-RVA: 0x822DF24 Offset: 0x822DF24 VA: 0x822DF24
	|-List<IntervalTree.Entry<object>>.FindIndex
	|
	|-RVA: 0x8232AC0 Offset: 0x8232AC0 VA: 0x8232AC0
	|-List<KeyValuePair<Bounds, object>>.FindIndex
	|
	|-RVA: 0x823744C Offset: 0x823744C VA: 0x823744C
	|-List<KeyValuePair<byte, uint>>.FindIndex
	|
	|-RVA: 0x823BD38 Offset: 0x823BD38 VA: 0x823BD38
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindIndex
	|
	|-RVA: 0x82406C4 Offset: 0x82406C4 VA: 0x82406C4
	|-List<KeyValuePair<int, bool>>.FindIndex
	|
	|-RVA: 0x8244EB0 Offset: 0x8244EB0 VA: 0x8244EB0
	|-List<KeyValuePair<int, short>>.FindIndex
	|
	|-RVA: 0x824969C Offset: 0x824969C VA: 0x824969C
	|-List<KeyValuePair<int, int>>.FindIndex
	|
	|-RVA: 0x824DF94 Offset: 0x824DF94 VA: 0x824DF94
	|-List<KeyValuePair<int, object>>.FindIndex
	|
	|-RVA: 0x8252844 Offset: 0x8252844 VA: 0x8252844
	|-List<KeyValuePair<int, uint>>.FindIndex
	|
	|-RVA: 0x825713C Offset: 0x825713C VA: 0x825713C
	|-List<KeyValuePair<long, object>>.FindIndex
	|
	|-RVA: 0x825BAE0 Offset: 0x825BAE0 VA: 0x825BAE0
	|-List<KeyValuePair<object, bool>>.FindIndex
	|
	|-RVA: 0x8260478 Offset: 0x8260478 VA: 0x8260478
	|-List<KeyValuePair<object, int>>.FindIndex
	|
	|-RVA: 0x8264E10 Offset: 0x8264E10 VA: 0x8264E10
	|-List<KeyValuePair<object, long>>.FindIndex
	|
	|-RVA: 0x82697A8 Offset: 0x82697A8 VA: 0x82697A8
	|-List<KeyValuePair<object, object>>.FindIndex
	|
	|-RVA: 0x826E158 Offset: 0x826E158 VA: 0x826E158
	|-List<KeyValuePair<ResourceID, object>>.FindIndex
	|
	|-RVA: 0x8272B14 Offset: 0x8272B14 VA: 0x8272B14
	|-List<KeyValuePair<float, object>>.FindIndex
	|
	|-RVA: 0x82773C4 Offset: 0x82773C4 VA: 0x82773C4
	|-List<KeyValuePair<uint, bool>>.FindIndex
	|
	|-RVA: 0x827BBB0 Offset: 0x827BBB0 VA: 0x827BBB0
	|-List<KeyValuePair<uint, int>>.FindIndex
	|
	|-RVA: 0x82804A8 Offset: 0x82804A8 VA: 0x82804A8
	|-List<KeyValuePair<uint, object>>.FindIndex
	|
	|-RVA: 0x8284D58 Offset: 0x8284D58 VA: 0x8284D58
	|-List<KeyValuePair<uint, uint>>.FindIndex
	|
	|-RVA: 0x828971C Offset: 0x828971C VA: 0x828971C
	|-List<KeyValuePair<Vector3, float>>.FindIndex
	|
	|-RVA: 0x828E330 Offset: 0x828E330 VA: 0x828E330
	|-List<ValueTuple<object, object, float>>.FindIndex
	|
	|-RVA: 0x8292DD0 Offset: 0x8292DD0 VA: 0x8292DD0
	|-List<AnimatorClipInfo>.FindIndex
	|
	|-RVA: 0x82976C0 Offset: 0x82976C0 VA: 0x82976C0
	|-List<AnimatorClipInfoEx>.FindIndex
	|
	|-RVA: 0x829C070 Offset: 0x829C070 VA: 0x829C070
	|-List<BoneWeight>.FindIndex
	|
	|-RVA: 0x82A09EC Offset: 0x82A09EC VA: 0x82A09EC
	|-List<bool>.FindIndex
	|
	|-RVA: 0x82A5364 Offset: 0x82A5364 VA: 0x82A5364
	|-List<Bounds>.FindIndex
	|
	|-RVA: 0x82A9DF0 Offset: 0x82A9DF0 VA: 0x82A9DF0
	|-List<byte>.FindIndex
	|
	|-RVA: 0x82AE5D4 Offset: 0x82AE5D4 VA: 0x82AE5D4
	|-List<char>.FindIndex
	|
	|-RVA: 0x82B2F90 Offset: 0x82B2F90 VA: 0x82B2F90
	|-List<Color>.FindIndex
	|
	|-RVA: 0x82B79C0 Offset: 0x82B79C0 VA: 0x82B79C0
	|-List<Color32>.FindIndex
	|
	|-RVA: 0x82BC538 Offset: 0x82BC538 VA: 0x82BC538
	|-List<CombineInstance>.FindIndex
	|
	|-RVA: 0x82C1364 Offset: 0x82C1364 VA: 0x82C1364
	|-List<ConstraintSource>.FindIndex
	|
	|-RVA: 0x82C5C54 Offset: 0x82C5C54 VA: 0x82C5C54
	|-List<double>.FindIndex
	|
	|-RVA: 0x82CA68C Offset: 0x82CA68C VA: 0x82CA68C
	|-List<EntityInfo>.FindIndex
	|
	|-RVA: 0x82CF21C Offset: 0x82CF21C VA: 0x82CF21C
	|-List<FCoroutine>.FindIndex
	|
	|-RVA: 0x82D3BC0 Offset: 0x82D3BC0 VA: 0x82D3BC0
	|-List<Frame>.FindIndex
	|
	|-RVA: 0x82D86EC Offset: 0x82D86EC VA: 0x82D86EC
	|-List<HMGPJFPFGNN>.FindIndex
	|
	|-RVA: 0x82DD180 Offset: 0x82DD180 VA: 0x82DD180
	|-List<short>.FindIndex
	|
	|-RVA: 0x82E1954 Offset: 0x82E1954 VA: 0x82E1954
	|-List<int>.FindIndex
	|
	|-RVA: 0x82E613C Offset: 0x82E613C VA: 0x82E613C
	|-List<Int32Enum>.FindIndex
	|
	|-RVA: 0x82EA924 Offset: 0x82EA924 VA: 0x82EA924
	|-List<long>.FindIndex
	|
	|-RVA: 0x82EF108 Offset: 0x82EF108 VA: 0x82EF108
	|-List<IntPtr>.FindIndex
	|
	|-RVA: 0x82F39B0 Offset: 0x82F39B0 VA: 0x82F39B0
	|-List<IntervalNode>.FindIndex
	|
	|-RVA: 0x82F83F0 Offset: 0x82F83F0 VA: 0x82F83F0
	|-List<IntervalTreeNode>.FindIndex
	|
	|-RVA: 0x82FD018 Offset: 0x82FD018 VA: 0x82FD018
	|-List<Matrix4x4>.FindIndex
	|
	|-RVA: 0x8301B04 Offset: 0x8301B04 VA: 0x8301B04
	|-List<object>.FindIndex
	|
	|-RVA: 0x8306408 Offset: 0x8306408 VA: 0x8306408
	|-List<Playable>.FindIndex
	|
	|-RVA: 0x830ADA0 Offset: 0x830ADA0 VA: 0x830ADA0
	|-List<PlayableBinding>.FindIndex
	|
	|-RVA: 0x830F914 Offset: 0x830F914 VA: 0x830F914
	|-List<PropertyMetadata>.FindIndex
	|
	|-RVA: 0x83145A4 Offset: 0x83145A4 VA: 0x83145A4
	|-List<PropertyMetadata>.FindIndex
	|
	|-RVA: 0x831921C Offset: 0x831921C VA: 0x831921C
	|-List<Quaternion>.FindIndex
	|
	|-RVA: 0x831DE04 Offset: 0x831DE04 VA: 0x831DE04
	|-List<RaycastHit>.FindIndex
	|
	|-RVA: 0x8322A68 Offset: 0x8322A68 VA: 0x8322A68
	|-List<RaycastHit2D>.FindIndex
	|
	|-RVA: 0x83276F8 Offset: 0x83276F8 VA: 0x83276F8
	|-List<Rect>.FindIndex
	|
	|-RVA: 0x832C128 Offset: 0x832C128 VA: 0x832C128
	|-List<ResourceID>.FindIndex
	|
	|-RVA: 0x8330924 Offset: 0x8330924 VA: 0x8330924
	|-List<sbyte>.FindIndex
	|
	|-RVA: 0x8335104 Offset: 0x8335104 VA: 0x8335104
	|-List<Scene>.FindIndex
	|
	|-RVA: 0x8339944 Offset: 0x8339944 VA: 0x8339944
	|-List<float>.FindIndex
	|
	|-RVA: 0x833E540 Offset: 0x833E540 VA: 0x833E540
	|-List<SphericalHarmonicsL2>.FindIndex
	|
	|-RVA: 0x834341C Offset: 0x834341C VA: 0x834341C
	|-List<SubMeshDescriptor>.FindIndex
	|
	|-RVA: 0x837B8D4 Offset: 0x837B8D4 VA: 0x837B8D4
	|-List<UGCBytecodeInstruction>.FindIndex
	|
	|-RVA: 0x83806FC Offset: 0x83806FC VA: 0x83806FC
	|-List<UIVertex>.FindIndex
	|
	|-RVA: 0x83854F0 Offset: 0x83854F0 VA: 0x83854F0
	|-List<UInt128>.FindIndex
	|
	|-RVA: 0x8389D84 Offset: 0x8389D84 VA: 0x8389D84
	|-List<ushort>.FindIndex
	|
	|-RVA: 0x838E568 Offset: 0x838E568 VA: 0x838E568
	|-List<uint>.FindIndex
	|
	|-RVA: 0x8392D50 Offset: 0x8392D50 VA: 0x8392D50
	|-List<UInt32Enum>.FindIndex
	|
	|-RVA: 0x8397538 Offset: 0x8397538 VA: 0x8397538
	|-List<ulong>.FindIndex
	|
	|-RVA: 0x839BDE0 Offset: 0x839BDE0 VA: 0x839BDE0
	|-List<Vector2>.FindIndex
	|
	|-RVA: 0x83A06D8 Offset: 0x83A06D8 VA: 0x83A06D8
	|-List<Vector2Int>.FindIndex
	|
	|-RVA: 0x83A5078 Offset: 0x83A5078 VA: 0x83A5078
	|-List<Vector3>.FindIndex
	|
	|-RVA: 0x83A9C60 Offset: 0x83A9C60 VA: 0x83A9C60
	|-List<Vector4>.FindIndex
	|
	|-RVA: 0x83AE748 Offset: 0x83AE748 VA: 0x83AE748
	|-List<VertexAttributeDescriptor>.FindIndex
	|
	|-RVA: 0x83B3EFC Offset: 0x83B3EFC VA: 0x83B3EFC
	|-List<__Il2CppFullySharedGenericType>.FindIndex
	|
	|-RVA: 0x83B9EA0 Offset: 0x83B9EA0 VA: 0x83B9EA0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindIndex
	|
	|-RVA: 0x83BE9B0 Offset: 0x83BE9B0 VA: 0x83BE9B0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindIndex
	|
	|-RVA: 0x83C3620 Offset: 0x83C3620 VA: 0x83C3620
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindIndex
	|
	|-RVA: 0x83C8064 Offset: 0x83C8064 VA: 0x83C8064
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindIndex
	|
	|-RVA: 0x83CCC28 Offset: 0x83CCC28 VA: 0x83CCC28
	|-List<BeforeRenderHelper.OrderBlock>.FindIndex
	|
	|-RVA: 0x83D15CC Offset: 0x83D15CC VA: 0x83D15CC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindIndex
	|
	|-RVA: 0x83D5E70 Offset: 0x83D5E70 VA: 0x83D5E70
	|-List<GrassSystem.GrassBufferInfo>.FindIndex
	|
	|-RVA: 0x83DA75C Offset: 0x83DA75C VA: 0x83DA75C
	|-List<LightmapStorage.RendererInfo>.FindIndex
	|
	|-RVA: 0x83DF554 Offset: 0x83DF554 VA: 0x83DF554
	|-List<ParticleSystem.Particle>.FindIndex
	|
	|-RVA: 0x83E45A4 Offset: 0x83E45A4 VA: 0x83E45A4
	|-List<Player.MHCOMBHKKMK>.FindIndex
	|
	|-RVA: 0x83E905C Offset: 0x83E905C VA: 0x83E905C
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindIndex
	|
	|-RVA: 0x83ED85C Offset: 0x83ED85C VA: 0x83ED85C
	|-List<RegexCharClass.SingleRange>.FindIndex
	|
	|-RVA: 0x83F2234 Offset: 0x83F2234 VA: 0x83F2234
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindIndex
	|
	|-RVA: 0x83F6ECC Offset: 0x83F6ECC VA: 0x83F6ECC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindIndex
	|
	|-RVA: 0x83FBA30 Offset: 0x83FBA30 VA: 0x83FBA30
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindIndex
	|
	|-RVA: 0x8400428 Offset: 0x8400428 VA: 0x8400428
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindIndex
	|
	|-RVA: 0x8404DAC Offset: 0x8404DAC VA: 0x8404DAC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindIndex
	|
	|-RVA: 0x8409698 Offset: 0x8409698 VA: 0x8409698
	|-List<UIPanel.NativeDrawCallRange>.FindIndex
	|
	|-RVA: 0x840E20C Offset: 0x840E20C VA: 0x840E20C
	|-List<UnitySynchronizationContext.WorkRequest>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public int FindIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229504 Offset: 0x8229504 VA: 0x8229504
	|-List<ArraySegment<byte>>.FindIndex
	|
	|-RVA: 0x822DF80 Offset: 0x822DF80 VA: 0x822DF80
	|-List<IntervalTree.Entry<object>>.FindIndex
	|
	|-RVA: 0x8232B1C Offset: 0x8232B1C VA: 0x8232B1C
	|-List<KeyValuePair<Bounds, object>>.FindIndex
	|
	|-RVA: 0x82374A8 Offset: 0x82374A8 VA: 0x82374A8
	|-List<KeyValuePair<byte, uint>>.FindIndex
	|
	|-RVA: 0x823BD94 Offset: 0x823BD94 VA: 0x823BD94
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindIndex
	|
	|-RVA: 0x8240720 Offset: 0x8240720 VA: 0x8240720
	|-List<KeyValuePair<int, bool>>.FindIndex
	|
	|-RVA: 0x8244F0C Offset: 0x8244F0C VA: 0x8244F0C
	|-List<KeyValuePair<int, short>>.FindIndex
	|
	|-RVA: 0x82496F8 Offset: 0x82496F8 VA: 0x82496F8
	|-List<KeyValuePair<int, int>>.FindIndex
	|
	|-RVA: 0x824DFF0 Offset: 0x824DFF0 VA: 0x824DFF0
	|-List<KeyValuePair<int, object>>.FindIndex
	|
	|-RVA: 0x82528A0 Offset: 0x82528A0 VA: 0x82528A0
	|-List<KeyValuePair<int, uint>>.FindIndex
	|
	|-RVA: 0x8257198 Offset: 0x8257198 VA: 0x8257198
	|-List<KeyValuePair<long, object>>.FindIndex
	|
	|-RVA: 0x825BB3C Offset: 0x825BB3C VA: 0x825BB3C
	|-List<KeyValuePair<object, bool>>.FindIndex
	|
	|-RVA: 0x82604D4 Offset: 0x82604D4 VA: 0x82604D4
	|-List<KeyValuePair<object, int>>.FindIndex
	|
	|-RVA: 0x8264E6C Offset: 0x8264E6C VA: 0x8264E6C
	|-List<KeyValuePair<object, long>>.FindIndex
	|
	|-RVA: 0x8269804 Offset: 0x8269804 VA: 0x8269804
	|-List<KeyValuePair<object, object>>.FindIndex
	|
	|-RVA: 0x826E1B4 Offset: 0x826E1B4 VA: 0x826E1B4
	|-List<KeyValuePair<ResourceID, object>>.FindIndex
	|
	|-RVA: 0x8272B70 Offset: 0x8272B70 VA: 0x8272B70
	|-List<KeyValuePair<float, object>>.FindIndex
	|
	|-RVA: 0x8277420 Offset: 0x8277420 VA: 0x8277420
	|-List<KeyValuePair<uint, bool>>.FindIndex
	|
	|-RVA: 0x827BC0C Offset: 0x827BC0C VA: 0x827BC0C
	|-List<KeyValuePair<uint, int>>.FindIndex
	|
	|-RVA: 0x8280504 Offset: 0x8280504 VA: 0x8280504
	|-List<KeyValuePair<uint, object>>.FindIndex
	|
	|-RVA: 0x8284DB4 Offset: 0x8284DB4 VA: 0x8284DB4
	|-List<KeyValuePair<uint, uint>>.FindIndex
	|
	|-RVA: 0x8289778 Offset: 0x8289778 VA: 0x8289778
	|-List<KeyValuePair<Vector3, float>>.FindIndex
	|
	|-RVA: 0x828E38C Offset: 0x828E38C VA: 0x828E38C
	|-List<ValueTuple<object, object, float>>.FindIndex
	|
	|-RVA: 0x8292E2C Offset: 0x8292E2C VA: 0x8292E2C
	|-List<AnimatorClipInfo>.FindIndex
	|
	|-RVA: 0x829771C Offset: 0x829771C VA: 0x829771C
	|-List<AnimatorClipInfoEx>.FindIndex
	|
	|-RVA: 0x829C0CC Offset: 0x829C0CC VA: 0x829C0CC
	|-List<BoneWeight>.FindIndex
	|
	|-RVA: 0x82A0A48 Offset: 0x82A0A48 VA: 0x82A0A48
	|-List<bool>.FindIndex
	|
	|-RVA: 0x82A53C0 Offset: 0x82A53C0 VA: 0x82A53C0
	|-List<Bounds>.FindIndex
	|
	|-RVA: 0x82A9E4C Offset: 0x82A9E4C VA: 0x82A9E4C
	|-List<byte>.FindIndex
	|
	|-RVA: 0x82AE630 Offset: 0x82AE630 VA: 0x82AE630
	|-List<char>.FindIndex
	|
	|-RVA: 0x82B2FEC Offset: 0x82B2FEC VA: 0x82B2FEC
	|-List<Color>.FindIndex
	|
	|-RVA: 0x82B7A1C Offset: 0x82B7A1C VA: 0x82B7A1C
	|-List<Color32>.FindIndex
	|
	|-RVA: 0x82BC594 Offset: 0x82BC594 VA: 0x82BC594
	|-List<CombineInstance>.FindIndex
	|
	|-RVA: 0x82C13C0 Offset: 0x82C13C0 VA: 0x82C13C0
	|-List<ConstraintSource>.FindIndex
	|
	|-RVA: 0x82C5CB0 Offset: 0x82C5CB0 VA: 0x82C5CB0
	|-List<double>.FindIndex
	|
	|-RVA: 0x82CA6E8 Offset: 0x82CA6E8 VA: 0x82CA6E8
	|-List<EntityInfo>.FindIndex
	|
	|-RVA: 0x82CF278 Offset: 0x82CF278 VA: 0x82CF278
	|-List<FCoroutine>.FindIndex
	|
	|-RVA: 0x82D3C1C Offset: 0x82D3C1C VA: 0x82D3C1C
	|-List<Frame>.FindIndex
	|
	|-RVA: 0x82D8748 Offset: 0x82D8748 VA: 0x82D8748
	|-List<HMGPJFPFGNN>.FindIndex
	|
	|-RVA: 0x82DD1DC Offset: 0x82DD1DC VA: 0x82DD1DC
	|-List<short>.FindIndex
	|
	|-RVA: 0x82E19B0 Offset: 0x82E19B0 VA: 0x82E19B0
	|-List<int>.FindIndex
	|
	|-RVA: 0x82E6198 Offset: 0x82E6198 VA: 0x82E6198
	|-List<Int32Enum>.FindIndex
	|
	|-RVA: 0x82EA980 Offset: 0x82EA980 VA: 0x82EA980
	|-List<long>.FindIndex
	|
	|-RVA: 0x82EF164 Offset: 0x82EF164 VA: 0x82EF164
	|-List<IntPtr>.FindIndex
	|
	|-RVA: 0x82F3A0C Offset: 0x82F3A0C VA: 0x82F3A0C
	|-List<IntervalNode>.FindIndex
	|
	|-RVA: 0x82F844C Offset: 0x82F844C VA: 0x82F844C
	|-List<IntervalTreeNode>.FindIndex
	|
	|-RVA: 0x82FD074 Offset: 0x82FD074 VA: 0x82FD074
	|-List<Matrix4x4>.FindIndex
	|
	|-RVA: 0x8301B60 Offset: 0x8301B60 VA: 0x8301B60
	|-List<object>.FindIndex
	|
	|-RVA: 0x8306464 Offset: 0x8306464 VA: 0x8306464
	|-List<Playable>.FindIndex
	|
	|-RVA: 0x830ADFC Offset: 0x830ADFC VA: 0x830ADFC
	|-List<PlayableBinding>.FindIndex
	|
	|-RVA: 0x830F970 Offset: 0x830F970 VA: 0x830F970
	|-List<PropertyMetadata>.FindIndex
	|
	|-RVA: 0x8314600 Offset: 0x8314600 VA: 0x8314600
	|-List<PropertyMetadata>.FindIndex
	|
	|-RVA: 0x8319278 Offset: 0x8319278 VA: 0x8319278
	|-List<Quaternion>.FindIndex
	|
	|-RVA: 0x831DE60 Offset: 0x831DE60 VA: 0x831DE60
	|-List<RaycastHit>.FindIndex
	|
	|-RVA: 0x8322AC4 Offset: 0x8322AC4 VA: 0x8322AC4
	|-List<RaycastHit2D>.FindIndex
	|
	|-RVA: 0x8327754 Offset: 0x8327754 VA: 0x8327754
	|-List<Rect>.FindIndex
	|
	|-RVA: 0x832C184 Offset: 0x832C184 VA: 0x832C184
	|-List<ResourceID>.FindIndex
	|
	|-RVA: 0x8330980 Offset: 0x8330980 VA: 0x8330980
	|-List<sbyte>.FindIndex
	|
	|-RVA: 0x8335160 Offset: 0x8335160 VA: 0x8335160
	|-List<Scene>.FindIndex
	|
	|-RVA: 0x83399A0 Offset: 0x83399A0 VA: 0x83399A0
	|-List<float>.FindIndex
	|
	|-RVA: 0x833E59C Offset: 0x833E59C VA: 0x833E59C
	|-List<SphericalHarmonicsL2>.FindIndex
	|
	|-RVA: 0x8343478 Offset: 0x8343478 VA: 0x8343478
	|-List<SubMeshDescriptor>.FindIndex
	|
	|-RVA: 0x837B930 Offset: 0x837B930 VA: 0x837B930
	|-List<UGCBytecodeInstruction>.FindIndex
	|
	|-RVA: 0x8380758 Offset: 0x8380758 VA: 0x8380758
	|-List<UIVertex>.FindIndex
	|
	|-RVA: 0x838554C Offset: 0x838554C VA: 0x838554C
	|-List<UInt128>.FindIndex
	|
	|-RVA: 0x8389DE0 Offset: 0x8389DE0 VA: 0x8389DE0
	|-List<ushort>.FindIndex
	|
	|-RVA: 0x838E5C4 Offset: 0x838E5C4 VA: 0x838E5C4
	|-List<uint>.FindIndex
	|
	|-RVA: 0x8392DAC Offset: 0x8392DAC VA: 0x8392DAC
	|-List<UInt32Enum>.FindIndex
	|
	|-RVA: 0x8397594 Offset: 0x8397594 VA: 0x8397594
	|-List<ulong>.FindIndex
	|
	|-RVA: 0x839BE3C Offset: 0x839BE3C VA: 0x839BE3C
	|-List<Vector2>.FindIndex
	|
	|-RVA: 0x83A0734 Offset: 0x83A0734 VA: 0x83A0734
	|-List<Vector2Int>.FindIndex
	|
	|-RVA: 0x83A50D4 Offset: 0x83A50D4 VA: 0x83A50D4
	|-List<Vector3>.FindIndex
	|
	|-RVA: 0x83A9CBC Offset: 0x83A9CBC VA: 0x83A9CBC
	|-List<Vector4>.FindIndex
	|
	|-RVA: 0x83AE7A4 Offset: 0x83AE7A4 VA: 0x83AE7A4
	|-List<VertexAttributeDescriptor>.FindIndex
	|
	|-RVA: 0x83B3F94 Offset: 0x83B3F94 VA: 0x83B3F94
	|-List<__Il2CppFullySharedGenericType>.FindIndex
	|
	|-RVA: 0x83B9EFC Offset: 0x83B9EFC VA: 0x83B9EFC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindIndex
	|
	|-RVA: 0x83BEA0C Offset: 0x83BEA0C VA: 0x83BEA0C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindIndex
	|
	|-RVA: 0x83C367C Offset: 0x83C367C VA: 0x83C367C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindIndex
	|
	|-RVA: 0x83C80C0 Offset: 0x83C80C0 VA: 0x83C80C0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindIndex
	|
	|-RVA: 0x83CCC84 Offset: 0x83CCC84 VA: 0x83CCC84
	|-List<BeforeRenderHelper.OrderBlock>.FindIndex
	|
	|-RVA: 0x83D1628 Offset: 0x83D1628 VA: 0x83D1628
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindIndex
	|
	|-RVA: 0x83D5ECC Offset: 0x83D5ECC VA: 0x83D5ECC
	|-List<GrassSystem.GrassBufferInfo>.FindIndex
	|
	|-RVA: 0x83DA7B8 Offset: 0x83DA7B8 VA: 0x83DA7B8
	|-List<LightmapStorage.RendererInfo>.FindIndex
	|
	|-RVA: 0x83DF5B0 Offset: 0x83DF5B0 VA: 0x83DF5B0
	|-List<ParticleSystem.Particle>.FindIndex
	|
	|-RVA: 0x83E4600 Offset: 0x83E4600 VA: 0x83E4600
	|-List<Player.MHCOMBHKKMK>.FindIndex
	|
	|-RVA: 0x83E90B8 Offset: 0x83E90B8 VA: 0x83E90B8
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindIndex
	|
	|-RVA: 0x83ED8B8 Offset: 0x83ED8B8 VA: 0x83ED8B8
	|-List<RegexCharClass.SingleRange>.FindIndex
	|
	|-RVA: 0x83F2290 Offset: 0x83F2290 VA: 0x83F2290
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindIndex
	|
	|-RVA: 0x83F6F28 Offset: 0x83F6F28 VA: 0x83F6F28
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindIndex
	|
	|-RVA: 0x83FBA8C Offset: 0x83FBA8C VA: 0x83FBA8C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindIndex
	|
	|-RVA: 0x8400484 Offset: 0x8400484 VA: 0x8400484
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindIndex
	|
	|-RVA: 0x8404E08 Offset: 0x8404E08 VA: 0x8404E08
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindIndex
	|
	|-RVA: 0x84096F4 Offset: 0x84096F4 VA: 0x84096F4
	|-List<UIPanel.NativeDrawCallRange>.FindIndex
	|
	|-RVA: 0x840E268 Offset: 0x840E268 VA: 0x840E268
	|-List<UnitySynchronizationContext.WorkRequest>.FindIndex
	*/

	// RVA: -1 Offset: -1
	public T FindLast(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229638 Offset: 0x8229638 VA: 0x8229638
	|-List<ArraySegment<byte>>.FindLast
	|
	|-RVA: 0x822E0D4 Offset: 0x822E0D4 VA: 0x822E0D4
	|-List<IntervalTree.Entry<object>>.FindLast
	|
	|-RVA: 0x8232C5C Offset: 0x8232C5C VA: 0x8232C5C
	|-List<KeyValuePair<Bounds, object>>.FindLast
	|
	|-RVA: 0x82375D8 Offset: 0x82375D8 VA: 0x82375D8
	|-List<KeyValuePair<byte, uint>>.FindLast
	|
	|-RVA: 0x823BED4 Offset: 0x823BED4 VA: 0x823BED4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindLast
	|
	|-RVA: 0x8240850 Offset: 0x8240850 VA: 0x8240850
	|-List<KeyValuePair<int, bool>>.FindLast
	|
	|-RVA: 0x824503C Offset: 0x824503C VA: 0x824503C
	|-List<KeyValuePair<int, short>>.FindLast
	|
	|-RVA: 0x8249828 Offset: 0x8249828 VA: 0x8249828
	|-List<KeyValuePair<int, int>>.FindLast
	|
	|-RVA: 0x824E124 Offset: 0x824E124 VA: 0x824E124
	|-List<KeyValuePair<int, object>>.FindLast
	|
	|-RVA: 0x82529D0 Offset: 0x82529D0 VA: 0x82529D0
	|-List<KeyValuePair<int, uint>>.FindLast
	|
	|-RVA: 0x82572CC Offset: 0x82572CC VA: 0x82572CC
	|-List<KeyValuePair<long, object>>.FindLast
	|
	|-RVA: 0x825BC70 Offset: 0x825BC70 VA: 0x825BC70
	|-List<KeyValuePair<object, bool>>.FindLast
	|
	|-RVA: 0x8260608 Offset: 0x8260608 VA: 0x8260608
	|-List<KeyValuePair<object, int>>.FindLast
	|
	|-RVA: 0x8264FA0 Offset: 0x8264FA0 VA: 0x8264FA0
	|-List<KeyValuePair<object, long>>.FindLast
	|
	|-RVA: 0x8269938 Offset: 0x8269938 VA: 0x8269938
	|-List<KeyValuePair<object, object>>.FindLast
	|
	|-RVA: 0x826E2E8 Offset: 0x826E2E8 VA: 0x826E2E8
	|-List<KeyValuePair<ResourceID, object>>.FindLast
	|
	|-RVA: 0x8272CA4 Offset: 0x8272CA4 VA: 0x8272CA4
	|-List<KeyValuePair<float, object>>.FindLast
	|
	|-RVA: 0x8277550 Offset: 0x8277550 VA: 0x8277550
	|-List<KeyValuePair<uint, bool>>.FindLast
	|
	|-RVA: 0x827BD3C Offset: 0x827BD3C VA: 0x827BD3C
	|-List<KeyValuePair<uint, int>>.FindLast
	|
	|-RVA: 0x8280638 Offset: 0x8280638 VA: 0x8280638
	|-List<KeyValuePair<uint, object>>.FindLast
	|
	|-RVA: 0x8284EE4 Offset: 0x8284EE4 VA: 0x8284EE4
	|-List<KeyValuePair<uint, uint>>.FindLast
	|
	|-RVA: 0x82898C0 Offset: 0x82898C0 VA: 0x82898C0
	|-List<KeyValuePair<Vector3, float>>.FindLast
	|
	|-RVA: 0x828E4E0 Offset: 0x828E4E0 VA: 0x828E4E0
	|-List<ValueTuple<object, object, float>>.FindLast
	|
	|-RVA: 0x8292F5C Offset: 0x8292F5C VA: 0x8292F5C
	|-List<AnimatorClipInfo>.FindLast
	|
	|-RVA: 0x8297858 Offset: 0x8297858 VA: 0x8297858
	|-List<AnimatorClipInfoEx>.FindLast
	|
	|-RVA: 0x829C20C Offset: 0x829C20C VA: 0x829C20C
	|-List<BoneWeight>.FindLast
	|
	|-RVA: 0x82A0B74 Offset: 0x82A0B74 VA: 0x82A0B74
	|-List<bool>.FindLast
	|
	|-RVA: 0x82A5514 Offset: 0x82A5514 VA: 0x82A5514
	|-List<Bounds>.FindLast
	|
	|-RVA: 0x82A9F78 Offset: 0x82A9F78 VA: 0x82A9F78
	|-List<byte>.FindLast
	|
	|-RVA: 0x82AE760 Offset: 0x82AE760 VA: 0x82AE760
	|-List<char>.FindLast
	|
	|-RVA: 0x82B3134 Offset: 0x82B3134 VA: 0x82B3134
	|-List<Color>.FindLast
	|
	|-RVA: 0x82B7B4C Offset: 0x82B7B4C VA: 0x82B7B4C
	|-List<Color32>.FindLast
	|
	|-RVA: 0x82BC710 Offset: 0x82BC710 VA: 0x82BC710
	|-List<CombineInstance>.FindLast
	|
	|-RVA: 0x82C14F4 Offset: 0x82C14F4 VA: 0x82C14F4
	|-List<ConstraintSource>.FindLast
	|
	|-RVA: 0x82C5DE0 Offset: 0x82C5DE0 VA: 0x82C5DE0
	|-List<double>.FindLast
	|
	|-RVA: 0x82CA83C Offset: 0x82CA83C VA: 0x82CA83C
	|-List<EntityInfo>.FindLast
	|
	|-RVA: 0x82CF3AC Offset: 0x82CF3AC VA: 0x82CF3AC
	|-List<FCoroutine>.FindLast
	|
	|-RVA: 0x82D3D5C Offset: 0x82D3D5C VA: 0x82D3D5C
	|-List<Frame>.FindLast
	|
	|-RVA: 0x82D889C Offset: 0x82D889C VA: 0x82D889C
	|-List<HMGPJFPFGNN>.FindLast
	|
	|-RVA: 0x82DD30C Offset: 0x82DD30C VA: 0x82DD30C
	|-List<short>.FindLast
	|
	|-RVA: 0x82E1AE0 Offset: 0x82E1AE0 VA: 0x82E1AE0
	|-List<int>.FindLast
	|
	|-RVA: 0x82E62C8 Offset: 0x82E62C8 VA: 0x82E62C8
	|-List<Int32Enum>.FindLast
	|
	|-RVA: 0x82EAAB0 Offset: 0x82EAAB0 VA: 0x82EAAB0
	|-List<long>.FindLast
	|
	|-RVA: 0x82EF294 Offset: 0x82EF294 VA: 0x82EF294
	|-List<IntPtr>.FindLast
	|
	|-RVA: 0x82F3B40 Offset: 0x82F3B40 VA: 0x82F3B40
	|-List<IntervalNode>.FindLast
	|
	|-RVA: 0x82F85A0 Offset: 0x82F85A0 VA: 0x82F85A0
	|-List<IntervalTreeNode>.FindLast
	|
	|-RVA: 0x82FD1C4 Offset: 0x82FD1C4 VA: 0x82FD1C4
	|-List<Matrix4x4>.FindLast
	|
	|-RVA: 0x8301C90 Offset: 0x8301C90 VA: 0x8301C90
	|-List<object>.FindLast
	|
	|-RVA: 0x8306598 Offset: 0x8306598 VA: 0x8306598
	|-List<Playable>.FindLast
	|
	|-RVA: 0x830AF3C Offset: 0x830AF3C VA: 0x830AF3C
	|-List<PlayableBinding>.FindLast
	|
	|-RVA: 0x830FAC4 Offset: 0x830FAC4 VA: 0x830FAC4
	|-List<PropertyMetadata>.FindLast
	|
	|-RVA: 0x8314754 Offset: 0x8314754 VA: 0x8314754
	|-List<PropertyMetadata>.FindLast
	|
	|-RVA: 0x83193C0 Offset: 0x83193C0 VA: 0x83193C0
	|-List<Quaternion>.FindLast
	|
	|-RVA: 0x831DFB4 Offset: 0x831DFB4 VA: 0x831DFB4
	|-List<RaycastHit>.FindLast
	|
	|-RVA: 0x8322C18 Offset: 0x8322C18 VA: 0x8322C18
	|-List<RaycastHit2D>.FindLast
	|
	|-RVA: 0x832789C Offset: 0x832789C VA: 0x832789C
	|-List<Rect>.FindLast
	|
	|-RVA: 0x832C2B4 Offset: 0x832C2B4 VA: 0x832C2B4
	|-List<ResourceID>.FindLast
	|
	|-RVA: 0x8330AAC Offset: 0x8330AAC VA: 0x8330AAC
	|-List<sbyte>.FindLast
	|
	|-RVA: 0x8335290 Offset: 0x8335290 VA: 0x8335290
	|-List<Scene>.FindLast
	|
	|-RVA: 0x8339AD0 Offset: 0x8339AD0 VA: 0x8339AD0
	|-List<float>.FindLast
	|
	|-RVA: 0x833E718 Offset: 0x833E718 VA: 0x833E718
	|-List<SphericalHarmonicsL2>.FindLast
	|
	|-RVA: 0x83435CC Offset: 0x83435CC VA: 0x83435CC
	|-List<SubMeshDescriptor>.FindLast
	|
	|-RVA: 0x837BA84 Offset: 0x837BA84 VA: 0x837BA84
	|-List<UGCBytecodeInstruction>.FindLast
	|
	|-RVA: 0x83808D4 Offset: 0x83808D4 VA: 0x83808D4
	|-List<UIVertex>.FindLast
	|
	|-RVA: 0x8385680 Offset: 0x8385680 VA: 0x8385680
	|-List<UInt128>.FindLast
	|
	|-RVA: 0x8389F10 Offset: 0x8389F10 VA: 0x8389F10
	|-List<ushort>.FindLast
	|
	|-RVA: 0x838E6F4 Offset: 0x838E6F4 VA: 0x838E6F4
	|-List<uint>.FindLast
	|
	|-RVA: 0x8392EDC Offset: 0x8392EDC VA: 0x8392EDC
	|-List<UInt32Enum>.FindLast
	|
	|-RVA: 0x83976C4 Offset: 0x83976C4 VA: 0x83976C4
	|-List<ulong>.FindLast
	|
	|-RVA: 0x839BF70 Offset: 0x839BF70 VA: 0x839BF70
	|-List<Vector2>.FindLast
	|
	|-RVA: 0x83A0864 Offset: 0x83A0864 VA: 0x83A0864
	|-List<Vector2Int>.FindLast
	|
	|-RVA: 0x83A521C Offset: 0x83A521C VA: 0x83A521C
	|-List<Vector3>.FindLast
	|
	|-RVA: 0x83A9E04 Offset: 0x83A9E04 VA: 0x83A9E04
	|-List<Vector4>.FindLast
	|
	|-RVA: 0x83AE8D8 Offset: 0x83AE8D8 VA: 0x83AE8D8
	|-List<VertexAttributeDescriptor>.FindLast
	|
	|-RVA: 0x83B41C0 Offset: 0x83B41C0 VA: 0x83B41C0
	|-List<__Il2CppFullySharedGenericType>.FindLast
	|
	|-RVA: 0x83BA030 Offset: 0x83BA030 VA: 0x83BA030
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindLast
	|
	|-RVA: 0x83BEB64 Offset: 0x83BEB64 VA: 0x83BEB64
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindLast
	|
	|-RVA: 0x83C37B0 Offset: 0x83C37B0 VA: 0x83C37B0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindLast
	|
	|-RVA: 0x83C8214 Offset: 0x83C8214 VA: 0x83C8214
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindLast
	|
	|-RVA: 0x83CCDB8 Offset: 0x83CCDB8 VA: 0x83CCDB8
	|-List<BeforeRenderHelper.OrderBlock>.FindLast
	|
	|-RVA: 0x83D175C Offset: 0x83D175C VA: 0x83D175C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindLast
	|
	|-RVA: 0x83D5FFC Offset: 0x83D5FFC VA: 0x83D5FFC
	|-List<GrassSystem.GrassBufferInfo>.FindLast
	|
	|-RVA: 0x83DA8F8 Offset: 0x83DA8F8 VA: 0x83DA8F8
	|-List<LightmapStorage.RendererInfo>.FindLast
	|
	|-RVA: 0x83DF73C Offset: 0x83DF73C VA: 0x83DF73C
	|-List<ParticleSystem.Particle>.FindLast
	|
	|-RVA: 0x83E4754 Offset: 0x83E4754 VA: 0x83E4754
	|-List<Player.MHCOMBHKKMK>.FindLast
	|
	|-RVA: 0x83E91E8 Offset: 0x83E91E8 VA: 0x83E91E8
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindLast
	|
	|-RVA: 0x83ED9E8 Offset: 0x83ED9E8 VA: 0x83ED9E8
	|-List<RegexCharClass.SingleRange>.FindLast
	|
	|-RVA: 0x83F23E4 Offset: 0x83F23E4 VA: 0x83F23E4
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindLast
	|
	|-RVA: 0x83F707C Offset: 0x83F707C VA: 0x83F707C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindLast
	|
	|-RVA: 0x83FBBC0 Offset: 0x83FBBC0 VA: 0x83FBBC0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindLast
	|
	|-RVA: 0x84005C4 Offset: 0x84005C4 VA: 0x84005C4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindLast
	|
	|-RVA: 0x8404F38 Offset: 0x8404F38 VA: 0x8404F38
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindLast
	|
	|-RVA: 0x8409834 Offset: 0x8409834 VA: 0x8409834
	|-List<UIPanel.NativeDrawCallRange>.FindLast
	|
	|-RVA: 0x840E3BC Offset: 0x840E3BC VA: 0x840E3BC
	|-List<UnitySynchronizationContext.WorkRequest>.FindLast
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229754 Offset: 0x8229754 VA: 0x8229754
	|-List<ArraySegment<byte>>.FindLastIndex
	|
	|-RVA: 0x822E214 Offset: 0x822E214 VA: 0x822E214
	|-List<IntervalTree.Entry<object>>.FindLastIndex
	|
	|-RVA: 0x8232D7C Offset: 0x8232D7C VA: 0x8232D7C
	|-List<KeyValuePair<Bounds, object>>.FindLastIndex
	|
	|-RVA: 0x82376EC Offset: 0x82376EC VA: 0x82376EC
	|-List<KeyValuePair<byte, uint>>.FindLastIndex
	|
	|-RVA: 0x823BFF4 Offset: 0x823BFF4 VA: 0x823BFF4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindLastIndex
	|
	|-RVA: 0x8240964 Offset: 0x8240964 VA: 0x8240964
	|-List<KeyValuePair<int, bool>>.FindLastIndex
	|
	|-RVA: 0x8245150 Offset: 0x8245150 VA: 0x8245150
	|-List<KeyValuePair<int, short>>.FindLastIndex
	|
	|-RVA: 0x824993C Offset: 0x824993C VA: 0x824993C
	|-List<KeyValuePair<int, int>>.FindLastIndex
	|
	|-RVA: 0x824E240 Offset: 0x824E240 VA: 0x824E240
	|-List<KeyValuePair<int, object>>.FindLastIndex
	|
	|-RVA: 0x8252AE4 Offset: 0x8252AE4 VA: 0x8252AE4
	|-List<KeyValuePair<int, uint>>.FindLastIndex
	|
	|-RVA: 0x82573E8 Offset: 0x82573E8 VA: 0x82573E8
	|-List<KeyValuePair<long, object>>.FindLastIndex
	|
	|-RVA: 0x825BD8C Offset: 0x825BD8C VA: 0x825BD8C
	|-List<KeyValuePair<object, bool>>.FindLastIndex
	|
	|-RVA: 0x8260724 Offset: 0x8260724 VA: 0x8260724
	|-List<KeyValuePair<object, int>>.FindLastIndex
	|
	|-RVA: 0x82650BC Offset: 0x82650BC VA: 0x82650BC
	|-List<KeyValuePair<object, long>>.FindLastIndex
	|
	|-RVA: 0x8269A54 Offset: 0x8269A54 VA: 0x8269A54
	|-List<KeyValuePair<object, object>>.FindLastIndex
	|
	|-RVA: 0x826E404 Offset: 0x826E404 VA: 0x826E404
	|-List<KeyValuePair<ResourceID, object>>.FindLastIndex
	|
	|-RVA: 0x8272DC0 Offset: 0x8272DC0 VA: 0x8272DC0
	|-List<KeyValuePair<float, object>>.FindLastIndex
	|
	|-RVA: 0x8277664 Offset: 0x8277664 VA: 0x8277664
	|-List<KeyValuePair<uint, bool>>.FindLastIndex
	|
	|-RVA: 0x827BE50 Offset: 0x827BE50 VA: 0x827BE50
	|-List<KeyValuePair<uint, int>>.FindLastIndex
	|
	|-RVA: 0x8280754 Offset: 0x8280754 VA: 0x8280754
	|-List<KeyValuePair<uint, object>>.FindLastIndex
	|
	|-RVA: 0x8284FF8 Offset: 0x8284FF8 VA: 0x8284FF8
	|-List<KeyValuePair<uint, uint>>.FindLastIndex
	|
	|-RVA: 0x82899FC Offset: 0x82899FC VA: 0x82899FC
	|-List<KeyValuePair<Vector3, float>>.FindLastIndex
	|
	|-RVA: 0x828E620 Offset: 0x828E620 VA: 0x828E620
	|-List<ValueTuple<object, object, float>>.FindLastIndex
	|
	|-RVA: 0x8293070 Offset: 0x8293070 VA: 0x8293070
	|-List<AnimatorClipInfo>.FindLastIndex
	|
	|-RVA: 0x8297978 Offset: 0x8297978 VA: 0x8297978
	|-List<AnimatorClipInfoEx>.FindLastIndex
	|
	|-RVA: 0x829C32C Offset: 0x829C32C VA: 0x829C32C
	|-List<BoneWeight>.FindLastIndex
	|
	|-RVA: 0x82A0C78 Offset: 0x82A0C78 VA: 0x82A0C78
	|-List<bool>.FindLastIndex
	|
	|-RVA: 0x82A5654 Offset: 0x82A5654 VA: 0x82A5654
	|-List<Bounds>.FindLastIndex
	|
	|-RVA: 0x82AA08C Offset: 0x82AA08C VA: 0x82AA08C
	|-List<byte>.FindLastIndex
	|
	|-RVA: 0x82AE874 Offset: 0x82AE874 VA: 0x82AE874
	|-List<char>.FindLastIndex
	|
	|-RVA: 0x82B3270 Offset: 0x82B3270 VA: 0x82B3270
	|-List<Color>.FindLastIndex
	|
	|-RVA: 0x82B7C60 Offset: 0x82B7C60 VA: 0x82B7C60
	|-List<Color32>.FindLastIndex
	|
	|-RVA: 0x82BC894 Offset: 0x82BC894 VA: 0x82BC894
	|-List<CombineInstance>.FindLastIndex
	|
	|-RVA: 0x82C1610 Offset: 0x82C1610 VA: 0x82C1610
	|-List<ConstraintSource>.FindLastIndex
	|
	|-RVA: 0x82C5F10 Offset: 0x82C5F10 VA: 0x82C5F10
	|-List<double>.FindLastIndex
	|
	|-RVA: 0x82CA97C Offset: 0x82CA97C VA: 0x82CA97C
	|-List<EntityInfo>.FindLastIndex
	|
	|-RVA: 0x82CF4C8 Offset: 0x82CF4C8 VA: 0x82CF4C8
	|-List<FCoroutine>.FindLastIndex
	|
	|-RVA: 0x82D3E7C Offset: 0x82D3E7C VA: 0x82D3E7C
	|-List<Frame>.FindLastIndex
	|
	|-RVA: 0x82D89DC Offset: 0x82D89DC VA: 0x82D89DC
	|-List<HMGPJFPFGNN>.FindLastIndex
	|
	|-RVA: 0x82DD410 Offset: 0x82DD410 VA: 0x82DD410
	|-List<short>.FindLastIndex
	|
	|-RVA: 0x82E1BF4 Offset: 0x82E1BF4 VA: 0x82E1BF4
	|-List<int>.FindLastIndex
	|
	|-RVA: 0x82E63DC Offset: 0x82E63DC VA: 0x82E63DC
	|-List<Int32Enum>.FindLastIndex
	|
	|-RVA: 0x82EABC4 Offset: 0x82EABC4 VA: 0x82EABC4
	|-List<long>.FindLastIndex
	|
	|-RVA: 0x82EF3A8 Offset: 0x82EF3A8 VA: 0x82EF3A8
	|-List<IntPtr>.FindLastIndex
	|
	|-RVA: 0x82F3C5C Offset: 0x82F3C5C VA: 0x82F3C5C
	|-List<IntervalNode>.FindLastIndex
	|
	|-RVA: 0x82F86E0 Offset: 0x82F86E0 VA: 0x82F86E0
	|-List<IntervalTreeNode>.FindLastIndex
	|
	|-RVA: 0x82FD300 Offset: 0x82FD300 VA: 0x82FD300
	|-List<Matrix4x4>.FindLastIndex
	|
	|-RVA: 0x8301DA4 Offset: 0x8301DA4 VA: 0x8301DA4
	|-List<object>.FindLastIndex
	|
	|-RVA: 0x83066B4 Offset: 0x83066B4 VA: 0x83066B4
	|-List<Playable>.FindLastIndex
	|
	|-RVA: 0x830B05C Offset: 0x830B05C VA: 0x830B05C
	|-List<PlayableBinding>.FindLastIndex
	|
	|-RVA: 0x830FC04 Offset: 0x830FC04 VA: 0x830FC04
	|-List<PropertyMetadata>.FindLastIndex
	|
	|-RVA: 0x8314894 Offset: 0x8314894 VA: 0x8314894
	|-List<PropertyMetadata>.FindLastIndex
	|
	|-RVA: 0x83194FC Offset: 0x83194FC VA: 0x83194FC
	|-List<Quaternion>.FindLastIndex
	|
	|-RVA: 0x831E0F8 Offset: 0x831E0F8 VA: 0x831E0F8
	|-List<RaycastHit>.FindLastIndex
	|
	|-RVA: 0x8322D5C Offset: 0x8322D5C VA: 0x8322D5C
	|-List<RaycastHit2D>.FindLastIndex
	|
	|-RVA: 0x83279D8 Offset: 0x83279D8 VA: 0x83279D8
	|-List<Rect>.FindLastIndex
	|
	|-RVA: 0x832C3C8 Offset: 0x832C3C8 VA: 0x832C3C8
	|-List<ResourceID>.FindLastIndex
	|
	|-RVA: 0x8330BB0 Offset: 0x8330BB0 VA: 0x8330BB0
	|-List<sbyte>.FindLastIndex
	|
	|-RVA: 0x83353A4 Offset: 0x83353A4 VA: 0x83353A4
	|-List<Scene>.FindLastIndex
	|
	|-RVA: 0x8339C00 Offset: 0x8339C00 VA: 0x8339C00
	|-List<float>.FindLastIndex
	|
	|-RVA: 0x833E89C Offset: 0x833E89C VA: 0x833E89C
	|-List<SphericalHarmonicsL2>.FindLastIndex
	|
	|-RVA: 0x8343710 Offset: 0x8343710 VA: 0x8343710
	|-List<SubMeshDescriptor>.FindLastIndex
	|
	|-RVA: 0x837BBC4 Offset: 0x837BBC4 VA: 0x837BBC4
	|-List<UGCBytecodeInstruction>.FindLastIndex
	|
	|-RVA: 0x8380A58 Offset: 0x8380A58 VA: 0x8380A58
	|-List<UIVertex>.FindLastIndex
	|
	|-RVA: 0x838579C Offset: 0x838579C VA: 0x838579C
	|-List<UInt128>.FindLastIndex
	|
	|-RVA: 0x838A024 Offset: 0x838A024 VA: 0x838A024
	|-List<ushort>.FindLastIndex
	|
	|-RVA: 0x838E808 Offset: 0x838E808 VA: 0x838E808
	|-List<uint>.FindLastIndex
	|
	|-RVA: 0x8392FF0 Offset: 0x8392FF0 VA: 0x8392FF0
	|-List<UInt32Enum>.FindLastIndex
	|
	|-RVA: 0x83977D8 Offset: 0x83977D8 VA: 0x83977D8
	|-List<ulong>.FindLastIndex
	|
	|-RVA: 0x839C0AC Offset: 0x839C0AC VA: 0x839C0AC
	|-List<Vector2>.FindLastIndex
	|
	|-RVA: 0x83A0978 Offset: 0x83A0978 VA: 0x83A0978
	|-List<Vector2Int>.FindLastIndex
	|
	|-RVA: 0x83A535C Offset: 0x83A535C VA: 0x83A535C
	|-List<Vector3>.FindLastIndex
	|
	|-RVA: 0x83A9F40 Offset: 0x83A9F40 VA: 0x83A9F40
	|-List<Vector4>.FindLastIndex
	|
	|-RVA: 0x83AE9F4 Offset: 0x83AE9F4 VA: 0x83AE9F4
	|-List<VertexAttributeDescriptor>.FindLastIndex
	|
	|-RVA: 0x83B444C Offset: 0x83B444C VA: 0x83B444C
	|-List<__Il2CppFullySharedGenericType>.FindLastIndex
	|
	|-RVA: 0x83BA14C Offset: 0x83BA14C VA: 0x83BA14C
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindLastIndex
	|
	|-RVA: 0x83BECCC Offset: 0x83BECCC VA: 0x83BECCC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindLastIndex
	|
	|-RVA: 0x83C38CC Offset: 0x83C38CC VA: 0x83C38CC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindLastIndex
	|
	|-RVA: 0x83C8358 Offset: 0x83C8358 VA: 0x83C8358
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindLastIndex
	|
	|-RVA: 0x83CCED4 Offset: 0x83CCED4 VA: 0x83CCED4
	|-List<BeforeRenderHelper.OrderBlock>.FindLastIndex
	|
	|-RVA: 0x83D1878 Offset: 0x83D1878 VA: 0x83D1878
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindLastIndex
	|
	|-RVA: 0x83D6110 Offset: 0x83D6110 VA: 0x83D6110
	|-List<GrassSystem.GrassBufferInfo>.FindLastIndex
	|
	|-RVA: 0x83DAA18 Offset: 0x83DAA18 VA: 0x83DAA18
	|-List<LightmapStorage.RendererInfo>.FindLastIndex
	|
	|-RVA: 0x83DF8DC Offset: 0x83DF8DC VA: 0x83DF8DC
	|-List<ParticleSystem.Particle>.FindLastIndex
	|
	|-RVA: 0x83E4898 Offset: 0x83E4898 VA: 0x83E4898
	|-List<Player.MHCOMBHKKMK>.FindLastIndex
	|
	|-RVA: 0x83E92FC Offset: 0x83E92FC VA: 0x83E92FC
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindLastIndex
	|
	|-RVA: 0x83EDAF0 Offset: 0x83EDAF0 VA: 0x83EDAF0
	|-List<RegexCharClass.SingleRange>.FindLastIndex
	|
	|-RVA: 0x83F2524 Offset: 0x83F2524 VA: 0x83F2524
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindLastIndex
	|
	|-RVA: 0x83F71BC Offset: 0x83F71BC VA: 0x83F71BC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindLastIndex
	|
	|-RVA: 0x83FBCFC Offset: 0x83FBCFC VA: 0x83FBCFC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindLastIndex
	|
	|-RVA: 0x84006E4 Offset: 0x84006E4 VA: 0x84006E4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindLastIndex
	|
	|-RVA: 0x840504C Offset: 0x840504C VA: 0x840504C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindLastIndex
	|
	|-RVA: 0x8409954 Offset: 0x8409954 VA: 0x8409954
	|-List<UIPanel.NativeDrawCallRange>.FindLastIndex
	|
	|-RVA: 0x840E4FC Offset: 0x840E4FC VA: 0x840E4FC
	|-List<UnitySynchronizationContext.WorkRequest>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public int FindLastIndex(int startIndex, int count, Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82297B0 Offset: 0x82297B0 VA: 0x82297B0
	|-List<ArraySegment<byte>>.FindLastIndex
	|
	|-RVA: 0x822E270 Offset: 0x822E270 VA: 0x822E270
	|-List<IntervalTree.Entry<object>>.FindLastIndex
	|
	|-RVA: 0x8232DD8 Offset: 0x8232DD8 VA: 0x8232DD8
	|-List<KeyValuePair<Bounds, object>>.FindLastIndex
	|
	|-RVA: 0x8237748 Offset: 0x8237748 VA: 0x8237748
	|-List<KeyValuePair<byte, uint>>.FindLastIndex
	|
	|-RVA: 0x823C050 Offset: 0x823C050 VA: 0x823C050
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.FindLastIndex
	|
	|-RVA: 0x82409C0 Offset: 0x82409C0 VA: 0x82409C0
	|-List<KeyValuePair<int, bool>>.FindLastIndex
	|
	|-RVA: 0x82451AC Offset: 0x82451AC VA: 0x82451AC
	|-List<KeyValuePair<int, short>>.FindLastIndex
	|
	|-RVA: 0x8249998 Offset: 0x8249998 VA: 0x8249998
	|-List<KeyValuePair<int, int>>.FindLastIndex
	|
	|-RVA: 0x824E29C Offset: 0x824E29C VA: 0x824E29C
	|-List<KeyValuePair<int, object>>.FindLastIndex
	|
	|-RVA: 0x8252B40 Offset: 0x8252B40 VA: 0x8252B40
	|-List<KeyValuePair<int, uint>>.FindLastIndex
	|
	|-RVA: 0x8257444 Offset: 0x8257444 VA: 0x8257444
	|-List<KeyValuePair<long, object>>.FindLastIndex
	|
	|-RVA: 0x825BDE8 Offset: 0x825BDE8 VA: 0x825BDE8
	|-List<KeyValuePair<object, bool>>.FindLastIndex
	|
	|-RVA: 0x8260780 Offset: 0x8260780 VA: 0x8260780
	|-List<KeyValuePair<object, int>>.FindLastIndex
	|
	|-RVA: 0x8265118 Offset: 0x8265118 VA: 0x8265118
	|-List<KeyValuePair<object, long>>.FindLastIndex
	|
	|-RVA: 0x8269AB0 Offset: 0x8269AB0 VA: 0x8269AB0
	|-List<KeyValuePair<object, object>>.FindLastIndex
	|
	|-RVA: 0x826E460 Offset: 0x826E460 VA: 0x826E460
	|-List<KeyValuePair<ResourceID, object>>.FindLastIndex
	|
	|-RVA: 0x8272E1C Offset: 0x8272E1C VA: 0x8272E1C
	|-List<KeyValuePair<float, object>>.FindLastIndex
	|
	|-RVA: 0x82776C0 Offset: 0x82776C0 VA: 0x82776C0
	|-List<KeyValuePair<uint, bool>>.FindLastIndex
	|
	|-RVA: 0x827BEAC Offset: 0x827BEAC VA: 0x827BEAC
	|-List<KeyValuePair<uint, int>>.FindLastIndex
	|
	|-RVA: 0x82807B0 Offset: 0x82807B0 VA: 0x82807B0
	|-List<KeyValuePair<uint, object>>.FindLastIndex
	|
	|-RVA: 0x8285054 Offset: 0x8285054 VA: 0x8285054
	|-List<KeyValuePair<uint, uint>>.FindLastIndex
	|
	|-RVA: 0x8289A58 Offset: 0x8289A58 VA: 0x8289A58
	|-List<KeyValuePair<Vector3, float>>.FindLastIndex
	|
	|-RVA: 0x828E67C Offset: 0x828E67C VA: 0x828E67C
	|-List<ValueTuple<object, object, float>>.FindLastIndex
	|
	|-RVA: 0x82930CC Offset: 0x82930CC VA: 0x82930CC
	|-List<AnimatorClipInfo>.FindLastIndex
	|
	|-RVA: 0x82979D4 Offset: 0x82979D4 VA: 0x82979D4
	|-List<AnimatorClipInfoEx>.FindLastIndex
	|
	|-RVA: 0x829C388 Offset: 0x829C388 VA: 0x829C388
	|-List<BoneWeight>.FindLastIndex
	|
	|-RVA: 0x82A0CD4 Offset: 0x82A0CD4 VA: 0x82A0CD4
	|-List<bool>.FindLastIndex
	|
	|-RVA: 0x82A56B0 Offset: 0x82A56B0 VA: 0x82A56B0
	|-List<Bounds>.FindLastIndex
	|
	|-RVA: 0x82AA0E8 Offset: 0x82AA0E8 VA: 0x82AA0E8
	|-List<byte>.FindLastIndex
	|
	|-RVA: 0x82AE8D0 Offset: 0x82AE8D0 VA: 0x82AE8D0
	|-List<char>.FindLastIndex
	|
	|-RVA: 0x82B32CC Offset: 0x82B32CC VA: 0x82B32CC
	|-List<Color>.FindLastIndex
	|
	|-RVA: 0x82B7CBC Offset: 0x82B7CBC VA: 0x82B7CBC
	|-List<Color32>.FindLastIndex
	|
	|-RVA: 0x82BC8F0 Offset: 0x82BC8F0 VA: 0x82BC8F0
	|-List<CombineInstance>.FindLastIndex
	|
	|-RVA: 0x82C166C Offset: 0x82C166C VA: 0x82C166C
	|-List<ConstraintSource>.FindLastIndex
	|
	|-RVA: 0x82C5F6C Offset: 0x82C5F6C VA: 0x82C5F6C
	|-List<double>.FindLastIndex
	|
	|-RVA: 0x82CA9D8 Offset: 0x82CA9D8 VA: 0x82CA9D8
	|-List<EntityInfo>.FindLastIndex
	|
	|-RVA: 0x82CF524 Offset: 0x82CF524 VA: 0x82CF524
	|-List<FCoroutine>.FindLastIndex
	|
	|-RVA: 0x82D3ED8 Offset: 0x82D3ED8 VA: 0x82D3ED8
	|-List<Frame>.FindLastIndex
	|
	|-RVA: 0x82D8A38 Offset: 0x82D8A38 VA: 0x82D8A38
	|-List<HMGPJFPFGNN>.FindLastIndex
	|
	|-RVA: 0x82DD46C Offset: 0x82DD46C VA: 0x82DD46C
	|-List<short>.FindLastIndex
	|
	|-RVA: 0x82E1C50 Offset: 0x82E1C50 VA: 0x82E1C50
	|-List<int>.FindLastIndex
	|
	|-RVA: 0x82E6438 Offset: 0x82E6438 VA: 0x82E6438
	|-List<Int32Enum>.FindLastIndex
	|
	|-RVA: 0x82EAC20 Offset: 0x82EAC20 VA: 0x82EAC20
	|-List<long>.FindLastIndex
	|
	|-RVA: 0x82EF404 Offset: 0x82EF404 VA: 0x82EF404
	|-List<IntPtr>.FindLastIndex
	|
	|-RVA: 0x82F3CB8 Offset: 0x82F3CB8 VA: 0x82F3CB8
	|-List<IntervalNode>.FindLastIndex
	|
	|-RVA: 0x82F873C Offset: 0x82F873C VA: 0x82F873C
	|-List<IntervalTreeNode>.FindLastIndex
	|
	|-RVA: 0x82FD35C Offset: 0x82FD35C VA: 0x82FD35C
	|-List<Matrix4x4>.FindLastIndex
	|
	|-RVA: 0x8301E00 Offset: 0x8301E00 VA: 0x8301E00
	|-List<object>.FindLastIndex
	|
	|-RVA: 0x8306710 Offset: 0x8306710 VA: 0x8306710
	|-List<Playable>.FindLastIndex
	|
	|-RVA: 0x830B0B8 Offset: 0x830B0B8 VA: 0x830B0B8
	|-List<PlayableBinding>.FindLastIndex
	|
	|-RVA: 0x830FC60 Offset: 0x830FC60 VA: 0x830FC60
	|-List<PropertyMetadata>.FindLastIndex
	|
	|-RVA: 0x83148F0 Offset: 0x83148F0 VA: 0x83148F0
	|-List<PropertyMetadata>.FindLastIndex
	|
	|-RVA: 0x8319558 Offset: 0x8319558 VA: 0x8319558
	|-List<Quaternion>.FindLastIndex
	|
	|-RVA: 0x831E154 Offset: 0x831E154 VA: 0x831E154
	|-List<RaycastHit>.FindLastIndex
	|
	|-RVA: 0x8322DB8 Offset: 0x8322DB8 VA: 0x8322DB8
	|-List<RaycastHit2D>.FindLastIndex
	|
	|-RVA: 0x8327A34 Offset: 0x8327A34 VA: 0x8327A34
	|-List<Rect>.FindLastIndex
	|
	|-RVA: 0x832C424 Offset: 0x832C424 VA: 0x832C424
	|-List<ResourceID>.FindLastIndex
	|
	|-RVA: 0x8330C0C Offset: 0x8330C0C VA: 0x8330C0C
	|-List<sbyte>.FindLastIndex
	|
	|-RVA: 0x8335400 Offset: 0x8335400 VA: 0x8335400
	|-List<Scene>.FindLastIndex
	|
	|-RVA: 0x8339C5C Offset: 0x8339C5C VA: 0x8339C5C
	|-List<float>.FindLastIndex
	|
	|-RVA: 0x833E8F8 Offset: 0x833E8F8 VA: 0x833E8F8
	|-List<SphericalHarmonicsL2>.FindLastIndex
	|
	|-RVA: 0x834376C Offset: 0x834376C VA: 0x834376C
	|-List<SubMeshDescriptor>.FindLastIndex
	|
	|-RVA: 0x837BC20 Offset: 0x837BC20 VA: 0x837BC20
	|-List<UGCBytecodeInstruction>.FindLastIndex
	|
	|-RVA: 0x8380AB4 Offset: 0x8380AB4 VA: 0x8380AB4
	|-List<UIVertex>.FindLastIndex
	|
	|-RVA: 0x83857F8 Offset: 0x83857F8 VA: 0x83857F8
	|-List<UInt128>.FindLastIndex
	|
	|-RVA: 0x838A080 Offset: 0x838A080 VA: 0x838A080
	|-List<ushort>.FindLastIndex
	|
	|-RVA: 0x838E864 Offset: 0x838E864 VA: 0x838E864
	|-List<uint>.FindLastIndex
	|
	|-RVA: 0x839304C Offset: 0x839304C VA: 0x839304C
	|-List<UInt32Enum>.FindLastIndex
	|
	|-RVA: 0x8397834 Offset: 0x8397834 VA: 0x8397834
	|-List<ulong>.FindLastIndex
	|
	|-RVA: 0x839C108 Offset: 0x839C108 VA: 0x839C108
	|-List<Vector2>.FindLastIndex
	|
	|-RVA: 0x83A09D4 Offset: 0x83A09D4 VA: 0x83A09D4
	|-List<Vector2Int>.FindLastIndex
	|
	|-RVA: 0x83A53B8 Offset: 0x83A53B8 VA: 0x83A53B8
	|-List<Vector3>.FindLastIndex
	|
	|-RVA: 0x83A9F9C Offset: 0x83A9F9C VA: 0x83A9F9C
	|-List<Vector4>.FindLastIndex
	|
	|-RVA: 0x83AEA50 Offset: 0x83AEA50 VA: 0x83AEA50
	|-List<VertexAttributeDescriptor>.FindLastIndex
	|
	|-RVA: 0x83B44E4 Offset: 0x83B44E4 VA: 0x83B44E4
	|-List<__Il2CppFullySharedGenericType>.FindLastIndex
	|
	|-RVA: 0x83BA1A8 Offset: 0x83BA1A8 VA: 0x83BA1A8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.FindLastIndex
	|
	|-RVA: 0x83BED28 Offset: 0x83BED28 VA: 0x83BED28
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.FindLastIndex
	|
	|-RVA: 0x83C3928 Offset: 0x83C3928 VA: 0x83C3928
	|-List<AdminAbuseChatHistoryFeed.StableKey>.FindLastIndex
	|
	|-RVA: 0x83C83B4 Offset: 0x83C83B4 VA: 0x83C83B4
	|-List<AnimationOutputWeightProcessor.WeightInfo>.FindLastIndex
	|
	|-RVA: 0x83CCF30 Offset: 0x83CCF30 VA: 0x83CCF30
	|-List<BeforeRenderHelper.OrderBlock>.FindLastIndex
	|
	|-RVA: 0x83D18D4 Offset: 0x83D18D4 VA: 0x83D18D4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.FindLastIndex
	|
	|-RVA: 0x83D616C Offset: 0x83D616C VA: 0x83D616C
	|-List<GrassSystem.GrassBufferInfo>.FindLastIndex
	|
	|-RVA: 0x83DAA74 Offset: 0x83DAA74 VA: 0x83DAA74
	|-List<LightmapStorage.RendererInfo>.FindLastIndex
	|
	|-RVA: 0x83DF938 Offset: 0x83DF938 VA: 0x83DF938
	|-List<ParticleSystem.Particle>.FindLastIndex
	|
	|-RVA: 0x83E48F4 Offset: 0x83E48F4 VA: 0x83E48F4
	|-List<Player.MHCOMBHKKMK>.FindLastIndex
	|
	|-RVA: 0x83E9358 Offset: 0x83E9358 VA: 0x83E9358
	|-List<PlayerAudioComponent.LACMABJNPLK>.FindLastIndex
	|
	|-RVA: 0x83EDB4C Offset: 0x83EDB4C VA: 0x83EDB4C
	|-List<RegexCharClass.SingleRange>.FindLastIndex
	|
	|-RVA: 0x83F2580 Offset: 0x83F2580 VA: 0x83F2580
	|-List<TimeNotificationBehaviour.NotificationEntry>.FindLastIndex
	|
	|-RVA: 0x83F7218 Offset: 0x83F7218 VA: 0x83F7218
	|-List<UGCAssetProviderStore.IndexFileCandidate>.FindLastIndex
	|
	|-RVA: 0x83FBD58 Offset: 0x83FBD58 VA: 0x83FBD58
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.FindLastIndex
	|
	|-RVA: 0x8400740 Offset: 0x8400740 VA: 0x8400740
	|-List<UIInGameScene.ItemMarkOverlapEntry>.FindLastIndex
	|
	|-RVA: 0x84050A8 Offset: 0x84050A8 VA: 0x84050A8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.FindLastIndex
	|
	|-RVA: 0x84099B0 Offset: 0x84099B0 VA: 0x84099B0
	|-List<UIPanel.NativeDrawCallRange>.FindLastIndex
	|
	|-RVA: 0x840E558 Offset: 0x840E558 VA: 0x840E558
	|-List<UnitySynchronizationContext.WorkRequest>.FindLastIndex
	*/

	// RVA: -1 Offset: -1
	public void ForEach(Action<T> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x82298F8 Offset: 0x82298F8 VA: 0x82298F8
	|-List<ArraySegment<byte>>.ForEach
	|
	|-RVA: 0x822E3D8 Offset: 0x822E3D8 VA: 0x822E3D8
	|-List<IntervalTree.Entry<object>>.ForEach
	|
	|-RVA: 0x8232F2C Offset: 0x8232F2C VA: 0x8232F2C
	|-List<KeyValuePair<Bounds, object>>.ForEach
	|
	|-RVA: 0x823787C Offset: 0x823787C VA: 0x823787C
	|-List<KeyValuePair<byte, uint>>.ForEach
	|
	|-RVA: 0x823C1A4 Offset: 0x823C1A4 VA: 0x823C1A4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.ForEach
	|
	|-RVA: 0x8240AF4 Offset: 0x8240AF4 VA: 0x8240AF4
	|-List<KeyValuePair<int, bool>>.ForEach
	|
	|-RVA: 0x82452E0 Offset: 0x82452E0 VA: 0x82452E0
	|-List<KeyValuePair<int, short>>.ForEach
	|
	|-RVA: 0x8249ACC Offset: 0x8249ACC VA: 0x8249ACC
	|-List<KeyValuePair<int, int>>.ForEach
	|
	|-RVA: 0x824E3E4 Offset: 0x824E3E4 VA: 0x824E3E4
	|-List<KeyValuePair<int, object>>.ForEach
	|
	|-RVA: 0x8252C74 Offset: 0x8252C74 VA: 0x8252C74
	|-List<KeyValuePair<int, uint>>.ForEach
	|
	|-RVA: 0x825758C Offset: 0x825758C VA: 0x825758C
	|-List<KeyValuePair<long, object>>.ForEach
	|
	|-RVA: 0x825BF30 Offset: 0x825BF30 VA: 0x825BF30
	|-List<KeyValuePair<object, bool>>.ForEach
	|
	|-RVA: 0x82608C8 Offset: 0x82608C8 VA: 0x82608C8
	|-List<KeyValuePair<object, int>>.ForEach
	|
	|-RVA: 0x8265260 Offset: 0x8265260 VA: 0x8265260
	|-List<KeyValuePair<object, long>>.ForEach
	|
	|-RVA: 0x8269BF8 Offset: 0x8269BF8 VA: 0x8269BF8
	|-List<KeyValuePair<object, object>>.ForEach
	|
	|-RVA: 0x826E5A8 Offset: 0x826E5A8 VA: 0x826E5A8
	|-List<KeyValuePair<ResourceID, object>>.ForEach
	|
	|-RVA: 0x8272F64 Offset: 0x8272F64 VA: 0x8272F64
	|-List<KeyValuePair<float, object>>.ForEach
	|
	|-RVA: 0x82777F4 Offset: 0x82777F4 VA: 0x82777F4
	|-List<KeyValuePair<uint, bool>>.ForEach
	|
	|-RVA: 0x827BFE0 Offset: 0x827BFE0 VA: 0x827BFE0
	|-List<KeyValuePair<uint, int>>.ForEach
	|
	|-RVA: 0x82808F8 Offset: 0x82808F8 VA: 0x82808F8
	|-List<KeyValuePair<uint, object>>.ForEach
	|
	|-RVA: 0x8285188 Offset: 0x8285188 VA: 0x8285188
	|-List<KeyValuePair<uint, uint>>.ForEach
	|
	|-RVA: 0x8289BB4 Offset: 0x8289BB4 VA: 0x8289BB4
	|-List<KeyValuePair<Vector3, float>>.ForEach
	|
	|-RVA: 0x828E7E4 Offset: 0x828E7E4 VA: 0x828E7E4
	|-List<ValueTuple<object, object, float>>.ForEach
	|
	|-RVA: 0x8293200 Offset: 0x8293200 VA: 0x8293200
	|-List<AnimatorClipInfo>.ForEach
	|
	|-RVA: 0x8297B24 Offset: 0x8297B24 VA: 0x8297B24
	|-List<AnimatorClipInfoEx>.ForEach
	|
	|-RVA: 0x829C4DC Offset: 0x829C4DC VA: 0x829C4DC
	|-List<BoneWeight>.ForEach
	|
	|-RVA: 0x82A0E08 Offset: 0x82A0E08 VA: 0x82A0E08
	|-List<bool>.ForEach
	|
	|-RVA: 0x82A5818 Offset: 0x82A5818 VA: 0x82A5818
	|-List<Bounds>.ForEach
	|
	|-RVA: 0x82AA21C Offset: 0x82AA21C VA: 0x82AA21C
	|-List<byte>.ForEach
	|
	|-RVA: 0x82AEA04 Offset: 0x82AEA04 VA: 0x82AEA04
	|-List<char>.ForEach
	|
	|-RVA: 0x82B3428 Offset: 0x82B3428 VA: 0x82B3428
	|-List<Color>.ForEach
	|
	|-RVA: 0x82B7DF0 Offset: 0x82B7DF0 VA: 0x82B7DF0
	|-List<Color32>.ForEach
	|
	|-RVA: 0x82BCA80 Offset: 0x82BCA80 VA: 0x82BCA80
	|-List<CombineInstance>.ForEach
	|
	|-RVA: 0x82C17B4 Offset: 0x82C17B4 VA: 0x82C17B4
	|-List<ConstraintSource>.ForEach
	|
	|-RVA: 0x82C60A8 Offset: 0x82C60A8 VA: 0x82C60A8
	|-List<double>.ForEach
	|
	|-RVA: 0x82CAB40 Offset: 0x82CAB40 VA: 0x82CAB40
	|-List<EntityInfo>.ForEach
	|
	|-RVA: 0x82CF66C Offset: 0x82CF66C VA: 0x82CF66C
	|-List<FCoroutine>.ForEach
	|
	|-RVA: 0x82D402C Offset: 0x82D402C VA: 0x82D402C
	|-List<Frame>.ForEach
	|
	|-RVA: 0x82D8BA0 Offset: 0x82D8BA0 VA: 0x82D8BA0
	|-List<HMGPJFPFGNN>.ForEach
	|
	|-RVA: 0x82DD5A0 Offset: 0x82DD5A0 VA: 0x82DD5A0
	|-List<short>.ForEach
	|
	|-RVA: 0x82E1D84 Offset: 0x82E1D84 VA: 0x82E1D84
	|-List<int>.ForEach
	|
	|-RVA: 0x82E656C Offset: 0x82E656C VA: 0x82E656C
	|-List<Int32Enum>.ForEach
	|
	|-RVA: 0x82EAD54 Offset: 0x82EAD54 VA: 0x82EAD54
	|-List<long>.ForEach
	|
	|-RVA: 0x82EF538 Offset: 0x82EF538 VA: 0x82EF538
	|-List<IntPtr>.ForEach
	|
	|-RVA: 0x82F3E00 Offset: 0x82F3E00 VA: 0x82F3E00
	|-List<IntervalNode>.ForEach
	|
	|-RVA: 0x82F88A4 Offset: 0x82F88A4 VA: 0x82F88A4
	|-List<IntervalTreeNode>.ForEach
	|
	|-RVA: 0x82FD4C0 Offset: 0x82FD4C0 VA: 0x82FD4C0
	|-List<Matrix4x4>.ForEach
	|
	|-RVA: 0x8301F34 Offset: 0x8301F34 VA: 0x8301F34
	|-List<object>.ForEach
	|
	|-RVA: 0x8306858 Offset: 0x8306858 VA: 0x8306858
	|-List<Playable>.ForEach
	|
	|-RVA: 0x830B20C Offset: 0x830B20C VA: 0x830B20C
	|-List<PlayableBinding>.ForEach
	|
	|-RVA: 0x830FDC8 Offset: 0x830FDC8 VA: 0x830FDC8
	|-List<PropertyMetadata>.ForEach
	|
	|-RVA: 0x8314A58 Offset: 0x8314A58 VA: 0x8314A58
	|-List<PropertyMetadata>.ForEach
	|
	|-RVA: 0x83196B4 Offset: 0x83196B4 VA: 0x83196B4
	|-List<Quaternion>.ForEach
	|
	|-RVA: 0x831E2BC Offset: 0x831E2BC VA: 0x831E2BC
	|-List<RaycastHit>.ForEach
	|
	|-RVA: 0x8322F20 Offset: 0x8322F20 VA: 0x8322F20
	|-List<RaycastHit2D>.ForEach
	|
	|-RVA: 0x8327B90 Offset: 0x8327B90 VA: 0x8327B90
	|-List<Rect>.ForEach
	|
	|-RVA: 0x832C558 Offset: 0x832C558 VA: 0x832C558
	|-List<ResourceID>.ForEach
	|
	|-RVA: 0x8330D40 Offset: 0x8330D40 VA: 0x8330D40
	|-List<sbyte>.ForEach
	|
	|-RVA: 0x8335534 Offset: 0x8335534 VA: 0x8335534
	|-List<Scene>.ForEach
	|
	|-RVA: 0x8339D98 Offset: 0x8339D98 VA: 0x8339D98
	|-List<float>.ForEach
	|
	|-RVA: 0x833EA88 Offset: 0x833EA88 VA: 0x833EA88
	|-List<SphericalHarmonicsL2>.ForEach
	|
	|-RVA: 0x83438D4 Offset: 0x83438D4 VA: 0x83438D4
	|-List<SubMeshDescriptor>.ForEach
	|
	|-RVA: 0x837BD88 Offset: 0x837BD88 VA: 0x837BD88
	|-List<UGCBytecodeInstruction>.ForEach
	|
	|-RVA: 0x8380C44 Offset: 0x8380C44 VA: 0x8380C44
	|-List<UIVertex>.ForEach
	|
	|-RVA: 0x8385940 Offset: 0x8385940 VA: 0x8385940
	|-List<UInt128>.ForEach
	|
	|-RVA: 0x838A1B4 Offset: 0x838A1B4 VA: 0x838A1B4
	|-List<ushort>.ForEach
	|
	|-RVA: 0x838E998 Offset: 0x838E998 VA: 0x838E998
	|-List<uint>.ForEach
	|
	|-RVA: 0x8393180 Offset: 0x8393180 VA: 0x8393180
	|-List<UInt32Enum>.ForEach
	|
	|-RVA: 0x8397968 Offset: 0x8397968 VA: 0x8397968
	|-List<ulong>.ForEach
	|
	|-RVA: 0x839C250 Offset: 0x839C250 VA: 0x839C250
	|-List<Vector2>.ForEach
	|
	|-RVA: 0x83A0B08 Offset: 0x83A0B08 VA: 0x83A0B08
	|-List<Vector2Int>.ForEach
	|
	|-RVA: 0x83A5514 Offset: 0x83A5514 VA: 0x83A5514
	|-List<Vector3>.ForEach
	|
	|-RVA: 0x83AA0F8 Offset: 0x83AA0F8 VA: 0x83AA0F8
	|-List<Vector4>.ForEach
	|
	|-RVA: 0x83AEB98 Offset: 0x83AEB98 VA: 0x83AEB98
	|-List<VertexAttributeDescriptor>.ForEach
	|
	|-RVA: 0x83B472C Offset: 0x83B472C VA: 0x83B472C
	|-List<__Il2CppFullySharedGenericType>.ForEach
	|
	|-RVA: 0x83BA2F0 Offset: 0x83BA2F0 VA: 0x83BA2F0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.ForEach
	|
	|-RVA: 0x83BEE94 Offset: 0x83BEE94 VA: 0x83BEE94
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.ForEach
	|
	|-RVA: 0x83C3A70 Offset: 0x83C3A70 VA: 0x83C3A70
	|-List<AdminAbuseChatHistoryFeed.StableKey>.ForEach
	|
	|-RVA: 0x83C851C Offset: 0x83C851C VA: 0x83C851C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.ForEach
	|
	|-RVA: 0x83CD078 Offset: 0x83CD078 VA: 0x83CD078
	|-List<BeforeRenderHelper.OrderBlock>.ForEach
	|
	|-RVA: 0x83D1A1C Offset: 0x83D1A1C VA: 0x83D1A1C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.ForEach
	|
	|-RVA: 0x83D62A0 Offset: 0x83D62A0 VA: 0x83D62A0
	|-List<GrassSystem.GrassBufferInfo>.ForEach
	|
	|-RVA: 0x83DABC8 Offset: 0x83DABC8 VA: 0x83DABC8
	|-List<LightmapStorage.RendererInfo>.ForEach
	|
	|-RVA: 0x83DFAD8 Offset: 0x83DFAD8 VA: 0x83DFAD8
	|-List<ParticleSystem.Particle>.ForEach
	|
	|-RVA: 0x83E4A5C Offset: 0x83E4A5C VA: 0x83E4A5C
	|-List<Player.MHCOMBHKKMK>.ForEach
	|
	|-RVA: 0x83E948C Offset: 0x83E948C VA: 0x83E948C
	|-List<PlayerAudioComponent.LACMABJNPLK>.ForEach
	|
	|-RVA: 0x83EDC80 Offset: 0x83EDC80 VA: 0x83EDC80
	|-List<RegexCharClass.SingleRange>.ForEach
	|
	|-RVA: 0x83F26E8 Offset: 0x83F26E8 VA: 0x83F26E8
	|-List<TimeNotificationBehaviour.NotificationEntry>.ForEach
	|
	|-RVA: 0x83F7380 Offset: 0x83F7380 VA: 0x83F7380
	|-List<UGCAssetProviderStore.IndexFileCandidate>.ForEach
	|
	|-RVA: 0x83FBEA0 Offset: 0x83FBEA0 VA: 0x83FBEA0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.ForEach
	|
	|-RVA: 0x8400894 Offset: 0x8400894 VA: 0x8400894
	|-List<UIInGameScene.ItemMarkOverlapEntry>.ForEach
	|
	|-RVA: 0x84051DC Offset: 0x84051DC VA: 0x84051DC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.ForEach
	|
	|-RVA: 0x8409B04 Offset: 0x8409B04 VA: 0x8409B04
	|-List<UIPanel.NativeDrawCallRange>.ForEach
	|
	|-RVA: 0x840E6C0 Offset: 0x840E6C0 VA: 0x840E6C0
	|-List<UnitySynchronizationContext.WorkRequest>.ForEach
	*/

	// RVA: -1 Offset: -1
	public List.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229A18 Offset: 0x8229A18 VA: 0x8229A18
	|-List<ArraySegment<byte>>.GetEnumerator
	|
	|-RVA: 0x822E514 Offset: 0x822E514 VA: 0x822E514
	|-List<IntervalTree.Entry<object>>.GetEnumerator
	|
	|-RVA: 0x8233058 Offset: 0x8233058 VA: 0x8233058
	|-List<KeyValuePair<Bounds, object>>.GetEnumerator
	|
	|-RVA: 0x8237984 Offset: 0x8237984 VA: 0x8237984
	|-List<KeyValuePair<byte, uint>>.GetEnumerator
	|
	|-RVA: 0x823C2D0 Offset: 0x823C2D0 VA: 0x823C2D0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.GetEnumerator
	|
	|-RVA: 0x8240BFC Offset: 0x8240BFC VA: 0x8240BFC
	|-List<KeyValuePair<int, bool>>.GetEnumerator
	|
	|-RVA: 0x82453E8 Offset: 0x82453E8 VA: 0x82453E8
	|-List<KeyValuePair<int, short>>.GetEnumerator
	|
	|-RVA: 0x8249BD4 Offset: 0x8249BD4 VA: 0x8249BD4
	|-List<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x824E504 Offset: 0x824E504 VA: 0x824E504
	|-List<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x8252D7C Offset: 0x8252D7C VA: 0x8252D7C
	|-List<KeyValuePair<int, uint>>.GetEnumerator
	|
	|-RVA: 0x82576AC Offset: 0x82576AC VA: 0x82576AC
	|-List<KeyValuePair<long, object>>.GetEnumerator
	|
	|-RVA: 0x825C050 Offset: 0x825C050 VA: 0x825C050
	|-List<KeyValuePair<object, bool>>.GetEnumerator
	|
	|-RVA: 0x82609E8 Offset: 0x82609E8 VA: 0x82609E8
	|-List<KeyValuePair<object, int>>.GetEnumerator
	|
	|-RVA: 0x8265380 Offset: 0x8265380 VA: 0x8265380
	|-List<KeyValuePair<object, long>>.GetEnumerator
	|
	|-RVA: 0x8269D18 Offset: 0x8269D18 VA: 0x8269D18
	|-List<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x826E6C8 Offset: 0x826E6C8 VA: 0x826E6C8
	|-List<KeyValuePair<ResourceID, object>>.GetEnumerator
	|
	|-RVA: 0x8273084 Offset: 0x8273084 VA: 0x8273084
	|-List<KeyValuePair<float, object>>.GetEnumerator
	|
	|-RVA: 0x82778FC Offset: 0x82778FC VA: 0x82778FC
	|-List<KeyValuePair<uint, bool>>.GetEnumerator
	|
	|-RVA: 0x827C0E8 Offset: 0x827C0E8 VA: 0x827C0E8
	|-List<KeyValuePair<uint, int>>.GetEnumerator
	|
	|-RVA: 0x8280A18 Offset: 0x8280A18 VA: 0x8280A18
	|-List<KeyValuePair<uint, object>>.GetEnumerator
	|
	|-RVA: 0x8285290 Offset: 0x8285290 VA: 0x8285290
	|-List<KeyValuePair<uint, uint>>.GetEnumerator
	|
	|-RVA: 0x8289CEC Offset: 0x8289CEC VA: 0x8289CEC
	|-List<KeyValuePair<Vector3, float>>.GetEnumerator
	|
	|-RVA: 0x828E920 Offset: 0x828E920 VA: 0x828E920
	|-List<ValueTuple<object, object, float>>.GetEnumerator
	|
	|-RVA: 0x8293308 Offset: 0x8293308 VA: 0x8293308
	|-List<AnimatorClipInfo>.GetEnumerator
	|
	|-RVA: 0x8297C48 Offset: 0x8297C48 VA: 0x8297C48
	|-List<AnimatorClipInfoEx>.GetEnumerator
	|
	|-RVA: 0x829C608 Offset: 0x829C608 VA: 0x829C608
	|-List<BoneWeight>.GetEnumerator
	|
	|-RVA: 0x82A0F10 Offset: 0x82A0F10 VA: 0x82A0F10
	|-List<bool>.GetEnumerator
	|
	|-RVA: 0x82A5954 Offset: 0x82A5954 VA: 0x82A5954
	|-List<Bounds>.GetEnumerator
	|
	|-RVA: 0x82AA324 Offset: 0x82AA324 VA: 0x82AA324
	|-List<byte>.GetEnumerator
	|
	|-RVA: 0x82AEB0C Offset: 0x82AEB0C VA: 0x82AEB0C
	|-List<char>.GetEnumerator
	|
	|-RVA: 0x82B3560 Offset: 0x82B3560 VA: 0x82B3560
	|-List<Color>.GetEnumerator
	|
	|-RVA: 0x82B7EF8 Offset: 0x82B7EF8 VA: 0x82B7EF8
	|-List<Color32>.GetEnumerator
	|
	|-RVA: 0x82BCBCC Offset: 0x82BCBCC VA: 0x82BCBCC
	|-List<CombineInstance>.GetEnumerator
	|
	|-RVA: 0x82C18D4 Offset: 0x82C18D4 VA: 0x82C18D4
	|-List<ConstraintSource>.GetEnumerator
	|
	|-RVA: 0x82C61BC Offset: 0x82C61BC VA: 0x82C61BC
	|-List<double>.GetEnumerator
	|
	|-RVA: 0x82CAC7C Offset: 0x82CAC7C VA: 0x82CAC7C
	|-List<EntityInfo>.GetEnumerator
	|
	|-RVA: 0x82CF78C Offset: 0x82CF78C VA: 0x82CF78C
	|-List<FCoroutine>.GetEnumerator
	|
	|-RVA: 0x82D4158 Offset: 0x82D4158 VA: 0x82D4158
	|-List<Frame>.GetEnumerator
	|
	|-RVA: 0x82D8CDC Offset: 0x82D8CDC VA: 0x82D8CDC
	|-List<HMGPJFPFGNN>.GetEnumerator
	|
	|-RVA: 0x82DD6A8 Offset: 0x82DD6A8 VA: 0x82DD6A8
	|-List<short>.GetEnumerator
	|
	|-RVA: 0x82E1E8C Offset: 0x82E1E8C VA: 0x82E1E8C
	|-List<int>.GetEnumerator
	|
	|-RVA: 0x82E6674 Offset: 0x82E6674 VA: 0x82E6674
	|-List<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x82EAE5C Offset: 0x82EAE5C VA: 0x82EAE5C
	|-List<long>.GetEnumerator
	|
	|-RVA: 0x82EF640 Offset: 0x82EF640 VA: 0x82EF640
	|-List<IntPtr>.GetEnumerator
	|
	|-RVA: 0x82F3F20 Offset: 0x82F3F20 VA: 0x82F3F20
	|-List<IntervalNode>.GetEnumerator
	|
	|-RVA: 0x82F89E0 Offset: 0x82F89E0 VA: 0x82F89E0
	|-List<IntervalTreeNode>.GetEnumerator
	|
	|-RVA: 0x82FD5FC Offset: 0x82FD5FC VA: 0x82FD5FC
	|-List<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x830203C Offset: 0x830203C VA: 0x830203C
	|-List<object>.GetEnumerator
	|
	|-RVA: 0x8306978 Offset: 0x8306978 VA: 0x8306978
	|-List<Playable>.GetEnumerator
	|
	|-RVA: 0x830B338 Offset: 0x830B338 VA: 0x830B338
	|-List<PlayableBinding>.GetEnumerator
	|
	|-RVA: 0x830FF04 Offset: 0x830FF04 VA: 0x830FF04
	|-List<PropertyMetadata>.GetEnumerator
	|
	|-RVA: 0x8314B94 Offset: 0x8314B94 VA: 0x8314B94
	|-List<PropertyMetadata>.GetEnumerator
	|
	|-RVA: 0x83197EC Offset: 0x83197EC VA: 0x83197EC
	|-List<Quaternion>.GetEnumerator
	|
	|-RVA: 0x831E3F8 Offset: 0x831E3F8 VA: 0x831E3F8
	|-List<RaycastHit>.GetEnumerator
	|
	|-RVA: 0x832305C Offset: 0x832305C VA: 0x832305C
	|-List<RaycastHit2D>.GetEnumerator
	|
	|-RVA: 0x8327CC8 Offset: 0x8327CC8 VA: 0x8327CC8
	|-List<Rect>.GetEnumerator
	|
	|-RVA: 0x832C660 Offset: 0x832C660 VA: 0x832C660
	|-List<ResourceID>.GetEnumerator
	|
	|-RVA: 0x8330E48 Offset: 0x8330E48 VA: 0x8330E48
	|-List<sbyte>.GetEnumerator
	|
	|-RVA: 0x833563C Offset: 0x833563C VA: 0x833563C
	|-List<Scene>.GetEnumerator
	|
	|-RVA: 0x8339EAC Offset: 0x8339EAC VA: 0x8339EAC
	|-List<float>.GetEnumerator
	|
	|-RVA: 0x833EBD4 Offset: 0x833EBD4 VA: 0x833EBD4
	|-List<SphericalHarmonicsL2>.GetEnumerator
	|
	|-RVA: 0x8343A10 Offset: 0x8343A10 VA: 0x8343A10
	|-List<SubMeshDescriptor>.GetEnumerator
	|
	|-RVA: 0x837BEC4 Offset: 0x837BEC4 VA: 0x837BEC4
	|-List<UGCBytecodeInstruction>.GetEnumerator
	|
	|-RVA: 0x8380D90 Offset: 0x8380D90 VA: 0x8380D90
	|-List<UIVertex>.GetEnumerator
	|
	|-RVA: 0x8385A60 Offset: 0x8385A60 VA: 0x8385A60
	|-List<UInt128>.GetEnumerator
	|
	|-RVA: 0x838A2BC Offset: 0x838A2BC VA: 0x838A2BC
	|-List<ushort>.GetEnumerator
	|
	|-RVA: 0x838EAA0 Offset: 0x838EAA0 VA: 0x838EAA0
	|-List<uint>.GetEnumerator
	|
	|-RVA: 0x8393288 Offset: 0x8393288 VA: 0x8393288
	|-List<UInt32Enum>.GetEnumerator
	|
	|-RVA: 0x8397A70 Offset: 0x8397A70 VA: 0x8397A70
	|-List<ulong>.GetEnumerator
	|
	|-RVA: 0x839C370 Offset: 0x839C370 VA: 0x839C370
	|-List<Vector2>.GetEnumerator
	|
	|-RVA: 0x83A0C10 Offset: 0x83A0C10 VA: 0x83A0C10
	|-List<Vector2Int>.GetEnumerator
	|
	|-RVA: 0x83A5648 Offset: 0x83A5648 VA: 0x83A5648
	|-List<Vector3>.GetEnumerator
	|
	|-RVA: 0x83AA230 Offset: 0x83AA230 VA: 0x83AA230
	|-List<Vector4>.GetEnumerator
	|
	|-RVA: 0x83AECB8 Offset: 0x83AECB8 VA: 0x83AECB8
	|-List<VertexAttributeDescriptor>.GetEnumerator
	|
	|-RVA: 0x83B4930 Offset: 0x83B4930 VA: 0x83B4930
	|-List<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x83BA410 Offset: 0x83BA410 VA: 0x83BA410
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.GetEnumerator
	|
	|-RVA: 0x83BEFBC Offset: 0x83BEFBC VA: 0x83BEFBC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.GetEnumerator
	|
	|-RVA: 0x83C3B90 Offset: 0x83C3B90 VA: 0x83C3B90
	|-List<AdminAbuseChatHistoryFeed.StableKey>.GetEnumerator
	|
	|-RVA: 0x83C8658 Offset: 0x83C8658 VA: 0x83C8658
	|-List<AnimationOutputWeightProcessor.WeightInfo>.GetEnumerator
	|
	|-RVA: 0x83CD198 Offset: 0x83CD198 VA: 0x83CD198
	|-List<BeforeRenderHelper.OrderBlock>.GetEnumerator
	|
	|-RVA: 0x83D1B3C Offset: 0x83D1B3C VA: 0x83D1B3C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.GetEnumerator
	|
	|-RVA: 0x83D63A8 Offset: 0x83D63A8 VA: 0x83D63A8
	|-List<GrassSystem.GrassBufferInfo>.GetEnumerator
	|
	|-RVA: 0x83DACF4 Offset: 0x83DACF4 VA: 0x83DACF4
	|-List<LightmapStorage.RendererInfo>.GetEnumerator
	|
	|-RVA: 0x83DFC34 Offset: 0x83DFC34 VA: 0x83DFC34
	|-List<ParticleSystem.Particle>.GetEnumerator
	|
	|-RVA: 0x83E4B98 Offset: 0x83E4B98 VA: 0x83E4B98
	|-List<Player.MHCOMBHKKMK>.GetEnumerator
	|
	|-RVA: 0x83E9594 Offset: 0x83E9594 VA: 0x83E9594
	|-List<PlayerAudioComponent.LACMABJNPLK>.GetEnumerator
	|
	|-RVA: 0x83EDD88 Offset: 0x83EDD88 VA: 0x83EDD88
	|-List<RegexCharClass.SingleRange>.GetEnumerator
	|
	|-RVA: 0x83F2824 Offset: 0x83F2824 VA: 0x83F2824
	|-List<TimeNotificationBehaviour.NotificationEntry>.GetEnumerator
	|
	|-RVA: 0x83F74BC Offset: 0x83F74BC VA: 0x83F74BC
	|-List<UGCAssetProviderStore.IndexFileCandidate>.GetEnumerator
	|
	|-RVA: 0x83FBFC0 Offset: 0x83FBFC0 VA: 0x83FBFC0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetEnumerator
	|
	|-RVA: 0x84009C0 Offset: 0x84009C0 VA: 0x84009C0
	|-List<UIInGameScene.ItemMarkOverlapEntry>.GetEnumerator
	|
	|-RVA: 0x84052E4 Offset: 0x84052E4 VA: 0x84052E4
	|-List<UIModelAdminAbuse.PlayerStateBuff>.GetEnumerator
	|
	|-RVA: 0x8409C30 Offset: 0x8409C30 VA: 0x8409C30
	|-List<UIPanel.NativeDrawCallRange>.GetEnumerator
	|
	|-RVA: 0x840E7FC Offset: 0x840E7FC VA: 0x840E7FC
	|-List<UnitySynchronizationContext.WorkRequest>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229A64 Offset: 0x8229A64 VA: 0x8229A64
	|-List<ArraySegment<byte>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x822E564 Offset: 0x822E564 VA: 0x822E564
	|-List<IntervalTree.Entry<object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82330A8 Offset: 0x82330A8 VA: 0x82330A8
	|-List<KeyValuePair<Bounds, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82379D0 Offset: 0x82379D0 VA: 0x82379D0
	|-List<KeyValuePair<byte, uint>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x823C320 Offset: 0x823C320 VA: 0x823C320
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8240C48 Offset: 0x8240C48 VA: 0x8240C48
	|-List<KeyValuePair<int, bool>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8245434 Offset: 0x8245434 VA: 0x8245434
	|-List<KeyValuePair<int, short>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8249C20 Offset: 0x8249C20 VA: 0x8249C20
	|-List<KeyValuePair<int, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x824E550 Offset: 0x824E550 VA: 0x824E550
	|-List<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8252DC8 Offset: 0x8252DC8 VA: 0x8252DC8
	|-List<KeyValuePair<int, uint>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82576F8 Offset: 0x82576F8 VA: 0x82576F8
	|-List<KeyValuePair<long, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x825C09C Offset: 0x825C09C VA: 0x825C09C
	|-List<KeyValuePair<object, bool>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8260A34 Offset: 0x8260A34 VA: 0x8260A34
	|-List<KeyValuePair<object, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82653CC Offset: 0x82653CC VA: 0x82653CC
	|-List<KeyValuePair<object, long>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8269D64 Offset: 0x8269D64 VA: 0x8269D64
	|-List<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x826E714 Offset: 0x826E714 VA: 0x826E714
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82730D0 Offset: 0x82730D0 VA: 0x82730D0
	|-List<KeyValuePair<float, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8277948 Offset: 0x8277948 VA: 0x8277948
	|-List<KeyValuePair<uint, bool>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x827C134 Offset: 0x827C134 VA: 0x827C134
	|-List<KeyValuePair<uint, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8280A64 Offset: 0x8280A64 VA: 0x8280A64
	|-List<KeyValuePair<uint, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82852DC Offset: 0x82852DC VA: 0x82852DC
	|-List<KeyValuePair<uint, uint>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8289D38 Offset: 0x8289D38 VA: 0x8289D38
	|-List<KeyValuePair<Vector3, float>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x828E970 Offset: 0x828E970 VA: 0x828E970
	|-List<ValueTuple<object, object, float>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8293354 Offset: 0x8293354 VA: 0x8293354
	|-List<AnimatorClipInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8297C94 Offset: 0x8297C94 VA: 0x8297C94
	|-List<AnimatorClipInfoEx>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x829C658 Offset: 0x829C658 VA: 0x829C658
	|-List<BoneWeight>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82A0F5C Offset: 0x82A0F5C VA: 0x82A0F5C
	|-List<bool>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82A59A4 Offset: 0x82A59A4 VA: 0x82A59A4
	|-List<Bounds>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82AA370 Offset: 0x82AA370 VA: 0x82AA370
	|-List<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82AEB58 Offset: 0x82AEB58 VA: 0x82AEB58
	|-List<char>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82B35AC Offset: 0x82B35AC VA: 0x82B35AC
	|-List<Color>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82B7F44 Offset: 0x82B7F44 VA: 0x82B7F44
	|-List<Color32>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82BCC28 Offset: 0x82BCC28 VA: 0x82BCC28
	|-List<CombineInstance>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82C1920 Offset: 0x82C1920 VA: 0x82C1920
	|-List<ConstraintSource>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82C6208 Offset: 0x82C6208 VA: 0x82C6208
	|-List<double>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82CACCC Offset: 0x82CACCC VA: 0x82CACCC
	|-List<EntityInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82CF7D8 Offset: 0x82CF7D8 VA: 0x82CF7D8
	|-List<FCoroutine>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82D41A8 Offset: 0x82D41A8 VA: 0x82D41A8
	|-List<Frame>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82D8D2C Offset: 0x82D8D2C VA: 0x82D8D2C
	|-List<HMGPJFPFGNN>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82DD6F4 Offset: 0x82DD6F4 VA: 0x82DD6F4
	|-List<short>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82E1ED8 Offset: 0x82E1ED8 VA: 0x82E1ED8
	|-List<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82E66C0 Offset: 0x82E66C0 VA: 0x82E66C0
	|-List<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82EAEA8 Offset: 0x82EAEA8 VA: 0x82EAEA8
	|-List<long>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82EF68C Offset: 0x82EF68C VA: 0x82EF68C
	|-List<IntPtr>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82F3F6C Offset: 0x82F3F6C VA: 0x82F3F6C
	|-List<IntervalNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82F8A30 Offset: 0x82F8A30 VA: 0x82F8A30
	|-List<IntervalTreeNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x82FD650 Offset: 0x82FD650 VA: 0x82FD650
	|-List<Matrix4x4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8302088 Offset: 0x8302088 VA: 0x8302088
	|-List<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83069C4 Offset: 0x83069C4 VA: 0x83069C4
	|-List<Playable>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x830B388 Offset: 0x830B388 VA: 0x830B388
	|-List<PlayableBinding>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x830FF54 Offset: 0x830FF54 VA: 0x830FF54
	|-List<PropertyMetadata>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8314BE4 Offset: 0x8314BE4 VA: 0x8314BE4
	|-List<PropertyMetadata>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8319838 Offset: 0x8319838 VA: 0x8319838
	|-List<Quaternion>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x831E448 Offset: 0x831E448 VA: 0x831E448
	|-List<RaycastHit>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83230B0 Offset: 0x83230B0 VA: 0x83230B0
	|-List<RaycastHit2D>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8327D14 Offset: 0x8327D14 VA: 0x8327D14
	|-List<Rect>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x832C6AC Offset: 0x832C6AC VA: 0x832C6AC
	|-List<ResourceID>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8330E94 Offset: 0x8330E94 VA: 0x8330E94
	|-List<sbyte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8335688 Offset: 0x8335688 VA: 0x8335688
	|-List<Scene>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8339EF8 Offset: 0x8339EF8 VA: 0x8339EF8
	|-List<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x833EC2C Offset: 0x833EC2C VA: 0x833EC2C
	|-List<SphericalHarmonicsL2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8343A60 Offset: 0x8343A60 VA: 0x8343A60
	|-List<SubMeshDescriptor>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x837BF14 Offset: 0x837BF14 VA: 0x837BF14
	|-List<UGCBytecodeInstruction>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8380DE8 Offset: 0x8380DE8 VA: 0x8380DE8
	|-List<UIVertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8385AAC Offset: 0x8385AAC VA: 0x8385AAC
	|-List<UInt128>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x838A308 Offset: 0x838A308 VA: 0x838A308
	|-List<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x838EAEC Offset: 0x838EAEC VA: 0x838EAEC
	|-List<uint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83932D4 Offset: 0x83932D4 VA: 0x83932D4
	|-List<UInt32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8397ABC Offset: 0x8397ABC VA: 0x8397ABC
	|-List<ulong>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x839C3BC Offset: 0x839C3BC VA: 0x839C3BC
	|-List<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83A0C5C Offset: 0x83A0C5C VA: 0x83A0C5C
	|-List<Vector2Int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83A5694 Offset: 0x83A5694 VA: 0x83A5694
	|-List<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83AA27C Offset: 0x83AA27C VA: 0x83AA27C
	|-List<Vector4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83AED04 Offset: 0x83AED04 VA: 0x83AED04
	|-List<VertexAttributeDescriptor>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83B4A18 Offset: 0x83B4A18 VA: 0x83B4A18
	|-List<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83BA45C Offset: 0x83BA45C VA: 0x83BA45C
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83BF028 Offset: 0x83BF028 VA: 0x83BF028
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83C3BDC Offset: 0x83C3BDC VA: 0x83C3BDC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83C86AC Offset: 0x83C86AC VA: 0x83C86AC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83CD1E4 Offset: 0x83CD1E4 VA: 0x83CD1E4
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83D1B88 Offset: 0x83D1B88 VA: 0x83D1B88
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83D63F4 Offset: 0x83D63F4 VA: 0x83D63F4
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83DAD44 Offset: 0x83DAD44 VA: 0x83DAD44
	|-List<LightmapStorage.RendererInfo>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83DFC94 Offset: 0x83DFC94 VA: 0x83DFC94
	|-List<ParticleSystem.Particle>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83E4BE8 Offset: 0x83E4BE8 VA: 0x83E4BE8
	|-List<Player.MHCOMBHKKMK>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83E95E0 Offset: 0x83E95E0 VA: 0x83E95E0
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83EDDD4 Offset: 0x83EDDD4 VA: 0x83EDDD4
	|-List<RegexCharClass.SingleRange>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83F2874 Offset: 0x83F2874 VA: 0x83F2874
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83F750C Offset: 0x83F750C VA: 0x83F750C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x83FC00C Offset: 0x83FC00C VA: 0x83FC00C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8400A10 Offset: 0x8400A10 VA: 0x8400A10
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8405330 Offset: 0x8405330 VA: 0x8405330
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8409C80 Offset: 0x8409C80 VA: 0x8409C80
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x840E84C Offset: 0x840E84C VA: 0x840E84C
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229AEC Offset: 0x8229AEC VA: 0x8229AEC
	|-List<ArraySegment<byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x822E5F8 Offset: 0x822E5F8 VA: 0x822E5F8
	|-List<IntervalTree.Entry<object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x823313C Offset: 0x823313C VA: 0x823313C
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8237A60 Offset: 0x8237A60 VA: 0x8237A60
	|-List<KeyValuePair<byte, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x823C3B4 Offset: 0x823C3B4 VA: 0x823C3B4
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8240CD8 Offset: 0x8240CD8 VA: 0x8240CD8
	|-List<KeyValuePair<int, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82454C4 Offset: 0x82454C4 VA: 0x82454C4
	|-List<KeyValuePair<int, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8249CB0 Offset: 0x8249CB0 VA: 0x8249CB0
	|-List<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x824E5D8 Offset: 0x824E5D8 VA: 0x824E5D8
	|-List<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8252E58 Offset: 0x8252E58 VA: 0x8252E58
	|-List<KeyValuePair<int, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8257780 Offset: 0x8257780 VA: 0x8257780
	|-List<KeyValuePair<long, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x825C124 Offset: 0x825C124 VA: 0x825C124
	|-List<KeyValuePair<object, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8260ABC Offset: 0x8260ABC VA: 0x8260ABC
	|-List<KeyValuePair<object, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8265454 Offset: 0x8265454 VA: 0x8265454
	|-List<KeyValuePair<object, long>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8269DEC Offset: 0x8269DEC VA: 0x8269DEC
	|-List<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x826E79C Offset: 0x826E79C VA: 0x826E79C
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8273158 Offset: 0x8273158 VA: 0x8273158
	|-List<KeyValuePair<float, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82779D8 Offset: 0x82779D8 VA: 0x82779D8
	|-List<KeyValuePair<uint, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x827C1C4 Offset: 0x827C1C4 VA: 0x827C1C4
	|-List<KeyValuePair<uint, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8280AEC Offset: 0x8280AEC VA: 0x8280AEC
	|-List<KeyValuePair<uint, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x828536C Offset: 0x828536C VA: 0x828536C
	|-List<KeyValuePair<uint, uint>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8289DC0 Offset: 0x8289DC0 VA: 0x8289DC0
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x828EA04 Offset: 0x828EA04 VA: 0x828EA04
	|-List<ValueTuple<object, object, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82933E4 Offset: 0x82933E4 VA: 0x82933E4
	|-List<AnimatorClipInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8297D1C Offset: 0x8297D1C VA: 0x8297D1C
	|-List<AnimatorClipInfoEx>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x829C6EC Offset: 0x829C6EC VA: 0x829C6EC
	|-List<BoneWeight>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82A0FEC Offset: 0x82A0FEC VA: 0x82A0FEC
	|-List<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82A5A38 Offset: 0x82A5A38 VA: 0x82A5A38
	|-List<Bounds>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82AA400 Offset: 0x82AA400 VA: 0x82AA400
	|-List<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82AEBE8 Offset: 0x82AEBE8 VA: 0x82AEBE8
	|-List<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82B3634 Offset: 0x82B3634 VA: 0x82B3634
	|-List<Color>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82B7FD4 Offset: 0x82B7FD4 VA: 0x82B7FD4
	|-List<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82BCCE8 Offset: 0x82BCCE8 VA: 0x82BCCE8
	|-List<CombineInstance>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82C19A8 Offset: 0x82C19A8 VA: 0x82C19A8
	|-List<ConstraintSource>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82C6298 Offset: 0x82C6298 VA: 0x82C6298
	|-List<double>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82CAD60 Offset: 0x82CAD60 VA: 0x82CAD60
	|-List<EntityInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82CF860 Offset: 0x82CF860 VA: 0x82CF860
	|-List<FCoroutine>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82D423C Offset: 0x82D423C VA: 0x82D423C
	|-List<Frame>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82D8DC0 Offset: 0x82D8DC0 VA: 0x82D8DC0
	|-List<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82DD784 Offset: 0x82DD784 VA: 0x82DD784
	|-List<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82E1F68 Offset: 0x82E1F68 VA: 0x82E1F68
	|-List<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82E6750 Offset: 0x82E6750 VA: 0x82E6750
	|-List<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82EAF38 Offset: 0x82EAF38 VA: 0x82EAF38
	|-List<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82EF71C Offset: 0x82EF71C VA: 0x82EF71C
	|-List<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82F3FF4 Offset: 0x82F3FF4 VA: 0x82F3FF4
	|-List<IntervalNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82F8AC4 Offset: 0x82F8AC4 VA: 0x82F8AC4
	|-List<IntervalTreeNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x82FD6F0 Offset: 0x82FD6F0 VA: 0x82FD6F0
	|-List<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8302118 Offset: 0x8302118 VA: 0x8302118
	|-List<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8306A4C Offset: 0x8306A4C VA: 0x8306A4C
	|-List<Playable>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x830B41C Offset: 0x830B41C VA: 0x830B41C
	|-List<PlayableBinding>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x830FFE8 Offset: 0x830FFE8 VA: 0x830FFE8
	|-List<PropertyMetadata>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8314C78 Offset: 0x8314C78 VA: 0x8314C78
	|-List<PropertyMetadata>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83198C0 Offset: 0x83198C0 VA: 0x83198C0
	|-List<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x831E4DC Offset: 0x831E4DC VA: 0x831E4DC
	|-List<RaycastHit>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8323150 Offset: 0x8323150 VA: 0x8323150
	|-List<RaycastHit2D>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8327D9C Offset: 0x8327D9C VA: 0x8327D9C
	|-List<Rect>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x832C73C Offset: 0x832C73C VA: 0x832C73C
	|-List<ResourceID>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8330F24 Offset: 0x8330F24 VA: 0x8330F24
	|-List<sbyte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8335718 Offset: 0x8335718 VA: 0x8335718
	|-List<Scene>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8339F88 Offset: 0x8339F88 VA: 0x8339F88
	|-List<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x833ECE0 Offset: 0x833ECE0 VA: 0x833ECE0
	|-List<SphericalHarmonicsL2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8343AF4 Offset: 0x8343AF4 VA: 0x8343AF4
	|-List<SubMeshDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x837BFA8 Offset: 0x837BFA8 VA: 0x837BFA8
	|-List<UGCBytecodeInstruction>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8380E9C Offset: 0x8380E9C VA: 0x8380E9C
	|-List<UIVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8385B34 Offset: 0x8385B34 VA: 0x8385B34
	|-List<UInt128>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x838A398 Offset: 0x838A398 VA: 0x838A398
	|-List<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x838EB7C Offset: 0x838EB7C VA: 0x838EB7C
	|-List<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8393364 Offset: 0x8393364 VA: 0x8393364
	|-List<UInt32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8397B4C Offset: 0x8397B4C VA: 0x8397B4C
	|-List<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x839C44C Offset: 0x839C44C VA: 0x839C44C
	|-List<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83A0CEC Offset: 0x83A0CEC VA: 0x83A0CEC
	|-List<Vector2Int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83A571C Offset: 0x83A571C VA: 0x83A571C
	|-List<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83AA304 Offset: 0x83AA304 VA: 0x83AA304
	|-List<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83AED8C Offset: 0x83AED8C VA: 0x83AED8C
	|-List<VertexAttributeDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83B4B08 Offset: 0x83B4B08 VA: 0x83B4B08
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83BA4E4 Offset: 0x83BA4E4 VA: 0x83BA4E4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83BF0E0 Offset: 0x83BF0E0 VA: 0x83BF0E0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83C3C64 Offset: 0x83C3C64 VA: 0x83C3C64
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83C874C Offset: 0x83C874C VA: 0x83C874C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83CD26C Offset: 0x83CD26C VA: 0x83CD26C
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83D1C10 Offset: 0x83D1C10 VA: 0x83D1C10
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83D6484 Offset: 0x83D6484 VA: 0x83D6484
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83DADD8 Offset: 0x83DADD8 VA: 0x83DADD8
	|-List<LightmapStorage.RendererInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83DFD60 Offset: 0x83DFD60 VA: 0x83DFD60
	|-List<ParticleSystem.Particle>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83E4C7C Offset: 0x83E4C7C VA: 0x83E4C7C
	|-List<Player.MHCOMBHKKMK>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83E9670 Offset: 0x83E9670 VA: 0x83E9670
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83EDE64 Offset: 0x83EDE64 VA: 0x83EDE64
	|-List<RegexCharClass.SingleRange>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83F2908 Offset: 0x83F2908 VA: 0x83F2908
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83F75A0 Offset: 0x83F75A0 VA: 0x83F75A0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x83FC09C Offset: 0x83FC09C VA: 0x83FC09C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8400AA4 Offset: 0x8400AA4 VA: 0x8400AA4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84053C0 Offset: 0x84053C0 VA: 0x84053C0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8409D14 Offset: 0x8409D14 VA: 0x8409D14
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x840E8E0 Offset: 0x840E8E0 VA: 0x840E8E0
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public List<T> GetRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229B74 Offset: 0x8229B74 VA: 0x8229B74
	|-List<ArraySegment<byte>>.GetRange
	|
	|-RVA: 0x822E68C Offset: 0x822E68C VA: 0x822E68C
	|-List<IntervalTree.Entry<object>>.GetRange
	|
	|-RVA: 0x82331D0 Offset: 0x82331D0 VA: 0x82331D0
	|-List<KeyValuePair<Bounds, object>>.GetRange
	|
	|-RVA: 0x8237AF0 Offset: 0x8237AF0 VA: 0x8237AF0
	|-List<KeyValuePair<byte, uint>>.GetRange
	|
	|-RVA: 0x823C448 Offset: 0x823C448 VA: 0x823C448
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.GetRange
	|
	|-RVA: 0x8240D68 Offset: 0x8240D68 VA: 0x8240D68
	|-List<KeyValuePair<int, bool>>.GetRange
	|
	|-RVA: 0x8245554 Offset: 0x8245554 VA: 0x8245554
	|-List<KeyValuePair<int, short>>.GetRange
	|
	|-RVA: 0x8249D40 Offset: 0x8249D40 VA: 0x8249D40
	|-List<KeyValuePair<int, int>>.GetRange
	|
	|-RVA: 0x824E660 Offset: 0x824E660 VA: 0x824E660
	|-List<KeyValuePair<int, object>>.GetRange
	|
	|-RVA: 0x8252EE8 Offset: 0x8252EE8 VA: 0x8252EE8
	|-List<KeyValuePair<int, uint>>.GetRange
	|
	|-RVA: 0x8257808 Offset: 0x8257808 VA: 0x8257808
	|-List<KeyValuePair<long, object>>.GetRange
	|
	|-RVA: 0x825C1AC Offset: 0x825C1AC VA: 0x825C1AC
	|-List<KeyValuePair<object, bool>>.GetRange
	|
	|-RVA: 0x8260B44 Offset: 0x8260B44 VA: 0x8260B44
	|-List<KeyValuePair<object, int>>.GetRange
	|
	|-RVA: 0x82654DC Offset: 0x82654DC VA: 0x82654DC
	|-List<KeyValuePair<object, long>>.GetRange
	|
	|-RVA: 0x8269E74 Offset: 0x8269E74 VA: 0x8269E74
	|-List<KeyValuePair<object, object>>.GetRange
	|
	|-RVA: 0x826E824 Offset: 0x826E824 VA: 0x826E824
	|-List<KeyValuePair<ResourceID, object>>.GetRange
	|
	|-RVA: 0x82731E0 Offset: 0x82731E0 VA: 0x82731E0
	|-List<KeyValuePair<float, object>>.GetRange
	|
	|-RVA: 0x8277A68 Offset: 0x8277A68 VA: 0x8277A68
	|-List<KeyValuePair<uint, bool>>.GetRange
	|
	|-RVA: 0x827C254 Offset: 0x827C254 VA: 0x827C254
	|-List<KeyValuePair<uint, int>>.GetRange
	|
	|-RVA: 0x8280B74 Offset: 0x8280B74 VA: 0x8280B74
	|-List<KeyValuePair<uint, object>>.GetRange
	|
	|-RVA: 0x82853FC Offset: 0x82853FC VA: 0x82853FC
	|-List<KeyValuePair<uint, uint>>.GetRange
	|
	|-RVA: 0x8289E48 Offset: 0x8289E48 VA: 0x8289E48
	|-List<KeyValuePair<Vector3, float>>.GetRange
	|
	|-RVA: 0x828EA98 Offset: 0x828EA98 VA: 0x828EA98
	|-List<ValueTuple<object, object, float>>.GetRange
	|
	|-RVA: 0x8293474 Offset: 0x8293474 VA: 0x8293474
	|-List<AnimatorClipInfo>.GetRange
	|
	|-RVA: 0x8297DA4 Offset: 0x8297DA4 VA: 0x8297DA4
	|-List<AnimatorClipInfoEx>.GetRange
	|
	|-RVA: 0x829C780 Offset: 0x829C780 VA: 0x829C780
	|-List<BoneWeight>.GetRange
	|
	|-RVA: 0x82A107C Offset: 0x82A107C VA: 0x82A107C
	|-List<bool>.GetRange
	|
	|-RVA: 0x82A5ACC Offset: 0x82A5ACC VA: 0x82A5ACC
	|-List<Bounds>.GetRange
	|
	|-RVA: 0x82AA490 Offset: 0x82AA490 VA: 0x82AA490
	|-List<byte>.GetRange
	|
	|-RVA: 0x82AEC78 Offset: 0x82AEC78 VA: 0x82AEC78
	|-List<char>.GetRange
	|
	|-RVA: 0x82B36BC Offset: 0x82B36BC VA: 0x82B36BC
	|-List<Color>.GetRange
	|
	|-RVA: 0x82B8064 Offset: 0x82B8064 VA: 0x82B8064
	|-List<Color32>.GetRange
	|
	|-RVA: 0x82BCDA8 Offset: 0x82BCDA8 VA: 0x82BCDA8
	|-List<CombineInstance>.GetRange
	|
	|-RVA: 0x82C1A30 Offset: 0x82C1A30 VA: 0x82C1A30
	|-List<ConstraintSource>.GetRange
	|
	|-RVA: 0x82C6328 Offset: 0x82C6328 VA: 0x82C6328
	|-List<double>.GetRange
	|
	|-RVA: 0x82CADF4 Offset: 0x82CADF4 VA: 0x82CADF4
	|-List<EntityInfo>.GetRange
	|
	|-RVA: 0x82CF8E8 Offset: 0x82CF8E8 VA: 0x82CF8E8
	|-List<FCoroutine>.GetRange
	|
	|-RVA: 0x82D42D0 Offset: 0x82D42D0 VA: 0x82D42D0
	|-List<Frame>.GetRange
	|
	|-RVA: 0x82D8E54 Offset: 0x82D8E54 VA: 0x82D8E54
	|-List<HMGPJFPFGNN>.GetRange
	|
	|-RVA: 0x82DD814 Offset: 0x82DD814 VA: 0x82DD814
	|-List<short>.GetRange
	|
	|-RVA: 0x82E1FF8 Offset: 0x82E1FF8 VA: 0x82E1FF8
	|-List<int>.GetRange
	|
	|-RVA: 0x82E67E0 Offset: 0x82E67E0 VA: 0x82E67E0
	|-List<Int32Enum>.GetRange
	|
	|-RVA: 0x82EAFC8 Offset: 0x82EAFC8 VA: 0x82EAFC8
	|-List<long>.GetRange
	|
	|-RVA: 0x82EF7AC Offset: 0x82EF7AC VA: 0x82EF7AC
	|-List<IntPtr>.GetRange
	|
	|-RVA: 0x82F407C Offset: 0x82F407C VA: 0x82F407C
	|-List<IntervalNode>.GetRange
	|
	|-RVA: 0x82F8B58 Offset: 0x82F8B58 VA: 0x82F8B58
	|-List<IntervalTreeNode>.GetRange
	|
	|-RVA: 0x82FD790 Offset: 0x82FD790 VA: 0x82FD790
	|-List<Matrix4x4>.GetRange
	|
	|-RVA: 0x83021A8 Offset: 0x83021A8 VA: 0x83021A8
	|-List<object>.GetRange
	|
	|-RVA: 0x8306AD4 Offset: 0x8306AD4 VA: 0x8306AD4
	|-List<Playable>.GetRange
	|
	|-RVA: 0x830B4B0 Offset: 0x830B4B0 VA: 0x830B4B0
	|-List<PlayableBinding>.GetRange
	|
	|-RVA: 0x831007C Offset: 0x831007C VA: 0x831007C
	|-List<PropertyMetadata>.GetRange
	|
	|-RVA: 0x8314D0C Offset: 0x8314D0C VA: 0x8314D0C
	|-List<PropertyMetadata>.GetRange
	|
	|-RVA: 0x8319948 Offset: 0x8319948 VA: 0x8319948
	|-List<Quaternion>.GetRange
	|
	|-RVA: 0x831E570 Offset: 0x831E570 VA: 0x831E570
	|-List<RaycastHit>.GetRange
	|
	|-RVA: 0x83231F0 Offset: 0x83231F0 VA: 0x83231F0
	|-List<RaycastHit2D>.GetRange
	|
	|-RVA: 0x8327E24 Offset: 0x8327E24 VA: 0x8327E24
	|-List<Rect>.GetRange
	|
	|-RVA: 0x832C7CC Offset: 0x832C7CC VA: 0x832C7CC
	|-List<ResourceID>.GetRange
	|
	|-RVA: 0x8330FB4 Offset: 0x8330FB4 VA: 0x8330FB4
	|-List<sbyte>.GetRange
	|
	|-RVA: 0x83357A8 Offset: 0x83357A8 VA: 0x83357A8
	|-List<Scene>.GetRange
	|
	|-RVA: 0x833A018 Offset: 0x833A018 VA: 0x833A018
	|-List<float>.GetRange
	|
	|-RVA: 0x833ED94 Offset: 0x833ED94 VA: 0x833ED94
	|-List<SphericalHarmonicsL2>.GetRange
	|
	|-RVA: 0x8343B88 Offset: 0x8343B88 VA: 0x8343B88
	|-List<SubMeshDescriptor>.GetRange
	|
	|-RVA: 0x837C03C Offset: 0x837C03C VA: 0x837C03C
	|-List<UGCBytecodeInstruction>.GetRange
	|
	|-RVA: 0x8380F50 Offset: 0x8380F50 VA: 0x8380F50
	|-List<UIVertex>.GetRange
	|
	|-RVA: 0x8385BBC Offset: 0x8385BBC VA: 0x8385BBC
	|-List<UInt128>.GetRange
	|
	|-RVA: 0x838A428 Offset: 0x838A428 VA: 0x838A428
	|-List<ushort>.GetRange
	|
	|-RVA: 0x838EC0C Offset: 0x838EC0C VA: 0x838EC0C
	|-List<uint>.GetRange
	|
	|-RVA: 0x83933F4 Offset: 0x83933F4 VA: 0x83933F4
	|-List<UInt32Enum>.GetRange
	|
	|-RVA: 0x8397BDC Offset: 0x8397BDC VA: 0x8397BDC
	|-List<ulong>.GetRange
	|
	|-RVA: 0x839C4DC Offset: 0x839C4DC VA: 0x839C4DC
	|-List<Vector2>.GetRange
	|
	|-RVA: 0x83A0D7C Offset: 0x83A0D7C VA: 0x83A0D7C
	|-List<Vector2Int>.GetRange
	|
	|-RVA: 0x83A57A4 Offset: 0x83A57A4 VA: 0x83A57A4
	|-List<Vector3>.GetRange
	|
	|-RVA: 0x83AA38C Offset: 0x83AA38C VA: 0x83AA38C
	|-List<Vector4>.GetRange
	|
	|-RVA: 0x83AEE14 Offset: 0x83AEE14 VA: 0x83AEE14
	|-List<VertexAttributeDescriptor>.GetRange
	|
	|-RVA: 0x83B4BF8 Offset: 0x83B4BF8 VA: 0x83B4BF8
	|-List<__Il2CppFullySharedGenericType>.GetRange
	|
	|-RVA: 0x83BA56C Offset: 0x83BA56C VA: 0x83BA56C
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.GetRange
	|
	|-RVA: 0x83BF198 Offset: 0x83BF198 VA: 0x83BF198
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.GetRange
	|
	|-RVA: 0x83C3CEC Offset: 0x83C3CEC VA: 0x83C3CEC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.GetRange
	|
	|-RVA: 0x83C87EC Offset: 0x83C87EC VA: 0x83C87EC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.GetRange
	|
	|-RVA: 0x83CD2F4 Offset: 0x83CD2F4 VA: 0x83CD2F4
	|-List<BeforeRenderHelper.OrderBlock>.GetRange
	|
	|-RVA: 0x83D1C98 Offset: 0x83D1C98 VA: 0x83D1C98
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.GetRange
	|
	|-RVA: 0x83D6514 Offset: 0x83D6514 VA: 0x83D6514
	|-List<GrassSystem.GrassBufferInfo>.GetRange
	|
	|-RVA: 0x83DAE6C Offset: 0x83DAE6C VA: 0x83DAE6C
	|-List<LightmapStorage.RendererInfo>.GetRange
	|
	|-RVA: 0x83DFE2C Offset: 0x83DFE2C VA: 0x83DFE2C
	|-List<ParticleSystem.Particle>.GetRange
	|
	|-RVA: 0x83E4D10 Offset: 0x83E4D10 VA: 0x83E4D10
	|-List<Player.MHCOMBHKKMK>.GetRange
	|
	|-RVA: 0x83E9700 Offset: 0x83E9700 VA: 0x83E9700
	|-List<PlayerAudioComponent.LACMABJNPLK>.GetRange
	|
	|-RVA: 0x83EDEF4 Offset: 0x83EDEF4 VA: 0x83EDEF4
	|-List<RegexCharClass.SingleRange>.GetRange
	|
	|-RVA: 0x83F299C Offset: 0x83F299C VA: 0x83F299C
	|-List<TimeNotificationBehaviour.NotificationEntry>.GetRange
	|
	|-RVA: 0x83F7634 Offset: 0x83F7634 VA: 0x83F7634
	|-List<UGCAssetProviderStore.IndexFileCandidate>.GetRange
	|
	|-RVA: 0x83FC12C Offset: 0x83FC12C VA: 0x83FC12C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.GetRange
	|
	|-RVA: 0x8400B38 Offset: 0x8400B38 VA: 0x8400B38
	|-List<UIInGameScene.ItemMarkOverlapEntry>.GetRange
	|
	|-RVA: 0x8405450 Offset: 0x8405450 VA: 0x8405450
	|-List<UIModelAdminAbuse.PlayerStateBuff>.GetRange
	|
	|-RVA: 0x8409DA8 Offset: 0x8409DA8 VA: 0x8409DA8
	|-List<UIPanel.NativeDrawCallRange>.GetRange
	|
	|-RVA: 0x840E974 Offset: 0x840E974 VA: 0x840E974
	|-List<UnitySynchronizationContext.WorkRequest>.GetRange
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229CCC Offset: 0x8229CCC VA: 0x8229CCC
	|-List<ArraySegment<byte>>.IndexOf
	|
	|-RVA: 0x822E7E4 Offset: 0x822E7E4 VA: 0x822E7E4
	|-List<IntervalTree.Entry<object>>.IndexOf
	|
	|-RVA: 0x8233328 Offset: 0x8233328 VA: 0x8233328
	|-List<KeyValuePair<Bounds, object>>.IndexOf
	|
	|-RVA: 0x8237C48 Offset: 0x8237C48 VA: 0x8237C48
	|-List<KeyValuePair<byte, uint>>.IndexOf
	|
	|-RVA: 0x823C5A0 Offset: 0x823C5A0 VA: 0x823C5A0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.IndexOf
	|
	|-RVA: 0x8240EC0 Offset: 0x8240EC0 VA: 0x8240EC0
	|-List<KeyValuePair<int, bool>>.IndexOf
	|
	|-RVA: 0x82456AC Offset: 0x82456AC VA: 0x82456AC
	|-List<KeyValuePair<int, short>>.IndexOf
	|
	|-RVA: 0x8249E98 Offset: 0x8249E98 VA: 0x8249E98
	|-List<KeyValuePair<int, int>>.IndexOf
	|
	|-RVA: 0x824E7B8 Offset: 0x824E7B8 VA: 0x824E7B8
	|-List<KeyValuePair<int, object>>.IndexOf
	|
	|-RVA: 0x8253040 Offset: 0x8253040 VA: 0x8253040
	|-List<KeyValuePair<int, uint>>.IndexOf
	|
	|-RVA: 0x8257960 Offset: 0x8257960 VA: 0x8257960
	|-List<KeyValuePair<long, object>>.IndexOf
	|
	|-RVA: 0x825C304 Offset: 0x825C304 VA: 0x825C304
	|-List<KeyValuePair<object, bool>>.IndexOf
	|
	|-RVA: 0x8260C9C Offset: 0x8260C9C VA: 0x8260C9C
	|-List<KeyValuePair<object, int>>.IndexOf
	|
	|-RVA: 0x8265634 Offset: 0x8265634 VA: 0x8265634
	|-List<KeyValuePair<object, long>>.IndexOf
	|
	|-RVA: 0x8269FCC Offset: 0x8269FCC VA: 0x8269FCC
	|-List<KeyValuePair<object, object>>.IndexOf
	|
	|-RVA: 0x826E97C Offset: 0x826E97C VA: 0x826E97C
	|-List<KeyValuePair<ResourceID, object>>.IndexOf
	|
	|-RVA: 0x8273338 Offset: 0x8273338 VA: 0x8273338
	|-List<KeyValuePair<float, object>>.IndexOf
	|
	|-RVA: 0x8277BC0 Offset: 0x8277BC0 VA: 0x8277BC0
	|-List<KeyValuePair<uint, bool>>.IndexOf
	|
	|-RVA: 0x827C3AC Offset: 0x827C3AC VA: 0x827C3AC
	|-List<KeyValuePair<uint, int>>.IndexOf
	|
	|-RVA: 0x8280CCC Offset: 0x8280CCC VA: 0x8280CCC
	|-List<KeyValuePair<uint, object>>.IndexOf
	|
	|-RVA: 0x8285554 Offset: 0x8285554 VA: 0x8285554
	|-List<KeyValuePair<uint, uint>>.IndexOf
	|
	|-RVA: 0x8289FA0 Offset: 0x8289FA0 VA: 0x8289FA0
	|-List<KeyValuePair<Vector3, float>>.IndexOf
	|
	|-RVA: 0x828EBF0 Offset: 0x828EBF0 VA: 0x828EBF0
	|-List<ValueTuple<object, object, float>>.IndexOf
	|
	|-RVA: 0x82935CC Offset: 0x82935CC VA: 0x82935CC
	|-List<AnimatorClipInfo>.IndexOf
	|
	|-RVA: 0x8297EFC Offset: 0x8297EFC VA: 0x8297EFC
	|-List<AnimatorClipInfoEx>.IndexOf
	|
	|-RVA: 0x829C8D8 Offset: 0x829C8D8 VA: 0x829C8D8
	|-List<BoneWeight>.IndexOf
	|
	|-RVA: 0x82A11D4 Offset: 0x82A11D4 VA: 0x82A11D4
	|-List<bool>.IndexOf
	|
	|-RVA: 0x82A5C24 Offset: 0x82A5C24 VA: 0x82A5C24
	|-List<Bounds>.IndexOf
	|
	|-RVA: 0x82AA5E8 Offset: 0x82AA5E8 VA: 0x82AA5E8
	|-List<byte>.IndexOf
	|
	|-RVA: 0x82AEDD0 Offset: 0x82AEDD0 VA: 0x82AEDD0
	|-List<char>.IndexOf
	|
	|-RVA: 0x82B3814 Offset: 0x82B3814 VA: 0x82B3814
	|-List<Color>.IndexOf
	|
	|-RVA: 0x82B81BC Offset: 0x82B81BC VA: 0x82B81BC
	|-List<Color32>.IndexOf
	|
	|-RVA: 0x82BCF00 Offset: 0x82BCF00 VA: 0x82BCF00
	|-List<CombineInstance>.IndexOf
	|
	|-RVA: 0x82C1B88 Offset: 0x82C1B88 VA: 0x82C1B88
	|-List<ConstraintSource>.IndexOf
	|
	|-RVA: 0x82C6480 Offset: 0x82C6480 VA: 0x82C6480
	|-List<double>.IndexOf
	|
	|-RVA: 0x82CAF4C Offset: 0x82CAF4C VA: 0x82CAF4C
	|-List<EntityInfo>.IndexOf
	|
	|-RVA: 0x82CFA40 Offset: 0x82CFA40 VA: 0x82CFA40
	|-List<FCoroutine>.IndexOf
	|
	|-RVA: 0x82D4428 Offset: 0x82D4428 VA: 0x82D4428
	|-List<Frame>.IndexOf
	|
	|-RVA: 0x82D8FAC Offset: 0x82D8FAC VA: 0x82D8FAC
	|-List<HMGPJFPFGNN>.IndexOf
	|
	|-RVA: 0x82DD96C Offset: 0x82DD96C VA: 0x82DD96C
	|-List<short>.IndexOf
	|
	|-RVA: 0x82E2150 Offset: 0x82E2150 VA: 0x82E2150
	|-List<int>.IndexOf
	|
	|-RVA: 0x82E6938 Offset: 0x82E6938 VA: 0x82E6938
	|-List<Int32Enum>.IndexOf
	|
	|-RVA: 0x82EB120 Offset: 0x82EB120 VA: 0x82EB120
	|-List<long>.IndexOf
	|
	|-RVA: 0x82EF904 Offset: 0x82EF904 VA: 0x82EF904
	|-List<IntPtr>.IndexOf
	|
	|-RVA: 0x82F41D4 Offset: 0x82F41D4 VA: 0x82F41D4
	|-List<IntervalNode>.IndexOf
	|
	|-RVA: 0x82F8CB0 Offset: 0x82F8CB0 VA: 0x82F8CB0
	|-List<IntervalTreeNode>.IndexOf
	|
	|-RVA: 0x82FD8E8 Offset: 0x82FD8E8 VA: 0x82FD8E8
	|-List<Matrix4x4>.IndexOf
	|
	|-RVA: 0x8302300 Offset: 0x8302300 VA: 0x8302300
	|-List<object>.IndexOf
	|
	|-RVA: 0x8306C2C Offset: 0x8306C2C VA: 0x8306C2C
	|-List<Playable>.IndexOf
	|
	|-RVA: 0x830B608 Offset: 0x830B608 VA: 0x830B608
	|-List<PlayableBinding>.IndexOf
	|
	|-RVA: 0x83101D4 Offset: 0x83101D4 VA: 0x83101D4
	|-List<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x8314E64 Offset: 0x8314E64 VA: 0x8314E64
	|-List<PropertyMetadata>.IndexOf
	|
	|-RVA: 0x8319AA0 Offset: 0x8319AA0 VA: 0x8319AA0
	|-List<Quaternion>.IndexOf
	|
	|-RVA: 0x831E6C8 Offset: 0x831E6C8 VA: 0x831E6C8
	|-List<RaycastHit>.IndexOf
	|
	|-RVA: 0x8323348 Offset: 0x8323348 VA: 0x8323348
	|-List<RaycastHit2D>.IndexOf
	|
	|-RVA: 0x8327F7C Offset: 0x8327F7C VA: 0x8327F7C
	|-List<Rect>.IndexOf
	|
	|-RVA: 0x832C924 Offset: 0x832C924 VA: 0x832C924
	|-List<ResourceID>.IndexOf
	|
	|-RVA: 0x833110C Offset: 0x833110C VA: 0x833110C
	|-List<sbyte>.IndexOf
	|
	|-RVA: 0x8335900 Offset: 0x8335900 VA: 0x8335900
	|-List<Scene>.IndexOf
	|
	|-RVA: 0x833A170 Offset: 0x833A170 VA: 0x833A170
	|-List<float>.IndexOf
	|
	|-RVA: 0x833EEEC Offset: 0x833EEEC VA: 0x833EEEC
	|-List<SphericalHarmonicsL2>.IndexOf
	|
	|-RVA: 0x8343CE0 Offset: 0x8343CE0 VA: 0x8343CE0
	|-List<SubMeshDescriptor>.IndexOf
	|
	|-RVA: 0x837C194 Offset: 0x837C194 VA: 0x837C194
	|-List<UGCBytecodeInstruction>.IndexOf
	|
	|-RVA: 0x83810A8 Offset: 0x83810A8 VA: 0x83810A8
	|-List<UIVertex>.IndexOf
	|
	|-RVA: 0x8385D14 Offset: 0x8385D14 VA: 0x8385D14
	|-List<UInt128>.IndexOf
	|
	|-RVA: 0x838A580 Offset: 0x838A580 VA: 0x838A580
	|-List<ushort>.IndexOf
	|
	|-RVA: 0x838ED64 Offset: 0x838ED64 VA: 0x838ED64
	|-List<uint>.IndexOf
	|
	|-RVA: 0x839354C Offset: 0x839354C VA: 0x839354C
	|-List<UInt32Enum>.IndexOf
	|
	|-RVA: 0x8397D34 Offset: 0x8397D34 VA: 0x8397D34
	|-List<ulong>.IndexOf
	|
	|-RVA: 0x839C634 Offset: 0x839C634 VA: 0x839C634
	|-List<Vector2>.IndexOf
	|
	|-RVA: 0x83A0ED4 Offset: 0x83A0ED4 VA: 0x83A0ED4
	|-List<Vector2Int>.IndexOf
	|
	|-RVA: 0x83A58FC Offset: 0x83A58FC VA: 0x83A58FC
	|-List<Vector3>.IndexOf
	|
	|-RVA: 0x83AA4E4 Offset: 0x83AA4E4 VA: 0x83AA4E4
	|-List<Vector4>.IndexOf
	|
	|-RVA: 0x83AEF6C Offset: 0x83AEF6C VA: 0x83AEF6C
	|-List<VertexAttributeDescriptor>.IndexOf
	|
	|-RVA: 0x83B4D6C Offset: 0x83B4D6C VA: 0x83B4D6C
	|-List<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x83BA6C4 Offset: 0x83BA6C4 VA: 0x83BA6C4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.IndexOf
	|
	|-RVA: 0x83BF2F0 Offset: 0x83BF2F0 VA: 0x83BF2F0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.IndexOf
	|
	|-RVA: 0x83C3E44 Offset: 0x83C3E44 VA: 0x83C3E44
	|-List<AdminAbuseChatHistoryFeed.StableKey>.IndexOf
	|
	|-RVA: 0x83C8944 Offset: 0x83C8944 VA: 0x83C8944
	|-List<AnimationOutputWeightProcessor.WeightInfo>.IndexOf
	|
	|-RVA: 0x83CD44C Offset: 0x83CD44C VA: 0x83CD44C
	|-List<BeforeRenderHelper.OrderBlock>.IndexOf
	|
	|-RVA: 0x83D1DF0 Offset: 0x83D1DF0 VA: 0x83D1DF0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.IndexOf
	|
	|-RVA: 0x83D666C Offset: 0x83D666C VA: 0x83D666C
	|-List<GrassSystem.GrassBufferInfo>.IndexOf
	|
	|-RVA: 0x83DAFC4 Offset: 0x83DAFC4 VA: 0x83DAFC4
	|-List<LightmapStorage.RendererInfo>.IndexOf
	|
	|-RVA: 0x83DFF84 Offset: 0x83DFF84 VA: 0x83DFF84
	|-List<ParticleSystem.Particle>.IndexOf
	|
	|-RVA: 0x83E4E68 Offset: 0x83E4E68 VA: 0x83E4E68
	|-List<Player.MHCOMBHKKMK>.IndexOf
	|
	|-RVA: 0x83E9858 Offset: 0x83E9858 VA: 0x83E9858
	|-List<PlayerAudioComponent.LACMABJNPLK>.IndexOf
	|
	|-RVA: 0x83EE04C Offset: 0x83EE04C VA: 0x83EE04C
	|-List<RegexCharClass.SingleRange>.IndexOf
	|
	|-RVA: 0x83F2AF4 Offset: 0x83F2AF4 VA: 0x83F2AF4
	|-List<TimeNotificationBehaviour.NotificationEntry>.IndexOf
	|
	|-RVA: 0x83F778C Offset: 0x83F778C VA: 0x83F778C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.IndexOf
	|
	|-RVA: 0x83FC284 Offset: 0x83FC284 VA: 0x83FC284
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IndexOf
	|
	|-RVA: 0x8400C90 Offset: 0x8400C90 VA: 0x8400C90
	|-List<UIInGameScene.ItemMarkOverlapEntry>.IndexOf
	|
	|-RVA: 0x84055A8 Offset: 0x84055A8 VA: 0x84055A8
	|-List<UIModelAdminAbuse.PlayerStateBuff>.IndexOf
	|
	|-RVA: 0x8409F00 Offset: 0x8409F00 VA: 0x8409F00
	|-List<UIPanel.NativeDrawCallRange>.IndexOf
	|
	|-RVA: 0x840EACC Offset: 0x840EACC VA: 0x840EACC
	|-List<UnitySynchronizationContext.WorkRequest>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229D2C Offset: 0x8229D2C VA: 0x8229D2C
	|-List<ArraySegment<byte>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x822E85C Offset: 0x822E85C VA: 0x822E85C
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8233390 Offset: 0x8233390 VA: 0x8233390
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8237CA0 Offset: 0x8237CA0 VA: 0x8237CA0
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x823C608 Offset: 0x823C608 VA: 0x823C608
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8240F18 Offset: 0x8240F18 VA: 0x8240F18
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8245704 Offset: 0x8245704 VA: 0x8245704
	|-List<KeyValuePair<int, short>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8249EF0 Offset: 0x8249EF0 VA: 0x8249EF0
	|-List<KeyValuePair<int, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x824E818 Offset: 0x824E818 VA: 0x824E818
	|-List<KeyValuePair<int, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8253098 Offset: 0x8253098 VA: 0x8253098
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82579C0 Offset: 0x82579C0 VA: 0x82579C0
	|-List<KeyValuePair<long, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x825C364 Offset: 0x825C364 VA: 0x825C364
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8260CFC Offset: 0x8260CFC VA: 0x8260CFC
	|-List<KeyValuePair<object, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8265694 Offset: 0x8265694 VA: 0x8265694
	|-List<KeyValuePair<object, long>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x826A02C Offset: 0x826A02C VA: 0x826A02C
	|-List<KeyValuePair<object, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x826E9DC Offset: 0x826E9DC VA: 0x826E9DC
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8273398 Offset: 0x8273398 VA: 0x8273398
	|-List<KeyValuePair<float, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8277C18 Offset: 0x8277C18 VA: 0x8277C18
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x827C404 Offset: 0x827C404 VA: 0x827C404
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8280D2C Offset: 0x8280D2C VA: 0x8280D2C
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82855AC Offset: 0x82855AC VA: 0x82855AC
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x828A018 Offset: 0x828A018 VA: 0x828A018
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x828EC68 Offset: 0x828EC68 VA: 0x828EC68
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8293624 Offset: 0x8293624 VA: 0x8293624
	|-List<AnimatorClipInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8297F5C Offset: 0x8297F5C VA: 0x8297F5C
	|-List<AnimatorClipInfoEx>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x829C940 Offset: 0x829C940 VA: 0x829C940
	|-List<BoneWeight>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82A122C Offset: 0x82A122C VA: 0x82A122C
	|-List<bool>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82A5C9C Offset: 0x82A5C9C VA: 0x82A5C9C
	|-List<Bounds>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82AA640 Offset: 0x82AA640 VA: 0x82AA640
	|-List<byte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82AEE28 Offset: 0x82AEE28 VA: 0x82AEE28
	|-List<char>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82B388C Offset: 0x82B388C VA: 0x82B388C
	|-List<Color>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82B8214 Offset: 0x82B8214 VA: 0x82B8214
	|-List<Color32>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82BCFA0 Offset: 0x82BCFA0 VA: 0x82BCFA0
	|-List<CombineInstance>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82C1BE8 Offset: 0x82C1BE8 VA: 0x82C1BE8
	|-List<ConstraintSource>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82C64D8 Offset: 0x82C64D8 VA: 0x82C64D8
	|-List<double>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82CAFC4 Offset: 0x82CAFC4 VA: 0x82CAFC4
	|-List<EntityInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82CFAA0 Offset: 0x82CFAA0 VA: 0x82CFAA0
	|-List<FCoroutine>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82D4490 Offset: 0x82D4490 VA: 0x82D4490
	|-List<Frame>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82D9024 Offset: 0x82D9024 VA: 0x82D9024
	|-List<HMGPJFPFGNN>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82DD9C4 Offset: 0x82DD9C4 VA: 0x82DD9C4
	|-List<short>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82E21A8 Offset: 0x82E21A8 VA: 0x82E21A8
	|-List<int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82E6990 Offset: 0x82E6990 VA: 0x82E6990
	|-List<Int32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82EB178 Offset: 0x82EB178 VA: 0x82EB178
	|-List<long>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82EF95C Offset: 0x82EF95C VA: 0x82EF95C
	|-List<IntPtr>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82F4234 Offset: 0x82F4234 VA: 0x82F4234
	|-List<IntervalNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82F8D28 Offset: 0x82F8D28 VA: 0x82F8D28
	|-List<IntervalTreeNode>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x82FD960 Offset: 0x82FD960 VA: 0x82FD960
	|-List<Matrix4x4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8302358 Offset: 0x8302358 VA: 0x8302358
	|-List<object>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8306C8C Offset: 0x8306C8C VA: 0x8306C8C
	|-List<Playable>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x830B670 Offset: 0x830B670 VA: 0x830B670
	|-List<PlayableBinding>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x831024C Offset: 0x831024C VA: 0x831024C
	|-List<PropertyMetadata>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8314EDC Offset: 0x8314EDC VA: 0x8314EDC
	|-List<PropertyMetadata>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8319B18 Offset: 0x8319B18 VA: 0x8319B18
	|-List<Quaternion>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x831E740 Offset: 0x831E740 VA: 0x831E740
	|-List<RaycastHit>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83233C0 Offset: 0x83233C0 VA: 0x83233C0
	|-List<RaycastHit2D>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8327FF4 Offset: 0x8327FF4 VA: 0x8327FF4
	|-List<Rect>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x832C97C Offset: 0x832C97C VA: 0x832C97C
	|-List<ResourceID>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8331164 Offset: 0x8331164 VA: 0x8331164
	|-List<sbyte>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8335958 Offset: 0x8335958 VA: 0x8335958
	|-List<Scene>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x833A1C8 Offset: 0x833A1C8 VA: 0x833A1C8
	|-List<float>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x833EF8C Offset: 0x833EF8C VA: 0x833EF8C
	|-List<SphericalHarmonicsL2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8343D58 Offset: 0x8343D58 VA: 0x8343D58
	|-List<SubMeshDescriptor>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x837C20C Offset: 0x837C20C VA: 0x837C20C
	|-List<UGCBytecodeInstruction>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8381148 Offset: 0x8381148 VA: 0x8381148
	|-List<UIVertex>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8385D74 Offset: 0x8385D74 VA: 0x8385D74
	|-List<UInt128>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x838A5D8 Offset: 0x838A5D8 VA: 0x838A5D8
	|-List<ushort>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x838EDBC Offset: 0x838EDBC VA: 0x838EDBC
	|-List<uint>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83935A4 Offset: 0x83935A4 VA: 0x83935A4
	|-List<UInt32Enum>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8397D8C Offset: 0x8397D8C VA: 0x8397D8C
	|-List<ulong>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x839C694 Offset: 0x839C694 VA: 0x839C694
	|-List<Vector2>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83A0F2C Offset: 0x83A0F2C VA: 0x83A0F2C
	|-List<Vector2Int>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83A596C Offset: 0x83A596C VA: 0x83A596C
	|-List<Vector3>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83AA55C Offset: 0x83AA55C VA: 0x83AA55C
	|-List<Vector4>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83AEFCC Offset: 0x83AEFCC VA: 0x83AEFCC
	|-List<VertexAttributeDescriptor>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83B4F34 Offset: 0x83B4F34 VA: 0x83B4F34
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83BA724 Offset: 0x83BA724 VA: 0x83BA724
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83BF378 Offset: 0x83BF378 VA: 0x83BF378
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83C3EA4 Offset: 0x83C3EA4 VA: 0x83C3EA4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83C89BC Offset: 0x83C89BC VA: 0x83C89BC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83CD4AC Offset: 0x83CD4AC VA: 0x83CD4AC
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83D1E50 Offset: 0x83D1E50 VA: 0x83D1E50
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83D66C4 Offset: 0x83D66C4 VA: 0x83D66C4
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83DB02C Offset: 0x83DB02C VA: 0x83DB02C
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83E0034 Offset: 0x83E0034 VA: 0x83E0034
	|-List<ParticleSystem.Particle>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83E4EE0 Offset: 0x83E4EE0 VA: 0x83E4EE0
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83E98B0 Offset: 0x83E98B0 VA: 0x83E98B0
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83EE0A4 Offset: 0x83EE0A4 VA: 0x83EE0A4
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83F2B6C Offset: 0x83F2B6C VA: 0x83F2B6C
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83F7804 Offset: 0x83F7804 VA: 0x83F7804
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83FC2E4 Offset: 0x83FC2E4 VA: 0x83FC2E4
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8400CF8 Offset: 0x8400CF8 VA: 0x8400CF8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8405600 Offset: 0x8405600 VA: 0x8405600
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x8409F68 Offset: 0x8409F68 VA: 0x8409F68
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x840EB44 Offset: 0x840EB44 VA: 0x840EB44
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8229F38 Offset: 0x8229F38 VA: 0x8229F38
	|-List<ArraySegment<byte>>.Insert
	|
	|-RVA: 0x822EA90 Offset: 0x822EA90 VA: 0x822EA90
	|-List<IntervalTree.Entry<object>>.Insert
	|
	|-RVA: 0x82335B4 Offset: 0x82335B4 VA: 0x82335B4
	|-List<KeyValuePair<Bounds, object>>.Insert
	|
	|-RVA: 0x8237EA8 Offset: 0x8237EA8 VA: 0x8237EA8
	|-List<KeyValuePair<byte, uint>>.Insert
	|
	|-RVA: 0x823C82C Offset: 0x823C82C VA: 0x823C82C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Insert
	|
	|-RVA: 0x8241120 Offset: 0x8241120 VA: 0x8241120
	|-List<KeyValuePair<int, bool>>.Insert
	|
	|-RVA: 0x824590C Offset: 0x824590C VA: 0x824590C
	|-List<KeyValuePair<int, short>>.Insert
	|
	|-RVA: 0x824A0F8 Offset: 0x824A0F8 VA: 0x824A0F8
	|-List<KeyValuePair<int, int>>.Insert
	|
	|-RVA: 0x824EA24 Offset: 0x824EA24 VA: 0x824EA24
	|-List<KeyValuePair<int, object>>.Insert
	|
	|-RVA: 0x82532A0 Offset: 0x82532A0 VA: 0x82532A0
	|-List<KeyValuePair<int, uint>>.Insert
	|
	|-RVA: 0x8257BCC Offset: 0x8257BCC VA: 0x8257BCC
	|-List<KeyValuePair<long, object>>.Insert
	|
	|-RVA: 0x825C570 Offset: 0x825C570 VA: 0x825C570
	|-List<KeyValuePair<object, bool>>.Insert
	|
	|-RVA: 0x8260F08 Offset: 0x8260F08 VA: 0x8260F08
	|-List<KeyValuePair<object, int>>.Insert
	|
	|-RVA: 0x82658A0 Offset: 0x82658A0 VA: 0x82658A0
	|-List<KeyValuePair<object, long>>.Insert
	|
	|-RVA: 0x826A238 Offset: 0x826A238 VA: 0x826A238
	|-List<KeyValuePair<object, object>>.Insert
	|
	|-RVA: 0x826EBE8 Offset: 0x826EBE8 VA: 0x826EBE8
	|-List<KeyValuePair<ResourceID, object>>.Insert
	|
	|-RVA: 0x82735A4 Offset: 0x82735A4 VA: 0x82735A4
	|-List<KeyValuePair<float, object>>.Insert
	|
	|-RVA: 0x8277E20 Offset: 0x8277E20 VA: 0x8277E20
	|-List<KeyValuePair<uint, bool>>.Insert
	|
	|-RVA: 0x827C60C Offset: 0x827C60C VA: 0x827C60C
	|-List<KeyValuePair<uint, int>>.Insert
	|
	|-RVA: 0x8280F38 Offset: 0x8280F38 VA: 0x8280F38
	|-List<KeyValuePair<uint, object>>.Insert
	|
	|-RVA: 0x82857B4 Offset: 0x82857B4 VA: 0x82857B4
	|-List<KeyValuePair<uint, uint>>.Insert
	|
	|-RVA: 0x828A248 Offset: 0x828A248 VA: 0x828A248
	|-List<KeyValuePair<Vector3, float>>.Insert
	|
	|-RVA: 0x828EE9C Offset: 0x828EE9C VA: 0x828EE9C
	|-List<ValueTuple<object, object, float>>.Insert
	|
	|-RVA: 0x829382C Offset: 0x829382C VA: 0x829382C
	|-List<AnimatorClipInfo>.Insert
	|
	|-RVA: 0x829816C Offset: 0x829816C VA: 0x829816C
	|-List<AnimatorClipInfoEx>.Insert
	|
	|-RVA: 0x829CB64 Offset: 0x829CB64 VA: 0x829CB64
	|-List<BoneWeight>.Insert
	|
	|-RVA: 0x82A1434 Offset: 0x82A1434 VA: 0x82A1434
	|-List<bool>.Insert
	|
	|-RVA: 0x82A5ED0 Offset: 0x82A5ED0 VA: 0x82A5ED0
	|-List<Bounds>.Insert
	|
	|-RVA: 0x82AA848 Offset: 0x82AA848 VA: 0x82AA848
	|-List<byte>.Insert
	|
	|-RVA: 0x82AF030 Offset: 0x82AF030 VA: 0x82AF030
	|-List<char>.Insert
	|
	|-RVA: 0x82B3ABC Offset: 0x82B3ABC VA: 0x82B3ABC
	|-List<Color>.Insert
	|
	|-RVA: 0x82B841C Offset: 0x82B841C VA: 0x82B841C
	|-List<Color32>.Insert
	|
	|-RVA: 0x82BD200 Offset: 0x82BD200 VA: 0x82BD200
	|-List<CombineInstance>.Insert
	|
	|-RVA: 0x82C1DF4 Offset: 0x82C1DF4 VA: 0x82C1DF4
	|-List<ConstraintSource>.Insert
	|
	|-RVA: 0x82C66EC Offset: 0x82C66EC VA: 0x82C66EC
	|-List<double>.Insert
	|
	|-RVA: 0x82CB1F8 Offset: 0x82CB1F8 VA: 0x82CB1F8
	|-List<EntityInfo>.Insert
	|
	|-RVA: 0x82CFCAC Offset: 0x82CFCAC VA: 0x82CFCAC
	|-List<FCoroutine>.Insert
	|
	|-RVA: 0x82D46B4 Offset: 0x82D46B4 VA: 0x82D46B4
	|-List<Frame>.Insert
	|
	|-RVA: 0x82D9258 Offset: 0x82D9258 VA: 0x82D9258
	|-List<HMGPJFPFGNN>.Insert
	|
	|-RVA: 0x82DDBCC Offset: 0x82DDBCC VA: 0x82DDBCC
	|-List<short>.Insert
	|
	|-RVA: 0x82E23B0 Offset: 0x82E23B0 VA: 0x82E23B0
	|-List<int>.Insert
	|
	|-RVA: 0x82E6B98 Offset: 0x82E6B98 VA: 0x82E6B98
	|-List<Int32Enum>.Insert
	|
	|-RVA: 0x82EB380 Offset: 0x82EB380 VA: 0x82EB380
	|-List<long>.Insert
	|
	|-RVA: 0x82EFB64 Offset: 0x82EFB64 VA: 0x82EFB64
	|-List<IntPtr>.Insert
	|
	|-RVA: 0x82F4440 Offset: 0x82F4440 VA: 0x82F4440
	|-List<IntervalNode>.Insert
	|
	|-RVA: 0x82F8F5C Offset: 0x82F8F5C VA: 0x82F8F5C
	|-List<IntervalTreeNode>.Insert
	|
	|-RVA: 0x82FDB94 Offset: 0x82FDB94 VA: 0x82FDB94
	|-List<Matrix4x4>.Insert
	|
	|-RVA: 0x8302584 Offset: 0x8302584 VA: 0x8302584
	|-List<object>.Insert
	|
	|-RVA: 0x8306E98 Offset: 0x8306E98 VA: 0x8306E98
	|-List<Playable>.Insert
	|
	|-RVA: 0x830B894 Offset: 0x830B894 VA: 0x830B894
	|-List<PlayableBinding>.Insert
	|
	|-RVA: 0x8310480 Offset: 0x8310480 VA: 0x8310480
	|-List<PropertyMetadata>.Insert
	|
	|-RVA: 0x8315110 Offset: 0x8315110 VA: 0x8315110
	|-List<PropertyMetadata>.Insert
	|
	|-RVA: 0x8319D48 Offset: 0x8319D48 VA: 0x8319D48
	|-List<Quaternion>.Insert
	|
	|-RVA: 0x831E974 Offset: 0x831E974 VA: 0x831E974
	|-List<RaycastHit>.Insert
	|
	|-RVA: 0x83235F4 Offset: 0x83235F4 VA: 0x83235F4
	|-List<RaycastHit2D>.Insert
	|
	|-RVA: 0x8328224 Offset: 0x8328224 VA: 0x8328224
	|-List<Rect>.Insert
	|
	|-RVA: 0x832CB84 Offset: 0x832CB84 VA: 0x832CB84
	|-List<ResourceID>.Insert
	|
	|-RVA: 0x833136C Offset: 0x833136C VA: 0x833136C
	|-List<sbyte>.Insert
	|
	|-RVA: 0x8335B60 Offset: 0x8335B60 VA: 0x8335B60
	|-List<Scene>.Insert
	|
	|-RVA: 0x833A3DC Offset: 0x833A3DC VA: 0x833A3DC
	|-List<float>.Insert
	|
	|-RVA: 0x833F1EC Offset: 0x833F1EC VA: 0x833F1EC
	|-List<SphericalHarmonicsL2>.Insert
	|
	|-RVA: 0x8343F8C Offset: 0x8343F8C VA: 0x8343F8C
	|-List<SubMeshDescriptor>.Insert
	|
	|-RVA: 0x837C440 Offset: 0x837C440 VA: 0x837C440
	|-List<UGCBytecodeInstruction>.Insert
	|
	|-RVA: 0x83813A8 Offset: 0x83813A8 VA: 0x83813A8
	|-List<UIVertex>.Insert
	|
	|-RVA: 0x8385F80 Offset: 0x8385F80 VA: 0x8385F80
	|-List<UInt128>.Insert
	|
	|-RVA: 0x838A7E0 Offset: 0x838A7E0 VA: 0x838A7E0
	|-List<ushort>.Insert
	|
	|-RVA: 0x838EFC4 Offset: 0x838EFC4 VA: 0x838EFC4
	|-List<uint>.Insert
	|
	|-RVA: 0x83937AC Offset: 0x83937AC VA: 0x83937AC
	|-List<UInt32Enum>.Insert
	|
	|-RVA: 0x8397F94 Offset: 0x8397F94 VA: 0x8397F94
	|-List<ulong>.Insert
	|
	|-RVA: 0x839C8AC Offset: 0x839C8AC VA: 0x839C8AC
	|-List<Vector2>.Insert
	|
	|-RVA: 0x83A1134 Offset: 0x83A1134 VA: 0x83A1134
	|-List<Vector2Int>.Insert
	|
	|-RVA: 0x83A5B98 Offset: 0x83A5B98 VA: 0x83A5B98
	|-List<Vector3>.Insert
	|
	|-RVA: 0x83AA78C Offset: 0x83AA78C VA: 0x83AA78C
	|-List<Vector4>.Insert
	|
	|-RVA: 0x83AF1D8 Offset: 0x83AF1D8 VA: 0x83AF1D8
	|-List<VertexAttributeDescriptor>.Insert
	|
	|-RVA: 0x83B517C Offset: 0x83B517C VA: 0x83B517C
	|-List<__Il2CppFullySharedGenericType>.Insert
	|
	|-RVA: 0x83BA930 Offset: 0x83BA930 VA: 0x83BA930
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Insert
	|
	|-RVA: 0x83BF5BC Offset: 0x83BF5BC VA: 0x83BF5BC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Insert
	|
	|-RVA: 0x83C40B0 Offset: 0x83C40B0 VA: 0x83C40B0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Insert
	|
	|-RVA: 0x83C8BF0 Offset: 0x83C8BF0 VA: 0x83C8BF0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Insert
	|
	|-RVA: 0x83CD6B8 Offset: 0x83CD6B8 VA: 0x83CD6B8
	|-List<BeforeRenderHelper.OrderBlock>.Insert
	|
	|-RVA: 0x83D205C Offset: 0x83D205C VA: 0x83D205C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Insert
	|
	|-RVA: 0x83D68CC Offset: 0x83D68CC VA: 0x83D68CC
	|-List<GrassSystem.GrassBufferInfo>.Insert
	|
	|-RVA: 0x83DB250 Offset: 0x83DB250 VA: 0x83DB250
	|-List<LightmapStorage.RendererInfo>.Insert
	|
	|-RVA: 0x83E02A4 Offset: 0x83E02A4 VA: 0x83E02A4
	|-List<ParticleSystem.Particle>.Insert
	|
	|-RVA: 0x83E5114 Offset: 0x83E5114 VA: 0x83E5114
	|-List<Player.MHCOMBHKKMK>.Insert
	|
	|-RVA: 0x83E9AB8 Offset: 0x83E9AB8 VA: 0x83E9AB8
	|-List<PlayerAudioComponent.LACMABJNPLK>.Insert
	|
	|-RVA: 0x83EE2AC Offset: 0x83EE2AC VA: 0x83EE2AC
	|-List<RegexCharClass.SingleRange>.Insert
	|
	|-RVA: 0x83F2DA0 Offset: 0x83F2DA0 VA: 0x83F2DA0
	|-List<TimeNotificationBehaviour.NotificationEntry>.Insert
	|
	|-RVA: 0x83F7A38 Offset: 0x83F7A38 VA: 0x83F7A38
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Insert
	|
	|-RVA: 0x83FC4FC Offset: 0x83FC4FC VA: 0x83FC4FC
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Insert
	|
	|-RVA: 0x8400F1C Offset: 0x8400F1C VA: 0x8400F1C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Insert
	|
	|-RVA: 0x8405808 Offset: 0x8405808 VA: 0x8405808
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Insert
	|
	|-RVA: 0x840A18C Offset: 0x840A18C VA: 0x840A18C
	|-List<UIPanel.NativeDrawCallRange>.Insert
	|
	|-RVA: 0x840ED78 Offset: 0x840ED78 VA: 0x840ED78
	|-List<UnitySynchronizationContext.WorkRequest>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822A08C Offset: 0x822A08C VA: 0x822A08C
	|-List<ArraySegment<byte>>.System.Collections.IList.Insert
	|
	|-RVA: 0x822EBF0 Offset: 0x822EBF0 VA: 0x822EBF0
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8233710 Offset: 0x8233710 VA: 0x8233710
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8237FF0 Offset: 0x8237FF0 VA: 0x8237FF0
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x823C988 Offset: 0x823C988 VA: 0x823C988
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8241268 Offset: 0x8241268 VA: 0x8241268
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8245A54 Offset: 0x8245A54 VA: 0x8245A54
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Insert
	|
	|-RVA: 0x824A240 Offset: 0x824A240 VA: 0x824A240
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x824EB7C Offset: 0x824EB7C VA: 0x824EB7C
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x82533E8 Offset: 0x82533E8 VA: 0x82533E8
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8257D24 Offset: 0x8257D24 VA: 0x8257D24
	|-List<KeyValuePair<long, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x825C6C4 Offset: 0x825C6C4 VA: 0x825C6C4
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x826105C Offset: 0x826105C VA: 0x826105C
	|-List<KeyValuePair<object, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x82659F4 Offset: 0x82659F4 VA: 0x82659F4
	|-List<KeyValuePair<object, long>>.System.Collections.IList.Insert
	|
	|-RVA: 0x826A38C Offset: 0x826A38C VA: 0x826A38C
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x826ED40 Offset: 0x826ED40 VA: 0x826ED40
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x82736FC Offset: 0x82736FC VA: 0x82736FC
	|-List<KeyValuePair<float, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8277F68 Offset: 0x8277F68 VA: 0x8277F68
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.Insert
	|
	|-RVA: 0x827C754 Offset: 0x827C754 VA: 0x827C754
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8281090 Offset: 0x8281090 VA: 0x8281090
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.Insert
	|
	|-RVA: 0x82858FC Offset: 0x82858FC VA: 0x82858FC
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.Insert
	|
	|-RVA: 0x828A3A8 Offset: 0x828A3A8 VA: 0x828A3A8
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x828F000 Offset: 0x828F000 VA: 0x828F000
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.Insert
	|
	|-RVA: 0x8293974 Offset: 0x8293974 VA: 0x8293974
	|-List<AnimatorClipInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x82982C0 Offset: 0x82982C0 VA: 0x82982C0
	|-List<AnimatorClipInfoEx>.System.Collections.IList.Insert
	|
	|-RVA: 0x829CCB4 Offset: 0x829CCB4 VA: 0x829CCB4
	|-List<BoneWeight>.System.Collections.IList.Insert
	|
	|-RVA: 0x82A157C Offset: 0x82A157C VA: 0x82A157C
	|-List<bool>.System.Collections.IList.Insert
	|
	|-RVA: 0x82A6028 Offset: 0x82A6028 VA: 0x82A6028
	|-List<Bounds>.System.Collections.IList.Insert
	|
	|-RVA: 0x82AA990 Offset: 0x82AA990 VA: 0x82AA990
	|-List<byte>.System.Collections.IList.Insert
	|
	|-RVA: 0x82AF178 Offset: 0x82AF178 VA: 0x82AF178
	|-List<char>.System.Collections.IList.Insert
	|
	|-RVA: 0x82B3C1C Offset: 0x82B3C1C VA: 0x82B3C1C
	|-List<Color>.System.Collections.IList.Insert
	|
	|-RVA: 0x82B8564 Offset: 0x82B8564 VA: 0x82B8564
	|-List<Color32>.System.Collections.IList.Insert
	|
	|-RVA: 0x82BD358 Offset: 0x82BD358 VA: 0x82BD358
	|-List<CombineInstance>.System.Collections.IList.Insert
	|
	|-RVA: 0x82C1F48 Offset: 0x82C1F48 VA: 0x82C1F48
	|-List<ConstraintSource>.System.Collections.IList.Insert
	|
	|-RVA: 0x82C6834 Offset: 0x82C6834 VA: 0x82C6834
	|-List<double>.System.Collections.IList.Insert
	|
	|-RVA: 0x82CB358 Offset: 0x82CB358 VA: 0x82CB358
	|-List<EntityInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x82CFE00 Offset: 0x82CFE00 VA: 0x82CFE00
	|-List<FCoroutine>.System.Collections.IList.Insert
	|
	|-RVA: 0x82D4810 Offset: 0x82D4810 VA: 0x82D4810
	|-List<Frame>.System.Collections.IList.Insert
	|
	|-RVA: 0x82D93B0 Offset: 0x82D93B0 VA: 0x82D93B0
	|-List<HMGPJFPFGNN>.System.Collections.IList.Insert
	|
	|-RVA: 0x82DDD14 Offset: 0x82DDD14 VA: 0x82DDD14
	|-List<short>.System.Collections.IList.Insert
	|
	|-RVA: 0x82E24F8 Offset: 0x82E24F8 VA: 0x82E24F8
	|-List<int>.System.Collections.IList.Insert
	|
	|-RVA: 0x82E6CE0 Offset: 0x82E6CE0 VA: 0x82E6CE0
	|-List<Int32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x82EB4C8 Offset: 0x82EB4C8 VA: 0x82EB4C8
	|-List<long>.System.Collections.IList.Insert
	|
	|-RVA: 0x82EFCAC Offset: 0x82EFCAC VA: 0x82EFCAC
	|-List<IntPtr>.System.Collections.IList.Insert
	|
	|-RVA: 0x82F458C Offset: 0x82F458C VA: 0x82F458C
	|-List<IntervalNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x82F90B4 Offset: 0x82F90B4 VA: 0x82F90B4
	|-List<IntervalTreeNode>.System.Collections.IList.Insert
	|
	|-RVA: 0x82FDCEC Offset: 0x82FDCEC VA: 0x82FDCEC
	|-List<Matrix4x4>.System.Collections.IList.Insert
	|
	|-RVA: 0x83026D4 Offset: 0x83026D4 VA: 0x83026D4
	|-List<object>.System.Collections.IList.Insert
	|
	|-RVA: 0x8306FE4 Offset: 0x8306FE4 VA: 0x8306FE4
	|-List<Playable>.System.Collections.IList.Insert
	|
	|-RVA: 0x830B9F0 Offset: 0x830B9F0 VA: 0x830B9F0
	|-List<PlayableBinding>.System.Collections.IList.Insert
	|
	|-RVA: 0x83105E4 Offset: 0x83105E4 VA: 0x83105E4
	|-List<PropertyMetadata>.System.Collections.IList.Insert
	|
	|-RVA: 0x8315274 Offset: 0x8315274 VA: 0x8315274
	|-List<PropertyMetadata>.System.Collections.IList.Insert
	|
	|-RVA: 0x8319EA8 Offset: 0x8319EA8 VA: 0x8319EA8
	|-List<Quaternion>.System.Collections.IList.Insert
	|
	|-RVA: 0x831EAD4 Offset: 0x831EAD4 VA: 0x831EAD4
	|-List<RaycastHit>.System.Collections.IList.Insert
	|
	|-RVA: 0x832374C Offset: 0x832374C VA: 0x832374C
	|-List<RaycastHit2D>.System.Collections.IList.Insert
	|
	|-RVA: 0x8328384 Offset: 0x8328384 VA: 0x8328384
	|-List<Rect>.System.Collections.IList.Insert
	|
	|-RVA: 0x832CCCC Offset: 0x832CCCC VA: 0x832CCCC
	|-List<ResourceID>.System.Collections.IList.Insert
	|
	|-RVA: 0x83314B4 Offset: 0x83314B4 VA: 0x83314B4
	|-List<sbyte>.System.Collections.IList.Insert
	|
	|-RVA: 0x8335CA8 Offset: 0x8335CA8 VA: 0x8335CA8
	|-List<Scene>.System.Collections.IList.Insert
	|
	|-RVA: 0x833A524 Offset: 0x833A524 VA: 0x833A524
	|-List<float>.System.Collections.IList.Insert
	|
	|-RVA: 0x833F344 Offset: 0x833F344 VA: 0x833F344
	|-List<SphericalHarmonicsL2>.System.Collections.IList.Insert
	|
	|-RVA: 0x83440E4 Offset: 0x83440E4 VA: 0x83440E4
	|-List<SubMeshDescriptor>.System.Collections.IList.Insert
	|
	|-RVA: 0x837C598 Offset: 0x837C598 VA: 0x837C598
	|-List<UGCBytecodeInstruction>.System.Collections.IList.Insert
	|
	|-RVA: 0x8381500 Offset: 0x8381500 VA: 0x8381500
	|-List<UIVertex>.System.Collections.IList.Insert
	|
	|-RVA: 0x83860CC Offset: 0x83860CC VA: 0x83860CC
	|-List<UInt128>.System.Collections.IList.Insert
	|
	|-RVA: 0x838A928 Offset: 0x838A928 VA: 0x838A928
	|-List<ushort>.System.Collections.IList.Insert
	|
	|-RVA: 0x838F10C Offset: 0x838F10C VA: 0x838F10C
	|-List<uint>.System.Collections.IList.Insert
	|
	|-RVA: 0x83938F4 Offset: 0x83938F4 VA: 0x83938F4
	|-List<UInt32Enum>.System.Collections.IList.Insert
	|
	|-RVA: 0x83980DC Offset: 0x83980DC VA: 0x83980DC
	|-List<ulong>.System.Collections.IList.Insert
	|
	|-RVA: 0x839C9F8 Offset: 0x839C9F8 VA: 0x839C9F8
	|-List<Vector2>.System.Collections.IList.Insert
	|
	|-RVA: 0x83A127C Offset: 0x83A127C VA: 0x83A127C
	|-List<Vector2Int>.System.Collections.IList.Insert
	|
	|-RVA: 0x83A5CF8 Offset: 0x83A5CF8 VA: 0x83A5CF8
	|-List<Vector3>.System.Collections.IList.Insert
	|
	|-RVA: 0x83AA8EC Offset: 0x83AA8EC VA: 0x83AA8EC
	|-List<Vector4>.System.Collections.IList.Insert
	|
	|-RVA: 0x83AF324 Offset: 0x83AF324 VA: 0x83AF324
	|-List<VertexAttributeDescriptor>.System.Collections.IList.Insert
	|
	|-RVA: 0x83B53F4 Offset: 0x83B53F4 VA: 0x83B53F4
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.Insert
	|
	|-RVA: 0x83BAA88 Offset: 0x83BAA88 VA: 0x83BAA88
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Insert
	|
	|-RVA: 0x83BF720 Offset: 0x83BF720 VA: 0x83BF720
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Insert
	|
	|-RVA: 0x83C41FC Offset: 0x83C41FC VA: 0x83C41FC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Insert
	|
	|-RVA: 0x83C8D48 Offset: 0x83C8D48 VA: 0x83C8D48
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x83CD810 Offset: 0x83CD810 VA: 0x83CD810
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Insert
	|
	|-RVA: 0x83D21B0 Offset: 0x83D21B0 VA: 0x83D21B0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Insert
	|
	|-RVA: 0x83D6A14 Offset: 0x83D6A14 VA: 0x83D6A14
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x83DB3AC Offset: 0x83DB3AC VA: 0x83DB3AC
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.Insert
	|
	|-RVA: 0x83E03FC Offset: 0x83E03FC VA: 0x83E03FC
	|-List<ParticleSystem.Particle>.System.Collections.IList.Insert
	|
	|-RVA: 0x83E5278 Offset: 0x83E5278 VA: 0x83E5278
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.Insert
	|
	|-RVA: 0x83E9C00 Offset: 0x83E9C00 VA: 0x83E9C00
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Insert
	|
	|-RVA: 0x83EE3F4 Offset: 0x83EE3F4 VA: 0x83EE3F4
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.Insert
	|
	|-RVA: 0x83F2F04 Offset: 0x83F2F04 VA: 0x83F2F04
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x83F7B9C Offset: 0x83F7B9C VA: 0x83F7B9C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Insert
	|
	|-RVA: 0x83FC648 Offset: 0x83FC648 VA: 0x83FC648
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Insert
	|
	|-RVA: 0x8401078 Offset: 0x8401078 VA: 0x8401078
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Insert
	|
	|-RVA: 0x8405950 Offset: 0x8405950 VA: 0x8405950
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Insert
	|
	|-RVA: 0x840A2E8 Offset: 0x840A2E8 VA: 0x840A2E8
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.Insert
	|
	|-RVA: 0x840EEDC Offset: 0x840EEDC VA: 0x840EEDC
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1
	public void InsertRange(int index, IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822A25C Offset: 0x822A25C VA: 0x822A25C
	|-List<ArraySegment<byte>>.InsertRange
	|
	|-RVA: 0x822EDE4 Offset: 0x822EDE4 VA: 0x822EDE4
	|-List<IntervalTree.Entry<object>>.InsertRange
	|
	|-RVA: 0x82338F4 Offset: 0x82338F4 VA: 0x82338F4
	|-List<KeyValuePair<Bounds, object>>.InsertRange
	|
	|-RVA: 0x82381BC Offset: 0x82381BC VA: 0x82381BC
	|-List<KeyValuePair<byte, uint>>.InsertRange
	|
	|-RVA: 0x823CB6C Offset: 0x823CB6C VA: 0x823CB6C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.InsertRange
	|
	|-RVA: 0x8241434 Offset: 0x8241434 VA: 0x8241434
	|-List<KeyValuePair<int, bool>>.InsertRange
	|
	|-RVA: 0x8245C20 Offset: 0x8245C20 VA: 0x8245C20
	|-List<KeyValuePair<int, short>>.InsertRange
	|
	|-RVA: 0x824A40C Offset: 0x824A40C VA: 0x824A40C
	|-List<KeyValuePair<int, int>>.InsertRange
	|
	|-RVA: 0x824ED4C Offset: 0x824ED4C VA: 0x824ED4C
	|-List<KeyValuePair<int, object>>.InsertRange
	|
	|-RVA: 0x82535B4 Offset: 0x82535B4 VA: 0x82535B4
	|-List<KeyValuePair<int, uint>>.InsertRange
	|
	|-RVA: 0x8257EF4 Offset: 0x8257EF4 VA: 0x8257EF4
	|-List<KeyValuePair<long, object>>.InsertRange
	|
	|-RVA: 0x825C894 Offset: 0x825C894 VA: 0x825C894
	|-List<KeyValuePair<object, bool>>.InsertRange
	|
	|-RVA: 0x826122C Offset: 0x826122C VA: 0x826122C
	|-List<KeyValuePair<object, int>>.InsertRange
	|
	|-RVA: 0x8265BC4 Offset: 0x8265BC4 VA: 0x8265BC4
	|-List<KeyValuePair<object, long>>.InsertRange
	|
	|-RVA: 0x826A55C Offset: 0x826A55C VA: 0x826A55C
	|-List<KeyValuePair<object, object>>.InsertRange
	|
	|-RVA: 0x826EF10 Offset: 0x826EF10 VA: 0x826EF10
	|-List<KeyValuePair<ResourceID, object>>.InsertRange
	|
	|-RVA: 0x82738CC Offset: 0x82738CC VA: 0x82738CC
	|-List<KeyValuePair<float, object>>.InsertRange
	|
	|-RVA: 0x8278134 Offset: 0x8278134 VA: 0x8278134
	|-List<KeyValuePair<uint, bool>>.InsertRange
	|
	|-RVA: 0x827C920 Offset: 0x827C920 VA: 0x827C920
	|-List<KeyValuePair<uint, int>>.InsertRange
	|
	|-RVA: 0x8281260 Offset: 0x8281260 VA: 0x8281260
	|-List<KeyValuePair<uint, object>>.InsertRange
	|
	|-RVA: 0x8285AC8 Offset: 0x8285AC8 VA: 0x8285AC8
	|-List<KeyValuePair<uint, uint>>.InsertRange
	|
	|-RVA: 0x828A59C Offset: 0x828A59C VA: 0x828A59C
	|-List<KeyValuePair<Vector3, float>>.InsertRange
	|
	|-RVA: 0x828F1F4 Offset: 0x828F1F4 VA: 0x828F1F4
	|-List<ValueTuple<object, object, float>>.InsertRange
	|
	|-RVA: 0x8293B40 Offset: 0x8293B40 VA: 0x8293B40
	|-List<AnimatorClipInfo>.InsertRange
	|
	|-RVA: 0x8298494 Offset: 0x8298494 VA: 0x8298494
	|-List<AnimatorClipInfoEx>.InsertRange
	|
	|-RVA: 0x829CE98 Offset: 0x829CE98 VA: 0x829CE98
	|-List<BoneWeight>.InsertRange
	|
	|-RVA: 0x82A1748 Offset: 0x82A1748 VA: 0x82A1748
	|-List<bool>.InsertRange
	|
	|-RVA: 0x82A621C Offset: 0x82A621C VA: 0x82A621C
	|-List<Bounds>.InsertRange
	|
	|-RVA: 0x82AAB5C Offset: 0x82AAB5C VA: 0x82AAB5C
	|-List<byte>.InsertRange
	|
	|-RVA: 0x82AF344 Offset: 0x82AF344 VA: 0x82AF344
	|-List<char>.InsertRange
	|
	|-RVA: 0x82B3E10 Offset: 0x82B3E10 VA: 0x82B3E10
	|-List<Color>.InsertRange
	|
	|-RVA: 0x82B8730 Offset: 0x82B8730 VA: 0x82B8730
	|-List<Color32>.InsertRange
	|
	|-RVA: 0x82BD56C Offset: 0x82BD56C VA: 0x82BD56C
	|-List<CombineInstance>.InsertRange
	|
	|-RVA: 0x82C2118 Offset: 0x82C2118 VA: 0x82C2118
	|-List<ConstraintSource>.InsertRange
	|
	|-RVA: 0x82C6A0C Offset: 0x82C6A0C VA: 0x82C6A0C
	|-List<double>.InsertRange
	|
	|-RVA: 0x82CB54C Offset: 0x82CB54C VA: 0x82CB54C
	|-List<EntityInfo>.InsertRange
	|
	|-RVA: 0x82CFFD0 Offset: 0x82CFFD0 VA: 0x82CFFD0
	|-List<FCoroutine>.InsertRange
	|
	|-RVA: 0x82D49F4 Offset: 0x82D49F4 VA: 0x82D49F4
	|-List<Frame>.InsertRange
	|
	|-RVA: 0x82D95A4 Offset: 0x82D95A4 VA: 0x82D95A4
	|-List<HMGPJFPFGNN>.InsertRange
	|
	|-RVA: 0x82DDEE0 Offset: 0x82DDEE0 VA: 0x82DDEE0
	|-List<short>.InsertRange
	|
	|-RVA: 0x82E26C4 Offset: 0x82E26C4 VA: 0x82E26C4
	|-List<int>.InsertRange
	|
	|-RVA: 0x82E6EAC Offset: 0x82E6EAC VA: 0x82E6EAC
	|-List<Int32Enum>.InsertRange
	|
	|-RVA: 0x82EB694 Offset: 0x82EB694 VA: 0x82EB694
	|-List<long>.InsertRange
	|
	|-RVA: 0x82EFE78 Offset: 0x82EFE78 VA: 0x82EFE78
	|-List<IntPtr>.InsertRange
	|
	|-RVA: 0x82F475C Offset: 0x82F475C VA: 0x82F475C
	|-List<IntervalNode>.InsertRange
	|
	|-RVA: 0x82F92A8 Offset: 0x82F92A8 VA: 0x82F92A8
	|-List<IntervalTreeNode>.InsertRange
	|
	|-RVA: 0x82FDEE0 Offset: 0x82FDEE0 VA: 0x82FDEE0
	|-List<Matrix4x4>.InsertRange
	|
	|-RVA: 0x83028A8 Offset: 0x83028A8 VA: 0x83028A8
	|-List<object>.InsertRange
	|
	|-RVA: 0x83071B4 Offset: 0x83071B4 VA: 0x83071B4
	|-List<Playable>.InsertRange
	|
	|-RVA: 0x830BBD4 Offset: 0x830BBD4 VA: 0x830BBD4
	|-List<PlayableBinding>.InsertRange
	|
	|-RVA: 0x83107D8 Offset: 0x83107D8 VA: 0x83107D8
	|-List<PropertyMetadata>.InsertRange
	|
	|-RVA: 0x8315468 Offset: 0x8315468 VA: 0x8315468
	|-List<PropertyMetadata>.InsertRange
	|
	|-RVA: 0x831A09C Offset: 0x831A09C VA: 0x831A09C
	|-List<Quaternion>.InsertRange
	|
	|-RVA: 0x831ECC8 Offset: 0x831ECC8 VA: 0x831ECC8
	|-List<RaycastHit>.InsertRange
	|
	|-RVA: 0x8323940 Offset: 0x8323940 VA: 0x8323940
	|-List<RaycastHit2D>.InsertRange
	|
	|-RVA: 0x8328578 Offset: 0x8328578 VA: 0x8328578
	|-List<Rect>.InsertRange
	|
	|-RVA: 0x832CE98 Offset: 0x832CE98 VA: 0x832CE98
	|-List<ResourceID>.InsertRange
	|
	|-RVA: 0x8331680 Offset: 0x8331680 VA: 0x8331680
	|-List<sbyte>.InsertRange
	|
	|-RVA: 0x8335E74 Offset: 0x8335E74 VA: 0x8335E74
	|-List<Scene>.InsertRange
	|
	|-RVA: 0x833A6FC Offset: 0x833A6FC VA: 0x833A6FC
	|-List<float>.InsertRange
	|
	|-RVA: 0x833F558 Offset: 0x833F558 VA: 0x833F558
	|-List<SphericalHarmonicsL2>.InsertRange
	|
	|-RVA: 0x83442D8 Offset: 0x83442D8 VA: 0x83442D8
	|-List<SubMeshDescriptor>.InsertRange
	|
	|-RVA: 0x837C78C Offset: 0x837C78C VA: 0x837C78C
	|-List<UGCBytecodeInstruction>.InsertRange
	|
	|-RVA: 0x8381714 Offset: 0x8381714 VA: 0x8381714
	|-List<UIVertex>.InsertRange
	|
	|-RVA: 0x838629C Offset: 0x838629C VA: 0x838629C
	|-List<UInt128>.InsertRange
	|
	|-RVA: 0x838AAF4 Offset: 0x838AAF4 VA: 0x838AAF4
	|-List<ushort>.InsertRange
	|
	|-RVA: 0x838F2D8 Offset: 0x838F2D8 VA: 0x838F2D8
	|-List<uint>.InsertRange
	|
	|-RVA: 0x8393AC0 Offset: 0x8393AC0 VA: 0x8393AC0
	|-List<UInt32Enum>.InsertRange
	|
	|-RVA: 0x83982A8 Offset: 0x83982A8 VA: 0x83982A8
	|-List<ulong>.InsertRange
	|
	|-RVA: 0x839CBD4 Offset: 0x839CBD4 VA: 0x839CBD4
	|-List<Vector2>.InsertRange
	|
	|-RVA: 0x83A1448 Offset: 0x83A1448 VA: 0x83A1448
	|-List<Vector2Int>.InsertRange
	|
	|-RVA: 0x83A5EE8 Offset: 0x83A5EE8 VA: 0x83A5EE8
	|-List<Vector3>.InsertRange
	|
	|-RVA: 0x83AAAE0 Offset: 0x83AAAE0 VA: 0x83AAAE0
	|-List<Vector4>.InsertRange
	|
	|-RVA: 0x83AF4F4 Offset: 0x83AF4F4 VA: 0x83AF4F4
	|-List<VertexAttributeDescriptor>.InsertRange
	|
	|-RVA: 0x83B56C4 Offset: 0x83B56C4 VA: 0x83B56C4
	|-List<__Il2CppFullySharedGenericType>.InsertRange
	|
	|-RVA: 0x83BAC58 Offset: 0x83BAC58 VA: 0x83BAC58
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.InsertRange
	|
	|-RVA: 0x83BF918 Offset: 0x83BF918 VA: 0x83BF918
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.InsertRange
	|
	|-RVA: 0x83C43CC Offset: 0x83C43CC VA: 0x83C43CC
	|-List<AdminAbuseChatHistoryFeed.StableKey>.InsertRange
	|
	|-RVA: 0x83C8F3C Offset: 0x83C8F3C VA: 0x83C8F3C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.InsertRange
	|
	|-RVA: 0x83CD9E0 Offset: 0x83CD9E0 VA: 0x83CD9E0
	|-List<BeforeRenderHelper.OrderBlock>.InsertRange
	|
	|-RVA: 0x83D2380 Offset: 0x83D2380 VA: 0x83D2380
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.InsertRange
	|
	|-RVA: 0x83D6BE0 Offset: 0x83D6BE0 VA: 0x83D6BE0
	|-List<GrassSystem.GrassBufferInfo>.InsertRange
	|
	|-RVA: 0x83DB590 Offset: 0x83DB590 VA: 0x83DB590
	|-List<LightmapStorage.RendererInfo>.InsertRange
	|
	|-RVA: 0x83E0620 Offset: 0x83E0620 VA: 0x83E0620
	|-List<ParticleSystem.Particle>.InsertRange
	|
	|-RVA: 0x83E546C Offset: 0x83E546C VA: 0x83E546C
	|-List<Player.MHCOMBHKKMK>.InsertRange
	|
	|-RVA: 0x83E9DCC Offset: 0x83E9DCC VA: 0x83E9DCC
	|-List<PlayerAudioComponent.LACMABJNPLK>.InsertRange
	|
	|-RVA: 0x83EE5C0 Offset: 0x83EE5C0 VA: 0x83EE5C0
	|-List<RegexCharClass.SingleRange>.InsertRange
	|
	|-RVA: 0x83F30F8 Offset: 0x83F30F8 VA: 0x83F30F8
	|-List<TimeNotificationBehaviour.NotificationEntry>.InsertRange
	|
	|-RVA: 0x83F7D90 Offset: 0x83F7D90 VA: 0x83F7D90
	|-List<UGCAssetProviderStore.IndexFileCandidate>.InsertRange
	|
	|-RVA: 0x83FC824 Offset: 0x83FC824 VA: 0x83FC824
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.InsertRange
	|
	|-RVA: 0x840125C Offset: 0x840125C VA: 0x840125C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.InsertRange
	|
	|-RVA: 0x8405B1C Offset: 0x8405B1C VA: 0x8405B1C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.InsertRange
	|
	|-RVA: 0x840A4CC Offset: 0x840A4CC VA: 0x840A4CC
	|-List<UIPanel.NativeDrawCallRange>.InsertRange
	|
	|-RVA: 0x840F0D0 Offset: 0x840F0D0 VA: 0x840F0D0
	|-List<UnitySynchronizationContext.WorkRequest>.InsertRange
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822A9AC Offset: 0x822A9AC VA: 0x822A9AC
	|-List<ArraySegment<byte>>.LastIndexOf
	|
	|-RVA: 0x822F548 Offset: 0x822F548 VA: 0x822F548
	|-List<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x8234048 Offset: 0x8234048 VA: 0x8234048
	|-List<KeyValuePair<Bounds, object>>.LastIndexOf
	|
	|-RVA: 0x8238904 Offset: 0x8238904 VA: 0x8238904
	|-List<KeyValuePair<byte, uint>>.LastIndexOf
	|
	|-RVA: 0x823D2C0 Offset: 0x823D2C0 VA: 0x823D2C0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.LastIndexOf
	|
	|-RVA: 0x8241B7C Offset: 0x8241B7C VA: 0x8241B7C
	|-List<KeyValuePair<int, bool>>.LastIndexOf
	|
	|-RVA: 0x8246368 Offset: 0x8246368 VA: 0x8246368
	|-List<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x824AB54 Offset: 0x824AB54 VA: 0x824AB54
	|-List<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x824F49C Offset: 0x824F49C VA: 0x824F49C
	|-List<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x8253CFC Offset: 0x8253CFC VA: 0x8253CFC
	|-List<KeyValuePair<int, uint>>.LastIndexOf
	|
	|-RVA: 0x8258644 Offset: 0x8258644 VA: 0x8258644
	|-List<KeyValuePair<long, object>>.LastIndexOf
	|
	|-RVA: 0x825CFE4 Offset: 0x825CFE4 VA: 0x825CFE4
	|-List<KeyValuePair<object, bool>>.LastIndexOf
	|
	|-RVA: 0x826197C Offset: 0x826197C VA: 0x826197C
	|-List<KeyValuePair<object, int>>.LastIndexOf
	|
	|-RVA: 0x8266314 Offset: 0x8266314 VA: 0x8266314
	|-List<KeyValuePair<object, long>>.LastIndexOf
	|
	|-RVA: 0x826ACAC Offset: 0x826ACAC VA: 0x826ACAC
	|-List<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x826F660 Offset: 0x826F660 VA: 0x826F660
	|-List<KeyValuePair<ResourceID, object>>.LastIndexOf
	|
	|-RVA: 0x827401C Offset: 0x827401C VA: 0x827401C
	|-List<KeyValuePair<float, object>>.LastIndexOf
	|
	|-RVA: 0x827887C Offset: 0x827887C VA: 0x827887C
	|-List<KeyValuePair<uint, bool>>.LastIndexOf
	|
	|-RVA: 0x827D068 Offset: 0x827D068 VA: 0x827D068
	|-List<KeyValuePair<uint, int>>.LastIndexOf
	|
	|-RVA: 0x82819B0 Offset: 0x82819B0 VA: 0x82819B0
	|-List<KeyValuePair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x8286210 Offset: 0x8286210 VA: 0x8286210
	|-List<KeyValuePair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x828AD0C Offset: 0x828AD0C VA: 0x828AD0C
	|-List<KeyValuePair<Vector3, float>>.LastIndexOf
	|
	|-RVA: 0x828F958 Offset: 0x828F958 VA: 0x828F958
	|-List<ValueTuple<object, object, float>>.LastIndexOf
	|
	|-RVA: 0x8294288 Offset: 0x8294288 VA: 0x8294288
	|-List<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x8298BE4 Offset: 0x8298BE4 VA: 0x8298BE4
	|-List<AnimatorClipInfoEx>.LastIndexOf
	|
	|-RVA: 0x829D5EC Offset: 0x829D5EC VA: 0x829D5EC
	|-List<BoneWeight>.LastIndexOf
	|
	|-RVA: 0x82A1E8C Offset: 0x82A1E8C VA: 0x82A1E8C
	|-List<bool>.LastIndexOf
	|
	|-RVA: 0x82A6980 Offset: 0x82A6980 VA: 0x82A6980
	|-List<Bounds>.LastIndexOf
	|
	|-RVA: 0x82AB2A0 Offset: 0x82AB2A0 VA: 0x82AB2A0
	|-List<byte>.LastIndexOf
	|
	|-RVA: 0x82AFA88 Offset: 0x82AFA88 VA: 0x82AFA88
	|-List<char>.LastIndexOf
	|
	|-RVA: 0x82B4580 Offset: 0x82B4580 VA: 0x82B4580
	|-List<Color>.LastIndexOf
	|
	|-RVA: 0x82B8E78 Offset: 0x82B8E78 VA: 0x82B8E78
	|-List<Color32>.LastIndexOf
	|
	|-RVA: 0x82BDCF8 Offset: 0x82BDCF8 VA: 0x82BDCF8
	|-List<CombineInstance>.LastIndexOf
	|
	|-RVA: 0x82C2868 Offset: 0x82C2868 VA: 0x82C2868
	|-List<ConstraintSource>.LastIndexOf
	|
	|-RVA: 0x82C7158 Offset: 0x82C7158 VA: 0x82C7158
	|-List<double>.LastIndexOf
	|
	|-RVA: 0x82CBCB0 Offset: 0x82CBCB0 VA: 0x82CBCB0
	|-List<EntityInfo>.LastIndexOf
	|
	|-RVA: 0x82D0720 Offset: 0x82D0720 VA: 0x82D0720
	|-List<FCoroutine>.LastIndexOf
	|
	|-RVA: 0x82D5148 Offset: 0x82D5148 VA: 0x82D5148
	|-List<Frame>.LastIndexOf
	|
	|-RVA: 0x82D9D08 Offset: 0x82D9D08 VA: 0x82D9D08
	|-List<HMGPJFPFGNN>.LastIndexOf
	|
	|-RVA: 0x82DE624 Offset: 0x82DE624 VA: 0x82DE624
	|-List<short>.LastIndexOf
	|
	|-RVA: 0x82E2E08 Offset: 0x82E2E08 VA: 0x82E2E08
	|-List<int>.LastIndexOf
	|
	|-RVA: 0x82E75F0 Offset: 0x82E75F0 VA: 0x82E75F0
	|-List<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x82EBDD8 Offset: 0x82EBDD8 VA: 0x82EBDD8
	|-List<long>.LastIndexOf
	|
	|-RVA: 0x82F05BC Offset: 0x82F05BC VA: 0x82F05BC
	|-List<IntPtr>.LastIndexOf
	|
	|-RVA: 0x82F4EAC Offset: 0x82F4EAC VA: 0x82F4EAC
	|-List<IntervalNode>.LastIndexOf
	|
	|-RVA: 0x82F9A0C Offset: 0x82F9A0C VA: 0x82F9A0C
	|-List<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x82FE644 Offset: 0x82FE644 VA: 0x82FE644
	|-List<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x8302FEC Offset: 0x8302FEC VA: 0x8302FEC
	|-List<object>.LastIndexOf
	|
	|-RVA: 0x8307904 Offset: 0x8307904 VA: 0x8307904
	|-List<Playable>.LastIndexOf
	|
	|-RVA: 0x830C328 Offset: 0x830C328 VA: 0x830C328
	|-List<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x8310F3C Offset: 0x8310F3C VA: 0x8310F3C
	|-List<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x8315BCC Offset: 0x8315BCC VA: 0x8315BCC
	|-List<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x831A80C Offset: 0x831A80C VA: 0x831A80C
	|-List<Quaternion>.LastIndexOf
	|
	|-RVA: 0x831F42C Offset: 0x831F42C VA: 0x831F42C
	|-List<RaycastHit>.LastIndexOf
	|
	|-RVA: 0x83240A4 Offset: 0x83240A4 VA: 0x83240A4
	|-List<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x8328CE8 Offset: 0x8328CE8 VA: 0x8328CE8
	|-List<Rect>.LastIndexOf
	|
	|-RVA: 0x832D5E0 Offset: 0x832D5E0 VA: 0x832D5E0
	|-List<ResourceID>.LastIndexOf
	|
	|-RVA: 0x8331DC4 Offset: 0x8331DC4 VA: 0x8331DC4
	|-List<sbyte>.LastIndexOf
	|
	|-RVA: 0x83365BC Offset: 0x83365BC VA: 0x83365BC
	|-List<Scene>.LastIndexOf
	|
	|-RVA: 0x833AE48 Offset: 0x833AE48 VA: 0x833AE48
	|-List<float>.LastIndexOf
	|
	|-RVA: 0x833FCE8 Offset: 0x833FCE8 VA: 0x833FCE8
	|-List<SphericalHarmonicsL2>.LastIndexOf
	|
	|-RVA: 0x8344A3C Offset: 0x8344A3C VA: 0x8344A3C
	|-List<SubMeshDescriptor>.LastIndexOf
	|
	|-RVA: 0x837CEF0 Offset: 0x837CEF0 VA: 0x837CEF0
	|-List<UGCBytecodeInstruction>.LastIndexOf
	|
	|-RVA: 0x8381EA4 Offset: 0x8381EA4 VA: 0x8381EA4
	|-List<UIVertex>.LastIndexOf
	|
	|-RVA: 0x83869EC Offset: 0x83869EC VA: 0x83869EC
	|-List<UInt128>.LastIndexOf
	|
	|-RVA: 0x838B238 Offset: 0x838B238 VA: 0x838B238
	|-List<ushort>.LastIndexOf
	|
	|-RVA: 0x838FA1C Offset: 0x838FA1C VA: 0x838FA1C
	|-List<uint>.LastIndexOf
	|
	|-RVA: 0x8394204 Offset: 0x8394204 VA: 0x8394204
	|-List<UInt32Enum>.LastIndexOf
	|
	|-RVA: 0x83989EC Offset: 0x83989EC VA: 0x83989EC
	|-List<ulong>.LastIndexOf
	|
	|-RVA: 0x839D32C Offset: 0x839D32C VA: 0x839D32C
	|-List<Vector2>.LastIndexOf
	|
	|-RVA: 0x83A1B90 Offset: 0x83A1B90 VA: 0x83A1B90
	|-List<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x83A6650 Offset: 0x83A6650 VA: 0x83A6650
	|-List<Vector3>.LastIndexOf
	|
	|-RVA: 0x83AB250 Offset: 0x83AB250 VA: 0x83AB250
	|-List<Vector4>.LastIndexOf
	|
	|-RVA: 0x83AFC44 Offset: 0x83AFC44 VA: 0x83AFC44
	|-List<VertexAttributeDescriptor>.LastIndexOf
	|
	|-RVA: 0x83B5F0C Offset: 0x83B5F0C VA: 0x83B5F0C
	|-List<__Il2CppFullySharedGenericType>.LastIndexOf
	|
	|-RVA: 0x83BB3A8 Offset: 0x83BB3A8 VA: 0x83BB3A8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.LastIndexOf
	|
	|-RVA: 0x83C0088 Offset: 0x83C0088 VA: 0x83C0088
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.LastIndexOf
	|
	|-RVA: 0x83C4B1C Offset: 0x83C4B1C VA: 0x83C4B1C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.LastIndexOf
	|
	|-RVA: 0x83C96A0 Offset: 0x83C96A0 VA: 0x83C96A0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x83CE130 Offset: 0x83CE130 VA: 0x83CE130
	|-List<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x83D2AD0 Offset: 0x83D2AD0 VA: 0x83D2AD0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.LastIndexOf
	|
	|-RVA: 0x83D7328 Offset: 0x83D7328 VA: 0x83D7328
	|-List<GrassSystem.GrassBufferInfo>.LastIndexOf
	|
	|-RVA: 0x83DBCE4 Offset: 0x83DBCE4 VA: 0x83DBCE4
	|-List<LightmapStorage.RendererInfo>.LastIndexOf
	|
	|-RVA: 0x83E0DBC Offset: 0x83E0DBC VA: 0x83E0DBC
	|-List<ParticleSystem.Particle>.LastIndexOf
	|
	|-RVA: 0x83E5BD0 Offset: 0x83E5BD0 VA: 0x83E5BD0
	|-List<Player.MHCOMBHKKMK>.LastIndexOf
	|
	|-RVA: 0x83EA514 Offset: 0x83EA514 VA: 0x83EA514
	|-List<PlayerAudioComponent.LACMABJNPLK>.LastIndexOf
	|
	|-RVA: 0x83EED08 Offset: 0x83EED08 VA: 0x83EED08
	|-List<RegexCharClass.SingleRange>.LastIndexOf
	|
	|-RVA: 0x83F385C Offset: 0x83F385C VA: 0x83F385C
	|-List<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x83F84F4 Offset: 0x83F84F4 VA: 0x83F84F4
	|-List<UGCAssetProviderStore.IndexFileCandidate>.LastIndexOf
	|
	|-RVA: 0x83FCF7C Offset: 0x83FCF7C VA: 0x83FCF7C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.LastIndexOf
	|
	|-RVA: 0x84019B0 Offset: 0x84019B0 VA: 0x84019B0
	|-List<UIInGameScene.ItemMarkOverlapEntry>.LastIndexOf
	|
	|-RVA: 0x8406264 Offset: 0x8406264 VA: 0x8406264
	|-List<UIModelAdminAbuse.PlayerStateBuff>.LastIndexOf
	|
	|-RVA: 0x840AC20 Offset: 0x840AC20 VA: 0x840AC20
	|-List<UIPanel.NativeDrawCallRange>.LastIndexOf
	|
	|-RVA: 0x840F834 Offset: 0x840F834 VA: 0x840F834
	|-List<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	*/

	// RVA: -1 Offset: -1
	public int LastIndexOf(T item, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822AA38 Offset: 0x822AA38 VA: 0x822AA38
	|-List<ArraySegment<byte>>.LastIndexOf
	|
	|-RVA: 0x822F5DC Offset: 0x822F5DC VA: 0x822F5DC
	|-List<IntervalTree.Entry<object>>.LastIndexOf
	|
	|-RVA: 0x82340D4 Offset: 0x82340D4 VA: 0x82340D4
	|-List<KeyValuePair<Bounds, object>>.LastIndexOf
	|
	|-RVA: 0x823897C Offset: 0x823897C VA: 0x823897C
	|-List<KeyValuePair<byte, uint>>.LastIndexOf
	|
	|-RVA: 0x823D34C Offset: 0x823D34C VA: 0x823D34C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.LastIndexOf
	|
	|-RVA: 0x8241BF4 Offset: 0x8241BF4 VA: 0x8241BF4
	|-List<KeyValuePair<int, bool>>.LastIndexOf
	|
	|-RVA: 0x82463E0 Offset: 0x82463E0 VA: 0x82463E0
	|-List<KeyValuePair<int, short>>.LastIndexOf
	|
	|-RVA: 0x824ABCC Offset: 0x824ABCC VA: 0x824ABCC
	|-List<KeyValuePair<int, int>>.LastIndexOf
	|
	|-RVA: 0x824F528 Offset: 0x824F528 VA: 0x824F528
	|-List<KeyValuePair<int, object>>.LastIndexOf
	|
	|-RVA: 0x8253D74 Offset: 0x8253D74 VA: 0x8253D74
	|-List<KeyValuePair<int, uint>>.LastIndexOf
	|
	|-RVA: 0x82586D0 Offset: 0x82586D0 VA: 0x82586D0
	|-List<KeyValuePair<long, object>>.LastIndexOf
	|
	|-RVA: 0x825D070 Offset: 0x825D070 VA: 0x825D070
	|-List<KeyValuePair<object, bool>>.LastIndexOf
	|
	|-RVA: 0x8261A08 Offset: 0x8261A08 VA: 0x8261A08
	|-List<KeyValuePair<object, int>>.LastIndexOf
	|
	|-RVA: 0x82663A0 Offset: 0x82663A0 VA: 0x82663A0
	|-List<KeyValuePair<object, long>>.LastIndexOf
	|
	|-RVA: 0x826AD38 Offset: 0x826AD38 VA: 0x826AD38
	|-List<KeyValuePair<object, object>>.LastIndexOf
	|
	|-RVA: 0x826F6EC Offset: 0x826F6EC VA: 0x826F6EC
	|-List<KeyValuePair<ResourceID, object>>.LastIndexOf
	|
	|-RVA: 0x82740A8 Offset: 0x82740A8 VA: 0x82740A8
	|-List<KeyValuePair<float, object>>.LastIndexOf
	|
	|-RVA: 0x82788F4 Offset: 0x82788F4 VA: 0x82788F4
	|-List<KeyValuePair<uint, bool>>.LastIndexOf
	|
	|-RVA: 0x827D0E0 Offset: 0x827D0E0 VA: 0x827D0E0
	|-List<KeyValuePair<uint, int>>.LastIndexOf
	|
	|-RVA: 0x8281A3C Offset: 0x8281A3C VA: 0x8281A3C
	|-List<KeyValuePair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x8286288 Offset: 0x8286288 VA: 0x8286288
	|-List<KeyValuePair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x828ADB4 Offset: 0x828ADB4 VA: 0x828ADB4
	|-List<KeyValuePair<Vector3, float>>.LastIndexOf
	|
	|-RVA: 0x828F9EC Offset: 0x828F9EC VA: 0x828F9EC
	|-List<ValueTuple<object, object, float>>.LastIndexOf
	|
	|-RVA: 0x8294300 Offset: 0x8294300 VA: 0x8294300
	|-List<AnimatorClipInfo>.LastIndexOf
	|
	|-RVA: 0x8298C74 Offset: 0x8298C74 VA: 0x8298C74
	|-List<AnimatorClipInfoEx>.LastIndexOf
	|
	|-RVA: 0x829D678 Offset: 0x829D678 VA: 0x829D678
	|-List<BoneWeight>.LastIndexOf
	|
	|-RVA: 0x82A1F04 Offset: 0x82A1F04 VA: 0x82A1F04
	|-List<bool>.LastIndexOf
	|
	|-RVA: 0x82A6A14 Offset: 0x82A6A14 VA: 0x82A6A14
	|-List<Bounds>.LastIndexOf
	|
	|-RVA: 0x82AB318 Offset: 0x82AB318 VA: 0x82AB318
	|-List<byte>.LastIndexOf
	|
	|-RVA: 0x82AFB00 Offset: 0x82AFB00 VA: 0x82AFB00
	|-List<char>.LastIndexOf
	|
	|-RVA: 0x82B4628 Offset: 0x82B4628 VA: 0x82B4628
	|-List<Color>.LastIndexOf
	|
	|-RVA: 0x82B8EF4 Offset: 0x82B8EF4 VA: 0x82B8EF4
	|-List<Color32>.LastIndexOf
	|
	|-RVA: 0x82BDD9C Offset: 0x82BDD9C VA: 0x82BDD9C
	|-List<CombineInstance>.LastIndexOf
	|
	|-RVA: 0x82C28F4 Offset: 0x82C28F4 VA: 0x82C28F4
	|-List<ConstraintSource>.LastIndexOf
	|
	|-RVA: 0x82C71DC Offset: 0x82C71DC VA: 0x82C71DC
	|-List<double>.LastIndexOf
	|
	|-RVA: 0x82CBD44 Offset: 0x82CBD44 VA: 0x82CBD44
	|-List<EntityInfo>.LastIndexOf
	|
	|-RVA: 0x82D07AC Offset: 0x82D07AC VA: 0x82D07AC
	|-List<FCoroutine>.LastIndexOf
	|
	|-RVA: 0x82D51D4 Offset: 0x82D51D4 VA: 0x82D51D4
	|-List<Frame>.LastIndexOf
	|
	|-RVA: 0x82D9D9C Offset: 0x82D9D9C VA: 0x82D9D9C
	|-List<HMGPJFPFGNN>.LastIndexOf
	|
	|-RVA: 0x82DE69C Offset: 0x82DE69C VA: 0x82DE69C
	|-List<short>.LastIndexOf
	|
	|-RVA: 0x82E2E80 Offset: 0x82E2E80 VA: 0x82E2E80
	|-List<int>.LastIndexOf
	|
	|-RVA: 0x82E7668 Offset: 0x82E7668 VA: 0x82E7668
	|-List<Int32Enum>.LastIndexOf
	|
	|-RVA: 0x82EBE50 Offset: 0x82EBE50 VA: 0x82EBE50
	|-List<long>.LastIndexOf
	|
	|-RVA: 0x82F0634 Offset: 0x82F0634 VA: 0x82F0634
	|-List<IntPtr>.LastIndexOf
	|
	|-RVA: 0x82F4F38 Offset: 0x82F4F38 VA: 0x82F4F38
	|-List<IntervalNode>.LastIndexOf
	|
	|-RVA: 0x82F9AA0 Offset: 0x82F9AA0 VA: 0x82F9AA0
	|-List<IntervalTreeNode>.LastIndexOf
	|
	|-RVA: 0x82FE6D8 Offset: 0x82FE6D8 VA: 0x82FE6D8
	|-List<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x8303064 Offset: 0x8303064 VA: 0x8303064
	|-List<object>.LastIndexOf
	|
	|-RVA: 0x8307990 Offset: 0x8307990 VA: 0x8307990
	|-List<Playable>.LastIndexOf
	|
	|-RVA: 0x830C3B4 Offset: 0x830C3B4 VA: 0x830C3B4
	|-List<PlayableBinding>.LastIndexOf
	|
	|-RVA: 0x8310FD0 Offset: 0x8310FD0 VA: 0x8310FD0
	|-List<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x8315C60 Offset: 0x8315C60 VA: 0x8315C60
	|-List<PropertyMetadata>.LastIndexOf
	|
	|-RVA: 0x831A8B4 Offset: 0x831A8B4 VA: 0x831A8B4
	|-List<Quaternion>.LastIndexOf
	|
	|-RVA: 0x831F4C0 Offset: 0x831F4C0 VA: 0x831F4C0
	|-List<RaycastHit>.LastIndexOf
	|
	|-RVA: 0x8324138 Offset: 0x8324138 VA: 0x8324138
	|-List<RaycastHit2D>.LastIndexOf
	|
	|-RVA: 0x8328D90 Offset: 0x8328D90 VA: 0x8328D90
	|-List<Rect>.LastIndexOf
	|
	|-RVA: 0x832D65C Offset: 0x832D65C VA: 0x832D65C
	|-List<ResourceID>.LastIndexOf
	|
	|-RVA: 0x8331E3C Offset: 0x8331E3C VA: 0x8331E3C
	|-List<sbyte>.LastIndexOf
	|
	|-RVA: 0x8336638 Offset: 0x8336638 VA: 0x8336638
	|-List<Scene>.LastIndexOf
	|
	|-RVA: 0x833AECC Offset: 0x833AECC VA: 0x833AECC
	|-List<float>.LastIndexOf
	|
	|-RVA: 0x833FD8C Offset: 0x833FD8C VA: 0x833FD8C
	|-List<SphericalHarmonicsL2>.LastIndexOf
	|
	|-RVA: 0x8344AD0 Offset: 0x8344AD0 VA: 0x8344AD0
	|-List<SubMeshDescriptor>.LastIndexOf
	|
	|-RVA: 0x837CF84 Offset: 0x837CF84 VA: 0x837CF84
	|-List<UGCBytecodeInstruction>.LastIndexOf
	|
	|-RVA: 0x8381F48 Offset: 0x8381F48 VA: 0x8381F48
	|-List<UIVertex>.LastIndexOf
	|
	|-RVA: 0x8386A78 Offset: 0x8386A78 VA: 0x8386A78
	|-List<UInt128>.LastIndexOf
	|
	|-RVA: 0x838B2B0 Offset: 0x838B2B0 VA: 0x838B2B0
	|-List<ushort>.LastIndexOf
	|
	|-RVA: 0x838FA94 Offset: 0x838FA94 VA: 0x838FA94
	|-List<uint>.LastIndexOf
	|
	|-RVA: 0x839427C Offset: 0x839427C VA: 0x839427C
	|-List<UInt32Enum>.LastIndexOf
	|
	|-RVA: 0x8398A64 Offset: 0x8398A64 VA: 0x8398A64
	|-List<ulong>.LastIndexOf
	|
	|-RVA: 0x839D3B8 Offset: 0x839D3B8 VA: 0x839D3B8
	|-List<Vector2>.LastIndexOf
	|
	|-RVA: 0x83A1C08 Offset: 0x83A1C08 VA: 0x83A1C08
	|-List<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x83A66F0 Offset: 0x83A66F0 VA: 0x83A66F0
	|-List<Vector3>.LastIndexOf
	|
	|-RVA: 0x83AB2F8 Offset: 0x83AB2F8 VA: 0x83AB2F8
	|-List<Vector4>.LastIndexOf
	|
	|-RVA: 0x83AFCD0 Offset: 0x83AFCD0 VA: 0x83AFCD0
	|-List<VertexAttributeDescriptor>.LastIndexOf
	|
	|-RVA: 0x83B60C4 Offset: 0x83B60C4 VA: 0x83B60C4
	|-List<__Il2CppFullySharedGenericType>.LastIndexOf
	|
	|-RVA: 0x83BB434 Offset: 0x83BB434 VA: 0x83BB434
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.LastIndexOf
	|
	|-RVA: 0x83C0124 Offset: 0x83C0124 VA: 0x83C0124
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.LastIndexOf
	|
	|-RVA: 0x83C4BA8 Offset: 0x83C4BA8 VA: 0x83C4BA8
	|-List<AdminAbuseChatHistoryFeed.StableKey>.LastIndexOf
	|
	|-RVA: 0x83C9734 Offset: 0x83C9734 VA: 0x83C9734
	|-List<AnimationOutputWeightProcessor.WeightInfo>.LastIndexOf
	|
	|-RVA: 0x83CE1BC Offset: 0x83CE1BC VA: 0x83CE1BC
	|-List<BeforeRenderHelper.OrderBlock>.LastIndexOf
	|
	|-RVA: 0x83D2B5C Offset: 0x83D2B5C VA: 0x83D2B5C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.LastIndexOf
	|
	|-RVA: 0x83D73A0 Offset: 0x83D73A0 VA: 0x83D73A0
	|-List<GrassSystem.GrassBufferInfo>.LastIndexOf
	|
	|-RVA: 0x83DBD70 Offset: 0x83DBD70 VA: 0x83DBD70
	|-List<LightmapStorage.RendererInfo>.LastIndexOf
	|
	|-RVA: 0x83E0E68 Offset: 0x83E0E68 VA: 0x83E0E68
	|-List<ParticleSystem.Particle>.LastIndexOf
	|
	|-RVA: 0x83E5C64 Offset: 0x83E5C64 VA: 0x83E5C64
	|-List<Player.MHCOMBHKKMK>.LastIndexOf
	|
	|-RVA: 0x83EA590 Offset: 0x83EA590 VA: 0x83EA590
	|-List<PlayerAudioComponent.LACMABJNPLK>.LastIndexOf
	|
	|-RVA: 0x83EED84 Offset: 0x83EED84 VA: 0x83EED84
	|-List<RegexCharClass.SingleRange>.LastIndexOf
	|
	|-RVA: 0x83F38F0 Offset: 0x83F38F0 VA: 0x83F38F0
	|-List<TimeNotificationBehaviour.NotificationEntry>.LastIndexOf
	|
	|-RVA: 0x83F8588 Offset: 0x83F8588 VA: 0x83F8588
	|-List<UGCAssetProviderStore.IndexFileCandidate>.LastIndexOf
	|
	|-RVA: 0x83FD008 Offset: 0x83FD008 VA: 0x83FD008
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.LastIndexOf
	|
	|-RVA: 0x8401A3C Offset: 0x8401A3C VA: 0x8401A3C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.LastIndexOf
	|
	|-RVA: 0x84062DC Offset: 0x84062DC VA: 0x84062DC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.LastIndexOf
	|
	|-RVA: 0x840ACAC Offset: 0x840ACAC VA: 0x840ACAC
	|-List<UIPanel.NativeDrawCallRange>.LastIndexOf
	|
	|-RVA: 0x840F8C8 Offset: 0x840F8C8 VA: 0x840F8C8
	|-List<UnitySynchronizationContext.WorkRequest>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822AB84 Offset: 0x822AB84 VA: 0x822AB84
	|-List<ArraySegment<byte>>.Remove
	|
	|-RVA: 0x822F72C Offset: 0x822F72C VA: 0x822F72C
	|-List<IntervalTree.Entry<object>>.Remove
	|
	|-RVA: 0x8234214 Offset: 0x8234214 VA: 0x8234214
	|-List<KeyValuePair<Bounds, object>>.Remove
	|
	|-RVA: 0x8238AC0 Offset: 0x8238AC0 VA: 0x8238AC0
	|-List<KeyValuePair<byte, uint>>.Remove
	|
	|-RVA: 0x823D48C Offset: 0x823D48C VA: 0x823D48C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Remove
	|
	|-RVA: 0x8241D38 Offset: 0x8241D38 VA: 0x8241D38
	|-List<KeyValuePair<int, bool>>.Remove
	|
	|-RVA: 0x8246524 Offset: 0x8246524 VA: 0x8246524
	|-List<KeyValuePair<int, short>>.Remove
	|
	|-RVA: 0x824AD10 Offset: 0x824AD10 VA: 0x824AD10
	|-List<KeyValuePair<int, int>>.Remove
	|
	|-RVA: 0x824F674 Offset: 0x824F674 VA: 0x824F674
	|-List<KeyValuePair<int, object>>.Remove
	|
	|-RVA: 0x8253EB8 Offset: 0x8253EB8 VA: 0x8253EB8
	|-List<KeyValuePair<int, uint>>.Remove
	|
	|-RVA: 0x825881C Offset: 0x825881C VA: 0x825881C
	|-List<KeyValuePair<long, object>>.Remove
	|
	|-RVA: 0x825D1BC Offset: 0x825D1BC VA: 0x825D1BC
	|-List<KeyValuePair<object, bool>>.Remove
	|
	|-RVA: 0x8261B54 Offset: 0x8261B54 VA: 0x8261B54
	|-List<KeyValuePair<object, int>>.Remove
	|
	|-RVA: 0x82664EC Offset: 0x82664EC VA: 0x82664EC
	|-List<KeyValuePair<object, long>>.Remove
	|
	|-RVA: 0x826AE84 Offset: 0x826AE84 VA: 0x826AE84
	|-List<KeyValuePair<object, object>>.Remove
	|
	|-RVA: 0x826F838 Offset: 0x826F838 VA: 0x826F838
	|-List<KeyValuePair<ResourceID, object>>.Remove
	|
	|-RVA: 0x82741F4 Offset: 0x82741F4 VA: 0x82741F4
	|-List<KeyValuePair<float, object>>.Remove
	|
	|-RVA: 0x8278A38 Offset: 0x8278A38 VA: 0x8278A38
	|-List<KeyValuePair<uint, bool>>.Remove
	|
	|-RVA: 0x827D224 Offset: 0x827D224 VA: 0x827D224
	|-List<KeyValuePair<uint, int>>.Remove
	|
	|-RVA: 0x8281B88 Offset: 0x8281B88 VA: 0x8281B88
	|-List<KeyValuePair<uint, object>>.Remove
	|
	|-RVA: 0x82863CC Offset: 0x82863CC VA: 0x82863CC
	|-List<KeyValuePair<uint, uint>>.Remove
	|
	|-RVA: 0x828AF1C Offset: 0x828AF1C VA: 0x828AF1C
	|-List<KeyValuePair<Vector3, float>>.Remove
	|
	|-RVA: 0x828FB3C Offset: 0x828FB3C VA: 0x828FB3C
	|-List<ValueTuple<object, object, float>>.Remove
	|
	|-RVA: 0x8294444 Offset: 0x8294444 VA: 0x8294444
	|-List<AnimatorClipInfo>.Remove
	|
	|-RVA: 0x8298DC0 Offset: 0x8298DC0 VA: 0x8298DC0
	|-List<AnimatorClipInfoEx>.Remove
	|
	|-RVA: 0x829D7B8 Offset: 0x829D7B8 VA: 0x829D7B8
	|-List<BoneWeight>.Remove
	|
	|-RVA: 0x82A2048 Offset: 0x82A2048 VA: 0x82A2048
	|-List<bool>.Remove
	|
	|-RVA: 0x82A6B64 Offset: 0x82A6B64 VA: 0x82A6B64
	|-List<Bounds>.Remove
	|
	|-RVA: 0x82AB45C Offset: 0x82AB45C VA: 0x82AB45C
	|-List<byte>.Remove
	|
	|-RVA: 0x82AFC44 Offset: 0x82AFC44 VA: 0x82AFC44
	|-List<char>.Remove
	|
	|-RVA: 0x82B4790 Offset: 0x82B4790 VA: 0x82B4790
	|-List<Color>.Remove
	|
	|-RVA: 0x82B9038 Offset: 0x82B9038 VA: 0x82B9038
	|-List<Color32>.Remove
	|
	|-RVA: 0x82BDF0C Offset: 0x82BDF0C VA: 0x82BDF0C
	|-List<CombineInstance>.Remove
	|
	|-RVA: 0x82C2A40 Offset: 0x82C2A40 VA: 0x82C2A40
	|-List<ConstraintSource>.Remove
	|
	|-RVA: 0x82C7320 Offset: 0x82C7320 VA: 0x82C7320
	|-List<double>.Remove
	|
	|-RVA: 0x82CBE94 Offset: 0x82CBE94 VA: 0x82CBE94
	|-List<EntityInfo>.Remove
	|
	|-RVA: 0x82D08F8 Offset: 0x82D08F8 VA: 0x82D08F8
	|-List<FCoroutine>.Remove
	|
	|-RVA: 0x82D5314 Offset: 0x82D5314 VA: 0x82D5314
	|-List<Frame>.Remove
	|
	|-RVA: 0x82D9EEC Offset: 0x82D9EEC VA: 0x82D9EEC
	|-List<HMGPJFPFGNN>.Remove
	|
	|-RVA: 0x82DE7E0 Offset: 0x82DE7E0 VA: 0x82DE7E0
	|-List<short>.Remove
	|
	|-RVA: 0x82E2FC4 Offset: 0x82E2FC4 VA: 0x82E2FC4
	|-List<int>.Remove
	|
	|-RVA: 0x82E77AC Offset: 0x82E77AC VA: 0x82E77AC
	|-List<Int32Enum>.Remove
	|
	|-RVA: 0x82EBF94 Offset: 0x82EBF94 VA: 0x82EBF94
	|-List<long>.Remove
	|
	|-RVA: 0x82F0778 Offset: 0x82F0778 VA: 0x82F0778
	|-List<IntPtr>.Remove
	|
	|-RVA: 0x82F5084 Offset: 0x82F5084 VA: 0x82F5084
	|-List<IntervalNode>.Remove
	|
	|-RVA: 0x82F9BF0 Offset: 0x82F9BF0 VA: 0x82F9BF0
	|-List<IntervalTreeNode>.Remove
	|
	|-RVA: 0x82FE828 Offset: 0x82FE828 VA: 0x82FE828
	|-List<Matrix4x4>.Remove
	|
	|-RVA: 0x83031A8 Offset: 0x83031A8 VA: 0x83031A8
	|-List<object>.Remove
	|
	|-RVA: 0x8307ADC Offset: 0x8307ADC VA: 0x8307ADC
	|-List<Playable>.Remove
	|
	|-RVA: 0x830C4F4 Offset: 0x830C4F4 VA: 0x830C4F4
	|-List<PlayableBinding>.Remove
	|
	|-RVA: 0x8311120 Offset: 0x8311120 VA: 0x8311120
	|-List<PropertyMetadata>.Remove
	|
	|-RVA: 0x8315DB0 Offset: 0x8315DB0 VA: 0x8315DB0
	|-List<PropertyMetadata>.Remove
	|
	|-RVA: 0x831AA1C Offset: 0x831AA1C VA: 0x831AA1C
	|-List<Quaternion>.Remove
	|
	|-RVA: 0x831F610 Offset: 0x831F610 VA: 0x831F610
	|-List<RaycastHit>.Remove
	|
	|-RVA: 0x8324288 Offset: 0x8324288 VA: 0x8324288
	|-List<RaycastHit2D>.Remove
	|
	|-RVA: 0x8328EF8 Offset: 0x8328EF8 VA: 0x8328EF8
	|-List<Rect>.Remove
	|
	|-RVA: 0x832D7A0 Offset: 0x832D7A0 VA: 0x832D7A0
	|-List<ResourceID>.Remove
	|
	|-RVA: 0x8331F80 Offset: 0x8331F80 VA: 0x8331F80
	|-List<sbyte>.Remove
	|
	|-RVA: 0x833677C Offset: 0x833677C VA: 0x833677C
	|-List<Scene>.Remove
	|
	|-RVA: 0x833B010 Offset: 0x833B010 VA: 0x833B010
	|-List<float>.Remove
	|
	|-RVA: 0x833FEFC Offset: 0x833FEFC VA: 0x833FEFC
	|-List<SphericalHarmonicsL2>.Remove
	|
	|-RVA: 0x8344C20 Offset: 0x8344C20 VA: 0x8344C20
	|-List<SubMeshDescriptor>.Remove
	|
	|-RVA: 0x837D0D4 Offset: 0x837D0D4 VA: 0x837D0D4
	|-List<UGCBytecodeInstruction>.Remove
	|
	|-RVA: 0x83820B8 Offset: 0x83820B8 VA: 0x83820B8
	|-List<UIVertex>.Remove
	|
	|-RVA: 0x8386BC4 Offset: 0x8386BC4 VA: 0x8386BC4
	|-List<UInt128>.Remove
	|
	|-RVA: 0x838B3F4 Offset: 0x838B3F4 VA: 0x838B3F4
	|-List<ushort>.Remove
	|
	|-RVA: 0x838FBD8 Offset: 0x838FBD8 VA: 0x838FBD8
	|-List<uint>.Remove
	|
	|-RVA: 0x83943C0 Offset: 0x83943C0 VA: 0x83943C0
	|-List<UInt32Enum>.Remove
	|
	|-RVA: 0x8398BA8 Offset: 0x8398BA8 VA: 0x8398BA8
	|-List<ulong>.Remove
	|
	|-RVA: 0x839D504 Offset: 0x839D504 VA: 0x839D504
	|-List<Vector2>.Remove
	|
	|-RVA: 0x83A1D4C Offset: 0x83A1D4C VA: 0x83A1D4C
	|-List<Vector2Int>.Remove
	|
	|-RVA: 0x83A6850 Offset: 0x83A6850 VA: 0x83A6850
	|-List<Vector3>.Remove
	|
	|-RVA: 0x83AB460 Offset: 0x83AB460 VA: 0x83AB460
	|-List<Vector4>.Remove
	|
	|-RVA: 0x83AFE1C Offset: 0x83AFE1C VA: 0x83AFE1C
	|-List<VertexAttributeDescriptor>.Remove
	|
	|-RVA: 0x83B63A0 Offset: 0x83B63A0 VA: 0x83B63A0
	|-List<__Il2CppFullySharedGenericType>.Remove
	|
	|-RVA: 0x83BB580 Offset: 0x83BB580 VA: 0x83BB580
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Remove
	|
	|-RVA: 0x83C0278 Offset: 0x83C0278 VA: 0x83C0278
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Remove
	|
	|-RVA: 0x83C4CF4 Offset: 0x83C4CF4 VA: 0x83C4CF4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Remove
	|
	|-RVA: 0x83C9884 Offset: 0x83C9884 VA: 0x83C9884
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Remove
	|
	|-RVA: 0x83CE308 Offset: 0x83CE308 VA: 0x83CE308
	|-List<BeforeRenderHelper.OrderBlock>.Remove
	|
	|-RVA: 0x83D2CA8 Offset: 0x83D2CA8 VA: 0x83D2CA8
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Remove
	|
	|-RVA: 0x83D74E4 Offset: 0x83D74E4 VA: 0x83D74E4
	|-List<GrassSystem.GrassBufferInfo>.Remove
	|
	|-RVA: 0x83DBEB0 Offset: 0x83DBEB0 VA: 0x83DBEB0
	|-List<LightmapStorage.RendererInfo>.Remove
	|
	|-RVA: 0x83E0FE8 Offset: 0x83E0FE8 VA: 0x83E0FE8
	|-List<ParticleSystem.Particle>.Remove
	|
	|-RVA: 0x83E5DB4 Offset: 0x83E5DB4 VA: 0x83E5DB4
	|-List<Player.MHCOMBHKKMK>.Remove
	|
	|-RVA: 0x83EA6D4 Offset: 0x83EA6D4 VA: 0x83EA6D4
	|-List<PlayerAudioComponent.LACMABJNPLK>.Remove
	|
	|-RVA: 0x83EEEC8 Offset: 0x83EEEC8 VA: 0x83EEEC8
	|-List<RegexCharClass.SingleRange>.Remove
	|
	|-RVA: 0x83F3A40 Offset: 0x83F3A40 VA: 0x83F3A40
	|-List<TimeNotificationBehaviour.NotificationEntry>.Remove
	|
	|-RVA: 0x83F86D8 Offset: 0x83F86D8 VA: 0x83F86D8
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Remove
	|
	|-RVA: 0x83FD154 Offset: 0x83FD154 VA: 0x83FD154
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Remove
	|
	|-RVA: 0x8401B7C Offset: 0x8401B7C VA: 0x8401B7C
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Remove
	|
	|-RVA: 0x8406420 Offset: 0x8406420 VA: 0x8406420
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Remove
	|
	|-RVA: 0x840ADEC Offset: 0x840ADEC VA: 0x840ADEC
	|-List<UIPanel.NativeDrawCallRange>.Remove
	|
	|-RVA: 0x840FA18 Offset: 0x840FA18 VA: 0x840FA18
	|-List<UnitySynchronizationContext.WorkRequest>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822AC48 Offset: 0x822AC48 VA: 0x822AC48
	|-List<ArraySegment<byte>>.System.Collections.IList.Remove
	|
	|-RVA: 0x822F804 Offset: 0x822F804 VA: 0x822F804
	|-List<IntervalTree.Entry<object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x82342DC Offset: 0x82342DC VA: 0x82342DC
	|-List<KeyValuePair<Bounds, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8238BDC Offset: 0x8238BDC VA: 0x8238BDC
	|-List<KeyValuePair<byte, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x823D554 Offset: 0x823D554 VA: 0x823D554
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8241E54 Offset: 0x8241E54 VA: 0x8241E54
	|-List<KeyValuePair<int, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8246640 Offset: 0x8246640 VA: 0x8246640
	|-List<KeyValuePair<int, short>>.System.Collections.IList.Remove
	|
	|-RVA: 0x824AE2C Offset: 0x824AE2C VA: 0x824AE2C
	|-List<KeyValuePair<int, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x824F738 Offset: 0x824F738 VA: 0x824F738
	|-List<KeyValuePair<int, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8253FD4 Offset: 0x8253FD4 VA: 0x8253FD4
	|-List<KeyValuePair<int, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x82588E0 Offset: 0x82588E0 VA: 0x82588E0
	|-List<KeyValuePair<long, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x825D280 Offset: 0x825D280 VA: 0x825D280
	|-List<KeyValuePair<object, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8261C18 Offset: 0x8261C18 VA: 0x8261C18
	|-List<KeyValuePair<object, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x82665B0 Offset: 0x82665B0 VA: 0x82665B0
	|-List<KeyValuePair<object, long>>.System.Collections.IList.Remove
	|
	|-RVA: 0x826AF48 Offset: 0x826AF48 VA: 0x826AF48
	|-List<KeyValuePair<object, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x826F8FC Offset: 0x826F8FC VA: 0x826F8FC
	|-List<KeyValuePair<ResourceID, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x82742B8 Offset: 0x82742B8 VA: 0x82742B8
	|-List<KeyValuePair<float, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8278B54 Offset: 0x8278B54 VA: 0x8278B54
	|-List<KeyValuePair<uint, bool>>.System.Collections.IList.Remove
	|
	|-RVA: 0x827D340 Offset: 0x827D340 VA: 0x827D340
	|-List<KeyValuePair<uint, int>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8281C4C Offset: 0x8281C4C VA: 0x8281C4C
	|-List<KeyValuePair<uint, object>>.System.Collections.IList.Remove
	|
	|-RVA: 0x82864E8 Offset: 0x82864E8 VA: 0x82864E8
	|-List<KeyValuePair<uint, uint>>.System.Collections.IList.Remove
	|
	|-RVA: 0x828B058 Offset: 0x828B058 VA: 0x828B058
	|-List<KeyValuePair<Vector3, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x828FC14 Offset: 0x828FC14 VA: 0x828FC14
	|-List<ValueTuple<object, object, float>>.System.Collections.IList.Remove
	|
	|-RVA: 0x8294560 Offset: 0x8294560 VA: 0x8294560
	|-List<AnimatorClipInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x8298EE8 Offset: 0x8298EE8 VA: 0x8298EE8
	|-List<AnimatorClipInfoEx>.System.Collections.IList.Remove
	|
	|-RVA: 0x829D8E0 Offset: 0x829D8E0 VA: 0x829D8E0
	|-List<BoneWeight>.System.Collections.IList.Remove
	|
	|-RVA: 0x82A2164 Offset: 0x82A2164 VA: 0x82A2164
	|-List<bool>.System.Collections.IList.Remove
	|
	|-RVA: 0x82A6C9C Offset: 0x82A6C9C VA: 0x82A6C9C
	|-List<Bounds>.System.Collections.IList.Remove
	|
	|-RVA: 0x82AB578 Offset: 0x82AB578 VA: 0x82AB578
	|-List<byte>.System.Collections.IList.Remove
	|
	|-RVA: 0x82AFD60 Offset: 0x82AFD60 VA: 0x82AFD60
	|-List<char>.System.Collections.IList.Remove
	|
	|-RVA: 0x82B48CC Offset: 0x82B48CC VA: 0x82B48CC
	|-List<Color>.System.Collections.IList.Remove
	|
	|-RVA: 0x82B9158 Offset: 0x82B9158 VA: 0x82B9158
	|-List<Color32>.System.Collections.IList.Remove
	|
	|-RVA: 0x82BE06C Offset: 0x82BE06C VA: 0x82BE06C
	|-List<CombineInstance>.System.Collections.IList.Remove
	|
	|-RVA: 0x82C2B04 Offset: 0x82C2B04 VA: 0x82C2B04
	|-List<ConstraintSource>.System.Collections.IList.Remove
	|
	|-RVA: 0x82C743C Offset: 0x82C743C VA: 0x82C743C
	|-List<double>.System.Collections.IList.Remove
	|
	|-RVA: 0x82CBF6C Offset: 0x82CBF6C VA: 0x82CBF6C
	|-List<EntityInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x82D09BC Offset: 0x82D09BC VA: 0x82D09BC
	|-List<FCoroutine>.System.Collections.IList.Remove
	|
	|-RVA: 0x82D53DC Offset: 0x82D53DC VA: 0x82D53DC
	|-List<Frame>.System.Collections.IList.Remove
	|
	|-RVA: 0x82DA024 Offset: 0x82DA024 VA: 0x82DA024
	|-List<HMGPJFPFGNN>.System.Collections.IList.Remove
	|
	|-RVA: 0x82DE8FC Offset: 0x82DE8FC VA: 0x82DE8FC
	|-List<short>.System.Collections.IList.Remove
	|
	|-RVA: 0x82E30E0 Offset: 0x82E30E0 VA: 0x82E30E0
	|-List<int>.System.Collections.IList.Remove
	|
	|-RVA: 0x82E78C8 Offset: 0x82E78C8 VA: 0x82E78C8
	|-List<Int32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x82EC0B0 Offset: 0x82EC0B0 VA: 0x82EC0B0
	|-List<long>.System.Collections.IList.Remove
	|
	|-RVA: 0x82F0894 Offset: 0x82F0894 VA: 0x82F0894
	|-List<IntPtr>.System.Collections.IList.Remove
	|
	|-RVA: 0x82F51A8 Offset: 0x82F51A8 VA: 0x82F51A8
	|-List<IntervalNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x82F9D28 Offset: 0x82F9D28 VA: 0x82F9D28
	|-List<IntervalTreeNode>.System.Collections.IList.Remove
	|
	|-RVA: 0x82FE960 Offset: 0x82FE960 VA: 0x82FE960
	|-List<Matrix4x4>.System.Collections.IList.Remove
	|
	|-RVA: 0x8303264 Offset: 0x8303264 VA: 0x8303264
	|-List<object>.System.Collections.IList.Remove
	|
	|-RVA: 0x8307C00 Offset: 0x8307C00 VA: 0x8307C00
	|-List<Playable>.System.Collections.IList.Remove
	|
	|-RVA: 0x830C5BC Offset: 0x830C5BC VA: 0x830C5BC
	|-List<PlayableBinding>.System.Collections.IList.Remove
	|
	|-RVA: 0x83111F8 Offset: 0x83111F8 VA: 0x83111F8
	|-List<PropertyMetadata>.System.Collections.IList.Remove
	|
	|-RVA: 0x8315E88 Offset: 0x8315E88 VA: 0x8315E88
	|-List<PropertyMetadata>.System.Collections.IList.Remove
	|
	|-RVA: 0x831AB58 Offset: 0x831AB58 VA: 0x831AB58
	|-List<Quaternion>.System.Collections.IList.Remove
	|
	|-RVA: 0x831F748 Offset: 0x831F748 VA: 0x831F748
	|-List<RaycastHit>.System.Collections.IList.Remove
	|
	|-RVA: 0x83243C0 Offset: 0x83243C0 VA: 0x83243C0
	|-List<RaycastHit2D>.System.Collections.IList.Remove
	|
	|-RVA: 0x8329034 Offset: 0x8329034 VA: 0x8329034
	|-List<Rect>.System.Collections.IList.Remove
	|
	|-RVA: 0x832D8C0 Offset: 0x832D8C0 VA: 0x832D8C0
	|-List<ResourceID>.System.Collections.IList.Remove
	|
	|-RVA: 0x833209C Offset: 0x833209C VA: 0x833209C
	|-List<sbyte>.System.Collections.IList.Remove
	|
	|-RVA: 0x833689C Offset: 0x833689C VA: 0x833689C
	|-List<Scene>.System.Collections.IList.Remove
	|
	|-RVA: 0x833B12C Offset: 0x833B12C VA: 0x833B12C
	|-List<float>.System.Collections.IList.Remove
	|
	|-RVA: 0x834005C Offset: 0x834005C VA: 0x834005C
	|-List<SphericalHarmonicsL2>.System.Collections.IList.Remove
	|
	|-RVA: 0x8344D58 Offset: 0x8344D58 VA: 0x8344D58
	|-List<SubMeshDescriptor>.System.Collections.IList.Remove
	|
	|-RVA: 0x837D20C Offset: 0x837D20C VA: 0x837D20C
	|-List<UGCBytecodeInstruction>.System.Collections.IList.Remove
	|
	|-RVA: 0x8382218 Offset: 0x8382218 VA: 0x8382218
	|-List<UIVertex>.System.Collections.IList.Remove
	|
	|-RVA: 0x8386CE8 Offset: 0x8386CE8 VA: 0x8386CE8
	|-List<UInt128>.System.Collections.IList.Remove
	|
	|-RVA: 0x838B510 Offset: 0x838B510 VA: 0x838B510
	|-List<ushort>.System.Collections.IList.Remove
	|
	|-RVA: 0x838FCF4 Offset: 0x838FCF4 VA: 0x838FCF4
	|-List<uint>.System.Collections.IList.Remove
	|
	|-RVA: 0x83944DC Offset: 0x83944DC VA: 0x83944DC
	|-List<UInt32Enum>.System.Collections.IList.Remove
	|
	|-RVA: 0x8398CC4 Offset: 0x8398CC4 VA: 0x8398CC4
	|-List<ulong>.System.Collections.IList.Remove
	|
	|-RVA: 0x839D628 Offset: 0x839D628 VA: 0x839D628
	|-List<Vector2>.System.Collections.IList.Remove
	|
	|-RVA: 0x83A1E68 Offset: 0x83A1E68 VA: 0x83A1E68
	|-List<Vector2Int>.System.Collections.IList.Remove
	|
	|-RVA: 0x83A6984 Offset: 0x83A6984 VA: 0x83A6984
	|-List<Vector3>.System.Collections.IList.Remove
	|
	|-RVA: 0x83AB59C Offset: 0x83AB59C VA: 0x83AB59C
	|-List<Vector4>.System.Collections.IList.Remove
	|
	|-RVA: 0x83AFF40 Offset: 0x83AFF40 VA: 0x83AFF40
	|-List<VertexAttributeDescriptor>.System.Collections.IList.Remove
	|
	|-RVA: 0x83B65A4 Offset: 0x83B65A4 VA: 0x83B65A4
	|-List<__Il2CppFullySharedGenericType>.System.Collections.IList.Remove
	|
	|-RVA: 0x83BB644 Offset: 0x83BB644 VA: 0x83BB644
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IList.Remove
	|
	|-RVA: 0x83C0358 Offset: 0x83C0358 VA: 0x83C0358
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IList.Remove
	|
	|-RVA: 0x83C4E18 Offset: 0x83C4E18 VA: 0x83C4E18
	|-List<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IList.Remove
	|
	|-RVA: 0x83C99BC Offset: 0x83C99BC VA: 0x83C99BC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x83CE3CC Offset: 0x83CE3CC VA: 0x83CE3CC
	|-List<BeforeRenderHelper.OrderBlock>.System.Collections.IList.Remove
	|
	|-RVA: 0x83D2D6C Offset: 0x83D2D6C VA: 0x83D2D6C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IList.Remove
	|
	|-RVA: 0x83D7600 Offset: 0x83D7600 VA: 0x83D7600
	|-List<GrassSystem.GrassBufferInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x83DBF78 Offset: 0x83DBF78 VA: 0x83DBF78
	|-List<LightmapStorage.RendererInfo>.System.Collections.IList.Remove
	|
	|-RVA: 0x83E1158 Offset: 0x83E1158 VA: 0x83E1158
	|-List<ParticleSystem.Particle>.System.Collections.IList.Remove
	|
	|-RVA: 0x83E5E8C Offset: 0x83E5E8C VA: 0x83E5E8C
	|-List<Player.MHCOMBHKKMK>.System.Collections.IList.Remove
	|
	|-RVA: 0x83EA7F4 Offset: 0x83EA7F4 VA: 0x83EA7F4
	|-List<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IList.Remove
	|
	|-RVA: 0x83EEFE8 Offset: 0x83EEFE8 VA: 0x83EEFE8
	|-List<RegexCharClass.SingleRange>.System.Collections.IList.Remove
	|
	|-RVA: 0x83F3B18 Offset: 0x83F3B18 VA: 0x83F3B18
	|-List<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x83F87B0 Offset: 0x83F87B0 VA: 0x83F87B0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IList.Remove
	|
	|-RVA: 0x83FD278 Offset: 0x83FD278 VA: 0x83FD278
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IList.Remove
	|
	|-RVA: 0x8401C44 Offset: 0x8401C44 VA: 0x8401C44
	|-List<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IList.Remove
	|
	|-RVA: 0x840653C Offset: 0x840653C VA: 0x840653C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IList.Remove
	|
	|-RVA: 0x840AEB4 Offset: 0x840AEB4 VA: 0x840AEB4
	|-List<UIPanel.NativeDrawCallRange>.System.Collections.IList.Remove
	|
	|-RVA: 0x840FAF0 Offset: 0x840FAF0 VA: 0x840FAF0
	|-List<UnitySynchronizationContext.WorkRequest>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1
	public int RemoveAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822AE24 Offset: 0x822AE24 VA: 0x822AE24
	|-List<ArraySegment<byte>>.RemoveAll
	|
	|-RVA: 0x822F9F8 Offset: 0x822F9F8 VA: 0x822F9F8
	|-List<IntervalTree.Entry<object>>.RemoveAll
	|
	|-RVA: 0x82344C8 Offset: 0x82344C8 VA: 0x82344C8
	|-List<KeyValuePair<Bounds, object>>.RemoveAll
	|
	|-RVA: 0x8238DB4 Offset: 0x8238DB4 VA: 0x8238DB4
	|-List<KeyValuePair<byte, uint>>.RemoveAll
	|
	|-RVA: 0x823D740 Offset: 0x823D740 VA: 0x823D740
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.RemoveAll
	|
	|-RVA: 0x824202C Offset: 0x824202C VA: 0x824202C
	|-List<KeyValuePair<int, bool>>.RemoveAll
	|
	|-RVA: 0x8246818 Offset: 0x8246818 VA: 0x8246818
	|-List<KeyValuePair<int, short>>.RemoveAll
	|
	|-RVA: 0x824B004 Offset: 0x824B004 VA: 0x824B004
	|-List<KeyValuePair<int, int>>.RemoveAll
	|
	|-RVA: 0x824F914 Offset: 0x824F914 VA: 0x824F914
	|-List<KeyValuePair<int, object>>.RemoveAll
	|
	|-RVA: 0x82541AC Offset: 0x82541AC VA: 0x82541AC
	|-List<KeyValuePair<int, uint>>.RemoveAll
	|
	|-RVA: 0x8258ABC Offset: 0x8258ABC VA: 0x8258ABC
	|-List<KeyValuePair<long, object>>.RemoveAll
	|
	|-RVA: 0x825D45C Offset: 0x825D45C VA: 0x825D45C
	|-List<KeyValuePair<object, bool>>.RemoveAll
	|
	|-RVA: 0x8261DF4 Offset: 0x8261DF4 VA: 0x8261DF4
	|-List<KeyValuePair<object, int>>.RemoveAll
	|
	|-RVA: 0x826678C Offset: 0x826678C VA: 0x826678C
	|-List<KeyValuePair<object, long>>.RemoveAll
	|
	|-RVA: 0x826B124 Offset: 0x826B124 VA: 0x826B124
	|-List<KeyValuePair<object, object>>.RemoveAll
	|
	|-RVA: 0x826FAD8 Offset: 0x826FAD8 VA: 0x826FAD8
	|-List<KeyValuePair<ResourceID, object>>.RemoveAll
	|
	|-RVA: 0x8274494 Offset: 0x8274494 VA: 0x8274494
	|-List<KeyValuePair<float, object>>.RemoveAll
	|
	|-RVA: 0x8278D2C Offset: 0x8278D2C VA: 0x8278D2C
	|-List<KeyValuePair<uint, bool>>.RemoveAll
	|
	|-RVA: 0x827D518 Offset: 0x827D518 VA: 0x827D518
	|-List<KeyValuePair<uint, int>>.RemoveAll
	|
	|-RVA: 0x8281E28 Offset: 0x8281E28 VA: 0x8281E28
	|-List<KeyValuePair<uint, object>>.RemoveAll
	|
	|-RVA: 0x82866C0 Offset: 0x82866C0 VA: 0x82866C0
	|-List<KeyValuePair<uint, uint>>.RemoveAll
	|
	|-RVA: 0x828B258 Offset: 0x828B258 VA: 0x828B258
	|-List<KeyValuePair<Vector3, float>>.RemoveAll
	|
	|-RVA: 0x828FE08 Offset: 0x828FE08 VA: 0x828FE08
	|-List<ValueTuple<object, object, float>>.RemoveAll
	|
	|-RVA: 0x8294738 Offset: 0x8294738 VA: 0x8294738
	|-List<AnimatorClipInfo>.RemoveAll
	|
	|-RVA: 0x82990C8 Offset: 0x82990C8 VA: 0x82990C8
	|-List<AnimatorClipInfoEx>.RemoveAll
	|
	|-RVA: 0x829DACC Offset: 0x829DACC VA: 0x829DACC
	|-List<BoneWeight>.RemoveAll
	|
	|-RVA: 0x82A233C Offset: 0x82A233C VA: 0x82A233C
	|-List<bool>.RemoveAll
	|
	|-RVA: 0x82A6E90 Offset: 0x82A6E90 VA: 0x82A6E90
	|-List<Bounds>.RemoveAll
	|
	|-RVA: 0x82AB750 Offset: 0x82AB750 VA: 0x82AB750
	|-List<byte>.RemoveAll
	|
	|-RVA: 0x82AFF38 Offset: 0x82AFF38 VA: 0x82AFF38
	|-List<char>.RemoveAll
	|
	|-RVA: 0x82B4ACC Offset: 0x82B4ACC VA: 0x82B4ACC
	|-List<Color>.RemoveAll
	|
	|-RVA: 0x82B9330 Offset: 0x82B9330 VA: 0x82B9330
	|-List<Color32>.RemoveAll
	|
	|-RVA: 0x82BE270 Offset: 0x82BE270 VA: 0x82BE270
	|-List<CombineInstance>.RemoveAll
	|
	|-RVA: 0x82C2CE0 Offset: 0x82C2CE0 VA: 0x82C2CE0
	|-List<ConstraintSource>.RemoveAll
	|
	|-RVA: 0x82C7620 Offset: 0x82C7620 VA: 0x82C7620
	|-List<double>.RemoveAll
	|
	|-RVA: 0x82CC160 Offset: 0x82CC160 VA: 0x82CC160
	|-List<EntityInfo>.RemoveAll
	|
	|-RVA: 0x82D0B98 Offset: 0x82D0B98 VA: 0x82D0B98
	|-List<FCoroutine>.RemoveAll
	|
	|-RVA: 0x82D55C8 Offset: 0x82D55C8 VA: 0x82D55C8
	|-List<Frame>.RemoveAll
	|
	|-RVA: 0x82DA218 Offset: 0x82DA218 VA: 0x82DA218
	|-List<HMGPJFPFGNN>.RemoveAll
	|
	|-RVA: 0x82DEAD4 Offset: 0x82DEAD4 VA: 0x82DEAD4
	|-List<short>.RemoveAll
	|
	|-RVA: 0x82E32B8 Offset: 0x82E32B8 VA: 0x82E32B8
	|-List<int>.RemoveAll
	|
	|-RVA: 0x82E7AA0 Offset: 0x82E7AA0 VA: 0x82E7AA0
	|-List<Int32Enum>.RemoveAll
	|
	|-RVA: 0x82EC288 Offset: 0x82EC288 VA: 0x82EC288
	|-List<long>.RemoveAll
	|
	|-RVA: 0x82F0A6C Offset: 0x82F0A6C VA: 0x82F0A6C
	|-List<IntPtr>.RemoveAll
	|
	|-RVA: 0x82F5384 Offset: 0x82F5384 VA: 0x82F5384
	|-List<IntervalNode>.RemoveAll
	|
	|-RVA: 0x82F9F1C Offset: 0x82F9F1C VA: 0x82F9F1C
	|-List<IntervalTreeNode>.RemoveAll
	|
	|-RVA: 0x82FEB54 Offset: 0x82FEB54 VA: 0x82FEB54
	|-List<Matrix4x4>.RemoveAll
	|
	|-RVA: 0x8303460 Offset: 0x8303460 VA: 0x8303460
	|-List<object>.RemoveAll
	|
	|-RVA: 0x8307DDC Offset: 0x8307DDC VA: 0x8307DDC
	|-List<Playable>.RemoveAll
	|
	|-RVA: 0x830C7A8 Offset: 0x830C7A8 VA: 0x830C7A8
	|-List<PlayableBinding>.RemoveAll
	|
	|-RVA: 0x83113EC Offset: 0x83113EC VA: 0x83113EC
	|-List<PropertyMetadata>.RemoveAll
	|
	|-RVA: 0x831607C Offset: 0x831607C VA: 0x831607C
	|-List<PropertyMetadata>.RemoveAll
	|
	|-RVA: 0x831AD58 Offset: 0x831AD58 VA: 0x831AD58
	|-List<Quaternion>.RemoveAll
	|
	|-RVA: 0x831F93C Offset: 0x831F93C VA: 0x831F93C
	|-List<RaycastHit>.RemoveAll
	|
	|-RVA: 0x83245B4 Offset: 0x83245B4 VA: 0x83245B4
	|-List<RaycastHit2D>.RemoveAll
	|
	|-RVA: 0x8329234 Offset: 0x8329234 VA: 0x8329234
	|-List<Rect>.RemoveAll
	|
	|-RVA: 0x832DA98 Offset: 0x832DA98 VA: 0x832DA98
	|-List<ResourceID>.RemoveAll
	|
	|-RVA: 0x8332274 Offset: 0x8332274 VA: 0x8332274
	|-List<sbyte>.RemoveAll
	|
	|-RVA: 0x8336A74 Offset: 0x8336A74 VA: 0x8336A74
	|-List<Scene>.RemoveAll
	|
	|-RVA: 0x833B310 Offset: 0x833B310 VA: 0x833B310
	|-List<float>.RemoveAll
	|
	|-RVA: 0x8340260 Offset: 0x8340260 VA: 0x8340260
	|-List<SphericalHarmonicsL2>.RemoveAll
	|
	|-RVA: 0x8344F4C Offset: 0x8344F4C VA: 0x8344F4C
	|-List<SubMeshDescriptor>.RemoveAll
	|
	|-RVA: 0x837D400 Offset: 0x837D400 VA: 0x837D400
	|-List<UGCBytecodeInstruction>.RemoveAll
	|
	|-RVA: 0x838241C Offset: 0x838241C VA: 0x838241C
	|-List<UIVertex>.RemoveAll
	|
	|-RVA: 0x8386EC4 Offset: 0x8386EC4 VA: 0x8386EC4
	|-List<UInt128>.RemoveAll
	|
	|-RVA: 0x838B6E8 Offset: 0x838B6E8 VA: 0x838B6E8
	|-List<ushort>.RemoveAll
	|
	|-RVA: 0x838FECC Offset: 0x838FECC VA: 0x838FECC
	|-List<uint>.RemoveAll
	|
	|-RVA: 0x83946B4 Offset: 0x83946B4 VA: 0x83946B4
	|-List<UInt32Enum>.RemoveAll
	|
	|-RVA: 0x8398E9C Offset: 0x8398E9C VA: 0x8398E9C
	|-List<ulong>.RemoveAll
	|
	|-RVA: 0x839D810 Offset: 0x839D810 VA: 0x839D810
	|-List<Vector2>.RemoveAll
	|
	|-RVA: 0x83A2040 Offset: 0x83A2040 VA: 0x83A2040
	|-List<Vector2Int>.RemoveAll
	|
	|-RVA: 0x83A6B80 Offset: 0x83A6B80 VA: 0x83A6B80
	|-List<Vector3>.RemoveAll
	|
	|-RVA: 0x83AB79C Offset: 0x83AB79C VA: 0x83AB79C
	|-List<Vector4>.RemoveAll
	|
	|-RVA: 0x83B011C Offset: 0x83B011C VA: 0x83B011C
	|-List<VertexAttributeDescriptor>.RemoveAll
	|
	|-RVA: 0x83B67F8 Offset: 0x83B67F8 VA: 0x83B67F8
	|-List<__Il2CppFullySharedGenericType>.RemoveAll
	|
	|-RVA: 0x83BB820 Offset: 0x83BB820 VA: 0x83BB820
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.RemoveAll
	|
	|-RVA: 0x83C0558 Offset: 0x83C0558 VA: 0x83C0558
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.RemoveAll
	|
	|-RVA: 0x83C4FF4 Offset: 0x83C4FF4 VA: 0x83C4FF4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.RemoveAll
	|
	|-RVA: 0x83C9BB0 Offset: 0x83C9BB0 VA: 0x83C9BB0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveAll
	|
	|-RVA: 0x83CE5A8 Offset: 0x83CE5A8 VA: 0x83CE5A8
	|-List<BeforeRenderHelper.OrderBlock>.RemoveAll
	|
	|-RVA: 0x83D2F48 Offset: 0x83D2F48 VA: 0x83D2F48
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.RemoveAll
	|
	|-RVA: 0x83D77D8 Offset: 0x83D77D8 VA: 0x83D77D8
	|-List<GrassSystem.GrassBufferInfo>.RemoveAll
	|
	|-RVA: 0x83DC164 Offset: 0x83DC164 VA: 0x83DC164
	|-List<LightmapStorage.RendererInfo>.RemoveAll
	|
	|-RVA: 0x83E1364 Offset: 0x83E1364 VA: 0x83E1364
	|-List<ParticleSystem.Particle>.RemoveAll
	|
	|-RVA: 0x83E6080 Offset: 0x83E6080 VA: 0x83E6080
	|-List<Player.MHCOMBHKKMK>.RemoveAll
	|
	|-RVA: 0x83EA9CC Offset: 0x83EA9CC VA: 0x83EA9CC
	|-List<PlayerAudioComponent.LACMABJNPLK>.RemoveAll
	|
	|-RVA: 0x83EF1C0 Offset: 0x83EF1C0 VA: 0x83EF1C0
	|-List<RegexCharClass.SingleRange>.RemoveAll
	|
	|-RVA: 0x83F3D0C Offset: 0x83F3D0C VA: 0x83F3D0C
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveAll
	|
	|-RVA: 0x83F89A4 Offset: 0x83F89A4 VA: 0x83F89A4
	|-List<UGCAssetProviderStore.IndexFileCandidate>.RemoveAll
	|
	|-RVA: 0x83FD460 Offset: 0x83FD460 VA: 0x83FD460
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.RemoveAll
	|
	|-RVA: 0x8401E30 Offset: 0x8401E30 VA: 0x8401E30
	|-List<UIInGameScene.ItemMarkOverlapEntry>.RemoveAll
	|
	|-RVA: 0x8406714 Offset: 0x8406714 VA: 0x8406714
	|-List<UIModelAdminAbuse.PlayerStateBuff>.RemoveAll
	|
	|-RVA: 0x840B0A0 Offset: 0x840B0A0 VA: 0x840B0A0
	|-List<UIPanel.NativeDrawCallRange>.RemoveAll
	|
	|-RVA: 0x840FCE4 Offset: 0x840FCE4 VA: 0x840FCE4
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveAll
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B028 Offset: 0x822B028 VA: 0x822B028
	|-List<ArraySegment<byte>>.RemoveAt
	|
	|-RVA: 0x822FC38 Offset: 0x822FC38 VA: 0x822FC38
	|-List<IntervalTree.Entry<object>>.RemoveAt
	|
	|-RVA: 0x82346F0 Offset: 0x82346F0 VA: 0x82346F0
	|-List<KeyValuePair<Bounds, object>>.RemoveAt
	|
	|-RVA: 0x8238F70 Offset: 0x8238F70 VA: 0x8238F70
	|-List<KeyValuePair<byte, uint>>.RemoveAt
	|
	|-RVA: 0x823D968 Offset: 0x823D968 VA: 0x823D968
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.RemoveAt
	|
	|-RVA: 0x82421E8 Offset: 0x82421E8 VA: 0x82421E8
	|-List<KeyValuePair<int, bool>>.RemoveAt
	|
	|-RVA: 0x82469D4 Offset: 0x82469D4 VA: 0x82469D4
	|-List<KeyValuePair<int, short>>.RemoveAt
	|
	|-RVA: 0x824B1C0 Offset: 0x824B1C0 VA: 0x824B1C0
	|-List<KeyValuePair<int, int>>.RemoveAt
	|
	|-RVA: 0x824FB18 Offset: 0x824FB18 VA: 0x824FB18
	|-List<KeyValuePair<int, object>>.RemoveAt
	|
	|-RVA: 0x8254368 Offset: 0x8254368 VA: 0x8254368
	|-List<KeyValuePair<int, uint>>.RemoveAt
	|
	|-RVA: 0x8258CC0 Offset: 0x8258CC0 VA: 0x8258CC0
	|-List<KeyValuePair<long, object>>.RemoveAt
	|
	|-RVA: 0x825D660 Offset: 0x825D660 VA: 0x825D660
	|-List<KeyValuePair<object, bool>>.RemoveAt
	|
	|-RVA: 0x8261FF8 Offset: 0x8261FF8 VA: 0x8261FF8
	|-List<KeyValuePair<object, int>>.RemoveAt
	|
	|-RVA: 0x8266990 Offset: 0x8266990 VA: 0x8266990
	|-List<KeyValuePair<object, long>>.RemoveAt
	|
	|-RVA: 0x826B328 Offset: 0x826B328 VA: 0x826B328
	|-List<KeyValuePair<object, object>>.RemoveAt
	|
	|-RVA: 0x826FCDC Offset: 0x826FCDC VA: 0x826FCDC
	|-List<KeyValuePair<ResourceID, object>>.RemoveAt
	|
	|-RVA: 0x8274698 Offset: 0x8274698 VA: 0x8274698
	|-List<KeyValuePair<float, object>>.RemoveAt
	|
	|-RVA: 0x8278EE8 Offset: 0x8278EE8 VA: 0x8278EE8
	|-List<KeyValuePair<uint, bool>>.RemoveAt
	|
	|-RVA: 0x827D6D4 Offset: 0x827D6D4 VA: 0x827D6D4
	|-List<KeyValuePair<uint, int>>.RemoveAt
	|
	|-RVA: 0x828202C Offset: 0x828202C VA: 0x828202C
	|-List<KeyValuePair<uint, object>>.RemoveAt
	|
	|-RVA: 0x828687C Offset: 0x828687C VA: 0x828687C
	|-List<KeyValuePair<uint, uint>>.RemoveAt
	|
	|-RVA: 0x828B440 Offset: 0x828B440 VA: 0x828B440
	|-List<KeyValuePair<Vector3, float>>.RemoveAt
	|
	|-RVA: 0x8290044 Offset: 0x8290044 VA: 0x8290044
	|-List<ValueTuple<object, object, float>>.RemoveAt
	|
	|-RVA: 0x82948F4 Offset: 0x82948F4 VA: 0x82948F4
	|-List<AnimatorClipInfo>.RemoveAt
	|
	|-RVA: 0x82992C0 Offset: 0x82992C0 VA: 0x82992C0
	|-List<AnimatorClipInfoEx>.RemoveAt
	|
	|-RVA: 0x829DCD4 Offset: 0x829DCD4 VA: 0x829DCD4
	|-List<BoneWeight>.RemoveAt
	|
	|-RVA: 0x82A24F4 Offset: 0x82A24F4 VA: 0x82A24F4
	|-List<bool>.RemoveAt
	|
	|-RVA: 0x82A70AC Offset: 0x82A70AC VA: 0x82A70AC
	|-List<Bounds>.RemoveAt
	|
	|-RVA: 0x82AB90C Offset: 0x82AB90C VA: 0x82AB90C
	|-List<byte>.RemoveAt
	|
	|-RVA: 0x82B00F0 Offset: 0x82B00F0 VA: 0x82B00F0
	|-List<char>.RemoveAt
	|
	|-RVA: 0x82B4CB4 Offset: 0x82B4CB4 VA: 0x82B4CB4
	|-List<Color>.RemoveAt
	|
	|-RVA: 0x82B94EC Offset: 0x82B94EC VA: 0x82B94EC
	|-List<Color32>.RemoveAt
	|
	|-RVA: 0x82BE4C8 Offset: 0x82BE4C8 VA: 0x82BE4C8
	|-List<CombineInstance>.RemoveAt
	|
	|-RVA: 0x82C2EE4 Offset: 0x82C2EE4 VA: 0x82C2EE4
	|-List<ConstraintSource>.RemoveAt
	|
	|-RVA: 0x82C77E4 Offset: 0x82C77E4 VA: 0x82C77E4
	|-List<double>.RemoveAt
	|
	|-RVA: 0x82CC3A0 Offset: 0x82CC3A0 VA: 0x82CC3A0
	|-List<EntityInfo>.RemoveAt
	|
	|-RVA: 0x82D0D9C Offset: 0x82D0D9C VA: 0x82D0D9C
	|-List<FCoroutine>.RemoveAt
	|
	|-RVA: 0x82D57EC Offset: 0x82D57EC VA: 0x82D57EC
	|-List<Frame>.RemoveAt
	|
	|-RVA: 0x82DA434 Offset: 0x82DA434 VA: 0x82DA434
	|-List<HMGPJFPFGNN>.RemoveAt
	|
	|-RVA: 0x82DEC8C Offset: 0x82DEC8C VA: 0x82DEC8C
	|-List<short>.RemoveAt
	|
	|-RVA: 0x82E3474 Offset: 0x82E3474 VA: 0x82E3474
	|-List<int>.RemoveAt
	|
	|-RVA: 0x82E7C5C Offset: 0x82E7C5C VA: 0x82E7C5C
	|-List<Int32Enum>.RemoveAt
	|
	|-RVA: 0x82EC440 Offset: 0x82EC440 VA: 0x82EC440
	|-List<long>.RemoveAt
	|
	|-RVA: 0x82F0C24 Offset: 0x82F0C24 VA: 0x82F0C24
	|-List<IntPtr>.RemoveAt
	|
	|-RVA: 0x82F5564 Offset: 0x82F5564 VA: 0x82F5564
	|-List<IntervalNode>.RemoveAt
	|
	|-RVA: 0x82FA138 Offset: 0x82FA138 VA: 0x82FA138
	|-List<IntervalTreeNode>.RemoveAt
	|
	|-RVA: 0x82FED78 Offset: 0x82FED78 VA: 0x82FED78
	|-List<Matrix4x4>.RemoveAt
	|
	|-RVA: 0x830363C Offset: 0x830363C VA: 0x830363C
	|-List<object>.RemoveAt
	|
	|-RVA: 0x8307FBC Offset: 0x8307FBC VA: 0x8307FBC
	|-List<Playable>.RemoveAt
	|
	|-RVA: 0x830C9CC Offset: 0x830C9CC VA: 0x830C9CC
	|-List<PlayableBinding>.RemoveAt
	|
	|-RVA: 0x8311628 Offset: 0x8311628 VA: 0x8311628
	|-List<PropertyMetadata>.RemoveAt
	|
	|-RVA: 0x83162B8 Offset: 0x83162B8 VA: 0x83162B8
	|-List<PropertyMetadata>.RemoveAt
	|
	|-RVA: 0x831AF40 Offset: 0x831AF40 VA: 0x831AF40
	|-List<Quaternion>.RemoveAt
	|
	|-RVA: 0x831FB60 Offset: 0x831FB60 VA: 0x831FB60
	|-List<RaycastHit>.RemoveAt
	|
	|-RVA: 0x83247D0 Offset: 0x83247D0 VA: 0x83247D0
	|-List<RaycastHit2D>.RemoveAt
	|
	|-RVA: 0x832941C Offset: 0x832941C VA: 0x832941C
	|-List<Rect>.RemoveAt
	|
	|-RVA: 0x832DC54 Offset: 0x832DC54 VA: 0x832DC54
	|-List<ResourceID>.RemoveAt
	|
	|-RVA: 0x8332430 Offset: 0x8332430 VA: 0x8332430
	|-List<sbyte>.RemoveAt
	|
	|-RVA: 0x8336C30 Offset: 0x8336C30 VA: 0x8336C30
	|-List<Scene>.RemoveAt
	|
	|-RVA: 0x833B4D4 Offset: 0x833B4D4 VA: 0x833B4D4
	|-List<float>.RemoveAt
	|
	|-RVA: 0x83404C4 Offset: 0x83404C4 VA: 0x83404C4
	|-List<SphericalHarmonicsL2>.RemoveAt
	|
	|-RVA: 0x8345168 Offset: 0x8345168 VA: 0x8345168
	|-List<SubMeshDescriptor>.RemoveAt
	|
	|-RVA: 0x837D61C Offset: 0x837D61C VA: 0x837D61C
	|-List<UGCBytecodeInstruction>.RemoveAt
	|
	|-RVA: 0x8382680 Offset: 0x8382680 VA: 0x8382680
	|-List<UIVertex>.RemoveAt
	|
	|-RVA: 0x83870A0 Offset: 0x83870A0 VA: 0x83870A0
	|-List<UInt128>.RemoveAt
	|
	|-RVA: 0x838B8A0 Offset: 0x838B8A0 VA: 0x838B8A0
	|-List<ushort>.RemoveAt
	|
	|-RVA: 0x8390088 Offset: 0x8390088 VA: 0x8390088
	|-List<uint>.RemoveAt
	|
	|-RVA: 0x8394870 Offset: 0x8394870 VA: 0x8394870
	|-List<UInt32Enum>.RemoveAt
	|
	|-RVA: 0x8399054 Offset: 0x8399054 VA: 0x8399054
	|-List<ulong>.RemoveAt
	|
	|-RVA: 0x839D9EC Offset: 0x839D9EC VA: 0x839D9EC
	|-List<Vector2>.RemoveAt
	|
	|-RVA: 0x83A21FC Offset: 0x83A21FC VA: 0x83A21FC
	|-List<Vector2Int>.RemoveAt
	|
	|-RVA: 0x83A6D84 Offset: 0x83A6D84 VA: 0x83A6D84
	|-List<Vector3>.RemoveAt
	|
	|-RVA: 0x83AB984 Offset: 0x83AB984 VA: 0x83AB984
	|-List<Vector4>.RemoveAt
	|
	|-RVA: 0x83B02FC Offset: 0x83B02FC VA: 0x83B02FC
	|-List<VertexAttributeDescriptor>.RemoveAt
	|
	|-RVA: 0x83B6CB4 Offset: 0x83B6CB4 VA: 0x83B6CB4
	|-List<__Il2CppFullySharedGenericType>.RemoveAt
	|
	|-RVA: 0x83BBA24 Offset: 0x83BBA24 VA: 0x83BBA24
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.RemoveAt
	|
	|-RVA: 0x83C078C Offset: 0x83C078C VA: 0x83C078C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.RemoveAt
	|
	|-RVA: 0x83C51D4 Offset: 0x83C51D4 VA: 0x83C51D4
	|-List<AdminAbuseChatHistoryFeed.StableKey>.RemoveAt
	|
	|-RVA: 0x83C9DCC Offset: 0x83C9DCC VA: 0x83C9DCC
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveAt
	|
	|-RVA: 0x83CE7AC Offset: 0x83CE7AC VA: 0x83CE7AC
	|-List<BeforeRenderHelper.OrderBlock>.RemoveAt
	|
	|-RVA: 0x83D314C Offset: 0x83D314C VA: 0x83D314C
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.RemoveAt
	|
	|-RVA: 0x83D7994 Offset: 0x83D7994 VA: 0x83D7994
	|-List<GrassSystem.GrassBufferInfo>.RemoveAt
	|
	|-RVA: 0x83DC388 Offset: 0x83DC388 VA: 0x83DC388
	|-List<LightmapStorage.RendererInfo>.RemoveAt
	|
	|-RVA: 0x83E15DC Offset: 0x83E15DC VA: 0x83E15DC
	|-List<ParticleSystem.Particle>.RemoveAt
	|
	|-RVA: 0x83E62B8 Offset: 0x83E62B8 VA: 0x83E62B8
	|-List<Player.MHCOMBHKKMK>.RemoveAt
	|
	|-RVA: 0x83EAB88 Offset: 0x83EAB88 VA: 0x83EAB88
	|-List<PlayerAudioComponent.LACMABJNPLK>.RemoveAt
	|
	|-RVA: 0x83EF37C Offset: 0x83EF37C VA: 0x83EF37C
	|-List<RegexCharClass.SingleRange>.RemoveAt
	|
	|-RVA: 0x83F3F4C Offset: 0x83F3F4C VA: 0x83F3F4C
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveAt
	|
	|-RVA: 0x83F8BE0 Offset: 0x83F8BE0 VA: 0x83F8BE0
	|-List<UGCAssetProviderStore.IndexFileCandidate>.RemoveAt
	|
	|-RVA: 0x83FD63C Offset: 0x83FD63C VA: 0x83FD63C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.RemoveAt
	|
	|-RVA: 0x8402054 Offset: 0x8402054 VA: 0x8402054
	|-List<UIInGameScene.ItemMarkOverlapEntry>.RemoveAt
	|
	|-RVA: 0x84068D0 Offset: 0x84068D0 VA: 0x84068D0
	|-List<UIModelAdminAbuse.PlayerStateBuff>.RemoveAt
	|
	|-RVA: 0x840B2C4 Offset: 0x840B2C4 VA: 0x840B2C4
	|-List<UIPanel.NativeDrawCallRange>.RemoveAt
	|
	|-RVA: 0x840FF20 Offset: 0x840FF20 VA: 0x840FF20
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public void RemoveRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B0DC Offset: 0x822B0DC VA: 0x822B0DC
	|-List<ArraySegment<byte>>.RemoveRange
	|
	|-RVA: 0x822FCF4 Offset: 0x822FCF4 VA: 0x822FCF4
	|-List<IntervalTree.Entry<object>>.RemoveRange
	|
	|-RVA: 0x82347B0 Offset: 0x82347B0 VA: 0x82347B0
	|-List<KeyValuePair<Bounds, object>>.RemoveRange
	|
	|-RVA: 0x8239004 Offset: 0x8239004 VA: 0x8239004
	|-List<KeyValuePair<byte, uint>>.RemoveRange
	|
	|-RVA: 0x823DA28 Offset: 0x823DA28 VA: 0x823DA28
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.RemoveRange
	|
	|-RVA: 0x824227C Offset: 0x824227C VA: 0x824227C
	|-List<KeyValuePair<int, bool>>.RemoveRange
	|
	|-RVA: 0x8246A68 Offset: 0x8246A68 VA: 0x8246A68
	|-List<KeyValuePair<int, short>>.RemoveRange
	|
	|-RVA: 0x824B254 Offset: 0x824B254 VA: 0x824B254
	|-List<KeyValuePair<int, int>>.RemoveRange
	|
	|-RVA: 0x824FBD0 Offset: 0x824FBD0 VA: 0x824FBD0
	|-List<KeyValuePair<int, object>>.RemoveRange
	|
	|-RVA: 0x82543FC Offset: 0x82543FC VA: 0x82543FC
	|-List<KeyValuePair<int, uint>>.RemoveRange
	|
	|-RVA: 0x8258D78 Offset: 0x8258D78 VA: 0x8258D78
	|-List<KeyValuePair<long, object>>.RemoveRange
	|
	|-RVA: 0x825D714 Offset: 0x825D714 VA: 0x825D714
	|-List<KeyValuePair<object, bool>>.RemoveRange
	|
	|-RVA: 0x82620AC Offset: 0x82620AC VA: 0x82620AC
	|-List<KeyValuePair<object, int>>.RemoveRange
	|
	|-RVA: 0x8266A44 Offset: 0x8266A44 VA: 0x8266A44
	|-List<KeyValuePair<object, long>>.RemoveRange
	|
	|-RVA: 0x826B3DC Offset: 0x826B3DC VA: 0x826B3DC
	|-List<KeyValuePair<object, object>>.RemoveRange
	|
	|-RVA: 0x826FD94 Offset: 0x826FD94 VA: 0x826FD94
	|-List<KeyValuePair<ResourceID, object>>.RemoveRange
	|
	|-RVA: 0x8274750 Offset: 0x8274750 VA: 0x8274750
	|-List<KeyValuePair<float, object>>.RemoveRange
	|
	|-RVA: 0x8278F7C Offset: 0x8278F7C VA: 0x8278F7C
	|-List<KeyValuePair<uint, bool>>.RemoveRange
	|
	|-RVA: 0x827D768 Offset: 0x827D768 VA: 0x827D768
	|-List<KeyValuePair<uint, int>>.RemoveRange
	|
	|-RVA: 0x82820E4 Offset: 0x82820E4 VA: 0x82820E4
	|-List<KeyValuePair<uint, object>>.RemoveRange
	|
	|-RVA: 0x8286910 Offset: 0x8286910 VA: 0x8286910
	|-List<KeyValuePair<uint, uint>>.RemoveRange
	|
	|-RVA: 0x828B4D4 Offset: 0x828B4D4 VA: 0x828B4D4
	|-List<KeyValuePair<Vector3, float>>.RemoveRange
	|
	|-RVA: 0x8290100 Offset: 0x8290100 VA: 0x8290100
	|-List<ValueTuple<object, object, float>>.RemoveRange
	|
	|-RVA: 0x8294988 Offset: 0x8294988 VA: 0x8294988
	|-List<AnimatorClipInfo>.RemoveRange
	|
	|-RVA: 0x8299354 Offset: 0x8299354 VA: 0x8299354
	|-List<AnimatorClipInfoEx>.RemoveRange
	|
	|-RVA: 0x829DD68 Offset: 0x829DD68 VA: 0x829DD68
	|-List<BoneWeight>.RemoveRange
	|
	|-RVA: 0x82A2588 Offset: 0x82A2588 VA: 0x82A2588
	|-List<bool>.RemoveRange
	|
	|-RVA: 0x82A7140 Offset: 0x82A7140 VA: 0x82A7140
	|-List<Bounds>.RemoveRange
	|
	|-RVA: 0x82AB9A0 Offset: 0x82AB9A0 VA: 0x82AB9A0
	|-List<byte>.RemoveRange
	|
	|-RVA: 0x82B0184 Offset: 0x82B0184 VA: 0x82B0184
	|-List<char>.RemoveRange
	|
	|-RVA: 0x82B4D48 Offset: 0x82B4D48 VA: 0x82B4D48
	|-List<Color>.RemoveRange
	|
	|-RVA: 0x82B9580 Offset: 0x82B9580 VA: 0x82B9580
	|-List<Color32>.RemoveRange
	|
	|-RVA: 0x82BE55C Offset: 0x82BE55C VA: 0x82BE55C
	|-List<CombineInstance>.RemoveRange
	|
	|-RVA: 0x82C2F98 Offset: 0x82C2F98 VA: 0x82C2F98
	|-List<ConstraintSource>.RemoveRange
	|
	|-RVA: 0x82C7878 Offset: 0x82C7878 VA: 0x82C7878
	|-List<double>.RemoveRange
	|
	|-RVA: 0x82CC45C Offset: 0x82CC45C VA: 0x82CC45C
	|-List<EntityInfo>.RemoveRange
	|
	|-RVA: 0x82D0E50 Offset: 0x82D0E50 VA: 0x82D0E50
	|-List<FCoroutine>.RemoveRange
	|
	|-RVA: 0x82D58A8 Offset: 0x82D58A8 VA: 0x82D58A8
	|-List<Frame>.RemoveRange
	|
	|-RVA: 0x82DA4C8 Offset: 0x82DA4C8 VA: 0x82DA4C8
	|-List<HMGPJFPFGNN>.RemoveRange
	|
	|-RVA: 0x82DED20 Offset: 0x82DED20 VA: 0x82DED20
	|-List<short>.RemoveRange
	|
	|-RVA: 0x82E3508 Offset: 0x82E3508 VA: 0x82E3508
	|-List<int>.RemoveRange
	|
	|-RVA: 0x82E7CF0 Offset: 0x82E7CF0 VA: 0x82E7CF0
	|-List<Int32Enum>.RemoveRange
	|
	|-RVA: 0x82EC4D4 Offset: 0x82EC4D4 VA: 0x82EC4D4
	|-List<long>.RemoveRange
	|
	|-RVA: 0x82F0CB8 Offset: 0x82F0CB8 VA: 0x82F0CB8
	|-List<IntPtr>.RemoveRange
	|
	|-RVA: 0x82F55F8 Offset: 0x82F55F8 VA: 0x82F55F8
	|-List<IntervalNode>.RemoveRange
	|
	|-RVA: 0x82FA1CC Offset: 0x82FA1CC VA: 0x82FA1CC
	|-List<IntervalTreeNode>.RemoveRange
	|
	|-RVA: 0x82FEE0C Offset: 0x82FEE0C VA: 0x82FEE0C
	|-List<Matrix4x4>.RemoveRange
	|
	|-RVA: 0x83036F0 Offset: 0x83036F0 VA: 0x83036F0
	|-List<object>.RemoveRange
	|
	|-RVA: 0x8308050 Offset: 0x8308050 VA: 0x8308050
	|-List<Playable>.RemoveRange
	|
	|-RVA: 0x830CA88 Offset: 0x830CA88 VA: 0x830CA88
	|-List<PlayableBinding>.RemoveRange
	|
	|-RVA: 0x83116E4 Offset: 0x83116E4 VA: 0x83116E4
	|-List<PropertyMetadata>.RemoveRange
	|
	|-RVA: 0x8316374 Offset: 0x8316374 VA: 0x8316374
	|-List<PropertyMetadata>.RemoveRange
	|
	|-RVA: 0x831AFD4 Offset: 0x831AFD4 VA: 0x831AFD4
	|-List<Quaternion>.RemoveRange
	|
	|-RVA: 0x831FBF4 Offset: 0x831FBF4 VA: 0x831FBF4
	|-List<RaycastHit>.RemoveRange
	|
	|-RVA: 0x8324864 Offset: 0x8324864 VA: 0x8324864
	|-List<RaycastHit2D>.RemoveRange
	|
	|-RVA: 0x83294B0 Offset: 0x83294B0 VA: 0x83294B0
	|-List<Rect>.RemoveRange
	|
	|-RVA: 0x832DCE8 Offset: 0x832DCE8 VA: 0x832DCE8
	|-List<ResourceID>.RemoveRange
	|
	|-RVA: 0x83324C4 Offset: 0x83324C4 VA: 0x83324C4
	|-List<sbyte>.RemoveRange
	|
	|-RVA: 0x8336CC4 Offset: 0x8336CC4 VA: 0x8336CC4
	|-List<Scene>.RemoveRange
	|
	|-RVA: 0x833B568 Offset: 0x833B568 VA: 0x833B568
	|-List<float>.RemoveRange
	|
	|-RVA: 0x8340558 Offset: 0x8340558 VA: 0x8340558
	|-List<SphericalHarmonicsL2>.RemoveRange
	|
	|-RVA: 0x83451FC Offset: 0x83451FC VA: 0x83451FC
	|-List<SubMeshDescriptor>.RemoveRange
	|
	|-RVA: 0x837D6B0 Offset: 0x837D6B0 VA: 0x837D6B0
	|-List<UGCBytecodeInstruction>.RemoveRange
	|
	|-RVA: 0x8382714 Offset: 0x8382714 VA: 0x8382714
	|-List<UIVertex>.RemoveRange
	|
	|-RVA: 0x8387134 Offset: 0x8387134 VA: 0x8387134
	|-List<UInt128>.RemoveRange
	|
	|-RVA: 0x838B934 Offset: 0x838B934 VA: 0x838B934
	|-List<ushort>.RemoveRange
	|
	|-RVA: 0x839011C Offset: 0x839011C VA: 0x839011C
	|-List<uint>.RemoveRange
	|
	|-RVA: 0x8394904 Offset: 0x8394904 VA: 0x8394904
	|-List<UInt32Enum>.RemoveRange
	|
	|-RVA: 0x83990E8 Offset: 0x83990E8 VA: 0x83990E8
	|-List<ulong>.RemoveRange
	|
	|-RVA: 0x839DA80 Offset: 0x839DA80 VA: 0x839DA80
	|-List<Vector2>.RemoveRange
	|
	|-RVA: 0x83A2290 Offset: 0x83A2290 VA: 0x83A2290
	|-List<Vector2Int>.RemoveRange
	|
	|-RVA: 0x83A6E18 Offset: 0x83A6E18 VA: 0x83A6E18
	|-List<Vector3>.RemoveRange
	|
	|-RVA: 0x83ABA18 Offset: 0x83ABA18 VA: 0x83ABA18
	|-List<Vector4>.RemoveRange
	|
	|-RVA: 0x83B0390 Offset: 0x83B0390 VA: 0x83B0390
	|-List<VertexAttributeDescriptor>.RemoveRange
	|
	|-RVA: 0x83B6EA4 Offset: 0x83B6EA4 VA: 0x83B6EA4
	|-List<__Il2CppFullySharedGenericType>.RemoveRange
	|
	|-RVA: 0x83BBADC Offset: 0x83BBADC VA: 0x83BBADC
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.RemoveRange
	|
	|-RVA: 0x83C0868 Offset: 0x83C0868 VA: 0x83C0868
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.RemoveRange
	|
	|-RVA: 0x83C5268 Offset: 0x83C5268 VA: 0x83C5268
	|-List<AdminAbuseChatHistoryFeed.StableKey>.RemoveRange
	|
	|-RVA: 0x83C9E60 Offset: 0x83C9E60 VA: 0x83C9E60
	|-List<AnimationOutputWeightProcessor.WeightInfo>.RemoveRange
	|
	|-RVA: 0x83CE864 Offset: 0x83CE864 VA: 0x83CE864
	|-List<BeforeRenderHelper.OrderBlock>.RemoveRange
	|
	|-RVA: 0x83D3200 Offset: 0x83D3200 VA: 0x83D3200
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.RemoveRange
	|
	|-RVA: 0x83D7A28 Offset: 0x83D7A28 VA: 0x83D7A28
	|-List<GrassSystem.GrassBufferInfo>.RemoveRange
	|
	|-RVA: 0x83DC444 Offset: 0x83DC444 VA: 0x83DC444
	|-List<LightmapStorage.RendererInfo>.RemoveRange
	|
	|-RVA: 0x83E1670 Offset: 0x83E1670 VA: 0x83E1670
	|-List<ParticleSystem.Particle>.RemoveRange
	|
	|-RVA: 0x83E6378 Offset: 0x83E6378 VA: 0x83E6378
	|-List<Player.MHCOMBHKKMK>.RemoveRange
	|
	|-RVA: 0x83EAC1C Offset: 0x83EAC1C VA: 0x83EAC1C
	|-List<PlayerAudioComponent.LACMABJNPLK>.RemoveRange
	|
	|-RVA: 0x83EF410 Offset: 0x83EF410 VA: 0x83EF410
	|-List<RegexCharClass.SingleRange>.RemoveRange
	|
	|-RVA: 0x83F400C Offset: 0x83F400C VA: 0x83F400C
	|-List<TimeNotificationBehaviour.NotificationEntry>.RemoveRange
	|
	|-RVA: 0x83F8C9C Offset: 0x83F8C9C VA: 0x83F8C9C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.RemoveRange
	|
	|-RVA: 0x83FD6D0 Offset: 0x83FD6D0 VA: 0x83FD6D0
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.RemoveRange
	|
	|-RVA: 0x8402110 Offset: 0x8402110 VA: 0x8402110
	|-List<UIInGameScene.ItemMarkOverlapEntry>.RemoveRange
	|
	|-RVA: 0x8406964 Offset: 0x8406964 VA: 0x8406964
	|-List<UIModelAdminAbuse.PlayerStateBuff>.RemoveRange
	|
	|-RVA: 0x840B380 Offset: 0x840B380 VA: 0x840B380
	|-List<UIPanel.NativeDrawCallRange>.RemoveRange
	|
	|-RVA: 0x840FFDC Offset: 0x840FFDC VA: 0x840FFDC
	|-List<UnitySynchronizationContext.WorkRequest>.RemoveRange
	*/

	// RVA: -1 Offset: -1
	public void Reverse() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B1C0 Offset: 0x822B1C0 VA: 0x822B1C0
	|-List<ArraySegment<byte>>.Reverse
	|
	|-RVA: 0x822FDD8 Offset: 0x822FDD8 VA: 0x822FDD8
	|-List<IntervalTree.Entry<object>>.Reverse
	|
	|-RVA: 0x8234894 Offset: 0x8234894 VA: 0x8234894
	|-List<KeyValuePair<Bounds, object>>.Reverse
	|
	|-RVA: 0x82390D8 Offset: 0x82390D8 VA: 0x82390D8
	|-List<KeyValuePair<byte, uint>>.Reverse
	|
	|-RVA: 0x823DB0C Offset: 0x823DB0C VA: 0x823DB0C
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Reverse
	|
	|-RVA: 0x8242350 Offset: 0x8242350 VA: 0x8242350
	|-List<KeyValuePair<int, bool>>.Reverse
	|
	|-RVA: 0x8246B3C Offset: 0x8246B3C VA: 0x8246B3C
	|-List<KeyValuePair<int, short>>.Reverse
	|
	|-RVA: 0x824B328 Offset: 0x824B328 VA: 0x824B328
	|-List<KeyValuePair<int, int>>.Reverse
	|
	|-RVA: 0x824FCB4 Offset: 0x824FCB4 VA: 0x824FCB4
	|-List<KeyValuePair<int, object>>.Reverse
	|
	|-RVA: 0x82544D0 Offset: 0x82544D0 VA: 0x82544D0
	|-List<KeyValuePair<int, uint>>.Reverse
	|
	|-RVA: 0x8258E5C Offset: 0x8258E5C VA: 0x8258E5C
	|-List<KeyValuePair<long, object>>.Reverse
	|
	|-RVA: 0x825D7F8 Offset: 0x825D7F8 VA: 0x825D7F8
	|-List<KeyValuePair<object, bool>>.Reverse
	|
	|-RVA: 0x8262190 Offset: 0x8262190 VA: 0x8262190
	|-List<KeyValuePair<object, int>>.Reverse
	|
	|-RVA: 0x8266B28 Offset: 0x8266B28 VA: 0x8266B28
	|-List<KeyValuePair<object, long>>.Reverse
	|
	|-RVA: 0x826B4C0 Offset: 0x826B4C0 VA: 0x826B4C0
	|-List<KeyValuePair<object, object>>.Reverse
	|
	|-RVA: 0x826FE78 Offset: 0x826FE78 VA: 0x826FE78
	|-List<KeyValuePair<ResourceID, object>>.Reverse
	|
	|-RVA: 0x8274834 Offset: 0x8274834 VA: 0x8274834
	|-List<KeyValuePair<float, object>>.Reverse
	|
	|-RVA: 0x8279050 Offset: 0x8279050 VA: 0x8279050
	|-List<KeyValuePair<uint, bool>>.Reverse
	|
	|-RVA: 0x827D83C Offset: 0x827D83C VA: 0x827D83C
	|-List<KeyValuePair<uint, int>>.Reverse
	|
	|-RVA: 0x82821C8 Offset: 0x82821C8 VA: 0x82821C8
	|-List<KeyValuePair<uint, object>>.Reverse
	|
	|-RVA: 0x82869E4 Offset: 0x82869E4 VA: 0x82869E4
	|-List<KeyValuePair<uint, uint>>.Reverse
	|
	|-RVA: 0x828B5A8 Offset: 0x828B5A8 VA: 0x828B5A8
	|-List<KeyValuePair<Vector3, float>>.Reverse
	|
	|-RVA: 0x82901E4 Offset: 0x82901E4 VA: 0x82901E4
	|-List<ValueTuple<object, object, float>>.Reverse
	|
	|-RVA: 0x8294A5C Offset: 0x8294A5C VA: 0x8294A5C
	|-List<AnimatorClipInfo>.Reverse
	|
	|-RVA: 0x8299428 Offset: 0x8299428 VA: 0x8299428
	|-List<AnimatorClipInfoEx>.Reverse
	|
	|-RVA: 0x829DE3C Offset: 0x829DE3C VA: 0x829DE3C
	|-List<BoneWeight>.Reverse
	|
	|-RVA: 0x82A265C Offset: 0x82A265C VA: 0x82A265C
	|-List<bool>.Reverse
	|
	|-RVA: 0x82A7214 Offset: 0x82A7214 VA: 0x82A7214
	|-List<Bounds>.Reverse
	|
	|-RVA: 0x82ABA74 Offset: 0x82ABA74 VA: 0x82ABA74
	|-List<byte>.Reverse
	|
	|-RVA: 0x82B0258 Offset: 0x82B0258 VA: 0x82B0258
	|-List<char>.Reverse
	|
	|-RVA: 0x82B4E1C Offset: 0x82B4E1C VA: 0x82B4E1C
	|-List<Color>.Reverse
	|
	|-RVA: 0x82B9654 Offset: 0x82B9654 VA: 0x82B9654
	|-List<Color32>.Reverse
	|
	|-RVA: 0x82BE630 Offset: 0x82BE630 VA: 0x82BE630
	|-List<CombineInstance>.Reverse
	|
	|-RVA: 0x82C307C Offset: 0x82C307C VA: 0x82C307C
	|-List<ConstraintSource>.Reverse
	|
	|-RVA: 0x82C794C Offset: 0x82C794C VA: 0x82C794C
	|-List<double>.Reverse
	|
	|-RVA: 0x82CC540 Offset: 0x82CC540 VA: 0x82CC540
	|-List<EntityInfo>.Reverse
	|
	|-RVA: 0x82D0F34 Offset: 0x82D0F34 VA: 0x82D0F34
	|-List<FCoroutine>.Reverse
	|
	|-RVA: 0x82D598C Offset: 0x82D598C VA: 0x82D598C
	|-List<Frame>.Reverse
	|
	|-RVA: 0x82DA59C Offset: 0x82DA59C VA: 0x82DA59C
	|-List<HMGPJFPFGNN>.Reverse
	|
	|-RVA: 0x82DEDF4 Offset: 0x82DEDF4 VA: 0x82DEDF4
	|-List<short>.Reverse
	|
	|-RVA: 0x82E35DC Offset: 0x82E35DC VA: 0x82E35DC
	|-List<int>.Reverse
	|
	|-RVA: 0x82E7DC4 Offset: 0x82E7DC4 VA: 0x82E7DC4
	|-List<Int32Enum>.Reverse
	|
	|-RVA: 0x82EC5A8 Offset: 0x82EC5A8 VA: 0x82EC5A8
	|-List<long>.Reverse
	|
	|-RVA: 0x82F0D8C Offset: 0x82F0D8C VA: 0x82F0D8C
	|-List<IntPtr>.Reverse
	|
	|-RVA: 0x82F56CC Offset: 0x82F56CC VA: 0x82F56CC
	|-List<IntervalNode>.Reverse
	|
	|-RVA: 0x82FA2A0 Offset: 0x82FA2A0 VA: 0x82FA2A0
	|-List<IntervalTreeNode>.Reverse
	|
	|-RVA: 0x82FEEE0 Offset: 0x82FEEE0 VA: 0x82FEEE0
	|-List<Matrix4x4>.Reverse
	|
	|-RVA: 0x83037D4 Offset: 0x83037D4 VA: 0x83037D4
	|-List<object>.Reverse
	|
	|-RVA: 0x8308124 Offset: 0x8308124 VA: 0x8308124
	|-List<Playable>.Reverse
	|
	|-RVA: 0x830CB6C Offset: 0x830CB6C VA: 0x830CB6C
	|-List<PlayableBinding>.Reverse
	|
	|-RVA: 0x83117C8 Offset: 0x83117C8 VA: 0x83117C8
	|-List<PropertyMetadata>.Reverse
	|
	|-RVA: 0x8316458 Offset: 0x8316458 VA: 0x8316458
	|-List<PropertyMetadata>.Reverse
	|
	|-RVA: 0x831B0A8 Offset: 0x831B0A8 VA: 0x831B0A8
	|-List<Quaternion>.Reverse
	|
	|-RVA: 0x831FCC8 Offset: 0x831FCC8 VA: 0x831FCC8
	|-List<RaycastHit>.Reverse
	|
	|-RVA: 0x8324938 Offset: 0x8324938 VA: 0x8324938
	|-List<RaycastHit2D>.Reverse
	|
	|-RVA: 0x8329584 Offset: 0x8329584 VA: 0x8329584
	|-List<Rect>.Reverse
	|
	|-RVA: 0x832DDBC Offset: 0x832DDBC VA: 0x832DDBC
	|-List<ResourceID>.Reverse
	|
	|-RVA: 0x8332598 Offset: 0x8332598 VA: 0x8332598
	|-List<sbyte>.Reverse
	|
	|-RVA: 0x8336D98 Offset: 0x8336D98 VA: 0x8336D98
	|-List<Scene>.Reverse
	|
	|-RVA: 0x833B63C Offset: 0x833B63C VA: 0x833B63C
	|-List<float>.Reverse
	|
	|-RVA: 0x834062C Offset: 0x834062C VA: 0x834062C
	|-List<SphericalHarmonicsL2>.Reverse
	|
	|-RVA: 0x83452D0 Offset: 0x83452D0 VA: 0x83452D0
	|-List<SubMeshDescriptor>.Reverse
	|
	|-RVA: 0x837D784 Offset: 0x837D784 VA: 0x837D784
	|-List<UGCBytecodeInstruction>.Reverse
	|
	|-RVA: 0x83827E8 Offset: 0x83827E8 VA: 0x83827E8
	|-List<UIVertex>.Reverse
	|
	|-RVA: 0x8387208 Offset: 0x8387208 VA: 0x8387208
	|-List<UInt128>.Reverse
	|
	|-RVA: 0x838BA08 Offset: 0x838BA08 VA: 0x838BA08
	|-List<ushort>.Reverse
	|
	|-RVA: 0x83901F0 Offset: 0x83901F0 VA: 0x83901F0
	|-List<uint>.Reverse
	|
	|-RVA: 0x83949D8 Offset: 0x83949D8 VA: 0x83949D8
	|-List<UInt32Enum>.Reverse
	|
	|-RVA: 0x83991BC Offset: 0x83991BC VA: 0x83991BC
	|-List<ulong>.Reverse
	|
	|-RVA: 0x839DB54 Offset: 0x839DB54 VA: 0x839DB54
	|-List<Vector2>.Reverse
	|
	|-RVA: 0x83A2364 Offset: 0x83A2364 VA: 0x83A2364
	|-List<Vector2Int>.Reverse
	|
	|-RVA: 0x83A6EEC Offset: 0x83A6EEC VA: 0x83A6EEC
	|-List<Vector3>.Reverse
	|
	|-RVA: 0x83ABAEC Offset: 0x83ABAEC VA: 0x83ABAEC
	|-List<Vector4>.Reverse
	|
	|-RVA: 0x83B0464 Offset: 0x83B0464 VA: 0x83B0464
	|-List<VertexAttributeDescriptor>.Reverse
	|
	|-RVA: 0x83B6FB4 Offset: 0x83B6FB4 VA: 0x83B6FB4
	|-List<__Il2CppFullySharedGenericType>.Reverse
	|
	|-RVA: 0x83BBBC0 Offset: 0x83BBBC0 VA: 0x83BBBC0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Reverse
	|
	|-RVA: 0x83C094C Offset: 0x83C094C VA: 0x83C094C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Reverse
	|
	|-RVA: 0x83C533C Offset: 0x83C533C VA: 0x83C533C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Reverse
	|
	|-RVA: 0x83C9F34 Offset: 0x83C9F34 VA: 0x83C9F34
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Reverse
	|
	|-RVA: 0x83CE948 Offset: 0x83CE948 VA: 0x83CE948
	|-List<BeforeRenderHelper.OrderBlock>.Reverse
	|
	|-RVA: 0x83D32E4 Offset: 0x83D32E4 VA: 0x83D32E4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Reverse
	|
	|-RVA: 0x83D7AFC Offset: 0x83D7AFC VA: 0x83D7AFC
	|-List<GrassSystem.GrassBufferInfo>.Reverse
	|
	|-RVA: 0x83DC528 Offset: 0x83DC528 VA: 0x83DC528
	|-List<LightmapStorage.RendererInfo>.Reverse
	|
	|-RVA: 0x83E1744 Offset: 0x83E1744 VA: 0x83E1744
	|-List<ParticleSystem.Particle>.Reverse
	|
	|-RVA: 0x83E645C Offset: 0x83E645C VA: 0x83E645C
	|-List<Player.MHCOMBHKKMK>.Reverse
	|
	|-RVA: 0x83EACF0 Offset: 0x83EACF0 VA: 0x83EACF0
	|-List<PlayerAudioComponent.LACMABJNPLK>.Reverse
	|
	|-RVA: 0x83EF4E4 Offset: 0x83EF4E4 VA: 0x83EF4E4
	|-List<RegexCharClass.SingleRange>.Reverse
	|
	|-RVA: 0x83F40F0 Offset: 0x83F40F0 VA: 0x83F40F0
	|-List<TimeNotificationBehaviour.NotificationEntry>.Reverse
	|
	|-RVA: 0x83F8D80 Offset: 0x83F8D80 VA: 0x83F8D80
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Reverse
	|
	|-RVA: 0x83FD7A4 Offset: 0x83FD7A4 VA: 0x83FD7A4
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Reverse
	|
	|-RVA: 0x84021F4 Offset: 0x84021F4 VA: 0x84021F4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Reverse
	|
	|-RVA: 0x8406A38 Offset: 0x8406A38 VA: 0x8406A38
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Reverse
	|
	|-RVA: 0x840B464 Offset: 0x840B464 VA: 0x840B464
	|-List<UIPanel.NativeDrawCallRange>.Reverse
	|
	|-RVA: 0x84100C0 Offset: 0x84100C0 VA: 0x84100C0
	|-List<UnitySynchronizationContext.WorkRequest>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Reverse(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B2B8 Offset: 0x822B2B8 VA: 0x822B2B8
	|-List<ArraySegment<byte>>.Reverse
	|
	|-RVA: 0x822FED0 Offset: 0x822FED0 VA: 0x822FED0
	|-List<IntervalTree.Entry<object>>.Reverse
	|
	|-RVA: 0x823498C Offset: 0x823498C VA: 0x823498C
	|-List<KeyValuePair<Bounds, object>>.Reverse
	|
	|-RVA: 0x82391D0 Offset: 0x82391D0 VA: 0x82391D0
	|-List<KeyValuePair<byte, uint>>.Reverse
	|
	|-RVA: 0x823DC04 Offset: 0x823DC04 VA: 0x823DC04
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Reverse
	|
	|-RVA: 0x8242448 Offset: 0x8242448 VA: 0x8242448
	|-List<KeyValuePair<int, bool>>.Reverse
	|
	|-RVA: 0x8246C34 Offset: 0x8246C34 VA: 0x8246C34
	|-List<KeyValuePair<int, short>>.Reverse
	|
	|-RVA: 0x824B420 Offset: 0x824B420 VA: 0x824B420
	|-List<KeyValuePair<int, int>>.Reverse
	|
	|-RVA: 0x824FDAC Offset: 0x824FDAC VA: 0x824FDAC
	|-List<KeyValuePair<int, object>>.Reverse
	|
	|-RVA: 0x82545C8 Offset: 0x82545C8 VA: 0x82545C8
	|-List<KeyValuePair<int, uint>>.Reverse
	|
	|-RVA: 0x8258F54 Offset: 0x8258F54 VA: 0x8258F54
	|-List<KeyValuePair<long, object>>.Reverse
	|
	|-RVA: 0x825D8F0 Offset: 0x825D8F0 VA: 0x825D8F0
	|-List<KeyValuePair<object, bool>>.Reverse
	|
	|-RVA: 0x8262288 Offset: 0x8262288 VA: 0x8262288
	|-List<KeyValuePair<object, int>>.Reverse
	|
	|-RVA: 0x8266C20 Offset: 0x8266C20 VA: 0x8266C20
	|-List<KeyValuePair<object, long>>.Reverse
	|
	|-RVA: 0x826B5B8 Offset: 0x826B5B8 VA: 0x826B5B8
	|-List<KeyValuePair<object, object>>.Reverse
	|
	|-RVA: 0x826FF70 Offset: 0x826FF70 VA: 0x826FF70
	|-List<KeyValuePair<ResourceID, object>>.Reverse
	|
	|-RVA: 0x827492C Offset: 0x827492C VA: 0x827492C
	|-List<KeyValuePair<float, object>>.Reverse
	|
	|-RVA: 0x8279148 Offset: 0x8279148 VA: 0x8279148
	|-List<KeyValuePair<uint, bool>>.Reverse
	|
	|-RVA: 0x827D934 Offset: 0x827D934 VA: 0x827D934
	|-List<KeyValuePair<uint, int>>.Reverse
	|
	|-RVA: 0x82822C0 Offset: 0x82822C0 VA: 0x82822C0
	|-List<KeyValuePair<uint, object>>.Reverse
	|
	|-RVA: 0x8286ADC Offset: 0x8286ADC VA: 0x8286ADC
	|-List<KeyValuePair<uint, uint>>.Reverse
	|
	|-RVA: 0x828B6A0 Offset: 0x828B6A0 VA: 0x828B6A0
	|-List<KeyValuePair<Vector3, float>>.Reverse
	|
	|-RVA: 0x82902DC Offset: 0x82902DC VA: 0x82902DC
	|-List<ValueTuple<object, object, float>>.Reverse
	|
	|-RVA: 0x8294B54 Offset: 0x8294B54 VA: 0x8294B54
	|-List<AnimatorClipInfo>.Reverse
	|
	|-RVA: 0x8299520 Offset: 0x8299520 VA: 0x8299520
	|-List<AnimatorClipInfoEx>.Reverse
	|
	|-RVA: 0x829DF34 Offset: 0x829DF34 VA: 0x829DF34
	|-List<BoneWeight>.Reverse
	|
	|-RVA: 0x82A2754 Offset: 0x82A2754 VA: 0x82A2754
	|-List<bool>.Reverse
	|
	|-RVA: 0x82A730C Offset: 0x82A730C VA: 0x82A730C
	|-List<Bounds>.Reverse
	|
	|-RVA: 0x82ABB6C Offset: 0x82ABB6C VA: 0x82ABB6C
	|-List<byte>.Reverse
	|
	|-RVA: 0x82B0350 Offset: 0x82B0350 VA: 0x82B0350
	|-List<char>.Reverse
	|
	|-RVA: 0x82B4F14 Offset: 0x82B4F14 VA: 0x82B4F14
	|-List<Color>.Reverse
	|
	|-RVA: 0x82B974C Offset: 0x82B974C VA: 0x82B974C
	|-List<Color32>.Reverse
	|
	|-RVA: 0x82BE728 Offset: 0x82BE728 VA: 0x82BE728
	|-List<CombineInstance>.Reverse
	|
	|-RVA: 0x82C3174 Offset: 0x82C3174 VA: 0x82C3174
	|-List<ConstraintSource>.Reverse
	|
	|-RVA: 0x82C7A44 Offset: 0x82C7A44 VA: 0x82C7A44
	|-List<double>.Reverse
	|
	|-RVA: 0x82CC638 Offset: 0x82CC638 VA: 0x82CC638
	|-List<EntityInfo>.Reverse
	|
	|-RVA: 0x82D102C Offset: 0x82D102C VA: 0x82D102C
	|-List<FCoroutine>.Reverse
	|
	|-RVA: 0x82D5A84 Offset: 0x82D5A84 VA: 0x82D5A84
	|-List<Frame>.Reverse
	|
	|-RVA: 0x82DA694 Offset: 0x82DA694 VA: 0x82DA694
	|-List<HMGPJFPFGNN>.Reverse
	|
	|-RVA: 0x82DEEEC Offset: 0x82DEEEC VA: 0x82DEEEC
	|-List<short>.Reverse
	|
	|-RVA: 0x82E36D4 Offset: 0x82E36D4 VA: 0x82E36D4
	|-List<int>.Reverse
	|
	|-RVA: 0x82E7EBC Offset: 0x82E7EBC VA: 0x82E7EBC
	|-List<Int32Enum>.Reverse
	|
	|-RVA: 0x82EC6A0 Offset: 0x82EC6A0 VA: 0x82EC6A0
	|-List<long>.Reverse
	|
	|-RVA: 0x82F0E84 Offset: 0x82F0E84 VA: 0x82F0E84
	|-List<IntPtr>.Reverse
	|
	|-RVA: 0x82F57C4 Offset: 0x82F57C4 VA: 0x82F57C4
	|-List<IntervalNode>.Reverse
	|
	|-RVA: 0x82FA398 Offset: 0x82FA398 VA: 0x82FA398
	|-List<IntervalTreeNode>.Reverse
	|
	|-RVA: 0x82FEFD8 Offset: 0x82FEFD8 VA: 0x82FEFD8
	|-List<Matrix4x4>.Reverse
	|
	|-RVA: 0x83038CC Offset: 0x83038CC VA: 0x83038CC
	|-List<object>.Reverse
	|
	|-RVA: 0x830821C Offset: 0x830821C VA: 0x830821C
	|-List<Playable>.Reverse
	|
	|-RVA: 0x830CC64 Offset: 0x830CC64 VA: 0x830CC64
	|-List<PlayableBinding>.Reverse
	|
	|-RVA: 0x83118C0 Offset: 0x83118C0 VA: 0x83118C0
	|-List<PropertyMetadata>.Reverse
	|
	|-RVA: 0x8316550 Offset: 0x8316550 VA: 0x8316550
	|-List<PropertyMetadata>.Reverse
	|
	|-RVA: 0x831B1A0 Offset: 0x831B1A0 VA: 0x831B1A0
	|-List<Quaternion>.Reverse
	|
	|-RVA: 0x831FDC0 Offset: 0x831FDC0 VA: 0x831FDC0
	|-List<RaycastHit>.Reverse
	|
	|-RVA: 0x8324A30 Offset: 0x8324A30 VA: 0x8324A30
	|-List<RaycastHit2D>.Reverse
	|
	|-RVA: 0x832967C Offset: 0x832967C VA: 0x832967C
	|-List<Rect>.Reverse
	|
	|-RVA: 0x832DEB4 Offset: 0x832DEB4 VA: 0x832DEB4
	|-List<ResourceID>.Reverse
	|
	|-RVA: 0x8332690 Offset: 0x8332690 VA: 0x8332690
	|-List<sbyte>.Reverse
	|
	|-RVA: 0x8336E90 Offset: 0x8336E90 VA: 0x8336E90
	|-List<Scene>.Reverse
	|
	|-RVA: 0x833B734 Offset: 0x833B734 VA: 0x833B734
	|-List<float>.Reverse
	|
	|-RVA: 0x8340724 Offset: 0x8340724 VA: 0x8340724
	|-List<SphericalHarmonicsL2>.Reverse
	|
	|-RVA: 0x83453C8 Offset: 0x83453C8 VA: 0x83453C8
	|-List<SubMeshDescriptor>.Reverse
	|
	|-RVA: 0x837D87C Offset: 0x837D87C VA: 0x837D87C
	|-List<UGCBytecodeInstruction>.Reverse
	|
	|-RVA: 0x83828E0 Offset: 0x83828E0 VA: 0x83828E0
	|-List<UIVertex>.Reverse
	|
	|-RVA: 0x8387300 Offset: 0x8387300 VA: 0x8387300
	|-List<UInt128>.Reverse
	|
	|-RVA: 0x838BB00 Offset: 0x838BB00 VA: 0x838BB00
	|-List<ushort>.Reverse
	|
	|-RVA: 0x83902E8 Offset: 0x83902E8 VA: 0x83902E8
	|-List<uint>.Reverse
	|
	|-RVA: 0x8394AD0 Offset: 0x8394AD0 VA: 0x8394AD0
	|-List<UInt32Enum>.Reverse
	|
	|-RVA: 0x83992B4 Offset: 0x83992B4 VA: 0x83992B4
	|-List<ulong>.Reverse
	|
	|-RVA: 0x839DC4C Offset: 0x839DC4C VA: 0x839DC4C
	|-List<Vector2>.Reverse
	|
	|-RVA: 0x83A245C Offset: 0x83A245C VA: 0x83A245C
	|-List<Vector2Int>.Reverse
	|
	|-RVA: 0x83A6FE4 Offset: 0x83A6FE4 VA: 0x83A6FE4
	|-List<Vector3>.Reverse
	|
	|-RVA: 0x83ABBE4 Offset: 0x83ABBE4 VA: 0x83ABBE4
	|-List<Vector4>.Reverse
	|
	|-RVA: 0x83B055C Offset: 0x83B055C VA: 0x83B055C
	|-List<VertexAttributeDescriptor>.Reverse
	|
	|-RVA: 0x83B7094 Offset: 0x83B7094 VA: 0x83B7094
	|-List<__Il2CppFullySharedGenericType>.Reverse
	|
	|-RVA: 0x83BBCB8 Offset: 0x83BBCB8 VA: 0x83BBCB8
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Reverse
	|
	|-RVA: 0x83C0A44 Offset: 0x83C0A44 VA: 0x83C0A44
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Reverse
	|
	|-RVA: 0x83C5434 Offset: 0x83C5434 VA: 0x83C5434
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Reverse
	|
	|-RVA: 0x83CA02C Offset: 0x83CA02C VA: 0x83CA02C
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Reverse
	|
	|-RVA: 0x83CEA40 Offset: 0x83CEA40 VA: 0x83CEA40
	|-List<BeforeRenderHelper.OrderBlock>.Reverse
	|
	|-RVA: 0x83D33DC Offset: 0x83D33DC VA: 0x83D33DC
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Reverse
	|
	|-RVA: 0x83D7BF4 Offset: 0x83D7BF4 VA: 0x83D7BF4
	|-List<GrassSystem.GrassBufferInfo>.Reverse
	|
	|-RVA: 0x83DC620 Offset: 0x83DC620 VA: 0x83DC620
	|-List<LightmapStorage.RendererInfo>.Reverse
	|
	|-RVA: 0x83E183C Offset: 0x83E183C VA: 0x83E183C
	|-List<ParticleSystem.Particle>.Reverse
	|
	|-RVA: 0x83E6554 Offset: 0x83E6554 VA: 0x83E6554
	|-List<Player.MHCOMBHKKMK>.Reverse
	|
	|-RVA: 0x83EADE8 Offset: 0x83EADE8 VA: 0x83EADE8
	|-List<PlayerAudioComponent.LACMABJNPLK>.Reverse
	|
	|-RVA: 0x83EF5DC Offset: 0x83EF5DC VA: 0x83EF5DC
	|-List<RegexCharClass.SingleRange>.Reverse
	|
	|-RVA: 0x83F41E8 Offset: 0x83F41E8 VA: 0x83F41E8
	|-List<TimeNotificationBehaviour.NotificationEntry>.Reverse
	|
	|-RVA: 0x83F8E78 Offset: 0x83F8E78 VA: 0x83F8E78
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Reverse
	|
	|-RVA: 0x83FD89C Offset: 0x83FD89C VA: 0x83FD89C
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Reverse
	|
	|-RVA: 0x84022EC Offset: 0x84022EC VA: 0x84022EC
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Reverse
	|
	|-RVA: 0x8406B30 Offset: 0x8406B30 VA: 0x8406B30
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Reverse
	|
	|-RVA: 0x840B55C Offset: 0x840B55C VA: 0x840B55C
	|-List<UIPanel.NativeDrawCallRange>.Reverse
	|
	|-RVA: 0x84101B8 Offset: 0x84101B8 VA: 0x84101B8
	|-List<UnitySynchronizationContext.WorkRequest>.Reverse
	*/

	// RVA: -1 Offset: -1
	public void Sort() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B390 Offset: 0x822B390 VA: 0x822B390
	|-List<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x822FFA8 Offset: 0x822FFA8 VA: 0x822FFA8
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x8234A64 Offset: 0x8234A64 VA: 0x8234A64
	|-List<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x82392A8 Offset: 0x82392A8 VA: 0x82392A8
	|-List<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x823DCDC Offset: 0x823DCDC VA: 0x823DCDC
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x8242520 Offset: 0x8242520 VA: 0x8242520
	|-List<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x8246D0C Offset: 0x8246D0C VA: 0x8246D0C
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x824B4F8 Offset: 0x824B4F8 VA: 0x824B4F8
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x824FE84 Offset: 0x824FE84 VA: 0x824FE84
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x82546A0 Offset: 0x82546A0 VA: 0x82546A0
	|-List<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x825902C Offset: 0x825902C VA: 0x825902C
	|-List<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x825D9C8 Offset: 0x825D9C8 VA: 0x825D9C8
	|-List<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x8262360 Offset: 0x8262360 VA: 0x8262360
	|-List<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x8266CF8 Offset: 0x8266CF8 VA: 0x8266CF8
	|-List<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x826B690 Offset: 0x826B690 VA: 0x826B690
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x8270048 Offset: 0x8270048 VA: 0x8270048
	|-List<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x8274A04 Offset: 0x8274A04 VA: 0x8274A04
	|-List<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x8279220 Offset: 0x8279220 VA: 0x8279220
	|-List<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x827DA0C Offset: 0x827DA0C VA: 0x827DA0C
	|-List<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x8282398 Offset: 0x8282398 VA: 0x8282398
	|-List<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x8286BB4 Offset: 0x8286BB4 VA: 0x8286BB4
	|-List<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x828B778 Offset: 0x828B778 VA: 0x828B778
	|-List<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x82903B4 Offset: 0x82903B4 VA: 0x82903B4
	|-List<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x8294C2C Offset: 0x8294C2C VA: 0x8294C2C
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x82995F8 Offset: 0x82995F8 VA: 0x82995F8
	|-List<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x829E00C Offset: 0x829E00C VA: 0x829E00C
	|-List<BoneWeight>.Sort
	|
	|-RVA: 0x82A282C Offset: 0x82A282C VA: 0x82A282C
	|-List<bool>.Sort
	|
	|-RVA: 0x82A73E4 Offset: 0x82A73E4 VA: 0x82A73E4
	|-List<Bounds>.Sort
	|
	|-RVA: 0x82ABC44 Offset: 0x82ABC44 VA: 0x82ABC44
	|-List<byte>.Sort
	|
	|-RVA: 0x82B0428 Offset: 0x82B0428 VA: 0x82B0428
	|-List<char>.Sort
	|
	|-RVA: 0x82B4FEC Offset: 0x82B4FEC VA: 0x82B4FEC
	|-List<Color>.Sort
	|
	|-RVA: 0x82B9824 Offset: 0x82B9824 VA: 0x82B9824
	|-List<Color32>.Sort
	|
	|-RVA: 0x82BE800 Offset: 0x82BE800 VA: 0x82BE800
	|-List<CombineInstance>.Sort
	|
	|-RVA: 0x82C324C Offset: 0x82C324C VA: 0x82C324C
	|-List<ConstraintSource>.Sort
	|
	|-RVA: 0x82C7B1C Offset: 0x82C7B1C VA: 0x82C7B1C
	|-List<double>.Sort
	|
	|-RVA: 0x82CC710 Offset: 0x82CC710 VA: 0x82CC710
	|-List<EntityInfo>.Sort
	|
	|-RVA: 0x82D1104 Offset: 0x82D1104 VA: 0x82D1104
	|-List<FCoroutine>.Sort
	|
	|-RVA: 0x82D5B5C Offset: 0x82D5B5C VA: 0x82D5B5C
	|-List<Frame>.Sort
	|
	|-RVA: 0x82DA76C Offset: 0x82DA76C VA: 0x82DA76C
	|-List<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x82DEFC4 Offset: 0x82DEFC4 VA: 0x82DEFC4
	|-List<short>.Sort
	|
	|-RVA: 0x82E37AC Offset: 0x82E37AC VA: 0x82E37AC
	|-List<int>.Sort
	|
	|-RVA: 0x82E7F94 Offset: 0x82E7F94 VA: 0x82E7F94
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x82EC778 Offset: 0x82EC778 VA: 0x82EC778
	|-List<long>.Sort
	|
	|-RVA: 0x82F0F5C Offset: 0x82F0F5C VA: 0x82F0F5C
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x82F589C Offset: 0x82F589C VA: 0x82F589C
	|-List<IntervalNode>.Sort
	|
	|-RVA: 0x82FA470 Offset: 0x82FA470 VA: 0x82FA470
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x82FF0B0 Offset: 0x82FF0B0 VA: 0x82FF0B0
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x83039A4 Offset: 0x83039A4 VA: 0x83039A4
	|-List<object>.Sort
	|
	|-RVA: 0x83082F4 Offset: 0x83082F4 VA: 0x83082F4
	|-List<Playable>.Sort
	|
	|-RVA: 0x830CD3C Offset: 0x830CD3C VA: 0x830CD3C
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x8311998 Offset: 0x8311998 VA: 0x8311998
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x8316628 Offset: 0x8316628 VA: 0x8316628
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831B278 Offset: 0x831B278 VA: 0x831B278
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x831FE98 Offset: 0x831FE98 VA: 0x831FE98
	|-List<RaycastHit>.Sort
	|
	|-RVA: 0x8324B08 Offset: 0x8324B08 VA: 0x8324B08
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x8329754 Offset: 0x8329754 VA: 0x8329754
	|-List<Rect>.Sort
	|
	|-RVA: 0x832DF8C Offset: 0x832DF8C VA: 0x832DF8C
	|-List<ResourceID>.Sort
	|
	|-RVA: 0x8332768 Offset: 0x8332768 VA: 0x8332768
	|-List<sbyte>.Sort
	|
	|-RVA: 0x8336F68 Offset: 0x8336F68 VA: 0x8336F68
	|-List<Scene>.Sort
	|
	|-RVA: 0x833B80C Offset: 0x833B80C VA: 0x833B80C
	|-List<float>.Sort
	|
	|-RVA: 0x83407FC Offset: 0x83407FC VA: 0x83407FC
	|-List<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x83454A0 Offset: 0x83454A0 VA: 0x83454A0
	|-List<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x837D954 Offset: 0x837D954 VA: 0x837D954
	|-List<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x83829B8 Offset: 0x83829B8 VA: 0x83829B8
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x83873D8 Offset: 0x83873D8 VA: 0x83873D8
	|-List<UInt128>.Sort
	|
	|-RVA: 0x838BBD8 Offset: 0x838BBD8 VA: 0x838BBD8
	|-List<ushort>.Sort
	|
	|-RVA: 0x83903C0 Offset: 0x83903C0 VA: 0x83903C0
	|-List<uint>.Sort
	|
	|-RVA: 0x8394BA8 Offset: 0x8394BA8 VA: 0x8394BA8
	|-List<UInt32Enum>.Sort
	|
	|-RVA: 0x839938C Offset: 0x839938C VA: 0x839938C
	|-List<ulong>.Sort
	|
	|-RVA: 0x839DD24 Offset: 0x839DD24 VA: 0x839DD24
	|-List<Vector2>.Sort
	|
	|-RVA: 0x83A2534 Offset: 0x83A2534 VA: 0x83A2534
	|-List<Vector2Int>.Sort
	|
	|-RVA: 0x83A70BC Offset: 0x83A70BC VA: 0x83A70BC
	|-List<Vector3>.Sort
	|
	|-RVA: 0x83ABCBC Offset: 0x83ABCBC VA: 0x83ABCBC
	|-List<Vector4>.Sort
	|
	|-RVA: 0x83B0634 Offset: 0x83B0634 VA: 0x83B0634
	|-List<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x83B7198 Offset: 0x83B7198 VA: 0x83B7198
	|-List<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x83BBD90 Offset: 0x83BBD90 VA: 0x83BBD90
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x83C0B1C Offset: 0x83C0B1C VA: 0x83C0B1C
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x83C550C Offset: 0x83C550C VA: 0x83C550C
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x83CA104 Offset: 0x83CA104 VA: 0x83CA104
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x83CEB18 Offset: 0x83CEB18 VA: 0x83CEB18
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x83D34B4 Offset: 0x83D34B4 VA: 0x83D34B4
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x83D7CCC Offset: 0x83D7CCC VA: 0x83D7CCC
	|-List<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x83DC6F8 Offset: 0x83DC6F8 VA: 0x83DC6F8
	|-List<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x83E1914 Offset: 0x83E1914 VA: 0x83E1914
	|-List<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x83E662C Offset: 0x83E662C VA: 0x83E662C
	|-List<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x83EAEC0 Offset: 0x83EAEC0 VA: 0x83EAEC0
	|-List<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x83EF6B4 Offset: 0x83EF6B4 VA: 0x83EF6B4
	|-List<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x83F42C0 Offset: 0x83F42C0 VA: 0x83F42C0
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x83F8F50 Offset: 0x83F8F50 VA: 0x83F8F50
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x83FD974 Offset: 0x83FD974 VA: 0x83FD974
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x84023C4 Offset: 0x84023C4 VA: 0x84023C4
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8406C08 Offset: 0x8406C08 VA: 0x8406C08
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x840B634 Offset: 0x840B634 VA: 0x840B634
	|-List<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x8410290 Offset: 0x8410290 VA: 0x8410290
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B48C Offset: 0x822B48C VA: 0x822B48C
	|-List<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x82300A4 Offset: 0x82300A4 VA: 0x82300A4
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x8234B60 Offset: 0x8234B60 VA: 0x8234B60
	|-List<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x82393A4 Offset: 0x82393A4 VA: 0x82393A4
	|-List<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x823DDD8 Offset: 0x823DDD8 VA: 0x823DDD8
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x824261C Offset: 0x824261C VA: 0x824261C
	|-List<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x8246E08 Offset: 0x8246E08 VA: 0x8246E08
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x824B5F4 Offset: 0x824B5F4 VA: 0x824B5F4
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x824FF80 Offset: 0x824FF80 VA: 0x824FF80
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x825479C Offset: 0x825479C VA: 0x825479C
	|-List<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x8259128 Offset: 0x8259128 VA: 0x8259128
	|-List<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x825DAC4 Offset: 0x825DAC4 VA: 0x825DAC4
	|-List<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x826245C Offset: 0x826245C VA: 0x826245C
	|-List<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x8266DF4 Offset: 0x8266DF4 VA: 0x8266DF4
	|-List<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x826B78C Offset: 0x826B78C VA: 0x826B78C
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x8270144 Offset: 0x8270144 VA: 0x8270144
	|-List<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x8274B00 Offset: 0x8274B00 VA: 0x8274B00
	|-List<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x827931C Offset: 0x827931C VA: 0x827931C
	|-List<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x827DB08 Offset: 0x827DB08 VA: 0x827DB08
	|-List<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x8282494 Offset: 0x8282494 VA: 0x8282494
	|-List<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x8286CB0 Offset: 0x8286CB0 VA: 0x8286CB0
	|-List<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x828B874 Offset: 0x828B874 VA: 0x828B874
	|-List<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x82904B0 Offset: 0x82904B0 VA: 0x82904B0
	|-List<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x8294D28 Offset: 0x8294D28 VA: 0x8294D28
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x82996F4 Offset: 0x82996F4 VA: 0x82996F4
	|-List<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x829E108 Offset: 0x829E108 VA: 0x829E108
	|-List<BoneWeight>.Sort
	|
	|-RVA: 0x82A2928 Offset: 0x82A2928 VA: 0x82A2928
	|-List<bool>.Sort
	|
	|-RVA: 0x82A74E0 Offset: 0x82A74E0 VA: 0x82A74E0
	|-List<Bounds>.Sort
	|
	|-RVA: 0x82ABD40 Offset: 0x82ABD40 VA: 0x82ABD40
	|-List<byte>.Sort
	|
	|-RVA: 0x82B0524 Offset: 0x82B0524 VA: 0x82B0524
	|-List<char>.Sort
	|
	|-RVA: 0x82B50E8 Offset: 0x82B50E8 VA: 0x82B50E8
	|-List<Color>.Sort
	|
	|-RVA: 0x82B9920 Offset: 0x82B9920 VA: 0x82B9920
	|-List<Color32>.Sort
	|
	|-RVA: 0x82BE8FC Offset: 0x82BE8FC VA: 0x82BE8FC
	|-List<CombineInstance>.Sort
	|
	|-RVA: 0x82C3348 Offset: 0x82C3348 VA: 0x82C3348
	|-List<ConstraintSource>.Sort
	|
	|-RVA: 0x82C7C18 Offset: 0x82C7C18 VA: 0x82C7C18
	|-List<double>.Sort
	|
	|-RVA: 0x82CC80C Offset: 0x82CC80C VA: 0x82CC80C
	|-List<EntityInfo>.Sort
	|
	|-RVA: 0x82D1200 Offset: 0x82D1200 VA: 0x82D1200
	|-List<FCoroutine>.Sort
	|
	|-RVA: 0x82D5C58 Offset: 0x82D5C58 VA: 0x82D5C58
	|-List<Frame>.Sort
	|
	|-RVA: 0x82DA868 Offset: 0x82DA868 VA: 0x82DA868
	|-List<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x82DF0C0 Offset: 0x82DF0C0 VA: 0x82DF0C0
	|-List<short>.Sort
	|
	|-RVA: 0x82E38A8 Offset: 0x82E38A8 VA: 0x82E38A8
	|-List<int>.Sort
	|
	|-RVA: 0x82E8090 Offset: 0x82E8090 VA: 0x82E8090
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x82EC874 Offset: 0x82EC874 VA: 0x82EC874
	|-List<long>.Sort
	|
	|-RVA: 0x82F1058 Offset: 0x82F1058 VA: 0x82F1058
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x82F5998 Offset: 0x82F5998 VA: 0x82F5998
	|-List<IntervalNode>.Sort
	|
	|-RVA: 0x82FA56C Offset: 0x82FA56C VA: 0x82FA56C
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x82FF1AC Offset: 0x82FF1AC VA: 0x82FF1AC
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x8303AA0 Offset: 0x8303AA0 VA: 0x8303AA0
	|-List<object>.Sort
	|
	|-RVA: 0x83083F0 Offset: 0x83083F0 VA: 0x83083F0
	|-List<Playable>.Sort
	|
	|-RVA: 0x830CE38 Offset: 0x830CE38 VA: 0x830CE38
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x8311A94 Offset: 0x8311A94 VA: 0x8311A94
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x8316724 Offset: 0x8316724 VA: 0x8316724
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831B374 Offset: 0x831B374 VA: 0x831B374
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x831FF94 Offset: 0x831FF94 VA: 0x831FF94
	|-List<RaycastHit>.Sort
	|
	|-RVA: 0x8324C04 Offset: 0x8324C04 VA: 0x8324C04
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x8329850 Offset: 0x8329850 VA: 0x8329850
	|-List<Rect>.Sort
	|
	|-RVA: 0x832E088 Offset: 0x832E088 VA: 0x832E088
	|-List<ResourceID>.Sort
	|
	|-RVA: 0x8332864 Offset: 0x8332864 VA: 0x8332864
	|-List<sbyte>.Sort
	|
	|-RVA: 0x8337064 Offset: 0x8337064 VA: 0x8337064
	|-List<Scene>.Sort
	|
	|-RVA: 0x833B908 Offset: 0x833B908 VA: 0x833B908
	|-List<float>.Sort
	|
	|-RVA: 0x83408F8 Offset: 0x83408F8 VA: 0x83408F8
	|-List<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x834559C Offset: 0x834559C VA: 0x834559C
	|-List<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x837DA50 Offset: 0x837DA50 VA: 0x837DA50
	|-List<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x8382AB4 Offset: 0x8382AB4 VA: 0x8382AB4
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x83874D4 Offset: 0x83874D4 VA: 0x83874D4
	|-List<UInt128>.Sort
	|
	|-RVA: 0x838BCD4 Offset: 0x838BCD4 VA: 0x838BCD4
	|-List<ushort>.Sort
	|
	|-RVA: 0x83904BC Offset: 0x83904BC VA: 0x83904BC
	|-List<uint>.Sort
	|
	|-RVA: 0x8394CA4 Offset: 0x8394CA4 VA: 0x8394CA4
	|-List<UInt32Enum>.Sort
	|
	|-RVA: 0x8399488 Offset: 0x8399488 VA: 0x8399488
	|-List<ulong>.Sort
	|
	|-RVA: 0x839DE20 Offset: 0x839DE20 VA: 0x839DE20
	|-List<Vector2>.Sort
	|
	|-RVA: 0x83A2630 Offset: 0x83A2630 VA: 0x83A2630
	|-List<Vector2Int>.Sort
	|
	|-RVA: 0x83A71B8 Offset: 0x83A71B8 VA: 0x83A71B8
	|-List<Vector3>.Sort
	|
	|-RVA: 0x83ABDB8 Offset: 0x83ABDB8 VA: 0x83ABDB8
	|-List<Vector4>.Sort
	|
	|-RVA: 0x83B0730 Offset: 0x83B0730 VA: 0x83B0730
	|-List<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x83B727C Offset: 0x83B727C VA: 0x83B727C
	|-List<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x83BBE8C Offset: 0x83BBE8C VA: 0x83BBE8C
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x83C0C18 Offset: 0x83C0C18 VA: 0x83C0C18
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x83C5608 Offset: 0x83C5608 VA: 0x83C5608
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x83CA200 Offset: 0x83CA200 VA: 0x83CA200
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x83CEC14 Offset: 0x83CEC14 VA: 0x83CEC14
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x83D35B0 Offset: 0x83D35B0 VA: 0x83D35B0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x83D7DC8 Offset: 0x83D7DC8 VA: 0x83D7DC8
	|-List<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x83DC7F4 Offset: 0x83DC7F4 VA: 0x83DC7F4
	|-List<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x83E1A10 Offset: 0x83E1A10 VA: 0x83E1A10
	|-List<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x83E6728 Offset: 0x83E6728 VA: 0x83E6728
	|-List<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x83EAFBC Offset: 0x83EAFBC VA: 0x83EAFBC
	|-List<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x83EF7B0 Offset: 0x83EF7B0 VA: 0x83EF7B0
	|-List<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x83F43BC Offset: 0x83F43BC VA: 0x83F43BC
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x83F904C Offset: 0x83F904C VA: 0x83F904C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x83FDA70 Offset: 0x83FDA70 VA: 0x83FDA70
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x84024C0 Offset: 0x84024C0 VA: 0x84024C0
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8406D04 Offset: 0x8406D04 VA: 0x8406D04
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x840B730 Offset: 0x840B730 VA: 0x840B730
	|-List<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x841038C Offset: 0x841038C VA: 0x841038C
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(int index, int count, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B594 Offset: 0x822B594 VA: 0x822B594
	|-List<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x82301AC Offset: 0x82301AC VA: 0x82301AC
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x8234C68 Offset: 0x8234C68 VA: 0x8234C68
	|-List<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x82394AC Offset: 0x82394AC VA: 0x82394AC
	|-List<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x823DEE0 Offset: 0x823DEE0 VA: 0x823DEE0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x8242724 Offset: 0x8242724 VA: 0x8242724
	|-List<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x8246F10 Offset: 0x8246F10 VA: 0x8246F10
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x824B6FC Offset: 0x824B6FC VA: 0x824B6FC
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x8250088 Offset: 0x8250088 VA: 0x8250088
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x82548A4 Offset: 0x82548A4 VA: 0x82548A4
	|-List<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x8259230 Offset: 0x8259230 VA: 0x8259230
	|-List<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x825DBCC Offset: 0x825DBCC VA: 0x825DBCC
	|-List<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x8262564 Offset: 0x8262564 VA: 0x8262564
	|-List<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x8266EFC Offset: 0x8266EFC VA: 0x8266EFC
	|-List<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x826B894 Offset: 0x826B894 VA: 0x826B894
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x827024C Offset: 0x827024C VA: 0x827024C
	|-List<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x8274C08 Offset: 0x8274C08 VA: 0x8274C08
	|-List<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x8279424 Offset: 0x8279424 VA: 0x8279424
	|-List<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x827DC10 Offset: 0x827DC10 VA: 0x827DC10
	|-List<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x828259C Offset: 0x828259C VA: 0x828259C
	|-List<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x8286DB8 Offset: 0x8286DB8 VA: 0x8286DB8
	|-List<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x828B97C Offset: 0x828B97C VA: 0x828B97C
	|-List<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x82905B8 Offset: 0x82905B8 VA: 0x82905B8
	|-List<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x8294E30 Offset: 0x8294E30 VA: 0x8294E30
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x82997FC Offset: 0x82997FC VA: 0x82997FC
	|-List<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x829E210 Offset: 0x829E210 VA: 0x829E210
	|-List<BoneWeight>.Sort
	|
	|-RVA: 0x82A2A30 Offset: 0x82A2A30 VA: 0x82A2A30
	|-List<bool>.Sort
	|
	|-RVA: 0x82A75E8 Offset: 0x82A75E8 VA: 0x82A75E8
	|-List<Bounds>.Sort
	|
	|-RVA: 0x82ABE48 Offset: 0x82ABE48 VA: 0x82ABE48
	|-List<byte>.Sort
	|
	|-RVA: 0x82B062C Offset: 0x82B062C VA: 0x82B062C
	|-List<char>.Sort
	|
	|-RVA: 0x82B51F0 Offset: 0x82B51F0 VA: 0x82B51F0
	|-List<Color>.Sort
	|
	|-RVA: 0x82B9A28 Offset: 0x82B9A28 VA: 0x82B9A28
	|-List<Color32>.Sort
	|
	|-RVA: 0x82BEA04 Offset: 0x82BEA04 VA: 0x82BEA04
	|-List<CombineInstance>.Sort
	|
	|-RVA: 0x82C3450 Offset: 0x82C3450 VA: 0x82C3450
	|-List<ConstraintSource>.Sort
	|
	|-RVA: 0x82C7D20 Offset: 0x82C7D20 VA: 0x82C7D20
	|-List<double>.Sort
	|
	|-RVA: 0x82CC914 Offset: 0x82CC914 VA: 0x82CC914
	|-List<EntityInfo>.Sort
	|
	|-RVA: 0x82D1308 Offset: 0x82D1308 VA: 0x82D1308
	|-List<FCoroutine>.Sort
	|
	|-RVA: 0x82D5D60 Offset: 0x82D5D60 VA: 0x82D5D60
	|-List<Frame>.Sort
	|
	|-RVA: 0x82DA970 Offset: 0x82DA970 VA: 0x82DA970
	|-List<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x82DF1C8 Offset: 0x82DF1C8 VA: 0x82DF1C8
	|-List<short>.Sort
	|
	|-RVA: 0x82E39B0 Offset: 0x82E39B0 VA: 0x82E39B0
	|-List<int>.Sort
	|
	|-RVA: 0x82E8198 Offset: 0x82E8198 VA: 0x82E8198
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x82EC97C Offset: 0x82EC97C VA: 0x82EC97C
	|-List<long>.Sort
	|
	|-RVA: 0x82F1160 Offset: 0x82F1160 VA: 0x82F1160
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x82F5AA0 Offset: 0x82F5AA0 VA: 0x82F5AA0
	|-List<IntervalNode>.Sort
	|
	|-RVA: 0x82FA674 Offset: 0x82FA674 VA: 0x82FA674
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x82FF2B4 Offset: 0x82FF2B4 VA: 0x82FF2B4
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x8303BA8 Offset: 0x8303BA8 VA: 0x8303BA8
	|-List<object>.Sort
	|
	|-RVA: 0x83084F8 Offset: 0x83084F8 VA: 0x83084F8
	|-List<Playable>.Sort
	|
	|-RVA: 0x830CF40 Offset: 0x830CF40 VA: 0x830CF40
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x8311B9C Offset: 0x8311B9C VA: 0x8311B9C
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831682C Offset: 0x831682C VA: 0x831682C
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831B47C Offset: 0x831B47C VA: 0x831B47C
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x832009C Offset: 0x832009C VA: 0x832009C
	|-List<RaycastHit>.Sort
	|
	|-RVA: 0x8324D0C Offset: 0x8324D0C VA: 0x8324D0C
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x8329958 Offset: 0x8329958 VA: 0x8329958
	|-List<Rect>.Sort
	|
	|-RVA: 0x832E190 Offset: 0x832E190 VA: 0x832E190
	|-List<ResourceID>.Sort
	|
	|-RVA: 0x833296C Offset: 0x833296C VA: 0x833296C
	|-List<sbyte>.Sort
	|
	|-RVA: 0x833716C Offset: 0x833716C VA: 0x833716C
	|-List<Scene>.Sort
	|
	|-RVA: 0x833BA10 Offset: 0x833BA10 VA: 0x833BA10
	|-List<float>.Sort
	|
	|-RVA: 0x8340A00 Offset: 0x8340A00 VA: 0x8340A00
	|-List<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x83456A4 Offset: 0x83456A4 VA: 0x83456A4
	|-List<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x837DB58 Offset: 0x837DB58 VA: 0x837DB58
	|-List<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x8382BBC Offset: 0x8382BBC VA: 0x8382BBC
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x83875DC Offset: 0x83875DC VA: 0x83875DC
	|-List<UInt128>.Sort
	|
	|-RVA: 0x838BDDC Offset: 0x838BDDC VA: 0x838BDDC
	|-List<ushort>.Sort
	|
	|-RVA: 0x83905C4 Offset: 0x83905C4 VA: 0x83905C4
	|-List<uint>.Sort
	|
	|-RVA: 0x8394DAC Offset: 0x8394DAC VA: 0x8394DAC
	|-List<UInt32Enum>.Sort
	|
	|-RVA: 0x8399590 Offset: 0x8399590 VA: 0x8399590
	|-List<ulong>.Sort
	|
	|-RVA: 0x839DF28 Offset: 0x839DF28 VA: 0x839DF28
	|-List<Vector2>.Sort
	|
	|-RVA: 0x83A2738 Offset: 0x83A2738 VA: 0x83A2738
	|-List<Vector2Int>.Sort
	|
	|-RVA: 0x83A72C0 Offset: 0x83A72C0 VA: 0x83A72C0
	|-List<Vector3>.Sort
	|
	|-RVA: 0x83ABEC0 Offset: 0x83ABEC0 VA: 0x83ABEC0
	|-List<Vector4>.Sort
	|
	|-RVA: 0x83B0838 Offset: 0x83B0838 VA: 0x83B0838
	|-List<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x83B7364 Offset: 0x83B7364 VA: 0x83B7364
	|-List<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x83BBF94 Offset: 0x83BBF94 VA: 0x83BBF94
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x83C0D20 Offset: 0x83C0D20 VA: 0x83C0D20
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x83C5710 Offset: 0x83C5710 VA: 0x83C5710
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x83CA308 Offset: 0x83CA308 VA: 0x83CA308
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x83CED1C Offset: 0x83CED1C VA: 0x83CED1C
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x83D36B8 Offset: 0x83D36B8 VA: 0x83D36B8
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x83D7ED0 Offset: 0x83D7ED0 VA: 0x83D7ED0
	|-List<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x83DC8FC Offset: 0x83DC8FC VA: 0x83DC8FC
	|-List<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x83E1B18 Offset: 0x83E1B18 VA: 0x83E1B18
	|-List<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x83E6830 Offset: 0x83E6830 VA: 0x83E6830
	|-List<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x83EB0C4 Offset: 0x83EB0C4 VA: 0x83EB0C4
	|-List<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x83EF8B8 Offset: 0x83EF8B8 VA: 0x83EF8B8
	|-List<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x83F44C4 Offset: 0x83F44C4 VA: 0x83F44C4
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x83F9154 Offset: 0x83F9154 VA: 0x83F9154
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x83FDB78 Offset: 0x83FDB78 VA: 0x83FDB78
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x84025C8 Offset: 0x84025C8 VA: 0x84025C8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8406E0C Offset: 0x8406E0C VA: 0x8406E0C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x840B838 Offset: 0x840B838 VA: 0x840B838
	|-List<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x8410494 Offset: 0x8410494 VA: 0x8410494
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	public void Sort(Comparison<T> comparison) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B674 Offset: 0x822B674 VA: 0x822B674
	|-List<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x823028C Offset: 0x823028C VA: 0x823028C
	|-List<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x8234D48 Offset: 0x8234D48 VA: 0x8234D48
	|-List<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x823958C Offset: 0x823958C VA: 0x823958C
	|-List<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x823DFC0 Offset: 0x823DFC0 VA: 0x823DFC0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x8242804 Offset: 0x8242804 VA: 0x8242804
	|-List<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x8246FF0 Offset: 0x8246FF0 VA: 0x8246FF0
	|-List<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x824B7DC Offset: 0x824B7DC VA: 0x824B7DC
	|-List<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x8250168 Offset: 0x8250168 VA: 0x8250168
	|-List<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x8254984 Offset: 0x8254984 VA: 0x8254984
	|-List<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x8259310 Offset: 0x8259310 VA: 0x8259310
	|-List<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x825DCAC Offset: 0x825DCAC VA: 0x825DCAC
	|-List<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x8262644 Offset: 0x8262644 VA: 0x8262644
	|-List<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x8266FDC Offset: 0x8266FDC VA: 0x8266FDC
	|-List<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x826B974 Offset: 0x826B974 VA: 0x826B974
	|-List<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x827032C Offset: 0x827032C VA: 0x827032C
	|-List<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x8274CE8 Offset: 0x8274CE8 VA: 0x8274CE8
	|-List<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x8279504 Offset: 0x8279504 VA: 0x8279504
	|-List<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x827DCF0 Offset: 0x827DCF0 VA: 0x827DCF0
	|-List<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x828267C Offset: 0x828267C VA: 0x828267C
	|-List<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x8286E98 Offset: 0x8286E98 VA: 0x8286E98
	|-List<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x828BA5C Offset: 0x828BA5C VA: 0x828BA5C
	|-List<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x8290698 Offset: 0x8290698 VA: 0x8290698
	|-List<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x8294F10 Offset: 0x8294F10 VA: 0x8294F10
	|-List<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x82998DC Offset: 0x82998DC VA: 0x82998DC
	|-List<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x829E2F0 Offset: 0x829E2F0 VA: 0x829E2F0
	|-List<BoneWeight>.Sort
	|
	|-RVA: 0x82A2B10 Offset: 0x82A2B10 VA: 0x82A2B10
	|-List<bool>.Sort
	|
	|-RVA: 0x82A76C8 Offset: 0x82A76C8 VA: 0x82A76C8
	|-List<Bounds>.Sort
	|
	|-RVA: 0x82ABF28 Offset: 0x82ABF28 VA: 0x82ABF28
	|-List<byte>.Sort
	|
	|-RVA: 0x82B070C Offset: 0x82B070C VA: 0x82B070C
	|-List<char>.Sort
	|
	|-RVA: 0x82B52D0 Offset: 0x82B52D0 VA: 0x82B52D0
	|-List<Color>.Sort
	|
	|-RVA: 0x82B9B08 Offset: 0x82B9B08 VA: 0x82B9B08
	|-List<Color32>.Sort
	|
	|-RVA: 0x82BEAE4 Offset: 0x82BEAE4 VA: 0x82BEAE4
	|-List<CombineInstance>.Sort
	|
	|-RVA: 0x82C3530 Offset: 0x82C3530 VA: 0x82C3530
	|-List<ConstraintSource>.Sort
	|
	|-RVA: 0x82C7E00 Offset: 0x82C7E00 VA: 0x82C7E00
	|-List<double>.Sort
	|
	|-RVA: 0x82CC9F4 Offset: 0x82CC9F4 VA: 0x82CC9F4
	|-List<EntityInfo>.Sort
	|
	|-RVA: 0x82D13E8 Offset: 0x82D13E8 VA: 0x82D13E8
	|-List<FCoroutine>.Sort
	|
	|-RVA: 0x82D5E40 Offset: 0x82D5E40 VA: 0x82D5E40
	|-List<Frame>.Sort
	|
	|-RVA: 0x82DAA50 Offset: 0x82DAA50 VA: 0x82DAA50
	|-List<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x82DF2A8 Offset: 0x82DF2A8 VA: 0x82DF2A8
	|-List<short>.Sort
	|
	|-RVA: 0x82E3A90 Offset: 0x82E3A90 VA: 0x82E3A90
	|-List<int>.Sort
	|
	|-RVA: 0x82E8278 Offset: 0x82E8278 VA: 0x82E8278
	|-List<Int32Enum>.Sort
	|
	|-RVA: 0x82ECA5C Offset: 0x82ECA5C VA: 0x82ECA5C
	|-List<long>.Sort
	|
	|-RVA: 0x82F1240 Offset: 0x82F1240 VA: 0x82F1240
	|-List<IntPtr>.Sort
	|
	|-RVA: 0x82F5B80 Offset: 0x82F5B80 VA: 0x82F5B80
	|-List<IntervalNode>.Sort
	|
	|-RVA: 0x82FA754 Offset: 0x82FA754 VA: 0x82FA754
	|-List<IntervalTreeNode>.Sort
	|
	|-RVA: 0x82FF394 Offset: 0x82FF394 VA: 0x82FF394
	|-List<Matrix4x4>.Sort
	|
	|-RVA: 0x8303C88 Offset: 0x8303C88 VA: 0x8303C88
	|-List<object>.Sort
	|
	|-RVA: 0x83085D8 Offset: 0x83085D8 VA: 0x83085D8
	|-List<Playable>.Sort
	|
	|-RVA: 0x830D020 Offset: 0x830D020 VA: 0x830D020
	|-List<PlayableBinding>.Sort
	|
	|-RVA: 0x8311C7C Offset: 0x8311C7C VA: 0x8311C7C
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831690C Offset: 0x831690C VA: 0x831690C
	|-List<PropertyMetadata>.Sort
	|
	|-RVA: 0x831B55C Offset: 0x831B55C VA: 0x831B55C
	|-List<Quaternion>.Sort
	|
	|-RVA: 0x832017C Offset: 0x832017C VA: 0x832017C
	|-List<RaycastHit>.Sort
	|
	|-RVA: 0x8324DEC Offset: 0x8324DEC VA: 0x8324DEC
	|-List<RaycastHit2D>.Sort
	|
	|-RVA: 0x8329A38 Offset: 0x8329A38 VA: 0x8329A38
	|-List<Rect>.Sort
	|
	|-RVA: 0x832E270 Offset: 0x832E270 VA: 0x832E270
	|-List<ResourceID>.Sort
	|
	|-RVA: 0x8332A4C Offset: 0x8332A4C VA: 0x8332A4C
	|-List<sbyte>.Sort
	|
	|-RVA: 0x833724C Offset: 0x833724C VA: 0x833724C
	|-List<Scene>.Sort
	|
	|-RVA: 0x833BAF0 Offset: 0x833BAF0 VA: 0x833BAF0
	|-List<float>.Sort
	|
	|-RVA: 0x8340AE0 Offset: 0x8340AE0 VA: 0x8340AE0
	|-List<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x8345784 Offset: 0x8345784 VA: 0x8345784
	|-List<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x837DC38 Offset: 0x837DC38 VA: 0x837DC38
	|-List<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x8382C9C Offset: 0x8382C9C VA: 0x8382C9C
	|-List<UIVertex>.Sort
	|
	|-RVA: 0x83876BC Offset: 0x83876BC VA: 0x83876BC
	|-List<UInt128>.Sort
	|
	|-RVA: 0x838BEBC Offset: 0x838BEBC VA: 0x838BEBC
	|-List<ushort>.Sort
	|
	|-RVA: 0x83906A4 Offset: 0x83906A4 VA: 0x83906A4
	|-List<uint>.Sort
	|
	|-RVA: 0x8394E8C Offset: 0x8394E8C VA: 0x8394E8C
	|-List<UInt32Enum>.Sort
	|
	|-RVA: 0x8399670 Offset: 0x8399670 VA: 0x8399670
	|-List<ulong>.Sort
	|
	|-RVA: 0x839E008 Offset: 0x839E008 VA: 0x839E008
	|-List<Vector2>.Sort
	|
	|-RVA: 0x83A2818 Offset: 0x83A2818 VA: 0x83A2818
	|-List<Vector2Int>.Sort
	|
	|-RVA: 0x83A73A0 Offset: 0x83A73A0 VA: 0x83A73A0
	|-List<Vector3>.Sort
	|
	|-RVA: 0x83ABFA0 Offset: 0x83ABFA0 VA: 0x83ABFA0
	|-List<Vector4>.Sort
	|
	|-RVA: 0x83B0918 Offset: 0x83B0918 VA: 0x83B0918
	|-List<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x83B7470 Offset: 0x83B7470 VA: 0x83B7470
	|-List<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x83BC074 Offset: 0x83BC074 VA: 0x83BC074
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x83C0E00 Offset: 0x83C0E00 VA: 0x83C0E00
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x83C57F0 Offset: 0x83C57F0 VA: 0x83C57F0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x83CA3E8 Offset: 0x83CA3E8 VA: 0x83CA3E8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x83CEDFC Offset: 0x83CEDFC VA: 0x83CEDFC
	|-List<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x83D3798 Offset: 0x83D3798 VA: 0x83D3798
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x83D7FB0 Offset: 0x83D7FB0 VA: 0x83D7FB0
	|-List<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x83DC9DC Offset: 0x83DC9DC VA: 0x83DC9DC
	|-List<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x83E1BF8 Offset: 0x83E1BF8 VA: 0x83E1BF8
	|-List<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x83E6910 Offset: 0x83E6910 VA: 0x83E6910
	|-List<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x83EB1A4 Offset: 0x83EB1A4 VA: 0x83EB1A4
	|-List<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x83EF998 Offset: 0x83EF998 VA: 0x83EF998
	|-List<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x83F45A4 Offset: 0x83F45A4 VA: 0x83F45A4
	|-List<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x83F9234 Offset: 0x83F9234 VA: 0x83F9234
	|-List<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x83FDC58 Offset: 0x83FDC58 VA: 0x83FDC58
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x84026A8 Offset: 0x84026A8 VA: 0x84026A8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8406EEC Offset: 0x8406EEC VA: 0x8406EEC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x840B918 Offset: 0x840B918 VA: 0x840B918
	|-List<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x8410574 Offset: 0x8410574 VA: 0x8410574
	|-List<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B774 Offset: 0x822B774 VA: 0x822B774
	|-List<ArraySegment<byte>>.ToArray
	|
	|-RVA: 0x823038C Offset: 0x823038C VA: 0x823038C
	|-List<IntervalTree.Entry<object>>.ToArray
	|
	|-RVA: 0x8234E48 Offset: 0x8234E48 VA: 0x8234E48
	|-List<KeyValuePair<Bounds, object>>.ToArray
	|
	|-RVA: 0x823968C Offset: 0x823968C VA: 0x823968C
	|-List<KeyValuePair<byte, uint>>.ToArray
	|
	|-RVA: 0x823E0C0 Offset: 0x823E0C0 VA: 0x823E0C0
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.ToArray
	|
	|-RVA: 0x8242904 Offset: 0x8242904 VA: 0x8242904
	|-List<KeyValuePair<int, bool>>.ToArray
	|
	|-RVA: 0x82470F0 Offset: 0x82470F0 VA: 0x82470F0
	|-List<KeyValuePair<int, short>>.ToArray
	|
	|-RVA: 0x824B8DC Offset: 0x824B8DC VA: 0x824B8DC
	|-List<KeyValuePair<int, int>>.ToArray
	|
	|-RVA: 0x8250268 Offset: 0x8250268 VA: 0x8250268
	|-List<KeyValuePair<int, object>>.ToArray
	|
	|-RVA: 0x8254A84 Offset: 0x8254A84 VA: 0x8254A84
	|-List<KeyValuePair<int, uint>>.ToArray
	|
	|-RVA: 0x8259410 Offset: 0x8259410 VA: 0x8259410
	|-List<KeyValuePair<long, object>>.ToArray
	|
	|-RVA: 0x825DDAC Offset: 0x825DDAC VA: 0x825DDAC
	|-List<KeyValuePair<object, bool>>.ToArray
	|
	|-RVA: 0x8262744 Offset: 0x8262744 VA: 0x8262744
	|-List<KeyValuePair<object, int>>.ToArray
	|
	|-RVA: 0x82670DC Offset: 0x82670DC VA: 0x82670DC
	|-List<KeyValuePair<object, long>>.ToArray
	|
	|-RVA: 0x826BA74 Offset: 0x826BA74 VA: 0x826BA74
	|-List<KeyValuePair<object, object>>.ToArray
	|
	|-RVA: 0x827042C Offset: 0x827042C VA: 0x827042C
	|-List<KeyValuePair<ResourceID, object>>.ToArray
	|
	|-RVA: 0x8274DE8 Offset: 0x8274DE8 VA: 0x8274DE8
	|-List<KeyValuePair<float, object>>.ToArray
	|
	|-RVA: 0x8279604 Offset: 0x8279604 VA: 0x8279604
	|-List<KeyValuePair<uint, bool>>.ToArray
	|
	|-RVA: 0x827DDF0 Offset: 0x827DDF0 VA: 0x827DDF0
	|-List<KeyValuePair<uint, int>>.ToArray
	|
	|-RVA: 0x828277C Offset: 0x828277C VA: 0x828277C
	|-List<KeyValuePair<uint, object>>.ToArray
	|
	|-RVA: 0x8286F98 Offset: 0x8286F98 VA: 0x8286F98
	|-List<KeyValuePair<uint, uint>>.ToArray
	|
	|-RVA: 0x828BB5C Offset: 0x828BB5C VA: 0x828BB5C
	|-List<KeyValuePair<Vector3, float>>.ToArray
	|
	|-RVA: 0x8290798 Offset: 0x8290798 VA: 0x8290798
	|-List<ValueTuple<object, object, float>>.ToArray
	|
	|-RVA: 0x8295010 Offset: 0x8295010 VA: 0x8295010
	|-List<AnimatorClipInfo>.ToArray
	|
	|-RVA: 0x82999DC Offset: 0x82999DC VA: 0x82999DC
	|-List<AnimatorClipInfoEx>.ToArray
	|
	|-RVA: 0x829E3F0 Offset: 0x829E3F0 VA: 0x829E3F0
	|-List<BoneWeight>.ToArray
	|
	|-RVA: 0x82A2C10 Offset: 0x82A2C10 VA: 0x82A2C10
	|-List<bool>.ToArray
	|
	|-RVA: 0x82A77C8 Offset: 0x82A77C8 VA: 0x82A77C8
	|-List<Bounds>.ToArray
	|
	|-RVA: 0x82AC028 Offset: 0x82AC028 VA: 0x82AC028
	|-List<byte>.ToArray
	|
	|-RVA: 0x82B080C Offset: 0x82B080C VA: 0x82B080C
	|-List<char>.ToArray
	|
	|-RVA: 0x82B53D0 Offset: 0x82B53D0 VA: 0x82B53D0
	|-List<Color>.ToArray
	|
	|-RVA: 0x82B9C08 Offset: 0x82B9C08 VA: 0x82B9C08
	|-List<Color32>.ToArray
	|
	|-RVA: 0x82BEBE4 Offset: 0x82BEBE4 VA: 0x82BEBE4
	|-List<CombineInstance>.ToArray
	|
	|-RVA: 0x82C3630 Offset: 0x82C3630 VA: 0x82C3630
	|-List<ConstraintSource>.ToArray
	|
	|-RVA: 0x82C7F00 Offset: 0x82C7F00 VA: 0x82C7F00
	|-List<double>.ToArray
	|
	|-RVA: 0x82CCAF4 Offset: 0x82CCAF4 VA: 0x82CCAF4
	|-List<EntityInfo>.ToArray
	|
	|-RVA: 0x82D14E8 Offset: 0x82D14E8 VA: 0x82D14E8
	|-List<FCoroutine>.ToArray
	|
	|-RVA: 0x82D5F40 Offset: 0x82D5F40 VA: 0x82D5F40
	|-List<Frame>.ToArray
	|
	|-RVA: 0x82DAB50 Offset: 0x82DAB50 VA: 0x82DAB50
	|-List<HMGPJFPFGNN>.ToArray
	|
	|-RVA: 0x82DF3A8 Offset: 0x82DF3A8 VA: 0x82DF3A8
	|-List<short>.ToArray
	|
	|-RVA: 0x82E3B90 Offset: 0x82E3B90 VA: 0x82E3B90
	|-List<int>.ToArray
	|
	|-RVA: 0x82E8378 Offset: 0x82E8378 VA: 0x82E8378
	|-List<Int32Enum>.ToArray
	|
	|-RVA: 0x82ECB5C Offset: 0x82ECB5C VA: 0x82ECB5C
	|-List<long>.ToArray
	|
	|-RVA: 0x82F1340 Offset: 0x82F1340 VA: 0x82F1340
	|-List<IntPtr>.ToArray
	|
	|-RVA: 0x82F5C80 Offset: 0x82F5C80 VA: 0x82F5C80
	|-List<IntervalNode>.ToArray
	|
	|-RVA: 0x82FA854 Offset: 0x82FA854 VA: 0x82FA854
	|-List<IntervalTreeNode>.ToArray
	|
	|-RVA: 0x82FF494 Offset: 0x82FF494 VA: 0x82FF494
	|-List<Matrix4x4>.ToArray
	|
	|-RVA: 0x8303D88 Offset: 0x8303D88 VA: 0x8303D88
	|-List<object>.ToArray
	|
	|-RVA: 0x83086D8 Offset: 0x83086D8 VA: 0x83086D8
	|-List<Playable>.ToArray
	|
	|-RVA: 0x830D120 Offset: 0x830D120 VA: 0x830D120
	|-List<PlayableBinding>.ToArray
	|
	|-RVA: 0x8311D7C Offset: 0x8311D7C VA: 0x8311D7C
	|-List<PropertyMetadata>.ToArray
	|
	|-RVA: 0x8316A0C Offset: 0x8316A0C VA: 0x8316A0C
	|-List<PropertyMetadata>.ToArray
	|
	|-RVA: 0x831B65C Offset: 0x831B65C VA: 0x831B65C
	|-List<Quaternion>.ToArray
	|
	|-RVA: 0x832027C Offset: 0x832027C VA: 0x832027C
	|-List<RaycastHit>.ToArray
	|
	|-RVA: 0x8324EEC Offset: 0x8324EEC VA: 0x8324EEC
	|-List<RaycastHit2D>.ToArray
	|
	|-RVA: 0x8329B38 Offset: 0x8329B38 VA: 0x8329B38
	|-List<Rect>.ToArray
	|
	|-RVA: 0x832E370 Offset: 0x832E370 VA: 0x832E370
	|-List<ResourceID>.ToArray
	|
	|-RVA: 0x8332B4C Offset: 0x8332B4C VA: 0x8332B4C
	|-List<sbyte>.ToArray
	|
	|-RVA: 0x833734C Offset: 0x833734C VA: 0x833734C
	|-List<Scene>.ToArray
	|
	|-RVA: 0x833BBF0 Offset: 0x833BBF0 VA: 0x833BBF0
	|-List<float>.ToArray
	|
	|-RVA: 0x8340BE0 Offset: 0x8340BE0 VA: 0x8340BE0
	|-List<SphericalHarmonicsL2>.ToArray
	|
	|-RVA: 0x8345884 Offset: 0x8345884 VA: 0x8345884
	|-List<SubMeshDescriptor>.ToArray
	|
	|-RVA: 0x837DD38 Offset: 0x837DD38 VA: 0x837DD38
	|-List<UGCBytecodeInstruction>.ToArray
	|
	|-RVA: 0x8382D9C Offset: 0x8382D9C VA: 0x8382D9C
	|-List<UIVertex>.ToArray
	|
	|-RVA: 0x83877BC Offset: 0x83877BC VA: 0x83877BC
	|-List<UInt128>.ToArray
	|
	|-RVA: 0x838BFBC Offset: 0x838BFBC VA: 0x838BFBC
	|-List<ushort>.ToArray
	|
	|-RVA: 0x83907A4 Offset: 0x83907A4 VA: 0x83907A4
	|-List<uint>.ToArray
	|
	|-RVA: 0x8394F8C Offset: 0x8394F8C VA: 0x8394F8C
	|-List<UInt32Enum>.ToArray
	|
	|-RVA: 0x8399770 Offset: 0x8399770 VA: 0x8399770
	|-List<ulong>.ToArray
	|
	|-RVA: 0x839E108 Offset: 0x839E108 VA: 0x839E108
	|-List<Vector2>.ToArray
	|
	|-RVA: 0x83A2918 Offset: 0x83A2918 VA: 0x83A2918
	|-List<Vector2Int>.ToArray
	|
	|-RVA: 0x83A74A0 Offset: 0x83A74A0 VA: 0x83A74A0
	|-List<Vector3>.ToArray
	|
	|-RVA: 0x83AC0A0 Offset: 0x83AC0A0 VA: 0x83AC0A0
	|-List<Vector4>.ToArray
	|
	|-RVA: 0x83B0A18 Offset: 0x83B0A18 VA: 0x83B0A18
	|-List<VertexAttributeDescriptor>.ToArray
	|
	|-RVA: 0x83B7598 Offset: 0x83B7598 VA: 0x83B7598
	|-List<__Il2CppFullySharedGenericType>.ToArray
	|
	|-RVA: 0x83BC174 Offset: 0x83BC174 VA: 0x83BC174
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.ToArray
	|
	|-RVA: 0x83C0F00 Offset: 0x83C0F00 VA: 0x83C0F00
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.ToArray
	|
	|-RVA: 0x83C58F0 Offset: 0x83C58F0 VA: 0x83C58F0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.ToArray
	|
	|-RVA: 0x83CA4E8 Offset: 0x83CA4E8 VA: 0x83CA4E8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.ToArray
	|
	|-RVA: 0x83CEEFC Offset: 0x83CEEFC VA: 0x83CEEFC
	|-List<BeforeRenderHelper.OrderBlock>.ToArray
	|
	|-RVA: 0x83D3898 Offset: 0x83D3898 VA: 0x83D3898
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.ToArray
	|
	|-RVA: 0x83D80B0 Offset: 0x83D80B0 VA: 0x83D80B0
	|-List<GrassSystem.GrassBufferInfo>.ToArray
	|
	|-RVA: 0x83DCADC Offset: 0x83DCADC VA: 0x83DCADC
	|-List<LightmapStorage.RendererInfo>.ToArray
	|
	|-RVA: 0x83E1CF8 Offset: 0x83E1CF8 VA: 0x83E1CF8
	|-List<ParticleSystem.Particle>.ToArray
	|
	|-RVA: 0x83E6A10 Offset: 0x83E6A10 VA: 0x83E6A10
	|-List<Player.MHCOMBHKKMK>.ToArray
	|
	|-RVA: 0x83EB2A4 Offset: 0x83EB2A4 VA: 0x83EB2A4
	|-List<PlayerAudioComponent.LACMABJNPLK>.ToArray
	|
	|-RVA: 0x83EFA98 Offset: 0x83EFA98 VA: 0x83EFA98
	|-List<RegexCharClass.SingleRange>.ToArray
	|
	|-RVA: 0x83F46A4 Offset: 0x83F46A4 VA: 0x83F46A4
	|-List<TimeNotificationBehaviour.NotificationEntry>.ToArray
	|
	|-RVA: 0x83F9334 Offset: 0x83F9334 VA: 0x83F9334
	|-List<UGCAssetProviderStore.IndexFileCandidate>.ToArray
	|
	|-RVA: 0x83FDD58 Offset: 0x83FDD58 VA: 0x83FDD58
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.ToArray
	|
	|-RVA: 0x84027A8 Offset: 0x84027A8 VA: 0x84027A8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.ToArray
	|
	|-RVA: 0x8406FEC Offset: 0x8406FEC VA: 0x8406FEC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.ToArray
	|
	|-RVA: 0x840BA18 Offset: 0x840BA18 VA: 0x840BA18
	|-List<UIPanel.NativeDrawCallRange>.ToArray
	|
	|-RVA: 0x8410674 Offset: 0x8410674 VA: 0x8410674
	|-List<UnitySynchronizationContext.WorkRequest>.ToArray
	*/

	// RVA: -1 Offset: -1
	public void TrimExcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B8B4 Offset: 0x822B8B4 VA: 0x822B8B4
	|-List<ArraySegment<byte>>.TrimExcess
	|
	|-RVA: 0x82304CC Offset: 0x82304CC VA: 0x82304CC
	|-List<IntervalTree.Entry<object>>.TrimExcess
	|
	|-RVA: 0x8234F88 Offset: 0x8234F88 VA: 0x8234F88
	|-List<KeyValuePair<Bounds, object>>.TrimExcess
	|
	|-RVA: 0x82397CC Offset: 0x82397CC VA: 0x82397CC
	|-List<KeyValuePair<byte, uint>>.TrimExcess
	|
	|-RVA: 0x823E200 Offset: 0x823E200 VA: 0x823E200
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.TrimExcess
	|
	|-RVA: 0x8242A44 Offset: 0x8242A44 VA: 0x8242A44
	|-List<KeyValuePair<int, bool>>.TrimExcess
	|
	|-RVA: 0x8247230 Offset: 0x8247230 VA: 0x8247230
	|-List<KeyValuePair<int, short>>.TrimExcess
	|
	|-RVA: 0x824BA1C Offset: 0x824BA1C VA: 0x824BA1C
	|-List<KeyValuePair<int, int>>.TrimExcess
	|
	|-RVA: 0x82503A8 Offset: 0x82503A8 VA: 0x82503A8
	|-List<KeyValuePair<int, object>>.TrimExcess
	|
	|-RVA: 0x8254BC4 Offset: 0x8254BC4 VA: 0x8254BC4
	|-List<KeyValuePair<int, uint>>.TrimExcess
	|
	|-RVA: 0x8259550 Offset: 0x8259550 VA: 0x8259550
	|-List<KeyValuePair<long, object>>.TrimExcess
	|
	|-RVA: 0x825DEEC Offset: 0x825DEEC VA: 0x825DEEC
	|-List<KeyValuePair<object, bool>>.TrimExcess
	|
	|-RVA: 0x8262884 Offset: 0x8262884 VA: 0x8262884
	|-List<KeyValuePair<object, int>>.TrimExcess
	|
	|-RVA: 0x826721C Offset: 0x826721C VA: 0x826721C
	|-List<KeyValuePair<object, long>>.TrimExcess
	|
	|-RVA: 0x826BBB4 Offset: 0x826BBB4 VA: 0x826BBB4
	|-List<KeyValuePair<object, object>>.TrimExcess
	|
	|-RVA: 0x827056C Offset: 0x827056C VA: 0x827056C
	|-List<KeyValuePair<ResourceID, object>>.TrimExcess
	|
	|-RVA: 0x8274F28 Offset: 0x8274F28 VA: 0x8274F28
	|-List<KeyValuePair<float, object>>.TrimExcess
	|
	|-RVA: 0x8279744 Offset: 0x8279744 VA: 0x8279744
	|-List<KeyValuePair<uint, bool>>.TrimExcess
	|
	|-RVA: 0x827DF30 Offset: 0x827DF30 VA: 0x827DF30
	|-List<KeyValuePair<uint, int>>.TrimExcess
	|
	|-RVA: 0x82828BC Offset: 0x82828BC VA: 0x82828BC
	|-List<KeyValuePair<uint, object>>.TrimExcess
	|
	|-RVA: 0x82870D8 Offset: 0x82870D8 VA: 0x82870D8
	|-List<KeyValuePair<uint, uint>>.TrimExcess
	|
	|-RVA: 0x828BC9C Offset: 0x828BC9C VA: 0x828BC9C
	|-List<KeyValuePair<Vector3, float>>.TrimExcess
	|
	|-RVA: 0x82908D8 Offset: 0x82908D8 VA: 0x82908D8
	|-List<ValueTuple<object, object, float>>.TrimExcess
	|
	|-RVA: 0x8295150 Offset: 0x8295150 VA: 0x8295150
	|-List<AnimatorClipInfo>.TrimExcess
	|
	|-RVA: 0x8299B1C Offset: 0x8299B1C VA: 0x8299B1C
	|-List<AnimatorClipInfoEx>.TrimExcess
	|
	|-RVA: 0x829E530 Offset: 0x829E530 VA: 0x829E530
	|-List<BoneWeight>.TrimExcess
	|
	|-RVA: 0x82A2D50 Offset: 0x82A2D50 VA: 0x82A2D50
	|-List<bool>.TrimExcess
	|
	|-RVA: 0x82A7908 Offset: 0x82A7908 VA: 0x82A7908
	|-List<Bounds>.TrimExcess
	|
	|-RVA: 0x82AC168 Offset: 0x82AC168 VA: 0x82AC168
	|-List<byte>.TrimExcess
	|
	|-RVA: 0x82B094C Offset: 0x82B094C VA: 0x82B094C
	|-List<char>.TrimExcess
	|
	|-RVA: 0x82B5510 Offset: 0x82B5510 VA: 0x82B5510
	|-List<Color>.TrimExcess
	|
	|-RVA: 0x82B9D48 Offset: 0x82B9D48 VA: 0x82B9D48
	|-List<Color32>.TrimExcess
	|
	|-RVA: 0x82BED24 Offset: 0x82BED24 VA: 0x82BED24
	|-List<CombineInstance>.TrimExcess
	|
	|-RVA: 0x82C3770 Offset: 0x82C3770 VA: 0x82C3770
	|-List<ConstraintSource>.TrimExcess
	|
	|-RVA: 0x82C8040 Offset: 0x82C8040 VA: 0x82C8040
	|-List<double>.TrimExcess
	|
	|-RVA: 0x82CCC34 Offset: 0x82CCC34 VA: 0x82CCC34
	|-List<EntityInfo>.TrimExcess
	|
	|-RVA: 0x82D1628 Offset: 0x82D1628 VA: 0x82D1628
	|-List<FCoroutine>.TrimExcess
	|
	|-RVA: 0x82D6080 Offset: 0x82D6080 VA: 0x82D6080
	|-List<Frame>.TrimExcess
	|
	|-RVA: 0x82DAC90 Offset: 0x82DAC90 VA: 0x82DAC90
	|-List<HMGPJFPFGNN>.TrimExcess
	|
	|-RVA: 0x82DF4E8 Offset: 0x82DF4E8 VA: 0x82DF4E8
	|-List<short>.TrimExcess
	|
	|-RVA: 0x82E3CD0 Offset: 0x82E3CD0 VA: 0x82E3CD0
	|-List<int>.TrimExcess
	|
	|-RVA: 0x82E84B8 Offset: 0x82E84B8 VA: 0x82E84B8
	|-List<Int32Enum>.TrimExcess
	|
	|-RVA: 0x82ECC9C Offset: 0x82ECC9C VA: 0x82ECC9C
	|-List<long>.TrimExcess
	|
	|-RVA: 0x82F1480 Offset: 0x82F1480 VA: 0x82F1480
	|-List<IntPtr>.TrimExcess
	|
	|-RVA: 0x82F5DC0 Offset: 0x82F5DC0 VA: 0x82F5DC0
	|-List<IntervalNode>.TrimExcess
	|
	|-RVA: 0x82FA994 Offset: 0x82FA994 VA: 0x82FA994
	|-List<IntervalTreeNode>.TrimExcess
	|
	|-RVA: 0x82FF5D4 Offset: 0x82FF5D4 VA: 0x82FF5D4
	|-List<Matrix4x4>.TrimExcess
	|
	|-RVA: 0x8303EC8 Offset: 0x8303EC8 VA: 0x8303EC8
	|-List<object>.TrimExcess
	|
	|-RVA: 0x8308818 Offset: 0x8308818 VA: 0x8308818
	|-List<Playable>.TrimExcess
	|
	|-RVA: 0x830D260 Offset: 0x830D260 VA: 0x830D260
	|-List<PlayableBinding>.TrimExcess
	|
	|-RVA: 0x8311EBC Offset: 0x8311EBC VA: 0x8311EBC
	|-List<PropertyMetadata>.TrimExcess
	|
	|-RVA: 0x8316B4C Offset: 0x8316B4C VA: 0x8316B4C
	|-List<PropertyMetadata>.TrimExcess
	|
	|-RVA: 0x831B79C Offset: 0x831B79C VA: 0x831B79C
	|-List<Quaternion>.TrimExcess
	|
	|-RVA: 0x83203BC Offset: 0x83203BC VA: 0x83203BC
	|-List<RaycastHit>.TrimExcess
	|
	|-RVA: 0x832502C Offset: 0x832502C VA: 0x832502C
	|-List<RaycastHit2D>.TrimExcess
	|
	|-RVA: 0x8329C78 Offset: 0x8329C78 VA: 0x8329C78
	|-List<Rect>.TrimExcess
	|
	|-RVA: 0x832E4B0 Offset: 0x832E4B0 VA: 0x832E4B0
	|-List<ResourceID>.TrimExcess
	|
	|-RVA: 0x8332C8C Offset: 0x8332C8C VA: 0x8332C8C
	|-List<sbyte>.TrimExcess
	|
	|-RVA: 0x833748C Offset: 0x833748C VA: 0x833748C
	|-List<Scene>.TrimExcess
	|
	|-RVA: 0x833BD30 Offset: 0x833BD30 VA: 0x833BD30
	|-List<float>.TrimExcess
	|
	|-RVA: 0x8340D20 Offset: 0x8340D20 VA: 0x8340D20
	|-List<SphericalHarmonicsL2>.TrimExcess
	|
	|-RVA: 0x83459C4 Offset: 0x83459C4 VA: 0x83459C4
	|-List<SubMeshDescriptor>.TrimExcess
	|
	|-RVA: 0x837DE78 Offset: 0x837DE78 VA: 0x837DE78
	|-List<UGCBytecodeInstruction>.TrimExcess
	|
	|-RVA: 0x8382EDC Offset: 0x8382EDC VA: 0x8382EDC
	|-List<UIVertex>.TrimExcess
	|
	|-RVA: 0x83878FC Offset: 0x83878FC VA: 0x83878FC
	|-List<UInt128>.TrimExcess
	|
	|-RVA: 0x838C0FC Offset: 0x838C0FC VA: 0x838C0FC
	|-List<ushort>.TrimExcess
	|
	|-RVA: 0x83908E4 Offset: 0x83908E4 VA: 0x83908E4
	|-List<uint>.TrimExcess
	|
	|-RVA: 0x83950CC Offset: 0x83950CC VA: 0x83950CC
	|-List<UInt32Enum>.TrimExcess
	|
	|-RVA: 0x83998B0 Offset: 0x83998B0 VA: 0x83998B0
	|-List<ulong>.TrimExcess
	|
	|-RVA: 0x839E248 Offset: 0x839E248 VA: 0x839E248
	|-List<Vector2>.TrimExcess
	|
	|-RVA: 0x83A2A58 Offset: 0x83A2A58 VA: 0x83A2A58
	|-List<Vector2Int>.TrimExcess
	|
	|-RVA: 0x83A75E0 Offset: 0x83A75E0 VA: 0x83A75E0
	|-List<Vector3>.TrimExcess
	|
	|-RVA: 0x83AC1E0 Offset: 0x83AC1E0 VA: 0x83AC1E0
	|-List<Vector4>.TrimExcess
	|
	|-RVA: 0x83B0B58 Offset: 0x83B0B58 VA: 0x83B0B58
	|-List<VertexAttributeDescriptor>.TrimExcess
	|
	|-RVA: 0x83B76D8 Offset: 0x83B76D8 VA: 0x83B76D8
	|-List<__Il2CppFullySharedGenericType>.TrimExcess
	|
	|-RVA: 0x83BC2B4 Offset: 0x83BC2B4 VA: 0x83BC2B4
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.TrimExcess
	|
	|-RVA: 0x83C1040 Offset: 0x83C1040 VA: 0x83C1040
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.TrimExcess
	|
	|-RVA: 0x83C5A30 Offset: 0x83C5A30 VA: 0x83C5A30
	|-List<AdminAbuseChatHistoryFeed.StableKey>.TrimExcess
	|
	|-RVA: 0x83CA628 Offset: 0x83CA628 VA: 0x83CA628
	|-List<AnimationOutputWeightProcessor.WeightInfo>.TrimExcess
	|
	|-RVA: 0x83CF03C Offset: 0x83CF03C VA: 0x83CF03C
	|-List<BeforeRenderHelper.OrderBlock>.TrimExcess
	|
	|-RVA: 0x83D39D8 Offset: 0x83D39D8 VA: 0x83D39D8
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.TrimExcess
	|
	|-RVA: 0x83D81F0 Offset: 0x83D81F0 VA: 0x83D81F0
	|-List<GrassSystem.GrassBufferInfo>.TrimExcess
	|
	|-RVA: 0x83DCC1C Offset: 0x83DCC1C VA: 0x83DCC1C
	|-List<LightmapStorage.RendererInfo>.TrimExcess
	|
	|-RVA: 0x83E1E38 Offset: 0x83E1E38 VA: 0x83E1E38
	|-List<ParticleSystem.Particle>.TrimExcess
	|
	|-RVA: 0x83E6B50 Offset: 0x83E6B50 VA: 0x83E6B50
	|-List<Player.MHCOMBHKKMK>.TrimExcess
	|
	|-RVA: 0x83EB3E4 Offset: 0x83EB3E4 VA: 0x83EB3E4
	|-List<PlayerAudioComponent.LACMABJNPLK>.TrimExcess
	|
	|-RVA: 0x83EFBD8 Offset: 0x83EFBD8 VA: 0x83EFBD8
	|-List<RegexCharClass.SingleRange>.TrimExcess
	|
	|-RVA: 0x83F47E4 Offset: 0x83F47E4 VA: 0x83F47E4
	|-List<TimeNotificationBehaviour.NotificationEntry>.TrimExcess
	|
	|-RVA: 0x83F9474 Offset: 0x83F9474 VA: 0x83F9474
	|-List<UGCAssetProviderStore.IndexFileCandidate>.TrimExcess
	|
	|-RVA: 0x83FDE98 Offset: 0x83FDE98 VA: 0x83FDE98
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.TrimExcess
	|
	|-RVA: 0x84028E8 Offset: 0x84028E8 VA: 0x84028E8
	|-List<UIInGameScene.ItemMarkOverlapEntry>.TrimExcess
	|
	|-RVA: 0x840712C Offset: 0x840712C VA: 0x840712C
	|-List<UIModelAdminAbuse.PlayerStateBuff>.TrimExcess
	|
	|-RVA: 0x840BB58 Offset: 0x840BB58 VA: 0x840BB58
	|-List<UIPanel.NativeDrawCallRange>.TrimExcess
	|
	|-RVA: 0x84107B4 Offset: 0x84107B4 VA: 0x84107B4
	|-List<UnitySynchronizationContext.WorkRequest>.TrimExcess
	*/

	// RVA: -1 Offset: -1
	public bool TrueForAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822B944 Offset: 0x822B944 VA: 0x822B944
	|-List<ArraySegment<byte>>.TrueForAll
	|
	|-RVA: 0x823055C Offset: 0x823055C VA: 0x823055C
	|-List<IntervalTree.Entry<object>>.TrueForAll
	|
	|-RVA: 0x8235018 Offset: 0x8235018 VA: 0x8235018
	|-List<KeyValuePair<Bounds, object>>.TrueForAll
	|
	|-RVA: 0x823985C Offset: 0x823985C VA: 0x823985C
	|-List<KeyValuePair<byte, uint>>.TrueForAll
	|
	|-RVA: 0x823E290 Offset: 0x823E290 VA: 0x823E290
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.TrueForAll
	|
	|-RVA: 0x8242AD4 Offset: 0x8242AD4 VA: 0x8242AD4
	|-List<KeyValuePair<int, bool>>.TrueForAll
	|
	|-RVA: 0x82472C0 Offset: 0x82472C0 VA: 0x82472C0
	|-List<KeyValuePair<int, short>>.TrueForAll
	|
	|-RVA: 0x824BAAC Offset: 0x824BAAC VA: 0x824BAAC
	|-List<KeyValuePair<int, int>>.TrueForAll
	|
	|-RVA: 0x8250438 Offset: 0x8250438 VA: 0x8250438
	|-List<KeyValuePair<int, object>>.TrueForAll
	|
	|-RVA: 0x8254C54 Offset: 0x8254C54 VA: 0x8254C54
	|-List<KeyValuePair<int, uint>>.TrueForAll
	|
	|-RVA: 0x82595E0 Offset: 0x82595E0 VA: 0x82595E0
	|-List<KeyValuePair<long, object>>.TrueForAll
	|
	|-RVA: 0x825DF7C Offset: 0x825DF7C VA: 0x825DF7C
	|-List<KeyValuePair<object, bool>>.TrueForAll
	|
	|-RVA: 0x8262914 Offset: 0x8262914 VA: 0x8262914
	|-List<KeyValuePair<object, int>>.TrueForAll
	|
	|-RVA: 0x82672AC Offset: 0x82672AC VA: 0x82672AC
	|-List<KeyValuePair<object, long>>.TrueForAll
	|
	|-RVA: 0x826BC44 Offset: 0x826BC44 VA: 0x826BC44
	|-List<KeyValuePair<object, object>>.TrueForAll
	|
	|-RVA: 0x82705FC Offset: 0x82705FC VA: 0x82705FC
	|-List<KeyValuePair<ResourceID, object>>.TrueForAll
	|
	|-RVA: 0x8274FB8 Offset: 0x8274FB8 VA: 0x8274FB8
	|-List<KeyValuePair<float, object>>.TrueForAll
	|
	|-RVA: 0x82797D4 Offset: 0x82797D4 VA: 0x82797D4
	|-List<KeyValuePair<uint, bool>>.TrueForAll
	|
	|-RVA: 0x827DFC0 Offset: 0x827DFC0 VA: 0x827DFC0
	|-List<KeyValuePair<uint, int>>.TrueForAll
	|
	|-RVA: 0x828294C Offset: 0x828294C VA: 0x828294C
	|-List<KeyValuePair<uint, object>>.TrueForAll
	|
	|-RVA: 0x8287168 Offset: 0x8287168 VA: 0x8287168
	|-List<KeyValuePair<uint, uint>>.TrueForAll
	|
	|-RVA: 0x828BD2C Offset: 0x828BD2C VA: 0x828BD2C
	|-List<KeyValuePair<Vector3, float>>.TrueForAll
	|
	|-RVA: 0x8290968 Offset: 0x8290968 VA: 0x8290968
	|-List<ValueTuple<object, object, float>>.TrueForAll
	|
	|-RVA: 0x82951E0 Offset: 0x82951E0 VA: 0x82951E0
	|-List<AnimatorClipInfo>.TrueForAll
	|
	|-RVA: 0x8299BAC Offset: 0x8299BAC VA: 0x8299BAC
	|-List<AnimatorClipInfoEx>.TrueForAll
	|
	|-RVA: 0x829E5C0 Offset: 0x829E5C0 VA: 0x829E5C0
	|-List<BoneWeight>.TrueForAll
	|
	|-RVA: 0x82A2DE0 Offset: 0x82A2DE0 VA: 0x82A2DE0
	|-List<bool>.TrueForAll
	|
	|-RVA: 0x82A7998 Offset: 0x82A7998 VA: 0x82A7998
	|-List<Bounds>.TrueForAll
	|
	|-RVA: 0x82AC1F8 Offset: 0x82AC1F8 VA: 0x82AC1F8
	|-List<byte>.TrueForAll
	|
	|-RVA: 0x82B09DC Offset: 0x82B09DC VA: 0x82B09DC
	|-List<char>.TrueForAll
	|
	|-RVA: 0x82B55A0 Offset: 0x82B55A0 VA: 0x82B55A0
	|-List<Color>.TrueForAll
	|
	|-RVA: 0x82B9DD8 Offset: 0x82B9DD8 VA: 0x82B9DD8
	|-List<Color32>.TrueForAll
	|
	|-RVA: 0x82BEDB4 Offset: 0x82BEDB4 VA: 0x82BEDB4
	|-List<CombineInstance>.TrueForAll
	|
	|-RVA: 0x82C3800 Offset: 0x82C3800 VA: 0x82C3800
	|-List<ConstraintSource>.TrueForAll
	|
	|-RVA: 0x82C80D0 Offset: 0x82C80D0 VA: 0x82C80D0
	|-List<double>.TrueForAll
	|
	|-RVA: 0x82CCCC4 Offset: 0x82CCCC4 VA: 0x82CCCC4
	|-List<EntityInfo>.TrueForAll
	|
	|-RVA: 0x82D16B8 Offset: 0x82D16B8 VA: 0x82D16B8
	|-List<FCoroutine>.TrueForAll
	|
	|-RVA: 0x82D6110 Offset: 0x82D6110 VA: 0x82D6110
	|-List<Frame>.TrueForAll
	|
	|-RVA: 0x82DAD20 Offset: 0x82DAD20 VA: 0x82DAD20
	|-List<HMGPJFPFGNN>.TrueForAll
	|
	|-RVA: 0x82DF578 Offset: 0x82DF578 VA: 0x82DF578
	|-List<short>.TrueForAll
	|
	|-RVA: 0x82E3D60 Offset: 0x82E3D60 VA: 0x82E3D60
	|-List<int>.TrueForAll
	|
	|-RVA: 0x82E8548 Offset: 0x82E8548 VA: 0x82E8548
	|-List<Int32Enum>.TrueForAll
	|
	|-RVA: 0x82ECD2C Offset: 0x82ECD2C VA: 0x82ECD2C
	|-List<long>.TrueForAll
	|
	|-RVA: 0x82F1510 Offset: 0x82F1510 VA: 0x82F1510
	|-List<IntPtr>.TrueForAll
	|
	|-RVA: 0x82F5E50 Offset: 0x82F5E50 VA: 0x82F5E50
	|-List<IntervalNode>.TrueForAll
	|
	|-RVA: 0x82FAA24 Offset: 0x82FAA24 VA: 0x82FAA24
	|-List<IntervalTreeNode>.TrueForAll
	|
	|-RVA: 0x82FF664 Offset: 0x82FF664 VA: 0x82FF664
	|-List<Matrix4x4>.TrueForAll
	|
	|-RVA: 0x8303F58 Offset: 0x8303F58 VA: 0x8303F58
	|-List<object>.TrueForAll
	|
	|-RVA: 0x83088A8 Offset: 0x83088A8 VA: 0x83088A8
	|-List<Playable>.TrueForAll
	|
	|-RVA: 0x830D2F0 Offset: 0x830D2F0 VA: 0x830D2F0
	|-List<PlayableBinding>.TrueForAll
	|
	|-RVA: 0x8311F4C Offset: 0x8311F4C VA: 0x8311F4C
	|-List<PropertyMetadata>.TrueForAll
	|
	|-RVA: 0x8316BDC Offset: 0x8316BDC VA: 0x8316BDC
	|-List<PropertyMetadata>.TrueForAll
	|
	|-RVA: 0x831B82C Offset: 0x831B82C VA: 0x831B82C
	|-List<Quaternion>.TrueForAll
	|
	|-RVA: 0x832044C Offset: 0x832044C VA: 0x832044C
	|-List<RaycastHit>.TrueForAll
	|
	|-RVA: 0x83250BC Offset: 0x83250BC VA: 0x83250BC
	|-List<RaycastHit2D>.TrueForAll
	|
	|-RVA: 0x8329D08 Offset: 0x8329D08 VA: 0x8329D08
	|-List<Rect>.TrueForAll
	|
	|-RVA: 0x832E540 Offset: 0x832E540 VA: 0x832E540
	|-List<ResourceID>.TrueForAll
	|
	|-RVA: 0x8332D1C Offset: 0x8332D1C VA: 0x8332D1C
	|-List<sbyte>.TrueForAll
	|
	|-RVA: 0x833751C Offset: 0x833751C VA: 0x833751C
	|-List<Scene>.TrueForAll
	|
	|-RVA: 0x833BDC0 Offset: 0x833BDC0 VA: 0x833BDC0
	|-List<float>.TrueForAll
	|
	|-RVA: 0x8340DB0 Offset: 0x8340DB0 VA: 0x8340DB0
	|-List<SphericalHarmonicsL2>.TrueForAll
	|
	|-RVA: 0x8345A54 Offset: 0x8345A54 VA: 0x8345A54
	|-List<SubMeshDescriptor>.TrueForAll
	|
	|-RVA: 0x837DF08 Offset: 0x837DF08 VA: 0x837DF08
	|-List<UGCBytecodeInstruction>.TrueForAll
	|
	|-RVA: 0x8382F6C Offset: 0x8382F6C VA: 0x8382F6C
	|-List<UIVertex>.TrueForAll
	|
	|-RVA: 0x838798C Offset: 0x838798C VA: 0x838798C
	|-List<UInt128>.TrueForAll
	|
	|-RVA: 0x838C18C Offset: 0x838C18C VA: 0x838C18C
	|-List<ushort>.TrueForAll
	|
	|-RVA: 0x8390974 Offset: 0x8390974 VA: 0x8390974
	|-List<uint>.TrueForAll
	|
	|-RVA: 0x839515C Offset: 0x839515C VA: 0x839515C
	|-List<UInt32Enum>.TrueForAll
	|
	|-RVA: 0x8399940 Offset: 0x8399940 VA: 0x8399940
	|-List<ulong>.TrueForAll
	|
	|-RVA: 0x839E2D8 Offset: 0x839E2D8 VA: 0x839E2D8
	|-List<Vector2>.TrueForAll
	|
	|-RVA: 0x83A2AE8 Offset: 0x83A2AE8 VA: 0x83A2AE8
	|-List<Vector2Int>.TrueForAll
	|
	|-RVA: 0x83A7670 Offset: 0x83A7670 VA: 0x83A7670
	|-List<Vector3>.TrueForAll
	|
	|-RVA: 0x83AC270 Offset: 0x83AC270 VA: 0x83AC270
	|-List<Vector4>.TrueForAll
	|
	|-RVA: 0x83B0BE8 Offset: 0x83B0BE8 VA: 0x83B0BE8
	|-List<VertexAttributeDescriptor>.TrueForAll
	|
	|-RVA: 0x83B77BC Offset: 0x83B77BC VA: 0x83B77BC
	|-List<__Il2CppFullySharedGenericType>.TrueForAll
	|
	|-RVA: 0x83BC344 Offset: 0x83BC344 VA: 0x83BC344
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.TrueForAll
	|
	|-RVA: 0x83C10D0 Offset: 0x83C10D0 VA: 0x83C10D0
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.TrueForAll
	|
	|-RVA: 0x83C5AC0 Offset: 0x83C5AC0 VA: 0x83C5AC0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.TrueForAll
	|
	|-RVA: 0x83CA6B8 Offset: 0x83CA6B8 VA: 0x83CA6B8
	|-List<AnimationOutputWeightProcessor.WeightInfo>.TrueForAll
	|
	|-RVA: 0x83CF0CC Offset: 0x83CF0CC VA: 0x83CF0CC
	|-List<BeforeRenderHelper.OrderBlock>.TrueForAll
	|
	|-RVA: 0x83D3A68 Offset: 0x83D3A68 VA: 0x83D3A68
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.TrueForAll
	|
	|-RVA: 0x83D8280 Offset: 0x83D8280 VA: 0x83D8280
	|-List<GrassSystem.GrassBufferInfo>.TrueForAll
	|
	|-RVA: 0x83DCCAC Offset: 0x83DCCAC VA: 0x83DCCAC
	|-List<LightmapStorage.RendererInfo>.TrueForAll
	|
	|-RVA: 0x83E1EC8 Offset: 0x83E1EC8 VA: 0x83E1EC8
	|-List<ParticleSystem.Particle>.TrueForAll
	|
	|-RVA: 0x83E6BE0 Offset: 0x83E6BE0 VA: 0x83E6BE0
	|-List<Player.MHCOMBHKKMK>.TrueForAll
	|
	|-RVA: 0x83EB474 Offset: 0x83EB474 VA: 0x83EB474
	|-List<PlayerAudioComponent.LACMABJNPLK>.TrueForAll
	|
	|-RVA: 0x83EFC68 Offset: 0x83EFC68 VA: 0x83EFC68
	|-List<RegexCharClass.SingleRange>.TrueForAll
	|
	|-RVA: 0x83F4874 Offset: 0x83F4874 VA: 0x83F4874
	|-List<TimeNotificationBehaviour.NotificationEntry>.TrueForAll
	|
	|-RVA: 0x83F9504 Offset: 0x83F9504 VA: 0x83F9504
	|-List<UGCAssetProviderStore.IndexFileCandidate>.TrueForAll
	|
	|-RVA: 0x83FDF28 Offset: 0x83FDF28 VA: 0x83FDF28
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.TrueForAll
	|
	|-RVA: 0x8402978 Offset: 0x8402978 VA: 0x8402978
	|-List<UIInGameScene.ItemMarkOverlapEntry>.TrueForAll
	|
	|-RVA: 0x84071BC Offset: 0x84071BC VA: 0x84071BC
	|-List<UIModelAdminAbuse.PlayerStateBuff>.TrueForAll
	|
	|-RVA: 0x840BBE8 Offset: 0x840BBE8 VA: 0x840BBE8
	|-List<UIPanel.NativeDrawCallRange>.TrueForAll
	|
	|-RVA: 0x8410844 Offset: 0x8410844 VA: 0x8410844
	|-List<UnitySynchronizationContext.WorkRequest>.TrueForAll
	*/

	// RVA: -1 Offset: -1
	private void AddEnumerable(IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822BA44 Offset: 0x822BA44 VA: 0x822BA44
	|-List<ArraySegment<byte>>.AddEnumerable
	|
	|-RVA: 0x8230674 Offset: 0x8230674 VA: 0x8230674
	|-List<IntervalTree.Entry<object>>.AddEnumerable
	|
	|-RVA: 0x8235120 Offset: 0x8235120 VA: 0x8235120
	|-List<KeyValuePair<Bounds, object>>.AddEnumerable
	|
	|-RVA: 0x8239944 Offset: 0x8239944 VA: 0x8239944
	|-List<KeyValuePair<byte, uint>>.AddEnumerable
	|
	|-RVA: 0x823E398 Offset: 0x823E398 VA: 0x823E398
	|-List<KeyValuePair<HMGPJFPFGNN, object>>.AddEnumerable
	|
	|-RVA: 0x8242BBC Offset: 0x8242BBC VA: 0x8242BBC
	|-List<KeyValuePair<int, bool>>.AddEnumerable
	|
	|-RVA: 0x82473A8 Offset: 0x82473A8 VA: 0x82473A8
	|-List<KeyValuePair<int, short>>.AddEnumerable
	|
	|-RVA: 0x824BB94 Offset: 0x824BB94 VA: 0x824BB94
	|-List<KeyValuePair<int, int>>.AddEnumerable
	|
	|-RVA: 0x8250538 Offset: 0x8250538 VA: 0x8250538
	|-List<KeyValuePair<int, object>>.AddEnumerable
	|
	|-RVA: 0x8254D3C Offset: 0x8254D3C VA: 0x8254D3C
	|-List<KeyValuePair<int, uint>>.AddEnumerable
	|
	|-RVA: 0x82596E0 Offset: 0x82596E0 VA: 0x82596E0
	|-List<KeyValuePair<long, object>>.AddEnumerable
	|
	|-RVA: 0x825E07C Offset: 0x825E07C VA: 0x825E07C
	|-List<KeyValuePair<object, bool>>.AddEnumerable
	|
	|-RVA: 0x8262A14 Offset: 0x8262A14 VA: 0x8262A14
	|-List<KeyValuePair<object, int>>.AddEnumerable
	|
	|-RVA: 0x82673AC Offset: 0x82673AC VA: 0x82673AC
	|-List<KeyValuePair<object, long>>.AddEnumerable
	|
	|-RVA: 0x826BD44 Offset: 0x826BD44 VA: 0x826BD44
	|-List<KeyValuePair<object, object>>.AddEnumerable
	|
	|-RVA: 0x82706FC Offset: 0x82706FC VA: 0x82706FC
	|-List<KeyValuePair<ResourceID, object>>.AddEnumerable
	|
	|-RVA: 0x82750B8 Offset: 0x82750B8 VA: 0x82750B8
	|-List<KeyValuePair<float, object>>.AddEnumerable
	|
	|-RVA: 0x82798BC Offset: 0x82798BC VA: 0x82798BC
	|-List<KeyValuePair<uint, bool>>.AddEnumerable
	|
	|-RVA: 0x827E0A8 Offset: 0x827E0A8 VA: 0x827E0A8
	|-List<KeyValuePair<uint, int>>.AddEnumerable
	|
	|-RVA: 0x8282A4C Offset: 0x8282A4C VA: 0x8282A4C
	|-List<KeyValuePair<uint, object>>.AddEnumerable
	|
	|-RVA: 0x8287250 Offset: 0x8287250 VA: 0x8287250
	|-List<KeyValuePair<uint, uint>>.AddEnumerable
	|
	|-RVA: 0x828BE2C Offset: 0x828BE2C VA: 0x828BE2C
	|-List<KeyValuePair<Vector3, float>>.AddEnumerable
	|
	|-RVA: 0x8290A80 Offset: 0x8290A80 VA: 0x8290A80
	|-List<ValueTuple<object, object, float>>.AddEnumerable
	|
	|-RVA: 0x82952C8 Offset: 0x82952C8 VA: 0x82952C8
	|-List<AnimatorClipInfo>.AddEnumerable
	|
	|-RVA: 0x8299CB0 Offset: 0x8299CB0 VA: 0x8299CB0
	|-List<AnimatorClipInfoEx>.AddEnumerable
	|
	|-RVA: 0x829E6C8 Offset: 0x829E6C8 VA: 0x829E6C8
	|-List<BoneWeight>.AddEnumerable
	|
	|-RVA: 0x82A2EC8 Offset: 0x82A2EC8 VA: 0x82A2EC8
	|-List<bool>.AddEnumerable
	|
	|-RVA: 0x82A7AB0 Offset: 0x82A7AB0 VA: 0x82A7AB0
	|-List<Bounds>.AddEnumerable
	|
	|-RVA: 0x82AC2E0 Offset: 0x82AC2E0 VA: 0x82AC2E0
	|-List<byte>.AddEnumerable
	|
	|-RVA: 0x82B0AC4 Offset: 0x82B0AC4 VA: 0x82B0AC4
	|-List<char>.AddEnumerable
	|
	|-RVA: 0x82B56A0 Offset: 0x82B56A0 VA: 0x82B56A0
	|-List<Color>.AddEnumerable
	|
	|-RVA: 0x82B9EC0 Offset: 0x82B9EC0 VA: 0x82B9EC0
	|-List<Color32>.AddEnumerable
	|
	|-RVA: 0x82BEEEC Offset: 0x82BEEEC VA: 0x82BEEEC
	|-List<CombineInstance>.AddEnumerable
	|
	|-RVA: 0x82C3900 Offset: 0x82C3900 VA: 0x82C3900
	|-List<ConstraintSource>.AddEnumerable
	|
	|-RVA: 0x82C81B8 Offset: 0x82C81B8 VA: 0x82C81B8
	|-List<double>.AddEnumerable
	|
	|-RVA: 0x82CCDDC Offset: 0x82CCDDC VA: 0x82CCDDC
	|-List<EntityInfo>.AddEnumerable
	|
	|-RVA: 0x82D17B8 Offset: 0x82D17B8 VA: 0x82D17B8
	|-List<FCoroutine>.AddEnumerable
	|
	|-RVA: 0x82D6218 Offset: 0x82D6218 VA: 0x82D6218
	|-List<Frame>.AddEnumerable
	|
	|-RVA: 0x82DAE38 Offset: 0x82DAE38 VA: 0x82DAE38
	|-List<HMGPJFPFGNN>.AddEnumerable
	|
	|-RVA: 0x82DF660 Offset: 0x82DF660 VA: 0x82DF660
	|-List<short>.AddEnumerable
	|
	|-RVA: 0x82E3E48 Offset: 0x82E3E48 VA: 0x82E3E48
	|-List<int>.AddEnumerable
	|
	|-RVA: 0x82E8630 Offset: 0x82E8630 VA: 0x82E8630
	|-List<Int32Enum>.AddEnumerable
	|
	|-RVA: 0x82ECE14 Offset: 0x82ECE14 VA: 0x82ECE14
	|-List<long>.AddEnumerable
	|
	|-RVA: 0x82F15F8 Offset: 0x82F15F8 VA: 0x82F15F8
	|-List<IntPtr>.AddEnumerable
	|
	|-RVA: 0x82F5F50 Offset: 0x82F5F50 VA: 0x82F5F50
	|-List<IntervalNode>.AddEnumerable
	|
	|-RVA: 0x82FAB3C Offset: 0x82FAB3C VA: 0x82FAB3C
	|-List<IntervalTreeNode>.AddEnumerable
	|
	|-RVA: 0x82FF77C Offset: 0x82FF77C VA: 0x82FF77C
	|-List<Matrix4x4>.AddEnumerable
	|
	|-RVA: 0x8304040 Offset: 0x8304040 VA: 0x8304040
	|-List<object>.AddEnumerable
	|
	|-RVA: 0x83089A8 Offset: 0x83089A8 VA: 0x83089A8
	|-List<Playable>.AddEnumerable
	|
	|-RVA: 0x830D3F8 Offset: 0x830D3F8 VA: 0x830D3F8
	|-List<PlayableBinding>.AddEnumerable
	|
	|-RVA: 0x8312064 Offset: 0x8312064 VA: 0x8312064
	|-List<PropertyMetadata>.AddEnumerable
	|
	|-RVA: 0x8316CF4 Offset: 0x8316CF4 VA: 0x8316CF4
	|-List<PropertyMetadata>.AddEnumerable
	|
	|-RVA: 0x831B92C Offset: 0x831B92C VA: 0x831B92C
	|-List<Quaternion>.AddEnumerable
	|
	|-RVA: 0x8320564 Offset: 0x8320564 VA: 0x8320564
	|-List<RaycastHit>.AddEnumerable
	|
	|-RVA: 0x83251D4 Offset: 0x83251D4 VA: 0x83251D4
	|-List<RaycastHit2D>.AddEnumerable
	|
	|-RVA: 0x8329E08 Offset: 0x8329E08 VA: 0x8329E08
	|-List<Rect>.AddEnumerable
	|
	|-RVA: 0x832E628 Offset: 0x832E628 VA: 0x832E628
	|-List<ResourceID>.AddEnumerable
	|
	|-RVA: 0x8332E04 Offset: 0x8332E04 VA: 0x8332E04
	|-List<sbyte>.AddEnumerable
	|
	|-RVA: 0x8337604 Offset: 0x8337604 VA: 0x8337604
	|-List<Scene>.AddEnumerable
	|
	|-RVA: 0x833BEA8 Offset: 0x833BEA8 VA: 0x833BEA8
	|-List<float>.AddEnumerable
	|
	|-RVA: 0x8340EE8 Offset: 0x8340EE8 VA: 0x8340EE8
	|-List<SphericalHarmonicsL2>.AddEnumerable
	|
	|-RVA: 0x8345B6C Offset: 0x8345B6C VA: 0x8345B6C
	|-List<SubMeshDescriptor>.AddEnumerable
	|
	|-RVA: 0x837E020 Offset: 0x837E020 VA: 0x837E020
	|-List<UGCBytecodeInstruction>.AddEnumerable
	|
	|-RVA: 0x83830A4 Offset: 0x83830A4 VA: 0x83830A4
	|-List<UIVertex>.AddEnumerable
	|
	|-RVA: 0x8387A8C Offset: 0x8387A8C VA: 0x8387A8C
	|-List<UInt128>.AddEnumerable
	|
	|-RVA: 0x838C274 Offset: 0x838C274 VA: 0x838C274
	|-List<ushort>.AddEnumerable
	|
	|-RVA: 0x8390A5C Offset: 0x8390A5C VA: 0x8390A5C
	|-List<uint>.AddEnumerable
	|
	|-RVA: 0x8395244 Offset: 0x8395244 VA: 0x8395244
	|-List<UInt32Enum>.AddEnumerable
	|
	|-RVA: 0x8399A28 Offset: 0x8399A28 VA: 0x8399A28
	|-List<ulong>.AddEnumerable
	|
	|-RVA: 0x839E3D8 Offset: 0x839E3D8 VA: 0x839E3D8
	|-List<Vector2>.AddEnumerable
	|
	|-RVA: 0x83A2BD0 Offset: 0x83A2BD0 VA: 0x83A2BD0
	|-List<Vector2Int>.AddEnumerable
	|
	|-RVA: 0x83A776C Offset: 0x83A776C VA: 0x83A776C
	|-List<Vector3>.AddEnumerable
	|
	|-RVA: 0x83AC370 Offset: 0x83AC370 VA: 0x83AC370
	|-List<Vector4>.AddEnumerable
	|
	|-RVA: 0x83B0CE8 Offset: 0x83B0CE8 VA: 0x83B0CE8
	|-List<VertexAttributeDescriptor>.AddEnumerable
	|
	|-RVA: 0x83B79AC Offset: 0x83B79AC VA: 0x83B79AC
	|-List<__Il2CppFullySharedGenericType>.AddEnumerable
	|
	|-RVA: 0x83BC444 Offset: 0x83BC444 VA: 0x83BC444
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>.AddEnumerable
	|
	|-RVA: 0x83C11E4 Offset: 0x83C11E4 VA: 0x83C11E4
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>.AddEnumerable
	|
	|-RVA: 0x83C5BC0 Offset: 0x83C5BC0 VA: 0x83C5BC0
	|-List<AdminAbuseChatHistoryFeed.StableKey>.AddEnumerable
	|
	|-RVA: 0x83CA7D0 Offset: 0x83CA7D0 VA: 0x83CA7D0
	|-List<AnimationOutputWeightProcessor.WeightInfo>.AddEnumerable
	|
	|-RVA: 0x83CF1CC Offset: 0x83CF1CC VA: 0x83CF1CC
	|-List<BeforeRenderHelper.OrderBlock>.AddEnumerable
	|
	|-RVA: 0x83D3B68 Offset: 0x83D3B68 VA: 0x83D3B68
	|-List<EIMAALJNGEE.OGFAFDHKNNM>.AddEnumerable
	|
	|-RVA: 0x83D8368 Offset: 0x83D8368 VA: 0x83D8368
	|-List<GrassSystem.GrassBufferInfo>.AddEnumerable
	|
	|-RVA: 0x83DCDB4 Offset: 0x83DCDB4 VA: 0x83DCDB4
	|-List<LightmapStorage.RendererInfo>.AddEnumerable
	|
	|-RVA: 0x83E2010 Offset: 0x83E2010 VA: 0x83E2010
	|-List<ParticleSystem.Particle>.AddEnumerable
	|
	|-RVA: 0x83E6CF8 Offset: 0x83E6CF8 VA: 0x83E6CF8
	|-List<Player.MHCOMBHKKMK>.AddEnumerable
	|
	|-RVA: 0x83EB55C Offset: 0x83EB55C VA: 0x83EB55C
	|-List<PlayerAudioComponent.LACMABJNPLK>.AddEnumerable
	|
	|-RVA: 0x83EFD50 Offset: 0x83EFD50 VA: 0x83EFD50
	|-List<RegexCharClass.SingleRange>.AddEnumerable
	|
	|-RVA: 0x83F498C Offset: 0x83F498C VA: 0x83F498C
	|-List<TimeNotificationBehaviour.NotificationEntry>.AddEnumerable
	|
	|-RVA: 0x83F961C Offset: 0x83F961C VA: 0x83F961C
	|-List<UGCAssetProviderStore.IndexFileCandidate>.AddEnumerable
	|
	|-RVA: 0x83FE028 Offset: 0x83FE028 VA: 0x83FE028
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.AddEnumerable
	|
	|-RVA: 0x8402A80 Offset: 0x8402A80 VA: 0x8402A80
	|-List<UIInGameScene.ItemMarkOverlapEntry>.AddEnumerable
	|
	|-RVA: 0x84072A4 Offset: 0x84072A4 VA: 0x84072A4
	|-List<UIModelAdminAbuse.PlayerStateBuff>.AddEnumerable
	|
	|-RVA: 0x840BCF0 Offset: 0x840BCF0 VA: 0x840BCF0
	|-List<UIPanel.NativeDrawCallRange>.AddEnumerable
	|
	|-RVA: 0x841095C Offset: 0x841095C VA: 0x841095C
	|-List<UnitySynchronizationContext.WorkRequest>.AddEnumerable
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x822BE9C Offset: 0x822BE9C VA: 0x822BE9C
	|-List<ArraySegment<byte>>..cctor
	|
	|-RVA: 0x8230B10 Offset: 0x8230B10 VA: 0x8230B10
	|-List<IntervalTree.Entry<object>>..cctor
	|
	|-RVA: 0x823559C Offset: 0x823559C VA: 0x823559C
	|-List<KeyValuePair<Bounds, object>>..cctor
	|
	|-RVA: 0x8239D88 Offset: 0x8239D88 VA: 0x8239D88
	|-List<KeyValuePair<byte, uint>>..cctor
	|
	|-RVA: 0x823E814 Offset: 0x823E814 VA: 0x823E814
	|-List<KeyValuePair<HMGPJFPFGNN, object>>..cctor
	|
	|-RVA: 0x8243000 Offset: 0x8243000 VA: 0x8243000
	|-List<KeyValuePair<int, bool>>..cctor
	|
	|-RVA: 0x82477EC Offset: 0x82477EC VA: 0x82477EC
	|-List<KeyValuePair<int, short>>..cctor
	|
	|-RVA: 0x824BFD8 Offset: 0x824BFD8 VA: 0x824BFD8
	|-List<KeyValuePair<int, int>>..cctor
	|
	|-RVA: 0x8250994 Offset: 0x8250994 VA: 0x8250994
	|-List<KeyValuePair<int, object>>..cctor
	|
	|-RVA: 0x8255180 Offset: 0x8255180 VA: 0x8255180
	|-List<KeyValuePair<int, uint>>..cctor
	|
	|-RVA: 0x8259B3C Offset: 0x8259B3C VA: 0x8259B3C
	|-List<KeyValuePair<long, object>>..cctor
	|
	|-RVA: 0x825E4D4 Offset: 0x825E4D4 VA: 0x825E4D4
	|-List<KeyValuePair<object, bool>>..cctor
	|
	|-RVA: 0x8262E6C Offset: 0x8262E6C VA: 0x8262E6C
	|-List<KeyValuePair<object, int>>..cctor
	|
	|-RVA: 0x8267804 Offset: 0x8267804 VA: 0x8267804
	|-List<KeyValuePair<object, long>>..cctor
	|
	|-RVA: 0x826C19C Offset: 0x826C19C VA: 0x826C19C
	|-List<KeyValuePair<object, object>>..cctor
	|
	|-RVA: 0x8270B58 Offset: 0x8270B58 VA: 0x8270B58
	|-List<KeyValuePair<ResourceID, object>>..cctor
	|
	|-RVA: 0x8275514 Offset: 0x8275514 VA: 0x8275514
	|-List<KeyValuePair<float, object>>..cctor
	|
	|-RVA: 0x8279D00 Offset: 0x8279D00 VA: 0x8279D00
	|-List<KeyValuePair<uint, bool>>..cctor
	|
	|-RVA: 0x827E4EC Offset: 0x827E4EC VA: 0x827E4EC
	|-List<KeyValuePair<uint, int>>..cctor
	|
	|-RVA: 0x8282EA8 Offset: 0x8282EA8 VA: 0x8282EA8
	|-List<KeyValuePair<uint, object>>..cctor
	|
	|-RVA: 0x8287694 Offset: 0x8287694 VA: 0x8287694
	|-List<KeyValuePair<uint, uint>>..cctor
	|
	|-RVA: 0x828C290 Offset: 0x828C290 VA: 0x828C290
	|-List<KeyValuePair<Vector3, float>>..cctor
	|
	|-RVA: 0x8290F20 Offset: 0x8290F20 VA: 0x8290F20
	|-List<ValueTuple<object, object, float>>..cctor
	|
	|-RVA: 0x829570C Offset: 0x829570C VA: 0x829570C
	|-List<AnimatorClipInfo>..cctor
	|
	|-RVA: 0x829A108 Offset: 0x829A108 VA: 0x829A108
	|-List<AnimatorClipInfoEx>..cctor
	|
	|-RVA: 0x829EB34 Offset: 0x829EB34 VA: 0x829EB34
	|-List<BoneWeight>..cctor
	|
	|-RVA: 0x82A330C Offset: 0x82A330C VA: 0x82A330C
	|-List<bool>..cctor
	|
	|-RVA: 0x82A7F40 Offset: 0x82A7F40 VA: 0x82A7F40
	|-List<Bounds>..cctor
	|
	|-RVA: 0x82AC724 Offset: 0x82AC724 VA: 0x82AC724
	|-List<byte>..cctor
	|
	|-RVA: 0x82B0F08 Offset: 0x82B0F08 VA: 0x82B0F08
	|-List<char>..cctor
	|
	|-RVA: 0x82B5B04 Offset: 0x82B5B04 VA: 0x82B5B04
	|-List<Color>..cctor
	|
	|-RVA: 0x82BA304 Offset: 0x82BA304 VA: 0x82BA304
	|-List<Color32>..cctor
	|
	|-RVA: 0x82BF3C0 Offset: 0x82BF3C0 VA: 0x82BF3C0
	|-List<CombineInstance>..cctor
	|
	|-RVA: 0x82C3D58 Offset: 0x82C3D58 VA: 0x82C3D58
	|-List<ConstraintSource>..cctor
	|
	|-RVA: 0x82C8604 Offset: 0x82C8604 VA: 0x82C8604
	|-List<double>..cctor
	|
	|-RVA: 0x82CD278 Offset: 0x82CD278 VA: 0x82CD278
	|-List<EntityInfo>..cctor
	|
	|-RVA: 0x82D1C10 Offset: 0x82D1C10 VA: 0x82D1C10
	|-List<FCoroutine>..cctor
	|
	|-RVA: 0x82D6694 Offset: 0x82D6694 VA: 0x82D6694
	|-List<Frame>..cctor
	|
	|-RVA: 0x82DB2C8 Offset: 0x82DB2C8 VA: 0x82DB2C8
	|-List<HMGPJFPFGNN>..cctor
	|
	|-RVA: 0x82DFAA4 Offset: 0x82DFAA4 VA: 0x82DFAA4
	|-List<short>..cctor
	|
	|-RVA: 0x82E428C Offset: 0x82E428C VA: 0x82E428C
	|-List<int>..cctor
	|
	|-RVA: 0x82E8A74 Offset: 0x82E8A74 VA: 0x82E8A74
	|-List<Int32Enum>..cctor
	|
	|-RVA: 0x82ED258 Offset: 0x82ED258 VA: 0x82ED258
	|-List<long>..cctor
	|
	|-RVA: 0x82F1A3C Offset: 0x82F1A3C VA: 0x82F1A3C
	|-List<IntPtr>..cctor
	|
	|-RVA: 0x82F6398 Offset: 0x82F6398 VA: 0x82F6398
	|-List<IntervalNode>..cctor
	|
	|-RVA: 0x82FAFCC Offset: 0x82FAFCC VA: 0x82FAFCC
	|-List<IntervalTreeNode>..cctor
	|
	|-RVA: 0x82FFC14 Offset: 0x82FFC14 VA: 0x82FFC14
	|-List<Matrix4x4>..cctor
	|
	|-RVA: 0x8304494 Offset: 0x8304494 VA: 0x8304494
	|-List<object>..cctor
	|
	|-RVA: 0x8308DF0 Offset: 0x8308DF0 VA: 0x8308DF0
	|-List<Playable>..cctor
	|
	|-RVA: 0x830D874 Offset: 0x830D874 VA: 0x830D874
	|-List<PlayableBinding>..cctor
	|
	|-RVA: 0x8312504 Offset: 0x8312504 VA: 0x8312504
	|-List<PropertyMetadata>..cctor
	|
	|-RVA: 0x8317194 Offset: 0x8317194 VA: 0x8317194
	|-List<PropertyMetadata>..cctor
	|
	|-RVA: 0x831BD90 Offset: 0x831BD90 VA: 0x831BD90
	|-List<Quaternion>..cctor
	|
	|-RVA: 0x8320A0C Offset: 0x8320A0C VA: 0x8320A0C
	|-List<RaycastHit>..cctor
	|
	|-RVA: 0x8325670 Offset: 0x8325670 VA: 0x8325670
	|-List<RaycastHit2D>..cctor
	|
	|-RVA: 0x832A26C Offset: 0x832A26C VA: 0x832A26C
	|-List<Rect>..cctor
	|
	|-RVA: 0x832EA6C Offset: 0x832EA6C VA: 0x832EA6C
	|-List<ResourceID>..cctor
	|
	|-RVA: 0x8333248 Offset: 0x8333248 VA: 0x8333248
	|-List<sbyte>..cctor
	|
	|-RVA: 0x8337A48 Offset: 0x8337A48 VA: 0x8337A48
	|-List<Scene>..cctor
	|
	|-RVA: 0x833C2F4 Offset: 0x833C2F4 VA: 0x833C2F4
	|-List<float>..cctor
	|
	|-RVA: 0x83413C0 Offset: 0x83413C0 VA: 0x83413C0
	|-List<SphericalHarmonicsL2>..cctor
	|
	|-RVA: 0x8346004 Offset: 0x8346004 VA: 0x8346004
	|-List<SubMeshDescriptor>..cctor
	|
	|-RVA: 0x837E4B0 Offset: 0x837E4B0 VA: 0x837E4B0
	|-List<UGCBytecodeInstruction>..cctor
	|
	|-RVA: 0x838357C Offset: 0x838357C VA: 0x838357C
	|-List<UIVertex>..cctor
	|
	|-RVA: 0x8387ED4 Offset: 0x8387ED4 VA: 0x8387ED4
	|-List<UInt128>..cctor
	|
	|-RVA: 0x838C6B8 Offset: 0x838C6B8 VA: 0x838C6B8
	|-List<ushort>..cctor
	|
	|-RVA: 0x8390EA0 Offset: 0x8390EA0 VA: 0x8390EA0
	|-List<uint>..cctor
	|
	|-RVA: 0x8395688 Offset: 0x8395688 VA: 0x8395688
	|-List<UInt32Enum>..cctor
	|
	|-RVA: 0x8399E6C Offset: 0x8399E6C VA: 0x8399E6C
	|-List<ulong>..cctor
	|
	|-RVA: 0x839E828 Offset: 0x839E828 VA: 0x839E828
	|-List<Vector2>..cctor
	|
	|-RVA: 0x83A3014 Offset: 0x83A3014 VA: 0x83A3014
	|-List<Vector2Int>..cctor
	|
	|-RVA: 0x83A7BD8 Offset: 0x83A7BD8 VA: 0x83A7BD8
	|-List<Vector3>..cctor
	|
	|-RVA: 0x83AC7D4 Offset: 0x83AC7D4 VA: 0x83AC7D4
	|-List<Vector4>..cctor
	|
	|-RVA: 0x83B1130 Offset: 0x83B1130 VA: 0x83B1130
	|-List<VertexAttributeDescriptor>..cctor
	|
	|-RVA: 0x83B7EE4 Offset: 0x83B7EE4 VA: 0x83B7EE4
	|-List<__Il2CppFullySharedGenericType>..cctor
	|
	|-RVA: 0x83BC8A0 Offset: 0x83BC8A0 VA: 0x83BC8A0
	|-List<AFDNBPBJHOH.GEIKFMLBKKG>..cctor
	|
	|-RVA: 0x83C16AC Offset: 0x83C16AC VA: 0x83C16AC
	|-List<AdminAbuseChatHistoryFeed.RenderedRow>..cctor
	|
	|-RVA: 0x83C6008 Offset: 0x83C6008 VA: 0x83C6008
	|-List<AdminAbuseChatHistoryFeed.StableKey>..cctor
	|
	|-RVA: 0x83CAC6C Offset: 0x83CAC6C VA: 0x83CAC6C
	|-List<AnimationOutputWeightProcessor.WeightInfo>..cctor
	|
	|-RVA: 0x83CF628 Offset: 0x83CF628 VA: 0x83CF628
	|-List<BeforeRenderHelper.OrderBlock>..cctor
	|
	|-RVA: 0x83D3FC0 Offset: 0x83D3FC0 VA: 0x83D3FC0
	|-List<EIMAALJNGEE.OGFAFDHKNNM>..cctor
	|
	|-RVA: 0x83D87AC Offset: 0x83D87AC VA: 0x83D87AC
	|-List<GrassSystem.GrassBufferInfo>..cctor
	|
	|-RVA: 0x83DD230 Offset: 0x83DD230 VA: 0x83DD230
	|-List<LightmapStorage.RendererInfo>..cctor
	|
	|-RVA: 0x83E2500 Offset: 0x83E2500 VA: 0x83E2500
	|-List<ParticleSystem.Particle>..cctor
	|
	|-RVA: 0x83E71A0 Offset: 0x83E71A0 VA: 0x83E71A0
	|-List<Player.MHCOMBHKKMK>..cctor
	|
	|-RVA: 0x83EB9A0 Offset: 0x83EB9A0 VA: 0x83EB9A0
	|-List<PlayerAudioComponent.LACMABJNPLK>..cctor
	|
	|-RVA: 0x83F0194 Offset: 0x83F0194 VA: 0x83F0194
	|-List<RegexCharClass.SingleRange>..cctor
	|
	|-RVA: 0x83F4E2C Offset: 0x83F4E2C VA: 0x83F4E2C
	|-List<TimeNotificationBehaviour.NotificationEntry>..cctor
	|
	|-RVA: 0x83F9ABC Offset: 0x83F9ABC VA: 0x83F9ABC
	|-List<UGCAssetProviderStore.IndexFileCandidate>..cctor
	|
	|-RVA: 0x83FE478 Offset: 0x83FE478 VA: 0x83FE478
	|-List<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..cctor
	|
	|-RVA: 0x8402EFC Offset: 0x8402EFC VA: 0x8402EFC
	|-List<UIInGameScene.ItemMarkOverlapEntry>..cctor
	|
	|-RVA: 0x84076E8 Offset: 0x84076E8 VA: 0x84076E8
	|-List<UIModelAdminAbuse.PlayerStateBuff>..cctor
	|
	|-RVA: 0x840C16C Offset: 0x840C16C VA: 0x840C16C
	|-List<UIPanel.NativeDrawCallRange>..cctor
	|
	|-RVA: 0x8410DFC Offset: 0x8410DFC VA: 0x8410DFC
	|-List<UnitySynchronizationContext.WorkRequest>..cctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 41374
{

	// Fields
	private List<T> _list; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private T _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED2214 Offset: 0x7ED2214 VA: 0x7ED2214
	|-List.Enumerator<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x7ED2638 Offset: 0x7ED2638 VA: 0x7ED2638
	|-List.Enumerator<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x7ED2A8C Offset: 0x7ED2A8C VA: 0x7ED2A8C
	|-List.Enumerator<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x7ED2ECC Offset: 0x7ED2ECC VA: 0x7ED2ECC
	|-List.Enumerator<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x7ED32E0 Offset: 0x7ED32E0 VA: 0x7ED32E0
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x7ED3720 Offset: 0x7ED3720 VA: 0x7ED3720
	|-List.Enumerator<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x7ED3B34 Offset: 0x7ED3B34 VA: 0x7ED3B34
	|-List.Enumerator<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x7ED3F48 Offset: 0x7ED3F48 VA: 0x7ED3F48
	|-List.Enumerator<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x7ED435C Offset: 0x7ED435C VA: 0x7ED435C
	|-List.Enumerator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x7ED5160 Offset: 0x7ED5160 VA: 0x7ED5160
	|-List.Enumerator<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x7ED5574 Offset: 0x7ED5574 VA: 0x7ED5574
	|-List.Enumerator<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x7ED5E94 Offset: 0x7ED5E94 VA: 0x7ED5E94
	|-List.Enumerator<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x7ED62B8 Offset: 0x7ED62B8 VA: 0x7ED62B8
	|-List.Enumerator<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x7ED66DC Offset: 0x7ED66DC VA: 0x7ED66DC
	|-List.Enumerator<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x7ED6B00 Offset: 0x7ED6B00 VA: 0x7ED6B00
	|-List.Enumerator<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7ED80A0 Offset: 0x7ED80A0 VA: 0x7ED80A0
	|-List.Enumerator<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x7ED89CC Offset: 0x7ED89CC VA: 0x7ED89CC
	|-List.Enumerator<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x7ED8DF0 Offset: 0x7ED8DF0 VA: 0x7ED8DF0
	|-List.Enumerator<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7EDA364 Offset: 0x7EDA364 VA: 0x7EDA364
	|-List.Enumerator<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x7EDA778 Offset: 0x7EDA778 VA: 0x7EDA778
	|-List.Enumerator<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7EDBD18 Offset: 0x7EDBD18 VA: 0x7EDBD18
	|-List.Enumerator<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x7EDC12C Offset: 0x7EDC12C VA: 0x7EDC12C
	|-List.Enumerator<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x7EDC540 Offset: 0x7EDC540 VA: 0x7EDC540
	|-List.Enumerator<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x7EDC994 Offset: 0x7EDC994 VA: 0x7EDC994
	|-List.Enumerator<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x7EDCDA8 Offset: 0x7EDCDA8 VA: 0x7EDCDA8
	|-List.Enumerator<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x7EDD838 Offset: 0x7EDD838 VA: 0x7EDD838
	|-List.Enumerator<BoneWeight>..ctor
	|
	|-RVA: 0x7EDF23C Offset: 0x7EDF23C VA: 0x7EDF23C
	|-List.Enumerator<bool>..ctor
	|
	|-RVA: 0x7EDFB28 Offset: 0x7EDFB28 VA: 0x7EDFB28
	|-List.Enumerator<Bounds>..ctor
	|
	|-RVA: 0x7EE085C Offset: 0x7EE085C VA: 0x7EE085C
	|-List.Enumerator<byte>..ctor
	|
	|-RVA: 0x7EE1210 Offset: 0x7EE1210 VA: 0x7EE1210
	|-List.Enumerator<char>..ctor
	|
	|-RVA: 0x7EE1ADC Offset: 0x7EE1ADC VA: 0x7EE1ADC
	|-List.Enumerator<Color>..ctor
	|
	|-RVA: 0x7EE238C Offset: 0x7EE238C VA: 0x7EE238C
	|-List.Enumerator<Color32>..ctor
	|
	|-RVA: 0x7EE2D28 Offset: 0x7EE2D28 VA: 0x7EE2D28
	|-List.Enumerator<CombineInstance>..ctor
	|
	|-RVA: 0x7EE31F0 Offset: 0x7EE31F0 VA: 0x7EE31F0
	|-List.Enumerator<ConstraintSource>..ctor
	|
	|-RVA: 0x7EE42DC Offset: 0x7EE42DC VA: 0x7EE42DC
	|-List.Enumerator<double>..ctor
	|
	|-RVA: 0x7EE46F0 Offset: 0x7EE46F0 VA: 0x7EE46F0
	|-List.Enumerator<EntityInfo>..ctor
	|
	|-RVA: 0x7EE4B44 Offset: 0x7EE4B44 VA: 0x7EE4B44
	|-List.Enumerator<FCoroutine>..ctor
	|
	|-RVA: 0x7EE4F68 Offset: 0x7EE4F68 VA: 0x7EE4F68
	|-List.Enumerator<Frame>..ctor
	|
	|-RVA: 0x7EE5CF4 Offset: 0x7EE5CF4 VA: 0x7EE5CF4
	|-List.Enumerator<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7EE6650 Offset: 0x7EE6650 VA: 0x7EE6650
	|-List.Enumerator<short>..ctor
	|
	|-RVA: 0x7EE72FC Offset: 0x7EE72FC VA: 0x7EE72FC
	|-List.Enumerator<int>..ctor
	|
	|-RVA: 0x7EE8A24 Offset: 0x7EE8A24 VA: 0x7EE8A24
	|-List.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0x7EE9700 Offset: 0x7EE9700 VA: 0x7EE9700
	|-List.Enumerator<long>..ctor
	|
	|-RVA: 0x7EE9FCC Offset: 0x7EE9FCC VA: 0x7EE9FCC
	|-List.Enumerator<IntPtr>..ctor
	|
	|-RVA: 0x7EEA3E0 Offset: 0x7EEA3E0 VA: 0x7EEA3E0
	|-List.Enumerator<IntervalNode>..ctor
	|
	|-RVA: 0x7EEA7F4 Offset: 0x7EEA7F4 VA: 0x7EEA7F4
	|-List.Enumerator<IntervalTreeNode>..ctor
	|
	|-RVA: 0x7EEB324 Offset: 0x7EEB324 VA: 0x7EEB324
	|-List.Enumerator<Matrix4x4>..ctor
	|
	|-RVA: 0x7EED9DC Offset: 0x7EED9DC VA: 0x7EED9DC
	|-List.Enumerator<object>..ctor
	|
	|-RVA: 0x7EEF1E0 Offset: 0x7EEF1E0 VA: 0x7EEF1E0
	|-List.Enumerator<Playable>..ctor
	|
	|-RVA: 0x7EEF5F4 Offset: 0x7EEF5F4 VA: 0x7EEF5F4
	|-List.Enumerator<PlayableBinding>..ctor
	|
	|-RVA: 0x7EEFA34 Offset: 0x7EEFA34 VA: 0x7EEFA34
	|-List.Enumerator<PropertyMetadata>..ctor
	|
	|-RVA: 0x7EEFE88 Offset: 0x7EEFE88 VA: 0x7EEFE88
	|-List.Enumerator<PropertyMetadata>..ctor
	|
	|-RVA: 0x7EF02DC Offset: 0x7EF02DC VA: 0x7EF02DC
	|-List.Enumerator<Quaternion>..ctor
	|
	|-RVA: 0x7EF0CA8 Offset: 0x7EF0CA8 VA: 0x7EF0CA8
	|-List.Enumerator<RaycastHit>..ctor
	|
	|-RVA: 0x7EF1110 Offset: 0x7EF1110 VA: 0x7EF1110
	|-List.Enumerator<RaycastHit2D>..ctor
	|
	|-RVA: 0x7EF1570 Offset: 0x7EF1570 VA: 0x7EF1570
	|-List.Enumerator<Rect>..ctor
	|
	|-RVA: 0x7EF2280 Offset: 0x7EF2280 VA: 0x7EF2280
	|-List.Enumerator<ResourceID>..ctor
	|
	|-RVA: 0x7EF268C Offset: 0x7EF268C VA: 0x7EF268C
	|-List.Enumerator<sbyte>..ctor
	|
	|-RVA: 0x7EF2AA0 Offset: 0x7EF2AA0 VA: 0x7EF2AA0
	|-List.Enumerator<Scene>..ctor
	|
	|-RVA: 0x7EF3744 Offset: 0x7EF3744 VA: 0x7EF3744
	|-List.Enumerator<float>..ctor
	|
	|-RVA: 0x7EF4020 Offset: 0x7EF4020 VA: 0x7EF4020
	|-List.Enumerator<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x7EF44E8 Offset: 0x7EF44E8 VA: 0x7EF44E8
	|-List.Enumerator<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x7EF4E38 Offset: 0x7EF4E38 VA: 0x7EF4E38
	|-List.Enumerator<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x7EF527C Offset: 0x7EF527C VA: 0x7EF527C
	|-List.Enumerator<UIVertex>..ctor
	|
	|-RVA: 0x7EF5744 Offset: 0x7EF5744 VA: 0x7EF5744
	|-List.Enumerator<UInt128>..ctor
	|
	|-RVA: 0x7EF5F5C Offset: 0x7EF5F5C VA: 0x7EF5F5C
	|-List.Enumerator<ushort>..ctor
	|
	|-RVA: 0x7EF76E0 Offset: 0x7EF76E0 VA: 0x7EF76E0
	|-List.Enumerator<uint>..ctor
	|
	|-RVA: 0x7EF7FBC Offset: 0x7EF7FBC VA: 0x7EF7FBC
	|-List.Enumerator<UInt32Enum>..ctor
	|
	|-RVA: 0x7EF87C8 Offset: 0x7EF87C8 VA: 0x7EF87C8
	|-List.Enumerator<ulong>..ctor
	|
	|-RVA: 0x7EF9A58 Offset: 0x7EF9A58 VA: 0x7EF9A58
	|-List.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7EFA3EC Offset: 0x7EFA3EC VA: 0x7EFA3EC
	|-List.Enumerator<Vector2Int>..ctor
	|
	|-RVA: 0x7EFACB0 Offset: 0x7EFACB0 VA: 0x7EFACB0
	|-List.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7EFBE9C Offset: 0x7EFBE9C VA: 0x7EFBE9C
	|-List.Enumerator<Vector4>..ctor
	|
	|-RVA: 0x7EFC868 Offset: 0x7EFC868 VA: 0x7EFC868
	|-List.Enumerator<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x7F0227C Offset: 0x7F0227C VA: 0x7F0227C
	|-List.Enumerator<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7F08108 Offset: 0x7F08108 VA: 0x7F08108
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x7F08BD4 Offset: 0x7F08BD4 VA: 0x7F08BD4
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x7F094EC Offset: 0x7F094EC VA: 0x7F094EC
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x7F09900 Offset: 0x7F09900 VA: 0x7F09900
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x7F09D60 Offset: 0x7F09D60 VA: 0x7F09D60
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x7F0A184 Offset: 0x7F0A184 VA: 0x7F0A184
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x7F0A5A8 Offset: 0x7F0A5A8 VA: 0x7F0A5A8
	|-List.Enumerator<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x7F0AEC4 Offset: 0x7F0AEC4 VA: 0x7F0AEC4
	|-List.Enumerator<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x7F0B81C Offset: 0x7F0B81C VA: 0x7F0B81C
	|-List.Enumerator<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x7F0C500 Offset: 0x7F0C500 VA: 0x7F0C500
	|-List.Enumerator<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x7F0C970 Offset: 0x7F0C970 VA: 0x7F0C970
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x7F0CD7C Offset: 0x7F0CD7C VA: 0x7F0CD7C
	|-List.Enumerator<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x7F0DD54 Offset: 0x7F0DD54 VA: 0x7F0DD54
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x7F0E1A8 Offset: 0x7F0E1A8 VA: 0x7F0E1A8
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x7F0F004 Offset: 0x7F0F004 VA: 0x7F0F004
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x7F1090C Offset: 0x7F1090C VA: 0x7F1090C
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x7F10D4C Offset: 0x7F10D4C VA: 0x7F10D4C
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x7F11160 Offset: 0x7F11160 VA: 0x7F11160
	|-List.Enumerator<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x7F115A0 Offset: 0x7F115A0 VA: 0x7F115A0
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED22A4 Offset: 0x7ED22A4 VA: 0x7ED22A4
	|-List.Enumerator<ArraySegment<byte>>.Dispose
	|
	|-RVA: 0x7ED26D0 Offset: 0x7ED26D0 VA: 0x7ED26D0
	|-List.Enumerator<IntervalTree.Entry<object>>.Dispose
	|
	|-RVA: 0x7ED2B24 Offset: 0x7ED2B24 VA: 0x7ED2B24
	|-List.Enumerator<KeyValuePair<Bounds, object>>.Dispose
	|
	|-RVA: 0x7ED2F5C Offset: 0x7ED2F5C VA: 0x7ED2F5C
	|-List.Enumerator<KeyValuePair<byte, uint>>.Dispose
	|
	|-RVA: 0x7ED3378 Offset: 0x7ED3378 VA: 0x7ED3378
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.Dispose
	|
	|-RVA: 0x7ED37B0 Offset: 0x7ED37B0 VA: 0x7ED37B0
	|-List.Enumerator<KeyValuePair<int, bool>>.Dispose
	|
	|-RVA: 0x7ED3BC4 Offset: 0x7ED3BC4 VA: 0x7ED3BC4
	|-List.Enumerator<KeyValuePair<int, short>>.Dispose
	|
	|-RVA: 0x7ED3FD8 Offset: 0x7ED3FD8 VA: 0x7ED3FD8
	|-List.Enumerator<KeyValuePair<int, int>>.Dispose
	|
	|-RVA: 0x7ED43EC Offset: 0x7ED43EC VA: 0x7ED43EC
	|-List.Enumerator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0x7ED51F0 Offset: 0x7ED51F0 VA: 0x7ED51F0
	|-List.Enumerator<KeyValuePair<int, uint>>.Dispose
	|
	|-RVA: 0x7ED5604 Offset: 0x7ED5604 VA: 0x7ED5604
	|-List.Enumerator<KeyValuePair<long, object>>.Dispose
	|
	|-RVA: 0x7ED5F24 Offset: 0x7ED5F24 VA: 0x7ED5F24
	|-List.Enumerator<KeyValuePair<object, bool>>.Dispose
	|
	|-RVA: 0x7ED6348 Offset: 0x7ED6348 VA: 0x7ED6348
	|-List.Enumerator<KeyValuePair<object, int>>.Dispose
	|
	|-RVA: 0x7ED676C Offset: 0x7ED676C VA: 0x7ED676C
	|-List.Enumerator<KeyValuePair<object, long>>.Dispose
	|
	|-RVA: 0x7ED6B90 Offset: 0x7ED6B90 VA: 0x7ED6B90
	|-List.Enumerator<KeyValuePair<object, object>>.Dispose
	|
	|-RVA: 0x7ED8130 Offset: 0x7ED8130 VA: 0x7ED8130
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.Dispose
	|
	|-RVA: 0x7ED8A5C Offset: 0x7ED8A5C VA: 0x7ED8A5C
	|-List.Enumerator<KeyValuePair<float, object>>.Dispose
	|
	|-RVA: 0x7ED8E80 Offset: 0x7ED8E80 VA: 0x7ED8E80
	|-List.Enumerator<KeyValuePair<uint, bool>>.Dispose
	|
	|-RVA: 0x7EDA3F4 Offset: 0x7EDA3F4 VA: 0x7EDA3F4
	|-List.Enumerator<KeyValuePair<uint, int>>.Dispose
	|
	|-RVA: 0x7EDA808 Offset: 0x7EDA808 VA: 0x7EDA808
	|-List.Enumerator<KeyValuePair<uint, object>>.Dispose
	|
	|-RVA: 0x7EDBDA8 Offset: 0x7EDBDA8 VA: 0x7EDBDA8
	|-List.Enumerator<KeyValuePair<uint, uint>>.Dispose
	|
	|-RVA: 0x7EDC1BC Offset: 0x7EDC1BC VA: 0x7EDC1BC
	|-List.Enumerator<KeyValuePair<Vector3, float>>.Dispose
	|
	|-RVA: 0x7EDC5D8 Offset: 0x7EDC5D8 VA: 0x7EDC5D8
	|-List.Enumerator<ValueTuple<object, object, float>>.Dispose
	|
	|-RVA: 0x7EDCA24 Offset: 0x7EDCA24 VA: 0x7EDCA24
	|-List.Enumerator<AnimatorClipInfo>.Dispose
	|
	|-RVA: 0x7EDCE40 Offset: 0x7EDCE40 VA: 0x7EDCE40
	|-List.Enumerator<AnimatorClipInfoEx>.Dispose
	|
	|-RVA: 0x7EDD8D0 Offset: 0x7EDD8D0 VA: 0x7EDD8D0
	|-List.Enumerator<BoneWeight>.Dispose
	|
	|-RVA: 0x7EDF2CC Offset: 0x7EDF2CC VA: 0x7EDF2CC
	|-List.Enumerator<bool>.Dispose
	|
	|-RVA: 0x7EDFBC0 Offset: 0x7EDFBC0 VA: 0x7EDFBC0
	|-List.Enumerator<Bounds>.Dispose
	|
	|-RVA: 0x7EE08EC Offset: 0x7EE08EC VA: 0x7EE08EC
	|-List.Enumerator<byte>.Dispose
	|
	|-RVA: 0x7EE12A0 Offset: 0x7EE12A0 VA: 0x7EE12A0
	|-List.Enumerator<char>.Dispose
	|
	|-RVA: 0x7EE1B6C Offset: 0x7EE1B6C VA: 0x7EE1B6C
	|-List.Enumerator<Color>.Dispose
	|
	|-RVA: 0x7EE2414 Offset: 0x7EE2414 VA: 0x7EE2414
	|-List.Enumerator<Color32>.Dispose
	|
	|-RVA: 0x7EE2DD8 Offset: 0x7EE2DD8 VA: 0x7EE2DD8
	|-List.Enumerator<CombineInstance>.Dispose
	|
	|-RVA: 0x7EE3280 Offset: 0x7EE3280 VA: 0x7EE3280
	|-List.Enumerator<ConstraintSource>.Dispose
	|
	|-RVA: 0x7EE436C Offset: 0x7EE436C VA: 0x7EE436C
	|-List.Enumerator<double>.Dispose
	|
	|-RVA: 0x7EE4788 Offset: 0x7EE4788 VA: 0x7EE4788
	|-List.Enumerator<EntityInfo>.Dispose
	|
	|-RVA: 0x7EE4BD4 Offset: 0x7EE4BD4 VA: 0x7EE4BD4
	|-List.Enumerator<FCoroutine>.Dispose
	|
	|-RVA: 0x7EE5000 Offset: 0x7EE5000 VA: 0x7EE5000
	|-List.Enumerator<Frame>.Dispose
	|
	|-RVA: 0x7EE5D8C Offset: 0x7EE5D8C VA: 0x7EE5D8C
	|-List.Enumerator<HMGPJFPFGNN>.Dispose
	|
	|-RVA: 0x7EE66E0 Offset: 0x7EE66E0 VA: 0x7EE66E0
	|-List.Enumerator<short>.Dispose
	|
	|-RVA: 0x7EE7384 Offset: 0x7EE7384 VA: 0x7EE7384
	|-List.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EE8AAC Offset: 0x7EE8AAC VA: 0x7EE8AAC
	|-List.Enumerator<Int32Enum>.Dispose
	|
	|-RVA: 0x7EE9790 Offset: 0x7EE9790 VA: 0x7EE9790
	|-List.Enumerator<long>.Dispose
	|
	|-RVA: 0x7EEA05C Offset: 0x7EEA05C VA: 0x7EEA05C
	|-List.Enumerator<IntPtr>.Dispose
	|
	|-RVA: 0x7EEA470 Offset: 0x7EEA470 VA: 0x7EEA470
	|-List.Enumerator<IntervalNode>.Dispose
	|
	|-RVA: 0x7EEA88C Offset: 0x7EEA88C VA: 0x7EEA88C
	|-List.Enumerator<IntervalTreeNode>.Dispose
	|
	|-RVA: 0x7EEB3C4 Offset: 0x7EEB3C4 VA: 0x7EEB3C4
	|-List.Enumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0x7EEDA6C Offset: 0x7EEDA6C VA: 0x7EEDA6C
	|-List.Enumerator<object>.Dispose
	|
	|-RVA: 0x7EEF270 Offset: 0x7EEF270 VA: 0x7EEF270
	|-List.Enumerator<Playable>.Dispose
	|
	|-RVA: 0x7EEF68C Offset: 0x7EEF68C VA: 0x7EEF68C
	|-List.Enumerator<PlayableBinding>.Dispose
	|
	|-RVA: 0x7EEFACC Offset: 0x7EEFACC VA: 0x7EEFACC
	|-List.Enumerator<PropertyMetadata>.Dispose
	|
	|-RVA: 0x7EEFF20 Offset: 0x7EEFF20 VA: 0x7EEFF20
	|-List.Enumerator<PropertyMetadata>.Dispose
	|
	|-RVA: 0x7EF036C Offset: 0x7EF036C VA: 0x7EF036C
	|-List.Enumerator<Quaternion>.Dispose
	|
	|-RVA: 0x7EF0D48 Offset: 0x7EF0D48 VA: 0x7EF0D48
	|-List.Enumerator<RaycastHit>.Dispose
	|
	|-RVA: 0x7EF11B0 Offset: 0x7EF11B0 VA: 0x7EF11B0
	|-List.Enumerator<RaycastHit2D>.Dispose
	|
	|-RVA: 0x7EF1600 Offset: 0x7EF1600 VA: 0x7EF1600
	|-List.Enumerator<Rect>.Dispose
	|
	|-RVA: 0x7EF2308 Offset: 0x7EF2308 VA: 0x7EF2308
	|-List.Enumerator<ResourceID>.Dispose
	|
	|-RVA: 0x7EF271C Offset: 0x7EF271C VA: 0x7EF271C
	|-List.Enumerator<sbyte>.Dispose
	|
	|-RVA: 0x7EF2B28 Offset: 0x7EF2B28 VA: 0x7EF2B28
	|-List.Enumerator<Scene>.Dispose
	|
	|-RVA: 0x7EF37CC Offset: 0x7EF37CC VA: 0x7EF37CC
	|-List.Enumerator<float>.Dispose
	|
	|-RVA: 0x7EF40D0 Offset: 0x7EF40D0 VA: 0x7EF40D0
	|-List.Enumerator<SphericalHarmonicsL2>.Dispose
	|
	|-RVA: 0x7EF4588 Offset: 0x7EF4588 VA: 0x7EF4588
	|-List.Enumerator<SubMeshDescriptor>.Dispose
	|
	|-RVA: 0x7EF4ED0 Offset: 0x7EF4ED0 VA: 0x7EF4ED0
	|-List.Enumerator<UGCBytecodeInstruction>.Dispose
	|
	|-RVA: 0x7EF532C Offset: 0x7EF532C VA: 0x7EF532C
	|-List.Enumerator<UIVertex>.Dispose
	|
	|-RVA: 0x7EF57D4 Offset: 0x7EF57D4 VA: 0x7EF57D4
	|-List.Enumerator<UInt128>.Dispose
	|
	|-RVA: 0x7EF5FEC Offset: 0x7EF5FEC VA: 0x7EF5FEC
	|-List.Enumerator<ushort>.Dispose
	|
	|-RVA: 0x7EF7768 Offset: 0x7EF7768 VA: 0x7EF7768
	|-List.Enumerator<uint>.Dispose
	|
	|-RVA: 0x7EF8044 Offset: 0x7EF8044 VA: 0x7EF8044
	|-List.Enumerator<UInt32Enum>.Dispose
	|
	|-RVA: 0x7EF8858 Offset: 0x7EF8858 VA: 0x7EF8858
	|-List.Enumerator<ulong>.Dispose
	|
	|-RVA: 0x7EF9AE8 Offset: 0x7EF9AE8 VA: 0x7EF9AE8
	|-List.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0x7EFA47C Offset: 0x7EFA47C VA: 0x7EFA47C
	|-List.Enumerator<Vector2Int>.Dispose
	|
	|-RVA: 0x7EFAD48 Offset: 0x7EFAD48 VA: 0x7EFAD48
	|-List.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7EFBF2C Offset: 0x7EFBF2C VA: 0x7EFBF2C
	|-List.Enumerator<Vector4>.Dispose
	|
	|-RVA: 0x7EFC8F8 Offset: 0x7EFC8F8 VA: 0x7EFC8F8
	|-List.Enumerator<VertexAttributeDescriptor>.Dispose
	|
	|-RVA: 0x7F0248C Offset: 0x7F0248C VA: 0x7F0248C
	|-List.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	|
	|-RVA: 0x7F08198 Offset: 0x7F08198 VA: 0x7F08198
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.Dispose
	|
	|-RVA: 0x7F08CAC Offset: 0x7F08CAC VA: 0x7F08CAC
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.Dispose
	|
	|-RVA: 0x7F0957C Offset: 0x7F0957C VA: 0x7F0957C
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.Dispose
	|
	|-RVA: 0x7F099A0 Offset: 0x7F099A0 VA: 0x7F099A0
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.Dispose
	|
	|-RVA: 0x7F09DF0 Offset: 0x7F09DF0 VA: 0x7F09DF0
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.Dispose
	|
	|-RVA: 0x7F0A214 Offset: 0x7F0A214 VA: 0x7F0A214
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.Dispose
	|
	|-RVA: 0x7F0A638 Offset: 0x7F0A638 VA: 0x7F0A638
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.Dispose
	|
	|-RVA: 0x7F0AF5C Offset: 0x7F0AF5C VA: 0x7F0AF5C
	|-List.Enumerator<LightmapStorage.RendererInfo>.Dispose
	|
	|-RVA: 0x7F0B8D4 Offset: 0x7F0B8D4 VA: 0x7F0B8D4
	|-List.Enumerator<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0x7F0C5A0 Offset: 0x7F0C5A0 VA: 0x7F0C5A0
	|-List.Enumerator<Player.MHCOMBHKKMK>.Dispose
	|
	|-RVA: 0x7F0C9F8 Offset: 0x7F0C9F8 VA: 0x7F0C9F8
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.Dispose
	|
	|-RVA: 0x7F0CE04 Offset: 0x7F0CE04 VA: 0x7F0CE04
	|-List.Enumerator<RegexCharClass.SingleRange>.Dispose
	|
	|-RVA: 0x7F0DDEC Offset: 0x7F0DDEC VA: 0x7F0DDEC
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.Dispose
	|
	|-RVA: 0x7F0E240 Offset: 0x7F0E240 VA: 0x7F0E240
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.Dispose
	|
	|-RVA: 0x7F0F094 Offset: 0x7F0F094 VA: 0x7F0F094
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Dispose
	|
	|-RVA: 0x7F109A4 Offset: 0x7F109A4 VA: 0x7F109A4
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.Dispose
	|
	|-RVA: 0x7F10DDC Offset: 0x7F10DDC VA: 0x7F10DDC
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.Dispose
	|
	|-RVA: 0x7F111F8 Offset: 0x7F111F8 VA: 0x7F111F8
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.Dispose
	|
	|-RVA: 0x7F11638 Offset: 0x7F11638 VA: 0x7F11638
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED22AC Offset: 0x7ED22AC VA: 0x7ED22AC
	|-List.Enumerator<ArraySegment<byte>>.MoveNext
	|
	|-RVA: 0x7ED26D8 Offset: 0x7ED26D8 VA: 0x7ED26D8
	|-List.Enumerator<IntervalTree.Entry<object>>.MoveNext
	|
	|-RVA: 0x7ED2B2C Offset: 0x7ED2B2C VA: 0x7ED2B2C
	|-List.Enumerator<KeyValuePair<Bounds, object>>.MoveNext
	|
	|-RVA: 0x7ED2F64 Offset: 0x7ED2F64 VA: 0x7ED2F64
	|-List.Enumerator<KeyValuePair<byte, uint>>.MoveNext
	|
	|-RVA: 0x7ED3380 Offset: 0x7ED3380 VA: 0x7ED3380
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.MoveNext
	|
	|-RVA: 0x7ED37B8 Offset: 0x7ED37B8 VA: 0x7ED37B8
	|-List.Enumerator<KeyValuePair<int, bool>>.MoveNext
	|
	|-RVA: 0x7ED3BCC Offset: 0x7ED3BCC VA: 0x7ED3BCC
	|-List.Enumerator<KeyValuePair<int, short>>.MoveNext
	|
	|-RVA: 0x7ED3FE0 Offset: 0x7ED3FE0 VA: 0x7ED3FE0
	|-List.Enumerator<KeyValuePair<int, int>>.MoveNext
	|
	|-RVA: 0x7ED43F4 Offset: 0x7ED43F4 VA: 0x7ED43F4
	|-List.Enumerator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x7ED51F8 Offset: 0x7ED51F8 VA: 0x7ED51F8
	|-List.Enumerator<KeyValuePair<int, uint>>.MoveNext
	|
	|-RVA: 0x7ED560C Offset: 0x7ED560C VA: 0x7ED560C
	|-List.Enumerator<KeyValuePair<long, object>>.MoveNext
	|
	|-RVA: 0x7ED5F2C Offset: 0x7ED5F2C VA: 0x7ED5F2C
	|-List.Enumerator<KeyValuePair<object, bool>>.MoveNext
	|
	|-RVA: 0x7ED6350 Offset: 0x7ED6350 VA: 0x7ED6350
	|-List.Enumerator<KeyValuePair<object, int>>.MoveNext
	|
	|-RVA: 0x7ED6774 Offset: 0x7ED6774 VA: 0x7ED6774
	|-List.Enumerator<KeyValuePair<object, long>>.MoveNext
	|
	|-RVA: 0x7ED6B98 Offset: 0x7ED6B98 VA: 0x7ED6B98
	|-List.Enumerator<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7ED8138 Offset: 0x7ED8138 VA: 0x7ED8138
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.MoveNext
	|
	|-RVA: 0x7ED8A64 Offset: 0x7ED8A64 VA: 0x7ED8A64
	|-List.Enumerator<KeyValuePair<float, object>>.MoveNext
	|
	|-RVA: 0x7ED8E88 Offset: 0x7ED8E88 VA: 0x7ED8E88
	|-List.Enumerator<KeyValuePair<uint, bool>>.MoveNext
	|
	|-RVA: 0x7EDA3FC Offset: 0x7EDA3FC VA: 0x7EDA3FC
	|-List.Enumerator<KeyValuePair<uint, int>>.MoveNext
	|
	|-RVA: 0x7EDA810 Offset: 0x7EDA810 VA: 0x7EDA810
	|-List.Enumerator<KeyValuePair<uint, object>>.MoveNext
	|
	|-RVA: 0x7EDBDB0 Offset: 0x7EDBDB0 VA: 0x7EDBDB0
	|-List.Enumerator<KeyValuePair<uint, uint>>.MoveNext
	|
	|-RVA: 0x7EDC1C4 Offset: 0x7EDC1C4 VA: 0x7EDC1C4
	|-List.Enumerator<KeyValuePair<Vector3, float>>.MoveNext
	|
	|-RVA: 0x7EDC5E0 Offset: 0x7EDC5E0 VA: 0x7EDC5E0
	|-List.Enumerator<ValueTuple<object, object, float>>.MoveNext
	|
	|-RVA: 0x7EDCA2C Offset: 0x7EDCA2C VA: 0x7EDCA2C
	|-List.Enumerator<AnimatorClipInfo>.MoveNext
	|
	|-RVA: 0x7EDCE48 Offset: 0x7EDCE48 VA: 0x7EDCE48
	|-List.Enumerator<AnimatorClipInfoEx>.MoveNext
	|
	|-RVA: 0x7EDD8D8 Offset: 0x7EDD8D8 VA: 0x7EDD8D8
	|-List.Enumerator<BoneWeight>.MoveNext
	|
	|-RVA: 0x7EDF2D4 Offset: 0x7EDF2D4 VA: 0x7EDF2D4
	|-List.Enumerator<bool>.MoveNext
	|
	|-RVA: 0x7EDFBC8 Offset: 0x7EDFBC8 VA: 0x7EDFBC8
	|-List.Enumerator<Bounds>.MoveNext
	|
	|-RVA: 0x7EE08F4 Offset: 0x7EE08F4 VA: 0x7EE08F4
	|-List.Enumerator<byte>.MoveNext
	|
	|-RVA: 0x7EE12A8 Offset: 0x7EE12A8 VA: 0x7EE12A8
	|-List.Enumerator<char>.MoveNext
	|
	|-RVA: 0x7EE1B74 Offset: 0x7EE1B74 VA: 0x7EE1B74
	|-List.Enumerator<Color>.MoveNext
	|
	|-RVA: 0x7EE241C Offset: 0x7EE241C VA: 0x7EE241C
	|-List.Enumerator<Color32>.MoveNext
	|
	|-RVA: 0x7EE2DE0 Offset: 0x7EE2DE0 VA: 0x7EE2DE0
	|-List.Enumerator<CombineInstance>.MoveNext
	|
	|-RVA: 0x7EE3288 Offset: 0x7EE3288 VA: 0x7EE3288
	|-List.Enumerator<ConstraintSource>.MoveNext
	|
	|-RVA: 0x7EE4374 Offset: 0x7EE4374 VA: 0x7EE4374
	|-List.Enumerator<double>.MoveNext
	|
	|-RVA: 0x7EE4790 Offset: 0x7EE4790 VA: 0x7EE4790
	|-List.Enumerator<EntityInfo>.MoveNext
	|
	|-RVA: 0x7EE4BDC Offset: 0x7EE4BDC VA: 0x7EE4BDC
	|-List.Enumerator<FCoroutine>.MoveNext
	|
	|-RVA: 0x7EE5008 Offset: 0x7EE5008 VA: 0x7EE5008
	|-List.Enumerator<Frame>.MoveNext
	|
	|-RVA: 0x7EE5D94 Offset: 0x7EE5D94 VA: 0x7EE5D94
	|-List.Enumerator<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x7EE66E8 Offset: 0x7EE66E8 VA: 0x7EE66E8
	|-List.Enumerator<short>.MoveNext
	|
	|-RVA: 0x7EE738C Offset: 0x7EE738C VA: 0x7EE738C
	|-List.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EE8AB4 Offset: 0x7EE8AB4 VA: 0x7EE8AB4
	|-List.Enumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0x7EE9798 Offset: 0x7EE9798 VA: 0x7EE9798
	|-List.Enumerator<long>.MoveNext
	|
	|-RVA: 0x7EEA064 Offset: 0x7EEA064 VA: 0x7EEA064
	|-List.Enumerator<IntPtr>.MoveNext
	|
	|-RVA: 0x7EEA478 Offset: 0x7EEA478 VA: 0x7EEA478
	|-List.Enumerator<IntervalNode>.MoveNext
	|
	|-RVA: 0x7EEA894 Offset: 0x7EEA894 VA: 0x7EEA894
	|-List.Enumerator<IntervalTreeNode>.MoveNext
	|
	|-RVA: 0x7EEB3CC Offset: 0x7EEB3CC VA: 0x7EEB3CC
	|-List.Enumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0x7EEDA74 Offset: 0x7EEDA74 VA: 0x7EEDA74
	|-List.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7EEF278 Offset: 0x7EEF278 VA: 0x7EEF278
	|-List.Enumerator<Playable>.MoveNext
	|
	|-RVA: 0x7EEF694 Offset: 0x7EEF694 VA: 0x7EEF694
	|-List.Enumerator<PlayableBinding>.MoveNext
	|
	|-RVA: 0x7EEFAD4 Offset: 0x7EEFAD4 VA: 0x7EEFAD4
	|-List.Enumerator<PropertyMetadata>.MoveNext
	|
	|-RVA: 0x7EEFF28 Offset: 0x7EEFF28 VA: 0x7EEFF28
	|-List.Enumerator<PropertyMetadata>.MoveNext
	|
	|-RVA: 0x7EF0374 Offset: 0x7EF0374 VA: 0x7EF0374
	|-List.Enumerator<Quaternion>.MoveNext
	|
	|-RVA: 0x7EF0D50 Offset: 0x7EF0D50 VA: 0x7EF0D50
	|-List.Enumerator<RaycastHit>.MoveNext
	|
	|-RVA: 0x7EF11B8 Offset: 0x7EF11B8 VA: 0x7EF11B8
	|-List.Enumerator<RaycastHit2D>.MoveNext
	|
	|-RVA: 0x7EF1608 Offset: 0x7EF1608 VA: 0x7EF1608
	|-List.Enumerator<Rect>.MoveNext
	|
	|-RVA: 0x7EF2310 Offset: 0x7EF2310 VA: 0x7EF2310
	|-List.Enumerator<ResourceID>.MoveNext
	|
	|-RVA: 0x7EF2724 Offset: 0x7EF2724 VA: 0x7EF2724
	|-List.Enumerator<sbyte>.MoveNext
	|
	|-RVA: 0x7EF2B30 Offset: 0x7EF2B30 VA: 0x7EF2B30
	|-List.Enumerator<Scene>.MoveNext
	|
	|-RVA: 0x7EF37D4 Offset: 0x7EF37D4 VA: 0x7EF37D4
	|-List.Enumerator<float>.MoveNext
	|
	|-RVA: 0x7EF40D8 Offset: 0x7EF40D8 VA: 0x7EF40D8
	|-List.Enumerator<SphericalHarmonicsL2>.MoveNext
	|
	|-RVA: 0x7EF4590 Offset: 0x7EF4590 VA: 0x7EF4590
	|-List.Enumerator<SubMeshDescriptor>.MoveNext
	|
	|-RVA: 0x7EF4ED8 Offset: 0x7EF4ED8 VA: 0x7EF4ED8
	|-List.Enumerator<UGCBytecodeInstruction>.MoveNext
	|
	|-RVA: 0x7EF5334 Offset: 0x7EF5334 VA: 0x7EF5334
	|-List.Enumerator<UIVertex>.MoveNext
	|
	|-RVA: 0x7EF57DC Offset: 0x7EF57DC VA: 0x7EF57DC
	|-List.Enumerator<UInt128>.MoveNext
	|
	|-RVA: 0x7EF5FF4 Offset: 0x7EF5FF4 VA: 0x7EF5FF4
	|-List.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0x7EF7770 Offset: 0x7EF7770 VA: 0x7EF7770
	|-List.Enumerator<uint>.MoveNext
	|
	|-RVA: 0x7EF804C Offset: 0x7EF804C VA: 0x7EF804C
	|-List.Enumerator<UInt32Enum>.MoveNext
	|
	|-RVA: 0x7EF8860 Offset: 0x7EF8860 VA: 0x7EF8860
	|-List.Enumerator<ulong>.MoveNext
	|
	|-RVA: 0x7EF9AF0 Offset: 0x7EF9AF0 VA: 0x7EF9AF0
	|-List.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0x7EFA484 Offset: 0x7EFA484 VA: 0x7EFA484
	|-List.Enumerator<Vector2Int>.MoveNext
	|
	|-RVA: 0x7EFAD50 Offset: 0x7EFAD50 VA: 0x7EFAD50
	|-List.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7EFBF34 Offset: 0x7EFBF34 VA: 0x7EFBF34
	|-List.Enumerator<Vector4>.MoveNext
	|
	|-RVA: 0x7EFC900 Offset: 0x7EFC900 VA: 0x7EFC900
	|-List.Enumerator<VertexAttributeDescriptor>.MoveNext
	|
	|-RVA: 0x7F02494 Offset: 0x7F02494 VA: 0x7F02494
	|-List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x7F081A0 Offset: 0x7F081A0 VA: 0x7F081A0
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.MoveNext
	|
	|-RVA: 0x7F08CB4 Offset: 0x7F08CB4 VA: 0x7F08CB4
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.MoveNext
	|
	|-RVA: 0x7F09584 Offset: 0x7F09584 VA: 0x7F09584
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.MoveNext
	|
	|-RVA: 0x7F099A8 Offset: 0x7F099A8 VA: 0x7F099A8
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNext
	|
	|-RVA: 0x7F09DF8 Offset: 0x7F09DF8 VA: 0x7F09DF8
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.MoveNext
	|
	|-RVA: 0x7F0A21C Offset: 0x7F0A21C VA: 0x7F0A21C
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.MoveNext
	|
	|-RVA: 0x7F0A640 Offset: 0x7F0A640 VA: 0x7F0A640
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.MoveNext
	|
	|-RVA: 0x7F0AF64 Offset: 0x7F0AF64 VA: 0x7F0AF64
	|-List.Enumerator<LightmapStorage.RendererInfo>.MoveNext
	|
	|-RVA: 0x7F0B8DC Offset: 0x7F0B8DC VA: 0x7F0B8DC
	|-List.Enumerator<ParticleSystem.Particle>.MoveNext
	|
	|-RVA: 0x7F0C5A8 Offset: 0x7F0C5A8 VA: 0x7F0C5A8
	|-List.Enumerator<Player.MHCOMBHKKMK>.MoveNext
	|
	|-RVA: 0x7F0CA00 Offset: 0x7F0CA00 VA: 0x7F0CA00
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.MoveNext
	|
	|-RVA: 0x7F0CE0C Offset: 0x7F0CE0C VA: 0x7F0CE0C
	|-List.Enumerator<RegexCharClass.SingleRange>.MoveNext
	|
	|-RVA: 0x7F0DDF4 Offset: 0x7F0DDF4 VA: 0x7F0DDF4
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNext
	|
	|-RVA: 0x7F0E248 Offset: 0x7F0E248 VA: 0x7F0E248
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.MoveNext
	|
	|-RVA: 0x7F0F09C Offset: 0x7F0F09C VA: 0x7F0F09C
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.MoveNext
	|
	|-RVA: 0x7F109AC Offset: 0x7F109AC VA: 0x7F109AC
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.MoveNext
	|
	|-RVA: 0x7F10DE4 Offset: 0x7F10DE4 VA: 0x7F10DE4
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.MoveNext
	|
	|-RVA: 0x7F11200 Offset: 0x7F11200 VA: 0x7F11200
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.MoveNext
	|
	|-RVA: 0x7F11640 Offset: 0x7F11640 VA: 0x7F11640
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private bool MoveNextRare() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED23C4 Offset: 0x7ED23C4 VA: 0x7ED23C4
	|-List.Enumerator<ArraySegment<byte>>.MoveNextRare
	|
	|-RVA: 0x7ED2800 Offset: 0x7ED2800 VA: 0x7ED2800
	|-List.Enumerator<IntervalTree.Entry<object>>.MoveNextRare
	|
	|-RVA: 0x7ED2C48 Offset: 0x7ED2C48 VA: 0x7ED2C48
	|-List.Enumerator<KeyValuePair<Bounds, object>>.MoveNextRare
	|
	|-RVA: 0x7ED306C Offset: 0x7ED306C VA: 0x7ED306C
	|-List.Enumerator<KeyValuePair<byte, uint>>.MoveNextRare
	|
	|-RVA: 0x7ED349C Offset: 0x7ED349C VA: 0x7ED349C
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.MoveNextRare
	|
	|-RVA: 0x7ED38C0 Offset: 0x7ED38C0 VA: 0x7ED38C0
	|-List.Enumerator<KeyValuePair<int, bool>>.MoveNextRare
	|
	|-RVA: 0x7ED3CD4 Offset: 0x7ED3CD4 VA: 0x7ED3CD4
	|-List.Enumerator<KeyValuePair<int, short>>.MoveNextRare
	|
	|-RVA: 0x7ED40E8 Offset: 0x7ED40E8 VA: 0x7ED40E8
	|-List.Enumerator<KeyValuePair<int, int>>.MoveNextRare
	|
	|-RVA: 0x7ED450C Offset: 0x7ED450C VA: 0x7ED450C
	|-List.Enumerator<KeyValuePair<int, object>>.MoveNextRare
	|
	|-RVA: 0x7ED5300 Offset: 0x7ED5300 VA: 0x7ED5300
	|-List.Enumerator<KeyValuePair<int, uint>>.MoveNextRare
	|
	|-RVA: 0x7ED5724 Offset: 0x7ED5724 VA: 0x7ED5724
	|-List.Enumerator<KeyValuePair<long, object>>.MoveNextRare
	|
	|-RVA: 0x7ED6044 Offset: 0x7ED6044 VA: 0x7ED6044
	|-List.Enumerator<KeyValuePair<object, bool>>.MoveNextRare
	|
	|-RVA: 0x7ED6468 Offset: 0x7ED6468 VA: 0x7ED6468
	|-List.Enumerator<KeyValuePair<object, int>>.MoveNextRare
	|
	|-RVA: 0x7ED688C Offset: 0x7ED688C VA: 0x7ED688C
	|-List.Enumerator<KeyValuePair<object, long>>.MoveNextRare
	|
	|-RVA: 0x7ED6CB0 Offset: 0x7ED6CB0 VA: 0x7ED6CB0
	|-List.Enumerator<KeyValuePair<object, object>>.MoveNextRare
	|
	|-RVA: 0x7ED8250 Offset: 0x7ED8250 VA: 0x7ED8250
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.MoveNextRare
	|
	|-RVA: 0x7ED8B7C Offset: 0x7ED8B7C VA: 0x7ED8B7C
	|-List.Enumerator<KeyValuePair<float, object>>.MoveNextRare
	|
	|-RVA: 0x7ED8F90 Offset: 0x7ED8F90 VA: 0x7ED8F90
	|-List.Enumerator<KeyValuePair<uint, bool>>.MoveNextRare
	|
	|-RVA: 0x7EDA504 Offset: 0x7EDA504 VA: 0x7EDA504
	|-List.Enumerator<KeyValuePair<uint, int>>.MoveNextRare
	|
	|-RVA: 0x7EDA928 Offset: 0x7EDA928 VA: 0x7EDA928
	|-List.Enumerator<KeyValuePair<uint, object>>.MoveNextRare
	|
	|-RVA: 0x7EDBEB8 Offset: 0x7EDBEB8 VA: 0x7EDBEB8
	|-List.Enumerator<KeyValuePair<uint, uint>>.MoveNextRare
	|
	|-RVA: 0x7EDC2CC Offset: 0x7EDC2CC VA: 0x7EDC2CC
	|-List.Enumerator<KeyValuePair<Vector3, float>>.MoveNextRare
	|
	|-RVA: 0x7EDC708 Offset: 0x7EDC708 VA: 0x7EDC708
	|-List.Enumerator<ValueTuple<object, object, float>>.MoveNextRare
	|
	|-RVA: 0x7EDCB34 Offset: 0x7EDCB34 VA: 0x7EDCB34
	|-List.Enumerator<AnimatorClipInfo>.MoveNextRare
	|
	|-RVA: 0x7EDCF60 Offset: 0x7EDCF60 VA: 0x7EDCF60
	|-List.Enumerator<AnimatorClipInfoEx>.MoveNextRare
	|
	|-RVA: 0x7EDD9E4 Offset: 0x7EDD9E4 VA: 0x7EDD9E4
	|-List.Enumerator<BoneWeight>.MoveNextRare
	|
	|-RVA: 0x7EDF3DC Offset: 0x7EDF3DC VA: 0x7EDF3DC
	|-List.Enumerator<bool>.MoveNextRare
	|
	|-RVA: 0x7EDFCE0 Offset: 0x7EDFCE0 VA: 0x7EDFCE0
	|-List.Enumerator<Bounds>.MoveNextRare
	|
	|-RVA: 0x7EE09FC Offset: 0x7EE09FC VA: 0x7EE09FC
	|-List.Enumerator<byte>.MoveNextRare
	|
	|-RVA: 0x7EE13B0 Offset: 0x7EE13B0 VA: 0x7EE13B0
	|-List.Enumerator<char>.MoveNextRare
	|
	|-RVA: 0x7EE1C7C Offset: 0x7EE1C7C VA: 0x7EE1C7C
	|-List.Enumerator<Color>.MoveNextRare
	|
	|-RVA: 0x7EE2524 Offset: 0x7EE2524 VA: 0x7EE2524
	|-List.Enumerator<Color32>.MoveNextRare
	|
	|-RVA: 0x7EE2F04 Offset: 0x7EE2F04 VA: 0x7EE2F04
	|-List.Enumerator<CombineInstance>.MoveNextRare
	|
	|-RVA: 0x7EE33A0 Offset: 0x7EE33A0 VA: 0x7EE33A0
	|-List.Enumerator<ConstraintSource>.MoveNextRare
	|
	|-RVA: 0x7EE447C Offset: 0x7EE447C VA: 0x7EE447C
	|-List.Enumerator<double>.MoveNextRare
	|
	|-RVA: 0x7EE48B8 Offset: 0x7EE48B8 VA: 0x7EE48B8
	|-List.Enumerator<EntityInfo>.MoveNextRare
	|
	|-RVA: 0x7EE4CF4 Offset: 0x7EE4CF4 VA: 0x7EE4CF4
	|-List.Enumerator<FCoroutine>.MoveNextRare
	|
	|-RVA: 0x7EE5124 Offset: 0x7EE5124 VA: 0x7EE5124
	|-List.Enumerator<Frame>.MoveNextRare
	|
	|-RVA: 0x7EE5EAC Offset: 0x7EE5EAC VA: 0x7EE5EAC
	|-List.Enumerator<HMGPJFPFGNN>.MoveNextRare
	|
	|-RVA: 0x7EE67F0 Offset: 0x7EE67F0 VA: 0x7EE67F0
	|-List.Enumerator<short>.MoveNextRare
	|
	|-RVA: 0x7EE7494 Offset: 0x7EE7494 VA: 0x7EE7494
	|-List.Enumerator<int>.MoveNextRare
	|
	|-RVA: 0x7EE8BBC Offset: 0x7EE8BBC VA: 0x7EE8BBC
	|-List.Enumerator<Int32Enum>.MoveNextRare
	|
	|-RVA: 0x7EE98A0 Offset: 0x7EE98A0 VA: 0x7EE98A0
	|-List.Enumerator<long>.MoveNextRare
	|
	|-RVA: 0x7EEA16C Offset: 0x7EEA16C VA: 0x7EEA16C
	|-List.Enumerator<IntPtr>.MoveNextRare
	|
	|-RVA: 0x7EEA580 Offset: 0x7EEA580 VA: 0x7EEA580
	|-List.Enumerator<IntervalNode>.MoveNextRare
	|
	|-RVA: 0x7EEA9AC Offset: 0x7EEA9AC VA: 0x7EEA9AC
	|-List.Enumerator<IntervalTreeNode>.MoveNextRare
	|
	|-RVA: 0x7EEB4E4 Offset: 0x7EEB4E4 VA: 0x7EEB4E4
	|-List.Enumerator<Matrix4x4>.MoveNextRare
	|
	|-RVA: 0x7EEDB88 Offset: 0x7EEDB88 VA: 0x7EEDB88
	|-List.Enumerator<object>.MoveNextRare
	|
	|-RVA: 0x7EEF380 Offset: 0x7EEF380 VA: 0x7EEF380
	|-List.Enumerator<Playable>.MoveNextRare
	|
	|-RVA: 0x7EEF7B0 Offset: 0x7EEF7B0 VA: 0x7EEF7B0
	|-List.Enumerator<PlayableBinding>.MoveNextRare
	|
	|-RVA: 0x7EEFBFC Offset: 0x7EEFBFC VA: 0x7EEFBFC
	|-List.Enumerator<PropertyMetadata>.MoveNextRare
	|
	|-RVA: 0x7EF0050 Offset: 0x7EF0050 VA: 0x7EF0050
	|-List.Enumerator<PropertyMetadata>.MoveNextRare
	|
	|-RVA: 0x7EF047C Offset: 0x7EF047C VA: 0x7EF047C
	|-List.Enumerator<Quaternion>.MoveNextRare
	|
	|-RVA: 0x7EF0E74 Offset: 0x7EF0E74 VA: 0x7EF0E74
	|-List.Enumerator<RaycastHit>.MoveNextRare
	|
	|-RVA: 0x7EF12D4 Offset: 0x7EF12D4 VA: 0x7EF12D4
	|-List.Enumerator<RaycastHit2D>.MoveNextRare
	|
	|-RVA: 0x7EF1710 Offset: 0x7EF1710 VA: 0x7EF1710
	|-List.Enumerator<Rect>.MoveNextRare
	|
	|-RVA: 0x7EF2418 Offset: 0x7EF2418 VA: 0x7EF2418
	|-List.Enumerator<ResourceID>.MoveNextRare
	|
	|-RVA: 0x7EF282C Offset: 0x7EF282C VA: 0x7EF282C
	|-List.Enumerator<sbyte>.MoveNextRare
	|
	|-RVA: 0x7EF2C38 Offset: 0x7EF2C38 VA: 0x7EF2C38
	|-List.Enumerator<Scene>.MoveNextRare
	|
	|-RVA: 0x7EF38DC Offset: 0x7EF38DC VA: 0x7EF38DC
	|-List.Enumerator<float>.MoveNextRare
	|
	|-RVA: 0x7EF41FC Offset: 0x7EF41FC VA: 0x7EF41FC
	|-List.Enumerator<SphericalHarmonicsL2>.MoveNextRare
	|
	|-RVA: 0x7EF46AC Offset: 0x7EF46AC VA: 0x7EF46AC
	|-List.Enumerator<SubMeshDescriptor>.MoveNextRare
	|
	|-RVA: 0x7EF4FF0 Offset: 0x7EF4FF0 VA: 0x7EF4FF0
	|-List.Enumerator<UGCBytecodeInstruction>.MoveNextRare
	|
	|-RVA: 0x7EF5458 Offset: 0x7EF5458 VA: 0x7EF5458
	|-List.Enumerator<UIVertex>.MoveNextRare
	|
	|-RVA: 0x7EF58E4 Offset: 0x7EF58E4 VA: 0x7EF58E4
	|-List.Enumerator<UInt128>.MoveNextRare
	|
	|-RVA: 0x7EF60FC Offset: 0x7EF60FC VA: 0x7EF60FC
	|-List.Enumerator<ushort>.MoveNextRare
	|
	|-RVA: 0x7EF7878 Offset: 0x7EF7878 VA: 0x7EF7878
	|-List.Enumerator<uint>.MoveNextRare
	|
	|-RVA: 0x7EF8154 Offset: 0x7EF8154 VA: 0x7EF8154
	|-List.Enumerator<UInt32Enum>.MoveNextRare
	|
	|-RVA: 0x7EF8968 Offset: 0x7EF8968 VA: 0x7EF8968
	|-List.Enumerator<ulong>.MoveNextRare
	|
	|-RVA: 0x7EF9BF8 Offset: 0x7EF9BF8 VA: 0x7EF9BF8
	|-List.Enumerator<Vector2>.MoveNextRare
	|
	|-RVA: 0x7EFA58C Offset: 0x7EFA58C VA: 0x7EFA58C
	|-List.Enumerator<Vector2Int>.MoveNextRare
	|
	|-RVA: 0x7EFAE68 Offset: 0x7EFAE68 VA: 0x7EFAE68
	|-List.Enumerator<Vector3>.MoveNextRare
	|
	|-RVA: 0x7EFC03C Offset: 0x7EFC03C VA: 0x7EFC03C
	|-List.Enumerator<Vector4>.MoveNextRare
	|
	|-RVA: 0x7EFCA08 Offset: 0x7EFCA08 VA: 0x7EFCA08
	|-List.Enumerator<VertexAttributeDescriptor>.MoveNextRare
	|
	|-RVA: 0x7F028C0 Offset: 0x7F028C0 VA: 0x7F028C0
	|-List.Enumerator<__Il2CppFullySharedGenericType>.MoveNextRare
	|
	|-RVA: 0x7F082B8 Offset: 0x7F082B8 VA: 0x7F082B8
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.MoveNextRare
	|
	|-RVA: 0x7F08DFC Offset: 0x7F08DFC VA: 0x7F08DFC
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.MoveNextRare
	|
	|-RVA: 0x7F0968C Offset: 0x7F0968C VA: 0x7F0968C
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.MoveNextRare
	|
	|-RVA: 0x7F09AC4 Offset: 0x7F09AC4 VA: 0x7F09AC4
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.MoveNextRare
	|
	|-RVA: 0x7F09F10 Offset: 0x7F09F10 VA: 0x7F09F10
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.MoveNextRare
	|
	|-RVA: 0x7F0A334 Offset: 0x7F0A334 VA: 0x7F0A334
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.MoveNextRare
	|
	|-RVA: 0x7F0A748 Offset: 0x7F0A748 VA: 0x7F0A748
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.MoveNextRare
	|
	|-RVA: 0x7F0B080 Offset: 0x7F0B080 VA: 0x7F0B080
	|-List.Enumerator<LightmapStorage.RendererInfo>.MoveNextRare
	|
	|-RVA: 0x7F0BA04 Offset: 0x7F0BA04 VA: 0x7F0BA04
	|-List.Enumerator<ParticleSystem.Particle>.MoveNextRare
	|
	|-RVA: 0x7F0C6D4 Offset: 0x7F0C6D4 VA: 0x7F0C6D4
	|-List.Enumerator<Player.MHCOMBHKKMK>.MoveNextRare
	|
	|-RVA: 0x7F0CB08 Offset: 0x7F0CB08 VA: 0x7F0CB08
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.MoveNextRare
	|
	|-RVA: 0x7F0CF14 Offset: 0x7F0CF14 VA: 0x7F0CF14
	|-List.Enumerator<RegexCharClass.SingleRange>.MoveNextRare
	|
	|-RVA: 0x7F0DF1C Offset: 0x7F0DF1C VA: 0x7F0DF1C
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.MoveNextRare
	|
	|-RVA: 0x7F0E370 Offset: 0x7F0E370 VA: 0x7F0E370
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.MoveNextRare
	|
	|-RVA: 0x7F0F1A4 Offset: 0x7F0F1A4 VA: 0x7F0F1A4
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.MoveNextRare
	|
	|-RVA: 0x7F10AC8 Offset: 0x7F10AC8 VA: 0x7F10AC8
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.MoveNextRare
	|
	|-RVA: 0x7F10EEC Offset: 0x7F10EEC VA: 0x7F10EEC
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.MoveNextRare
	|
	|-RVA: 0x7F1131C Offset: 0x7F1131C VA: 0x7F1131C
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.MoveNextRare
	|
	|-RVA: 0x7F11768 Offset: 0x7F11768 VA: 0x7F11768
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.MoveNextRare
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED247C Offset: 0x7ED247C VA: 0x7ED247C
	|-List.Enumerator<ArraySegment<byte>>.get_Current
	|
	|-RVA: 0x7ED28C0 Offset: 0x7ED28C0 VA: 0x7ED28C0
	|-List.Enumerator<IntervalTree.Entry<object>>.get_Current
	|
	|-RVA: 0x7ED2D08 Offset: 0x7ED2D08 VA: 0x7ED2D08
	|-List.Enumerator<KeyValuePair<Bounds, object>>.get_Current
	|
	|-RVA: 0x7ED3124 Offset: 0x7ED3124 VA: 0x7ED3124
	|-List.Enumerator<KeyValuePair<byte, uint>>.get_Current
	|
	|-RVA: 0x7ED355C Offset: 0x7ED355C VA: 0x7ED355C
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.get_Current
	|
	|-RVA: 0x7ED3978 Offset: 0x7ED3978 VA: 0x7ED3978
	|-List.Enumerator<KeyValuePair<int, bool>>.get_Current
	|
	|-RVA: 0x7ED3D8C Offset: 0x7ED3D8C VA: 0x7ED3D8C
	|-List.Enumerator<KeyValuePair<int, short>>.get_Current
	|
	|-RVA: 0x7ED41A0 Offset: 0x7ED41A0 VA: 0x7ED41A0
	|-List.Enumerator<KeyValuePair<int, int>>.get_Current
	|
	|-RVA: 0x7ED45C4 Offset: 0x7ED45C4 VA: 0x7ED45C4
	|-List.Enumerator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0x7ED53B8 Offset: 0x7ED53B8 VA: 0x7ED53B8
	|-List.Enumerator<KeyValuePair<int, uint>>.get_Current
	|
	|-RVA: 0x7ED57DC Offset: 0x7ED57DC VA: 0x7ED57DC
	|-List.Enumerator<KeyValuePair<long, object>>.get_Current
	|
	|-RVA: 0x7ED60FC Offset: 0x7ED60FC VA: 0x7ED60FC
	|-List.Enumerator<KeyValuePair<object, bool>>.get_Current
	|
	|-RVA: 0x7ED6520 Offset: 0x7ED6520 VA: 0x7ED6520
	|-List.Enumerator<KeyValuePair<object, int>>.get_Current
	|
	|-RVA: 0x7ED6944 Offset: 0x7ED6944 VA: 0x7ED6944
	|-List.Enumerator<KeyValuePair<object, long>>.get_Current
	|
	|-RVA: 0x7ED6D68 Offset: 0x7ED6D68 VA: 0x7ED6D68
	|-List.Enumerator<KeyValuePair<object, object>>.get_Current
	|
	|-RVA: 0x7ED8308 Offset: 0x7ED8308 VA: 0x7ED8308
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.get_Current
	|
	|-RVA: 0x7ED8C34 Offset: 0x7ED8C34 VA: 0x7ED8C34
	|-List.Enumerator<KeyValuePair<float, object>>.get_Current
	|
	|-RVA: 0x7ED9048 Offset: 0x7ED9048 VA: 0x7ED9048
	|-List.Enumerator<KeyValuePair<uint, bool>>.get_Current
	|
	|-RVA: 0x7EDA5BC Offset: 0x7EDA5BC VA: 0x7EDA5BC
	|-List.Enumerator<KeyValuePair<uint, int>>.get_Current
	|
	|-RVA: 0x7EDA9E0 Offset: 0x7EDA9E0 VA: 0x7EDA9E0
	|-List.Enumerator<KeyValuePair<uint, object>>.get_Current
	|
	|-RVA: 0x7EDBF70 Offset: 0x7EDBF70 VA: 0x7EDBF70
	|-List.Enumerator<KeyValuePair<uint, uint>>.get_Current
	|
	|-RVA: 0x7EDC384 Offset: 0x7EDC384 VA: 0x7EDC384
	|-List.Enumerator<KeyValuePair<Vector3, float>>.get_Current
	|
	|-RVA: 0x7EDC7C8 Offset: 0x7EDC7C8 VA: 0x7EDC7C8
	|-List.Enumerator<ValueTuple<object, object, float>>.get_Current
	|
	|-RVA: 0x7EDCBEC Offset: 0x7EDCBEC VA: 0x7EDCBEC
	|-List.Enumerator<AnimatorClipInfo>.get_Current
	|
	|-RVA: 0x7EDD020 Offset: 0x7EDD020 VA: 0x7EDD020
	|-List.Enumerator<AnimatorClipInfoEx>.get_Current
	|
	|-RVA: 0x7EDDAA4 Offset: 0x7EDDAA4 VA: 0x7EDDAA4
	|-List.Enumerator<BoneWeight>.get_Current
	|
	|-RVA: 0x7EDF494 Offset: 0x7EDF494 VA: 0x7EDF494
	|-List.Enumerator<bool>.get_Current
	|
	|-RVA: 0x7EDFDA0 Offset: 0x7EDFDA0 VA: 0x7EDFDA0
	|-List.Enumerator<Bounds>.get_Current
	|
	|-RVA: 0x7EE0AB4 Offset: 0x7EE0AB4 VA: 0x7EE0AB4
	|-List.Enumerator<byte>.get_Current
	|
	|-RVA: 0x7EE1468 Offset: 0x7EE1468 VA: 0x7EE1468
	|-List.Enumerator<char>.get_Current
	|
	|-RVA: 0x7EE1D34 Offset: 0x7EE1D34 VA: 0x7EE1D34
	|-List.Enumerator<Color>.get_Current
	|
	|-RVA: 0x7EE25DC Offset: 0x7EE25DC VA: 0x7EE25DC
	|-List.Enumerator<Color32>.get_Current
	|
	|-RVA: 0x7EE2FDC Offset: 0x7EE2FDC VA: 0x7EE2FDC
	|-List.Enumerator<CombineInstance>.get_Current
	|
	|-RVA: 0x7EE3458 Offset: 0x7EE3458 VA: 0x7EE3458
	|-List.Enumerator<ConstraintSource>.get_Current
	|
	|-RVA: 0x7EE4534 Offset: 0x7EE4534 VA: 0x7EE4534
	|-List.Enumerator<double>.get_Current
	|
	|-RVA: 0x7EE4978 Offset: 0x7EE4978 VA: 0x7EE4978
	|-List.Enumerator<EntityInfo>.get_Current
	|
	|-RVA: 0x7EE4DAC Offset: 0x7EE4DAC VA: 0x7EE4DAC
	|-List.Enumerator<FCoroutine>.get_Current
	|
	|-RVA: 0x7EE51E4 Offset: 0x7EE51E4 VA: 0x7EE51E4
	|-List.Enumerator<Frame>.get_Current
	|
	|-RVA: 0x7EE5F6C Offset: 0x7EE5F6C VA: 0x7EE5F6C
	|-List.Enumerator<HMGPJFPFGNN>.get_Current
	|
	|-RVA: 0x7EE68A8 Offset: 0x7EE68A8 VA: 0x7EE68A8
	|-List.Enumerator<short>.get_Current
	|
	|-RVA: 0x7EE754C Offset: 0x7EE754C VA: 0x7EE754C
	|-List.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EE8C74 Offset: 0x7EE8C74 VA: 0x7EE8C74
	|-List.Enumerator<Int32Enum>.get_Current
	|
	|-RVA: 0x7EE9958 Offset: 0x7EE9958 VA: 0x7EE9958
	|-List.Enumerator<long>.get_Current
	|
	|-RVA: 0x7EEA224 Offset: 0x7EEA224 VA: 0x7EEA224
	|-List.Enumerator<IntPtr>.get_Current
	|
	|-RVA: 0x7EEA638 Offset: 0x7EEA638 VA: 0x7EEA638
	|-List.Enumerator<IntervalNode>.get_Current
	|
	|-RVA: 0x7EEAA6C Offset: 0x7EEAA6C VA: 0x7EEAA6C
	|-List.Enumerator<IntervalTreeNode>.get_Current
	|
	|-RVA: 0x7EEB5AC Offset: 0x7EEB5AC VA: 0x7EEB5AC
	|-List.Enumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0x7EEDC40 Offset: 0x7EEDC40 VA: 0x7EEDC40
	|-List.Enumerator<object>.get_Current
	|
	|-RVA: 0x7EEF438 Offset: 0x7EEF438 VA: 0x7EEF438
	|-List.Enumerator<Playable>.get_Current
	|
	|-RVA: 0x7EEF870 Offset: 0x7EEF870 VA: 0x7EEF870
	|-List.Enumerator<PlayableBinding>.get_Current
	|
	|-RVA: 0x7EEFCBC Offset: 0x7EEFCBC VA: 0x7EEFCBC
	|-List.Enumerator<PropertyMetadata>.get_Current
	|
	|-RVA: 0x7EF0110 Offset: 0x7EF0110 VA: 0x7EF0110
	|-List.Enumerator<PropertyMetadata>.get_Current
	|
	|-RVA: 0x7EF0534 Offset: 0x7EF0534 VA: 0x7EF0534
	|-List.Enumerator<Quaternion>.get_Current
	|
	|-RVA: 0x7EF0F3C Offset: 0x7EF0F3C VA: 0x7EF0F3C
	|-List.Enumerator<RaycastHit>.get_Current
	|
	|-RVA: 0x7EF139C Offset: 0x7EF139C VA: 0x7EF139C
	|-List.Enumerator<RaycastHit2D>.get_Current
	|
	|-RVA: 0x7EF17C8 Offset: 0x7EF17C8 VA: 0x7EF17C8
	|-List.Enumerator<Rect>.get_Current
	|
	|-RVA: 0x7EF24D0 Offset: 0x7EF24D0 VA: 0x7EF24D0
	|-List.Enumerator<ResourceID>.get_Current
	|
	|-RVA: 0x7EF28E4 Offset: 0x7EF28E4 VA: 0x7EF28E4
	|-List.Enumerator<sbyte>.get_Current
	|
	|-RVA: 0x7EF2CF0 Offset: 0x7EF2CF0 VA: 0x7EF2CF0
	|-List.Enumerator<Scene>.get_Current
	|
	|-RVA: 0x7EF3994 Offset: 0x7EF3994 VA: 0x7EF3994
	|-List.Enumerator<float>.get_Current
	|
	|-RVA: 0x7EF42D4 Offset: 0x7EF42D4 VA: 0x7EF42D4
	|-List.Enumerator<SphericalHarmonicsL2>.get_Current
	|
	|-RVA: 0x7EF4774 Offset: 0x7EF4774 VA: 0x7EF4774
	|-List.Enumerator<SubMeshDescriptor>.get_Current
	|
	|-RVA: 0x7EF50B0 Offset: 0x7EF50B0 VA: 0x7EF50B0
	|-List.Enumerator<UGCBytecodeInstruction>.get_Current
	|
	|-RVA: 0x7EF5530 Offset: 0x7EF5530 VA: 0x7EF5530
	|-List.Enumerator<UIVertex>.get_Current
	|
	|-RVA: 0x7EF599C Offset: 0x7EF599C VA: 0x7EF599C
	|-List.Enumerator<UInt128>.get_Current
	|
	|-RVA: 0x7EF61B4 Offset: 0x7EF61B4 VA: 0x7EF61B4
	|-List.Enumerator<ushort>.get_Current
	|
	|-RVA: 0x7EF7930 Offset: 0x7EF7930 VA: 0x7EF7930
	|-List.Enumerator<uint>.get_Current
	|
	|-RVA: 0x7EF820C Offset: 0x7EF820C VA: 0x7EF820C
	|-List.Enumerator<UInt32Enum>.get_Current
	|
	|-RVA: 0x7EF8A20 Offset: 0x7EF8A20 VA: 0x7EF8A20
	|-List.Enumerator<ulong>.get_Current
	|
	|-RVA: 0x7EF9CB0 Offset: 0x7EF9CB0 VA: 0x7EF9CB0
	|-List.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0x7EFA644 Offset: 0x7EFA644 VA: 0x7EFA644
	|-List.Enumerator<Vector2Int>.get_Current
	|
	|-RVA: 0x7EFAF28 Offset: 0x7EFAF28 VA: 0x7EFAF28
	|-List.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7EFC0F4 Offset: 0x7EFC0F4 VA: 0x7EFC0F4
	|-List.Enumerator<Vector4>.get_Current
	|
	|-RVA: 0x7EFCAC0 Offset: 0x7EFCAC0 VA: 0x7EFCAC0
	|-List.Enumerator<VertexAttributeDescriptor>.get_Current
	|
	|-RVA: 0x7F02B5C Offset: 0x7F02B5C VA: 0x7F02B5C
	|-List.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	|
	|-RVA: 0x7F08370 Offset: 0x7F08370 VA: 0x7F08370
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.get_Current
	|
	|-RVA: 0x7F08EFC Offset: 0x7F08EFC VA: 0x7F08EFC
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.get_Current
	|
	|-RVA: 0x7F09744 Offset: 0x7F09744 VA: 0x7F09744
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.get_Current
	|
	|-RVA: 0x7F09B8C Offset: 0x7F09B8C VA: 0x7F09B8C
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.get_Current
	|
	|-RVA: 0x7F09FC8 Offset: 0x7F09FC8 VA: 0x7F09FC8
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.get_Current
	|
	|-RVA: 0x7F0A3EC Offset: 0x7F0A3EC VA: 0x7F0A3EC
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.get_Current
	|
	|-RVA: 0x7F0A800 Offset: 0x7F0A800 VA: 0x7F0A800
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.get_Current
	|
	|-RVA: 0x7F0B140 Offset: 0x7F0B140 VA: 0x7F0B140
	|-List.Enumerator<LightmapStorage.RendererInfo>.get_Current
	|
	|-RVA: 0x7F0BAE4 Offset: 0x7F0BAE4 VA: 0x7F0BAE4
	|-List.Enumerator<ParticleSystem.Particle>.get_Current
	|
	|-RVA: 0x7F0C79C Offset: 0x7F0C79C VA: 0x7F0C79C
	|-List.Enumerator<Player.MHCOMBHKKMK>.get_Current
	|
	|-RVA: 0x7F0CBC0 Offset: 0x7F0CBC0 VA: 0x7F0CBC0
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.get_Current
	|
	|-RVA: 0x7F0CFCC Offset: 0x7F0CFCC VA: 0x7F0CFCC
	|-List.Enumerator<RegexCharClass.SingleRange>.get_Current
	|
	|-RVA: 0x7F0DFDC Offset: 0x7F0DFDC VA: 0x7F0DFDC
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.get_Current
	|
	|-RVA: 0x7F0E430 Offset: 0x7F0E430 VA: 0x7F0E430
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.get_Current
	|
	|-RVA: 0x7F0F25C Offset: 0x7F0F25C VA: 0x7F0F25C
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Current
	|
	|-RVA: 0x7F10B88 Offset: 0x7F10B88 VA: 0x7F10B88
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.get_Current
	|
	|-RVA: 0x7F10FA4 Offset: 0x7F10FA4 VA: 0x7F10FA4
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.get_Current
	|
	|-RVA: 0x7F113DC Offset: 0x7F113DC VA: 0x7F113DC
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.get_Current
	|
	|-RVA: 0x7F11828 Offset: 0x7F11828 VA: 0x7F11828
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED2494 Offset: 0x7ED2494 VA: 0x7ED2494
	|-List.Enumerator<ArraySegment<byte>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED28E8 Offset: 0x7ED28E8 VA: 0x7ED28E8
	|-List.Enumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED2D20 Offset: 0x7ED2D20 VA: 0x7ED2D20
	|-List.Enumerator<KeyValuePair<Bounds, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED3134 Offset: 0x7ED3134 VA: 0x7ED3134
	|-List.Enumerator<KeyValuePair<byte, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED3574 Offset: 0x7ED3574 VA: 0x7ED3574
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED3988 Offset: 0x7ED3988 VA: 0x7ED3988
	|-List.Enumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED3D9C Offset: 0x7ED3D9C VA: 0x7ED3D9C
	|-List.Enumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED41B0 Offset: 0x7ED41B0 VA: 0x7ED41B0
	|-List.Enumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED45DC Offset: 0x7ED45DC VA: 0x7ED45DC
	|-List.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED53C8 Offset: 0x7ED53C8 VA: 0x7ED53C8
	|-List.Enumerator<KeyValuePair<int, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED57F4 Offset: 0x7ED57F4 VA: 0x7ED57F4
	|-List.Enumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED6114 Offset: 0x7ED6114 VA: 0x7ED6114
	|-List.Enumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED6538 Offset: 0x7ED6538 VA: 0x7ED6538
	|-List.Enumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED695C Offset: 0x7ED695C VA: 0x7ED695C
	|-List.Enumerator<KeyValuePair<object, long>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED6D80 Offset: 0x7ED6D80 VA: 0x7ED6D80
	|-List.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED8320 Offset: 0x7ED8320 VA: 0x7ED8320
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED8C4C Offset: 0x7ED8C4C VA: 0x7ED8C4C
	|-List.Enumerator<KeyValuePair<float, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED9058 Offset: 0x7ED9058 VA: 0x7ED9058
	|-List.Enumerator<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDA5CC Offset: 0x7EDA5CC VA: 0x7EDA5CC
	|-List.Enumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDA9F8 Offset: 0x7EDA9F8 VA: 0x7EDA9F8
	|-List.Enumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDBF80 Offset: 0x7EDBF80 VA: 0x7EDBF80
	|-List.Enumerator<KeyValuePair<uint, uint>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDC39C Offset: 0x7EDC39C VA: 0x7EDC39C
	|-List.Enumerator<KeyValuePair<Vector3, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDC7F0 Offset: 0x7EDC7F0 VA: 0x7EDC7F0
	|-List.Enumerator<ValueTuple<object, object, float>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDCBFC Offset: 0x7EDCBFC VA: 0x7EDCBFC
	|-List.Enumerator<AnimatorClipInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDD040 Offset: 0x7EDD040 VA: 0x7EDD040
	|-List.Enumerator<AnimatorClipInfoEx>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDDABC Offset: 0x7EDDABC VA: 0x7EDDABC
	|-List.Enumerator<BoneWeight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDF4A4 Offset: 0x7EDF4A4 VA: 0x7EDF4A4
	|-List.Enumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDFDC8 Offset: 0x7EDFDC8 VA: 0x7EDFDC8
	|-List.Enumerator<Bounds>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE0AC4 Offset: 0x7EE0AC4 VA: 0x7EE0AC4
	|-List.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE1478 Offset: 0x7EE1478 VA: 0x7EE1478
	|-List.Enumerator<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE1D4C Offset: 0x7EE1D4C VA: 0x7EE1D4C
	|-List.Enumerator<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE25EC Offset: 0x7EE25EC VA: 0x7EE25EC
	|-List.Enumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE3024 Offset: 0x7EE3024 VA: 0x7EE3024
	|-List.Enumerator<CombineInstance>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE3470 Offset: 0x7EE3470 VA: 0x7EE3470
	|-List.Enumerator<ConstraintSource>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE4544 Offset: 0x7EE4544 VA: 0x7EE4544
	|-List.Enumerator<double>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE49A0 Offset: 0x7EE49A0 VA: 0x7EE49A0
	|-List.Enumerator<EntityInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE4DC4 Offset: 0x7EE4DC4 VA: 0x7EE4DC4
	|-List.Enumerator<FCoroutine>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE51FC Offset: 0x7EE51FC VA: 0x7EE51FC
	|-List.Enumerator<Frame>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE5F94 Offset: 0x7EE5F94 VA: 0x7EE5F94
	|-List.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE68B8 Offset: 0x7EE68B8 VA: 0x7EE68B8
	|-List.Enumerator<short>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE755C Offset: 0x7EE755C VA: 0x7EE755C
	|-List.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE8C84 Offset: 0x7EE8C84 VA: 0x7EE8C84
	|-List.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE9968 Offset: 0x7EE9968 VA: 0x7EE9968
	|-List.Enumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEA234 Offset: 0x7EEA234 VA: 0x7EEA234
	|-List.Enumerator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEA650 Offset: 0x7EEA650 VA: 0x7EEA650
	|-List.Enumerator<IntervalNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEAA94 Offset: 0x7EEAA94 VA: 0x7EEAA94
	|-List.Enumerator<IntervalTreeNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEB5D4 Offset: 0x7EEB5D4 VA: 0x7EEB5D4
	|-List.Enumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEDC50 Offset: 0x7EEDC50 VA: 0x7EEDC50
	|-List.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEF450 Offset: 0x7EEF450 VA: 0x7EEF450
	|-List.Enumerator<Playable>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEF888 Offset: 0x7EEF888 VA: 0x7EEF888
	|-List.Enumerator<PlayableBinding>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEFCE4 Offset: 0x7EEFCE4 VA: 0x7EEFCE4
	|-List.Enumerator<PropertyMetadata>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF0138 Offset: 0x7EF0138 VA: 0x7EF0138
	|-List.Enumerator<PropertyMetadata>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF054C Offset: 0x7EF054C VA: 0x7EF054C
	|-List.Enumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF0F64 Offset: 0x7EF0F64 VA: 0x7EF0F64
	|-List.Enumerator<RaycastHit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF13C4 Offset: 0x7EF13C4 VA: 0x7EF13C4
	|-List.Enumerator<RaycastHit2D>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF17E0 Offset: 0x7EF17E0 VA: 0x7EF17E0
	|-List.Enumerator<Rect>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF24E0 Offset: 0x7EF24E0 VA: 0x7EF24E0
	|-List.Enumerator<ResourceID>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF28F4 Offset: 0x7EF28F4 VA: 0x7EF28F4
	|-List.Enumerator<sbyte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF2D00 Offset: 0x7EF2D00 VA: 0x7EF2D00
	|-List.Enumerator<Scene>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF39A4 Offset: 0x7EF39A4 VA: 0x7EF39A4
	|-List.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF431C Offset: 0x7EF431C VA: 0x7EF431C
	|-List.Enumerator<SphericalHarmonicsL2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF479C Offset: 0x7EF479C VA: 0x7EF479C
	|-List.Enumerator<SubMeshDescriptor>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF50D8 Offset: 0x7EF50D8 VA: 0x7EF50D8
	|-List.Enumerator<UGCBytecodeInstruction>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF5578 Offset: 0x7EF5578 VA: 0x7EF5578
	|-List.Enumerator<UIVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF59B4 Offset: 0x7EF59B4 VA: 0x7EF59B4
	|-List.Enumerator<UInt128>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF61C4 Offset: 0x7EF61C4 VA: 0x7EF61C4
	|-List.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF7940 Offset: 0x7EF7940 VA: 0x7EF7940
	|-List.Enumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF821C Offset: 0x7EF821C VA: 0x7EF821C
	|-List.Enumerator<UInt32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF8A30 Offset: 0x7EF8A30 VA: 0x7EF8A30
	|-List.Enumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF9CC0 Offset: 0x7EF9CC0 VA: 0x7EF9CC0
	|-List.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFA654 Offset: 0x7EFA654 VA: 0x7EFA654
	|-List.Enumerator<Vector2Int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFAF40 Offset: 0x7EFAF40 VA: 0x7EFAF40
	|-List.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFC10C Offset: 0x7EFC10C VA: 0x7EFC10C
	|-List.Enumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFCAD8 Offset: 0x7EFCAD8 VA: 0x7EFCAD8
	|-List.Enumerator<VertexAttributeDescriptor>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F02D14 Offset: 0x7F02D14 VA: 0x7F02D14
	|-List.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F08388 Offset: 0x7F08388 VA: 0x7F08388
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F08F1C Offset: 0x7F08F1C VA: 0x7F08F1C
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0975C Offset: 0x7F0975C VA: 0x7F0975C
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F09BB4 Offset: 0x7F09BB4 VA: 0x7F09BB4
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F09FE0 Offset: 0x7F09FE0 VA: 0x7F09FE0
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0A404 Offset: 0x7F0A404 VA: 0x7F0A404
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0A810 Offset: 0x7F0A810 VA: 0x7F0A810
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0B158 Offset: 0x7F0B158 VA: 0x7F0B158
	|-List.Enumerator<LightmapStorage.RendererInfo>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0BB3C Offset: 0x7F0BB3C VA: 0x7F0BB3C
	|-List.Enumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0C7C4 Offset: 0x7F0C7C4 VA: 0x7F0C7C4
	|-List.Enumerator<Player.MHCOMBHKKMK>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0CBD0 Offset: 0x7F0CBD0 VA: 0x7F0CBD0
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0CFDC Offset: 0x7F0CFDC VA: 0x7F0CFDC
	|-List.Enumerator<RegexCharClass.SingleRange>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0E004 Offset: 0x7F0E004 VA: 0x7F0E004
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0E458 Offset: 0x7F0E458 VA: 0x7F0E458
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0F26C Offset: 0x7F0F26C VA: 0x7F0F26C
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F10BA0 Offset: 0x7F10BA0 VA: 0x7F10BA0
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F10FB4 Offset: 0x7F10FB4 VA: 0x7F10FB4
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F113F4 Offset: 0x7F113F4 VA: 0x7F113F4
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F11850 Offset: 0x7F11850 VA: 0x7F11850
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED25A8 Offset: 0x7ED25A8 VA: 0x7ED25A8
	|-List.Enumerator<ArraySegment<byte>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED29F4 Offset: 0x7ED29F4 VA: 0x7ED29F4
	|-List.Enumerator<IntervalTree.Entry<object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED2E34 Offset: 0x7ED2E34 VA: 0x7ED2E34
	|-List.Enumerator<KeyValuePair<Bounds, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED3250 Offset: 0x7ED3250 VA: 0x7ED3250
	|-List.Enumerator<KeyValuePair<byte, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED3688 Offset: 0x7ED3688 VA: 0x7ED3688
	|-List.Enumerator<KeyValuePair<HMGPJFPFGNN, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED3AA4 Offset: 0x7ED3AA4 VA: 0x7ED3AA4
	|-List.Enumerator<KeyValuePair<int, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED3EB8 Offset: 0x7ED3EB8 VA: 0x7ED3EB8
	|-List.Enumerator<KeyValuePair<int, short>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED42CC Offset: 0x7ED42CC VA: 0x7ED42CC
	|-List.Enumerator<KeyValuePair<int, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED46F0 Offset: 0x7ED46F0 VA: 0x7ED46F0
	|-List.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED54E4 Offset: 0x7ED54E4 VA: 0x7ED54E4
	|-List.Enumerator<KeyValuePair<int, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED5908 Offset: 0x7ED5908 VA: 0x7ED5908
	|-List.Enumerator<KeyValuePair<long, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED6228 Offset: 0x7ED6228 VA: 0x7ED6228
	|-List.Enumerator<KeyValuePair<object, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED664C Offset: 0x7ED664C VA: 0x7ED664C
	|-List.Enumerator<KeyValuePair<object, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED6A70 Offset: 0x7ED6A70 VA: 0x7ED6A70
	|-List.Enumerator<KeyValuePair<object, long>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED6E94 Offset: 0x7ED6E94 VA: 0x7ED6E94
	|-List.Enumerator<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED8434 Offset: 0x7ED8434 VA: 0x7ED8434
	|-List.Enumerator<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED8D60 Offset: 0x7ED8D60 VA: 0x7ED8D60
	|-List.Enumerator<KeyValuePair<float, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED9174 Offset: 0x7ED9174 VA: 0x7ED9174
	|-List.Enumerator<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDA6E8 Offset: 0x7EDA6E8 VA: 0x7EDA6E8
	|-List.Enumerator<KeyValuePair<uint, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDAB0C Offset: 0x7EDAB0C VA: 0x7EDAB0C
	|-List.Enumerator<KeyValuePair<uint, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDC09C Offset: 0x7EDC09C VA: 0x7EDC09C
	|-List.Enumerator<KeyValuePair<uint, uint>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDC4B0 Offset: 0x7EDC4B0 VA: 0x7EDC4B0
	|-List.Enumerator<KeyValuePair<Vector3, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDC8FC Offset: 0x7EDC8FC VA: 0x7EDC8FC
	|-List.Enumerator<ValueTuple<object, object, float>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDCD18 Offset: 0x7EDCD18 VA: 0x7EDCD18
	|-List.Enumerator<AnimatorClipInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDD14C Offset: 0x7EDD14C VA: 0x7EDD14C
	|-List.Enumerator<AnimatorClipInfoEx>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDDBD0 Offset: 0x7EDDBD0 VA: 0x7EDDBD0
	|-List.Enumerator<BoneWeight>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDF5C0 Offset: 0x7EDF5C0 VA: 0x7EDF5C0
	|-List.Enumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDFED4 Offset: 0x7EDFED4 VA: 0x7EDFED4
	|-List.Enumerator<Bounds>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE0BE0 Offset: 0x7EE0BE0 VA: 0x7EE0BE0
	|-List.Enumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE1594 Offset: 0x7EE1594 VA: 0x7EE1594
	|-List.Enumerator<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE1E60 Offset: 0x7EE1E60 VA: 0x7EE1E60
	|-List.Enumerator<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE2708 Offset: 0x7EE2708 VA: 0x7EE2708
	|-List.Enumerator<Color32>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE3140 Offset: 0x7EE3140 VA: 0x7EE3140
	|-List.Enumerator<CombineInstance>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE3584 Offset: 0x7EE3584 VA: 0x7EE3584
	|-List.Enumerator<ConstraintSource>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE4660 Offset: 0x7EE4660 VA: 0x7EE4660
	|-List.Enumerator<double>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE4AAC Offset: 0x7EE4AAC VA: 0x7EE4AAC
	|-List.Enumerator<EntityInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE4ED8 Offset: 0x7EE4ED8 VA: 0x7EE4ED8
	|-List.Enumerator<FCoroutine>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE5310 Offset: 0x7EE5310 VA: 0x7EE5310
	|-List.Enumerator<Frame>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE60A0 Offset: 0x7EE60A0 VA: 0x7EE60A0
	|-List.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE69D4 Offset: 0x7EE69D4 VA: 0x7EE69D4
	|-List.Enumerator<short>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE7678 Offset: 0x7EE7678 VA: 0x7EE7678
	|-List.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE8DA0 Offset: 0x7EE8DA0 VA: 0x7EE8DA0
	|-List.Enumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE9A84 Offset: 0x7EE9A84 VA: 0x7EE9A84
	|-List.Enumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEA350 Offset: 0x7EEA350 VA: 0x7EEA350
	|-List.Enumerator<IntPtr>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEA764 Offset: 0x7EEA764 VA: 0x7EEA764
	|-List.Enumerator<IntervalNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEABA0 Offset: 0x7EEABA0 VA: 0x7EEABA0
	|-List.Enumerator<IntervalTreeNode>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEB6E0 Offset: 0x7EEB6E0 VA: 0x7EEB6E0
	|-List.Enumerator<Matrix4x4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEDD98 Offset: 0x7EEDD98 VA: 0x7EEDD98
	|-List.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEF564 Offset: 0x7EEF564 VA: 0x7EEF564
	|-List.Enumerator<Playable>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEF99C Offset: 0x7EEF99C VA: 0x7EEF99C
	|-List.Enumerator<PlayableBinding>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEFDF0 Offset: 0x7EEFDF0 VA: 0x7EEFDF0
	|-List.Enumerator<PropertyMetadata>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF0244 Offset: 0x7EF0244 VA: 0x7EF0244
	|-List.Enumerator<PropertyMetadata>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF0660 Offset: 0x7EF0660 VA: 0x7EF0660
	|-List.Enumerator<Quaternion>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF1070 Offset: 0x7EF1070 VA: 0x7EF1070
	|-List.Enumerator<RaycastHit>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF14D0 Offset: 0x7EF14D0 VA: 0x7EF14D0
	|-List.Enumerator<RaycastHit2D>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF18F4 Offset: 0x7EF18F4 VA: 0x7EF18F4
	|-List.Enumerator<Rect>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF25FC Offset: 0x7EF25FC VA: 0x7EF25FC
	|-List.Enumerator<ResourceID>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF2A10 Offset: 0x7EF2A10 VA: 0x7EF2A10
	|-List.Enumerator<sbyte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF2E1C Offset: 0x7EF2E1C VA: 0x7EF2E1C
	|-List.Enumerator<Scene>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF3AC0 Offset: 0x7EF3AC0 VA: 0x7EF3AC0
	|-List.Enumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF4438 Offset: 0x7EF4438 VA: 0x7EF4438
	|-List.Enumerator<SphericalHarmonicsL2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF48A8 Offset: 0x7EF48A8 VA: 0x7EF48A8
	|-List.Enumerator<SubMeshDescriptor>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF51E4 Offset: 0x7EF51E4 VA: 0x7EF51E4
	|-List.Enumerator<UGCBytecodeInstruction>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF5694 Offset: 0x7EF5694 VA: 0x7EF5694
	|-List.Enumerator<UIVertex>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF5AC8 Offset: 0x7EF5AC8 VA: 0x7EF5AC8
	|-List.Enumerator<UInt128>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF62E0 Offset: 0x7EF62E0 VA: 0x7EF62E0
	|-List.Enumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF7A5C Offset: 0x7EF7A5C VA: 0x7EF7A5C
	|-List.Enumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF8338 Offset: 0x7EF8338 VA: 0x7EF8338
	|-List.Enumerator<UInt32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF8B4C Offset: 0x7EF8B4C VA: 0x7EF8B4C
	|-List.Enumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF9DD4 Offset: 0x7EF9DD4 VA: 0x7EF9DD4
	|-List.Enumerator<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFA770 Offset: 0x7EFA770 VA: 0x7EFA770
	|-List.Enumerator<Vector2Int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFB04C Offset: 0x7EFB04C VA: 0x7EFB04C
	|-List.Enumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFC220 Offset: 0x7EFC220 VA: 0x7EFC220
	|-List.Enumerator<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFCBEC Offset: 0x7EFCBEC VA: 0x7EFCBEC
	|-List.Enumerator<VertexAttributeDescriptor>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F02FEC Offset: 0x7F02FEC VA: 0x7F02FEC
	|-List.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0849C Offset: 0x7F0849C VA: 0x7F0849C
	|-List.Enumerator<AFDNBPBJHOH.GEIKFMLBKKG>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F09010 Offset: 0x7F09010 VA: 0x7F09010
	|-List.Enumerator<AdminAbuseChatHistoryFeed.RenderedRow>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F09870 Offset: 0x7F09870 VA: 0x7F09870
	|-List.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F09CC0 Offset: 0x7F09CC0 VA: 0x7F09CC0
	|-List.Enumerator<AnimationOutputWeightProcessor.WeightInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0A0F4 Offset: 0x7F0A0F4 VA: 0x7F0A0F4
	|-List.Enumerator<BeforeRenderHelper.OrderBlock>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0A518 Offset: 0x7F0A518 VA: 0x7F0A518
	|-List.Enumerator<EIMAALJNGEE.OGFAFDHKNNM>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0A92C Offset: 0x7F0A92C VA: 0x7F0A92C
	|-List.Enumerator<GrassSystem.GrassBufferInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0B26C Offset: 0x7F0B26C VA: 0x7F0B26C
	|-List.Enumerator<LightmapStorage.RendererInfo>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0BC64 Offset: 0x7F0BC64 VA: 0x7F0BC64
	|-List.Enumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0C8D0 Offset: 0x7F0C8D0 VA: 0x7F0C8D0
	|-List.Enumerator<Player.MHCOMBHKKMK>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0CCEC Offset: 0x7F0CCEC VA: 0x7F0CCEC
	|-List.Enumerator<PlayerAudioComponent.LACMABJNPLK>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0D0F8 Offset: 0x7F0D0F8 VA: 0x7F0D0F8
	|-List.Enumerator<RegexCharClass.SingleRange>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0E110 Offset: 0x7F0E110 VA: 0x7F0E110
	|-List.Enumerator<TimeNotificationBehaviour.NotificationEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0E564 Offset: 0x7F0E564 VA: 0x7F0E564
	|-List.Enumerator<UGCAssetProviderStore.IndexFileCandidate>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0F380 Offset: 0x7F0F380 VA: 0x7F0F380
	|-List.Enumerator<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F10CB4 Offset: 0x7F10CB4 VA: 0x7F10CB4
	|-List.Enumerator<UIInGameScene.ItemMarkOverlapEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F110D0 Offset: 0x7F110D0 VA: 0x7F110D0
	|-List.Enumerator<UIModelAdminAbuse.PlayerStateBuff>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F11508 Offset: 0x7F11508 VA: 0x7F11508
	|-List.Enumerator<UIPanel.NativeDrawCallRange>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F1195C Offset: 0x7F1195C VA: 0x7F1195C
	|-List.Enumerator<UnitySynchronizationContext.WorkRequest>.System.Collections.IEnumerator.Reset
	*/
}
