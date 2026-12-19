// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
internal class ArraySortHelper<T> // TypeDefIndex: 41394
{

	// Fields
	private static readonly ArraySortHelper<T> s_defaultArraySortHelper; // 0x0

	// Properties
	public static ArraySortHelper<T> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void Sort(T[] keys, int index, int length, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B824C0 Offset: 0x7B824C0 VA: 0x7B824C0
	|-ArraySortHelper<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x7B84404 Offset: 0x7B84404 VA: 0x7B84404
	|-ArraySortHelper<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x7B86518 Offset: 0x7B86518 VA: 0x7B86518
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x7B884D0 Offset: 0x7B884D0 VA: 0x7B884D0
	|-ArraySortHelper<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x7CCFC94 Offset: 0x7CCFC94 VA: 0x7CCFC94
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x7CD1C4C Offset: 0x7CD1C4C VA: 0x7CD1C4C
	|-ArraySortHelper<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x7CD3B74 Offset: 0x7CD3B74 VA: 0x7CD3B74
	|-ArraySortHelper<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x7CD5A9C Offset: 0x7CD5A9C VA: 0x7CD5A9C
	|-ArraySortHelper<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x7CD79C4 Offset: 0x7CD79C4 VA: 0x7CD79C4
	|-ArraySortHelper<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x7CD9914 Offset: 0x7CD9914 VA: 0x7CD9914
	|-ArraySortHelper<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x7CDB83C Offset: 0x7CDB83C VA: 0x7CDB83C
	|-ArraySortHelper<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x7CDD78C Offset: 0x7CDD78C VA: 0x7CDD78C
	|-ArraySortHelper<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x7CDF6D0 Offset: 0x7CDF6D0 VA: 0x7CDF6D0
	|-ArraySortHelper<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x7CE1614 Offset: 0x7CE1614 VA: 0x7CE1614
	|-ArraySortHelper<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x7CE3558 Offset: 0x7CE3558 VA: 0x7CE3558
	|-ArraySortHelper<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x7CE549C Offset: 0x7CE549C VA: 0x7CE549C
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x7CE73EC Offset: 0x7CE73EC VA: 0x7CE73EC
	|-ArraySortHelper<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x7CE933C Offset: 0x7CE933C VA: 0x7CE933C
	|-ArraySortHelper<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x7CEB264 Offset: 0x7CEB264 VA: 0x7CEB264
	|-ArraySortHelper<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x7CED18C Offset: 0x7CED18C VA: 0x7CED18C
	|-ArraySortHelper<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x7CEF0DC Offset: 0x7CEF0DC VA: 0x7CEF0DC
	|-ArraySortHelper<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x7CF1004 Offset: 0x7CF1004 VA: 0x7CF1004
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x7CF3080 Offset: 0x7CF3080 VA: 0x7CF3080
	|-ArraySortHelper<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x7CF5324 Offset: 0x7CF5324 VA: 0x7CF5324
	|-ArraySortHelper<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x7CF724C Offset: 0x7CF724C VA: 0x7CF724C
	|-ArraySortHelper<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x7CF9348 Offset: 0x7CF9348 VA: 0x7CF9348
	|-ArraySortHelper<BoneWeight>.Sort
	|
	|-RVA: 0x7CFB3B0 Offset: 0x7CFB3B0 VA: 0x7CFB3B0
	|-ArraySortHelper<bool>.Sort
	|
	|-RVA: 0x7CFD270 Offset: 0x7CFD270 VA: 0x7CFD270
	|-ArraySortHelper<Bounds>.Sort
	|
	|-RVA: 0x7CFF440 Offset: 0x7CFF440 VA: 0x7CFF440
	|-ArraySortHelper<byte>.Sort
	|
	|-RVA: 0x7D01348 Offset: 0x7D01348 VA: 0x7D01348
	|-ArraySortHelper<char>.Sort
	|
	|-RVA: 0x7D0321C Offset: 0x7D0321C VA: 0x7D0321C
	|-ArraySortHelper<Color>.Sort
	|
	|-RVA: 0x7D05298 Offset: 0x7D05298 VA: 0x7D05298
	|-ArraySortHelper<Color32>.Sort
	|
	|-RVA: 0x7D071B8 Offset: 0x7D071B8 VA: 0x7D071B8
	|-ArraySortHelper<CombineInstance>.Sort
	|
	|-RVA: 0x7D096AC Offset: 0x7D096AC VA: 0x7D096AC
	|-ArraySortHelper<ConstraintSource>.Sort
	|
	|-RVA: 0x7E6DD84 Offset: 0x7E6DD84 VA: 0x7E6DD84
	|-ArraySortHelper<double>.Sort
	|
	|-RVA: 0x7E6FC40 Offset: 0x7E6FC40 VA: 0x7E6FC40
	|-ArraySortHelper<EntityInfo>.Sort
	|
	|-RVA: 0x7E71D54 Offset: 0x7E71D54 VA: 0x7E71D54
	|-ArraySortHelper<FCoroutine>.Sort
	|
	|-RVA: 0x7E73C98 Offset: 0x7E73C98 VA: 0x7E73C98
	|-ArraySortHelper<Frame>.Sort
	|
	|-RVA: 0x7E75DD4 Offset: 0x7E75DD4 VA: 0x7E75DD4
	|-ArraySortHelper<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x7E77FA4 Offset: 0x7E77FA4 VA: 0x7E77FA4
	|-ArraySortHelper<short>.Sort
	|
	|-RVA: 0x7E79E78 Offset: 0x7E79E78 VA: 0x7E79E78
	|-ArraySortHelper<int>.Sort
	|
	|-RVA: 0x7E7BD4C Offset: 0x7E7BD4C VA: 0x7E7BD4C
	|-ArraySortHelper<Int32Enum>.Sort
	|
	|-RVA: 0x7E7DC20 Offset: 0x7E7DC20 VA: 0x7E7DC20
	|-ArraySortHelper<long>.Sort
	|
	|-RVA: 0x7E7FAF4 Offset: 0x7E7FAF4 VA: 0x7E7FAF4
	|-ArraySortHelper<IntPtr>.Sort
	|
	|-RVA: 0x7E81A1C Offset: 0x7E81A1C VA: 0x7E81A1C
	|-ArraySortHelper<IntervalNode>.Sort
	|
	|-RVA: 0x7E83A2C Offset: 0x7E83A2C VA: 0x7E83A2C
	|-ArraySortHelper<IntervalTreeNode>.Sort
	|
	|-RVA: 0x7E85BFC Offset: 0x7E85BFC VA: 0x7E85BFC
	|-ArraySortHelper<Matrix4x4>.Sort
	|
	|-RVA: 0x7E87DF4 Offset: 0x7E87DF4 VA: 0x7E87DF4
	|-ArraySortHelper<object>.Sort
	|
	|-RVA: 0x7E89E3C Offset: 0x7E89E3C VA: 0x7E89E3C
	|-ArraySortHelper<Playable>.Sort
	|
	|-RVA: 0x7E8BE4C Offset: 0x7E8BE4C VA: 0x7E8BE4C
	|-ArraySortHelper<PlayableBinding>.Sort
	|
	|-RVA: 0x7E8DF88 Offset: 0x7E8DF88 VA: 0x7E8DF88
	|-ArraySortHelper<PropertyMetadata>.Sort
	|
	|-RVA: 0x7E9022C Offset: 0x7E9022C VA: 0x7E9022C
	|-ArraySortHelper<PropertyMetadata>.Sort
	|
	|-RVA: 0x7E924D0 Offset: 0x7E924D0 VA: 0x7E924D0
	|-ArraySortHelper<Quaternion>.Sort
	|
	|-RVA: 0x7E9454C Offset: 0x7E9454C VA: 0x7E9454C
	|-ArraySortHelper<RaycastHit>.Sort
	|
	|-RVA: 0x7E9679C Offset: 0x7E9679C VA: 0x7E9679C
	|-ArraySortHelper<RaycastHit2D>.Sort
	|
	|-RVA: 0x7E9897C Offset: 0x7E9897C VA: 0x7E9897C
	|-ArraySortHelper<Rect>.Sort
	|
	|-RVA: 0x7E9A9F8 Offset: 0x7E9A9F8 VA: 0x7E9A9F8
	|-ArraySortHelper<ResourceID>.Sort
	|
	|-RVA: 0x7E9C8C0 Offset: 0x7E9C8C0 VA: 0x7E9C8C0
	|-ArraySortHelper<sbyte>.Sort
	|
	|-RVA: 0x7E9E7C8 Offset: 0x7E9E7C8 VA: 0x7E9E7C8
	|-ArraySortHelper<Scene>.Sort
	|
	|-RVA: 0x7EA0690 Offset: 0x7EA0690 VA: 0x7EA0690
	|-ArraySortHelper<float>.Sort
	|
	|-RVA: 0x7EA2574 Offset: 0x7EA2574 VA: 0x7EA2574
	|-ArraySortHelper<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x7EA4AE8 Offset: 0x7EA4AE8 VA: 0x7EA4AE8
	|-ArraySortHelper<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x7EA6CC8 Offset: 0x7EA6CC8 VA: 0x7EA6CC8
	|-ArraySortHelper<SubmeshInstruction>.Sort
	|
	|-RVA: 0x7EA8F7C Offset: 0x7EA8F7C VA: 0x7EA8F7C
	|-ArraySortHelper<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x7FE60B0 Offset: 0x7FE60B0 VA: 0x7FE60B0
	|-ArraySortHelper<UIVertex>.Sort
	|
	|-RVA: 0x7FE8624 Offset: 0x7FE8624 VA: 0x7FE8624
	|-ArraySortHelper<UInt128>.Sort
	|
	|-RVA: 0x7FEA5D8 Offset: 0x7FEA5D8 VA: 0x7FEA5D8
	|-ArraySortHelper<ushort>.Sort
	|
	|-RVA: 0x7FEC4AC Offset: 0x7FEC4AC VA: 0x7FEC4AC
	|-ArraySortHelper<uint>.Sort
	|
	|-RVA: 0x7FEE380 Offset: 0x7FEE380 VA: 0x7FEE380
	|-ArraySortHelper<UInt32Enum>.Sort
	|
	|-RVA: 0x7FF0254 Offset: 0x7FF0254 VA: 0x7FF0254
	|-ArraySortHelper<ulong>.Sort
	|
	|-RVA: 0x7FF2128 Offset: 0x7FF2128 VA: 0x7FF2128
	|-ArraySortHelper<Vector2>.Sort
	|
	|-RVA: 0x7FF4068 Offset: 0x7FF4068 VA: 0x7FF4068
	|-ArraySortHelper<Vector2Int>.Sort
	|
	|-RVA: 0x7FF5F90 Offset: 0x7FF5F90 VA: 0x7FF5F90
	|-ArraySortHelper<Vector3>.Sort
	|
	|-RVA: 0x7FF8054 Offset: 0x7FF8054 VA: 0x7FF8054
	|-ArraySortHelper<Vector4>.Sort
	|
	|-RVA: 0x7FFA0D0 Offset: 0x7FFA0D0 VA: 0x7FFA0D0
	|-ArraySortHelper<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x7FFC0E0 Offset: 0x7FFC0E0 VA: 0x7FFC0E0
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x7FFFCA8 Offset: 0x7FFFCA8 VA: 0x7FFFCA8
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x8001BF8 Offset: 0x8001BF8 VA: 0x8001BF8
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x8003F3C Offset: 0x8003F3C VA: 0x8003F3C
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x8005F4C Offset: 0x8005F4C VA: 0x8005F4C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x800812C Offset: 0x800812C VA: 0x800812C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x800A07C Offset: 0x800A07C VA: 0x800A07C
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x800BFC0 Offset: 0x800BFC0 VA: 0x800BFC0
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x800DEE8 Offset: 0x800DEE8 VA: 0x800DEE8
	|-ArraySortHelper<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x8010024 Offset: 0x8010024 VA: 0x8010024
	|-ArraySortHelper<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x80126B0 Offset: 0x80126B0 VA: 0x80126B0
	|-ArraySortHelper<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x8014964 Offset: 0x8014964 VA: 0x8014964
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x801682C Offset: 0x801682C VA: 0x801682C
	|-ArraySortHelper<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x801872C Offset: 0x801872C VA: 0x801872C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x801A840 Offset: 0x801A840 VA: 0x801A840
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x801CAE4 Offset: 0x801CAE4 VA: 0x801CAE4
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x801EA24 Offset: 0x801EA24 VA: 0x801EA24
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8020B60 Offset: 0x8020B60 VA: 0x8020B60
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x8022A88 Offset: 0x8022A88 VA: 0x8022A88
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x8193BEC Offset: 0x8193BEC VA: 0x8193BEC
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	public int BinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B827F8 Offset: 0x7B827F8 VA: 0x7B827F8
	|-ArraySortHelper<ArraySegment<byte>>.BinarySearch
	|
	|-RVA: 0x7B8473C Offset: 0x7B8473C VA: 0x7B8473C
	|-ArraySortHelper<IntervalTree.Entry<object>>.BinarySearch
	|
	|-RVA: 0x7B86850 Offset: 0x7B86850 VA: 0x7B86850
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.BinarySearch
	|
	|-RVA: 0x7B88808 Offset: 0x7B88808 VA: 0x7B88808
	|-ArraySortHelper<KeyValuePair<byte, uint>>.BinarySearch
	|
	|-RVA: 0x7CCFFCC Offset: 0x7CCFFCC VA: 0x7CCFFCC
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.BinarySearch
	|
	|-RVA: 0x7CD1F84 Offset: 0x7CD1F84 VA: 0x7CD1F84
	|-ArraySortHelper<KeyValuePair<int, bool>>.BinarySearch
	|
	|-RVA: 0x7CD3EAC Offset: 0x7CD3EAC VA: 0x7CD3EAC
	|-ArraySortHelper<KeyValuePair<int, short>>.BinarySearch
	|
	|-RVA: 0x7CD5DD4 Offset: 0x7CD5DD4 VA: 0x7CD5DD4
	|-ArraySortHelper<KeyValuePair<int, int>>.BinarySearch
	|
	|-RVA: 0x7CD7CFC Offset: 0x7CD7CFC VA: 0x7CD7CFC
	|-ArraySortHelper<KeyValuePair<int, object>>.BinarySearch
	|
	|-RVA: 0x7CD9C4C Offset: 0x7CD9C4C VA: 0x7CD9C4C
	|-ArraySortHelper<KeyValuePair<int, uint>>.BinarySearch
	|
	|-RVA: 0x7CDBB74 Offset: 0x7CDBB74 VA: 0x7CDBB74
	|-ArraySortHelper<KeyValuePair<long, object>>.BinarySearch
	|
	|-RVA: 0x7CDDAC4 Offset: 0x7CDDAC4 VA: 0x7CDDAC4
	|-ArraySortHelper<KeyValuePair<object, bool>>.BinarySearch
	|
	|-RVA: 0x7CDFA08 Offset: 0x7CDFA08 VA: 0x7CDFA08
	|-ArraySortHelper<KeyValuePair<object, int>>.BinarySearch
	|
	|-RVA: 0x7CE194C Offset: 0x7CE194C VA: 0x7CE194C
	|-ArraySortHelper<KeyValuePair<object, long>>.BinarySearch
	|
	|-RVA: 0x7CE3890 Offset: 0x7CE3890 VA: 0x7CE3890
	|-ArraySortHelper<KeyValuePair<object, object>>.BinarySearch
	|
	|-RVA: 0x7CE57D4 Offset: 0x7CE57D4 VA: 0x7CE57D4
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.BinarySearch
	|
	|-RVA: 0x7CE7724 Offset: 0x7CE7724 VA: 0x7CE7724
	|-ArraySortHelper<KeyValuePair<float, object>>.BinarySearch
	|
	|-RVA: 0x7CE9674 Offset: 0x7CE9674 VA: 0x7CE9674
	|-ArraySortHelper<KeyValuePair<uint, bool>>.BinarySearch
	|
	|-RVA: 0x7CEB59C Offset: 0x7CEB59C VA: 0x7CEB59C
	|-ArraySortHelper<KeyValuePair<uint, int>>.BinarySearch
	|
	|-RVA: 0x7CED4C4 Offset: 0x7CED4C4 VA: 0x7CED4C4
	|-ArraySortHelper<KeyValuePair<uint, object>>.BinarySearch
	|
	|-RVA: 0x7CEF414 Offset: 0x7CEF414 VA: 0x7CEF414
	|-ArraySortHelper<KeyValuePair<uint, uint>>.BinarySearch
	|
	|-RVA: 0x7CF133C Offset: 0x7CF133C VA: 0x7CF133C
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.BinarySearch
	|
	|-RVA: 0x7CF33B8 Offset: 0x7CF33B8 VA: 0x7CF33B8
	|-ArraySortHelper<ValueTuple<object, object, float>>.BinarySearch
	|
	|-RVA: 0x7CF565C Offset: 0x7CF565C VA: 0x7CF565C
	|-ArraySortHelper<AnimatorClipInfo>.BinarySearch
	|
	|-RVA: 0x7CF7584 Offset: 0x7CF7584 VA: 0x7CF7584
	|-ArraySortHelper<AnimatorClipInfoEx>.BinarySearch
	|
	|-RVA: 0x7CF9680 Offset: 0x7CF9680 VA: 0x7CF9680
	|-ArraySortHelper<BoneWeight>.BinarySearch
	|
	|-RVA: 0x7CFB6E8 Offset: 0x7CFB6E8 VA: 0x7CFB6E8
	|-ArraySortHelper<bool>.BinarySearch
	|
	|-RVA: 0x7CFD5A8 Offset: 0x7CFD5A8 VA: 0x7CFD5A8
	|-ArraySortHelper<Bounds>.BinarySearch
	|
	|-RVA: 0x7CFF778 Offset: 0x7CFF778 VA: 0x7CFF778
	|-ArraySortHelper<byte>.BinarySearch
	|
	|-RVA: 0x7D01680 Offset: 0x7D01680 VA: 0x7D01680
	|-ArraySortHelper<char>.BinarySearch
	|
	|-RVA: 0x7D03554 Offset: 0x7D03554 VA: 0x7D03554
	|-ArraySortHelper<Color>.BinarySearch
	|
	|-RVA: 0x7D055D0 Offset: 0x7D055D0 VA: 0x7D055D0
	|-ArraySortHelper<Color32>.BinarySearch
	|
	|-RVA: 0x7D074F0 Offset: 0x7D074F0 VA: 0x7D074F0
	|-ArraySortHelper<CombineInstance>.BinarySearch
	|
	|-RVA: 0x7D099E4 Offset: 0x7D099E4 VA: 0x7D099E4
	|-ArraySortHelper<ConstraintSource>.BinarySearch
	|
	|-RVA: 0x7E6E0BC Offset: 0x7E6E0BC VA: 0x7E6E0BC
	|-ArraySortHelper<double>.BinarySearch
	|
	|-RVA: 0x7E6FF78 Offset: 0x7E6FF78 VA: 0x7E6FF78
	|-ArraySortHelper<EntityInfo>.BinarySearch
	|
	|-RVA: 0x7E7208C Offset: 0x7E7208C VA: 0x7E7208C
	|-ArraySortHelper<FCoroutine>.BinarySearch
	|
	|-RVA: 0x7E73FD0 Offset: 0x7E73FD0 VA: 0x7E73FD0
	|-ArraySortHelper<Frame>.BinarySearch
	|
	|-RVA: 0x7E7610C Offset: 0x7E7610C VA: 0x7E7610C
	|-ArraySortHelper<HMGPJFPFGNN>.BinarySearch
	|
	|-RVA: 0x7E782DC Offset: 0x7E782DC VA: 0x7E782DC
	|-ArraySortHelper<short>.BinarySearch
	|
	|-RVA: 0x7E7A1B0 Offset: 0x7E7A1B0 VA: 0x7E7A1B0
	|-ArraySortHelper<int>.BinarySearch
	|
	|-RVA: 0x7E7C084 Offset: 0x7E7C084 VA: 0x7E7C084
	|-ArraySortHelper<Int32Enum>.BinarySearch
	|
	|-RVA: 0x7E7DF58 Offset: 0x7E7DF58 VA: 0x7E7DF58
	|-ArraySortHelper<long>.BinarySearch
	|
	|-RVA: 0x7E7FE2C Offset: 0x7E7FE2C VA: 0x7E7FE2C
	|-ArraySortHelper<IntPtr>.BinarySearch
	|
	|-RVA: 0x7E81D54 Offset: 0x7E81D54 VA: 0x7E81D54
	|-ArraySortHelper<IntervalNode>.BinarySearch
	|
	|-RVA: 0x7E83D64 Offset: 0x7E83D64 VA: 0x7E83D64
	|-ArraySortHelper<IntervalTreeNode>.BinarySearch
	|
	|-RVA: 0x7E85F34 Offset: 0x7E85F34 VA: 0x7E85F34
	|-ArraySortHelper<Matrix4x4>.BinarySearch
	|
	|-RVA: 0x7E8812C Offset: 0x7E8812C VA: 0x7E8812C
	|-ArraySortHelper<object>.BinarySearch
	|
	|-RVA: 0x7E8A174 Offset: 0x7E8A174 VA: 0x7E8A174
	|-ArraySortHelper<Playable>.BinarySearch
	|
	|-RVA: 0x7E8C184 Offset: 0x7E8C184 VA: 0x7E8C184
	|-ArraySortHelper<PlayableBinding>.BinarySearch
	|
	|-RVA: 0x7E8E2C0 Offset: 0x7E8E2C0 VA: 0x7E8E2C0
	|-ArraySortHelper<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x7E90564 Offset: 0x7E90564 VA: 0x7E90564
	|-ArraySortHelper<PropertyMetadata>.BinarySearch
	|
	|-RVA: 0x7E92808 Offset: 0x7E92808 VA: 0x7E92808
	|-ArraySortHelper<Quaternion>.BinarySearch
	|
	|-RVA: 0x7E94884 Offset: 0x7E94884 VA: 0x7E94884
	|-ArraySortHelper<RaycastHit>.BinarySearch
	|
	|-RVA: 0x7E96AD4 Offset: 0x7E96AD4 VA: 0x7E96AD4
	|-ArraySortHelper<RaycastHit2D>.BinarySearch
	|
	|-RVA: 0x7E98CB4 Offset: 0x7E98CB4 VA: 0x7E98CB4
	|-ArraySortHelper<Rect>.BinarySearch
	|
	|-RVA: 0x7E9AD30 Offset: 0x7E9AD30 VA: 0x7E9AD30
	|-ArraySortHelper<ResourceID>.BinarySearch
	|
	|-RVA: 0x7E9CBF8 Offset: 0x7E9CBF8 VA: 0x7E9CBF8
	|-ArraySortHelper<sbyte>.BinarySearch
	|
	|-RVA: 0x7E9EB00 Offset: 0x7E9EB00 VA: 0x7E9EB00
	|-ArraySortHelper<Scene>.BinarySearch
	|
	|-RVA: 0x7EA09C8 Offset: 0x7EA09C8 VA: 0x7EA09C8
	|-ArraySortHelper<float>.BinarySearch
	|
	|-RVA: 0x7EA28AC Offset: 0x7EA28AC VA: 0x7EA28AC
	|-ArraySortHelper<SphericalHarmonicsL2>.BinarySearch
	|
	|-RVA: 0x7EA4E20 Offset: 0x7EA4E20 VA: 0x7EA4E20
	|-ArraySortHelper<SubMeshDescriptor>.BinarySearch
	|
	|-RVA: 0x7EA7000 Offset: 0x7EA7000 VA: 0x7EA7000
	|-ArraySortHelper<SubmeshInstruction>.BinarySearch
	|
	|-RVA: 0x7EA92B4 Offset: 0x7EA92B4 VA: 0x7EA92B4
	|-ArraySortHelper<UGCBytecodeInstruction>.BinarySearch
	|
	|-RVA: 0x7FE63E8 Offset: 0x7FE63E8 VA: 0x7FE63E8
	|-ArraySortHelper<UIVertex>.BinarySearch
	|
	|-RVA: 0x7FE895C Offset: 0x7FE895C VA: 0x7FE895C
	|-ArraySortHelper<UInt128>.BinarySearch
	|
	|-RVA: 0x7FEA910 Offset: 0x7FEA910 VA: 0x7FEA910
	|-ArraySortHelper<ushort>.BinarySearch
	|
	|-RVA: 0x7FEC7E4 Offset: 0x7FEC7E4 VA: 0x7FEC7E4
	|-ArraySortHelper<uint>.BinarySearch
	|
	|-RVA: 0x7FEE6B8 Offset: 0x7FEE6B8 VA: 0x7FEE6B8
	|-ArraySortHelper<UInt32Enum>.BinarySearch
	|
	|-RVA: 0x7FF058C Offset: 0x7FF058C VA: 0x7FF058C
	|-ArraySortHelper<ulong>.BinarySearch
	|
	|-RVA: 0x7FF2460 Offset: 0x7FF2460 VA: 0x7FF2460
	|-ArraySortHelper<Vector2>.BinarySearch
	|
	|-RVA: 0x7FF43A0 Offset: 0x7FF43A0 VA: 0x7FF43A0
	|-ArraySortHelper<Vector2Int>.BinarySearch
	|
	|-RVA: 0x7FF62C8 Offset: 0x7FF62C8 VA: 0x7FF62C8
	|-ArraySortHelper<Vector3>.BinarySearch
	|
	|-RVA: 0x7FF838C Offset: 0x7FF838C VA: 0x7FF838C
	|-ArraySortHelper<Vector4>.BinarySearch
	|
	|-RVA: 0x7FFA408 Offset: 0x7FFA408 VA: 0x7FFA408
	|-ArraySortHelper<VertexAttributeDescriptor>.BinarySearch
	|
	|-RVA: 0x7FFC4A0 Offset: 0x7FFC4A0 VA: 0x7FFC4A0
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.BinarySearch
	|
	|-RVA: 0x7FFFFE0 Offset: 0x7FFFFE0 VA: 0x7FFFFE0
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.BinarySearch
	|
	|-RVA: 0x8001F30 Offset: 0x8001F30 VA: 0x8001F30
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.BinarySearch
	|
	|-RVA: 0x8004274 Offset: 0x8004274 VA: 0x8004274
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.BinarySearch
	|
	|-RVA: 0x8006284 Offset: 0x8006284 VA: 0x8006284
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.BinarySearch
	|
	|-RVA: 0x8008464 Offset: 0x8008464 VA: 0x8008464
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.BinarySearch
	|
	|-RVA: 0x800A3B4 Offset: 0x800A3B4 VA: 0x800A3B4
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.BinarySearch
	|
	|-RVA: 0x800C2F8 Offset: 0x800C2F8 VA: 0x800C2F8
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.BinarySearch
	|
	|-RVA: 0x800E220 Offset: 0x800E220 VA: 0x800E220
	|-ArraySortHelper<LightmapStorage.RendererInfo>.BinarySearch
	|
	|-RVA: 0x801035C Offset: 0x801035C VA: 0x801035C
	|-ArraySortHelper<ParticleSystem.Particle>.BinarySearch
	|
	|-RVA: 0x80129E8 Offset: 0x80129E8 VA: 0x80129E8
	|-ArraySortHelper<Player.MHCOMBHKKMK>.BinarySearch
	|
	|-RVA: 0x8014C9C Offset: 0x8014C9C VA: 0x8014C9C
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.BinarySearch
	|
	|-RVA: 0x8016B64 Offset: 0x8016B64 VA: 0x8016B64
	|-ArraySortHelper<RegexCharClass.SingleRange>.BinarySearch
	|
	|-RVA: 0x8018A64 Offset: 0x8018A64 VA: 0x8018A64
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.BinarySearch
	|
	|-RVA: 0x801AB78 Offset: 0x801AB78 VA: 0x801AB78
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.BinarySearch
	|
	|-RVA: 0x801CE1C Offset: 0x801CE1C VA: 0x801CE1C
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.BinarySearch
	|
	|-RVA: 0x801ED5C Offset: 0x801ED5C VA: 0x801ED5C
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.BinarySearch
	|
	|-RVA: 0x8020E98 Offset: 0x8020E98 VA: 0x8020E98
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.BinarySearch
	|
	|-RVA: 0x8022DC0 Offset: 0x8022DC0 VA: 0x8022DC0
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.BinarySearch
	|
	|-RVA: 0x8193F24 Offset: 0x8193F24 VA: 0x8193F24
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.BinarySearch
	*/

	// RVA: -1 Offset: -1
	internal static void Sort(T[] keys, int index, int length, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B829E8 Offset: 0x7B829E8 VA: 0x7B829E8
	|-ArraySortHelper<ArraySegment<byte>>.Sort
	|
	|-RVA: 0x7B84924 Offset: 0x7B84924 VA: 0x7B84924
	|-ArraySortHelper<IntervalTree.Entry<object>>.Sort
	|
	|-RVA: 0x7B86A50 Offset: 0x7B86A50 VA: 0x7B86A50
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.Sort
	|
	|-RVA: 0x7B889F0 Offset: 0x7B889F0 VA: 0x7B889F0
	|-ArraySortHelper<KeyValuePair<byte, uint>>.Sort
	|
	|-RVA: 0x7CD01CC Offset: 0x7CD01CC VA: 0x7CD01CC
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.Sort
	|
	|-RVA: 0x7CD216C Offset: 0x7CD216C VA: 0x7CD216C
	|-ArraySortHelper<KeyValuePair<int, bool>>.Sort
	|
	|-RVA: 0x7CD4094 Offset: 0x7CD4094 VA: 0x7CD4094
	|-ArraySortHelper<KeyValuePair<int, short>>.Sort
	|
	|-RVA: 0x7CD5FBC Offset: 0x7CD5FBC VA: 0x7CD5FBC
	|-ArraySortHelper<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x7CD7EEC Offset: 0x7CD7EEC VA: 0x7CD7EEC
	|-ArraySortHelper<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x7CD9E34 Offset: 0x7CD9E34 VA: 0x7CD9E34
	|-ArraySortHelper<KeyValuePair<int, uint>>.Sort
	|
	|-RVA: 0x7CDBD64 Offset: 0x7CDBD64 VA: 0x7CDBD64
	|-ArraySortHelper<KeyValuePair<long, object>>.Sort
	|
	|-RVA: 0x7CDDCB4 Offset: 0x7CDDCB4 VA: 0x7CDDCB4
	|-ArraySortHelper<KeyValuePair<object, bool>>.Sort
	|
	|-RVA: 0x7CDFBF8 Offset: 0x7CDFBF8 VA: 0x7CDFBF8
	|-ArraySortHelper<KeyValuePair<object, int>>.Sort
	|
	|-RVA: 0x7CE1B3C Offset: 0x7CE1B3C VA: 0x7CE1B3C
	|-ArraySortHelper<KeyValuePair<object, long>>.Sort
	|
	|-RVA: 0x7CE3A80 Offset: 0x7CE3A80 VA: 0x7CE3A80
	|-ArraySortHelper<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x7CE59C4 Offset: 0x7CE59C4 VA: 0x7CE59C4
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.Sort
	|
	|-RVA: 0x7CE7914 Offset: 0x7CE7914 VA: 0x7CE7914
	|-ArraySortHelper<KeyValuePair<float, object>>.Sort
	|
	|-RVA: 0x7CE985C Offset: 0x7CE985C VA: 0x7CE985C
	|-ArraySortHelper<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x7CEB784 Offset: 0x7CEB784 VA: 0x7CEB784
	|-ArraySortHelper<KeyValuePair<uint, int>>.Sort
	|
	|-RVA: 0x7CED6B4 Offset: 0x7CED6B4 VA: 0x7CED6B4
	|-ArraySortHelper<KeyValuePair<uint, object>>.Sort
	|
	|-RVA: 0x7CEF5FC Offset: 0x7CEF5FC VA: 0x7CEF5FC
	|-ArraySortHelper<KeyValuePair<uint, uint>>.Sort
	|
	|-RVA: 0x7CF1544 Offset: 0x7CF1544 VA: 0x7CF1544
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.Sort
	|
	|-RVA: 0x7CF35A0 Offset: 0x7CF35A0 VA: 0x7CF35A0
	|-ArraySortHelper<ValueTuple<object, object, float>>.Sort
	|
	|-RVA: 0x7CF5844 Offset: 0x7CF5844 VA: 0x7CF5844
	|-ArraySortHelper<AnimatorClipInfo>.Sort
	|
	|-RVA: 0x7CF7774 Offset: 0x7CF7774 VA: 0x7CF7774
	|-ArraySortHelper<AnimatorClipInfoEx>.Sort
	|
	|-RVA: 0x7CF9880 Offset: 0x7CF9880 VA: 0x7CF9880
	|-ArraySortHelper<BoneWeight>.Sort
	|
	|-RVA: 0x7CFB8D0 Offset: 0x7CFB8D0 VA: 0x7CFB8D0
	|-ArraySortHelper<bool>.Sort
	|
	|-RVA: 0x7CFD790 Offset: 0x7CFD790 VA: 0x7CFD790
	|-ArraySortHelper<Bounds>.Sort
	|
	|-RVA: 0x7CFF960 Offset: 0x7CFF960 VA: 0x7CFF960
	|-ArraySortHelper<byte>.Sort
	|
	|-RVA: 0x7D01868 Offset: 0x7D01868 VA: 0x7D01868
	|-ArraySortHelper<char>.Sort
	|
	|-RVA: 0x7D0375C Offset: 0x7D0375C VA: 0x7D0375C
	|-ArraySortHelper<Color>.Sort
	|
	|-RVA: 0x7D057B8 Offset: 0x7D057B8 VA: 0x7D057B8
	|-ArraySortHelper<Color32>.Sort
	|
	|-RVA: 0x7D07700 Offset: 0x7D07700 VA: 0x7D07700
	|-ArraySortHelper<CombineInstance>.Sort
	|
	|-RVA: 0x7D09BD4 Offset: 0x7D09BD4 VA: 0x7D09BD4
	|-ArraySortHelper<ConstraintSource>.Sort
	|
	|-RVA: 0x7E6E2A4 Offset: 0x7E6E2A4 VA: 0x7E6E2A4
	|-ArraySortHelper<double>.Sort
	|
	|-RVA: 0x7E70160 Offset: 0x7E70160 VA: 0x7E70160
	|-ArraySortHelper<EntityInfo>.Sort
	|
	|-RVA: 0x7E7227C Offset: 0x7E7227C VA: 0x7E7227C
	|-ArraySortHelper<FCoroutine>.Sort
	|
	|-RVA: 0x7E741D0 Offset: 0x7E741D0 VA: 0x7E741D0
	|-ArraySortHelper<Frame>.Sort
	|
	|-RVA: 0x7E762F4 Offset: 0x7E762F4 VA: 0x7E762F4
	|-ArraySortHelper<HMGPJFPFGNN>.Sort
	|
	|-RVA: 0x7E784C4 Offset: 0x7E784C4 VA: 0x7E784C4
	|-ArraySortHelper<short>.Sort
	|
	|-RVA: 0x7E7A398 Offset: 0x7E7A398 VA: 0x7E7A398
	|-ArraySortHelper<int>.Sort
	|
	|-RVA: 0x7E7C26C Offset: 0x7E7C26C VA: 0x7E7C26C
	|-ArraySortHelper<Int32Enum>.Sort
	|
	|-RVA: 0x7E7E140 Offset: 0x7E7E140 VA: 0x7E7E140
	|-ArraySortHelper<long>.Sort
	|
	|-RVA: 0x7E80014 Offset: 0x7E80014 VA: 0x7E80014
	|-ArraySortHelper<IntPtr>.Sort
	|
	|-RVA: 0x7E81F44 Offset: 0x7E81F44 VA: 0x7E81F44
	|-ArraySortHelper<IntervalNode>.Sort
	|
	|-RVA: 0x7E83F4C Offset: 0x7E83F4C VA: 0x7E83F4C
	|-ArraySortHelper<IntervalTreeNode>.Sort
	|
	|-RVA: 0x7E8611C Offset: 0x7E8611C VA: 0x7E8611C
	|-ArraySortHelper<Matrix4x4>.Sort
	|
	|-RVA: 0x7E88314 Offset: 0x7E88314 VA: 0x7E88314
	|-ArraySortHelper<object>.Sort
	|
	|-RVA: 0x7E8A364 Offset: 0x7E8A364 VA: 0x7E8A364
	|-ArraySortHelper<Playable>.Sort
	|
	|-RVA: 0x7E8C384 Offset: 0x7E8C384 VA: 0x7E8C384
	|-ArraySortHelper<PlayableBinding>.Sort
	|
	|-RVA: 0x7E8E4A8 Offset: 0x7E8E4A8 VA: 0x7E8E4A8
	|-ArraySortHelper<PropertyMetadata>.Sort
	|
	|-RVA: 0x7E9074C Offset: 0x7E9074C VA: 0x7E9074C
	|-ArraySortHelper<PropertyMetadata>.Sort
	|
	|-RVA: 0x7E92A10 Offset: 0x7E92A10 VA: 0x7E92A10
	|-ArraySortHelper<Quaternion>.Sort
	|
	|-RVA: 0x7E94A6C Offset: 0x7E94A6C VA: 0x7E94A6C
	|-ArraySortHelper<RaycastHit>.Sort
	|
	|-RVA: 0x7E96CBC Offset: 0x7E96CBC VA: 0x7E96CBC
	|-ArraySortHelper<RaycastHit2D>.Sort
	|
	|-RVA: 0x7E98EBC Offset: 0x7E98EBC VA: 0x7E98EBC
	|-ArraySortHelper<Rect>.Sort
	|
	|-RVA: 0x7E9AF18 Offset: 0x7E9AF18 VA: 0x7E9AF18
	|-ArraySortHelper<ResourceID>.Sort
	|
	|-RVA: 0x7E9CDE0 Offset: 0x7E9CDE0 VA: 0x7E9CDE0
	|-ArraySortHelper<sbyte>.Sort
	|
	|-RVA: 0x7E9ECE8 Offset: 0x7E9ECE8 VA: 0x7E9ECE8
	|-ArraySortHelper<Scene>.Sort
	|
	|-RVA: 0x7EA0BB0 Offset: 0x7EA0BB0 VA: 0x7EA0BB0
	|-ArraySortHelper<float>.Sort
	|
	|-RVA: 0x7EA2ABC Offset: 0x7EA2ABC VA: 0x7EA2ABC
	|-ArraySortHelper<SphericalHarmonicsL2>.Sort
	|
	|-RVA: 0x7EA5008 Offset: 0x7EA5008 VA: 0x7EA5008
	|-ArraySortHelper<SubMeshDescriptor>.Sort
	|
	|-RVA: 0x7EA71E8 Offset: 0x7EA71E8 VA: 0x7EA71E8
	|-ArraySortHelper<SubmeshInstruction>.Sort
	|
	|-RVA: 0x7EA949C Offset: 0x7EA949C VA: 0x7EA949C
	|-ArraySortHelper<UGCBytecodeInstruction>.Sort
	|
	|-RVA: 0x7FE65F8 Offset: 0x7FE65F8 VA: 0x7FE65F8
	|-ArraySortHelper<UIVertex>.Sort
	|
	|-RVA: 0x7FE8B4C Offset: 0x7FE8B4C VA: 0x7FE8B4C
	|-ArraySortHelper<UInt128>.Sort
	|
	|-RVA: 0x7FEAAF8 Offset: 0x7FEAAF8 VA: 0x7FEAAF8
	|-ArraySortHelper<ushort>.Sort
	|
	|-RVA: 0x7FEC9CC Offset: 0x7FEC9CC VA: 0x7FEC9CC
	|-ArraySortHelper<uint>.Sort
	|
	|-RVA: 0x7FEE8A0 Offset: 0x7FEE8A0 VA: 0x7FEE8A0
	|-ArraySortHelper<UInt32Enum>.Sort
	|
	|-RVA: 0x7FF0774 Offset: 0x7FF0774 VA: 0x7FF0774
	|-ArraySortHelper<ulong>.Sort
	|
	|-RVA: 0x7FF2650 Offset: 0x7FF2650 VA: 0x7FF2650
	|-ArraySortHelper<Vector2>.Sort
	|
	|-RVA: 0x7FF4588 Offset: 0x7FF4588 VA: 0x7FF4588
	|-ArraySortHelper<Vector2Int>.Sort
	|
	|-RVA: 0x7FF64C8 Offset: 0x7FF64C8 VA: 0x7FF64C8
	|-ArraySortHelper<Vector3>.Sort
	|
	|-RVA: 0x7FF8594 Offset: 0x7FF8594 VA: 0x7FF8594
	|-ArraySortHelper<Vector4>.Sort
	|
	|-RVA: 0x7FFA5F8 Offset: 0x7FFA5F8 VA: 0x7FFA5F8
	|-ArraySortHelper<VertexAttributeDescriptor>.Sort
	|
	|-RVA: 0x7FFC808 Offset: 0x7FFC808 VA: 0x7FFC808
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x80001D0 Offset: 0x80001D0 VA: 0x80001D0
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.Sort
	|
	|-RVA: 0x8002124 Offset: 0x8002124 VA: 0x8002124
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.Sort
	|
	|-RVA: 0x8004464 Offset: 0x8004464 VA: 0x8004464
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.Sort
	|
	|-RVA: 0x800646C Offset: 0x800646C VA: 0x800646C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Sort
	|
	|-RVA: 0x8008654 Offset: 0x8008654 VA: 0x8008654
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Sort
	|
	|-RVA: 0x800A5A4 Offset: 0x800A5A4 VA: 0x800A5A4
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.Sort
	|
	|-RVA: 0x800C4E0 Offset: 0x800C4E0 VA: 0x800C4E0
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.Sort
	|
	|-RVA: 0x800E420 Offset: 0x800E420 VA: 0x800E420
	|-ArraySortHelper<LightmapStorage.RendererInfo>.Sort
	|
	|-RVA: 0x801057C Offset: 0x801057C VA: 0x801057C
	|-ArraySortHelper<ParticleSystem.Particle>.Sort
	|
	|-RVA: 0x8012BD0 Offset: 0x8012BD0 VA: 0x8012BD0
	|-ArraySortHelper<Player.MHCOMBHKKMK>.Sort
	|
	|-RVA: 0x8014E84 Offset: 0x8014E84 VA: 0x8014E84
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.Sort
	|
	|-RVA: 0x8016D4C Offset: 0x8016D4C VA: 0x8016D4C
	|-ArraySortHelper<RegexCharClass.SingleRange>.Sort
	|
	|-RVA: 0x8018C4C Offset: 0x8018C4C VA: 0x8018C4C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Sort
	|
	|-RVA: 0x801AD60 Offset: 0x801AD60 VA: 0x801AD60
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.Sort
	|
	|-RVA: 0x801D00C Offset: 0x801D00C VA: 0x801D00C
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Sort
	|
	|-RVA: 0x801EF5C Offset: 0x801EF5C VA: 0x801EF5C
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.Sort
	|
	|-RVA: 0x8021080 Offset: 0x8021080 VA: 0x8021080
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.Sort
	|
	|-RVA: 0x8022FC0 Offset: 0x8022FC0 VA: 0x8022FC0
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.Sort
	|
	|-RVA: 0x819410C Offset: 0x819410C VA: 0x819410C
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Sort
	*/

	// RVA: -1 Offset: -1
	internal static int InternalBinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B82BCC Offset: 0x7B82BCC VA: 0x7B82BCC
	|-ArraySortHelper<ArraySegment<byte>>.InternalBinarySearch
	|
	|-RVA: 0x7B84B08 Offset: 0x7B84B08 VA: 0x7B84B08
	|-ArraySortHelper<IntervalTree.Entry<object>>.InternalBinarySearch
	|
	|-RVA: 0x7B86C34 Offset: 0x7B86C34 VA: 0x7B86C34
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.InternalBinarySearch
	|
	|-RVA: 0x7B88BD4 Offset: 0x7B88BD4 VA: 0x7B88BD4
	|-ArraySortHelper<KeyValuePair<byte, uint>>.InternalBinarySearch
	|
	|-RVA: 0x7CD03B0 Offset: 0x7CD03B0 VA: 0x7CD03B0
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CD2350 Offset: 0x7CD2350 VA: 0x7CD2350
	|-ArraySortHelper<KeyValuePair<int, bool>>.InternalBinarySearch
	|
	|-RVA: 0x7CD4278 Offset: 0x7CD4278 VA: 0x7CD4278
	|-ArraySortHelper<KeyValuePair<int, short>>.InternalBinarySearch
	|
	|-RVA: 0x7CD61A0 Offset: 0x7CD61A0 VA: 0x7CD61A0
	|-ArraySortHelper<KeyValuePair<int, int>>.InternalBinarySearch
	|
	|-RVA: 0x7CD80D0 Offset: 0x7CD80D0 VA: 0x7CD80D0
	|-ArraySortHelper<KeyValuePair<int, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CDA018 Offset: 0x7CDA018 VA: 0x7CDA018
	|-ArraySortHelper<KeyValuePair<int, uint>>.InternalBinarySearch
	|
	|-RVA: 0x7CDBF48 Offset: 0x7CDBF48 VA: 0x7CDBF48
	|-ArraySortHelper<KeyValuePair<long, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CDDE98 Offset: 0x7CDDE98 VA: 0x7CDDE98
	|-ArraySortHelper<KeyValuePair<object, bool>>.InternalBinarySearch
	|
	|-RVA: 0x7CDFDDC Offset: 0x7CDFDDC VA: 0x7CDFDDC
	|-ArraySortHelper<KeyValuePair<object, int>>.InternalBinarySearch
	|
	|-RVA: 0x7CE1D20 Offset: 0x7CE1D20 VA: 0x7CE1D20
	|-ArraySortHelper<KeyValuePair<object, long>>.InternalBinarySearch
	|
	|-RVA: 0x7CE3C64 Offset: 0x7CE3C64 VA: 0x7CE3C64
	|-ArraySortHelper<KeyValuePair<object, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CE5BA8 Offset: 0x7CE5BA8 VA: 0x7CE5BA8
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CE7AF8 Offset: 0x7CE7AF8 VA: 0x7CE7AF8
	|-ArraySortHelper<KeyValuePair<float, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CE9A40 Offset: 0x7CE9A40 VA: 0x7CE9A40
	|-ArraySortHelper<KeyValuePair<uint, bool>>.InternalBinarySearch
	|
	|-RVA: 0x7CEB968 Offset: 0x7CEB968 VA: 0x7CEB968
	|-ArraySortHelper<KeyValuePair<uint, int>>.InternalBinarySearch
	|
	|-RVA: 0x7CED898 Offset: 0x7CED898 VA: 0x7CED898
	|-ArraySortHelper<KeyValuePair<uint, object>>.InternalBinarySearch
	|
	|-RVA: 0x7CEF7E0 Offset: 0x7CEF7E0 VA: 0x7CEF7E0
	|-ArraySortHelper<KeyValuePair<uint, uint>>.InternalBinarySearch
	|
	|-RVA: 0x7CF1728 Offset: 0x7CF1728 VA: 0x7CF1728
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.InternalBinarySearch
	|
	|-RVA: 0x7CF3784 Offset: 0x7CF3784 VA: 0x7CF3784
	|-ArraySortHelper<ValueTuple<object, object, float>>.InternalBinarySearch
	|
	|-RVA: 0x7CF5A28 Offset: 0x7CF5A28 VA: 0x7CF5A28
	|-ArraySortHelper<AnimatorClipInfo>.InternalBinarySearch
	|
	|-RVA: 0x7CF7958 Offset: 0x7CF7958 VA: 0x7CF7958
	|-ArraySortHelper<AnimatorClipInfoEx>.InternalBinarySearch
	|
	|-RVA: 0x7CF9A64 Offset: 0x7CF9A64 VA: 0x7CF9A64
	|-ArraySortHelper<BoneWeight>.InternalBinarySearch
	|
	|-RVA: 0x7CFBAB4 Offset: 0x7CFBAB4 VA: 0x7CFBAB4
	|-ArraySortHelper<bool>.InternalBinarySearch
	|
	|-RVA: 0x7CFD974 Offset: 0x7CFD974 VA: 0x7CFD974
	|-ArraySortHelper<Bounds>.InternalBinarySearch
	|
	|-RVA: 0x7CFFB44 Offset: 0x7CFFB44 VA: 0x7CFFB44
	|-ArraySortHelper<byte>.InternalBinarySearch
	|
	|-RVA: 0x7D01A4C Offset: 0x7D01A4C VA: 0x7D01A4C
	|-ArraySortHelper<char>.InternalBinarySearch
	|
	|-RVA: 0x7D03940 Offset: 0x7D03940 VA: 0x7D03940
	|-ArraySortHelper<Color>.InternalBinarySearch
	|
	|-RVA: 0x7D0599C Offset: 0x7D0599C VA: 0x7D0599C
	|-ArraySortHelper<Color32>.InternalBinarySearch
	|
	|-RVA: 0x7D078E4 Offset: 0x7D078E4 VA: 0x7D078E4
	|-ArraySortHelper<CombineInstance>.InternalBinarySearch
	|
	|-RVA: 0x7D09DB8 Offset: 0x7D09DB8 VA: 0x7D09DB8
	|-ArraySortHelper<ConstraintSource>.InternalBinarySearch
	|
	|-RVA: 0x7E6E488 Offset: 0x7E6E488 VA: 0x7E6E488
	|-ArraySortHelper<double>.InternalBinarySearch
	|
	|-RVA: 0x7E70344 Offset: 0x7E70344 VA: 0x7E70344
	|-ArraySortHelper<EntityInfo>.InternalBinarySearch
	|
	|-RVA: 0x7E72460 Offset: 0x7E72460 VA: 0x7E72460
	|-ArraySortHelper<FCoroutine>.InternalBinarySearch
	|
	|-RVA: 0x7E743B4 Offset: 0x7E743B4 VA: 0x7E743B4
	|-ArraySortHelper<Frame>.InternalBinarySearch
	|
	|-RVA: 0x7E764D8 Offset: 0x7E764D8 VA: 0x7E764D8
	|-ArraySortHelper<HMGPJFPFGNN>.InternalBinarySearch
	|
	|-RVA: 0x7E786A8 Offset: 0x7E786A8 VA: 0x7E786A8
	|-ArraySortHelper<short>.InternalBinarySearch
	|
	|-RVA: 0x7E7A57C Offset: 0x7E7A57C VA: 0x7E7A57C
	|-ArraySortHelper<int>.InternalBinarySearch
	|
	|-RVA: 0x7E7C450 Offset: 0x7E7C450 VA: 0x7E7C450
	|-ArraySortHelper<Int32Enum>.InternalBinarySearch
	|
	|-RVA: 0x7E7E324 Offset: 0x7E7E324 VA: 0x7E7E324
	|-ArraySortHelper<long>.InternalBinarySearch
	|
	|-RVA: 0x7E801F8 Offset: 0x7E801F8 VA: 0x7E801F8
	|-ArraySortHelper<IntPtr>.InternalBinarySearch
	|
	|-RVA: 0x7E82128 Offset: 0x7E82128 VA: 0x7E82128
	|-ArraySortHelper<IntervalNode>.InternalBinarySearch
	|
	|-RVA: 0x7E84130 Offset: 0x7E84130 VA: 0x7E84130
	|-ArraySortHelper<IntervalTreeNode>.InternalBinarySearch
	|
	|-RVA: 0x7E86300 Offset: 0x7E86300 VA: 0x7E86300
	|-ArraySortHelper<Matrix4x4>.InternalBinarySearch
	|
	|-RVA: 0x7E884F8 Offset: 0x7E884F8 VA: 0x7E884F8
	|-ArraySortHelper<object>.InternalBinarySearch
	|
	|-RVA: 0x7E8A548 Offset: 0x7E8A548 VA: 0x7E8A548
	|-ArraySortHelper<Playable>.InternalBinarySearch
	|
	|-RVA: 0x7E8C568 Offset: 0x7E8C568 VA: 0x7E8C568
	|-ArraySortHelper<PlayableBinding>.InternalBinarySearch
	|
	|-RVA: 0x7E8E68C Offset: 0x7E8E68C VA: 0x7E8E68C
	|-ArraySortHelper<PropertyMetadata>.InternalBinarySearch
	|
	|-RVA: 0x7E90930 Offset: 0x7E90930 VA: 0x7E90930
	|-ArraySortHelper<PropertyMetadata>.InternalBinarySearch
	|
	|-RVA: 0x7E92BF4 Offset: 0x7E92BF4 VA: 0x7E92BF4
	|-ArraySortHelper<Quaternion>.InternalBinarySearch
	|
	|-RVA: 0x7E94C50 Offset: 0x7E94C50 VA: 0x7E94C50
	|-ArraySortHelper<RaycastHit>.InternalBinarySearch
	|
	|-RVA: 0x7E96EA0 Offset: 0x7E96EA0 VA: 0x7E96EA0
	|-ArraySortHelper<RaycastHit2D>.InternalBinarySearch
	|
	|-RVA: 0x7E990A0 Offset: 0x7E990A0 VA: 0x7E990A0
	|-ArraySortHelper<Rect>.InternalBinarySearch
	|
	|-RVA: 0x7E9B0FC Offset: 0x7E9B0FC VA: 0x7E9B0FC
	|-ArraySortHelper<ResourceID>.InternalBinarySearch
	|
	|-RVA: 0x7E9CFC4 Offset: 0x7E9CFC4 VA: 0x7E9CFC4
	|-ArraySortHelper<sbyte>.InternalBinarySearch
	|
	|-RVA: 0x7E9EECC Offset: 0x7E9EECC VA: 0x7E9EECC
	|-ArraySortHelper<Scene>.InternalBinarySearch
	|
	|-RVA: 0x7EA0D94 Offset: 0x7EA0D94 VA: 0x7EA0D94
	|-ArraySortHelper<float>.InternalBinarySearch
	|
	|-RVA: 0x7EA2CA0 Offset: 0x7EA2CA0 VA: 0x7EA2CA0
	|-ArraySortHelper<SphericalHarmonicsL2>.InternalBinarySearch
	|
	|-RVA: 0x7EA51EC Offset: 0x7EA51EC VA: 0x7EA51EC
	|-ArraySortHelper<SubMeshDescriptor>.InternalBinarySearch
	|
	|-RVA: 0x7EA73CC Offset: 0x7EA73CC VA: 0x7EA73CC
	|-ArraySortHelper<SubmeshInstruction>.InternalBinarySearch
	|
	|-RVA: 0x7EA9680 Offset: 0x7EA9680 VA: 0x7EA9680
	|-ArraySortHelper<UGCBytecodeInstruction>.InternalBinarySearch
	|
	|-RVA: 0x7FE67DC Offset: 0x7FE67DC VA: 0x7FE67DC
	|-ArraySortHelper<UIVertex>.InternalBinarySearch
	|
	|-RVA: 0x7FE8D30 Offset: 0x7FE8D30 VA: 0x7FE8D30
	|-ArraySortHelper<UInt128>.InternalBinarySearch
	|
	|-RVA: 0x7FEACDC Offset: 0x7FEACDC VA: 0x7FEACDC
	|-ArraySortHelper<ushort>.InternalBinarySearch
	|
	|-RVA: 0x7FECBB0 Offset: 0x7FECBB0 VA: 0x7FECBB0
	|-ArraySortHelper<uint>.InternalBinarySearch
	|
	|-RVA: 0x7FEEA84 Offset: 0x7FEEA84 VA: 0x7FEEA84
	|-ArraySortHelper<UInt32Enum>.InternalBinarySearch
	|
	|-RVA: 0x7FF0958 Offset: 0x7FF0958 VA: 0x7FF0958
	|-ArraySortHelper<ulong>.InternalBinarySearch
	|
	|-RVA: 0x7FF2834 Offset: 0x7FF2834 VA: 0x7FF2834
	|-ArraySortHelper<Vector2>.InternalBinarySearch
	|
	|-RVA: 0x7FF476C Offset: 0x7FF476C VA: 0x7FF476C
	|-ArraySortHelper<Vector2Int>.InternalBinarySearch
	|
	|-RVA: 0x7FF66AC Offset: 0x7FF66AC VA: 0x7FF66AC
	|-ArraySortHelper<Vector3>.InternalBinarySearch
	|
	|-RVA: 0x7FF8778 Offset: 0x7FF8778 VA: 0x7FF8778
	|-ArraySortHelper<Vector4>.InternalBinarySearch
	|
	|-RVA: 0x7FFA7DC Offset: 0x7FFA7DC VA: 0x7FFA7DC
	|-ArraySortHelper<VertexAttributeDescriptor>.InternalBinarySearch
	|
	|-RVA: 0x7FFCA1C Offset: 0x7FFCA1C VA: 0x7FFCA1C
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.InternalBinarySearch
	|
	|-RVA: 0x80003B4 Offset: 0x80003B4 VA: 0x80003B4
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.InternalBinarySearch
	|
	|-RVA: 0x8002308 Offset: 0x8002308 VA: 0x8002308
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.InternalBinarySearch
	|
	|-RVA: 0x8004648 Offset: 0x8004648 VA: 0x8004648
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.InternalBinarySearch
	|
	|-RVA: 0x8006650 Offset: 0x8006650 VA: 0x8006650
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.InternalBinarySearch
	|
	|-RVA: 0x8008838 Offset: 0x8008838 VA: 0x8008838
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.InternalBinarySearch
	|
	|-RVA: 0x800A788 Offset: 0x800A788 VA: 0x800A788
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.InternalBinarySearch
	|
	|-RVA: 0x800C6C4 Offset: 0x800C6C4 VA: 0x800C6C4
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.InternalBinarySearch
	|
	|-RVA: 0x800E604 Offset: 0x800E604 VA: 0x800E604
	|-ArraySortHelper<LightmapStorage.RendererInfo>.InternalBinarySearch
	|
	|-RVA: 0x8010760 Offset: 0x8010760 VA: 0x8010760
	|-ArraySortHelper<ParticleSystem.Particle>.InternalBinarySearch
	|
	|-RVA: 0x8012DB4 Offset: 0x8012DB4 VA: 0x8012DB4
	|-ArraySortHelper<Player.MHCOMBHKKMK>.InternalBinarySearch
	|
	|-RVA: 0x8015068 Offset: 0x8015068 VA: 0x8015068
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.InternalBinarySearch
	|
	|-RVA: 0x8016F30 Offset: 0x8016F30 VA: 0x8016F30
	|-ArraySortHelper<RegexCharClass.SingleRange>.InternalBinarySearch
	|
	|-RVA: 0x8018E30 Offset: 0x8018E30 VA: 0x8018E30
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.InternalBinarySearch
	|
	|-RVA: 0x801AF44 Offset: 0x801AF44 VA: 0x801AF44
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.InternalBinarySearch
	|
	|-RVA: 0x801D1F0 Offset: 0x801D1F0 VA: 0x801D1F0
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.InternalBinarySearch
	|
	|-RVA: 0x801F140 Offset: 0x801F140 VA: 0x801F140
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.InternalBinarySearch
	|
	|-RVA: 0x8021264 Offset: 0x8021264 VA: 0x8021264
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.InternalBinarySearch
	|
	|-RVA: 0x80231A4 Offset: 0x80231A4 VA: 0x80231A4
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.InternalBinarySearch
	|
	|-RVA: 0x81942F0 Offset: 0x81942F0 VA: 0x81942F0
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.InternalBinarySearch
	*/

	// RVA: -1 Offset: -1
	private static void SwapIfGreater(T[] keys, Comparison<T> comparer, int a, int b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B82D88 Offset: 0x7B82D88 VA: 0x7B82D88
	|-ArraySortHelper<ArraySegment<byte>>.SwapIfGreater
	|
	|-RVA: 0x7B84D08 Offset: 0x7B84D08 VA: 0x7B84D08
	|-ArraySortHelper<IntervalTree.Entry<object>>.SwapIfGreater
	|
	|-RVA: 0x7B86E04 Offset: 0x7B86E04 VA: 0x7B86E04
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.SwapIfGreater
	|
	|-RVA: 0x7B88DA0 Offset: 0x7B88DA0 VA: 0x7B88DA0
	|-ArraySortHelper<KeyValuePair<byte, uint>>.SwapIfGreater
	|
	|-RVA: 0x7CD0580 Offset: 0x7CD0580 VA: 0x7CD0580
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.SwapIfGreater
	|
	|-RVA: 0x7CD251C Offset: 0x7CD251C VA: 0x7CD251C
	|-ArraySortHelper<KeyValuePair<int, bool>>.SwapIfGreater
	|
	|-RVA: 0x7CD4444 Offset: 0x7CD4444 VA: 0x7CD4444
	|-ArraySortHelper<KeyValuePair<int, short>>.SwapIfGreater
	|
	|-RVA: 0x7CD636C Offset: 0x7CD636C VA: 0x7CD636C
	|-ArraySortHelper<KeyValuePair<int, int>>.SwapIfGreater
	|
	|-RVA: 0x7CD828C Offset: 0x7CD828C VA: 0x7CD828C
	|-ArraySortHelper<KeyValuePair<int, object>>.SwapIfGreater
	|
	|-RVA: 0x7CDA1E4 Offset: 0x7CDA1E4 VA: 0x7CDA1E4
	|-ArraySortHelper<KeyValuePair<int, uint>>.SwapIfGreater
	|
	|-RVA: 0x7CDC104 Offset: 0x7CDC104 VA: 0x7CDC104
	|-ArraySortHelper<KeyValuePair<long, object>>.SwapIfGreater
	|
	|-RVA: 0x7CDE054 Offset: 0x7CDE054 VA: 0x7CDE054
	|-ArraySortHelper<KeyValuePair<object, bool>>.SwapIfGreater
	|
	|-RVA: 0x7CDFF98 Offset: 0x7CDFF98 VA: 0x7CDFF98
	|-ArraySortHelper<KeyValuePair<object, int>>.SwapIfGreater
	|
	|-RVA: 0x7CE1EDC Offset: 0x7CE1EDC VA: 0x7CE1EDC
	|-ArraySortHelper<KeyValuePair<object, long>>.SwapIfGreater
	|
	|-RVA: 0x7CE3E20 Offset: 0x7CE3E20 VA: 0x7CE3E20
	|-ArraySortHelper<KeyValuePair<object, object>>.SwapIfGreater
	|
	|-RVA: 0x7CE5D64 Offset: 0x7CE5D64 VA: 0x7CE5D64
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.SwapIfGreater
	|
	|-RVA: 0x7CE7CB4 Offset: 0x7CE7CB4 VA: 0x7CE7CB4
	|-ArraySortHelper<KeyValuePair<float, object>>.SwapIfGreater
	|
	|-RVA: 0x7CE9C0C Offset: 0x7CE9C0C VA: 0x7CE9C0C
	|-ArraySortHelper<KeyValuePair<uint, bool>>.SwapIfGreater
	|
	|-RVA: 0x7CEBB34 Offset: 0x7CEBB34 VA: 0x7CEBB34
	|-ArraySortHelper<KeyValuePair<uint, int>>.SwapIfGreater
	|
	|-RVA: 0x7CEDA54 Offset: 0x7CEDA54 VA: 0x7CEDA54
	|-ArraySortHelper<KeyValuePair<uint, object>>.SwapIfGreater
	|
	|-RVA: 0x7CEF9AC Offset: 0x7CEF9AC VA: 0x7CEF9AC
	|-ArraySortHelper<KeyValuePair<uint, uint>>.SwapIfGreater
	|
	|-RVA: 0x7CF191C Offset: 0x7CF191C VA: 0x7CF191C
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.SwapIfGreater
	|
	|-RVA: 0x7CF3984 Offset: 0x7CF3984 VA: 0x7CF3984
	|-ArraySortHelper<ValueTuple<object, object, float>>.SwapIfGreater
	|
	|-RVA: 0x7CF5BF4 Offset: 0x7CF5BF4 VA: 0x7CF5BF4
	|-ArraySortHelper<AnimatorClipInfo>.SwapIfGreater
	|
	|-RVA: 0x7CF7B28 Offset: 0x7CF7B28 VA: 0x7CF7B28
	|-ArraySortHelper<AnimatorClipInfoEx>.SwapIfGreater
	|
	|-RVA: 0x7CF9C34 Offset: 0x7CF9C34 VA: 0x7CF9C34
	|-ArraySortHelper<BoneWeight>.SwapIfGreater
	|
	|-RVA: 0x7CFBC80 Offset: 0x7CFBC80 VA: 0x7CFBC80
	|-ArraySortHelper<bool>.SwapIfGreater
	|
	|-RVA: 0x7CFDB74 Offset: 0x7CFDB74 VA: 0x7CFDB74
	|-ArraySortHelper<Bounds>.SwapIfGreater
	|
	|-RVA: 0x7CFFD10 Offset: 0x7CFFD10 VA: 0x7CFFD10
	|-ArraySortHelper<byte>.SwapIfGreater
	|
	|-RVA: 0x7D01C18 Offset: 0x7D01C18 VA: 0x7D01C18
	|-ArraySortHelper<char>.SwapIfGreater
	|
	|-RVA: 0x7D03B34 Offset: 0x7D03B34 VA: 0x7D03B34
	|-ArraySortHelper<Color>.SwapIfGreater
	|
	|-RVA: 0x7D05B68 Offset: 0x7D05B68 VA: 0x7D05B68
	|-ArraySortHelper<Color32>.SwapIfGreater
	|
	|-RVA: 0x7D07B44 Offset: 0x7D07B44 VA: 0x7D07B44
	|-ArraySortHelper<CombineInstance>.SwapIfGreater
	|
	|-RVA: 0x7D09F74 Offset: 0x7D09F74 VA: 0x7D09F74
	|-ArraySortHelper<ConstraintSource>.SwapIfGreater
	|
	|-RVA: 0x7E6E650 Offset: 0x7E6E650 VA: 0x7E6E650
	|-ArraySortHelper<double>.SwapIfGreater
	|
	|-RVA: 0x7E70544 Offset: 0x7E70544 VA: 0x7E70544
	|-ArraySortHelper<EntityInfo>.SwapIfGreater
	|
	|-RVA: 0x7E7261C Offset: 0x7E7261C VA: 0x7E7261C
	|-ArraySortHelper<FCoroutine>.SwapIfGreater
	|
	|-RVA: 0x7E74584 Offset: 0x7E74584 VA: 0x7E74584
	|-ArraySortHelper<Frame>.SwapIfGreater
	|
	|-RVA: 0x7E766D8 Offset: 0x7E766D8 VA: 0x7E766D8
	|-ArraySortHelper<HMGPJFPFGNN>.SwapIfGreater
	|
	|-RVA: 0x7E78874 Offset: 0x7E78874 VA: 0x7E78874
	|-ArraySortHelper<short>.SwapIfGreater
	|
	|-RVA: 0x7E7A748 Offset: 0x7E7A748 VA: 0x7E7A748
	|-ArraySortHelper<int>.SwapIfGreater
	|
	|-RVA: 0x7E7C61C Offset: 0x7E7C61C VA: 0x7E7C61C
	|-ArraySortHelper<Int32Enum>.SwapIfGreater
	|
	|-RVA: 0x7E7E4F0 Offset: 0x7E7E4F0 VA: 0x7E7E4F0
	|-ArraySortHelper<long>.SwapIfGreater
	|
	|-RVA: 0x7E803C4 Offset: 0x7E803C4 VA: 0x7E803C4
	|-ArraySortHelper<IntPtr>.SwapIfGreater
	|
	|-RVA: 0x7E822E4 Offset: 0x7E822E4 VA: 0x7E822E4
	|-ArraySortHelper<IntervalNode>.SwapIfGreater
	|
	|-RVA: 0x7E84330 Offset: 0x7E84330 VA: 0x7E84330
	|-ArraySortHelper<IntervalTreeNode>.SwapIfGreater
	|
	|-RVA: 0x7E86500 Offset: 0x7E86500 VA: 0x7E86500
	|-ArraySortHelper<Matrix4x4>.SwapIfGreater
	|
	|-RVA: 0x7E886C4 Offset: 0x7E886C4 VA: 0x7E886C4
	|-ArraySortHelper<object>.SwapIfGreater
	|
	|-RVA: 0x7E8A704 Offset: 0x7E8A704 VA: 0x7E8A704
	|-ArraySortHelper<Playable>.SwapIfGreater
	|
	|-RVA: 0x7E8C738 Offset: 0x7E8C738 VA: 0x7E8C738
	|-ArraySortHelper<PlayableBinding>.SwapIfGreater
	|
	|-RVA: 0x7E8E88C Offset: 0x7E8E88C VA: 0x7E8E88C
	|-ArraySortHelper<PropertyMetadata>.SwapIfGreater
	|
	|-RVA: 0x7E90B30 Offset: 0x7E90B30 VA: 0x7E90B30
	|-ArraySortHelper<PropertyMetadata>.SwapIfGreater
	|
	|-RVA: 0x7E92DE8 Offset: 0x7E92DE8 VA: 0x7E92DE8
	|-ArraySortHelper<Quaternion>.SwapIfGreater
	|
	|-RVA: 0x7E94E58 Offset: 0x7E94E58 VA: 0x7E94E58
	|-ArraySortHelper<RaycastHit>.SwapIfGreater
	|
	|-RVA: 0x7E970A0 Offset: 0x7E970A0 VA: 0x7E970A0
	|-ArraySortHelper<RaycastHit2D>.SwapIfGreater
	|
	|-RVA: 0x7E99294 Offset: 0x7E99294 VA: 0x7E99294
	|-ArraySortHelper<Rect>.SwapIfGreater
	|
	|-RVA: 0x7E9B2C8 Offset: 0x7E9B2C8 VA: 0x7E9B2C8
	|-ArraySortHelper<ResourceID>.SwapIfGreater
	|
	|-RVA: 0x7E9D190 Offset: 0x7E9D190 VA: 0x7E9D190
	|-ArraySortHelper<sbyte>.SwapIfGreater
	|
	|-RVA: 0x7E9F098 Offset: 0x7E9F098 VA: 0x7E9F098
	|-ArraySortHelper<Scene>.SwapIfGreater
	|
	|-RVA: 0x7EA0F5C Offset: 0x7EA0F5C VA: 0x7EA0F5C
	|-ArraySortHelper<float>.SwapIfGreater
	|
	|-RVA: 0x7EA2F14 Offset: 0x7EA2F14 VA: 0x7EA2F14
	|-ArraySortHelper<SphericalHarmonicsL2>.SwapIfGreater
	|
	|-RVA: 0x7EA53EC Offset: 0x7EA53EC VA: 0x7EA53EC
	|-ArraySortHelper<SubMeshDescriptor>.SwapIfGreater
	|
	|-RVA: 0x7EA75CC Offset: 0x7EA75CC VA: 0x7EA75CC
	|-ArraySortHelper<SubmeshInstruction>.SwapIfGreater
	|
	|-RVA: 0x7EA9880 Offset: 0x7EA9880 VA: 0x7EA9880
	|-ArraySortHelper<UGCBytecodeInstruction>.SwapIfGreater
	|
	|-RVA: 0x7FE6A50 Offset: 0x7FE6A50 VA: 0x7FE6A50
	|-ArraySortHelper<UIVertex>.SwapIfGreater
	|
	|-RVA: 0x7FE8EEC Offset: 0x7FE8EEC VA: 0x7FE8EEC
	|-ArraySortHelper<UInt128>.SwapIfGreater
	|
	|-RVA: 0x7FEAEA8 Offset: 0x7FEAEA8 VA: 0x7FEAEA8
	|-ArraySortHelper<ushort>.SwapIfGreater
	|
	|-RVA: 0x7FECD7C Offset: 0x7FECD7C VA: 0x7FECD7C
	|-ArraySortHelper<uint>.SwapIfGreater
	|
	|-RVA: 0x7FEEC50 Offset: 0x7FEEC50 VA: 0x7FEEC50
	|-ArraySortHelper<UInt32Enum>.SwapIfGreater
	|
	|-RVA: 0x7FF0B24 Offset: 0x7FF0B24 VA: 0x7FF0B24
	|-ArraySortHelper<ulong>.SwapIfGreater
	|
	|-RVA: 0x7FF29FC Offset: 0x7FF29FC VA: 0x7FF29FC
	|-ArraySortHelper<Vector2>.SwapIfGreater
	|
	|-RVA: 0x7FF4938 Offset: 0x7FF4938 VA: 0x7FF4938
	|-ArraySortHelper<Vector2Int>.SwapIfGreater
	|
	|-RVA: 0x7FF6890 Offset: 0x7FF6890 VA: 0x7FF6890
	|-ArraySortHelper<Vector3>.SwapIfGreater
	|
	|-RVA: 0x7FF896C Offset: 0x7FF896C VA: 0x7FF896C
	|-ArraySortHelper<Vector4>.SwapIfGreater
	|
	|-RVA: 0x7FFA998 Offset: 0x7FFA998 VA: 0x7FFA998
	|-ArraySortHelper<VertexAttributeDescriptor>.SwapIfGreater
	|
	|-RVA: 0x7FFCDE0 Offset: 0x7FFCDE0 VA: 0x7FFCDE0
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.SwapIfGreater
	|
	|-RVA: 0x8000570 Offset: 0x8000570 VA: 0x8000570
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.SwapIfGreater
	|
	|-RVA: 0x800250C Offset: 0x800250C VA: 0x800250C
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.SwapIfGreater
	|
	|-RVA: 0x8004804 Offset: 0x8004804 VA: 0x8004804
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.SwapIfGreater
	|
	|-RVA: 0x8006850 Offset: 0x8006850 VA: 0x8006850
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.SwapIfGreater
	|
	|-RVA: 0x80089F4 Offset: 0x80089F4 VA: 0x80089F4
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.SwapIfGreater
	|
	|-RVA: 0x800A944 Offset: 0x800A944 VA: 0x800A944
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.SwapIfGreater
	|
	|-RVA: 0x800C890 Offset: 0x800C890 VA: 0x800C890
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.SwapIfGreater
	|
	|-RVA: 0x800E7D4 Offset: 0x800E7D4 VA: 0x800E7D4
	|-ArraySortHelper<LightmapStorage.RendererInfo>.SwapIfGreater
	|
	|-RVA: 0x80109F4 Offset: 0x80109F4 VA: 0x80109F4
	|-ArraySortHelper<ParticleSystem.Particle>.SwapIfGreater
	|
	|-RVA: 0x8012FB4 Offset: 0x8012FB4 VA: 0x8012FB4
	|-ArraySortHelper<Player.MHCOMBHKKMK>.SwapIfGreater
	|
	|-RVA: 0x8015234 Offset: 0x8015234 VA: 0x8015234
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.SwapIfGreater
	|
	|-RVA: 0x80170FC Offset: 0x80170FC VA: 0x80170FC
	|-ArraySortHelper<RegexCharClass.SingleRange>.SwapIfGreater
	|
	|-RVA: 0x8019030 Offset: 0x8019030 VA: 0x8019030
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.SwapIfGreater
	|
	|-RVA: 0x801B144 Offset: 0x801B144 VA: 0x801B144
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.SwapIfGreater
	|
	|-RVA: 0x801D3B8 Offset: 0x801D3B8 VA: 0x801D3B8
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.SwapIfGreater
	|
	|-RVA: 0x801F310 Offset: 0x801F310 VA: 0x801F310
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.SwapIfGreater
	|
	|-RVA: 0x8021430 Offset: 0x8021430 VA: 0x8021430
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.SwapIfGreater
	|
	|-RVA: 0x8023374 Offset: 0x8023374 VA: 0x8023374
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.SwapIfGreater
	|
	|-RVA: 0x81944F0 Offset: 0x81944F0 VA: 0x81944F0
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.SwapIfGreater
	*/

	// RVA: -1 Offset: -1
	private static void Swap(T[] a, int i, int j) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B82ED4 Offset: 0x7B82ED4 VA: 0x7B82ED4
	|-ArraySortHelper<ArraySegment<byte>>.Swap
	|
	|-RVA: 0x7B84EA4 Offset: 0x7B84EA4 VA: 0x7B84EA4
	|-ArraySortHelper<IntervalTree.Entry<object>>.Swap
	|
	|-RVA: 0x7B86F40 Offset: 0x7B86F40 VA: 0x7B86F40
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.Swap
	|
	|-RVA: 0x7B88E90 Offset: 0x7B88E90 VA: 0x7B88E90
	|-ArraySortHelper<KeyValuePair<byte, uint>>.Swap
	|
	|-RVA: 0x7CD06BC Offset: 0x7CD06BC VA: 0x7CD06BC
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.Swap
	|
	|-RVA: 0x7CD260C Offset: 0x7CD260C VA: 0x7CD260C
	|-ArraySortHelper<KeyValuePair<int, bool>>.Swap
	|
	|-RVA: 0x7CD4534 Offset: 0x7CD4534 VA: 0x7CD4534
	|-ArraySortHelper<KeyValuePair<int, short>>.Swap
	|
	|-RVA: 0x7CD645C Offset: 0x7CD645C VA: 0x7CD645C
	|-ArraySortHelper<KeyValuePair<int, int>>.Swap
	|
	|-RVA: 0x7CD83E0 Offset: 0x7CD83E0 VA: 0x7CD83E0
	|-ArraySortHelper<KeyValuePair<int, object>>.Swap
	|
	|-RVA: 0x7CDA2D4 Offset: 0x7CDA2D4 VA: 0x7CDA2D4
	|-ArraySortHelper<KeyValuePair<int, uint>>.Swap
	|
	|-RVA: 0x7CDC258 Offset: 0x7CDC258 VA: 0x7CDC258
	|-ArraySortHelper<KeyValuePair<long, object>>.Swap
	|
	|-RVA: 0x7CDE1A0 Offset: 0x7CDE1A0 VA: 0x7CDE1A0
	|-ArraySortHelper<KeyValuePair<object, bool>>.Swap
	|
	|-RVA: 0x7CE00E4 Offset: 0x7CE00E4 VA: 0x7CE00E4
	|-ArraySortHelper<KeyValuePair<object, int>>.Swap
	|
	|-RVA: 0x7CE2028 Offset: 0x7CE2028 VA: 0x7CE2028
	|-ArraySortHelper<KeyValuePair<object, long>>.Swap
	|
	|-RVA: 0x7CE3F6C Offset: 0x7CE3F6C VA: 0x7CE3F6C
	|-ArraySortHelper<KeyValuePair<object, object>>.Swap
	|
	|-RVA: 0x7CE5EB8 Offset: 0x7CE5EB8 VA: 0x7CE5EB8
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.Swap
	|
	|-RVA: 0x7CE7E08 Offset: 0x7CE7E08 VA: 0x7CE7E08
	|-ArraySortHelper<KeyValuePair<float, object>>.Swap
	|
	|-RVA: 0x7CE9CFC Offset: 0x7CE9CFC VA: 0x7CE9CFC
	|-ArraySortHelper<KeyValuePair<uint, bool>>.Swap
	|
	|-RVA: 0x7CEBC24 Offset: 0x7CEBC24 VA: 0x7CEBC24
	|-ArraySortHelper<KeyValuePair<uint, int>>.Swap
	|
	|-RVA: 0x7CEDBA8 Offset: 0x7CEDBA8 VA: 0x7CEDBA8
	|-ArraySortHelper<KeyValuePair<uint, object>>.Swap
	|
	|-RVA: 0x7CEFA9C Offset: 0x7CEFA9C VA: 0x7CEFA9C
	|-ArraySortHelper<KeyValuePair<uint, uint>>.Swap
	|
	|-RVA: 0x7CF1A40 Offset: 0x7CF1A40 VA: 0x7CF1A40
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.Swap
	|
	|-RVA: 0x7CF3AF4 Offset: 0x7CF3AF4 VA: 0x7CF3AF4
	|-ArraySortHelper<ValueTuple<object, object, float>>.Swap
	|
	|-RVA: 0x7CF5CE4 Offset: 0x7CF5CE4 VA: 0x7CF5CE4
	|-ArraySortHelper<AnimatorClipInfo>.Swap
	|
	|-RVA: 0x7CF7C4C Offset: 0x7CF7C4C VA: 0x7CF7C4C
	|-ArraySortHelper<AnimatorClipInfoEx>.Swap
	|
	|-RVA: 0x7CF9D58 Offset: 0x7CF9D58 VA: 0x7CF9D58
	|-ArraySortHelper<BoneWeight>.Swap
	|
	|-RVA: 0x7CFBD64 Offset: 0x7CFBD64 VA: 0x7CFBD64
	|-ArraySortHelper<bool>.Swap
	|
	|-RVA: 0x7CFDCCC Offset: 0x7CFDCCC VA: 0x7CFDCCC
	|-ArraySortHelper<Bounds>.Swap
	|
	|-RVA: 0x7CFFE00 Offset: 0x7CFFE00 VA: 0x7CFFE00
	|-ArraySortHelper<byte>.Swap
	|
	|-RVA: 0x7D01CFC Offset: 0x7D01CFC VA: 0x7D01CFC
	|-ArraySortHelper<char>.Swap
	|
	|-RVA: 0x7D03C58 Offset: 0x7D03C58 VA: 0x7D03C58
	|-ArraySortHelper<Color>.Swap
	|
	|-RVA: 0x7D05C58 Offset: 0x7D05C58 VA: 0x7D05C58
	|-ArraySortHelper<Color32>.Swap
	|
	|-RVA: 0x7D07D10 Offset: 0x7D07D10 VA: 0x7D07D10
	|-ArraySortHelper<CombineInstance>.Swap
	|
	|-RVA: 0x7D0A0C0 Offset: 0x7D0A0C0 VA: 0x7D0A0C0
	|-ArraySortHelper<ConstraintSource>.Swap
	|
	|-RVA: 0x7E6E734 Offset: 0x7E6E734 VA: 0x7E6E734
	|-ArraySortHelper<double>.Swap
	|
	|-RVA: 0x7E706E0 Offset: 0x7E706E0 VA: 0x7E706E0
	|-ArraySortHelper<EntityInfo>.Swap
	|
	|-RVA: 0x7E72768 Offset: 0x7E72768 VA: 0x7E72768
	|-ArraySortHelper<FCoroutine>.Swap
	|
	|-RVA: 0x7E746C0 Offset: 0x7E746C0 VA: 0x7E746C0
	|-ArraySortHelper<Frame>.Swap
	|
	|-RVA: 0x7E76830 Offset: 0x7E76830 VA: 0x7E76830
	|-ArraySortHelper<HMGPJFPFGNN>.Swap
	|
	|-RVA: 0x7E78958 Offset: 0x7E78958 VA: 0x7E78958
	|-ArraySortHelper<short>.Swap
	|
	|-RVA: 0x7E7A82C Offset: 0x7E7A82C VA: 0x7E7A82C
	|-ArraySortHelper<int>.Swap
	|
	|-RVA: 0x7E7C700 Offset: 0x7E7C700 VA: 0x7E7C700
	|-ArraySortHelper<Int32Enum>.Swap
	|
	|-RVA: 0x7E7E5D4 Offset: 0x7E7E5D4 VA: 0x7E7E5D4
	|-ArraySortHelper<long>.Swap
	|
	|-RVA: 0x7E804B4 Offset: 0x7E804B4 VA: 0x7E804B4
	|-ArraySortHelper<IntPtr>.Swap
	|
	|-RVA: 0x7E823EC Offset: 0x7E823EC VA: 0x7E823EC
	|-ArraySortHelper<IntervalNode>.Swap
	|
	|-RVA: 0x7E84488 Offset: 0x7E84488 VA: 0x7E84488
	|-ArraySortHelper<IntervalTreeNode>.Swap
	|
	|-RVA: 0x7E86668 Offset: 0x7E86668 VA: 0x7E86668
	|-ArraySortHelper<Matrix4x4>.Swap
	|
	|-RVA: 0x7E887E4 Offset: 0x7E887E4 VA: 0x7E887E4
	|-ArraySortHelper<object>.Swap
	|
	|-RVA: 0x7E8A80C Offset: 0x7E8A80C VA: 0x7E8A80C
	|-ArraySortHelper<Playable>.Swap
	|
	|-RVA: 0x7E8C874 Offset: 0x7E8C874 VA: 0x7E8C874
	|-ArraySortHelper<PlayableBinding>.Swap
	|
	|-RVA: 0x7E8E9FC Offset: 0x7E8E9FC VA: 0x7E8E9FC
	|-ArraySortHelper<PropertyMetadata>.Swap
	|
	|-RVA: 0x7E90CA0 Offset: 0x7E90CA0 VA: 0x7E90CA0
	|-ArraySortHelper<PropertyMetadata>.Swap
	|
	|-RVA: 0x7E92F0C Offset: 0x7E92F0C VA: 0x7E92F0C
	|-ArraySortHelper<Quaternion>.Swap
	|
	|-RVA: 0x7E94FC8 Offset: 0x7E94FC8 VA: 0x7E94FC8
	|-ArraySortHelper<RaycastHit>.Swap
	|
	|-RVA: 0x7E97204 Offset: 0x7E97204 VA: 0x7E97204
	|-ArraySortHelper<RaycastHit2D>.Swap
	|
	|-RVA: 0x7E993B8 Offset: 0x7E993B8 VA: 0x7E993B8
	|-ArraySortHelper<Rect>.Swap
	|
	|-RVA: 0x7E9B3AC Offset: 0x7E9B3AC VA: 0x7E9B3AC
	|-ArraySortHelper<ResourceID>.Swap
	|
	|-RVA: 0x7E9D280 Offset: 0x7E9D280 VA: 0x7E9D280
	|-ArraySortHelper<sbyte>.Swap
	|
	|-RVA: 0x7E9F17C Offset: 0x7E9F17C VA: 0x7E9F17C
	|-ArraySortHelper<Scene>.Swap
	|
	|-RVA: 0x7EA1048 Offset: 0x7EA1048 VA: 0x7EA1048
	|-ArraySortHelper<float>.Swap
	|
	|-RVA: 0x7EA30F0 Offset: 0x7EA30F0 VA: 0x7EA30F0
	|-ArraySortHelper<SphericalHarmonicsL2>.Swap
	|
	|-RVA: 0x7EA5550 Offset: 0x7EA5550 VA: 0x7EA5550
	|-ArraySortHelper<SubMeshDescriptor>.Swap
	|
	|-RVA: 0x7EA7748 Offset: 0x7EA7748 VA: 0x7EA7748
	|-ArraySortHelper<SubmeshInstruction>.Swap
	|
	|-RVA: 0x7EA99D8 Offset: 0x7EA99D8 VA: 0x7EA99D8
	|-ArraySortHelper<UGCBytecodeInstruction>.Swap
	|
	|-RVA: 0x7FE6C2C Offset: 0x7FE6C2C VA: 0x7FE6C2C
	|-ArraySortHelper<UIVertex>.Swap
	|
	|-RVA: 0x7FE8FE8 Offset: 0x7FE8FE8 VA: 0x7FE8FE8
	|-ArraySortHelper<UInt128>.Swap
	|
	|-RVA: 0x7FEAF8C Offset: 0x7FEAF8C VA: 0x7FEAF8C
	|-ArraySortHelper<ushort>.Swap
	|
	|-RVA: 0x7FECE60 Offset: 0x7FECE60 VA: 0x7FECE60
	|-ArraySortHelper<uint>.Swap
	|
	|-RVA: 0x7FEED34 Offset: 0x7FEED34 VA: 0x7FEED34
	|-ArraySortHelper<UInt32Enum>.Swap
	|
	|-RVA: 0x7FF0C08 Offset: 0x7FF0C08 VA: 0x7FF0C08
	|-ArraySortHelper<ulong>.Swap
	|
	|-RVA: 0x7FF2AF8 Offset: 0x7FF2AF8 VA: 0x7FF2AF8
	|-ArraySortHelper<Vector2>.Swap
	|
	|-RVA: 0x7FF4A28 Offset: 0x7FF4A28 VA: 0x7FF4A28
	|-ArraySortHelper<Vector2Int>.Swap
	|
	|-RVA: 0x7FF69B8 Offset: 0x7FF69B8 VA: 0x7FF69B8
	|-ArraySortHelper<Vector3>.Swap
	|
	|-RVA: 0x7FF8A90 Offset: 0x7FF8A90 VA: 0x7FF8A90
	|-ArraySortHelper<Vector4>.Swap
	|
	|-RVA: 0x7FFAAA0 Offset: 0x7FFAAA0 VA: 0x7FFAAA0
	|-ArraySortHelper<VertexAttributeDescriptor>.Swap
	|
	|-RVA: 0x7FFD2B8 Offset: 0x7FFD2B8 VA: 0x7FFD2B8
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.Swap
	|
	|-RVA: 0x80006C4 Offset: 0x80006C4 VA: 0x80006C4
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.Swap
	|
	|-RVA: 0x80026AC Offset: 0x80026AC VA: 0x80026AC
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.Swap
	|
	|-RVA: 0x800490C Offset: 0x800490C VA: 0x800490C
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.Swap
	|
	|-RVA: 0x80069B4 Offset: 0x80069B4 VA: 0x80069B4
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Swap
	|
	|-RVA: 0x8008B48 Offset: 0x8008B48 VA: 0x8008B48
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Swap
	|
	|-RVA: 0x800AA90 Offset: 0x800AA90 VA: 0x800AA90
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.Swap
	|
	|-RVA: 0x800C980 Offset: 0x800C980 VA: 0x800C980
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.Swap
	|
	|-RVA: 0x800E910 Offset: 0x800E910 VA: 0x800E910
	|-ArraySortHelper<LightmapStorage.RendererInfo>.Swap
	|
	|-RVA: 0x8010BF8 Offset: 0x8010BF8 VA: 0x8010BF8
	|-ArraySortHelper<ParticleSystem.Particle>.Swap
	|
	|-RVA: 0x8013130 Offset: 0x8013130 VA: 0x8013130
	|-ArraySortHelper<Player.MHCOMBHKKMK>.Swap
	|
	|-RVA: 0x8015318 Offset: 0x8015318 VA: 0x8015318
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.Swap
	|
	|-RVA: 0x80171EC Offset: 0x80171EC VA: 0x80171EC
	|-ArraySortHelper<RegexCharClass.SingleRange>.Swap
	|
	|-RVA: 0x80191CC Offset: 0x80191CC VA: 0x80191CC
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Swap
	|
	|-RVA: 0x801B2B4 Offset: 0x801B2B4 VA: 0x801B2B4
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.Swap
	|
	|-RVA: 0x801D4B4 Offset: 0x801D4B4 VA: 0x801D4B4
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Swap
	|
	|-RVA: 0x801F44C Offset: 0x801F44C VA: 0x801F44C
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.Swap
	|
	|-RVA: 0x8021520 Offset: 0x8021520 VA: 0x8021520
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.Swap
	|
	|-RVA: 0x80234B0 Offset: 0x80234B0 VA: 0x80234B0
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.Swap
	|
	|-RVA: 0x8194660 Offset: 0x8194660 VA: 0x8194660
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Swap
	*/

	// RVA: -1 Offset: -1
	internal static void IntrospectiveSort(T[] keys, int left, int length, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B82F84 Offset: 0x7B82F84 VA: 0x7B82F84
	|-ArraySortHelper<ArraySegment<byte>>.IntrospectiveSort
	|
	|-RVA: 0x7B84F94 Offset: 0x7B84F94 VA: 0x7B84F94
	|-ArraySortHelper<IntervalTree.Entry<object>>.IntrospectiveSort
	|
	|-RVA: 0x7B86FF8 Offset: 0x7B86FF8 VA: 0x7B86FF8
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.IntrospectiveSort
	|
	|-RVA: 0x7B88EE8 Offset: 0x7B88EE8 VA: 0x7B88EE8
	|-ArraySortHelper<KeyValuePair<byte, uint>>.IntrospectiveSort
	|
	|-RVA: 0x7CD0774 Offset: 0x7CD0774 VA: 0x7CD0774
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CD2664 Offset: 0x7CD2664 VA: 0x7CD2664
	|-ArraySortHelper<KeyValuePair<int, bool>>.IntrospectiveSort
	|
	|-RVA: 0x7CD458C Offset: 0x7CD458C VA: 0x7CD458C
	|-ArraySortHelper<KeyValuePair<int, short>>.IntrospectiveSort
	|
	|-RVA: 0x7CD64B4 Offset: 0x7CD64B4 VA: 0x7CD64B4
	|-ArraySortHelper<KeyValuePair<int, int>>.IntrospectiveSort
	|
	|-RVA: 0x7CD8494 Offset: 0x7CD8494 VA: 0x7CD8494
	|-ArraySortHelper<KeyValuePair<int, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CDA32C Offset: 0x7CDA32C VA: 0x7CDA32C
	|-ArraySortHelper<KeyValuePair<int, uint>>.IntrospectiveSort
	|
	|-RVA: 0x7CDC30C Offset: 0x7CDC30C VA: 0x7CDC30C
	|-ArraySortHelper<KeyValuePair<long, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CDE250 Offset: 0x7CDE250 VA: 0x7CDE250
	|-ArraySortHelper<KeyValuePair<object, bool>>.IntrospectiveSort
	|
	|-RVA: 0x7CE0194 Offset: 0x7CE0194 VA: 0x7CE0194
	|-ArraySortHelper<KeyValuePair<object, int>>.IntrospectiveSort
	|
	|-RVA: 0x7CE20D8 Offset: 0x7CE20D8 VA: 0x7CE20D8
	|-ArraySortHelper<KeyValuePair<object, long>>.IntrospectiveSort
	|
	|-RVA: 0x7CE401C Offset: 0x7CE401C VA: 0x7CE401C
	|-ArraySortHelper<KeyValuePair<object, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CE5F6C Offset: 0x7CE5F6C VA: 0x7CE5F6C
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CE7EBC Offset: 0x7CE7EBC VA: 0x7CE7EBC
	|-ArraySortHelper<KeyValuePair<float, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CE9D54 Offset: 0x7CE9D54 VA: 0x7CE9D54
	|-ArraySortHelper<KeyValuePair<uint, bool>>.IntrospectiveSort
	|
	|-RVA: 0x7CEBC7C Offset: 0x7CEBC7C VA: 0x7CEBC7C
	|-ArraySortHelper<KeyValuePair<uint, int>>.IntrospectiveSort
	|
	|-RVA: 0x7CEDC5C Offset: 0x7CEDC5C VA: 0x7CEDC5C
	|-ArraySortHelper<KeyValuePair<uint, object>>.IntrospectiveSort
	|
	|-RVA: 0x7CEFAF4 Offset: 0x7CEFAF4 VA: 0x7CEFAF4
	|-ArraySortHelper<KeyValuePair<uint, uint>>.IntrospectiveSort
	|
	|-RVA: 0x7CF1A94 Offset: 0x7CF1A94 VA: 0x7CF1A94
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.IntrospectiveSort
	|
	|-RVA: 0x7CF3BBC Offset: 0x7CF3BBC VA: 0x7CF3BBC
	|-ArraySortHelper<ValueTuple<object, object, float>>.IntrospectiveSort
	|
	|-RVA: 0x7CF5D3C Offset: 0x7CF5D3C VA: 0x7CF5D3C
	|-ArraySortHelper<AnimatorClipInfo>.IntrospectiveSort
	|
	|-RVA: 0x7CF7CC0 Offset: 0x7CF7CC0 VA: 0x7CF7CC0
	|-ArraySortHelper<AnimatorClipInfoEx>.IntrospectiveSort
	|
	|-RVA: 0x7CF9DD0 Offset: 0x7CF9DD0 VA: 0x7CF9DD0
	|-ArraySortHelper<BoneWeight>.IntrospectiveSort
	|
	|-RVA: 0x7CFBDB0 Offset: 0x7CFBDB0 VA: 0x7CFBDB0
	|-ArraySortHelper<bool>.IntrospectiveSort
	|
	|-RVA: 0x7CFDD58 Offset: 0x7CFDD58 VA: 0x7CFDD58
	|-ArraySortHelper<Bounds>.IntrospectiveSort
	|
	|-RVA: 0x7CFFE58 Offset: 0x7CFFE58 VA: 0x7CFFE58
	|-ArraySortHelper<byte>.IntrospectiveSort
	|
	|-RVA: 0x7D01D48 Offset: 0x7D01D48 VA: 0x7D01D48
	|-ArraySortHelper<char>.IntrospectiveSort
	|
	|-RVA: 0x7D03CAC Offset: 0x7D03CAC VA: 0x7D03CAC
	|-ArraySortHelper<Color>.IntrospectiveSort
	|
	|-RVA: 0x7D05CB0 Offset: 0x7D05CB0 VA: 0x7D05CB0
	|-ArraySortHelper<Color32>.IntrospectiveSort
	|
	|-RVA: 0x7D07DD0 Offset: 0x7D07DD0 VA: 0x7D07DD0
	|-ArraySortHelper<CombineInstance>.IntrospectiveSort
	|
	|-RVA: 0x7D0A170 Offset: 0x7D0A170 VA: 0x7D0A170
	|-ArraySortHelper<ConstraintSource>.IntrospectiveSort
	|
	|-RVA: 0x7E6E780 Offset: 0x7E6E780 VA: 0x7E6E780
	|-ArraySortHelper<double>.IntrospectiveSort
	|
	|-RVA: 0x7E707D0 Offset: 0x7E707D0 VA: 0x7E707D0
	|-ArraySortHelper<EntityInfo>.IntrospectiveSort
	|
	|-RVA: 0x7E72818 Offset: 0x7E72818 VA: 0x7E72818
	|-ArraySortHelper<FCoroutine>.IntrospectiveSort
	|
	|-RVA: 0x7E74774 Offset: 0x7E74774 VA: 0x7E74774
	|-ArraySortHelper<Frame>.IntrospectiveSort
	|
	|-RVA: 0x7E768BC Offset: 0x7E768BC VA: 0x7E768BC
	|-ArraySortHelper<HMGPJFPFGNN>.IntrospectiveSort
	|
	|-RVA: 0x7E789A4 Offset: 0x7E789A4 VA: 0x7E789A4
	|-ArraySortHelper<short>.IntrospectiveSort
	|
	|-RVA: 0x7E7A878 Offset: 0x7E7A878 VA: 0x7E7A878
	|-ArraySortHelper<int>.IntrospectiveSort
	|
	|-RVA: 0x7E7C74C Offset: 0x7E7C74C VA: 0x7E7C74C
	|-ArraySortHelper<Int32Enum>.IntrospectiveSort
	|
	|-RVA: 0x7E7E620 Offset: 0x7E7E620 VA: 0x7E7E620
	|-ArraySortHelper<long>.IntrospectiveSort
	|
	|-RVA: 0x7E8050C Offset: 0x7E8050C VA: 0x7E8050C
	|-ArraySortHelper<IntPtr>.IntrospectiveSort
	|
	|-RVA: 0x7E82444 Offset: 0x7E82444 VA: 0x7E82444
	|-ArraySortHelper<IntervalNode>.IntrospectiveSort
	|
	|-RVA: 0x7E84514 Offset: 0x7E84514 VA: 0x7E84514
	|-ArraySortHelper<IntervalTreeNode>.IntrospectiveSort
	|
	|-RVA: 0x7E866F8 Offset: 0x7E866F8 VA: 0x7E866F8
	|-ArraySortHelper<Matrix4x4>.IntrospectiveSort
	|
	|-RVA: 0x7E8887C Offset: 0x7E8887C VA: 0x7E8887C
	|-ArraySortHelper<object>.IntrospectiveSort
	|
	|-RVA: 0x7E8A864 Offset: 0x7E8A864 VA: 0x7E8A864
	|-ArraySortHelper<Playable>.IntrospectiveSort
	|
	|-RVA: 0x7E8C928 Offset: 0x7E8C928 VA: 0x7E8C928
	|-ArraySortHelper<PlayableBinding>.IntrospectiveSort
	|
	|-RVA: 0x7E8EAC4 Offset: 0x7E8EAC4 VA: 0x7E8EAC4
	|-ArraySortHelper<PropertyMetadata>.IntrospectiveSort
	|
	|-RVA: 0x7E90D68 Offset: 0x7E90D68 VA: 0x7E90D68
	|-ArraySortHelper<PropertyMetadata>.IntrospectiveSort
	|
	|-RVA: 0x7E92F60 Offset: 0x7E92F60 VA: 0x7E92F60
	|-ArraySortHelper<Quaternion>.IntrospectiveSort
	|
	|-RVA: 0x7E9505C Offset: 0x7E9505C VA: 0x7E9505C
	|-ArraySortHelper<RaycastHit>.IntrospectiveSort
	|
	|-RVA: 0x7E97290 Offset: 0x7E97290 VA: 0x7E97290
	|-ArraySortHelper<RaycastHit2D>.IntrospectiveSort
	|
	|-RVA: 0x7E9940C Offset: 0x7E9940C VA: 0x7E9940C
	|-ArraySortHelper<Rect>.IntrospectiveSort
	|
	|-RVA: 0x7E9B3F8 Offset: 0x7E9B3F8 VA: 0x7E9B3F8
	|-ArraySortHelper<ResourceID>.IntrospectiveSort
	|
	|-RVA: 0x7E9D2D8 Offset: 0x7E9D2D8 VA: 0x7E9D2D8
	|-ArraySortHelper<sbyte>.IntrospectiveSort
	|
	|-RVA: 0x7E9F1C8 Offset: 0x7E9F1C8 VA: 0x7E9F1C8
	|-ArraySortHelper<Scene>.IntrospectiveSort
	|
	|-RVA: 0x7EA1094 Offset: 0x7EA1094 VA: 0x7EA1094
	|-ArraySortHelper<float>.IntrospectiveSort
	|
	|-RVA: 0x7EA31B0 Offset: 0x7EA31B0 VA: 0x7EA31B0
	|-ArraySortHelper<SphericalHarmonicsL2>.IntrospectiveSort
	|
	|-RVA: 0x7EA55DC Offset: 0x7EA55DC VA: 0x7EA55DC
	|-ArraySortHelper<SubMeshDescriptor>.IntrospectiveSort
	|
	|-RVA: 0x7EA7810 Offset: 0x7EA7810 VA: 0x7EA7810
	|-ArraySortHelper<SubmeshInstruction>.IntrospectiveSort
	|
	|-RVA: 0x7EA9A64 Offset: 0x7EA9A64 VA: 0x7EA9A64
	|-ArraySortHelper<UGCBytecodeInstruction>.IntrospectiveSort
	|
	|-RVA: 0x7FE6CEC Offset: 0x7FE6CEC VA: 0x7FE6CEC
	|-ArraySortHelper<UIVertex>.IntrospectiveSort
	|
	|-RVA: 0x7FE903C Offset: 0x7FE903C VA: 0x7FE903C
	|-ArraySortHelper<UInt128>.IntrospectiveSort
	|
	|-RVA: 0x7FEAFD8 Offset: 0x7FEAFD8 VA: 0x7FEAFD8
	|-ArraySortHelper<ushort>.IntrospectiveSort
	|
	|-RVA: 0x7FECEAC Offset: 0x7FECEAC VA: 0x7FECEAC
	|-ArraySortHelper<uint>.IntrospectiveSort
	|
	|-RVA: 0x7FEED80 Offset: 0x7FEED80 VA: 0x7FEED80
	|-ArraySortHelper<UInt32Enum>.IntrospectiveSort
	|
	|-RVA: 0x7FF0C54 Offset: 0x7FF0C54 VA: 0x7FF0C54
	|-ArraySortHelper<ulong>.IntrospectiveSort
	|
	|-RVA: 0x7FF2B44 Offset: 0x7FF2B44 VA: 0x7FF2B44
	|-ArraySortHelper<Vector2>.IntrospectiveSort
	|
	|-RVA: 0x7FF4A80 Offset: 0x7FF4A80 VA: 0x7FF4A80
	|-ArraySortHelper<Vector2Int>.IntrospectiveSort
	|
	|-RVA: 0x7FF6A20 Offset: 0x7FF6A20 VA: 0x7FF6A20
	|-ArraySortHelper<Vector3>.IntrospectiveSort
	|
	|-RVA: 0x7FF8AE4 Offset: 0x7FF8AE4 VA: 0x7FF8AE4
	|-ArraySortHelper<Vector4>.IntrospectiveSort
	|
	|-RVA: 0x7FFAAF8 Offset: 0x7FFAAF8 VA: 0x7FFAAF8
	|-ArraySortHelper<VertexAttributeDescriptor>.IntrospectiveSort
	|
	|-RVA: 0x7FFD56C Offset: 0x7FFD56C VA: 0x7FFD56C
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.IntrospectiveSort
	|
	|-RVA: 0x8000778 Offset: 0x8000778 VA: 0x8000778
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.IntrospectiveSort
	|
	|-RVA: 0x8002790 Offset: 0x8002790 VA: 0x8002790
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.IntrospectiveSort
	|
	|-RVA: 0x8004964 Offset: 0x8004964 VA: 0x8004964
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.IntrospectiveSort
	|
	|-RVA: 0x8006A40 Offset: 0x8006A40 VA: 0x8006A40
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.IntrospectiveSort
	|
	|-RVA: 0x8008BFC Offset: 0x8008BFC VA: 0x8008BFC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.IntrospectiveSort
	|
	|-RVA: 0x800AB40 Offset: 0x800AB40 VA: 0x800AB40
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.IntrospectiveSort
	|
	|-RVA: 0x800C9D8 Offset: 0x800C9D8 VA: 0x800C9D8
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.IntrospectiveSort
	|
	|-RVA: 0x800E9C4 Offset: 0x800E9C4 VA: 0x800E9C4
	|-ArraySortHelper<LightmapStorage.RendererInfo>.IntrospectiveSort
	|
	|-RVA: 0x8010CC8 Offset: 0x8010CC8 VA: 0x8010CC8
	|-ArraySortHelper<ParticleSystem.Particle>.IntrospectiveSort
	|
	|-RVA: 0x80131F8 Offset: 0x80131F8 VA: 0x80131F8
	|-ArraySortHelper<Player.MHCOMBHKKMK>.IntrospectiveSort
	|
	|-RVA: 0x8015364 Offset: 0x8015364 VA: 0x8015364
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.IntrospectiveSort
	|
	|-RVA: 0x8017244 Offset: 0x8017244 VA: 0x8017244
	|-ArraySortHelper<RegexCharClass.SingleRange>.IntrospectiveSort
	|
	|-RVA: 0x80192BC Offset: 0x80192BC VA: 0x80192BC
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.IntrospectiveSort
	|
	|-RVA: 0x801B37C Offset: 0x801B37C VA: 0x801B37C
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.IntrospectiveSort
	|
	|-RVA: 0x801D500 Offset: 0x801D500 VA: 0x801D500
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IntrospectiveSort
	|
	|-RVA: 0x801F500 Offset: 0x801F500 VA: 0x801F500
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.IntrospectiveSort
	|
	|-RVA: 0x8021578 Offset: 0x8021578 VA: 0x8021578
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.IntrospectiveSort
	|
	|-RVA: 0x8023564 Offset: 0x8023564 VA: 0x8023564
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.IntrospectiveSort
	|
	|-RVA: 0x8194728 Offset: 0x8194728 VA: 0x8194728
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.IntrospectiveSort
	*/

	// RVA: -1 Offset: -1
	private static void IntroSort(T[] keys, int lo, int hi, int depthLimit, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B830A0 Offset: 0x7B830A0 VA: 0x7B830A0
	|-ArraySortHelper<ArraySegment<byte>>.IntroSort
	|
	|-RVA: 0x7B850B0 Offset: 0x7B850B0 VA: 0x7B850B0
	|-ArraySortHelper<IntervalTree.Entry<object>>.IntroSort
	|
	|-RVA: 0x7B87114 Offset: 0x7B87114 VA: 0x7B87114
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.IntroSort
	|
	|-RVA: 0x7B89004 Offset: 0x7B89004 VA: 0x7B89004
	|-ArraySortHelper<KeyValuePair<byte, uint>>.IntroSort
	|
	|-RVA: 0x7CD0890 Offset: 0x7CD0890 VA: 0x7CD0890
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.IntroSort
	|
	|-RVA: 0x7CD2780 Offset: 0x7CD2780 VA: 0x7CD2780
	|-ArraySortHelper<KeyValuePair<int, bool>>.IntroSort
	|
	|-RVA: 0x7CD46A8 Offset: 0x7CD46A8 VA: 0x7CD46A8
	|-ArraySortHelper<KeyValuePair<int, short>>.IntroSort
	|
	|-RVA: 0x7CD65D0 Offset: 0x7CD65D0 VA: 0x7CD65D0
	|-ArraySortHelper<KeyValuePair<int, int>>.IntroSort
	|
	|-RVA: 0x7CD85B0 Offset: 0x7CD85B0 VA: 0x7CD85B0
	|-ArraySortHelper<KeyValuePair<int, object>>.IntroSort
	|
	|-RVA: 0x7CDA448 Offset: 0x7CDA448 VA: 0x7CDA448
	|-ArraySortHelper<KeyValuePair<int, uint>>.IntroSort
	|
	|-RVA: 0x7CDC428 Offset: 0x7CDC428 VA: 0x7CDC428
	|-ArraySortHelper<KeyValuePair<long, object>>.IntroSort
	|
	|-RVA: 0x7CDE36C Offset: 0x7CDE36C VA: 0x7CDE36C
	|-ArraySortHelper<KeyValuePair<object, bool>>.IntroSort
	|
	|-RVA: 0x7CE02B0 Offset: 0x7CE02B0 VA: 0x7CE02B0
	|-ArraySortHelper<KeyValuePair<object, int>>.IntroSort
	|
	|-RVA: 0x7CE21F4 Offset: 0x7CE21F4 VA: 0x7CE21F4
	|-ArraySortHelper<KeyValuePair<object, long>>.IntroSort
	|
	|-RVA: 0x7CE4138 Offset: 0x7CE4138 VA: 0x7CE4138
	|-ArraySortHelper<KeyValuePair<object, object>>.IntroSort
	|
	|-RVA: 0x7CE6088 Offset: 0x7CE6088 VA: 0x7CE6088
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.IntroSort
	|
	|-RVA: 0x7CE7FD8 Offset: 0x7CE7FD8 VA: 0x7CE7FD8
	|-ArraySortHelper<KeyValuePair<float, object>>.IntroSort
	|
	|-RVA: 0x7CE9E70 Offset: 0x7CE9E70 VA: 0x7CE9E70
	|-ArraySortHelper<KeyValuePair<uint, bool>>.IntroSort
	|
	|-RVA: 0x7CEBD98 Offset: 0x7CEBD98 VA: 0x7CEBD98
	|-ArraySortHelper<KeyValuePair<uint, int>>.IntroSort
	|
	|-RVA: 0x7CEDD78 Offset: 0x7CEDD78 VA: 0x7CEDD78
	|-ArraySortHelper<KeyValuePair<uint, object>>.IntroSort
	|
	|-RVA: 0x7CEFC10 Offset: 0x7CEFC10 VA: 0x7CEFC10
	|-ArraySortHelper<KeyValuePair<uint, uint>>.IntroSort
	|
	|-RVA: 0x7CF1BB0 Offset: 0x7CF1BB0 VA: 0x7CF1BB0
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.IntroSort
	|
	|-RVA: 0x7CF3CD8 Offset: 0x7CF3CD8 VA: 0x7CF3CD8
	|-ArraySortHelper<ValueTuple<object, object, float>>.IntroSort
	|
	|-RVA: 0x7CF5E58 Offset: 0x7CF5E58 VA: 0x7CF5E58
	|-ArraySortHelper<AnimatorClipInfo>.IntroSort
	|
	|-RVA: 0x7CF7DDC Offset: 0x7CF7DDC VA: 0x7CF7DDC
	|-ArraySortHelper<AnimatorClipInfoEx>.IntroSort
	|
	|-RVA: 0x7CF9EEC Offset: 0x7CF9EEC VA: 0x7CF9EEC
	|-ArraySortHelper<BoneWeight>.IntroSort
	|
	|-RVA: 0x7CFBECC Offset: 0x7CFBECC VA: 0x7CFBECC
	|-ArraySortHelper<bool>.IntroSort
	|
	|-RVA: 0x7CFDE74 Offset: 0x7CFDE74 VA: 0x7CFDE74
	|-ArraySortHelper<Bounds>.IntroSort
	|
	|-RVA: 0x7CFFF74 Offset: 0x7CFFF74 VA: 0x7CFFF74
	|-ArraySortHelper<byte>.IntroSort
	|
	|-RVA: 0x7D01E64 Offset: 0x7D01E64 VA: 0x7D01E64
	|-ArraySortHelper<char>.IntroSort
	|
	|-RVA: 0x7D03DC8 Offset: 0x7D03DC8 VA: 0x7D03DC8
	|-ArraySortHelper<Color>.IntroSort
	|
	|-RVA: 0x7D05DCC Offset: 0x7D05DCC VA: 0x7D05DCC
	|-ArraySortHelper<Color32>.IntroSort
	|
	|-RVA: 0x7D07EEC Offset: 0x7D07EEC VA: 0x7D07EEC
	|-ArraySortHelper<CombineInstance>.IntroSort
	|
	|-RVA: 0x7D0A28C Offset: 0x7D0A28C VA: 0x7D0A28C
	|-ArraySortHelper<ConstraintSource>.IntroSort
	|
	|-RVA: 0x7E6E89C Offset: 0x7E6E89C VA: 0x7E6E89C
	|-ArraySortHelper<double>.IntroSort
	|
	|-RVA: 0x7E708EC Offset: 0x7E708EC VA: 0x7E708EC
	|-ArraySortHelper<EntityInfo>.IntroSort
	|
	|-RVA: 0x7E72934 Offset: 0x7E72934 VA: 0x7E72934
	|-ArraySortHelper<FCoroutine>.IntroSort
	|
	|-RVA: 0x7E74890 Offset: 0x7E74890 VA: 0x7E74890
	|-ArraySortHelper<Frame>.IntroSort
	|
	|-RVA: 0x7E769D8 Offset: 0x7E769D8 VA: 0x7E769D8
	|-ArraySortHelper<HMGPJFPFGNN>.IntroSort
	|
	|-RVA: 0x7E78AC0 Offset: 0x7E78AC0 VA: 0x7E78AC0
	|-ArraySortHelper<short>.IntroSort
	|
	|-RVA: 0x7E7A994 Offset: 0x7E7A994 VA: 0x7E7A994
	|-ArraySortHelper<int>.IntroSort
	|
	|-RVA: 0x7E7C868 Offset: 0x7E7C868 VA: 0x7E7C868
	|-ArraySortHelper<Int32Enum>.IntroSort
	|
	|-RVA: 0x7E7E73C Offset: 0x7E7E73C VA: 0x7E7E73C
	|-ArraySortHelper<long>.IntroSort
	|
	|-RVA: 0x7E80628 Offset: 0x7E80628 VA: 0x7E80628
	|-ArraySortHelper<IntPtr>.IntroSort
	|
	|-RVA: 0x7E82560 Offset: 0x7E82560 VA: 0x7E82560
	|-ArraySortHelper<IntervalNode>.IntroSort
	|
	|-RVA: 0x7E84630 Offset: 0x7E84630 VA: 0x7E84630
	|-ArraySortHelper<IntervalTreeNode>.IntroSort
	|
	|-RVA: 0x7E86814 Offset: 0x7E86814 VA: 0x7E86814
	|-ArraySortHelper<Matrix4x4>.IntroSort
	|
	|-RVA: 0x7E88998 Offset: 0x7E88998 VA: 0x7E88998
	|-ArraySortHelper<object>.IntroSort
	|
	|-RVA: 0x7E8A980 Offset: 0x7E8A980 VA: 0x7E8A980
	|-ArraySortHelper<Playable>.IntroSort
	|
	|-RVA: 0x7E8CA44 Offset: 0x7E8CA44 VA: 0x7E8CA44
	|-ArraySortHelper<PlayableBinding>.IntroSort
	|
	|-RVA: 0x7E8EBE0 Offset: 0x7E8EBE0 VA: 0x7E8EBE0
	|-ArraySortHelper<PropertyMetadata>.IntroSort
	|
	|-RVA: 0x7E90E84 Offset: 0x7E90E84 VA: 0x7E90E84
	|-ArraySortHelper<PropertyMetadata>.IntroSort
	|
	|-RVA: 0x7E9307C Offset: 0x7E9307C VA: 0x7E9307C
	|-ArraySortHelper<Quaternion>.IntroSort
	|
	|-RVA: 0x7E95178 Offset: 0x7E95178 VA: 0x7E95178
	|-ArraySortHelper<RaycastHit>.IntroSort
	|
	|-RVA: 0x7E973AC Offset: 0x7E973AC VA: 0x7E973AC
	|-ArraySortHelper<RaycastHit2D>.IntroSort
	|
	|-RVA: 0x7E99528 Offset: 0x7E99528 VA: 0x7E99528
	|-ArraySortHelper<Rect>.IntroSort
	|
	|-RVA: 0x7E9B514 Offset: 0x7E9B514 VA: 0x7E9B514
	|-ArraySortHelper<ResourceID>.IntroSort
	|
	|-RVA: 0x7E9D3F4 Offset: 0x7E9D3F4 VA: 0x7E9D3F4
	|-ArraySortHelper<sbyte>.IntroSort
	|
	|-RVA: 0x7E9F2E4 Offset: 0x7E9F2E4 VA: 0x7E9F2E4
	|-ArraySortHelper<Scene>.IntroSort
	|
	|-RVA: 0x7EA11B0 Offset: 0x7EA11B0 VA: 0x7EA11B0
	|-ArraySortHelper<float>.IntroSort
	|
	|-RVA: 0x7EA32CC Offset: 0x7EA32CC VA: 0x7EA32CC
	|-ArraySortHelper<SphericalHarmonicsL2>.IntroSort
	|
	|-RVA: 0x7EA56F8 Offset: 0x7EA56F8 VA: 0x7EA56F8
	|-ArraySortHelper<SubMeshDescriptor>.IntroSort
	|
	|-RVA: 0x7EA792C Offset: 0x7EA792C VA: 0x7EA792C
	|-ArraySortHelper<SubmeshInstruction>.IntroSort
	|
	|-RVA: 0x7EA9B80 Offset: 0x7EA9B80 VA: 0x7EA9B80
	|-ArraySortHelper<UGCBytecodeInstruction>.IntroSort
	|
	|-RVA: 0x7FE6E08 Offset: 0x7FE6E08 VA: 0x7FE6E08
	|-ArraySortHelper<UIVertex>.IntroSort
	|
	|-RVA: 0x7FE9158 Offset: 0x7FE9158 VA: 0x7FE9158
	|-ArraySortHelper<UInt128>.IntroSort
	|
	|-RVA: 0x7FEB0F4 Offset: 0x7FEB0F4 VA: 0x7FEB0F4
	|-ArraySortHelper<ushort>.IntroSort
	|
	|-RVA: 0x7FECFC8 Offset: 0x7FECFC8 VA: 0x7FECFC8
	|-ArraySortHelper<uint>.IntroSort
	|
	|-RVA: 0x7FEEE9C Offset: 0x7FEEE9C VA: 0x7FEEE9C
	|-ArraySortHelper<UInt32Enum>.IntroSort
	|
	|-RVA: 0x7FF0D70 Offset: 0x7FF0D70 VA: 0x7FF0D70
	|-ArraySortHelper<ulong>.IntroSort
	|
	|-RVA: 0x7FF2C60 Offset: 0x7FF2C60 VA: 0x7FF2C60
	|-ArraySortHelper<Vector2>.IntroSort
	|
	|-RVA: 0x7FF4B9C Offset: 0x7FF4B9C VA: 0x7FF4B9C
	|-ArraySortHelper<Vector2Int>.IntroSort
	|
	|-RVA: 0x7FF6B3C Offset: 0x7FF6B3C VA: 0x7FF6B3C
	|-ArraySortHelper<Vector3>.IntroSort
	|
	|-RVA: 0x7FF8C00 Offset: 0x7FF8C00 VA: 0x7FF8C00
	|-ArraySortHelper<Vector4>.IntroSort
	|
	|-RVA: 0x7FFAC14 Offset: 0x7FFAC14 VA: 0x7FFAC14
	|-ArraySortHelper<VertexAttributeDescriptor>.IntroSort
	|
	|-RVA: 0x7FFD6E4 Offset: 0x7FFD6E4 VA: 0x7FFD6E4
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.IntroSort
	|
	|-RVA: 0x8000894 Offset: 0x8000894 VA: 0x8000894
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.IntroSort
	|
	|-RVA: 0x80028AC Offset: 0x80028AC VA: 0x80028AC
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.IntroSort
	|
	|-RVA: 0x8004A80 Offset: 0x8004A80 VA: 0x8004A80
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.IntroSort
	|
	|-RVA: 0x8006B5C Offset: 0x8006B5C VA: 0x8006B5C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.IntroSort
	|
	|-RVA: 0x8008D18 Offset: 0x8008D18 VA: 0x8008D18
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.IntroSort
	|
	|-RVA: 0x800AC5C Offset: 0x800AC5C VA: 0x800AC5C
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.IntroSort
	|
	|-RVA: 0x800CAF4 Offset: 0x800CAF4 VA: 0x800CAF4
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.IntroSort
	|
	|-RVA: 0x800EAE0 Offset: 0x800EAE0 VA: 0x800EAE0
	|-ArraySortHelper<LightmapStorage.RendererInfo>.IntroSort
	|
	|-RVA: 0x8010DE4 Offset: 0x8010DE4 VA: 0x8010DE4
	|-ArraySortHelper<ParticleSystem.Particle>.IntroSort
	|
	|-RVA: 0x8013314 Offset: 0x8013314 VA: 0x8013314
	|-ArraySortHelper<Player.MHCOMBHKKMK>.IntroSort
	|
	|-RVA: 0x8015480 Offset: 0x8015480 VA: 0x8015480
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.IntroSort
	|
	|-RVA: 0x8017360 Offset: 0x8017360 VA: 0x8017360
	|-ArraySortHelper<RegexCharClass.SingleRange>.IntroSort
	|
	|-RVA: 0x80193D8 Offset: 0x80193D8 VA: 0x80193D8
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.IntroSort
	|
	|-RVA: 0x801B498 Offset: 0x801B498 VA: 0x801B498
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.IntroSort
	|
	|-RVA: 0x801D61C Offset: 0x801D61C VA: 0x801D61C
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.IntroSort
	|
	|-RVA: 0x801F61C Offset: 0x801F61C VA: 0x801F61C
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.IntroSort
	|
	|-RVA: 0x8021694 Offset: 0x8021694 VA: 0x8021694
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.IntroSort
	|
	|-RVA: 0x8023680 Offset: 0x8023680 VA: 0x8023680
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.IntroSort
	|
	|-RVA: 0x8194844 Offset: 0x8194844 VA: 0x8194844
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.IntroSort
	*/

	// RVA: -1 Offset: -1
	private static int PickPivotAndPartition(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B83624 Offset: 0x7B83624 VA: 0x7B83624
	|-ArraySortHelper<ArraySegment<byte>>.PickPivotAndPartition
	|
	|-RVA: 0x7B85634 Offset: 0x7B85634 VA: 0x7B85634
	|-ArraySortHelper<IntervalTree.Entry<object>>.PickPivotAndPartition
	|
	|-RVA: 0x7B87698 Offset: 0x7B87698 VA: 0x7B87698
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7B89588 Offset: 0x7B89588 VA: 0x7B89588
	|-ArraySortHelper<KeyValuePair<byte, uint>>.PickPivotAndPartition
	|
	|-RVA: 0x7CD0E14 Offset: 0x7CD0E14 VA: 0x7CD0E14
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CD2D04 Offset: 0x7CD2D04 VA: 0x7CD2D04
	|-ArraySortHelper<KeyValuePair<int, bool>>.PickPivotAndPartition
	|
	|-RVA: 0x7CD4C2C Offset: 0x7CD4C2C VA: 0x7CD4C2C
	|-ArraySortHelper<KeyValuePair<int, short>>.PickPivotAndPartition
	|
	|-RVA: 0x7CD6B54 Offset: 0x7CD6B54 VA: 0x7CD6B54
	|-ArraySortHelper<KeyValuePair<int, int>>.PickPivotAndPartition
	|
	|-RVA: 0x7CD8B34 Offset: 0x7CD8B34 VA: 0x7CD8B34
	|-ArraySortHelper<KeyValuePair<int, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CDA9CC Offset: 0x7CDA9CC VA: 0x7CDA9CC
	|-ArraySortHelper<KeyValuePair<int, uint>>.PickPivotAndPartition
	|
	|-RVA: 0x7CDC9AC Offset: 0x7CDC9AC VA: 0x7CDC9AC
	|-ArraySortHelper<KeyValuePair<long, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CDE8F0 Offset: 0x7CDE8F0 VA: 0x7CDE8F0
	|-ArraySortHelper<KeyValuePair<object, bool>>.PickPivotAndPartition
	|
	|-RVA: 0x7CE0834 Offset: 0x7CE0834 VA: 0x7CE0834
	|-ArraySortHelper<KeyValuePair<object, int>>.PickPivotAndPartition
	|
	|-RVA: 0x7CE2778 Offset: 0x7CE2778 VA: 0x7CE2778
	|-ArraySortHelper<KeyValuePair<object, long>>.PickPivotAndPartition
	|
	|-RVA: 0x7CE46BC Offset: 0x7CE46BC VA: 0x7CE46BC
	|-ArraySortHelper<KeyValuePair<object, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CE660C Offset: 0x7CE660C VA: 0x7CE660C
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CE855C Offset: 0x7CE855C VA: 0x7CE855C
	|-ArraySortHelper<KeyValuePair<float, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CEA3F4 Offset: 0x7CEA3F4 VA: 0x7CEA3F4
	|-ArraySortHelper<KeyValuePair<uint, bool>>.PickPivotAndPartition
	|
	|-RVA: 0x7CEC31C Offset: 0x7CEC31C VA: 0x7CEC31C
	|-ArraySortHelper<KeyValuePair<uint, int>>.PickPivotAndPartition
	|
	|-RVA: 0x7CEE2FC Offset: 0x7CEE2FC VA: 0x7CEE2FC
	|-ArraySortHelper<KeyValuePair<uint, object>>.PickPivotAndPartition
	|
	|-RVA: 0x7CF0194 Offset: 0x7CF0194 VA: 0x7CF0194
	|-ArraySortHelper<KeyValuePair<uint, uint>>.PickPivotAndPartition
	|
	|-RVA: 0x7CF2134 Offset: 0x7CF2134 VA: 0x7CF2134
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.PickPivotAndPartition
	|
	|-RVA: 0x7CF425C Offset: 0x7CF425C VA: 0x7CF425C
	|-ArraySortHelper<ValueTuple<object, object, float>>.PickPivotAndPartition
	|
	|-RVA: 0x7CF63DC Offset: 0x7CF63DC VA: 0x7CF63DC
	|-ArraySortHelper<AnimatorClipInfo>.PickPivotAndPartition
	|
	|-RVA: 0x7CF8360 Offset: 0x7CF8360 VA: 0x7CF8360
	|-ArraySortHelper<AnimatorClipInfoEx>.PickPivotAndPartition
	|
	|-RVA: 0x7CFA470 Offset: 0x7CFA470 VA: 0x7CFA470
	|-ArraySortHelper<BoneWeight>.PickPivotAndPartition
	|
	|-RVA: 0x7CFC450 Offset: 0x7CFC450 VA: 0x7CFC450
	|-ArraySortHelper<bool>.PickPivotAndPartition
	|
	|-RVA: 0x7CFE3F8 Offset: 0x7CFE3F8 VA: 0x7CFE3F8
	|-ArraySortHelper<Bounds>.PickPivotAndPartition
	|
	|-RVA: 0x7D004F8 Offset: 0x7D004F8 VA: 0x7D004F8
	|-ArraySortHelper<byte>.PickPivotAndPartition
	|
	|-RVA: 0x7D023E8 Offset: 0x7D023E8 VA: 0x7D023E8
	|-ArraySortHelper<char>.PickPivotAndPartition
	|
	|-RVA: 0x7D0434C Offset: 0x7D0434C VA: 0x7D0434C
	|-ArraySortHelper<Color>.PickPivotAndPartition
	|
	|-RVA: 0x7D06350 Offset: 0x7D06350 VA: 0x7D06350
	|-ArraySortHelper<Color32>.PickPivotAndPartition
	|
	|-RVA: 0x7D08470 Offset: 0x7D08470 VA: 0x7D08470
	|-ArraySortHelper<CombineInstance>.PickPivotAndPartition
	|
	|-RVA: 0x7D0A810 Offset: 0x7D0A810 VA: 0x7D0A810
	|-ArraySortHelper<ConstraintSource>.PickPivotAndPartition
	|
	|-RVA: 0x7E6EE20 Offset: 0x7E6EE20 VA: 0x7E6EE20
	|-ArraySortHelper<double>.PickPivotAndPartition
	|
	|-RVA: 0x7E70E70 Offset: 0x7E70E70 VA: 0x7E70E70
	|-ArraySortHelper<EntityInfo>.PickPivotAndPartition
	|
	|-RVA: 0x7E72EB8 Offset: 0x7E72EB8 VA: 0x7E72EB8
	|-ArraySortHelper<FCoroutine>.PickPivotAndPartition
	|
	|-RVA: 0x7E74E14 Offset: 0x7E74E14 VA: 0x7E74E14
	|-ArraySortHelper<Frame>.PickPivotAndPartition
	|
	|-RVA: 0x7E76F5C Offset: 0x7E76F5C VA: 0x7E76F5C
	|-ArraySortHelper<HMGPJFPFGNN>.PickPivotAndPartition
	|
	|-RVA: 0x7E79044 Offset: 0x7E79044 VA: 0x7E79044
	|-ArraySortHelper<short>.PickPivotAndPartition
	|
	|-RVA: 0x7E7AF18 Offset: 0x7E7AF18 VA: 0x7E7AF18
	|-ArraySortHelper<int>.PickPivotAndPartition
	|
	|-RVA: 0x7E7CDEC Offset: 0x7E7CDEC VA: 0x7E7CDEC
	|-ArraySortHelper<Int32Enum>.PickPivotAndPartition
	|
	|-RVA: 0x7E7ECC0 Offset: 0x7E7ECC0 VA: 0x7E7ECC0
	|-ArraySortHelper<long>.PickPivotAndPartition
	|
	|-RVA: 0x7E80BAC Offset: 0x7E80BAC VA: 0x7E80BAC
	|-ArraySortHelper<IntPtr>.PickPivotAndPartition
	|
	|-RVA: 0x7E82AE4 Offset: 0x7E82AE4 VA: 0x7E82AE4
	|-ArraySortHelper<IntervalNode>.PickPivotAndPartition
	|
	|-RVA: 0x7E84BB4 Offset: 0x7E84BB4 VA: 0x7E84BB4
	|-ArraySortHelper<IntervalTreeNode>.PickPivotAndPartition
	|
	|-RVA: 0x7E86D98 Offset: 0x7E86D98 VA: 0x7E86D98
	|-ArraySortHelper<Matrix4x4>.PickPivotAndPartition
	|
	|-RVA: 0x7E88F1C Offset: 0x7E88F1C VA: 0x7E88F1C
	|-ArraySortHelper<object>.PickPivotAndPartition
	|
	|-RVA: 0x7E8AF04 Offset: 0x7E8AF04 VA: 0x7E8AF04
	|-ArraySortHelper<Playable>.PickPivotAndPartition
	|
	|-RVA: 0x7E8CFC8 Offset: 0x7E8CFC8 VA: 0x7E8CFC8
	|-ArraySortHelper<PlayableBinding>.PickPivotAndPartition
	|
	|-RVA: 0x7E8F164 Offset: 0x7E8F164 VA: 0x7E8F164
	|-ArraySortHelper<PropertyMetadata>.PickPivotAndPartition
	|
	|-RVA: 0x7E91408 Offset: 0x7E91408 VA: 0x7E91408
	|-ArraySortHelper<PropertyMetadata>.PickPivotAndPartition
	|
	|-RVA: 0x7E93600 Offset: 0x7E93600 VA: 0x7E93600
	|-ArraySortHelper<Quaternion>.PickPivotAndPartition
	|
	|-RVA: 0x7E956FC Offset: 0x7E956FC VA: 0x7E956FC
	|-ArraySortHelper<RaycastHit>.PickPivotAndPartition
	|
	|-RVA: 0x7E97930 Offset: 0x7E97930 VA: 0x7E97930
	|-ArraySortHelper<RaycastHit2D>.PickPivotAndPartition
	|
	|-RVA: 0x7E99AAC Offset: 0x7E99AAC VA: 0x7E99AAC
	|-ArraySortHelper<Rect>.PickPivotAndPartition
	|
	|-RVA: 0x7E9BA98 Offset: 0x7E9BA98 VA: 0x7E9BA98
	|-ArraySortHelper<ResourceID>.PickPivotAndPartition
	|
	|-RVA: 0x7E9D978 Offset: 0x7E9D978 VA: 0x7E9D978
	|-ArraySortHelper<sbyte>.PickPivotAndPartition
	|
	|-RVA: 0x7E9F868 Offset: 0x7E9F868 VA: 0x7E9F868
	|-ArraySortHelper<Scene>.PickPivotAndPartition
	|
	|-RVA: 0x7EA1734 Offset: 0x7EA1734 VA: 0x7EA1734
	|-ArraySortHelper<float>.PickPivotAndPartition
	|
	|-RVA: 0x7EA3850 Offset: 0x7EA3850 VA: 0x7EA3850
	|-ArraySortHelper<SphericalHarmonicsL2>.PickPivotAndPartition
	|
	|-RVA: 0x7EA5C7C Offset: 0x7EA5C7C VA: 0x7EA5C7C
	|-ArraySortHelper<SubMeshDescriptor>.PickPivotAndPartition
	|
	|-RVA: 0x7EA7EB0 Offset: 0x7EA7EB0 VA: 0x7EA7EB0
	|-ArraySortHelper<SubmeshInstruction>.PickPivotAndPartition
	|
	|-RVA: 0x7EAA104 Offset: 0x7EAA104 VA: 0x7EAA104
	|-ArraySortHelper<UGCBytecodeInstruction>.PickPivotAndPartition
	|
	|-RVA: 0x7FE738C Offset: 0x7FE738C VA: 0x7FE738C
	|-ArraySortHelper<UIVertex>.PickPivotAndPartition
	|
	|-RVA: 0x7FE96DC Offset: 0x7FE96DC VA: 0x7FE96DC
	|-ArraySortHelper<UInt128>.PickPivotAndPartition
	|
	|-RVA: 0x7FEB678 Offset: 0x7FEB678 VA: 0x7FEB678
	|-ArraySortHelper<ushort>.PickPivotAndPartition
	|
	|-RVA: 0x7FED54C Offset: 0x7FED54C VA: 0x7FED54C
	|-ArraySortHelper<uint>.PickPivotAndPartition
	|
	|-RVA: 0x7FEF420 Offset: 0x7FEF420 VA: 0x7FEF420
	|-ArraySortHelper<UInt32Enum>.PickPivotAndPartition
	|
	|-RVA: 0x7FF12F4 Offset: 0x7FF12F4 VA: 0x7FF12F4
	|-ArraySortHelper<ulong>.PickPivotAndPartition
	|
	|-RVA: 0x7FF31E4 Offset: 0x7FF31E4 VA: 0x7FF31E4
	|-ArraySortHelper<Vector2>.PickPivotAndPartition
	|
	|-RVA: 0x7FF5120 Offset: 0x7FF5120 VA: 0x7FF5120
	|-ArraySortHelper<Vector2Int>.PickPivotAndPartition
	|
	|-RVA: 0x7FF70C0 Offset: 0x7FF70C0 VA: 0x7FF70C0
	|-ArraySortHelper<Vector3>.PickPivotAndPartition
	|
	|-RVA: 0x7FF9184 Offset: 0x7FF9184 VA: 0x7FF9184
	|-ArraySortHelper<Vector4>.PickPivotAndPartition
	|
	|-RVA: 0x7FFB198 Offset: 0x7FFB198 VA: 0x7FFB198
	|-ArraySortHelper<VertexAttributeDescriptor>.PickPivotAndPartition
	|
	|-RVA: 0x7FFDF2C Offset: 0x7FFDF2C VA: 0x7FFDF2C
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.PickPivotAndPartition
	|
	|-RVA: 0x8000E18 Offset: 0x8000E18 VA: 0x8000E18
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.PickPivotAndPartition
	|
	|-RVA: 0x8002E30 Offset: 0x8002E30 VA: 0x8002E30
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.PickPivotAndPartition
	|
	|-RVA: 0x8005004 Offset: 0x8005004 VA: 0x8005004
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.PickPivotAndPartition
	|
	|-RVA: 0x80070E0 Offset: 0x80070E0 VA: 0x80070E0
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.PickPivotAndPartition
	|
	|-RVA: 0x800929C Offset: 0x800929C VA: 0x800929C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.PickPivotAndPartition
	|
	|-RVA: 0x800B1E0 Offset: 0x800B1E0 VA: 0x800B1E0
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.PickPivotAndPartition
	|
	|-RVA: 0x800D078 Offset: 0x800D078 VA: 0x800D078
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.PickPivotAndPartition
	|
	|-RVA: 0x800F064 Offset: 0x800F064 VA: 0x800F064
	|-ArraySortHelper<LightmapStorage.RendererInfo>.PickPivotAndPartition
	|
	|-RVA: 0x8011368 Offset: 0x8011368 VA: 0x8011368
	|-ArraySortHelper<ParticleSystem.Particle>.PickPivotAndPartition
	|
	|-RVA: 0x8013898 Offset: 0x8013898 VA: 0x8013898
	|-ArraySortHelper<Player.MHCOMBHKKMK>.PickPivotAndPartition
	|
	|-RVA: 0x8015A04 Offset: 0x8015A04 VA: 0x8015A04
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.PickPivotAndPartition
	|
	|-RVA: 0x80178E4 Offset: 0x80178E4 VA: 0x80178E4
	|-ArraySortHelper<RegexCharClass.SingleRange>.PickPivotAndPartition
	|
	|-RVA: 0x801995C Offset: 0x801995C VA: 0x801995C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.PickPivotAndPartition
	|
	|-RVA: 0x801BA1C Offset: 0x801BA1C VA: 0x801BA1C
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.PickPivotAndPartition
	|
	|-RVA: 0x801DBA0 Offset: 0x801DBA0 VA: 0x801DBA0
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.PickPivotAndPartition
	|
	|-RVA: 0x801FBA0 Offset: 0x801FBA0 VA: 0x801FBA0
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.PickPivotAndPartition
	|
	|-RVA: 0x8021C18 Offset: 0x8021C18 VA: 0x8021C18
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.PickPivotAndPartition
	|
	|-RVA: 0x8023C04 Offset: 0x8023C04 VA: 0x8023C04
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.PickPivotAndPartition
	|
	|-RVA: 0x8194DC8 Offset: 0x8194DC8 VA: 0x8194DC8
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.PickPivotAndPartition
	*/

	// RVA: -1 Offset: -1
	private static void Heapsort(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B83B04 Offset: 0x7B83B04 VA: 0x7B83B04
	|-ArraySortHelper<ArraySegment<byte>>.Heapsort
	|
	|-RVA: 0x7B85B9C Offset: 0x7B85B9C VA: 0x7B85B9C
	|-ArraySortHelper<IntervalTree.Entry<object>>.Heapsort
	|
	|-RVA: 0x7B87BC4 Offset: 0x7B87BC4 VA: 0x7B87BC4
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.Heapsort
	|
	|-RVA: 0x7B89B1C Offset: 0x7B89B1C VA: 0x7B89B1C
	|-ArraySortHelper<KeyValuePair<byte, uint>>.Heapsort
	|
	|-RVA: 0x7CD1340 Offset: 0x7CD1340 VA: 0x7CD1340
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.Heapsort
	|
	|-RVA: 0x7CD3298 Offset: 0x7CD3298 VA: 0x7CD3298
	|-ArraySortHelper<KeyValuePair<int, bool>>.Heapsort
	|
	|-RVA: 0x7CD51C0 Offset: 0x7CD51C0 VA: 0x7CD51C0
	|-ArraySortHelper<KeyValuePair<int, short>>.Heapsort
	|
	|-RVA: 0x7CD70E8 Offset: 0x7CD70E8 VA: 0x7CD70E8
	|-ArraySortHelper<KeyValuePair<int, int>>.Heapsort
	|
	|-RVA: 0x7CD9014 Offset: 0x7CD9014 VA: 0x7CD9014
	|-ArraySortHelper<KeyValuePair<int, object>>.Heapsort
	|
	|-RVA: 0x7CDAF60 Offset: 0x7CDAF60 VA: 0x7CDAF60
	|-ArraySortHelper<KeyValuePair<int, uint>>.Heapsort
	|
	|-RVA: 0x7CDCE8C Offset: 0x7CDCE8C VA: 0x7CDCE8C
	|-ArraySortHelper<KeyValuePair<long, object>>.Heapsort
	|
	|-RVA: 0x7CDEDD0 Offset: 0x7CDEDD0 VA: 0x7CDEDD0
	|-ArraySortHelper<KeyValuePair<object, bool>>.Heapsort
	|
	|-RVA: 0x7CE0D14 Offset: 0x7CE0D14 VA: 0x7CE0D14
	|-ArraySortHelper<KeyValuePair<object, int>>.Heapsort
	|
	|-RVA: 0x7CE2C58 Offset: 0x7CE2C58 VA: 0x7CE2C58
	|-ArraySortHelper<KeyValuePair<object, long>>.Heapsort
	|
	|-RVA: 0x7CE4B9C Offset: 0x7CE4B9C VA: 0x7CE4B9C
	|-ArraySortHelper<KeyValuePair<object, object>>.Heapsort
	|
	|-RVA: 0x7CE6AEC Offset: 0x7CE6AEC VA: 0x7CE6AEC
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.Heapsort
	|
	|-RVA: 0x7CE8A3C Offset: 0x7CE8A3C VA: 0x7CE8A3C
	|-ArraySortHelper<KeyValuePair<float, object>>.Heapsort
	|
	|-RVA: 0x7CEA988 Offset: 0x7CEA988 VA: 0x7CEA988
	|-ArraySortHelper<KeyValuePair<uint, bool>>.Heapsort
	|
	|-RVA: 0x7CEC8B0 Offset: 0x7CEC8B0 VA: 0x7CEC8B0
	|-ArraySortHelper<KeyValuePair<uint, int>>.Heapsort
	|
	|-RVA: 0x7CEE7DC Offset: 0x7CEE7DC VA: 0x7CEE7DC
	|-ArraySortHelper<KeyValuePair<uint, object>>.Heapsort
	|
	|-RVA: 0x7CF0728 Offset: 0x7CF0728 VA: 0x7CF0728
	|-ArraySortHelper<KeyValuePair<uint, uint>>.Heapsort
	|
	|-RVA: 0x7CF270C Offset: 0x7CF270C VA: 0x7CF270C
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.Heapsort
	|
	|-RVA: 0x7CF4918 Offset: 0x7CF4918 VA: 0x7CF4918
	|-ArraySortHelper<ValueTuple<object, object, float>>.Heapsort
	|
	|-RVA: 0x7CF6970 Offset: 0x7CF6970 VA: 0x7CF6970
	|-ArraySortHelper<AnimatorClipInfo>.Heapsort
	|
	|-RVA: 0x7CF89B4 Offset: 0x7CF89B4 VA: 0x7CF89B4
	|-ArraySortHelper<AnimatorClipInfoEx>.Heapsort
	|
	|-RVA: 0x7CFAA64 Offset: 0x7CFAA64 VA: 0x7CFAA64
	|-ArraySortHelper<BoneWeight>.Heapsort
	|
	|-RVA: 0x7CFC9C0 Offset: 0x7CFC9C0 VA: 0x7CFC9C0
	|-ArraySortHelper<bool>.Heapsort
	|
	|-RVA: 0x7CFEA6C Offset: 0x7CFEA6C VA: 0x7CFEA6C
	|-ArraySortHelper<Bounds>.Heapsort
	|
	|-RVA: 0x7D00A8C Offset: 0x7D00A8C VA: 0x7D00A8C
	|-ArraySortHelper<byte>.Heapsort
	|
	|-RVA: 0x7D02954 Offset: 0x7D02954 VA: 0x7D02954
	|-ArraySortHelper<char>.Heapsort
	|
	|-RVA: 0x7D04924 Offset: 0x7D04924 VA: 0x7D04924
	|-ArraySortHelper<Color>.Heapsort
	|
	|-RVA: 0x7D068E4 Offset: 0x7D068E4 VA: 0x7D068E4
	|-ArraySortHelper<Color32>.Heapsort
	|
	|-RVA: 0x7D08BCC Offset: 0x7D08BCC VA: 0x7D08BCC
	|-ArraySortHelper<CombineInstance>.Heapsort
	|
	|-RVA: 0x7D0ACF0 Offset: 0x7D0ACF0 VA: 0x7D0ACF0
	|-ArraySortHelper<ConstraintSource>.Heapsort
	|
	|-RVA: 0x7E6F384 Offset: 0x7E6F384 VA: 0x7E6F384
	|-ArraySortHelper<double>.Heapsort
	|
	|-RVA: 0x7E713D8 Offset: 0x7E713D8 VA: 0x7E713D8
	|-ArraySortHelper<EntityInfo>.Heapsort
	|
	|-RVA: 0x7E73398 Offset: 0x7E73398 VA: 0x7E73398
	|-ArraySortHelper<FCoroutine>.Heapsort
	|
	|-RVA: 0x7E75450 Offset: 0x7E75450 VA: 0x7E75450
	|-ArraySortHelper<Frame>.Heapsort
	|
	|-RVA: 0x7E775D0 Offset: 0x7E775D0 VA: 0x7E775D0
	|-ArraySortHelper<HMGPJFPFGNN>.Heapsort
	|
	|-RVA: 0x7E795B0 Offset: 0x7E795B0 VA: 0x7E795B0
	|-ArraySortHelper<short>.Heapsort
	|
	|-RVA: 0x7E7B484 Offset: 0x7E7B484 VA: 0x7E7B484
	|-ArraySortHelper<int>.Heapsort
	|
	|-RVA: 0x7E7D358 Offset: 0x7E7D358 VA: 0x7E7D358
	|-ArraySortHelper<Int32Enum>.Heapsort
	|
	|-RVA: 0x7E7F22C Offset: 0x7E7F22C VA: 0x7E7F22C
	|-ArraySortHelper<long>.Heapsort
	|
	|-RVA: 0x7E81140 Offset: 0x7E81140 VA: 0x7E81140
	|-ArraySortHelper<IntPtr>.Heapsort
	|
	|-RVA: 0x7E83108 Offset: 0x7E83108 VA: 0x7E83108
	|-ArraySortHelper<IntervalNode>.Heapsort
	|
	|-RVA: 0x7E85228 Offset: 0x7E85228 VA: 0x7E85228
	|-ArraySortHelper<IntervalTreeNode>.Heapsort
	|
	|-RVA: 0x7E87410 Offset: 0x7E87410 VA: 0x7E87410
	|-ArraySortHelper<Matrix4x4>.Heapsort
	|
	|-RVA: 0x7E89510 Offset: 0x7E89510 VA: 0x7E89510
	|-ArraySortHelper<object>.Heapsort
	|
	|-RVA: 0x7E8B528 Offset: 0x7E8B528 VA: 0x7E8B528
	|-ArraySortHelper<Playable>.Heapsort
	|
	|-RVA: 0x7E8D604 Offset: 0x7E8D604 VA: 0x7E8D604
	|-ArraySortHelper<PlayableBinding>.Heapsort
	|
	|-RVA: 0x7E8F820 Offset: 0x7E8F820 VA: 0x7E8F820
	|-ArraySortHelper<PropertyMetadata>.Heapsort
	|
	|-RVA: 0x7E91AC4 Offset: 0x7E91AC4 VA: 0x7E91AC4
	|-ArraySortHelper<PropertyMetadata>.Heapsort
	|
	|-RVA: 0x7E93BD8 Offset: 0x7E93BD8 VA: 0x7E93BD8
	|-ArraySortHelper<Quaternion>.Heapsort
	|
	|-RVA: 0x7E95DAC Offset: 0x7E95DAC VA: 0x7E95DAC
	|-ArraySortHelper<RaycastHit>.Heapsort
	|
	|-RVA: 0x7E97FA8 Offset: 0x7E97FA8 VA: 0x7E97FA8
	|-ArraySortHelper<RaycastHit2D>.Heapsort
	|
	|-RVA: 0x7E9A084 Offset: 0x7E9A084 VA: 0x7E9A084
	|-ArraySortHelper<Rect>.Heapsort
	|
	|-RVA: 0x7E9C004 Offset: 0x7E9C004 VA: 0x7E9C004
	|-ArraySortHelper<ResourceID>.Heapsort
	|
	|-RVA: 0x7E9DF0C Offset: 0x7E9DF0C VA: 0x7E9DF0C
	|-ArraySortHelper<sbyte>.Heapsort
	|
	|-RVA: 0x7E9FDD4 Offset: 0x7E9FDD4 VA: 0x7E9FDD4
	|-ArraySortHelper<Scene>.Heapsort
	|
	|-RVA: 0x7EA1CAC Offset: 0x7EA1CAC VA: 0x7EA1CAC
	|-ArraySortHelper<float>.Heapsort
	|
	|-RVA: 0x7EA3FE4 Offset: 0x7EA3FE4 VA: 0x7EA3FE4
	|-ArraySortHelper<SphericalHarmonicsL2>.Heapsort
	|
	|-RVA: 0x7EA62F4 Offset: 0x7EA62F4 VA: 0x7EA62F4
	|-ArraySortHelper<SubMeshDescriptor>.Heapsort
	|
	|-RVA: 0x7EA8570 Offset: 0x7EA8570 VA: 0x7EA8570
	|-ArraySortHelper<SubmeshInstruction>.Heapsort
	|
	|-RVA: 0x7EAA778 Offset: 0x7EAA778 VA: 0x7EAA778
	|-ArraySortHelper<UGCBytecodeInstruction>.Heapsort
	|
	|-RVA: 0x7FE7B20 Offset: 0x7FE7B20 VA: 0x7FE7B20
	|-ArraySortHelper<UIVertex>.Heapsort
	|
	|-RVA: 0x7FE9CC4 Offset: 0x7FE9CC4 VA: 0x7FE9CC4
	|-ArraySortHelper<UInt128>.Heapsort
	|
	|-RVA: 0x7FEBBE4 Offset: 0x7FEBBE4 VA: 0x7FEBBE4
	|-ArraySortHelper<ushort>.Heapsort
	|
	|-RVA: 0x7FEDAB8 Offset: 0x7FEDAB8 VA: 0x7FEDAB8
	|-ArraySortHelper<uint>.Heapsort
	|
	|-RVA: 0x7FEF98C Offset: 0x7FEF98C VA: 0x7FEF98C
	|-ArraySortHelper<UInt32Enum>.Heapsort
	|
	|-RVA: 0x7FF1860 Offset: 0x7FF1860 VA: 0x7FF1860
	|-ArraySortHelper<ulong>.Heapsort
	|
	|-RVA: 0x7FF3774 Offset: 0x7FF3774 VA: 0x7FF3774
	|-ArraySortHelper<Vector2>.Heapsort
	|
	|-RVA: 0x7FF56B4 Offset: 0x7FF56B4 VA: 0x7FF56B4
	|-ArraySortHelper<Vector2Int>.Heapsort
	|
	|-RVA: 0x7FF76C8 Offset: 0x7FF76C8 VA: 0x7FF76C8
	|-ArraySortHelper<Vector3>.Heapsort
	|
	|-RVA: 0x7FF975C Offset: 0x7FF975C VA: 0x7FF975C
	|-ArraySortHelper<Vector4>.Heapsort
	|
	|-RVA: 0x7FFB7BC Offset: 0x7FFB7BC VA: 0x7FFB7BC
	|-ArraySortHelper<VertexAttributeDescriptor>.Heapsort
	|
	|-RVA: 0x7FFE98C Offset: 0x7FFE98C VA: 0x7FFE98C
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.Heapsort
	|
	|-RVA: 0x80012F8 Offset: 0x80012F8 VA: 0x80012F8
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.Heapsort
	|
	|-RVA: 0x8003520 Offset: 0x8003520 VA: 0x8003520
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.Heapsort
	|
	|-RVA: 0x8005628 Offset: 0x8005628 VA: 0x8005628
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.Heapsort
	|
	|-RVA: 0x8007758 Offset: 0x8007758 VA: 0x8007758
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.Heapsort
	|
	|-RVA: 0x800977C Offset: 0x800977C VA: 0x800977C
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.Heapsort
	|
	|-RVA: 0x800B6C0 Offset: 0x800B6C0 VA: 0x800B6C0
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.Heapsort
	|
	|-RVA: 0x800D60C Offset: 0x800D60C VA: 0x800D60C
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.Heapsort
	|
	|-RVA: 0x800F6A0 Offset: 0x800F6A0 VA: 0x800F6A0
	|-ArraySortHelper<LightmapStorage.RendererInfo>.Heapsort
	|
	|-RVA: 0x8011B3C Offset: 0x8011B3C VA: 0x8011B3C
	|-ArraySortHelper<ParticleSystem.Particle>.Heapsort
	|
	|-RVA: 0x8013F58 Offset: 0x8013F58 VA: 0x8013F58
	|-ArraySortHelper<Player.MHCOMBHKKMK>.Heapsort
	|
	|-RVA: 0x8015F70 Offset: 0x8015F70 VA: 0x8015F70
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.Heapsort
	|
	|-RVA: 0x8017E78 Offset: 0x8017E78 VA: 0x8017E78
	|-ArraySortHelper<RegexCharClass.SingleRange>.Heapsort
	|
	|-RVA: 0x8019EC4 Offset: 0x8019EC4 VA: 0x8019EC4
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.Heapsort
	|
	|-RVA: 0x801C0D8 Offset: 0x801C0D8 VA: 0x801C0D8
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.Heapsort
	|
	|-RVA: 0x801E130 Offset: 0x801E130 VA: 0x801E130
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.Heapsort
	|
	|-RVA: 0x80201DC Offset: 0x80201DC VA: 0x80201DC
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.Heapsort
	|
	|-RVA: 0x80221AC Offset: 0x80221AC VA: 0x80221AC
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.Heapsort
	|
	|-RVA: 0x8024240 Offset: 0x8024240 VA: 0x8024240
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.Heapsort
	|
	|-RVA: 0x8195484 Offset: 0x8195484 VA: 0x8195484
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.Heapsort
	*/

	// RVA: -1 Offset: -1
	private static void DownHeap(T[] keys, int i, int n, int lo, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B83D64 Offset: 0x7B83D64 VA: 0x7B83D64
	|-ArraySortHelper<ArraySegment<byte>>.DownHeap
	|
	|-RVA: 0x7B85DFC Offset: 0x7B85DFC VA: 0x7B85DFC
	|-ArraySortHelper<IntervalTree.Entry<object>>.DownHeap
	|
	|-RVA: 0x7B87E24 Offset: 0x7B87E24 VA: 0x7B87E24
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.DownHeap
	|
	|-RVA: 0x7B89DCC Offset: 0x7B89DCC VA: 0x7B89DCC
	|-ArraySortHelper<KeyValuePair<byte, uint>>.DownHeap
	|
	|-RVA: 0x7CD15A0 Offset: 0x7CD15A0 VA: 0x7CD15A0
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.DownHeap
	|
	|-RVA: 0x7CD3548 Offset: 0x7CD3548 VA: 0x7CD3548
	|-ArraySortHelper<KeyValuePair<int, bool>>.DownHeap
	|
	|-RVA: 0x7CD5470 Offset: 0x7CD5470 VA: 0x7CD5470
	|-ArraySortHelper<KeyValuePair<int, short>>.DownHeap
	|
	|-RVA: 0x7CD7398 Offset: 0x7CD7398 VA: 0x7CD7398
	|-ArraySortHelper<KeyValuePair<int, int>>.DownHeap
	|
	|-RVA: 0x7CD9274 Offset: 0x7CD9274 VA: 0x7CD9274
	|-ArraySortHelper<KeyValuePair<int, object>>.DownHeap
	|
	|-RVA: 0x7CDB210 Offset: 0x7CDB210 VA: 0x7CDB210
	|-ArraySortHelper<KeyValuePair<int, uint>>.DownHeap
	|
	|-RVA: 0x7CDD0EC Offset: 0x7CDD0EC VA: 0x7CDD0EC
	|-ArraySortHelper<KeyValuePair<long, object>>.DownHeap
	|
	|-RVA: 0x7CDF030 Offset: 0x7CDF030 VA: 0x7CDF030
	|-ArraySortHelper<KeyValuePair<object, bool>>.DownHeap
	|
	|-RVA: 0x7CE0F74 Offset: 0x7CE0F74 VA: 0x7CE0F74
	|-ArraySortHelper<KeyValuePair<object, int>>.DownHeap
	|
	|-RVA: 0x7CE2EB8 Offset: 0x7CE2EB8 VA: 0x7CE2EB8
	|-ArraySortHelper<KeyValuePair<object, long>>.DownHeap
	|
	|-RVA: 0x7CE4DFC Offset: 0x7CE4DFC VA: 0x7CE4DFC
	|-ArraySortHelper<KeyValuePair<object, object>>.DownHeap
	|
	|-RVA: 0x7CE6D4C Offset: 0x7CE6D4C VA: 0x7CE6D4C
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.DownHeap
	|
	|-RVA: 0x7CE8C9C Offset: 0x7CE8C9C VA: 0x7CE8C9C
	|-ArraySortHelper<KeyValuePair<float, object>>.DownHeap
	|
	|-RVA: 0x7CEAC38 Offset: 0x7CEAC38 VA: 0x7CEAC38
	|-ArraySortHelper<KeyValuePair<uint, bool>>.DownHeap
	|
	|-RVA: 0x7CECB60 Offset: 0x7CECB60 VA: 0x7CECB60
	|-ArraySortHelper<KeyValuePair<uint, int>>.DownHeap
	|
	|-RVA: 0x7CEEA3C Offset: 0x7CEEA3C VA: 0x7CEEA3C
	|-ArraySortHelper<KeyValuePair<uint, object>>.DownHeap
	|
	|-RVA: 0x7CF09D8 Offset: 0x7CF09D8 VA: 0x7CF09D8
	|-ArraySortHelper<KeyValuePair<uint, uint>>.DownHeap
	|
	|-RVA: 0x7CF29BC Offset: 0x7CF29BC VA: 0x7CF29BC
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.DownHeap
	|
	|-RVA: 0x7CF4C18 Offset: 0x7CF4C18 VA: 0x7CF4C18
	|-ArraySortHelper<ValueTuple<object, object, float>>.DownHeap
	|
	|-RVA: 0x7CF6C20 Offset: 0x7CF6C20 VA: 0x7CF6C20
	|-ArraySortHelper<AnimatorClipInfo>.DownHeap
	|
	|-RVA: 0x7CF8C84 Offset: 0x7CF8C84 VA: 0x7CF8C84
	|-ArraySortHelper<AnimatorClipInfoEx>.DownHeap
	|
	|-RVA: 0x7CFAD34 Offset: 0x7CFAD34 VA: 0x7CFAD34
	|-ArraySortHelper<BoneWeight>.DownHeap
	|
	|-RVA: 0x7CFCC64 Offset: 0x7CFCC64 VA: 0x7CFCC64
	|-ArraySortHelper<bool>.DownHeap
	|
	|-RVA: 0x7CFED54 Offset: 0x7CFED54 VA: 0x7CFED54
	|-ArraySortHelper<Bounds>.DownHeap
	|
	|-RVA: 0x7D00D3C Offset: 0x7D00D3C VA: 0x7D00D3C
	|-ArraySortHelper<byte>.DownHeap
	|
	|-RVA: 0x7D02BF8 Offset: 0x7D02BF8 VA: 0x7D02BF8
	|-ArraySortHelper<char>.DownHeap
	|
	|-RVA: 0x7D04BD4 Offset: 0x7D04BD4 VA: 0x7D04BD4
	|-ArraySortHelper<Color>.DownHeap
	|
	|-RVA: 0x7D06B94 Offset: 0x7D06B94 VA: 0x7D06B94
	|-ArraySortHelper<Color32>.DownHeap
	|
	|-RVA: 0x7D08ED4 Offset: 0x7D08ED4 VA: 0x7D08ED4
	|-ArraySortHelper<CombineInstance>.DownHeap
	|
	|-RVA: 0x7D0AF50 Offset: 0x7D0AF50 VA: 0x7D0AF50
	|-ArraySortHelper<ConstraintSource>.DownHeap
	|
	|-RVA: 0x7E6F628 Offset: 0x7E6F628 VA: 0x7E6F628
	|-ArraySortHelper<double>.DownHeap
	|
	|-RVA: 0x7E71638 Offset: 0x7E71638 VA: 0x7E71638
	|-ArraySortHelper<EntityInfo>.DownHeap
	|
	|-RVA: 0x7E735F8 Offset: 0x7E735F8 VA: 0x7E735F8
	|-ArraySortHelper<FCoroutine>.DownHeap
	|
	|-RVA: 0x7E75738 Offset: 0x7E75738 VA: 0x7E75738
	|-ArraySortHelper<Frame>.DownHeap
	|
	|-RVA: 0x7E778B8 Offset: 0x7E778B8 VA: 0x7E778B8
	|-ArraySortHelper<HMGPJFPFGNN>.DownHeap
	|
	|-RVA: 0x7E79854 Offset: 0x7E79854 VA: 0x7E79854
	|-ArraySortHelper<short>.DownHeap
	|
	|-RVA: 0x7E7B728 Offset: 0x7E7B728 VA: 0x7E7B728
	|-ArraySortHelper<int>.DownHeap
	|
	|-RVA: 0x7E7D5FC Offset: 0x7E7D5FC VA: 0x7E7D5FC
	|-ArraySortHelper<Int32Enum>.DownHeap
	|
	|-RVA: 0x7E7F4D0 Offset: 0x7E7F4D0 VA: 0x7E7F4D0
	|-ArraySortHelper<long>.DownHeap
	|
	|-RVA: 0x7E813F0 Offset: 0x7E813F0 VA: 0x7E813F0
	|-ArraySortHelper<IntPtr>.DownHeap
	|
	|-RVA: 0x7E833B8 Offset: 0x7E833B8 VA: 0x7E833B8
	|-ArraySortHelper<IntervalNode>.DownHeap
	|
	|-RVA: 0x7E85510 Offset: 0x7E85510 VA: 0x7E85510
	|-ArraySortHelper<IntervalTreeNode>.DownHeap
	|
	|-RVA: 0x7E876F8 Offset: 0x7E876F8 VA: 0x7E876F8
	|-ArraySortHelper<Matrix4x4>.DownHeap
	|
	|-RVA: 0x7E897EC Offset: 0x7E897EC VA: 0x7E897EC
	|-ArraySortHelper<object>.DownHeap
	|
	|-RVA: 0x7E8B7D8 Offset: 0x7E8B7D8 VA: 0x7E8B7D8
	|-ArraySortHelper<Playable>.DownHeap
	|
	|-RVA: 0x7E8D8EC Offset: 0x7E8D8EC VA: 0x7E8D8EC
	|-ArraySortHelper<PlayableBinding>.DownHeap
	|
	|-RVA: 0x7E8FB20 Offset: 0x7E8FB20 VA: 0x7E8FB20
	|-ArraySortHelper<PropertyMetadata>.DownHeap
	|
	|-RVA: 0x7E91DC4 Offset: 0x7E91DC4 VA: 0x7E91DC4
	|-ArraySortHelper<PropertyMetadata>.DownHeap
	|
	|-RVA: 0x7E93E88 Offset: 0x7E93E88 VA: 0x7E93E88
	|-ArraySortHelper<Quaternion>.DownHeap
	|
	|-RVA: 0x7E9609C Offset: 0x7E9609C VA: 0x7E9609C
	|-ArraySortHelper<RaycastHit>.DownHeap
	|
	|-RVA: 0x7E98290 Offset: 0x7E98290 VA: 0x7E98290
	|-ArraySortHelper<RaycastHit2D>.DownHeap
	|
	|-RVA: 0x7E9A334 Offset: 0x7E9A334 VA: 0x7E9A334
	|-ArraySortHelper<Rect>.DownHeap
	|
	|-RVA: 0x7E9C2A8 Offset: 0x7E9C2A8 VA: 0x7E9C2A8
	|-ArraySortHelper<ResourceID>.DownHeap
	|
	|-RVA: 0x7E9E1BC Offset: 0x7E9E1BC VA: 0x7E9E1BC
	|-ArraySortHelper<sbyte>.DownHeap
	|
	|-RVA: 0x7EA0078 Offset: 0x7EA0078 VA: 0x7EA0078
	|-ArraySortHelper<Scene>.DownHeap
	|
	|-RVA: 0x7EA1F54 Offset: 0x7EA1F54 VA: 0x7EA1F54
	|-ArraySortHelper<float>.DownHeap
	|
	|-RVA: 0x7EA42EC Offset: 0x7EA42EC VA: 0x7EA42EC
	|-ArraySortHelper<SphericalHarmonicsL2>.DownHeap
	|
	|-RVA: 0x7EA65DC Offset: 0x7EA65DC VA: 0x7EA65DC
	|-ArraySortHelper<SubMeshDescriptor>.DownHeap
	|
	|-RVA: 0x7EA8870 Offset: 0x7EA8870 VA: 0x7EA8870
	|-ArraySortHelper<SubmeshInstruction>.DownHeap
	|
	|-RVA: 0x7EAAA60 Offset: 0x7EAAA60 VA: 0x7EAAA60
	|-ArraySortHelper<UGCBytecodeInstruction>.DownHeap
	|
	|-RVA: 0x7FE7E28 Offset: 0x7FE7E28 VA: 0x7FE7E28
	|-ArraySortHelper<UIVertex>.DownHeap
	|
	|-RVA: 0x7FE9F74 Offset: 0x7FE9F74 VA: 0x7FE9F74
	|-ArraySortHelper<UInt128>.DownHeap
	|
	|-RVA: 0x7FEBE88 Offset: 0x7FEBE88 VA: 0x7FEBE88
	|-ArraySortHelper<ushort>.DownHeap
	|
	|-RVA: 0x7FEDD5C Offset: 0x7FEDD5C VA: 0x7FEDD5C
	|-ArraySortHelper<uint>.DownHeap
	|
	|-RVA: 0x7FEFC30 Offset: 0x7FEFC30 VA: 0x7FEFC30
	|-ArraySortHelper<UInt32Enum>.DownHeap
	|
	|-RVA: 0x7FF1B04 Offset: 0x7FF1B04 VA: 0x7FF1B04
	|-ArraySortHelper<ulong>.DownHeap
	|
	|-RVA: 0x7FF3A18 Offset: 0x7FF3A18 VA: 0x7FF3A18
	|-ArraySortHelper<Vector2>.DownHeap
	|
	|-RVA: 0x7FF5964 Offset: 0x7FF5964 VA: 0x7FF5964
	|-ArraySortHelper<Vector2Int>.DownHeap
	|
	|-RVA: 0x7FF798C Offset: 0x7FF798C VA: 0x7FF798C
	|-ArraySortHelper<Vector3>.DownHeap
	|
	|-RVA: 0x7FF9A0C Offset: 0x7FF9A0C VA: 0x7FF9A0C
	|-ArraySortHelper<Vector4>.DownHeap
	|
	|-RVA: 0x7FFBA6C Offset: 0x7FFBA6C VA: 0x7FFBA6C
	|-ArraySortHelper<VertexAttributeDescriptor>.DownHeap
	|
	|-RVA: 0x7FFECF0 Offset: 0x7FFECF0 VA: 0x7FFECF0
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.DownHeap
	|
	|-RVA: 0x8001558 Offset: 0x8001558 VA: 0x8001558
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.DownHeap
	|
	|-RVA: 0x8003820 Offset: 0x8003820 VA: 0x8003820
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.DownHeap
	|
	|-RVA: 0x80058D8 Offset: 0x80058D8 VA: 0x80058D8
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.DownHeap
	|
	|-RVA: 0x8007A40 Offset: 0x8007A40 VA: 0x8007A40
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.DownHeap
	|
	|-RVA: 0x80099DC Offset: 0x80099DC VA: 0x80099DC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.DownHeap
	|
	|-RVA: 0x800B920 Offset: 0x800B920 VA: 0x800B920
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.DownHeap
	|
	|-RVA: 0x800D8BC Offset: 0x800D8BC VA: 0x800D8BC
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.DownHeap
	|
	|-RVA: 0x800F988 Offset: 0x800F988 VA: 0x800F988
	|-ArraySortHelper<LightmapStorage.RendererInfo>.DownHeap
	|
	|-RVA: 0x8011E54 Offset: 0x8011E54 VA: 0x8011E54
	|-ArraySortHelper<ParticleSystem.Particle>.DownHeap
	|
	|-RVA: 0x8014258 Offset: 0x8014258 VA: 0x8014258
	|-ArraySortHelper<Player.MHCOMBHKKMK>.DownHeap
	|
	|-RVA: 0x8016214 Offset: 0x8016214 VA: 0x8016214
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.DownHeap
	|
	|-RVA: 0x8018128 Offset: 0x8018128 VA: 0x8018128
	|-ArraySortHelper<RegexCharClass.SingleRange>.DownHeap
	|
	|-RVA: 0x801A124 Offset: 0x801A124 VA: 0x801A124
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.DownHeap
	|
	|-RVA: 0x801C3D8 Offset: 0x801C3D8 VA: 0x801C3D8
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.DownHeap
	|
	|-RVA: 0x801E3D4 Offset: 0x801E3D4 VA: 0x801E3D4
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.DownHeap
	|
	|-RVA: 0x80204C4 Offset: 0x80204C4 VA: 0x80204C4
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.DownHeap
	|
	|-RVA: 0x802245C Offset: 0x802245C VA: 0x802245C
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.DownHeap
	|
	|-RVA: 0x8024528 Offset: 0x8024528 VA: 0x8024528
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.DownHeap
	|
	|-RVA: 0x8195784 Offset: 0x8195784 VA: 0x8195784
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.DownHeap
	*/

	// RVA: -1 Offset: -1
	private static void InsertionSort(T[] keys, int lo, int hi, Comparison<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B83F80 Offset: 0x7B83F80 VA: 0x7B83F80
	|-ArraySortHelper<ArraySegment<byte>>.InsertionSort
	|
	|-RVA: 0x7B8606C Offset: 0x7B8606C VA: 0x7B8606C
	|-ArraySortHelper<IntervalTree.Entry<object>>.InsertionSort
	|
	|-RVA: 0x7B8804C Offset: 0x7B8804C VA: 0x7B8804C
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.InsertionSort
	|
	|-RVA: 0x7B89FB8 Offset: 0x7B89FB8 VA: 0x7B89FB8
	|-ArraySortHelper<KeyValuePair<byte, uint>>.InsertionSort
	|
	|-RVA: 0x7CD17C8 Offset: 0x7CD17C8 VA: 0x7CD17C8
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.InsertionSort
	|
	|-RVA: 0x7CD3734 Offset: 0x7CD3734 VA: 0x7CD3734
	|-ArraySortHelper<KeyValuePair<int, bool>>.InsertionSort
	|
	|-RVA: 0x7CD565C Offset: 0x7CD565C VA: 0x7CD565C
	|-ArraySortHelper<KeyValuePair<int, short>>.InsertionSort
	|
	|-RVA: 0x7CD7584 Offset: 0x7CD7584 VA: 0x7CD7584
	|-ArraySortHelper<KeyValuePair<int, int>>.InsertionSort
	|
	|-RVA: 0x7CD9490 Offset: 0x7CD9490 VA: 0x7CD9490
	|-ArraySortHelper<KeyValuePair<int, object>>.InsertionSort
	|
	|-RVA: 0x7CDB3FC Offset: 0x7CDB3FC VA: 0x7CDB3FC
	|-ArraySortHelper<KeyValuePair<int, uint>>.InsertionSort
	|
	|-RVA: 0x7CDD308 Offset: 0x7CDD308 VA: 0x7CDD308
	|-ArraySortHelper<KeyValuePair<long, object>>.InsertionSort
	|
	|-RVA: 0x7CDF24C Offset: 0x7CDF24C VA: 0x7CDF24C
	|-ArraySortHelper<KeyValuePair<object, bool>>.InsertionSort
	|
	|-RVA: 0x7CE1190 Offset: 0x7CE1190 VA: 0x7CE1190
	|-ArraySortHelper<KeyValuePair<object, int>>.InsertionSort
	|
	|-RVA: 0x7CE30D4 Offset: 0x7CE30D4 VA: 0x7CE30D4
	|-ArraySortHelper<KeyValuePair<object, long>>.InsertionSort
	|
	|-RVA: 0x7CE5018 Offset: 0x7CE5018 VA: 0x7CE5018
	|-ArraySortHelper<KeyValuePair<object, object>>.InsertionSort
	|
	|-RVA: 0x7CE6F68 Offset: 0x7CE6F68 VA: 0x7CE6F68
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.InsertionSort
	|
	|-RVA: 0x7CE8EB8 Offset: 0x7CE8EB8 VA: 0x7CE8EB8
	|-ArraySortHelper<KeyValuePair<float, object>>.InsertionSort
	|
	|-RVA: 0x7CEAE24 Offset: 0x7CEAE24 VA: 0x7CEAE24
	|-ArraySortHelper<KeyValuePair<uint, bool>>.InsertionSort
	|
	|-RVA: 0x7CECD4C Offset: 0x7CECD4C VA: 0x7CECD4C
	|-ArraySortHelper<KeyValuePair<uint, int>>.InsertionSort
	|
	|-RVA: 0x7CEEC58 Offset: 0x7CEEC58 VA: 0x7CEEC58
	|-ArraySortHelper<KeyValuePair<uint, object>>.InsertionSort
	|
	|-RVA: 0x7CF0BC4 Offset: 0x7CF0BC4 VA: 0x7CF0BC4
	|-ArraySortHelper<KeyValuePair<uint, uint>>.InsertionSort
	|
	|-RVA: 0x7CF2C04 Offset: 0x7CF2C04 VA: 0x7CF2C04
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.InsertionSort
	|
	|-RVA: 0x7CF4E80 Offset: 0x7CF4E80 VA: 0x7CF4E80
	|-ArraySortHelper<ValueTuple<object, object, float>>.InsertionSort
	|
	|-RVA: 0x7CF6E0C Offset: 0x7CF6E0C VA: 0x7CF6E0C
	|-ArraySortHelper<AnimatorClipInfo>.InsertionSort
	|
	|-RVA: 0x7CF8EC8 Offset: 0x7CF8EC8 VA: 0x7CF8EC8
	|-ArraySortHelper<AnimatorClipInfoEx>.InsertionSort
	|
	|-RVA: 0x7CFAF44 Offset: 0x7CFAF44 VA: 0x7CFAF44
	|-ArraySortHelper<BoneWeight>.InsertionSort
	|
	|-RVA: 0x7CFCE30 Offset: 0x7CFCE30 VA: 0x7CFCE30
	|-ArraySortHelper<bool>.InsertionSort
	|
	|-RVA: 0x7CFEFAC Offset: 0x7CFEFAC VA: 0x7CFEFAC
	|-ArraySortHelper<Bounds>.InsertionSort
	|
	|-RVA: 0x7D00F08 Offset: 0x7D00F08 VA: 0x7D00F08
	|-ArraySortHelper<byte>.InsertionSort
	|
	|-RVA: 0x7D02DDC Offset: 0x7D02DDC VA: 0x7D02DDC
	|-ArraySortHelper<char>.InsertionSort
	|
	|-RVA: 0x7D04E1C Offset: 0x7D04E1C VA: 0x7D04E1C
	|-ArraySortHelper<Color>.InsertionSort
	|
	|-RVA: 0x7D06D80 Offset: 0x7D06D80 VA: 0x7D06D80
	|-ArraySortHelper<Color32>.InsertionSort
	|
	|-RVA: 0x7D091B8 Offset: 0x7D091B8 VA: 0x7D091B8
	|-ArraySortHelper<CombineInstance>.InsertionSort
	|
	|-RVA: 0x7D0B16C Offset: 0x7D0B16C VA: 0x7D0B16C
	|-ArraySortHelper<ConstraintSource>.InsertionSort
	|
	|-RVA: 0x7E6F808 Offset: 0x7E6F808 VA: 0x7E6F808
	|-ArraySortHelper<double>.InsertionSort
	|
	|-RVA: 0x7E718A8 Offset: 0x7E718A8 VA: 0x7E718A8
	|-ArraySortHelper<EntityInfo>.InsertionSort
	|
	|-RVA: 0x7E73814 Offset: 0x7E73814 VA: 0x7E73814
	|-ArraySortHelper<FCoroutine>.InsertionSort
	|
	|-RVA: 0x7E75958 Offset: 0x7E75958 VA: 0x7E75958
	|-ArraySortHelper<Frame>.InsertionSort
	|
	|-RVA: 0x7E77B10 Offset: 0x7E77B10 VA: 0x7E77B10
	|-ArraySortHelper<HMGPJFPFGNN>.InsertionSort
	|
	|-RVA: 0x7E79A38 Offset: 0x7E79A38 VA: 0x7E79A38
	|-ArraySortHelper<short>.InsertionSort
	|
	|-RVA: 0x7E7B90C Offset: 0x7E7B90C VA: 0x7E7B90C
	|-ArraySortHelper<int>.InsertionSort
	|
	|-RVA: 0x7E7D7E0 Offset: 0x7E7D7E0 VA: 0x7E7D7E0
	|-ArraySortHelper<Int32Enum>.InsertionSort
	|
	|-RVA: 0x7E7F6B4 Offset: 0x7E7F6B4 VA: 0x7E7F6B4
	|-ArraySortHelper<long>.InsertionSort
	|
	|-RVA: 0x7E815DC Offset: 0x7E815DC VA: 0x7E815DC
	|-ArraySortHelper<IntPtr>.InsertionSort
	|
	|-RVA: 0x7E835C0 Offset: 0x7E835C0 VA: 0x7E835C0
	|-ArraySortHelper<IntervalNode>.InsertionSort
	|
	|-RVA: 0x7E85768 Offset: 0x7E85768 VA: 0x7E85768
	|-ArraySortHelper<IntervalTreeNode>.InsertionSort
	|
	|-RVA: 0x7E87958 Offset: 0x7E87958 VA: 0x7E87958
	|-ArraySortHelper<Matrix4x4>.InsertionSort
	|
	|-RVA: 0x7E899E8 Offset: 0x7E899E8 VA: 0x7E899E8
	|-ArraySortHelper<object>.InsertionSort
	|
	|-RVA: 0x7E8B9E0 Offset: 0x7E8B9E0 VA: 0x7E8B9E0
	|-ArraySortHelper<Playable>.InsertionSort
	|
	|-RVA: 0x7E8DB0C Offset: 0x7E8DB0C VA: 0x7E8DB0C
	|-ArraySortHelper<PlayableBinding>.InsertionSort
	|
	|-RVA: 0x7E8FD88 Offset: 0x7E8FD88 VA: 0x7E8FD88
	|-ArraySortHelper<PropertyMetadata>.InsertionSort
	|
	|-RVA: 0x7E9202C Offset: 0x7E9202C VA: 0x7E9202C
	|-ArraySortHelper<PropertyMetadata>.InsertionSort
	|
	|-RVA: 0x7E940D0 Offset: 0x7E940D0 VA: 0x7E940D0
	|-ArraySortHelper<Quaternion>.InsertionSort
	|
	|-RVA: 0x7E96308 Offset: 0x7E96308 VA: 0x7E96308
	|-ArraySortHelper<RaycastHit>.InsertionSort
	|
	|-RVA: 0x7E984E8 Offset: 0x7E984E8 VA: 0x7E984E8
	|-ArraySortHelper<RaycastHit2D>.InsertionSort
	|
	|-RVA: 0x7E9A57C Offset: 0x7E9A57C VA: 0x7E9A57C
	|-ArraySortHelper<Rect>.InsertionSort
	|
	|-RVA: 0x7E9C48C Offset: 0x7E9C48C VA: 0x7E9C48C
	|-ArraySortHelper<ResourceID>.InsertionSort
	|
	|-RVA: 0x7E9E388 Offset: 0x7E9E388 VA: 0x7E9E388
	|-ArraySortHelper<sbyte>.InsertionSort
	|
	|-RVA: 0x7EA025C Offset: 0x7EA025C VA: 0x7EA025C
	|-ArraySortHelper<Scene>.InsertionSort
	|
	|-RVA: 0x7EA2138 Offset: 0x7EA2138 VA: 0x7EA2138
	|-ArraySortHelper<float>.InsertionSort
	|
	|-RVA: 0x7EA45F0 Offset: 0x7EA45F0 VA: 0x7EA45F0
	|-ArraySortHelper<SphericalHarmonicsL2>.InsertionSort
	|
	|-RVA: 0x7EA6834 Offset: 0x7EA6834 VA: 0x7EA6834
	|-ArraySortHelper<SubMeshDescriptor>.InsertionSort
	|
	|-RVA: 0x7EA8AD8 Offset: 0x7EA8AD8 VA: 0x7EA8AD8
	|-ArraySortHelper<SubmeshInstruction>.InsertionSort
	|
	|-RVA: 0x7EAACB8 Offset: 0x7EAACB8 VA: 0x7EAACB8
	|-ArraySortHelper<UGCBytecodeInstruction>.InsertionSort
	|
	|-RVA: 0x7FE812C Offset: 0x7FE812C VA: 0x7FE812C
	|-ArraySortHelper<UIVertex>.InsertionSort
	|
	|-RVA: 0x7FEA174 Offset: 0x7FEA174 VA: 0x7FEA174
	|-ArraySortHelper<UInt128>.InsertionSort
	|
	|-RVA: 0x7FEC06C Offset: 0x7FEC06C VA: 0x7FEC06C
	|-ArraySortHelper<ushort>.InsertionSort
	|
	|-RVA: 0x7FEDF40 Offset: 0x7FEDF40 VA: 0x7FEDF40
	|-ArraySortHelper<uint>.InsertionSort
	|
	|-RVA: 0x7FEFE14 Offset: 0x7FEFE14 VA: 0x7FEFE14
	|-ArraySortHelper<UInt32Enum>.InsertionSort
	|
	|-RVA: 0x7FF1CE8 Offset: 0x7FF1CE8 VA: 0x7FF1CE8
	|-ArraySortHelper<ulong>.InsertionSort
	|
	|-RVA: 0x7FF3C18 Offset: 0x7FF3C18 VA: 0x7FF3C18
	|-ArraySortHelper<Vector2>.InsertionSort
	|
	|-RVA: 0x7FF5B50 Offset: 0x7FF5B50 VA: 0x7FF5B50
	|-ArraySortHelper<Vector2Int>.InsertionSort
	|
	|-RVA: 0x7FF7BD4 Offset: 0x7FF7BD4 VA: 0x7FF7BD4
	|-ArraySortHelper<Vector3>.InsertionSort
	|
	|-RVA: 0x7FF9C54 Offset: 0x7FF9C54 VA: 0x7FF9C54
	|-ArraySortHelper<Vector4>.InsertionSort
	|
	|-RVA: 0x7FFBC74 Offset: 0x7FFBC74 VA: 0x7FFBC74
	|-ArraySortHelper<VertexAttributeDescriptor>.InsertionSort
	|
	|-RVA: 0x7FFF428 Offset: 0x7FFF428 VA: 0x7FFF428
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.InsertionSort
	|
	|-RVA: 0x8001774 Offset: 0x8001774 VA: 0x8001774
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.InsertionSort
	|
	|-RVA: 0x8003A90 Offset: 0x8003A90 VA: 0x8003A90
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.InsertionSort
	|
	|-RVA: 0x8005AE0 Offset: 0x8005AE0 VA: 0x8005AE0
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.InsertionSort
	|
	|-RVA: 0x8007C98 Offset: 0x8007C98 VA: 0x8007C98
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.InsertionSort
	|
	|-RVA: 0x8009BF8 Offset: 0x8009BF8 VA: 0x8009BF8
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.InsertionSort
	|
	|-RVA: 0x800BB3C Offset: 0x800BB3C VA: 0x800BB3C
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.InsertionSort
	|
	|-RVA: 0x800DAA8 Offset: 0x800DAA8 VA: 0x800DAA8
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.InsertionSort
	|
	|-RVA: 0x800FBA8 Offset: 0x800FBA8 VA: 0x800FBA8
	|-ArraySortHelper<LightmapStorage.RendererInfo>.InsertionSort
	|
	|-RVA: 0x8012188 Offset: 0x8012188 VA: 0x8012188
	|-ArraySortHelper<ParticleSystem.Particle>.InsertionSort
	|
	|-RVA: 0x80144C0 Offset: 0x80144C0 VA: 0x80144C0
	|-ArraySortHelper<Player.MHCOMBHKKMK>.InsertionSort
	|
	|-RVA: 0x80163F8 Offset: 0x80163F8 VA: 0x80163F8
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.InsertionSort
	|
	|-RVA: 0x80182F4 Offset: 0x80182F4 VA: 0x80182F4
	|-ArraySortHelper<RegexCharClass.SingleRange>.InsertionSort
	|
	|-RVA: 0x801A394 Offset: 0x801A394 VA: 0x801A394
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.InsertionSort
	|
	|-RVA: 0x801C640 Offset: 0x801C640 VA: 0x801C640
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.InsertionSort
	|
	|-RVA: 0x801E5D4 Offset: 0x801E5D4 VA: 0x801E5D4
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.InsertionSort
	|
	|-RVA: 0x80206E4 Offset: 0x80206E4 VA: 0x80206E4
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.InsertionSort
	|
	|-RVA: 0x8022648 Offset: 0x8022648 VA: 0x8022648
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.InsertionSort
	|
	|-RVA: 0x8024748 Offset: 0x8024748 VA: 0x8024748
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.InsertionSort
	|
	|-RVA: 0x81959EC Offset: 0x81959EC VA: 0x81959EC
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.InsertionSort
	*/

	// RVA: -1 Offset: -1
	public static ArraySortHelper<T> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B84120 Offset: 0x7B84120 VA: 0x7B84120
	|-ArraySortHelper<ArraySegment<byte>>.get_Default
	|
	|-RVA: 0x7B86234 Offset: 0x7B86234 VA: 0x7B86234
	|-ArraySortHelper<IntervalTree.Entry<object>>.get_Default
	|
	|-RVA: 0x7B881EC Offset: 0x7B881EC VA: 0x7B881EC
	|-ArraySortHelper<KeyValuePair<Bounds, object>>.get_Default
	|
	|-RVA: 0x7B8A114 Offset: 0x7B8A114 VA: 0x7B8A114
	|-ArraySortHelper<KeyValuePair<byte, uint>>.get_Default
	|
	|-RVA: 0x7CD1968 Offset: 0x7CD1968 VA: 0x7CD1968
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>.get_Default
	|
	|-RVA: 0x7CD3890 Offset: 0x7CD3890 VA: 0x7CD3890
	|-ArraySortHelper<KeyValuePair<int, bool>>.get_Default
	|
	|-RVA: 0x7CD57B8 Offset: 0x7CD57B8 VA: 0x7CD57B8
	|-ArraySortHelper<KeyValuePair<int, short>>.get_Default
	|
	|-RVA: 0x7CD76E0 Offset: 0x7CD76E0 VA: 0x7CD76E0
	|-ArraySortHelper<KeyValuePair<int, int>>.get_Default
	|
	|-RVA: 0x7CD9630 Offset: 0x7CD9630 VA: 0x7CD9630
	|-ArraySortHelper<KeyValuePair<int, object>>.get_Default
	|
	|-RVA: 0x7CDB558 Offset: 0x7CDB558 VA: 0x7CDB558
	|-ArraySortHelper<KeyValuePair<int, uint>>.get_Default
	|
	|-RVA: 0x7CDD4A8 Offset: 0x7CDD4A8 VA: 0x7CDD4A8
	|-ArraySortHelper<KeyValuePair<long, object>>.get_Default
	|
	|-RVA: 0x7CDF3EC Offset: 0x7CDF3EC VA: 0x7CDF3EC
	|-ArraySortHelper<KeyValuePair<object, bool>>.get_Default
	|
	|-RVA: 0x7CE1330 Offset: 0x7CE1330 VA: 0x7CE1330
	|-ArraySortHelper<KeyValuePair<object, int>>.get_Default
	|
	|-RVA: 0x7CE3274 Offset: 0x7CE3274 VA: 0x7CE3274
	|-ArraySortHelper<KeyValuePair<object, long>>.get_Default
	|
	|-RVA: 0x7CE51B8 Offset: 0x7CE51B8 VA: 0x7CE51B8
	|-ArraySortHelper<KeyValuePair<object, object>>.get_Default
	|
	|-RVA: 0x7CE7108 Offset: 0x7CE7108 VA: 0x7CE7108
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>.get_Default
	|
	|-RVA: 0x7CE9058 Offset: 0x7CE9058 VA: 0x7CE9058
	|-ArraySortHelper<KeyValuePair<float, object>>.get_Default
	|
	|-RVA: 0x7CEAF80 Offset: 0x7CEAF80 VA: 0x7CEAF80
	|-ArraySortHelper<KeyValuePair<uint, bool>>.get_Default
	|
	|-RVA: 0x7CECEA8 Offset: 0x7CECEA8 VA: 0x7CECEA8
	|-ArraySortHelper<KeyValuePair<uint, int>>.get_Default
	|
	|-RVA: 0x7CEEDF8 Offset: 0x7CEEDF8 VA: 0x7CEEDF8
	|-ArraySortHelper<KeyValuePair<uint, object>>.get_Default
	|
	|-RVA: 0x7CF0D20 Offset: 0x7CF0D20 VA: 0x7CF0D20
	|-ArraySortHelper<KeyValuePair<uint, uint>>.get_Default
	|
	|-RVA: 0x7CF2D9C Offset: 0x7CF2D9C VA: 0x7CF2D9C
	|-ArraySortHelper<KeyValuePair<Vector3, float>>.get_Default
	|
	|-RVA: 0x7CF5040 Offset: 0x7CF5040 VA: 0x7CF5040
	|-ArraySortHelper<ValueTuple<object, object, float>>.get_Default
	|
	|-RVA: 0x7CF6F68 Offset: 0x7CF6F68 VA: 0x7CF6F68
	|-ArraySortHelper<AnimatorClipInfo>.get_Default
	|
	|-RVA: 0x7CF9064 Offset: 0x7CF9064 VA: 0x7CF9064
	|-ArraySortHelper<AnimatorClipInfoEx>.get_Default
	|
	|-RVA: 0x7CFB0CC Offset: 0x7CFB0CC VA: 0x7CFB0CC
	|-ArraySortHelper<BoneWeight>.get_Default
	|
	|-RVA: 0x7CFCF8C Offset: 0x7CFCF8C VA: 0x7CFCF8C
	|-ArraySortHelper<bool>.get_Default
	|
	|-RVA: 0x7CFF15C Offset: 0x7CFF15C VA: 0x7CFF15C
	|-ArraySortHelper<Bounds>.get_Default
	|
	|-RVA: 0x7D01064 Offset: 0x7D01064 VA: 0x7D01064
	|-ArraySortHelper<byte>.get_Default
	|
	|-RVA: 0x7D02F38 Offset: 0x7D02F38 VA: 0x7D02F38
	|-ArraySortHelper<char>.get_Default
	|
	|-RVA: 0x7D04FB4 Offset: 0x7D04FB4 VA: 0x7D04FB4
	|-ArraySortHelper<Color>.get_Default
	|
	|-RVA: 0x7D06ED4 Offset: 0x7D06ED4 VA: 0x7D06ED4
	|-ArraySortHelper<Color32>.get_Default
	|
	|-RVA: 0x7D093C8 Offset: 0x7D093C8 VA: 0x7D093C8
	|-ArraySortHelper<CombineInstance>.get_Default
	|
	|-RVA: 0x7D0B30C Offset: 0x7D0B30C VA: 0x7D0B30C
	|-ArraySortHelper<ConstraintSource>.get_Default
	|
	|-RVA: 0x7E6F95C Offset: 0x7E6F95C VA: 0x7E6F95C
	|-ArraySortHelper<double>.get_Default
	|
	|-RVA: 0x7E71A70 Offset: 0x7E71A70 VA: 0x7E71A70
	|-ArraySortHelper<EntityInfo>.get_Default
	|
	|-RVA: 0x7E739B4 Offset: 0x7E739B4 VA: 0x7E739B4
	|-ArraySortHelper<FCoroutine>.get_Default
	|
	|-RVA: 0x7E75AF0 Offset: 0x7E75AF0 VA: 0x7E75AF0
	|-ArraySortHelper<Frame>.get_Default
	|
	|-RVA: 0x7E77CC0 Offset: 0x7E77CC0 VA: 0x7E77CC0
	|-ArraySortHelper<HMGPJFPFGNN>.get_Default
	|
	|-RVA: 0x7E79B94 Offset: 0x7E79B94 VA: 0x7E79B94
	|-ArraySortHelper<short>.get_Default
	|
	|-RVA: 0x7E7BA68 Offset: 0x7E7BA68 VA: 0x7E7BA68
	|-ArraySortHelper<int>.get_Default
	|
	|-RVA: 0x7E7D93C Offset: 0x7E7D93C VA: 0x7E7D93C
	|-ArraySortHelper<Int32Enum>.get_Default
	|
	|-RVA: 0x7E7F810 Offset: 0x7E7F810 VA: 0x7E7F810
	|-ArraySortHelper<long>.get_Default
	|
	|-RVA: 0x7E81738 Offset: 0x7E81738 VA: 0x7E81738
	|-ArraySortHelper<IntPtr>.get_Default
	|
	|-RVA: 0x7E83748 Offset: 0x7E83748 VA: 0x7E83748
	|-ArraySortHelper<IntervalNode>.get_Default
	|
	|-RVA: 0x7E85918 Offset: 0x7E85918 VA: 0x7E85918
	|-ArraySortHelper<IntervalTreeNode>.get_Default
	|
	|-RVA: 0x7E87B10 Offset: 0x7E87B10 VA: 0x7E87B10
	|-ArraySortHelper<Matrix4x4>.get_Default
	|
	|-RVA: 0x7E89B58 Offset: 0x7E89B58 VA: 0x7E89B58
	|-ArraySortHelper<object>.get_Default
	|
	|-RVA: 0x7E8BB68 Offset: 0x7E8BB68 VA: 0x7E8BB68
	|-ArraySortHelper<Playable>.get_Default
	|
	|-RVA: 0x7E8DCA4 Offset: 0x7E8DCA4 VA: 0x7E8DCA4
	|-ArraySortHelper<PlayableBinding>.get_Default
	|
	|-RVA: 0x7E8FF48 Offset: 0x7E8FF48 VA: 0x7E8FF48
	|-ArraySortHelper<PropertyMetadata>.get_Default
	|
	|-RVA: 0x7E921EC Offset: 0x7E921EC VA: 0x7E921EC
	|-ArraySortHelper<PropertyMetadata>.get_Default
	|
	|-RVA: 0x7E94268 Offset: 0x7E94268 VA: 0x7E94268
	|-ArraySortHelper<Quaternion>.get_Default
	|
	|-RVA: 0x7E964B8 Offset: 0x7E964B8 VA: 0x7E964B8
	|-ArraySortHelper<RaycastHit>.get_Default
	|
	|-RVA: 0x7E98698 Offset: 0x7E98698 VA: 0x7E98698
	|-ArraySortHelper<RaycastHit2D>.get_Default
	|
	|-RVA: 0x7E9A714 Offset: 0x7E9A714 VA: 0x7E9A714
	|-ArraySortHelper<Rect>.get_Default
	|
	|-RVA: 0x7E9C5DC Offset: 0x7E9C5DC VA: 0x7E9C5DC
	|-ArraySortHelper<ResourceID>.get_Default
	|
	|-RVA: 0x7E9E4E4 Offset: 0x7E9E4E4 VA: 0x7E9E4E4
	|-ArraySortHelper<sbyte>.get_Default
	|
	|-RVA: 0x7EA03AC Offset: 0x7EA03AC VA: 0x7EA03AC
	|-ArraySortHelper<Scene>.get_Default
	|
	|-RVA: 0x7EA2290 Offset: 0x7EA2290 VA: 0x7EA2290
	|-ArraySortHelper<float>.get_Default
	|
	|-RVA: 0x7EA4804 Offset: 0x7EA4804 VA: 0x7EA4804
	|-ArraySortHelper<SphericalHarmonicsL2>.get_Default
	|
	|-RVA: 0x7EA69E4 Offset: 0x7EA69E4 VA: 0x7EA69E4
	|-ArraySortHelper<SubMeshDescriptor>.get_Default
	|
	|-RVA: 0x7EA8C98 Offset: 0x7EA8C98 VA: 0x7EA8C98
	|-ArraySortHelper<SubmeshInstruction>.get_Default
	|
	|-RVA: 0x7EAAE68 Offset: 0x7EAAE68 VA: 0x7EAAE68
	|-ArraySortHelper<UGCBytecodeInstruction>.get_Default
	|
	|-RVA: 0x7FE8340 Offset: 0x7FE8340 VA: 0x7FE8340
	|-ArraySortHelper<UIVertex>.get_Default
	|
	|-RVA: 0x7FEA2F4 Offset: 0x7FEA2F4 VA: 0x7FEA2F4
	|-ArraySortHelper<UInt128>.get_Default
	|
	|-RVA: 0x7FEC1C8 Offset: 0x7FEC1C8 VA: 0x7FEC1C8
	|-ArraySortHelper<ushort>.get_Default
	|
	|-RVA: 0x7FEE09C Offset: 0x7FEE09C VA: 0x7FEE09C
	|-ArraySortHelper<uint>.get_Default
	|
	|-RVA: 0x7FEFF70 Offset: 0x7FEFF70 VA: 0x7FEFF70
	|-ArraySortHelper<UInt32Enum>.get_Default
	|
	|-RVA: 0x7FF1E44 Offset: 0x7FF1E44 VA: 0x7FF1E44
	|-ArraySortHelper<ulong>.get_Default
	|
	|-RVA: 0x7FF3D84 Offset: 0x7FF3D84 VA: 0x7FF3D84
	|-ArraySortHelper<Vector2>.get_Default
	|
	|-RVA: 0x7FF5CAC Offset: 0x7FF5CAC VA: 0x7FF5CAC
	|-ArraySortHelper<Vector2Int>.get_Default
	|
	|-RVA: 0x7FF7D70 Offset: 0x7FF7D70 VA: 0x7FF7D70
	|-ArraySortHelper<Vector3>.get_Default
	|
	|-RVA: 0x7FF9DEC Offset: 0x7FF9DEC VA: 0x7FF9DEC
	|-ArraySortHelper<Vector4>.get_Default
	|
	|-RVA: 0x7FFBDFC Offset: 0x7FFBDFC VA: 0x7FFBDFC
	|-ArraySortHelper<VertexAttributeDescriptor>.get_Default
	|
	|-RVA: 0x7FFF960 Offset: 0x7FFF960 VA: 0x7FFF960
	|-ArraySortHelper<__Il2CppFullySharedGenericType>.get_Default
	|
	|-RVA: 0x8001914 Offset: 0x8001914 VA: 0x8001914
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>.get_Default
	|
	|-RVA: 0x8003C58 Offset: 0x8003C58 VA: 0x8003C58
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>.get_Default
	|
	|-RVA: 0x8005C68 Offset: 0x8005C68 VA: 0x8005C68
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>.get_Default
	|
	|-RVA: 0x8007E48 Offset: 0x8007E48 VA: 0x8007E48
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>.get_Default
	|
	|-RVA: 0x8009D98 Offset: 0x8009D98 VA: 0x8009D98
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>.get_Default
	|
	|-RVA: 0x800BCDC Offset: 0x800BCDC VA: 0x800BCDC
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>.get_Default
	|
	|-RVA: 0x800DC04 Offset: 0x800DC04 VA: 0x800DC04
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>.get_Default
	|
	|-RVA: 0x800FD40 Offset: 0x800FD40 VA: 0x800FD40
	|-ArraySortHelper<LightmapStorage.RendererInfo>.get_Default
	|
	|-RVA: 0x80123CC Offset: 0x80123CC VA: 0x80123CC
	|-ArraySortHelper<ParticleSystem.Particle>.get_Default
	|
	|-RVA: 0x8014680 Offset: 0x8014680 VA: 0x8014680
	|-ArraySortHelper<Player.MHCOMBHKKMK>.get_Default
	|
	|-RVA: 0x8016548 Offset: 0x8016548 VA: 0x8016548
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>.get_Default
	|
	|-RVA: 0x8018448 Offset: 0x8018448 VA: 0x8018448
	|-ArraySortHelper<RegexCharClass.SingleRange>.get_Default
	|
	|-RVA: 0x801A55C Offset: 0x801A55C VA: 0x801A55C
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>.get_Default
	|
	|-RVA: 0x801C800 Offset: 0x801C800 VA: 0x801C800
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>.get_Default
	|
	|-RVA: 0x801E740 Offset: 0x801E740 VA: 0x801E740
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>.get_Default
	|
	|-RVA: 0x802087C Offset: 0x802087C VA: 0x802087C
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>.get_Default
	|
	|-RVA: 0x80227A4 Offset: 0x80227A4 VA: 0x80227A4
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>.get_Default
	|
	|-RVA: 0x80248E0 Offset: 0x80248E0 VA: 0x80248E0
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>.get_Default
	|
	|-RVA: 0x8195BAC Offset: 0x8195BAC VA: 0x8195BAC
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>.get_Default
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B8422C Offset: 0x7B8422C VA: 0x7B8422C
	|-ArraySortHelper<ArraySegment<byte>>..ctor
	|
	|-RVA: 0x7B86340 Offset: 0x7B86340 VA: 0x7B86340
	|-ArraySortHelper<IntervalTree.Entry<object>>..ctor
	|
	|-RVA: 0x7B882F8 Offset: 0x7B882F8 VA: 0x7B882F8
	|-ArraySortHelper<KeyValuePair<Bounds, object>>..ctor
	|
	|-RVA: 0x7B8A220 Offset: 0x7B8A220 VA: 0x7B8A220
	|-ArraySortHelper<KeyValuePair<byte, uint>>..ctor
	|
	|-RVA: 0x7CD1A74 Offset: 0x7CD1A74 VA: 0x7CD1A74
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>..ctor
	|
	|-RVA: 0x7CD399C Offset: 0x7CD399C VA: 0x7CD399C
	|-ArraySortHelper<KeyValuePair<int, bool>>..ctor
	|
	|-RVA: 0x7CD58C4 Offset: 0x7CD58C4 VA: 0x7CD58C4
	|-ArraySortHelper<KeyValuePair<int, short>>..ctor
	|
	|-RVA: 0x7CD77EC Offset: 0x7CD77EC VA: 0x7CD77EC
	|-ArraySortHelper<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x7CD973C Offset: 0x7CD973C VA: 0x7CD973C
	|-ArraySortHelper<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x7CDB664 Offset: 0x7CDB664 VA: 0x7CDB664
	|-ArraySortHelper<KeyValuePair<int, uint>>..ctor
	|
	|-RVA: 0x7CDD5B4 Offset: 0x7CDD5B4 VA: 0x7CDD5B4
	|-ArraySortHelper<KeyValuePair<long, object>>..ctor
	|
	|-RVA: 0x7CDF4F8 Offset: 0x7CDF4F8 VA: 0x7CDF4F8
	|-ArraySortHelper<KeyValuePair<object, bool>>..ctor
	|
	|-RVA: 0x7CE143C Offset: 0x7CE143C VA: 0x7CE143C
	|-ArraySortHelper<KeyValuePair<object, int>>..ctor
	|
	|-RVA: 0x7CE3380 Offset: 0x7CE3380 VA: 0x7CE3380
	|-ArraySortHelper<KeyValuePair<object, long>>..ctor
	|
	|-RVA: 0x7CE52C4 Offset: 0x7CE52C4 VA: 0x7CE52C4
	|-ArraySortHelper<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7CE7214 Offset: 0x7CE7214 VA: 0x7CE7214
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x7CE9164 Offset: 0x7CE9164 VA: 0x7CE9164
	|-ArraySortHelper<KeyValuePair<float, object>>..ctor
	|
	|-RVA: 0x7CEB08C Offset: 0x7CEB08C VA: 0x7CEB08C
	|-ArraySortHelper<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7CECFB4 Offset: 0x7CECFB4 VA: 0x7CECFB4
	|-ArraySortHelper<KeyValuePair<uint, int>>..ctor
	|
	|-RVA: 0x7CEEF04 Offset: 0x7CEEF04 VA: 0x7CEEF04
	|-ArraySortHelper<KeyValuePair<uint, object>>..ctor
	|
	|-RVA: 0x7CF0E2C Offset: 0x7CF0E2C VA: 0x7CF0E2C
	|-ArraySortHelper<KeyValuePair<uint, uint>>..ctor
	|
	|-RVA: 0x7CF2EA8 Offset: 0x7CF2EA8 VA: 0x7CF2EA8
	|-ArraySortHelper<KeyValuePair<Vector3, float>>..ctor
	|
	|-RVA: 0x7CF514C Offset: 0x7CF514C VA: 0x7CF514C
	|-ArraySortHelper<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x7CF7074 Offset: 0x7CF7074 VA: 0x7CF7074
	|-ArraySortHelper<AnimatorClipInfo>..ctor
	|
	|-RVA: 0x7CF9170 Offset: 0x7CF9170 VA: 0x7CF9170
	|-ArraySortHelper<AnimatorClipInfoEx>..ctor
	|
	|-RVA: 0x7CFB1D8 Offset: 0x7CFB1D8 VA: 0x7CFB1D8
	|-ArraySortHelper<BoneWeight>..ctor
	|
	|-RVA: 0x7CFD098 Offset: 0x7CFD098 VA: 0x7CFD098
	|-ArraySortHelper<bool>..ctor
	|
	|-RVA: 0x7CFF268 Offset: 0x7CFF268 VA: 0x7CFF268
	|-ArraySortHelper<Bounds>..ctor
	|
	|-RVA: 0x7D01170 Offset: 0x7D01170 VA: 0x7D01170
	|-ArraySortHelper<byte>..ctor
	|
	|-RVA: 0x7D03044 Offset: 0x7D03044 VA: 0x7D03044
	|-ArraySortHelper<char>..ctor
	|
	|-RVA: 0x7D050C0 Offset: 0x7D050C0 VA: 0x7D050C0
	|-ArraySortHelper<Color>..ctor
	|
	|-RVA: 0x7D06FE0 Offset: 0x7D06FE0 VA: 0x7D06FE0
	|-ArraySortHelper<Color32>..ctor
	|
	|-RVA: 0x7D094D4 Offset: 0x7D094D4 VA: 0x7D094D4
	|-ArraySortHelper<CombineInstance>..ctor
	|
	|-RVA: 0x7D0B418 Offset: 0x7D0B418 VA: 0x7D0B418
	|-ArraySortHelper<ConstraintSource>..ctor
	|
	|-RVA: 0x7E6FA68 Offset: 0x7E6FA68 VA: 0x7E6FA68
	|-ArraySortHelper<double>..ctor
	|
	|-RVA: 0x7E71B7C Offset: 0x7E71B7C VA: 0x7E71B7C
	|-ArraySortHelper<EntityInfo>..ctor
	|
	|-RVA: 0x7E73AC0 Offset: 0x7E73AC0 VA: 0x7E73AC0
	|-ArraySortHelper<FCoroutine>..ctor
	|
	|-RVA: 0x7E75BFC Offset: 0x7E75BFC VA: 0x7E75BFC
	|-ArraySortHelper<Frame>..ctor
	|
	|-RVA: 0x7E77DCC Offset: 0x7E77DCC VA: 0x7E77DCC
	|-ArraySortHelper<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7E79CA0 Offset: 0x7E79CA0 VA: 0x7E79CA0
	|-ArraySortHelper<short>..ctor
	|
	|-RVA: 0x7E7BB74 Offset: 0x7E7BB74 VA: 0x7E7BB74
	|-ArraySortHelper<int>..ctor
	|
	|-RVA: 0x7E7DA48 Offset: 0x7E7DA48 VA: 0x7E7DA48
	|-ArraySortHelper<Int32Enum>..ctor
	|
	|-RVA: 0x7E7F91C Offset: 0x7E7F91C VA: 0x7E7F91C
	|-ArraySortHelper<long>..ctor
	|
	|-RVA: 0x7E81844 Offset: 0x7E81844 VA: 0x7E81844
	|-ArraySortHelper<IntPtr>..ctor
	|
	|-RVA: 0x7E83854 Offset: 0x7E83854 VA: 0x7E83854
	|-ArraySortHelper<IntervalNode>..ctor
	|
	|-RVA: 0x7E85A24 Offset: 0x7E85A24 VA: 0x7E85A24
	|-ArraySortHelper<IntervalTreeNode>..ctor
	|
	|-RVA: 0x7E87C1C Offset: 0x7E87C1C VA: 0x7E87C1C
	|-ArraySortHelper<Matrix4x4>..ctor
	|
	|-RVA: 0x7E89C64 Offset: 0x7E89C64 VA: 0x7E89C64
	|-ArraySortHelper<object>..ctor
	|
	|-RVA: 0x7E8BC74 Offset: 0x7E8BC74 VA: 0x7E8BC74
	|-ArraySortHelper<Playable>..ctor
	|
	|-RVA: 0x7E8DDB0 Offset: 0x7E8DDB0 VA: 0x7E8DDB0
	|-ArraySortHelper<PlayableBinding>..ctor
	|
	|-RVA: 0x7E90054 Offset: 0x7E90054 VA: 0x7E90054
	|-ArraySortHelper<PropertyMetadata>..ctor
	|
	|-RVA: 0x7E922F8 Offset: 0x7E922F8 VA: 0x7E922F8
	|-ArraySortHelper<PropertyMetadata>..ctor
	|
	|-RVA: 0x7E94374 Offset: 0x7E94374 VA: 0x7E94374
	|-ArraySortHelper<Quaternion>..ctor
	|
	|-RVA: 0x7E965C4 Offset: 0x7E965C4 VA: 0x7E965C4
	|-ArraySortHelper<RaycastHit>..ctor
	|
	|-RVA: 0x7E987A4 Offset: 0x7E987A4 VA: 0x7E987A4
	|-ArraySortHelper<RaycastHit2D>..ctor
	|
	|-RVA: 0x7E9A820 Offset: 0x7E9A820 VA: 0x7E9A820
	|-ArraySortHelper<Rect>..ctor
	|
	|-RVA: 0x7E9C6E8 Offset: 0x7E9C6E8 VA: 0x7E9C6E8
	|-ArraySortHelper<ResourceID>..ctor
	|
	|-RVA: 0x7E9E5F0 Offset: 0x7E9E5F0 VA: 0x7E9E5F0
	|-ArraySortHelper<sbyte>..ctor
	|
	|-RVA: 0x7EA04B8 Offset: 0x7EA04B8 VA: 0x7EA04B8
	|-ArraySortHelper<Scene>..ctor
	|
	|-RVA: 0x7EA239C Offset: 0x7EA239C VA: 0x7EA239C
	|-ArraySortHelper<float>..ctor
	|
	|-RVA: 0x7EA4910 Offset: 0x7EA4910 VA: 0x7EA4910
	|-ArraySortHelper<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x7EA6AF0 Offset: 0x7EA6AF0 VA: 0x7EA6AF0
	|-ArraySortHelper<SubMeshDescriptor>..ctor
	|
	|-RVA: 0x7EA8DA4 Offset: 0x7EA8DA4 VA: 0x7EA8DA4
	|-ArraySortHelper<SubmeshInstruction>..ctor
	|
	|-RVA: 0x7EAAF74 Offset: 0x7EAAF74 VA: 0x7EAAF74
	|-ArraySortHelper<UGCBytecodeInstruction>..ctor
	|
	|-RVA: 0x7FE844C Offset: 0x7FE844C VA: 0x7FE844C
	|-ArraySortHelper<UIVertex>..ctor
	|
	|-RVA: 0x7FEA400 Offset: 0x7FEA400 VA: 0x7FEA400
	|-ArraySortHelper<UInt128>..ctor
	|
	|-RVA: 0x7FEC2D4 Offset: 0x7FEC2D4 VA: 0x7FEC2D4
	|-ArraySortHelper<ushort>..ctor
	|
	|-RVA: 0x7FEE1A8 Offset: 0x7FEE1A8 VA: 0x7FEE1A8
	|-ArraySortHelper<uint>..ctor
	|
	|-RVA: 0x7FF007C Offset: 0x7FF007C VA: 0x7FF007C
	|-ArraySortHelper<UInt32Enum>..ctor
	|
	|-RVA: 0x7FF1F50 Offset: 0x7FF1F50 VA: 0x7FF1F50
	|-ArraySortHelper<ulong>..ctor
	|
	|-RVA: 0x7FF3E90 Offset: 0x7FF3E90 VA: 0x7FF3E90
	|-ArraySortHelper<Vector2>..ctor
	|
	|-RVA: 0x7FF5DB8 Offset: 0x7FF5DB8 VA: 0x7FF5DB8
	|-ArraySortHelper<Vector2Int>..ctor
	|
	|-RVA: 0x7FF7E7C Offset: 0x7FF7E7C VA: 0x7FF7E7C
	|-ArraySortHelper<Vector3>..ctor
	|
	|-RVA: 0x7FF9EF8 Offset: 0x7FF9EF8 VA: 0x7FF9EF8
	|-ArraySortHelper<Vector4>..ctor
	|
	|-RVA: 0x7FFBF08 Offset: 0x7FFBF08 VA: 0x7FFBF08
	|-ArraySortHelper<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x7FFFA6C Offset: 0x7FFFA6C VA: 0x7FFFA6C
	|-ArraySortHelper<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8001A20 Offset: 0x8001A20 VA: 0x8001A20
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>..ctor
	|
	|-RVA: 0x8003D64 Offset: 0x8003D64 VA: 0x8003D64
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>..ctor
	|
	|-RVA: 0x8005D74 Offset: 0x8005D74 VA: 0x8005D74
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x8007F54 Offset: 0x8007F54 VA: 0x8007F54
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>..ctor
	|
	|-RVA: 0x8009EA4 Offset: 0x8009EA4 VA: 0x8009EA4
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>..ctor
	|
	|-RVA: 0x800BDE8 Offset: 0x800BDE8 VA: 0x800BDE8
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>..ctor
	|
	|-RVA: 0x800DD10 Offset: 0x800DD10 VA: 0x800DD10
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>..ctor
	|
	|-RVA: 0x800FE4C Offset: 0x800FE4C VA: 0x800FE4C
	|-ArraySortHelper<LightmapStorage.RendererInfo>..ctor
	|
	|-RVA: 0x80124D8 Offset: 0x80124D8 VA: 0x80124D8
	|-ArraySortHelper<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x801478C Offset: 0x801478C VA: 0x801478C
	|-ArraySortHelper<Player.MHCOMBHKKMK>..ctor
	|
	|-RVA: 0x8016654 Offset: 0x8016654 VA: 0x8016654
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>..ctor
	|
	|-RVA: 0x8018554 Offset: 0x8018554 VA: 0x8018554
	|-ArraySortHelper<RegexCharClass.SingleRange>..ctor
	|
	|-RVA: 0x801A668 Offset: 0x801A668 VA: 0x801A668
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>..ctor
	|
	|-RVA: 0x801C90C Offset: 0x801C90C VA: 0x801C90C
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>..ctor
	|
	|-RVA: 0x801E84C Offset: 0x801E84C VA: 0x801E84C
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..ctor
	|
	|-RVA: 0x8020988 Offset: 0x8020988 VA: 0x8020988
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>..ctor
	|
	|-RVA: 0x80228B0 Offset: 0x80228B0 VA: 0x80228B0
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>..ctor
	|
	|-RVA: 0x80249EC Offset: 0x80249EC VA: 0x80249EC
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>..ctor
	|
	|-RVA: 0x8195CB8 Offset: 0x8195CB8 VA: 0x8195CB8
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B84234 Offset: 0x7B84234 VA: 0x7B84234
	|-ArraySortHelper<ArraySegment<byte>>..cctor
	|
	|-RVA: 0x7B86348 Offset: 0x7B86348 VA: 0x7B86348
	|-ArraySortHelper<IntervalTree.Entry<object>>..cctor
	|
	|-RVA: 0x7B88300 Offset: 0x7B88300 VA: 0x7B88300
	|-ArraySortHelper<KeyValuePair<Bounds, object>>..cctor
	|
	|-RVA: 0x7B8A228 Offset: 0x7B8A228 VA: 0x7B8A228
	|-ArraySortHelper<KeyValuePair<byte, uint>>..cctor
	|
	|-RVA: 0x7CD1A7C Offset: 0x7CD1A7C VA: 0x7CD1A7C
	|-ArraySortHelper<KeyValuePair<HMGPJFPFGNN, object>>..cctor
	|
	|-RVA: 0x7CD39A4 Offset: 0x7CD39A4 VA: 0x7CD39A4
	|-ArraySortHelper<KeyValuePair<int, bool>>..cctor
	|
	|-RVA: 0x7CD58CC Offset: 0x7CD58CC VA: 0x7CD58CC
	|-ArraySortHelper<KeyValuePair<int, short>>..cctor
	|
	|-RVA: 0x7CD77F4 Offset: 0x7CD77F4 VA: 0x7CD77F4
	|-ArraySortHelper<KeyValuePair<int, int>>..cctor
	|
	|-RVA: 0x7CD9744 Offset: 0x7CD9744 VA: 0x7CD9744
	|-ArraySortHelper<KeyValuePair<int, object>>..cctor
	|
	|-RVA: 0x7CDB66C Offset: 0x7CDB66C VA: 0x7CDB66C
	|-ArraySortHelper<KeyValuePair<int, uint>>..cctor
	|
	|-RVA: 0x7CDD5BC Offset: 0x7CDD5BC VA: 0x7CDD5BC
	|-ArraySortHelper<KeyValuePair<long, object>>..cctor
	|
	|-RVA: 0x7CDF500 Offset: 0x7CDF500 VA: 0x7CDF500
	|-ArraySortHelper<KeyValuePair<object, bool>>..cctor
	|
	|-RVA: 0x7CE1444 Offset: 0x7CE1444 VA: 0x7CE1444
	|-ArraySortHelper<KeyValuePair<object, int>>..cctor
	|
	|-RVA: 0x7CE3388 Offset: 0x7CE3388 VA: 0x7CE3388
	|-ArraySortHelper<KeyValuePair<object, long>>..cctor
	|
	|-RVA: 0x7CE52CC Offset: 0x7CE52CC VA: 0x7CE52CC
	|-ArraySortHelper<KeyValuePair<object, object>>..cctor
	|
	|-RVA: 0x7CE721C Offset: 0x7CE721C VA: 0x7CE721C
	|-ArraySortHelper<KeyValuePair<ResourceID, object>>..cctor
	|
	|-RVA: 0x7CE916C Offset: 0x7CE916C VA: 0x7CE916C
	|-ArraySortHelper<KeyValuePair<float, object>>..cctor
	|
	|-RVA: 0x7CEB094 Offset: 0x7CEB094 VA: 0x7CEB094
	|-ArraySortHelper<KeyValuePair<uint, bool>>..cctor
	|
	|-RVA: 0x7CECFBC Offset: 0x7CECFBC VA: 0x7CECFBC
	|-ArraySortHelper<KeyValuePair<uint, int>>..cctor
	|
	|-RVA: 0x7CEEF0C Offset: 0x7CEEF0C VA: 0x7CEEF0C
	|-ArraySortHelper<KeyValuePair<uint, object>>..cctor
	|
	|-RVA: 0x7CF0E34 Offset: 0x7CF0E34 VA: 0x7CF0E34
	|-ArraySortHelper<KeyValuePair<uint, uint>>..cctor
	|
	|-RVA: 0x7CF2EB0 Offset: 0x7CF2EB0 VA: 0x7CF2EB0
	|-ArraySortHelper<KeyValuePair<Vector3, float>>..cctor
	|
	|-RVA: 0x7CF5154 Offset: 0x7CF5154 VA: 0x7CF5154
	|-ArraySortHelper<ValueTuple<object, object, float>>..cctor
	|
	|-RVA: 0x7CF707C Offset: 0x7CF707C VA: 0x7CF707C
	|-ArraySortHelper<AnimatorClipInfo>..cctor
	|
	|-RVA: 0x7CF9178 Offset: 0x7CF9178 VA: 0x7CF9178
	|-ArraySortHelper<AnimatorClipInfoEx>..cctor
	|
	|-RVA: 0x7CFB1E0 Offset: 0x7CFB1E0 VA: 0x7CFB1E0
	|-ArraySortHelper<BoneWeight>..cctor
	|
	|-RVA: 0x7CFD0A0 Offset: 0x7CFD0A0 VA: 0x7CFD0A0
	|-ArraySortHelper<bool>..cctor
	|
	|-RVA: 0x7CFF270 Offset: 0x7CFF270 VA: 0x7CFF270
	|-ArraySortHelper<Bounds>..cctor
	|
	|-RVA: 0x7D01178 Offset: 0x7D01178 VA: 0x7D01178
	|-ArraySortHelper<byte>..cctor
	|
	|-RVA: 0x7D0304C Offset: 0x7D0304C VA: 0x7D0304C
	|-ArraySortHelper<char>..cctor
	|
	|-RVA: 0x7D050C8 Offset: 0x7D050C8 VA: 0x7D050C8
	|-ArraySortHelper<Color>..cctor
	|
	|-RVA: 0x7D06FE8 Offset: 0x7D06FE8 VA: 0x7D06FE8
	|-ArraySortHelper<Color32>..cctor
	|
	|-RVA: 0x7D094DC Offset: 0x7D094DC VA: 0x7D094DC
	|-ArraySortHelper<CombineInstance>..cctor
	|
	|-RVA: 0x7D0B420 Offset: 0x7D0B420 VA: 0x7D0B420
	|-ArraySortHelper<ConstraintSource>..cctor
	|
	|-RVA: 0x7E6FA70 Offset: 0x7E6FA70 VA: 0x7E6FA70
	|-ArraySortHelper<double>..cctor
	|
	|-RVA: 0x7E71B84 Offset: 0x7E71B84 VA: 0x7E71B84
	|-ArraySortHelper<EntityInfo>..cctor
	|
	|-RVA: 0x7E73AC8 Offset: 0x7E73AC8 VA: 0x7E73AC8
	|-ArraySortHelper<FCoroutine>..cctor
	|
	|-RVA: 0x7E75C04 Offset: 0x7E75C04 VA: 0x7E75C04
	|-ArraySortHelper<Frame>..cctor
	|
	|-RVA: 0x7E77DD4 Offset: 0x7E77DD4 VA: 0x7E77DD4
	|-ArraySortHelper<HMGPJFPFGNN>..cctor
	|
	|-RVA: 0x7E79CA8 Offset: 0x7E79CA8 VA: 0x7E79CA8
	|-ArraySortHelper<short>..cctor
	|
	|-RVA: 0x7E7BB7C Offset: 0x7E7BB7C VA: 0x7E7BB7C
	|-ArraySortHelper<int>..cctor
	|
	|-RVA: 0x7E7DA50 Offset: 0x7E7DA50 VA: 0x7E7DA50
	|-ArraySortHelper<Int32Enum>..cctor
	|
	|-RVA: 0x7E7F924 Offset: 0x7E7F924 VA: 0x7E7F924
	|-ArraySortHelper<long>..cctor
	|
	|-RVA: 0x7E8184C Offset: 0x7E8184C VA: 0x7E8184C
	|-ArraySortHelper<IntPtr>..cctor
	|
	|-RVA: 0x7E8385C Offset: 0x7E8385C VA: 0x7E8385C
	|-ArraySortHelper<IntervalNode>..cctor
	|
	|-RVA: 0x7E85A2C Offset: 0x7E85A2C VA: 0x7E85A2C
	|-ArraySortHelper<IntervalTreeNode>..cctor
	|
	|-RVA: 0x7E87C24 Offset: 0x7E87C24 VA: 0x7E87C24
	|-ArraySortHelper<Matrix4x4>..cctor
	|
	|-RVA: 0x7E89C6C Offset: 0x7E89C6C VA: 0x7E89C6C
	|-ArraySortHelper<object>..cctor
	|
	|-RVA: 0x7E8BC7C Offset: 0x7E8BC7C VA: 0x7E8BC7C
	|-ArraySortHelper<Playable>..cctor
	|
	|-RVA: 0x7E8DDB8 Offset: 0x7E8DDB8 VA: 0x7E8DDB8
	|-ArraySortHelper<PlayableBinding>..cctor
	|
	|-RVA: 0x7E9005C Offset: 0x7E9005C VA: 0x7E9005C
	|-ArraySortHelper<PropertyMetadata>..cctor
	|
	|-RVA: 0x7E92300 Offset: 0x7E92300 VA: 0x7E92300
	|-ArraySortHelper<PropertyMetadata>..cctor
	|
	|-RVA: 0x7E9437C Offset: 0x7E9437C VA: 0x7E9437C
	|-ArraySortHelper<Quaternion>..cctor
	|
	|-RVA: 0x7E965CC Offset: 0x7E965CC VA: 0x7E965CC
	|-ArraySortHelper<RaycastHit>..cctor
	|
	|-RVA: 0x7E987AC Offset: 0x7E987AC VA: 0x7E987AC
	|-ArraySortHelper<RaycastHit2D>..cctor
	|
	|-RVA: 0x7E9A828 Offset: 0x7E9A828 VA: 0x7E9A828
	|-ArraySortHelper<Rect>..cctor
	|
	|-RVA: 0x7E9C6F0 Offset: 0x7E9C6F0 VA: 0x7E9C6F0
	|-ArraySortHelper<ResourceID>..cctor
	|
	|-RVA: 0x7E9E5F8 Offset: 0x7E9E5F8 VA: 0x7E9E5F8
	|-ArraySortHelper<sbyte>..cctor
	|
	|-RVA: 0x7EA04C0 Offset: 0x7EA04C0 VA: 0x7EA04C0
	|-ArraySortHelper<Scene>..cctor
	|
	|-RVA: 0x7EA23A4 Offset: 0x7EA23A4 VA: 0x7EA23A4
	|-ArraySortHelper<float>..cctor
	|
	|-RVA: 0x7EA4918 Offset: 0x7EA4918 VA: 0x7EA4918
	|-ArraySortHelper<SphericalHarmonicsL2>..cctor
	|
	|-RVA: 0x7EA6AF8 Offset: 0x7EA6AF8 VA: 0x7EA6AF8
	|-ArraySortHelper<SubMeshDescriptor>..cctor
	|
	|-RVA: 0x7EA8DAC Offset: 0x7EA8DAC VA: 0x7EA8DAC
	|-ArraySortHelper<SubmeshInstruction>..cctor
	|
	|-RVA: 0x7EAAF7C Offset: 0x7EAAF7C VA: 0x7EAAF7C
	|-ArraySortHelper<UGCBytecodeInstruction>..cctor
	|
	|-RVA: 0x7FE8454 Offset: 0x7FE8454 VA: 0x7FE8454
	|-ArraySortHelper<UIVertex>..cctor
	|
	|-RVA: 0x7FEA408 Offset: 0x7FEA408 VA: 0x7FEA408
	|-ArraySortHelper<UInt128>..cctor
	|
	|-RVA: 0x7FEC2DC Offset: 0x7FEC2DC VA: 0x7FEC2DC
	|-ArraySortHelper<ushort>..cctor
	|
	|-RVA: 0x7FEE1B0 Offset: 0x7FEE1B0 VA: 0x7FEE1B0
	|-ArraySortHelper<uint>..cctor
	|
	|-RVA: 0x7FF0084 Offset: 0x7FF0084 VA: 0x7FF0084
	|-ArraySortHelper<UInt32Enum>..cctor
	|
	|-RVA: 0x7FF1F58 Offset: 0x7FF1F58 VA: 0x7FF1F58
	|-ArraySortHelper<ulong>..cctor
	|
	|-RVA: 0x7FF3E98 Offset: 0x7FF3E98 VA: 0x7FF3E98
	|-ArraySortHelper<Vector2>..cctor
	|
	|-RVA: 0x7FF5DC0 Offset: 0x7FF5DC0 VA: 0x7FF5DC0
	|-ArraySortHelper<Vector2Int>..cctor
	|
	|-RVA: 0x7FF7E84 Offset: 0x7FF7E84 VA: 0x7FF7E84
	|-ArraySortHelper<Vector3>..cctor
	|
	|-RVA: 0x7FF9F00 Offset: 0x7FF9F00 VA: 0x7FF9F00
	|-ArraySortHelper<Vector4>..cctor
	|
	|-RVA: 0x7FFBF10 Offset: 0x7FFBF10 VA: 0x7FFBF10
	|-ArraySortHelper<VertexAttributeDescriptor>..cctor
	|
	|-RVA: 0x7FFFA74 Offset: 0x7FFFA74 VA: 0x7FFFA74
	|-ArraySortHelper<__Il2CppFullySharedGenericType>..cctor
	|
	|-RVA: 0x8001A28 Offset: 0x8001A28 VA: 0x8001A28
	|-ArraySortHelper<AFDNBPBJHOH.GEIKFMLBKKG>..cctor
	|
	|-RVA: 0x8003D6C Offset: 0x8003D6C VA: 0x8003D6C
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.RenderedRow>..cctor
	|
	|-RVA: 0x8005D7C Offset: 0x8005D7C VA: 0x8005D7C
	|-ArraySortHelper<AdminAbuseChatHistoryFeed.StableKey>..cctor
	|
	|-RVA: 0x8007F5C Offset: 0x8007F5C VA: 0x8007F5C
	|-ArraySortHelper<AnimationOutputWeightProcessor.WeightInfo>..cctor
	|
	|-RVA: 0x8009EAC Offset: 0x8009EAC VA: 0x8009EAC
	|-ArraySortHelper<BeforeRenderHelper.OrderBlock>..cctor
	|
	|-RVA: 0x800BDF0 Offset: 0x800BDF0 VA: 0x800BDF0
	|-ArraySortHelper<EIMAALJNGEE.OGFAFDHKNNM>..cctor
	|
	|-RVA: 0x800DD18 Offset: 0x800DD18 VA: 0x800DD18
	|-ArraySortHelper<GrassSystem.GrassBufferInfo>..cctor
	|
	|-RVA: 0x800FE54 Offset: 0x800FE54 VA: 0x800FE54
	|-ArraySortHelper<LightmapStorage.RendererInfo>..cctor
	|
	|-RVA: 0x80124E0 Offset: 0x80124E0 VA: 0x80124E0
	|-ArraySortHelper<ParticleSystem.Particle>..cctor
	|
	|-RVA: 0x8014794 Offset: 0x8014794 VA: 0x8014794
	|-ArraySortHelper<Player.MHCOMBHKKMK>..cctor
	|
	|-RVA: 0x801665C Offset: 0x801665C VA: 0x801665C
	|-ArraySortHelper<PlayerAudioComponent.LACMABJNPLK>..cctor
	|
	|-RVA: 0x801855C Offset: 0x801855C VA: 0x801855C
	|-ArraySortHelper<RegexCharClass.SingleRange>..cctor
	|
	|-RVA: 0x801A670 Offset: 0x801A670 VA: 0x801A670
	|-ArraySortHelper<TimeNotificationBehaviour.NotificationEntry>..cctor
	|
	|-RVA: 0x801C914 Offset: 0x801C914 VA: 0x801C914
	|-ArraySortHelper<UGCAssetProviderStore.IndexFileCandidate>..cctor
	|
	|-RVA: 0x801E854 Offset: 0x801E854 VA: 0x801E854
	|-ArraySortHelper<UIAnniversary10CollectionRingProgressHelper.MaskWindow>..cctor
	|
	|-RVA: 0x8020990 Offset: 0x8020990 VA: 0x8020990
	|-ArraySortHelper<UIInGameScene.ItemMarkOverlapEntry>..cctor
	|
	|-RVA: 0x80228B8 Offset: 0x80228B8 VA: 0x80228B8
	|-ArraySortHelper<UIModelAdminAbuse.PlayerStateBuff>..cctor
	|
	|-RVA: 0x80249F4 Offset: 0x80249F4 VA: 0x80249F4
	|-ArraySortHelper<UIPanel.NativeDrawCallRange>..cctor
	|
	|-RVA: 0x8195CC0 Offset: 0x8195CC0 VA: 0x8195CC0
	|-ArraySortHelper<UnitySynchronizationContext.WorkRequest>..cctor
	*/
}
