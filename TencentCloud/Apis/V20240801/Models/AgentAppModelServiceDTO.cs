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

    public class AgentAppModelServiceDTO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>是否开启流量控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfigStatus")]
        [System.Obsolete]
        public bool? InvokeLimitConfigStatus{ get; set; }

        /// <summary>
        /// <p>流量控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfig")]
        [System.Obsolete]
        public InvokeLimitConfigDTO InvokeLimitConfig{ get; set; }

        /// <summary>
        /// <p>是否开启token控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLimitStatus")]
        [System.Obsolete]
        public bool? TokenLimitStatus{ get; set; }

        /// <summary>
        /// <p>token控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLimitConfig")]
        [System.Obsolete]
        public TokenLimitConfigDTO TokenLimitConfig{ get; set; }

        /// <summary>
        /// <p>允许访问的模型列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public string[] AllowedModels{ get; set; }

        /// <summary>
        /// <p>凭据ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCredentialID")]
        public string AgentCredentialID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "InvokeLimitConfigStatus", this.InvokeLimitConfigStatus);
            this.SetParamObj(map, prefix + "InvokeLimitConfig.", this.InvokeLimitConfig);
            this.SetParamSimple(map, prefix + "TokenLimitStatus", this.TokenLimitStatus);
            this.SetParamObj(map, prefix + "TokenLimitConfig.", this.TokenLimitConfig);
            this.SetParamArraySimple(map, prefix + "AllowedModels.", this.AllowedModels);
            this.SetParamSimple(map, prefix + "AgentCredentialID", this.AgentCredentialID);
        }
    }
}

