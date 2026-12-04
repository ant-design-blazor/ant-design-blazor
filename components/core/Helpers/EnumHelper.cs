// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public static class EnumHelper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>
#else
    public static class EnumHelper<T>
#endif
    {
        private static readonly Func<T, T, T> _aggregateFunction;
        private static readonly Func<T, T, bool> _hasFlagFunction;

        private static readonly IEnumerable<T> _valueList;
        private static readonly IEnumerable<(T Value, string Label)> _valueLabelList;
#if NETCOREAPP3_1_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)]
#endif
        private static readonly Type _enumType;
        private static readonly bool _isFlags;

        public static bool IsFlags => _isFlags;

        static EnumHelper()
        {
            _enumType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            _aggregateFunction = CombineFlags;
#if NET8_0_OR_GREATER
            _valueList = Enum.GetValuesAsUnderlyingType(_enumType)
                .Cast<object>()
                .Select(value => (T)Enum.ToObject(_enumType, value));
#else
            _valueList = Enum.GetValues(_enumType).Cast<T>();
#endif
            _valueLabelList = _valueList.Select(value => (value, EnumHelper.GetDisplayName(_enumType, value)));
            _isFlags = _enumType.GetCustomAttribute<FlagsAttribute>() != null;
            _hasFlagFunction = HasFlag;
        }

        // There is no constraint or type check for type parameter T, be sure that T is an enumeration type
        public static object Combine(IEnumerable<T> enumValues)
        {
            if (enumValues?.Any() == true)
            {
                return enumValues.Aggregate(_aggregateFunction);
            }
            return default(T);
        }

        public static IEnumerable<T> Split(object enumValue)
        {
            if (enumValue == null)
            {
                return Array.Empty<T>();
            }
            if (enumValue is string enumString)
            {
                return _valueList.Where(value => enumString.Split(",").Contains(Enum.GetName(_enumType, value)));
            }
            return _valueList.Where(value => _hasFlagFunction((T)enumValue, value));
        }

        public static IEnumerable<T> GetValueList()
        {
            return _valueList;
        }

        public static IEnumerable<(T Value, string Label)> GetValueLabelList()
        {
            return _valueLabelList;
        }

        public static string GetDisplayName<TEnum>(TEnum item)
        {
            return EnumHelper.GetDisplayName(_enumType, item);
        }

        private static T CombineFlags(T left, T right)
        {
            var underlyingType = Enum.GetUnderlyingType(_enumType);
            var leftValue = ToUInt64((Enum)(object)left, underlyingType);
            var rightValue = ToUInt64((Enum)(object)right, underlyingType);
            return (T)Enum.ToObject(_enumType, FromUInt64(leftValue | rightValue, underlyingType));
        }

        private static object FromUInt64(ulong value, Type underlyingType)
        {
            return Type.GetTypeCode(underlyingType) switch
            {
                TypeCode.SByte => unchecked((sbyte)value),
                TypeCode.Int16 => unchecked((short)value),
                TypeCode.Int32 => unchecked((int)value),
                TypeCode.Int64 => unchecked((long)value),
                TypeCode.Byte => unchecked((byte)value),
                TypeCode.UInt16 => unchecked((ushort)value),
                TypeCode.UInt32 => unchecked((uint)value),
                _ => value,
            };
        }

        private static ulong ToUInt64(Enum value, Type underlyingType)
        {
            return Type.GetTypeCode(underlyingType) switch
            {
                TypeCode.SByte => unchecked((ulong)Convert.ToSByte(value)),
                TypeCode.Int16 => unchecked((ulong)Convert.ToInt16(value)),
                TypeCode.Int32 => unchecked((ulong)Convert.ToInt32(value)),
                TypeCode.Int64 => unchecked((ulong)Convert.ToInt64(value)),
                _ => Convert.ToUInt64(value),
            };
        }

        private static bool HasFlag(T value, T flag)
        {
            return value is Enum enumValue && flag is Enum enumFlag && enumValue.HasFlag(enumFlag);
        }
    }

    internal static class EnumHelper
    {
#if NETCOREAPP3_1_OR_GREATER
        public static string GetDisplayName([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type enumType, object enumValue)
#else
        public static string GetDisplayName(Type enumType, object enumValue)
#endif
        {
            var enumName = Enum.GetName(enumType, enumValue);
            if (enumName == null) return null;
            var fieldInfo = enumType.GetField(enumName);
            return fieldInfo.GetCustomAttribute<DisplayAttribute>(true)?.GetName() ?? enumName;
        }
    }
}
