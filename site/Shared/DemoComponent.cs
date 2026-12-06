// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Docs
{
    public class DemoComponent
    {
        public string Category { get; set; }
        public string Title { get; set; }

        public string SubTitle { get; set; }

        public string Type { get; set; }

        public string Desc { get; set; }

        public string ApiDoc { get; set; }

        public string Faq { get; set; }

        public int? Cols { get; set; }

        public string Cover { get; set; }

        public string Version { get; set; }

        public bool IsUpdated { get; set; }

        public List<DemoItem> DemoList { get; set; }
    }

    public class DemoItem
    {
        public double Order { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        /// <summary>Compile-time demo renderer emitted by dim-sum.</summary>
        public RenderFragment Component { get; set; }

        /// <summary>Compile-time demo type emitted by dim-sum.</summary>
        public System.Type ComponentType { get; set; }

        /// <summary>Source path relative to the AntDesign.Docs project.</summary>
        public string SourcePath { get; set; }

        // Generator-only type name used to emit Component and ComponentType.
        public string TypeName { get; set; }

        public string ComponentTypeName { get; set; }

        public string ComponentId => SourcePath ?? ComponentTypeName ?? Name;

        public string Version { get; set; }

        public bool Extension { get; set; }

        public string Type { get; set; }

        public string Style { get; set; }

        public int? Iframe { get; set; }

        public string Link { get; set; }

        public bool? Docs { get; set; }

        public bool Debug { get; set; }

        /// <summary>
        /// Additional files to display in code view (e.g., related components)
        /// Key: file name, Value: file content
        /// </summary>
        public Dictionary<string, string> AdditionalFiles { get; set; }
    }
}
