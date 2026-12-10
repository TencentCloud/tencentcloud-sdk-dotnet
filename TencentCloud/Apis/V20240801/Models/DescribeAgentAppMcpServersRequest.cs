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

namespace TencentCloud.Apis.V20240801.Models
{
    using System.Collections.Generic;

    public class DescribeAgentAppMcpServersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 分页偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentAppIDs")]
        public string[] AgentAppIDs{ get; set; }

        /// <summary>
        /// 关联的mcp
        /// </summary>
        [Newtonsoft.Json.JsonProperty("McpServerIDs")]
        public string[] McpServerIDs{ get; set; }

        /// <summary>
        /// 凭据ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCredentialIDs")]
        public string[] AgentCredentialIDs{ get; set; }

        /// <summary>
        /// 关键词
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamArraySimple(map, prefix + "AgentAppIDs.", this.AgentAppIDs);
            this.SetParamArraySimple(map, prefix + "McpServerIDs.", this.McpServerIDs);
            this.SetParamArraySimple(map, prefix + "AgentCredentialIDs.", this.AgentCredentialIDs);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
        }
    }
}

