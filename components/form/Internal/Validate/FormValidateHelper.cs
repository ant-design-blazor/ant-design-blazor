// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using AntDesign.Core.Helpers.MemberPath;

namespace AntDesign.Internal.Form.Validate
{
    internal static class FormValidateHelper
    {
        public static ValidationResult GetValidationResult(FormValidationContext validationContext)
        {
            validationContext.Value = validationContext.Rule.Transform(validationContext.Value);

            if (!AttributeIsValid(validationContext, out var result)) return result;
            if (!RequiredIsValid(validationContext, out result)) return result;
            if (!TypeIsValid(validationContext, out result)) return result;
            if (!LenIsValid(validationContext, out result)) return result;
            if (!MinIsValid(validationContext, out result)) return result;
            if (!MaxIsValid(validationContext, out result)) return result;
            if (!RangeIsValid(validationContext, out result)) return result;
            if (!PatternIsValid(validationContext, out result)) return result;
            if (!ValidatorIsValid(validationContext, out result)) return result;
            if (!DefaultFieldIsValid(validationContext, out result)) return result;
            if (!FieldsIsValid(validationContext, out result)) return result;
            if (!OneOfIsValid(validationContext, out result)) return result;

            return null;
        }

        #region Validations

        private static bool AttributeIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;

            if (validationContext.Rule.ValidationAttribute is null)
            {
                return true;
            }

            var templates = validationContext.ValidateMessages;

            var compareMessage = validationContext.FieldType switch
            {
                Type t when t == typeof(string) => templates.String,
                Type t when THelper.IsNumericType(t) => templates.Number,
                Type t when THelper.IsEnumerable(t) => templates.Array,
                _ => templates.String
            };

            var attribute = validationContext.Rule.ValidationAttribute;

            attribute.ErrorMessage = attribute switch
            {
                // if user has set the ErrorMessage, we will use it directly
                { ErrorMessage.Length: > 0 } or { ErrorMessageResourceName: not null } => attribute.ErrorMessage,
                RequiredAttribute => ReplaceLabel(templates.Required),
                RangeAttribute => ReplaceLength(compareMessage.Range, max: 2),
                MinLengthAttribute => ReplaceLength(compareMessage.Min),
                MaxLengthAttribute => ReplaceLength(compareMessage.Max),
                // See https://github.com/dotnet/runtime/blob/v9.0.6/src/libraries/System.ComponentModel.Annotations/src/System/ComponentModel/DataAnnotations/StringLengthAttribute.cs#L78
                StringLengthAttribute => ReplaceLength(templates.String.Range, min: 2, max: 1),
#if NET8_0_OR_GREATER
            // See https://github.com/dotnet/runtime/blob/v9.0.6/src/libraries/System.ComponentModel.Annotations/src/System/ComponentModel/DataAnnotations/LengthAttribute.cs#L78
            LengthAttribute => ReplaceLength(compareMessage.Range, min: 1, max: 2),
#endif
                CompareAttribute => ReplaceLabel(templates.Default),
                _ => attribute.ErrorMessage,
            };

            return IsValid(validationContext.Rule.ValidationAttribute, validationContext, out result);
        }

        private static bool RequiredIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            if (validationContext.Rule.Required == true)
            {
                var attribute = new RequiredAttribute
                {
                    ErrorMessage = ReplaceLabel(validationContext.ValidateMessages.Required)
                };

                if (!IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            result = null;

            return true;
        }

        private static bool LenIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;
            var rule = validationContext.Rule;
            var fieldType = validationContext.FieldType;
            if (rule.Len != null)
            {
                ValidationAttribute attribute = null;

                if (fieldType == typeof(string))
                {
                    attribute = new StringLengthAttribute((int)rule.Len)
                    {
                        ErrorMessage = validationContext.ValidateMessages.String.Len
                    };
                }
                else if (THelper.IsNumericType(fieldType))
                {
                    attribute = new NumberAttribute((decimal)rule.Len)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Number.Len
                    };
                }
                else if (THelper.IsEnumerable(fieldType))
                {
                    attribute = new ArrayLengthAttribute((int)rule.Len)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Array.Len
                    };
                }

