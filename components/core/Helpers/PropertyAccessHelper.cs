// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using AntDesign.Core.Helpers.MemberPath;

namespace AntDesign.Core.Helpers
{
    internal static class PropertyAccessHelper
    {
#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "This compatibility helper returns an expression tree for inspection; it does not compile the lambda into a runtime delegate.")]
#endif
        public static LambdaExpression BuildAccessPropertyLambdaExpression(this Type type, string propertyPath)
        {
            if (type is null) throw new ArgumentNullException(nameof(type));
            if (string.IsNullOrWhiteSpace(propertyPath)) throw new ArgumentException("A property path is required.", nameof(propertyPath));

            // PropertyAccessHelper used double quotes around string keys; PathHelper uses single quotes.
            var path = propertyPath.Replace("[\"", "['").Replace("\"]", "']");
            var lambda = PathHelper.GetLambda(path, type, type, typeof(object), checkNull: false);
            var body = lambda.Body is UnaryExpression { NodeType: ExpressionType.Convert, Type: var resultType } conversion && resultType == typeof(object)
                ? conversion.Operand
                : lambda.Body;

            return Expression.Lambda(body, lambda.Parameters);
        }
    }
}
