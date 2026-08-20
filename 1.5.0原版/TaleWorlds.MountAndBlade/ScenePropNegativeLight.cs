using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000341 RID: 833
	public class ScenePropNegativeLight : ScriptComponentBehavior
	{
		// Token: 0x06002EC9 RID: 11977 RVA: 0x000B53F6 File Offset: 0x000B35F6
		protected internal override void OnEditorTick(float dt)
		{
			this.SetMeshParameters();
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x000B5400 File Offset: 0x000B3600
		private void SetMeshParameters()
		{
			MetaMesh metaMesh = base.GameEntity.GetMetaMesh(0);
			if (metaMesh != null)
			{
				metaMesh.SetVectorArgument(this.Flatness_X, this.Flatness_Y, this.Flatness_Z, this.Alpha);
				if (this.Is_Dark_Light)
				{
					metaMesh.SetVectorArgument2(1f, 0f, 0f, 0f);
					return;
				}
				metaMesh.SetVectorArgument2(0f, 0f, 0f, 0f);
			}
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x000B5481 File Offset: 0x000B3681
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetMeshParameters();
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x000B548F File Offset: 0x000B368F
		protected internal override bool IsOnlyVisual()
		{
			return true;
		}

		// Token: 0x0400129F RID: 4767
		public float Flatness_X;

		// Token: 0x040012A0 RID: 4768
		public float Flatness_Y;

		// Token: 0x040012A1 RID: 4769
		public float Flatness_Z;

		// Token: 0x040012A2 RID: 4770
		public float Alpha = 1f;

		// Token: 0x040012A3 RID: 4771
		public bool Is_Dark_Light = true;
	}
}
