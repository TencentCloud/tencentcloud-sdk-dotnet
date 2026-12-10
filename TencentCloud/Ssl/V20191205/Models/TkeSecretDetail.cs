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

    public class TkeSecretDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// secret名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 证书ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// ingress列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressList")]
        public TkeIngressDetail[] IngressList{ get; set; }

        /// <summary>
        /// 和新证书不匹配的域名列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoMatchDomains")]
        public string[] NoMatchDomains{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamArrayObj(map, prefix + "IngressList.", this.IngressList);
            this.SetParamArraySimple(map, prefix + "NoMatchDomains.", this.NoMatchDomains);
        }
    }
}

