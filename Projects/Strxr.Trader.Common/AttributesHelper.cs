using Microsoft.AspNetCore.Components.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common
{
    public static class AttributesHelper
    {
        private static readonly object SyncLock = new();
        private static readonly Dictionary<Type, Dictionary<Type, List<PropertyInfo>>> TypeToPropInfoMapForAttributes = [];

        public static void PopulatePropInfoMapForAttributes<TAttribute, TData>() where TAttribute : Attribute
        {
            lock (SyncLock)
            {
                var assembly = typeof(TData).Assembly;
                foreach (var type in assembly.ExportedTypes)
                {
                    var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                        .Where(p => p.GetCustomAttribute<TAttribute>() != null).ToList();
                    if (props.Count <= 0) continue;
                    //Check if data type was processed
                    if (!TypeToPropInfoMapForAttributes.ContainsKey(type))
                    {
                        TypeToPropInfoMapForAttributes.Add(type, new Dictionary<Type, List<PropertyInfo>>());
                        TypeToPropInfoMapForAttributes[type].Add(typeof(TAttribute), props);
                    }
                    else
                    {
                        //Check if attribute type was processed
                        if (!TypeToPropInfoMapForAttributes[type].ContainsKey(typeof(TAttribute)))
                        {
                            TypeToPropInfoMapForAttributes[type].Add(typeof(TAttribute), props);
                        }
                    }
                }
            }
        }

        public static List<PropertyInfo> GetPropertyInfosWithAttribute<TAttribute, TData>() where TAttribute : Attribute
        {
            lock (SyncLock)
            {
                if (TypeToPropInfoMapForAttributes.ContainsKey(typeof(TData)) &&
                    TypeToPropInfoMapForAttributes[typeof(TData)].ContainsKey(typeof(TAttribute)))
                {
                    return TypeToPropInfoMapForAttributes[typeof(TData)][typeof(TAttribute)];
                }
                else
                {
                    return [];
                }
            }
        }

    }
}
