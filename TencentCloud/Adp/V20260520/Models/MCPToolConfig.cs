/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class MCPToolConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Inputs")]
        public RequestParam[] Inputs{ get; set; }

        /// <summary>
        /// <p>输出参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Outputs")]
        public ResponseParam[] Outputs{ get; set; }

        /// <summary>
        /// <p>工具meta信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Meta")]
        public MCPToolMeta Meta{ get; set; }

        /// <summary>
        /// <p>是否支持交互界面（MCP Apps），插件级标签  默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportsApps")]
        public bool? SupportsApps{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Inputs.", this.Inputs);
            this.SetParamArrayObj(map, prefix + "Outputs.", this.Outputs);
            this.SetParamObj(map, prefix + "Meta.", this.Meta);
            this.SetParamSimple(map, prefix + "SupportsApps", this.SupportsApps);
        }
    }
}

