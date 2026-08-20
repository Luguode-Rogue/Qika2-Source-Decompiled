using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200035F RID: 863
	public class StandingPointWithVolumeBox : StandingPointWithWeaponRequirement
	{
		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060031B2 RID: 12722 RVA: 0x000CA4D4 File Offset: 0x000C86D4
		public override Agent.AIScriptedFrameFlags DisableScriptedFrameFlags
		{
			get
			{
				return Agent.AIScriptedFrameFlags.NoAttack;
			}
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x000CA4D8 File Offset: 0x000C86D8
		public override bool IsDisabledForAgent(Agent agent)
		{
			return base.IsDisabledForAgent(agent) || MathF.Abs(agent.Position.z - base.GameEntity.GlobalPosition.z) > 2f || agent.Position.DistanceSquared(base.GameEntity.GlobalPosition) > 100f;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000CA53E File Offset: 0x000C873E
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			MBEditor.IsEntitySelected(base.GameEntity);
		}

		// Token: 0x040014D8 RID: 5336
		private const float MaxUserAgentDistance = 10f;

		// Token: 0x040014D9 RID: 5337
		private const float MaxUserAgentElevation = 2f;

		// Token: 0x040014DA RID: 5338
		public string VolumeBoxTag = "volumebox";
	}
}
