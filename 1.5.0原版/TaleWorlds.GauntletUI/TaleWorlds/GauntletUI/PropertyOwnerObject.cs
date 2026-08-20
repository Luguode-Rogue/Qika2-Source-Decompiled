using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x0200003D RID: 61
	public class PropertyOwnerObject
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x00010152 File Offset: 0x0000E352
		protected void OnPropertyChanged<T>(T value, [CallerMemberName] string propertyName = null) where T : class
		{
			Action<PropertyOwnerObject, string, object> propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, propertyName, value);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001016C File Offset: 0x0000E36C
		protected void OnPropertyChanged(int value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, int> action = this.intPropertyChanged;
			if (action == null)
			{
				return;
			}
			action(this, propertyName, value);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00010181 File Offset: 0x0000E381
		protected void OnPropertyChanged(float value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, float> action = this.floatPropertyChanged;
			if (action == null)
			{
				return;
			}
			action(this, propertyName, value);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00010196 File Offset: 0x0000E396
		protected void OnPropertyChanged(bool value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, bool> action = this.boolPropertyChanged;
			if (action == null)
			{
				return;
			}
			action(this, propertyName, value);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000101AB File Offset: 0x0000E3AB
		protected void OnPropertyChanged(Vec2 value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, Vec2> vec2PropertyChanged = this.Vec2PropertyChanged;
			if (vec2PropertyChanged == null)
			{
				return;
			}
			vec2PropertyChanged(this, propertyName, value);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000101C0 File Offset: 0x0000E3C0
		protected void OnPropertyChanged(Vector2 value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, Vector2> vector2PropertyChanged = this.Vector2PropertyChanged;
			if (vector2PropertyChanged == null)
			{
				return;
			}
			vector2PropertyChanged(this, propertyName, value);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000101D5 File Offset: 0x0000E3D5
		protected void OnPropertyChanged(double value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, double> action = this.doublePropertyChanged;
			if (action == null)
			{
				return;
			}
			action(this, propertyName, value);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000101EA File Offset: 0x0000E3EA
		protected void OnPropertyChanged(uint value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, uint> action = this.uintPropertyChanged;
			if (action == null)
			{
				return;
			}
			action(this, propertyName, value);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000101FF File Offset: 0x0000E3FF
		protected void OnPropertyChanged(Color value, [CallerMemberName] string propertyName = null)
		{
			Action<PropertyOwnerObject, string, Color> colorPropertyChanged = this.ColorPropertyChanged;
			if (colorPropertyChanged == null)
			{
				return;
			}
			colorPropertyChanged(this, propertyName, value);
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600040F RID: 1039 RVA: 0x00010214 File Offset: 0x0000E414
		// (remove) Token: 0x06000410 RID: 1040 RVA: 0x0001024C File Offset: 0x0000E44C
		public event Action<PropertyOwnerObject, string, object> PropertyChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000411 RID: 1041 RVA: 0x00010284 File Offset: 0x0000E484
		// (remove) Token: 0x06000412 RID: 1042 RVA: 0x000102BC File Offset: 0x0000E4BC
		public event Action<PropertyOwnerObject, string, bool> boolPropertyChanged;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000413 RID: 1043 RVA: 0x000102F4 File Offset: 0x0000E4F4
		// (remove) Token: 0x06000414 RID: 1044 RVA: 0x0001032C File Offset: 0x0000E52C
		public event Action<PropertyOwnerObject, string, int> intPropertyChanged;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000415 RID: 1045 RVA: 0x00010364 File Offset: 0x0000E564
		// (remove) Token: 0x06000416 RID: 1046 RVA: 0x0001039C File Offset: 0x0000E59C
		public event Action<PropertyOwnerObject, string, float> floatPropertyChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000417 RID: 1047 RVA: 0x000103D4 File Offset: 0x0000E5D4
		// (remove) Token: 0x06000418 RID: 1048 RVA: 0x0001040C File Offset: 0x0000E60C
		public event Action<PropertyOwnerObject, string, Vec2> Vec2PropertyChanged;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000419 RID: 1049 RVA: 0x00010444 File Offset: 0x0000E644
		// (remove) Token: 0x0600041A RID: 1050 RVA: 0x0001047C File Offset: 0x0000E67C
		public event Action<PropertyOwnerObject, string, Vector2> Vector2PropertyChanged;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600041B RID: 1051 RVA: 0x000104B4 File Offset: 0x0000E6B4
		// (remove) Token: 0x0600041C RID: 1052 RVA: 0x000104EC File Offset: 0x0000E6EC
		public event Action<PropertyOwnerObject, string, double> doublePropertyChanged;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600041D RID: 1053 RVA: 0x00010524 File Offset: 0x0000E724
		// (remove) Token: 0x0600041E RID: 1054 RVA: 0x0001055C File Offset: 0x0000E75C
		public event Action<PropertyOwnerObject, string, uint> uintPropertyChanged;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600041F RID: 1055 RVA: 0x00010594 File Offset: 0x0000E794
		// (remove) Token: 0x06000420 RID: 1056 RVA: 0x000105CC File Offset: 0x0000E7CC
		public event Action<PropertyOwnerObject, string, Color> ColorPropertyChanged;
	}
}
