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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class CreateCustomDomainRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名，不支持泛域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 协议，取值范围：HTTP, HTTPS, HTTP&HTTPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 路由配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointsConfig")]
        public EndpointsConf[] EndpointsConfig{ get; set; }

        /// <summary>
        /// 证书配置信息，有使用HTTPS协议时候必须传
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertConfig")]
        public CertConf CertConfig{ get; set; }

        /// <summary>
        /// web 应用防火墙配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WafConfig")]
        public WafConf WafConfig{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArrayObj(map, prefix + "EndpointsConfig.", this.EndpointsConfig);
            this.SetParamObj(map, prefix + "CertConfig.", this.CertConfig);
            this.SetParamObj(map, prefix + "WafConfig.", this.WafConfig);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

