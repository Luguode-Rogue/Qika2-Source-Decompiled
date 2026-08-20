using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Objects
{
	// Token: 0x02000102 RID: 258
	public class BoardGameDecal : ScriptComponentBehavior
	{
		// Token: 0x06000CF1 RID: 3313 RVA: 0x0005EF9A File Offset: 0x0005D19A
		protected override void OnInit()
		{
			base.OnInit();
			this.SetAlpha(0f);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0005EFB0 File Offset: 0x0005D1B0
		public void SetAlpha(float alpha)
		{
			base.GameEntity.SetAlpha(alpha);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0005EFCC File Offset: 0x0005D1CC
		protected override bool MovesEntity()
		{
			return false;
		}
	}
}
