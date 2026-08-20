using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD
{
	// Token: 0x02000059 RID: 89
	public class ReloadPhaseItemVM : ViewModel
	{
		// Token: 0x0600073B RID: 1851 RVA: 0x00019FE1 File Offset: 0x000181E1
		public ReloadPhaseItemVM(float progress, float relativeDurationToMaxDuration)
		{
			this.Update(progress, relativeDurationToMaxDuration);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00019FF1 File Offset: 0x000181F1
		public void Update(float progress, float relativeDurationToMaxDuration)
		{
			this.Progress = progress;
			this.RelativeDurationToMaxDuration = relativeDurationToMaxDuration;
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001A001 File Offset: 0x00018201
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001A009 File Offset: 0x00018209
		[DataSourceProperty]
		public float Progress
		{
			get
			{
				return this._progress;
			}
			set
			{
				if (value != this._progress)
				{
					this._progress = value;
					base.OnPropertyChangedWithValue(value, "Progress");
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0001A027 File Offset: 0x00018227
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0001A02F File Offset: 0x0001822F
		[DataSourceProperty]
		public float RelativeDurationToMaxDuration
		{
			get
			{
				return this._relativeDurationToMaxDuration;
			}
			set
			{
				if (value != this._relativeDurationToMaxDuration)
				{
					this._relativeDurationToMaxDuration = value;
					base.OnPropertyChangedWithValue(value, "RelativeDurationToMaxDuration");
				}
			}
		}

		// Token: 0x0400033A RID: 826
		private float _progress;

		// Token: 0x0400033B RID: 827
		private float _relativeDurationToMaxDuration;
	}
}
