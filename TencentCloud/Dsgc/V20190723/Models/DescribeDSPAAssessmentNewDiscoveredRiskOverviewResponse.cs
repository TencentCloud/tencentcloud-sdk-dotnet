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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class DescribeDSPAAssessmentNewDiscoveredRiskOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待处理的风险数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewDiscoveredRiskCount")]
        public long? NewDiscoveredRiskCount{ get; set; }

        /// <summary>
        /// 受影响的资产数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedAssetCount")]
        public long? AffectedAssetCount{ get; set; }

        /// <summary>
        /// 周同比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeekRatio")]
        public float? WeekRatio{ get; set; }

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
            this.SetParamSimple(map, prefix + "NewDiscoveredRiskCount", this.NewDiscoveredRiskCount);
            this.SetParamSimple(map, prefix + "AffectedAssetCount", this.AffectedAssetCount);
            this.SetParamSimple(map, prefix + "WeekRatio", this.WeekRatio);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

