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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class ModifyEnvAccessControlRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>环境id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>本次要设置的来源集合</p><p>入参限制：SourceType = PUBLIC 时，开启/关闭公网访问；SourceType = VPC 时，通过配置 VPCWhiteList，开启/关闭 VPC 白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sources")]
        public AccessSourceSetting[] Sources{ get; set; }

        /// <summary>
        /// <p>本次要设置的来源网络集合</p><p>入参限制：SourceNetworkType = PUBLIC 时，开启/关闭公网访问；SourceNetworkType = VPC 时，通过配置 VPCWhiteList，开启/关闭 VPC 白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceNetworks")]
        public AccessSourceSetting[] SourceNetworks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamArrayObj(map, prefix + "Sources.", this.Sources);
            this.SetParamArrayObj(map, prefix + "SourceNetworks.", this.SourceNetworks);
        }
    }
}

