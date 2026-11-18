using System;

public ref struct MaskedOcclusionCulling
{
	public enum BackfaceWinding
	{
		None = 0,
		Clockwise = 1,
		CounterClockwise = 2
	}

	[Flags]
	public enum ClipPlanes
	{
		None = 0,
		Near = 1,
		Left = 2,
		Right = 4,
		Bottom = 8,
		Top = 0x10,
		Sides = 0x1E,
		All = 0x1F
	}

	public enum CullingResult
	{
		Visible = 0,
		Occluded = 1,
		ViewCulled = 3
	}

	public enum Implementation
	{
		Sse2 = 0,
		Sse41 = 1,
		Avx2 = 2,
		Avx512 = 3
	}

	public struct OcclusionCullingStatistics
	{
		public struct Occluders
		{
			public long mNumProcessedTriangles;

			public long mNumRasterizedTriangles;

			public long mNumTilesTraversed;

			public long mNumTilesUpdated;

			public long mNumTilesMerged;
		}

		public struct Occludees
		{
			public long mNumProcessedRectangles;

			public long mNumProcessedTriangles;

			public long mNumRasterizedTriangles;

			public long mNumTilesTraversed;
		}

		public Occluders mOccluders;

		public Occludees mOccludees;
	}

	public struct ScissorRect
	{
		public int mMinX;

		public int mMinY;

		public int mMaxX;

		public int mMaxY;

		public ScissorRect(int minX, int minY, int maxX, int maxY)
		{
			mMinX = minX;
			mMinY = minY;
			mMaxX = maxX;
			mMaxY = maxY;
		}
	}

	public struct TriList
	{
		public uint mNumTriangles;

		public uint mTriIdx;

		public unsafe float* mPtr;
	}

	public struct VertexLayout
	{
		public int mStride;

		public int mOffsetY;

		public int mOffsetZW;

		public VertexLayout(int stride, int offsetY, int offsetZW)
		{
			mStride = stride;
			mOffsetY = offsetY;
			mOffsetZW = offsetZW;
		}
	}

	public MaskedOcclusionCulling(Implementation RequestedSIMD)
	{
	}

	public unsafe MaskedOcclusionCulling(Implementation RequestedSIMD, delegate* unmanaged[Cdecl]<nuint, nuint, void*> alignedAlloc, delegate* unmanaged[Cdecl]<void*, void> alignedFree)
	{
	}

	public void SetResolution(uint width, uint height)
	{
	}

	public unsafe readonly void GetResolution(uint* width, uint* height)
	{
		if (width != null)
		{
			*width = 0u;
		}
		if (height != null)
		{
			*height = 0u;
		}
	}

	public readonly void GetResolution(out uint width, out uint height)
	{
		width = 0u;
		height = 0u;
	}

	public unsafe void ComputeBinWidthHeight(uint nBinsW, uint nBinsH, uint* outBinWidth, uint* outBinHeight)
	{
		if (outBinWidth != null)
		{
			*outBinWidth = 0u;
		}
		if (outBinHeight != null)
		{
			*outBinHeight = 0u;
		}
	}

	public void ComputeBinWidthHeight(uint nBinsW, uint nBinsH, out uint outBinWidth, out uint outBinHeight)
	{
		outBinWidth = 0u;
		outBinHeight = 0u;
	}

	public void SetNearClipPlane(float nearDist)
	{
	}

	public readonly float GetNearClipPlane()
	{
		return 0f;
	}

	public void ClearBuffer()
	{
	}

	public unsafe void MergeBuffer(MaskedOcclusionCulling* BufferB)
	{
	}

	public unsafe CullingResult RenderTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix, BackfaceWinding bfWinding, ClipPlanes clipPlaneMask, VertexLayout* vtxLayout)
	{
		return CullingResult.Visible;
	}

	public unsafe CullingResult RenderTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix = null, BackfaceWinding bfWinding = BackfaceWinding.Clockwise, ClipPlanes clipPlaneMask = ClipPlanes.All)
	{
		return CullingResult.Visible;
	}

	public CullingResult TestRect(float xmin, float ymin, float xmax, float ymax, float wmin)
	{
		return CullingResult.Visible;
	}

	public unsafe CullingResult TestTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix, BackfaceWinding bfWinding, ClipPlanes clipPlaneMask, VertexLayout* vtxLayout)
	{
		return CullingResult.Visible;
	}

	public unsafe CullingResult TestTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix = null, BackfaceWinding bfWinding = BackfaceWinding.Clockwise, ClipPlanes clipPlaneMask = ClipPlanes.All)
	{
		return CullingResult.Visible;
	}

	public unsafe void BinTriangles(float* inVtx, uint* inTris, int nTris, TriList* triLists, uint nBinsW, uint nBinsH, float* modelToClipMatrix, BackfaceWinding bfWinding, ClipPlanes clipPlaneMask, VertexLayout* vtxLayout)
	{
	}

	public unsafe void BinTriangles(float* inVtx, uint* inTris, int nTris, TriList* triLists, uint nBinsW, uint nBinsH, float* modelToClipMatrix = null, BackfaceWinding bfWinding = BackfaceWinding.Clockwise, ClipPlanes clipPlaneMask = ClipPlanes.All)
	{
	}

	public unsafe void RenderTriList(TriList* triList, ScissorRect* scissor)
	{
	}

	public unsafe void ComputePixelDepthBuffer(float* depthData, bool flipY)
	{
	}

	public unsafe void GetStatistics(OcclusionCullingStatistics* stats)
	{
		if (stats != null)
		{
			*stats = default(OcclusionCullingStatistics);
		}
	}

	public Implementation GetImplementation()
	{
		return Implementation.Sse2;
	}

	public unsafe static void TransformVertices(float* mtx, float* inVtx, float* xfVtx, uint nVtx, VertexLayout* vtxLayout)
	{
	}

	public unsafe static void TransformVertices(float* mtx, float* inVtx, float* xfVtx, uint nVtx)
	{
	}

	public unsafe void GetAllocFreeCallback(delegate* unmanaged[Cdecl]<nuint, nuint, void*>* alignedAlloc, delegate* unmanaged[Cdecl]<void*, void>* alignedFree)
	{
		if (alignedAlloc != null)
		{
			*alignedAlloc = null;
		}
		if (alignedFree != null)
		{
			*alignedFree = null;
		}
	}

	public unsafe bool RecorderStart(sbyte* outputFilePath)
	{
		return false;
	}

	public bool RecorderStart(string outputFilePath)
	{
		return false;
	}

	public readonly void RecorderStop()
	{
	}

	public unsafe void RecordRenderTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix, ClipPlanes clipPlaneMask, BackfaceWinding bfWinding, VertexLayout* vtxLayout, CullingResult cullingResult = (CullingResult)(-1))
	{
	}

	public unsafe void RecordRenderTriangles(float* inVtx, uint* inTris, int nTris, float* modelToClipMatrix, ClipPlanes clipPlaneMask, BackfaceWinding bfWinding)
	{
	}

	public void Dispose()
	{
	}
}
