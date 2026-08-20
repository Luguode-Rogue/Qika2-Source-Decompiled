using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x02000031 RID: 49
	public abstract class MissionNameMarkerProvider
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x000106A0 File Offset: 0x0000E8A0
		public MissionNameMarkerProvider()
		{
		}

		// Token: 0x060003D4 RID: 980
		public abstract void CreateMarkers(List<MissionNameMarkerTargetBaseVM> markers);

		// Token: 0x060003D5 RID: 981 RVA: 0x000106A8 File Offset: 0x0000E8A8
		public void Initialize(Mission mission, Action onSetMarkersDirty)
		{
			this.OnInitialize(mission);
			this._initialized = true;
			this._onSetMarkersDirty = onSetMarkersDirty;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000106BF File Offset: 0x0000E8BF
		public void Destroy(Mission mission)
		{
			this.OnDestroy(mission);
			this._initialized = false;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000106CF File Offset: 0x0000E8CF
		public void Tick(float dt)
		{
			this.OnTick(dt);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000106D8 File Offset: 0x0000E8D8
		protected virtual void OnInitialize(Mission mission)
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000106DA File Offset: 0x0000E8DA
		protected virtual void OnDestroy(Mission mission)
		{
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000106DC File Offset: 0x0000E8DC
		protected virtual void OnTick(float dt)
		{
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000106DE File Offset: 0x0000E8DE
		protected void SetMarkersDirty()
		{
			this._onSetMarkersDirty();
		}

		// Token: 0x04000207 RID: 519
		private Action _onSetMarkersDirty;

		// Token: 0x04000208 RID: 520
		private bool _initialized;
	}
}
