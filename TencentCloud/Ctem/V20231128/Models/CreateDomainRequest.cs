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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class CreateDomainRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerId")]
        public long? CustomerId{ get; set; }

        /// <summary>
        /// 主域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// ICP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ICP")]
        public string ICP{ get; set; }

        /// <summary>
        /// 注册时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisteredTime")]
        public string RegisteredTime{ get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public string ExpiredTime{ get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Company")]
        public string Company{ get; set; }

        /// <summary>
        /// 子公司
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseUid")]
        public string EnterpriseUid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerId", this.CustomerId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "ICP", this.ICP);
            this.SetParamSimple(map, prefix + "RegisteredTime", this.RegisteredTime);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamSimple(map, prefix + "Company", this.Company);
            this.SetParamSimple(map, prefix + "EnterpriseUid", this.EnterpriseUid);
        }
    }
}

