using System;
using System.Collections.Generic;
using NavalDLC.Map;
using NavalDLC.View.Map.Visuals;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;

namespace NavalDLC.View.Map.Managers
{
	// Token: 0x0200003A RID: 58
	public class StormVisualManager : EntityVisualManagerBase<Storm>
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000DFBE File Offset: 0x0000C1BE
		public static StormVisualManager Current
		{
			get
			{
				return SandBoxViewSubModule.SandBoxViewVisualManager.GetEntityComponent<StormVisualManager>();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000DFCA File Offset: 0x0000C1CA
		public override int Priority
		{
			get
			{
				return 80;
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		public StormVisualManager()
		{
			this._allStormVisuals = new List<StormVisual>();
			NavalDLCEvents.OnStormCreatedEvent.AddNonSerializedListener(this, new Action<Storm>(this.StormCreated));
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				StormVisual item = new StormVisual(storm);
				this._allStormVisuals.Add(item);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000E060 File Offset: 0x0000C260
		private void StormCreated(Storm storm)
		{
			this._allStormVisuals.Add(new StormVisual(storm));
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000E074 File Offset: 0x0000C274
		public override MapEntityVisual<Storm> GetVisualOfEntity(Storm entity)
		{
			foreach (StormVisual stormVisual in this._allStormVisuals)
			{
				if (stormVisual.MapEntity == entity)
				{
					return stormVisual;
				}
			}
			return null;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public override void OnVisualTick(MapScreen screen, float realDt, float dt)
		{
			for (int i = this._allStormVisuals.Count - 1; i >= 0; i--)
			{
				StormVisual stormVisual = this._allStormVisuals[i];
				stormVisual.Tick();
				if (stormVisual.IsReadyToBeReleased)
				{
					this._allStormVisuals.RemoveAt(i);
				}
			}
		}

		// Token: 0x040000CF RID: 207
		private readonly List<StormVisual> _allStormVisuals;
	}
}
