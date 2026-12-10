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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class AgentMCPServerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// mcp server URL地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("McpServerUrl")]
        public string McpServerUrl{ get; set; }

        /// <summary>
        /// mcp server header信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public AgentPluginHeader[] Headers{ get; set; }

        /// <summary>
        /// 超时时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// sse服务超时时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SseReadTimeout")]
        public long? SseReadTimeout{ get; set; }

        /// <summary>
        /// mcp server query信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public AgentPluginQuery[] Query{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "McpServerUrl", this.McpServerUrl);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "SseReadTimeout", this.SseReadTimeout);
            this.SetParamArrayObj(map, prefix + "Query.", this.Query);
        }
    }
}

