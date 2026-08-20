using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000081 RID: 129
	public class MissionViewsContainer
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x00024A0C File Offset: 0x00022C0C
		public MissionViewsContainer()
		{
			this._missionViews = new List<MissionView>();
			this._missionViewsCopy = this._missionViews.ToList<MissionView>();
			this._missionViewsCopiedFrame = Utilities.EngineFrameNo;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00024A42 File Offset: 0x00022C42
		public void Add(MissionView missionView)
		{
			this._missionViews.Add(missionView);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00024A50 File Offset: 0x00022C50
		public void Remove(MissionView missionView)
		{
			this._missionViews.Remove(missionView);
			missionView.IsFinalized = true;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00024A66 File Offset: 0x00022C66
		public bool Contains(MissionView missionView)
		{
			return this._missionViews.Contains(missionView);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00024A74 File Offset: 0x00022C74
		public bool Any(Func<MissionView, bool> predicate)
		{
			return this._missionViews.Any(predicate);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00024A84 File Offset: 0x00022C84
		public void ForEach(Action<MissionView> action)
		{
			foreach (MissionView missionView in this.GetMissionViewsCopy())
			{
				if (!missionView.IsFinalized)
				{
					action(missionView);
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00024AE0 File Offset: 0x00022CE0
		private List<MissionView> GetMissionViewsCopy()
		{
			int engineFrameNo = Utilities.EngineFrameNo;
			if (this._missionViewsCopiedFrame != engineFrameNo)
			{
				this._missionViewsCopy = this._missionViews.ToList<MissionView>();
				this._missionViewsCopiedFrame = engineFrameNo;
			}
			return this._missionViewsCopy;
		}

		// Token: 0x040002C5 RID: 709
		private List<MissionView> _missionViews;

		// Token: 0x040002C6 RID: 710
		private List<MissionView> _missionViewsCopy;

		// Token: 0x040002C7 RID: 711
		private int _missionViewsCopiedFrame = -1;
	}
}
