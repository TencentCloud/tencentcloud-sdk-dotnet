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

    public class DescribeCurveDataResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>开始时间, 会根据数据的统计周期进行取整</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间, 会根据数据的统计周期进行取整</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>指标名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// <p>统计周期(单位秒), 当时间区间为1天内, 统计周期为5分钟; 当时间区间选择为1天以上, 15天以下, 统计周期为1小时; 当时间区间选择为15天以上, 180天以下, 统计周期为1天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// <p>有效的监控数据, 每个有效监控数据的上报时间可以从时间数组中的对应位置上获取到</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public long?[] Values{ get; set; }

        /// <summary>
        /// <p>各数据点的时间戳数组（Unix 时间戳，秒级），与  Values  一一对应</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long?[] Time{ get; set; }

        /// <summary>
        /// <p>有效的监控数据, 每个有效监控数据的上报时间可以从时间数组中的对应位置上获取到</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewValues")]
        public float?[] NewValues{ get; set; }

        /// <summary>
        /// <p>聚合方式， &quot;last&quot;  表示取时间段内最后一个值，“max”表示取时间段内最大值，“avg”表示取时间段内的平均值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public string Statistics{ get; set; }

        /// <summary>
        /// <p>批量返回的资源的监控曲线列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurveDataList")]
        public CurveDataItem[] CurveDataList{ get; set; }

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
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamArraySimple(map, prefix + "Time.", this.Time);
            this.SetParamArraySimple(map, prefix + "NewValues.", this.NewValues);
            this.SetParamSimple(map, prefix + "Statistics", this.Statistics);
            this.SetParamArrayObj(map, prefix + "CurveDataList.", this.CurveDataList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

