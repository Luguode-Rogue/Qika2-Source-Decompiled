using System;
using System.Linq.Expressions;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200033F RID: 831
	public class RoadStart : ScriptComponentBehavior
	{
		// Token: 0x06002EBA RID: 11962 RVA: 0x000B5074 File Offset: 0x000B3274
		protected internal override void OnInit()
		{
			this.pathEntity = TaleWorlds.Engine.GameEntity.CreateEmpty(base.Scene, false, true, true);
			this.pathEntity.Name = "Road_Entity";
			this.UpdatePathMesh();
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000B50A0 File Offset: 0x000B32A0
		protected internal override void OnEditorInit()
		{
			this.OnInit();
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000B50A8 File Offset: 0x000B32A8
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			if (this.pathEntity != null)
			{
				this.pathEntity.Remove(removeReason);
			}
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000B50CC File Offset: 0x000B32CC
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (base.Scene.IsEntityFrameChanged(base.GameEntity.Name))
			{
				this.UpdatePathMesh();
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000B5104 File Offset: 0x000B3304
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == MBGlobals.GetMemberName<string>(Expression.Lambda<Func<string>>(Expression.Field(Expression.Constant(this, typeof(RoadStart)), fieldof(RoadStart.materialName)), Array.Empty<ParameterExpression>())))
			{
				this.UpdatePathMesh();
			}
			if (this.pathMesh != null)
			{
				this.pathMesh.SetVectorArgument2(this.textureSweepX, this.textureSweepY, 0f, 0f);
			}
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x000B5184 File Offset: 0x000B3384
		private void UpdatePathMesh()
		{
			this.pathEntity.ClearComponents();
			this.pathMesh = MetaMesh.CreateMetaMesh(null);
			Material fromResource = Material.GetFromResource(this.materialName);
			if (fromResource != null)
			{
				this.pathMesh.SetMaterial(fromResource);
			}
			else
			{
				this.pathMesh.SetMaterial(Material.GetDefaultMaterial());
			}
			this.pathEntity.AddMultiMesh(this.pathMesh, true);
			this.pathMesh.SetVectorArgument2(this.textureSweepX, this.textureSweepY, 0f, 0f);
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000B520E File Offset: 0x000B340E
		protected internal override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x0400128E RID: 4750
		public float textureSweepX;

		// Token: 0x0400128F RID: 4751
		public float textureSweepY;

		// Token: 0x04001290 RID: 4752
		public string materialName = "blood_decal_terrain_material";

		// Token: 0x04001291 RID: 4753
		private GameEntity pathEntity;

		// Token: 0x04001292 RID: 4754
		private MetaMesh pathMesh;
	}
}