                if (attribute is null)
                {
                    return true;
                }

                attribute.ErrorMessage = ReplaceLength(attribute.ErrorMessage);

                if (attribute != null && !IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;
                    return false;
                }
            }

            return true;
        }

        private static bool MinIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;
            var rule = validationContext.Rule;
            var fieldType = validationContext.FieldType;
            if (rule.Min != null)
            {
                ValidationAttribute attribute = null;

                if (fieldType == typeof(string))
                {
                    attribute = new EnumerableLengthAttribute((int)rule.Min, isMinimum: true)
                    {
                        ErrorMessage = validationContext.ValidateMessages.String.Min
                    };
                }
                else if (THelper.IsEnumerable(fieldType))
                {
                    attribute = new EnumerableLengthAttribute((int)rule.Min, isMinimum: true)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Array.Min
                    };
                }
                else if (THelper.IsNumericType(fieldType))
                {
                    attribute = new NumberMinAttribute((decimal)rule.Min)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Number.Min
                    };
                }

                if (attribute is null)
                {
                    return true;
                }

                attribute.ErrorMessage = ReplaceLength(attribute.ErrorMessage);

                if (attribute != null && !IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            return true;
        }

        private static bool MaxIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;
            var rule = validationContext.Rule;
            var fieldType = validationContext.FieldType;

            if (rule.Max != null)
            {
                ValidationAttribute attribute = null;

                if (fieldType == typeof(string))
                {
                    attribute = new EnumerableLengthAttribute((int)rule.Max, isMinimum: false)
                    {
                        ErrorMessage = validationContext.ValidateMessages.String.Max
                    };
                }
                else if (THelper.IsEnumerable(fieldType))
                {
                    attribute = new EnumerableLengthAttribute((int)rule.Max, isMinimum: false)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Array.Max
                    };
                }
                else if (THelper.IsNumericType(fieldType))
                {
                    attribute = new NumberMaxAttribute((decimal)rule.Max)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Number.Max
                    };
                }

                if (attribute is null)
                {
                    return true;
                }

                attribute.ErrorMessage = ReplaceLength(attribute.ErrorMessage);

                if (attribute != null && !IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            return true;
        }

        private static bool RangeIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;
            var rule = validationContext.Rule;
            var fieldType = validationContext.FieldType;

            if (rule.Range != null)
            {
                ValidationAttribute attribute = null;

                if (fieldType == typeof(string))
                {
                    attribute = new StringRangeAttribute((int)rule.Range.Value.Min, (int)rule.Range.Value.Max)
                    {
                        ErrorMessage = validationContext.ValidateMessages.String.Range
                    };
                }
                else if (THelper.IsEnumerable(fieldType))
                {
                    attribute = new ArrayRangeAttribute((int)rule.Range.Value.Min, (int)rule.Range.Value.Max)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Array.Range
                    };
                }
                else if (THelper.IsNumericType(fieldType))
                {
                    attribute = new RangeAttribute(rule.Range.Value.Min, rule.Range.Value.Max)
                    {
                        ErrorMessage = validationContext.ValidateMessages.Number.Range
                    };
                    validationContext.Value ??= 0;
                }

                if (attribute is null)
                {
                    return true;
                }

                attribute.ErrorMessage = ReplaceLength(attribute.ErrorMessage, max: 2);

                if (attribute != null && !IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            return true;
        }

        private static bool PatternIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            var rule = validationContext.Rule;
            if (!string.IsNullOrEmpty(rule.Pattern))
            {
                var attribute = new RegularExpressionAttribute(rule.Pattern)
                {
                    ErrorMessage = ReplacePattern(validationContext.ValidateMessages.Pattern.Mismatch)
                };

                if (!IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            result = null;

            return true;
        }

        private static bool ValidatorIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = validationContext.Rule.Validator?.Invoke(validationContext);
            return result is null;
        }

        private static bool TypeIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            result = null;
            var rule = validationContext.Rule;

            if (rule.Type == null)
            {
                return true;
            }

            var attribute = new TypeAttribute(rule.Type.Value)
            {
                ErrorMessage = ReplaceType(validationContext.ValidateMessages.GetTypeMessage(rule.Type.Value))
            };

            if (!IsValid(attribute, validationContext, out var validationResult))
            {
                result = validationResult;

                return false;
            }

            return true;
        }

        private static bool DefaultFieldIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            if (THelper.IsEnumerable(validationContext.FieldType) && validationContext.Rule.DefaultField != null)
            {
                var values = validationContext.Value as Array;

                var context = new FormValidationContext()
                {
                    ValidateMessages = validationContext.ValidateMessages,
                    Rule = validationContext.Rule.DefaultField,
                    FieldName = validationContext.FieldName,
                    FieldType = validationContext.FieldType,
                    Model = validationContext.Model
                };

                int index = 0;
                foreach (var value in values)
                {
                    context.Value = value;
                    context.DisplayName = $"{validationContext.DisplayName}[{index}]";

                    result = GetValidationResult(context);
                    if (result != null)
                    {
                        return false;
                    }

                    index++;
                }
            }

            result = null;

            return true;
        }

