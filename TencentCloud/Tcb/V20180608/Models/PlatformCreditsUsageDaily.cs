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

    public class PlatformCreditsUsageDaily : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据日期</p><p>参数格式：YYYY-MM-DD</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// <p>资源点套餐内用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductValue")]
        public float? DeductValue{ get; set; }

        /// <summary>
        /// <p>资源点资源包用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageDeductValue")]
        public float? PackageDeductValue{ get; set; }

        /// <summary>
        /// <p>资源点按量用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportValue")]
        public float? ReportValue{ get; set; }

        /// <summary>
        /// <p>资源点原价消耗</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginCredits")]
        public float? OriginCredits{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "DeductValue", this.DeductValue);
            this.SetParamSimple(map, prefix + "PackageDeductValue", this.PackageDeductValue);
            this.SetParamSimple(map, prefix + "ReportValue", this.ReportValue);
            this.SetParamSimple(map, prefix + "OriginCredits", this.OriginCredits);
        }
    }
}

