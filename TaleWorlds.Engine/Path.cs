using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000074 RID: 116
	[EngineClass("rglPath")]
	public sealed class Path : NativeObject
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0000AC03 File Offset: 0x00008E03
		public int NumberOfPoints
		{
			get
			{
				return EngineApplicationInterface.IPath.GetNumberOfPoints(base.Pointer);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0000AC15 File Offset: 0x00008E15
		public float TotalDistance
		{
			get
			{
				return EngineApplicationInterface.IPath.GetTotalLength(base.Pointer);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0000AC27 File Offset: 0x00008E27
		internal Path(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0000AC38 File Offset: 0x00008E38
		public MatrixFrame GetHermiteFrameForDt(float phase, int first_point)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			EngineApplicationInterface.IPath.GetHermiteFrameForDt(base.Pointer, ref identity, phase, first_point);
			return identity;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0000AC60 File Offset: 0x00008E60
		public MatrixFrame GetFrameForDistance(float distance)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			EngineApplicationInterface.IPath.GetHermiteFrameForDistance(base.Pointer, ref identity, distance);
			return identity;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0000AC88 File Offset: 0x00008E88
		public MatrixFrame GetNearestFrameWithValidAlphaForDistance(float distance, bool searchForward = true, float alphaThreshold = 0.5f)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			EngineApplicationInterface.IPath.GetNearestHermiteFrameWithValidAlphaForDistance(base.Pointer, ref identity, distance, searchForward, alphaThreshold);
			return identity;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0000ACB1 File Offset: 0x00008EB1
		public void GetFrameAndColorForDistance(float distance, out MatrixFrame frame, out Vec3 color)
		{
			frame = MatrixFrame.Identity;
			EngineApplicationInterface.IPath.GetHermiteFrameAndColorForDistance(base.Pointer, out frame, out color, distance);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0000ACD1 File Offset: 0x00008ED1
		public float GetArcLength(int first_point)
		{
			return EngineApplicationInterface.IPath.GetArcLength(base.Pointer, first_point);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		public void GetPoints(MatrixFrame[] points)
		{
			EngineApplicationInterface.IPath.GetPoints(base.Pointer, points);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0000ACF7 File Offset: 0x00008EF7
		public float GetTotalLength()
		{
			return EngineApplicationInterface.IPath.GetTotalLength(base.Pointer);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0000AD09 File Offset: 0x00008F09
		public int GetVersion()
		{
			return EngineApplicationInterface.IPath.GetVersion(base.Pointer);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0000AD1B File Offset: 0x00008F1B
		public void SetFrameOfPoint(int pointIndex, ref MatrixFrame frame)
		{
			EngineApplicationInterface.IPath.SetFrameOfPoint(base.Pointer, pointIndex, ref frame);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0000AD2F File Offset: 0x00008F2F
		public void SetTangentPositionOfPoint(int pointIndex, int tangentIndex, ref Vec3 position)
		{
			EngineApplicationInterface.IPath.SetTangentPositionOfPoint(base.Pointer, pointIndex, tangentIndex, ref position);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0000AD44 File Offset: 0x00008F44
		public int AddPathPoint(int newNodeIndex)
		{
			return EngineApplicationInterface.IPath.AddPathPoint(base.Pointer, newNodeIndex);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0000AD57 File Offset: 0x00008F57
		public void DeletePathPoint(int nodeIndex)
		{
			EngineApplicationInterface.IPath.DeletePathPoint(base.Pointer, nodeIndex);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0000AD6A File Offset: 0x00008F6A
		public bool HasValidAlphaAtPathPoint(int nodeIndex, float alphaThreshold = 0.5f)
		{
			return EngineApplicationInterface.IPath.HasValidAlphaAtPathPoint(base.Pointer, nodeIndex, alphaThreshold);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0000AD7E File Offset: 0x00008F7E
		public string GetName()
		{
			return EngineApplicationInterface.IPath.GetName(base.Pointer);
		}
	}
}
