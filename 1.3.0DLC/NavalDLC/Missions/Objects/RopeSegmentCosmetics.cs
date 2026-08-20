using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A2 RID: 162
	[ScriptComponentParams("ship_visual_only", "rope_segment_cosmetics")]
	internal class RopeSegmentCosmetics : ScriptComponentBehavior
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00059E7F File Offset: 0x0005807F
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x00059E87 File Offset: 0x00058087
		public bool IsBurningNode { get; private set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00059E90 File Offset: 0x00058090
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x00059E98 File Offset: 0x00058098
		public float RopeLocalPosition
		{
			get
			{
				return this._ropeLocalPosition;
			}
			set
			{
				this._ropeLocalPosition = value;
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00059EA1 File Offset: 0x000580A1
		protected override void OnInit()
		{
			base.OnInit();
			this.FetchEntities();
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00059EAF File Offset: 0x000580AF
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this.FetchEntities();
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00059EBD File Offset: 0x000580BD
		protected override void OnEditorTick(float dt)
		{
			this.FetchEntities();
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00059EC8 File Offset: 0x000580C8
		private void FetchEntities()
		{
			this.IsBurningNode = base.GameEntity.HasTag("burning_node");
		}

		// Token: 0x04000738 RID: 1848
		[EditableScriptComponentVariable(true, "Normalized Location wrt Rope")]
		private float _ropeLocalPosition = 0.5f;
	}
}
