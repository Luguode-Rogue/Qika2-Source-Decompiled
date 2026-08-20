using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace TaleWorlds.Library
{
	// Token: 0x020000A4 RID: 164
	public abstract class ViewModel : IViewModel, INotifyPropertyChanged
	{
		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600062F RID: 1583 RVA: 0x000159A6 File Offset: 0x00013BA6
		// (remove) Token: 0x06000630 RID: 1584 RVA: 0x000159C7 File Offset: 0x00013BC7
		public event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
				if (this._eventHandlers == null)
				{
					this._eventHandlers = new List<PropertyChangedEventHandler>();
				}
				this._eventHandlers.Add(value);
			}
			remove
			{
				if (this._eventHandlers != null)
				{
					this._eventHandlers.Remove(value);
				}
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000631 RID: 1585 RVA: 0x000159DE File Offset: 0x00013BDE
		// (remove) Token: 0x06000632 RID: 1586 RVA: 0x000159FF File Offset: 0x00013BFF
		public event PropertyChangedWithValueEventHandler PropertyChangedWithValue
		{
			add
			{
				if (this._eventHandlersWithValue == null)
				{
					this._eventHandlersWithValue = new List<PropertyChangedWithValueEventHandler>();
				}
				this._eventHandlersWithValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithValue != null)
				{
					this._eventHandlersWithValue.Remove(value);
				}
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000633 RID: 1587 RVA: 0x00015A16 File Offset: 0x00013C16
		// (remove) Token: 0x06000634 RID: 1588 RVA: 0x00015A37 File Offset: 0x00013C37
		public event PropertyChangedWithBoolValueEventHandler PropertyChangedWithBoolValue
		{
			add
			{
				if (this._eventHandlersWithBoolValue == null)
				{
					this._eventHandlersWithBoolValue = new List<PropertyChangedWithBoolValueEventHandler>();
				}
				this._eventHandlersWithBoolValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithBoolValue != null)
				{
					this._eventHandlersWithBoolValue.Remove(value);
				}
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000635 RID: 1589 RVA: 0x00015A4E File Offset: 0x00013C4E
		// (remove) Token: 0x06000636 RID: 1590 RVA: 0x00015A6F File Offset: 0x00013C6F
		public event PropertyChangedWithIntValueEventHandler PropertyChangedWithIntValue
		{
			add
			{
				if (this._eventHandlersWithIntValue == null)
				{
					this._eventHandlersWithIntValue = new List<PropertyChangedWithIntValueEventHandler>();
				}
				this._eventHandlersWithIntValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithIntValue != null)
				{
					this._eventHandlersWithIntValue.Remove(value);
				}
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000637 RID: 1591 RVA: 0x00015A86 File Offset: 0x00013C86
		// (remove) Token: 0x06000638 RID: 1592 RVA: 0x00015AA7 File Offset: 0x00013CA7
		public event PropertyChangedWithFloatValueEventHandler PropertyChangedWithFloatValue
		{
			add
			{
				if (this._eventHandlersWithFloatValue == null)
				{
					this._eventHandlersWithFloatValue = new List<PropertyChangedWithFloatValueEventHandler>();
				}
				this._eventHandlersWithFloatValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithFloatValue != null)
				{
					this._eventHandlersWithFloatValue.Remove(value);
				}
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000639 RID: 1593 RVA: 0x00015ABE File Offset: 0x00013CBE
		// (remove) Token: 0x0600063A RID: 1594 RVA: 0x00015ADF File Offset: 0x00013CDF
		public event PropertyChangedWithUIntValueEventHandler PropertyChangedWithUIntValue
		{
			add
			{
				if (this._eventHandlersWithUIntValue == null)
				{
					this._eventHandlersWithUIntValue = new List<PropertyChangedWithUIntValueEventHandler>();
				}
				this._eventHandlersWithUIntValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithUIntValue != null)
				{
					this._eventHandlersWithUIntValue.Remove(value);
				}
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600063B RID: 1595 RVA: 0x00015AF6 File Offset: 0x00013CF6
		// (remove) Token: 0x0600063C RID: 1596 RVA: 0x00015B17 File Offset: 0x00013D17
		public event PropertyChangedWithColorValueEventHandler PropertyChangedWithColorValue
		{
			add
			{
				if (this._eventHandlersWithColorValue == null)
				{
					this._eventHandlersWithColorValue = new List<PropertyChangedWithColorValueEventHandler>();
				}
				this._eventHandlersWithColorValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithColorValue != null)
				{
					this._eventHandlersWithColorValue.Remove(value);
				}
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600063D RID: 1597 RVA: 0x00015B2E File Offset: 0x00013D2E
		// (remove) Token: 0x0600063E RID: 1598 RVA: 0x00015B4F File Offset: 0x00013D4F
		public event PropertyChangedWithDoubleValueEventHandler PropertyChangedWithDoubleValue
		{
			add
			{
				if (this._eventHandlersWithDoubleValue == null)
				{
					this._eventHandlersWithDoubleValue = new List<PropertyChangedWithDoubleValueEventHandler>();
				}
				this._eventHandlersWithDoubleValue.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithDoubleValue != null)
				{
					this._eventHandlersWithDoubleValue.Remove(value);
				}
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600063F RID: 1599 RVA: 0x00015B66 File Offset: 0x00013D66
		// (remove) Token: 0x06000640 RID: 1600 RVA: 0x00015B87 File Offset: 0x00013D87
		public event PropertyChangedWithVec2ValueEventHandler PropertyChangedWithVec2Value
		{
			add
			{
				if (this._eventHandlersWithVec2Value == null)
				{
					this._eventHandlersWithVec2Value = new List<PropertyChangedWithVec2ValueEventHandler>();
				}
				this._eventHandlersWithVec2Value.Add(value);
			}
			remove
			{
				if (this._eventHandlersWithVec2Value != null)
				{
					this._eventHandlersWithVec2Value.Remove(value);
				}
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00015BA0 File Offset: 0x00013DA0
		protected ViewModel()
		{
			this._type = base.GetType();
			ViewModel.DataSourceTypeBindingPropertiesCollection dataSourceTypeBindingPropertiesCollection;
			ViewModel._cachedViewModelProperties.TryGetValue(this._type, out dataSourceTypeBindingPropertiesCollection);
			if (dataSourceTypeBindingPropertiesCollection == null)
			{
				this._propertiesAndMethods = ViewModel.GetPropertiesOfType(this._type);
				ViewModel._cachedViewModelProperties.Add(this._type, this._propertiesAndMethods);
				return;
			}
			this._propertiesAndMethods = dataSourceTypeBindingPropertiesCollection;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00015C04 File Offset: 0x00013E04
		private PropertyInfo GetProperty(string name)
		{
			PropertyInfo result;
			if (this._propertiesAndMethods != null && this._propertiesAndMethods.Properties.TryGetValue(name, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00015C31 File Offset: 0x00013E31
		protected bool SetField<T>(ref T field, T value, string propertyName)
		{
			if (EqualityComparer<T>.Default.Equals(field, value))
			{
				return false;
			}
			field = value;
			this.OnPropertyChanged(propertyName);
			return true;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00015C58 File Offset: 0x00013E58
		public void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlers != null)
			{
				for (int i = 0; i < this._eventHandlers.Count; i++)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this._eventHandlers[i];
					PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
					propertyChangedEventHandler(this, e);
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00015CA0 File Offset: 0x00013EA0
		public void OnPropertyChangedWithValue<T>(T value, [CallerMemberName] string propertyName = null) where T : class
		{
			if (this._eventHandlersWithValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithValue.Count; i++)
				{
					PropertyChangedWithValueEventHandler propertyChangedWithValueEventHandler = this._eventHandlersWithValue[i];
					PropertyChangedWithValueEventArgs e = new PropertyChangedWithValueEventArgs(propertyName, value);
					propertyChangedWithValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00015CEC File Offset: 0x00013EEC
		public void OnPropertyChangedWithValue(bool value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithBoolValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithBoolValue.Count; i++)
				{
					PropertyChangedWithBoolValueEventHandler propertyChangedWithBoolValueEventHandler = this._eventHandlersWithBoolValue[i];
					PropertyChangedWithBoolValueEventArgs e = new PropertyChangedWithBoolValueEventArgs(propertyName, value);
					propertyChangedWithBoolValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00015D34 File Offset: 0x00013F34
		public void OnPropertyChangedWithValue(int value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithIntValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithIntValue.Count; i++)
				{
					PropertyChangedWithIntValueEventHandler propertyChangedWithIntValueEventHandler = this._eventHandlersWithIntValue[i];
					PropertyChangedWithIntValueEventArgs e = new PropertyChangedWithIntValueEventArgs(propertyName, value);
					propertyChangedWithIntValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00015D7C File Offset: 0x00013F7C
		public void OnPropertyChangedWithValue(float value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithFloatValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithFloatValue.Count; i++)
				{
					PropertyChangedWithFloatValueEventHandler propertyChangedWithFloatValueEventHandler = this._eventHandlersWithFloatValue[i];
					PropertyChangedWithFloatValueEventArgs e = new PropertyChangedWithFloatValueEventArgs(propertyName, value);
					propertyChangedWithFloatValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00015DC4 File Offset: 0x00013FC4
		public void OnPropertyChangedWithValue(uint value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithUIntValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithUIntValue.Count; i++)
				{
					PropertyChangedWithUIntValueEventHandler propertyChangedWithUIntValueEventHandler = this._eventHandlersWithUIntValue[i];
					PropertyChangedWithUIntValueEventArgs e = new PropertyChangedWithUIntValueEventArgs(propertyName, value);
					propertyChangedWithUIntValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00015E0C File Offset: 0x0001400C
		public void OnPropertyChangedWithValue(Color value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithColorValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithColorValue.Count; i++)
				{
					PropertyChangedWithColorValueEventHandler propertyChangedWithColorValueEventHandler = this._eventHandlersWithColorValue[i];
					PropertyChangedWithColorValueEventArgs e = new PropertyChangedWithColorValueEventArgs(propertyName, value);
					propertyChangedWithColorValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00015E54 File Offset: 0x00014054
		public void OnPropertyChangedWithValue(double value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithDoubleValue != null)
			{
				for (int i = 0; i < this._eventHandlersWithDoubleValue.Count; i++)
				{
					PropertyChangedWithDoubleValueEventHandler propertyChangedWithDoubleValueEventHandler = this._eventHandlersWithDoubleValue[i];
					PropertyChangedWithDoubleValueEventArgs e = new PropertyChangedWithDoubleValueEventArgs(propertyName, value);
					propertyChangedWithDoubleValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00015E9C File Offset: 0x0001409C
		public void OnPropertyChangedWithValue(Vec2 value, [CallerMemberName] string propertyName = null)
		{
			if (this._eventHandlersWithVec2Value != null)
			{
				for (int i = 0; i < this._eventHandlersWithVec2Value.Count; i++)
				{
					PropertyChangedWithVec2ValueEventHandler propertyChangedWithVec2ValueEventHandler = this._eventHandlersWithVec2Value[i];
					PropertyChangedWithVec2ValueEventArgs e = new PropertyChangedWithVec2ValueEventArgs(propertyName, value);
					propertyChangedWithVec2ValueEventHandler(this, e);
				}
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00015EE3 File Offset: 0x000140E3
		public object GetViewModelAtPath(BindingPath path, bool isList)
		{
			return this.GetViewModelAtPath(path);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00015EEC File Offset: 0x000140EC
		public object GetViewModelAtPath(BindingPath path)
		{
			BindingPath subPath = path.SubPath;
			if (subPath != null)
			{
				PropertyInfo property = this.GetProperty(subPath.FirstNode);
				if (property != null)
				{
					object obj = property.GetGetMethod().InvokeWithLog(this, null);
					ViewModel viewModel;
					if ((viewModel = (obj as ViewModel)) != null)
					{
						return viewModel.GetViewModelAtPath(subPath);
					}
					if (obj is IMBBindingList)
					{
						return ViewModel.GetChildAtPath(obj as IMBBindingList, subPath);
					}
				}
				return null;
			}
			return this;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00015F58 File Offset: 0x00014158
		private static object GetChildAtPath(IMBBindingList bindingList, BindingPath path)
		{
			BindingPath subPath = path.SubPath;
			if (subPath == null)
			{
				return bindingList;
			}
			if (bindingList.Count > 0)
			{
				int num = Convert.ToInt32(subPath.FirstNode);
				if (num >= 0 && num < bindingList.Count)
				{
					object obj = bindingList[num];
					if (obj is ViewModel)
					{
						return (obj as ViewModel).GetViewModelAtPath(subPath);
					}
					if (obj is IMBBindingList)
					{
						return ViewModel.GetChildAtPath(obj as IMBBindingList, subPath);
					}
				}
			}
			return null;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00015FCE File Offset: 0x000141CE
		public object GetPropertyValue(string name, PropertyTypeFeeder propertyTypeFeeder)
		{
			return this.GetPropertyValue(name);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00015FD8 File Offset: 0x000141D8
		public object GetPropertyValue(string name)
		{
			PropertyInfo property = this.GetProperty(name);
			object result = null;
			if (property != null)
			{
				result = property.GetGetMethod().InvokeWithLog(this, null);
			}
			return result;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00016008 File Offset: 0x00014208
		public Type GetPropertyType(string name)
		{
			PropertyInfo property = this.GetProperty(name);
			if (property != null)
			{
				return property.PropertyType;
			}
			return null;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00016030 File Offset: 0x00014230
		public void SetPropertyValue(string name, object value)
		{
			PropertyInfo property = this.GetProperty(name);
			if (property != null)
			{
				MethodInfo setMethod = property.GetSetMethod();
				if (setMethod == null)
				{
					return;
				}
				setMethod.InvokeWithLog(this, new object[]
				{
					value
				});
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001606A File Offset: 0x0001426A
		public virtual void OnFinalize()
		{
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001606C File Offset: 0x0001426C
		public void ExecuteCommand(string commandName, object[] parameters)
		{
			MethodInfo methodInfo = null;
			MethodInfo methodInfo2;
			if (this._propertiesAndMethods != null && this._propertiesAndMethods.Methods.TryGetValue(commandName, out methodInfo2))
			{
				methodInfo = methodInfo2;
			}
			else
			{
				Type type = this._type;
				while (type != null && methodInfo == null)
				{
					methodInfo = type.GetMethod(commandName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					type = type.BaseType;
				}
			}
			if (methodInfo != null)
			{
				ParameterInfo[] parameters2 = methodInfo.GetParameters();
				if (parameters2.Length == parameters.Length)
				{
					object[] array = new object[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						object obj = parameters[i];
						Type parameterType = parameters2[i].ParameterType;
						array[i] = obj;
						if (obj is string && parameterType != typeof(string))
						{
							object obj2 = ViewModel.ConvertValueTo((string)obj, parameterType);
							array[i] = obj2;
						}
					}
					if (!this.AreParametersCompatibleWithMethod(array, parameters2))
					{
						return;
					}
					methodInfo.InvokeWithLog(this, array);
					return;
				}
				else if (parameters2.Length == 0)
				{
					methodInfo.InvokeWithLog(this, null);
				}
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00016170 File Offset: 0x00014370
		private bool AreParametersCompatibleWithMethod(object[] parameters, ParameterInfo[] methodParameters)
		{
			if (parameters.Length != methodParameters.Length)
			{
				return false;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				object obj = parameters[i];
				ParameterInfo parameterInfo = methodParameters[i];
				if (obj != null && !parameterInfo.ParameterType.IsAssignableFrom(obj.GetType()))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000161B8 File Offset: 0x000143B8
		private static object ConvertValueTo(string value, Type parameterType)
		{
			object result = null;
			if (parameterType == typeof(string))
			{
				result = value;
			}
			else if (parameterType == typeof(int))
			{
				result = Convert.ToInt32(value);
			}
			else if (parameterType == typeof(float))
			{
				result = Convert.ToSingle(value);
			}
			return result;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001621C File Offset: 0x0001441C
		public virtual void RefreshValues()
		{
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00016220 File Offset: 0x00014420
		public static void RefreshPropertyAndMethodInfos()
		{
			ViewModel._cachedViewModelProperties.Clear();
			Assembly[] viewModelAssemblies = ViewModel.GetViewModelAssemblies();
			for (int i = 0; i < viewModelAssemblies.Length; i++)
			{
				List<Type> typesSafe = viewModelAssemblies[i].GetTypesSafe(null);
				for (int j = 0; j < typesSafe.Count; j++)
				{
					Type type = typesSafe[j];
					if (typeof(IViewModel).IsAssignableFrom(type) && typeof(IViewModel) != type)
					{
						ViewModel.DataSourceTypeBindingPropertiesCollection propertiesOfType = ViewModel.GetPropertiesOfType(type);
						ViewModel._cachedViewModelProperties[type] = propertiesOfType;
					}
				}
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000162AC File Offset: 0x000144AC
		private static Assembly[] GetViewModelAssemblies()
		{
			List<Assembly> list = new List<Assembly>();
			Assembly assembly = typeof(ViewModel).Assembly;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			list.Add(assembly);
			foreach (Assembly assembly2 in assemblies)
			{
				if (assembly2 != assembly)
				{
					AssemblyName[] referencedAssemblies = assembly2.GetReferencedAssemblies();
					for (int j = 0; j < referencedAssemblies.Length; j++)
					{
						if (referencedAssemblies[j].ToString() == assembly.GetName().ToString())
						{
							list.Add(assembly2);
							break;
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00016348 File Offset: 0x00014548
		private static ViewModel.DataSourceTypeBindingPropertiesCollection GetPropertiesOfType(Type t)
		{
			string name = t.Name;
			Dictionary<string, PropertyInfo> dictionary = new Dictionary<string, PropertyInfo>();
			Dictionary<string, MethodInfo> dictionary2 = new Dictionary<string, MethodInfo>();
			foreach (PropertyInfo propertyInfo in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				dictionary.Add(propertyInfo.Name, propertyInfo);
			}
			foreach (MethodInfo methodInfo in t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (!dictionary2.ContainsKey(methodInfo.Name))
				{
					dictionary2.Add(methodInfo.Name, methodInfo);
				}
			}
			return new ViewModel.DataSourceTypeBindingPropertiesCollection(dictionary, dictionary2);
		}

		// Token: 0x040001D6 RID: 470
		public static bool UIDebugMode;

		// Token: 0x040001D7 RID: 471
		private List<PropertyChangedEventHandler> _eventHandlers;

		// Token: 0x040001D8 RID: 472
		private List<PropertyChangedWithValueEventHandler> _eventHandlersWithValue;

		// Token: 0x040001D9 RID: 473
		private List<PropertyChangedWithBoolValueEventHandler> _eventHandlersWithBoolValue;

		// Token: 0x040001DA RID: 474
		private List<PropertyChangedWithIntValueEventHandler> _eventHandlersWithIntValue;

		// Token: 0x040001DB RID: 475
		private List<PropertyChangedWithFloatValueEventHandler> _eventHandlersWithFloatValue;

		// Token: 0x040001DC RID: 476
		private List<PropertyChangedWithUIntValueEventHandler> _eventHandlersWithUIntValue;

		// Token: 0x040001DD RID: 477
		private List<PropertyChangedWithColorValueEventHandler> _eventHandlersWithColorValue;

		// Token: 0x040001DE RID: 478
		private List<PropertyChangedWithDoubleValueEventHandler> _eventHandlersWithDoubleValue;

		// Token: 0x040001DF RID: 479
		private List<PropertyChangedWithVec2ValueEventHandler> _eventHandlersWithVec2Value;

		// Token: 0x040001E0 RID: 480
		private Type _type;

		// Token: 0x040001E1 RID: 481
		private ViewModel.DataSourceTypeBindingPropertiesCollection _propertiesAndMethods;

		// Token: 0x040001E2 RID: 482
		private static Dictionary<Type, ViewModel.DataSourceTypeBindingPropertiesCollection> _cachedViewModelProperties = new Dictionary<Type, ViewModel.DataSourceTypeBindingPropertiesCollection>();

		// Token: 0x020000F0 RID: 240
		public interface IViewModelGetterInterface
		{
			// Token: 0x060007CC RID: 1996
			bool IsValueSynced(string name);

			// Token: 0x060007CD RID: 1997
			Type GetPropertyType(string name);

			// Token: 0x060007CE RID: 1998
			object GetPropertyValue(string name);

			// Token: 0x060007CF RID: 1999
			void OnFinalize();
		}

		// Token: 0x020000F1 RID: 241
		public interface IViewModelSetterInterface
		{
			// Token: 0x060007D0 RID: 2000
			void SetPropertyValue(string name, object value);

			// Token: 0x060007D1 RID: 2001
			void OnFinalize();
		}

		// Token: 0x020000F2 RID: 242
		private class DataSourceTypeBindingPropertiesCollection
		{
			// Token: 0x17000108 RID: 264
			// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00019A67 File Offset: 0x00017C67
			// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00019A6F File Offset: 0x00017C6F
			public Dictionary<string, PropertyInfo> Properties { get; set; }

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00019A78 File Offset: 0x00017C78
			// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00019A80 File Offset: 0x00017C80
			public Dictionary<string, MethodInfo> Methods { get; set; }

			// Token: 0x060007D6 RID: 2006 RVA: 0x00019A89 File Offset: 0x00017C89
			public DataSourceTypeBindingPropertiesCollection(Dictionary<string, PropertyInfo> properties, Dictionary<string, MethodInfo> methods)
			{
				this.Properties = properties;
				this.Methods = methods;
			}
		}
	}
}
