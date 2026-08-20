using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BD RID: 189
	public class ShipShieldComponent : DestructableComponent
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0007183D File Offset: 0x0006FA3D
		public override bool IsFocusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00071840 File Offset: 0x0006FA40
		private ShipShieldComponent()
		{
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00071853 File Offset: 0x0006FA53
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00071868 File Offset: 0x0006FA68
		public void RegisterRampEntityDisablingShield(GameEntity connectionEntity)
		{
			if (this._disablingConnectionEntities.Count == 0)
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
			}
			this._disablingConnectionEntities.Add(connectionEntity);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x000718A0 File Offset: 0x0006FAA0
		public void DeregisterRampEntityDisablingShield(GameEntity connectionEntity)
		{
			if (this._disablingConnectionEntities.Remove(connectionEntity) && this._disablingConnectionEntities.Count == 0)
			{
				base.GameEntity.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x04000930 RID: 2352
		private List<GameEntity> _disablingConnectionEntities = new List<GameEntity>();
	}
}