#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Fields rules accept arbitrary object values and caller-defined string member names. When no statically registered accessor matches, the legacy compatibility path must inspect public members on the runtime model type; trimming applications must preserve those members.")]
#endif
#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The runtime type comes from an object-valued validation context and cannot carry static member annotations. Public members must be preserved for the legacy string-keyed Fields fallback; statically registered accessors bypass reflection.")]
#endif
        private static bool FieldsIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            var rule = validationContext.Rule;

            if (!rule.Type.IsIn(FormFieldType.Array, FormFieldType.Object) || rule.Fields == null)
            {
                result = null;

                return true;
            }

            var context = new FormValidationContext()
            {
                ValidateMessages = validationContext.ValidateMessages,
                DisplayName = validationContext.DisplayName,
                FieldName = validationContext.FieldName,
                FieldType = validationContext.FieldType,
                Model = validationContext.Model
            };

            var arrValues = validationContext.Value as Array;
            var objectType = validationContext.Value.GetType();

            foreach (var key in rule.Fields.Keys)
            {
                if (rule.Type == FormFieldType.Array)
                {
                    var index = (int)key;

                    // out of range, ignore validation
                    if (index >= arrValues.Length)
                    {
                        continue;
                    }

                    context.Value = arrValues.GetValue(index);
                    context.DisplayName = $"{validationContext.DisplayName}[{index}]";
                    context.FieldType = context.Value.GetType();
                }
                else
                {
                    if (!TryGetValidationMember(validationContext.Value, objectType, key.ToString(), out var memberValue, out var memberType))
                    {
                        // field not exists, ignore validation
                        continue;
                    }

                    context.Value = memberValue;
                    context.FieldType = memberType;

                    context.DisplayName = $"{validationContext.DisplayName}.{key}";
                }

                context.Rule = rule.Fields[key];

                result = GetValidationResult(context);
                if (result != null)
                {
                    return false;
                }
            }

            result = null;

            return true;
        }

        // FormValidationRule.Fields is keyed by caller-provided strings and accepts arbitrary model
        // objects. There is no static model type or finite member set available at this boundary,
        // so the legacy API must retain its public-property/public-field lookup for trimming users.
        private static bool TryGetValidationMember(object value,
#if NET6_0_OR_GREATER
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields)]
#endif
            Type objectType,
            string memberName,
            out object memberValue,
            out Type memberType)
        {
            if (PathAccessorRegistry.TryGet(objectType, memberName, out var getter) &&
                PathAccessorRegistry.TryGetValueType(objectType, memberName, out memberType))
            {
                memberValue = getter(value);
                return true;
            }

            var property = objectType.GetProperty(memberName);
            if (property != null)
            {
                memberValue = property.GetValue(value);
                memberType = property.PropertyType;
                return true;
            }

            var field = objectType.GetField(memberName);
            if (field != null)
            {
                memberValue = field.GetValue(value);
                memberType = field.FieldType;
                return true;
            }

            memberValue = null;
            memberType = null;
            return false;
        }

        private static bool OneOfIsValid(FormValidationContext validationContext, out ValidationResult result)
        {
            var rule = validationContext.Rule;

            object[] values = [];
            string[] labels = null;

            if (rule.Type != FormFieldType.Array)
            {
                if (rule.OneOf != null)
                {
                    values = rule.OneOf;
                }
                else if (rule.Enum != null)
                {
#if NET8_0_OR_GREATER
                    var enumValues = Enum.GetValuesAsUnderlyingType(rule.Enum);
                    values = [.. enumValues.Cast<object>().Select(value => Enum.ToObject(rule.Enum, value))];
#else
                    values = [.. Enum.GetValues(rule.Enum).Cast<object>()];
#endif
                    labels = values.Select(v => EnumHelper.GetDisplayName(rule.Enum, v)).ToArray();
                }
            }

            if (values.Length > 0)
            {
                var attribute = new OneOfAttribute(values, labels)
                {
                    ErrorMessage = ReplaceEnum(validationContext.ValidateMessages.Enum)
                };

                if (!IsValid(attribute, validationContext, out var validationResult))
                {
                    result = validationResult;

                    return false;
                }
            }

            result = null;

            return true;
        }

        #endregion Validations

        private static bool IsValid(ValidationAttribute validationAttribute, FormValidationContext validationContext, out ValidationResult result)
        {
            // Special-case: RequiredAttribute + array with all-null elements should be treated as missing
            if (validationAttribute is RequiredAttribute && validationContext.Value is Array arr && arr.Cast<object>().All(v => v == null))
            {
                validationContext.Value = null;
            }

#if NET11_0_OR_GREATER
            var annotationContext = new ValidationContext(validationContext.Model, validationContext.DisplayName, null, null);
#else
            var annotationContext = new ValidationContext(validationContext.Model, serviceProvider: null, items: null)
            {
                DisplayName = validationContext.DisplayName
            };
#endif
            result = validationAttribute?.GetValidationResult(validationContext.Value, annotationContext);
            if (result == null)
            {
                return true;
            }

            if (validationContext.Rule.Message != null)
            {
                validationAttribute.ErrorMessage = validationContext.Rule.Message;
            }

            var errorMessage = validationAttribute.FormatErrorMessage(validationContext.DisplayName);

            result = new ValidationResult(errorMessage, [validationContext.FieldName]);

            return false;
        }

        #region message replacement
        private static string ReplaceTypeMessage(string message) => message.Replace("${label}", "{0}").Replace("${type}", "{1}");

        private static string ReplaceLabel(string message) => message.Replace("${label}", "{0}");

        private static string ReplaceLength(string message, int min = 1, int max = 1, int len = 1)
            => message
            .Replace("${label}", "{0}")
            .Replace("${len}", $"{{{len}}}")
            .Replace("${min}", $"{{{min}}}")
            .Replace("${max}", $"{{{max}}}");

        private static string ReplacePattern(string message)
            => message
            .Replace("${label}", "{0}")
            .Replace("${pattern}", "{1}");

        private static string ReplaceType(string message)
            => message
            .Replace("${label}", "{0}")
            .Replace("${type}", "{1}");

        private static string ReplaceEnum(string message)
            => message
            .Replace("${label}", "{0}")
            .Replace("${enum}", "{1}");

        #endregion
    }

}
