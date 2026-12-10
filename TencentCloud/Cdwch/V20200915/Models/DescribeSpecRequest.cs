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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class DescribeSpecRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 地域信息，例如"ap-guangzhou-1"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 计费类型，PREPAID 包年包月，POSTPAID_BY_HOUR 按量计费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// 是否弹性ck
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsElastic")]
        public bool? IsElastic{ get; set; }

        /// <summary>
        /// 是否是购买页面需要的spec
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaseType")]
        public long? CaseType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "IsElastic", this.IsElastic);
            this.SetParamSimple(map, prefix + "CaseType", this.CaseType);
        }
    }
}

