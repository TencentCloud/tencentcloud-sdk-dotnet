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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeBillSummaryByProductResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据是否准备好，0准备中，1已就绪。（Ready=0，为当前UIN首次进行初始化出账，预计需要5~10分钟出账，请于10分钟后重试即可）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ready")]
        public ulong? Ready{ get; set; }

        /// <summary>
        /// <p>总花费详情</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryTotal")]
        public BusinessSummaryTotal SummaryTotal{ get; set; }

        /// <summary>
        /// <p>各产品花费分布</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryOverview")]
        public BusinessSummaryOverviewItem[] SummaryOverview{ get; set; }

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
            this.SetParamSimple(map, prefix + "Ready", this.Ready);
            this.SetParamObj(map, prefix + "SummaryTotal.", this.SummaryTotal);
            this.SetParamArrayObj(map, prefix + "SummaryOverview.", this.SummaryOverview);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

