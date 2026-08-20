using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A7 RID: 935
	public class ShipVisual : ScriptComponentBehavior
	{
		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x0600356B RID: 13675 RVA: 0x000DC3C2 File Offset: 0x000DA5C2
		// (set) Token: 0x0600356C RID: 13676 RVA: 0x000DC3CA File Offset: 0x000DA5CA
		public int Seed { get; private set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x0600356D RID: 13677 RVA: 0x000DC3D3 File Offset: 0x000DA5D3
		// (set) Token: 0x0600356E RID: 13678 RVA: 0x000DC3DB File Offset: 0x000DA5DB
		public string CustomSailPatternId { get; private set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600356F RID: 13679 RVA: 0x000DC3E4 File Offset: 0x000DA5E4
		// (set) Token: 0x06003570 RID: 13680 RVA: 0x000DC3EC File Offset: 0x000DA5EC
		public List<ScriptComponentBehavior> SailVisuals { get; private set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06003571 RID: 13681 RVA: 0x000DC3F5 File Offset: 0x000DA5F5
		// (set) Token: 0x06003572 RID: 13682 RVA: 0x000DC3FD File Offset: 0x000DA5FD
		public float Health
		{
			get
			{
				return this._health;
			}
			private set
			{
				this._health = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06003573 RID: 13683 RVA: 0x000DC415 File Offset: 0x000DA615
		// (set) Token: 0x06003574 RID: 13684 RVA: 0x000DC41D File Offset: 0x000DA61D
		[TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})]
		public ValueTuple<uint, uint> SailColors { [return: TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})] get; [param: TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})] private set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x000DC426 File Offset: 0x000DA626
		// (set) Token: 0x06003576 RID: 13686 RVA: 0x000DC42E File Offset: 0x000DA62E
		public float FloatingForceMultiplier { get; private set; }

		// Token: 0x06003577 RID: 13687 RVA: 0x000DC438 File Offset: 0x000DA638
		public void Initialize(int seed, string customSailPatternId = "", float? health = null, [TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})] ValueTuple<uint, uint>? sailColors = null, float? floatingForceMultiplier = null)
		{
			this.Seed = seed;
			this.CustomSailPatternId = customSailPatternId;
			this.SailVisuals = new List<ScriptComponentBehavior>();
			this.Health = ((health != null) ? health.Value : 1f);
			this.SailColors = ((sailColors != null) ? sailColors.Value : new ValueTuple<uint, uint>(Colors.White.ToUnsignedInteger(), Colors.White.ToUnsignedInteger()));
			this.FloatingForceMultiplier = ((floatingForceMultiplier != null) ? floatingForceMultiplier.Value : 1f);
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x000DC4D0 File Offset: 0x000DA6D0
		public void UpdateParameters(float? health = null, [TupleElementNames(new string[]
		{
			"sailColor1",
			"sailColor2"
		})] ValueTuple<uint, uint>? sailColors = null, float? floatingForceMultiplier = null)
		{
			if (health != null)
			{
				this.Health = health.Value;
			}
			if (sailColors != null)
			{
				this.SailColors = sailColors.Value;
			}
			if (floatingForceMultiplier != null)
			{
				this.FloatingForceMultiplier = floatingForceMultiplier.Value;
			}
		}

		// Token: 0x040016B0 RID: 5808
		private float _health;
	}
}
