using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000335 RID: 821
	public class FleePosition : ScriptComponentBehavior
	{
		// Token: 0x06002E76 RID: 11894 RVA: 0x000B3CF4 File Offset: 0x000B1EF4
		protected internal override void OnInit()
		{
			this.CollectNodes();
			bool flag = false;
			if (this.Side == "both")
			{
				this._side = BattleSideEnum.None;
			}
			else if (this.Side == "attacker")
			{
				this._side = (flag ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
			}
			else if (this.Side == "defender")
			{
				this._side = (flag ? BattleSideEnum.Attacker : BattleSideEnum.Defender);
			}
			else
			{
				this._side = BattleSideEnum.None;
			}
			if (base.GameEntity.HasTag("sally_out"))
			{
				if (Mission.Current.IsSallyOutBattle)
				{
					Mission.Current.AddFleePosition(this);
					return;
				}
			}
			else
			{
				Mission.Current.AddFleePosition(this);
			}
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x000B3DA5 File Offset: 0x000B1FA5
		public BattleSideEnum GetSide()
		{
			return this._side;
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x000B3DAD File Offset: 0x000B1FAD
		protected internal override void OnEditorInit()
		{
			this.CollectNodes();
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x000B3DB8 File Offset: 0x000B1FB8
		private void CollectNodes()
		{
			this._nodes.Clear();
			int childCount = base.GameEntity.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				this._nodes.Add(base.GameEntity.GetChild(i).GlobalPosition);
			}
			if (this._nodes.IsEmpty<Vec3>())
			{
				this._nodes.Add(base.GameEntity.GlobalPosition);
			}
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x000B3E34 File Offset: 0x000B2034
		protected internal override void OnEditorTick(float dt)
		{
			this.CollectNodes();
			bool flag = base.GameEntity.IsSelectedOnEditor();
			int childCount = base.GameEntity.ChildCount;
			int num = 0;
			while (!flag && num < childCount)
			{
				flag = base.GameEntity.GetChild(num).IsSelectedOnEditor();
				num++;
			}
			if (flag)
			{
				for (int i = 0; i < this._nodes.Count; i++)
				{
					int num2 = this._nodes.Count - 1;
				}
			}
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x000B3EBC File Offset: 0x000B20BC
		public Vec3 GetClosestPointToEscape(Vec2 position)
		{
			if (this._nodes.Count == 1)
			{
				return this._nodes[0];
			}
			float num = float.MaxValue;
			Vec3 result = this._nodes[0];
			for (int i = 0; i < this._nodes.Count - 1; i++)
			{
				Vec3 vec = this._nodes[i];
				Vec3 vec2 = this._nodes[i + 1];
				float num2 = vec.DistanceSquared(vec2);
				if (num2 > 0f)
				{
					float f = MathF.Max(0f, MathF.Min(1f, Vec2.DotProduct(position - vec.AsVec2, vec2.AsVec2 - vec.AsVec2) / num2));
					Vec3 vec3 = vec + f * (vec2 - vec);
					float num3 = vec3.AsVec2.DistanceSquared(position);
					if (num > num3)
					{
						num = num3;
						result = vec3;
					}
				}
				else
				{
					num = 0f;
					result = vec;
				}
			}
			return result;
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x000B3FC4 File Offset: 0x000B21C4
		protected internal override bool MovesEntity()
		{
			return true;
		}

		// Token: 0x04001263 RID: 4707
		private List<Vec3> _nodes = new List<Vec3>();

		// Token: 0x04001264 RID: 4708
		private BattleSideEnum _side;

		// Token: 0x04001265 RID: 4709
		public string Side = "both";
	}
}
