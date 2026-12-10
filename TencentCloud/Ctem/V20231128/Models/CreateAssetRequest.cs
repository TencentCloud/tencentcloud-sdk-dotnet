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

    public class CreateAssetRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 企业Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerId")]
        public long? CustomerId{ get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Os")]
        public string Os{ get; set; }

        /// <summary>
        /// 国家
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public string Country{ get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// 运营商
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Isp")]
        public string Isp{ get; set; }

        /// <summary>
        /// 子公司Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseUid")]
        public string EnterpriseUid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "CustomerId", this.CustomerId);
            this.SetParamSimple(map, prefix + "Os", this.Os);
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "Isp", this.Isp);
            this.SetParamSimple(map, prefix + "EnterpriseUid", this.EnterpriseUid);
        }
    }
}

