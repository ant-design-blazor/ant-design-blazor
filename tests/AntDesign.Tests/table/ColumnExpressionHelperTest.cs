// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using AntDesign.Internal;
using Xunit;

namespace AntDesign.Tests.Table
{
    public class ColumnExpressionHelperTest
    {
        [Fact]
        public void EndsWithGetItem()
        {
            var t1 = new T1()
            {
                T2 = new()
                {
                    Arr = new()
                    {
                        5,
                        6,
                        7
                    }
                }
            };

            Expression<Func<T1, int>> exp = item => item.T2.Arr[2];

            var memberInfo = ColumnExpressionHelper.GetReturnMemberInfo(exp);
            Assert.Equal(nameof(T2.Arr), memberInfo!.Name);
        }

        [Fact]
        public void DataIndexExpressionEndingWithAnExtensionMethodReturnsItsSourceMember()
        {
            Expression<Func<T1, int>> exp = item => item.T2.Arr.Count();

            var memberInfo = ColumnExpressionHelper.GetReturnMemberInfo(exp);

            Assert.Equal(nameof(T2.Arr), memberInfo!.Name);
        }

        [Fact]
        public void NoMember()
        {
            Expression<Func<List<Dictionary<string, string>>, string>> exp = item => item[1]["K2"];
            var memberInfo = ColumnExpressionHelper.GetReturnMemberInfo(exp);
            Assert.Null(memberInfo);
        }

        public class T1
        {
            public T2 T2 { get; set; } = default!;
        }

        public class T2
        {
            public List<int> Arr { get; set; } = default!;
        }
    }
}
