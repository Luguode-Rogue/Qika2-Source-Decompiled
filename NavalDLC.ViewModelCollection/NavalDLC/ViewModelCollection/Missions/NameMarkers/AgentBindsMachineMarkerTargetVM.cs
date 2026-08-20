using System;
using NavalDLC.Missions.Objects.UsableMachines;
using SandBox.ViewModelCollection.Missions.NameMarker;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.Missions.NameMarkers
{
	// Token: 0x0200002D RID: 45
	public class AgentBindsMachineMarkerTargetVM : MissionNameMarkerTargetVM<AgentBindsMachine>
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x000141BC File Offset: 0x000123BC
		public AgentBindsMachineMarkerTargetVM(AgentBindsMachine target) : base(target)
		{
			base.NameType = "Normal";
			base.IconType = "prisoner";
			this.RefreshValues();
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000141E4 File Offset: 0x000123E4
		public override void UpdatePosition(Camera missionCamera)
		{
			if (Agent.Main == null || !base.Target.IsStandingPointAvailableForAgent(Agent.Main))
			{
				base.ScreenPosition = new Vec2(-5000f, -5000f);
				base.Distance = -1;
				return;
			}
			base.UpdatePositionWith(missionCamera, base.Target.GameEntity.GlobalPosition + base.Target.GameEntity.GetGlobalFrame().rotation.u * 1.5f);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001426D File Offset: 0x0001246D
		protected override TextObject GetName()
		{
			return new TextObject("{=mx9zqEzQ}Unchain", null);
		}
	}
}
