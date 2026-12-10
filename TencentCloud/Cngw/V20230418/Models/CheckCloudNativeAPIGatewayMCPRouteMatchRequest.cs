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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CheckCloudNativeAPIGatewayMCPRouteMatchRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>MCP Server ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerId")]
        public string ServerId{ get; set; }

        /// <summary>
        /// <p>Modify时用于排除自身的Route ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeRouteId")]
        public string ExcludeRouteId{ get; set; }

        /// <summary>
        /// <p>Head匹配规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderMatch")]
        public AIGWHeaderRule[] HeaderMatch{ get; set; }

        /// <summary>
        /// <p>http method</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Methods")]
        public string[] Methods{ get; set; }

        /// <summary>
        /// <p>路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>path的匹配方式</p><p>枚举值：</p><ul><li>Exact： 精确</li><li>Prefix： 前缀</li><li>Regex： 正则</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathMatchType")]
        public string PathMatchType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ServerId", this.ServerId);
            this.SetParamSimple(map, prefix + "ExcludeRouteId", this.ExcludeRouteId);
            this.SetParamArrayObj(map, prefix + "HeaderMatch.", this.HeaderMatch);
            this.SetParamArraySimple(map, prefix + "Methods.", this.Methods);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "PathMatchType", this.PathMatchType);
        }
    }
}

