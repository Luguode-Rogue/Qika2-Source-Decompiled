using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A8 RID: 936
	public class StealthBox : ScriptComponentBehavior
	{
		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x0600357A RID: 13690 RVA: 0x000DC528 File Offset: 0x000DA728
		// (remove) Token: 0x0600357B RID: 13691 RVA: 0x000DC55C File Offset: 0x000DA75C
		public static event Action<StealthBox> OnBoxInitialized;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x0600357C RID: 13692 RVA: 0x000DC590 File Offset: 0x000DA790
		// (remove) Token: 0x0600357D RID: 13693 RVA: 0x000DC5C4 File Offset: 0x000DA7C4
		public static event Action<StealthBox> OnBoxRemoved;

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x000DC5F7 File Offset: 0x000DA7F7
		public bool CoversStandingAgents
		{
			get
			{
				return this._coversStandingAgents;
			}
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x000DC600 File Offset: 0x000DA800
		protected internal override void OnInit()
		{
			base.OnInit();
			MetaMesh metaMesh = base.GameEntity.GetMetaMesh(0);
			if (metaMesh != null)
			{
				base.GameEntity.RemoveMultiMesh(metaMesh);
			}
			Action<StealthBox> onBoxInitialized = StealthBox.OnBoxInitialized;
			if (onBoxInitialized == null)
			{
				return;
			}
			onBoxInitialized(this);
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000DC64C File Offset: 0x000DA84C
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			Action<StealthBox> onBoxRemoved = StealthBox.OnBoxRemoved;
			if (onBoxRemoved == null)
			{
				return;
			}
			onBoxRemoved(this);
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x000DC668 File Offset: 0x000DA868
		public bool IsPointInside(Vec3 point)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 scaleVector = globalFrame.rotation.GetScaleVector();
			if (globalFrame.origin.DistanceSquared(point) > scaleVector.LengthSquared)
			{
				return false;
			}
			Vec3 vec = new Vec3(1f / scaleVector.x, 1f / scaleVector.y, 1f / scaleVector.z, -1f);
			globalFrame.rotation.ApplyScaleLocal(vec);
			point = globalFrame.TransformToLocal(point);
			return MathF.Abs(point.x) <= scaleVector.x / 2f && MathF.Abs(point.y) <= scaleVector.y / 2f && point.z >= 0f && point.z <= scaleVector.z;
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x000DC743 File Offset: 0x000DA943
		public bool IsAgentInside(Agent agent)
		{
			return this.IsPointInside(agent.Position);
		}

		// Token: 0x040016B5 RID: 5813
		[EditableScriptComponentVariable(true, "")]
		private bool _coversStandingAgents;
	}
}
