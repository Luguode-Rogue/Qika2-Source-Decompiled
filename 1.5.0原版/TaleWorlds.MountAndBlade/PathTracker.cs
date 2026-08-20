using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200033C RID: 828
	public class PathTracker
	{
		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000B4DE4 File Offset: 0x000B2FE4
		// (set) Token: 0x06002EA2 RID: 11938 RVA: 0x000B4DEC File Offset: 0x000B2FEC
		public float TotalDistanceTraveled { get; set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000B4DF5 File Offset: 0x000B2FF5
		public bool HasChanged
		{
			get
			{
				return this._path != null && this._version < this._path.GetVersion();
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x000B4E1A File Offset: 0x000B301A
		public bool IsValid
		{
			get
			{
				return this._path != null;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000B4E28 File Offset: 0x000B3028
		public bool HasReachedEnd
		{
			get
			{
				return this.TotalDistanceTraveled >= this._path.TotalDistance;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000B4E40 File Offset: 0x000B3040
		public float PathTraveledPercentage
		{
			get
			{
				return this.TotalDistanceTraveled / this._path.TotalDistance;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000B4E54 File Offset: 0x000B3054
		public MatrixFrame CurrentFrame
		{
			get
			{
				MatrixFrame frameForDistance = this._path.GetFrameForDistance(this.TotalDistanceTraveled);
				frameForDistance.rotation.RotateAboutUp(3.1415927f);
				frameForDistance.rotation.ApplyScaleLocal(this._initialScale);
				return frameForDistance;
			}
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x000B4E97 File Offset: 0x000B3097
		public PathTracker(Path path, Vec3 initialScaleOfEntity)
		{
			this._path = path;
			this._initialScale = initialScaleOfEntity;
			if (path != null)
			{
				this.UpdateVersion();
			}
			this.Reset();
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000B4EC9 File Offset: 0x000B30C9
		public void UpdateVersion()
		{
			this._version = this._path.GetVersion();
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x000B4EDC File Offset: 0x000B30DC
		public bool PathExists()
		{
			return this._path != null;
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x000B4EEA File Offset: 0x000B30EA
		public void Advance(float deltaDistance)
		{
			this.TotalDistanceTraveled += deltaDistance;
			this.TotalDistanceTraveled = MathF.Min(this.TotalDistanceTraveled, this._path.TotalDistance);
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x000B4F16 File Offset: 0x000B3116
		public float GetPathLength()
		{
			return this._path.TotalDistance;
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000B4F23 File Offset: 0x000B3123
		public void CurrentFrameAndColor(out MatrixFrame frame, out Vec3 color)
		{
			this._path.GetFrameAndColorForDistance(this.TotalDistanceTraveled, out frame, out color);
			frame.rotation.RotateAboutUp(3.1415927f);
			frame.rotation.ApplyScaleLocal(this._initialScale);
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000B4F59 File Offset: 0x000B3159
		public void Reset()
		{
			this.TotalDistanceTraveled = 0f;
		}

		// Token: 0x04001288 RID: 4744
		private readonly Path _path;

		// Token: 0x04001289 RID: 4745
		private readonly Vec3 _initialScale;

		// Token: 0x0400128A RID: 4746
		private int _version = -1;
	}
}
