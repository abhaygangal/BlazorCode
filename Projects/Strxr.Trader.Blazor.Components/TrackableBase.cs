using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FluentValidation.Results;
using Strxr.Trader.Common.Trackable;

namespace Strxr.Trader.Blazor.Components
{
    public class TrackableBase: ObservableObject, ITrackable, IDisposable
    {
        protected readonly Dictionary<string, object?> OriginalValues = [];
        protected MethodInfo? GetPropertiesMethodInfo;
        protected MethodInfo? GetJsonPropertiesMethodInfo;

        protected void TrackChanges()
        {
            if (GetPropertiesMethodInfo == null)
            {
                GetPropertiesMethodInfo = typeof(Common.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(TrackAttribute), this.GetType());
            }

            if (GetPropertiesMethodInfo?.Invoke(null, null) is not List<PropertyInfo> properties) return;

            foreach (var property in properties)
            {
                OriginalValues[property.Name] = property.GetValue(this);
            }
        }

        public bool HasChanges()
        {
            if (GetPropertiesMethodInfo == null)
            {
                GetPropertiesMethodInfo = typeof(Common.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(TrackAttribute), this.GetType());
            }

            if (GetPropertiesMethodInfo?.Invoke(null, null) is not List<PropertyInfo> properties) return false;

            foreach (var property in properties)
            {
                var originalValue = OriginalValues[property.Name];
                var currentValue = property.GetValue(this);

                if (!Equals(originalValue, currentValue))
                {
                    return true;
                }
            }

            return false;
        }

        public bool CopyFromInstance<T>(T instance)
        {
            if (typeof(T) != this.GetType())
            {
                throw new InvalidOperationException("Cannot copy from different type");
            }

            if (GetJsonPropertiesMethodInfo == null)
            {
                GetJsonPropertiesMethodInfo = typeof(Common.AttributesHelper).GetMethod("GetPropertyInfosWithAttribute")
                    ?.MakeGenericMethod(typeof(JsonPropertyNameAttribute), this.GetType());
            }

            if (GetJsonPropertiesMethodInfo?.Invoke(null, null) is not List<PropertyInfo> properties) return false;

            foreach (var property in properties)
            {
                var instanceValue = property.GetValue(instance);
                property.SetValue(this, instanceValue);
            }
            return true;
        }

        public virtual ValidationResult Validate()
        {
            throw new NotImplementedException();
        }

        public virtual void Dispose()
        {
            
        }
    }
}
