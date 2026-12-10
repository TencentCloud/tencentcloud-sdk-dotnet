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

    public class DescribeAgentAppServicesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDs")]
        public string[] IDs{ get; set; }

        /// <summary>
        /// <p>应用IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentAppIDs")]
        public string[] AgentAppIDs{ get; set; }

        /// <summary>
        /// <p>服务IDs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceIDs")]
        public string[] ServiceIDs{ get; set; }

        /// <summary>
        /// <p>关键字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>偏移量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>是否有凭据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCredentialExist")]
        public bool? AgentCredentialExist{ get; set; }

        /// <summary>
        /// <p>凭据ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCredentialIDs")]
        public string[] AgentCredentialIDs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamArraySimple(map, prefix + "IDs.", this.IDs);
            this.SetParamArraySimple(map, prefix + "AgentAppIDs.", this.AgentAppIDs);
            this.SetParamArraySimple(map, prefix + "ServiceIDs.", this.ServiceIDs);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "AgentCredentialExist", this.AgentCredentialExist);
            this.SetParamArraySimple(map, prefix + "AgentCredentialIDs.", this.AgentCredentialIDs);
        }
    }
}

