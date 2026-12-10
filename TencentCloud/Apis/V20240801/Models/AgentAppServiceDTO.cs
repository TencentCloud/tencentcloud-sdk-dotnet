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

    public class AgentAppServiceDTO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>是否限流</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfigStatus")]
        [System.Obsolete]
        public bool? InvokeLimitConfigStatus{ get; set; }

        /// <summary>
        /// <p>限流配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfig")]
        [System.Obsolete]
        public InvokeLimitConfigDTO InvokeLimitConfig{ get; set; }

        /// <summary>
        /// <p>是否要认证（已废弃，请勿使用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedAuth")]
        [System.Obsolete]
        public bool? NeedAuth{ get; set; }

        /// <summary>
        /// <p>凭据ID（已废弃，请勿使用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCredentialID")]
        [System.Obsolete]
        public string AgentCredentialID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "InvokeLimitConfigStatus", this.InvokeLimitConfigStatus);
            this.SetParamObj(map, prefix + "InvokeLimitConfig.", this.InvokeLimitConfig);
            this.SetParamSimple(map, prefix + "NeedAuth", this.NeedAuth);
            this.SetParamSimple(map, prefix + "AgentCredentialID", this.AgentCredentialID);
        }
    }
}

