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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeTDEMMetricTrendResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实际生效粒度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Granularity")]
        public string Granularity{ get; set; }

        /// <summary>
        /// <p>单查时序</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Series")]
        public MetricTrendPoint[] Series{ get; set; }

        /// <summary>
        /// <p>批量结果，Queries 非空时返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Results")]
        public MetricTrendBatchItem[] Results{ get; set; }

        /// <summary>
        /// <p>是否可能尚未采集该子类型的指标。单项查询中已知可能未接入采集的子类型计数为 0 时返回 true，其余情况省略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaybeUncollected")]
        public bool? MaybeUncollected{ get; set; }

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
            this.SetParamSimple(map, prefix + "Granularity", this.Granularity);
            this.SetParamArrayObj(map, prefix + "Series.", this.Series);
            this.SetParamArrayObj(map, prefix + "Results.", this.Results);
            this.SetParamSimple(map, prefix + "MaybeUncollected", this.MaybeUncollected);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

