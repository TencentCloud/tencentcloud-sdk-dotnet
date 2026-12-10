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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class CreateAddressTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP地址模板名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateName")]
        public string AddressTemplateName{ get; set; }

        /// <summary>
        /// 地址信息，支持 IP、CIDR、IP 范围。Addresses与AddressesExtra必填其一。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Addresses")]
        public string[] Addresses{ get; set; }

        /// <summary>
        /// 地址信息，支持携带备注，支持 IP、CIDR、IP 范围。Addresses与AddressesExtra必填其一。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressesExtra")]
        public AddressInfo[] AddressesExtra{ get; set; }

        /// <summary>
        /// 指定绑定的标签列表，例如：[{"Key": "city", "Value": "shanghai"}]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddressTemplateName", this.AddressTemplateName);
            this.SetParamArraySimple(map, prefix + "Addresses.", this.Addresses);
            this.SetParamArrayObj(map, prefix + "AddressesExtra.", this.AddressesExtra);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

