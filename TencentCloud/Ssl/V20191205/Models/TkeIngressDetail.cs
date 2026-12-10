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

namespace TencentCloud.Ssl.V20191205.Models
{
    using System.Collections.Generic;

    public class TkeIngressDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ingress名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressName")]
        public string IngressName{ get; set; }

        /// <summary>
        /// tls域名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TlsDomains")]
        public string[] TlsDomains{ get; set; }

        /// <summary>
        /// ingress域名列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domains")]
        public string[] Domains{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IngressName", this.IngressName);
            this.SetParamArraySimple(map, prefix + "TlsDomains.", this.TlsDomains);
            this.SetParamArraySimple(map, prefix + "Domains.", this.Domains);
        }
    }
}

