// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;

namespace AntDesign
{
    public class FormValidateErrorMessages
    {
        private static readonly string _typeTemplate = "'{0}' is not a valid {1}";
        private static readonly FormValidateErrorMessages _builtIn = new();

        /// <summary>
        /// Default generic validation error message
        /// </summary>
        public string Default { get; set; } = "Validation error on field '{0}'";

        /// <summary>
        /// Default validation message for the Required rule
        /// </summary>
        public string Required { get; set; } = "'{0}' is required";

        /// <summary>
        /// Default validation message for the Enum rule
        /// </summary>
        public string Enum { get; set; } = "'{0}' must be one of [{1}]";

        /// <summary>
        /// Default validation message for the Whitespace rule
        /// </summary>
        public string Whitespace { get; set; } = "'{0}' cannot be empty";

        /// <summary>
        /// Messages for date type
        /// </summary>
        public DateMessage Date { get; set; } = new()
        {
            Format = "'{0}' date format is invalid",
            Parse = "'{0}' cannot be converted to a date",
            Invalid = "'{0}' is an invalid date",
        };

        /// <summary>
        /// Messages for when a field's type does not match the expected type
        /// </summary>
        public TypesMessage Types { get; set; } = new()
        {
            String = _typeTemplate,
            Array = _typeTemplate,
            Object = _typeTemplate,
            Number = _typeTemplate,
            Date = _typeTemplate,
            Boolean = _typeTemplate,
            Integer = _typeTemplate,
            Float = _typeTemplate,
            Regexp = _typeTemplate,
            Email = _typeTemplate,
            Url = _typeTemplate,
        };

        /// <summary>
        /// Messages for string type
        /// </summary>
        public CompareMessage String { get; set; } = new()
        {
            Len = "'{0}' must be exactly {1} characters",
            Min = "'{0}' must be at least {1} characters",
            Max = "'{0}' cannot be longer than {1} characters",
            Range = "'{0}' must be between ${min} and ${max} characters",
        };

        /// <summary>
        /// Messages for string type
        /// </summary>
        public CompareMessage Number { get; set; } = new()
        {
            Len = "'{0}' must equal {1}",
            Min = "'{0}' cannot be less than {1}",
            Max = "'{0}' cannot be greater than {1}",
            Range = "'{0}' must be between ${min} and ${max}",
        };

        /// <summary>
        /// Messages for array type
        /// </summary>
        public CompareMessage Array { get; set; } = new()
        {
            Len = "'{0}' must be exactly {1} in length",
            Min = "'{0}' cannot be less than {1} in length",
            Max = "'{0}' cannot be greater than {1} in length",
            Range = "'{0}' must be between ${min} and ${max} in length",
        };

        /// <summary>
        /// Messages for the Pattern validation rule
        /// </summary>
        public PatternMessage Pattern { get; set; } = new()
        {
            Mismatch = "'{0}' does not match pattern {1}",
        };

        /// <summary>
        /// Take each message from the first source that sets it. Without such a source, the built-in message is used.
        /// </summary>
        internal static FormValidateErrorMessages Merge(params FormValidateErrorMessages[] sources)
        {
            return new()
            {
                Default = Pick(x => x.Default),
                Required = Pick(x => x.Required),
                Enum = Pick(x => x.Enum),
                Whitespace = Pick(x => x.Whitespace),
                Date = new()
                {
                    Format = Pick(x => x.Date?.Format),
                    Parse = Pick(x => x.Date?.Parse),
                    Invalid = Pick(x => x.Date?.Invalid),
                },
                Types = new()
                {
                    String = Pick(x => x.Types?.String),
                    Array = Pick(x => x.Types?.Array),
                    Object = Pick(x => x.Types?.Object),
                    Number = Pick(x => x.Types?.Number),
                    Date = Pick(x => x.Types?.Date),
                    Boolean = Pick(x => x.Types?.Boolean),
                    Integer = Pick(x => x.Types?.Integer),
                    Float = Pick(x => x.Types?.Float),
                    Regexp = Pick(x => x.Types?.Regexp),
                    Email = Pick(x => x.Types?.Email),
                    Url = Pick(x => x.Types?.Url),
                },
                String = PickCompare(x => x.String),
                Number = PickCompare(x => x.Number),
                Array = PickCompare(x => x.Array),
                Pattern = new() { Mismatch = Pick(x => x.Pattern?.Mismatch) },
            };

            CompareMessage PickCompare(Func<FormValidateErrorMessages, CompareMessage> getMessages) => new()
            {
                Len = Pick(x => getMessages(x)?.Len),
                Min = Pick(x => getMessages(x)?.Min),
                Max = Pick(x => getMessages(x)?.Max),
                Range = Pick(x => getMessages(x)?.Range),
            };

            // A new instance is filled with the built-in messages, so such a message counts as not set
            string Pick(Func<FormValidateErrorMessages, string> getMessage)
            {
                var builtIn = getMessage(_builtIn);

                return sources
                    .Where(source => source != null)
                    .Select(getMessage)
                    .FirstOrDefault(message => message != null && message != builtIn) ?? builtIn;
            }
        }

        internal string GetTypeMessage(FormFieldType type)
        {
            return type switch
            {
                FormFieldType.String => Types.String,
                FormFieldType.Number => Types.Number,
                FormFieldType.Boolean => Types.Boolean,
                FormFieldType.Regexp => Types.Regexp,
                FormFieldType.Integer => Types.Integer,
                FormFieldType.Float => Types.Float,
                FormFieldType.Array => Types.Array,
                FormFieldType.Object => Types.Object,
                FormFieldType.Date => Types.Date,
                FormFieldType.Url => Types.Url,
                FormFieldType.Email => Types.Email,
                _ => "",
            };
        }

        #region classes
        public class TypesMessage
        {
            public string String { get; set; }
            public string Array { get; set; }
            public string Object { get; set; }
            public string Number { get; set; }
            public string Date { get; set; }
            public string Boolean { get; set; }
            public string Integer { get; set; }
            public string Float { get; set; }
            public string Regexp { get; set; }
            public string Email { get; set; }
            public string Url { get; set; }
        }

        public class CompareMessage
        {
            public string Len { get; set; }
            public string Min { get; set; }
            public string Max { get; set; }
            public string Range { get; set; }
        }

        public class PatternMessage
        {
            public string Mismatch { get; set; }
        }

        public class DateMessage
        {
            public string Format { get; set; }
            public string Parse { get; set; }
            public string Invalid { get; set; }
        };

        #endregion classes
    }
}
