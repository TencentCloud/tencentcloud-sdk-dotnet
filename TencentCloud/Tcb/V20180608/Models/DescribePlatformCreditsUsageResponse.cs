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

    public class DescribePlatformCreditsUsageResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源点套餐内用量总和</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductValueCount")]
        public float? DeductValueCount{ get; set; }

        /// <summary>
        /// <p>资源点资源包用量总和</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageDeductValueCount")]
        public float? PackageDeductValueCount{ get; set; }

        /// <summary>
        /// <p>资源点按量用量总和</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportValueCount")]
        public float? ReportValueCount{ get; set; }

        /// <summary>
        /// <p>每日消耗具体数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DailyList")]
        public PlatformCreditsUsageDaily[] DailyList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeductValueCount", this.DeductValueCount);
            this.SetParamSimple(map, prefix + "PackageDeductValueCount", this.PackageDeductValueCount);
            this.SetParamSimple(map, prefix + "ReportValueCount", this.ReportValueCount);
            this.SetParamArrayObj(map, prefix + "DailyList.", this.DailyList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

