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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class AILatencyStatisticsInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 最小值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinLatency")]
        public long? MinLatency{ get; set; }

        /// <summary>
        /// 中位数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiddleLatency")]
        public long? MiddleLatency{ get; set; }

        /// <summary>
        /// p90
        /// </summary>
        [Newtonsoft.Json.JsonProperty("P90Latency")]
        public long? P90Latency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MinLatency", this.MinLatency);
            this.SetParamSimple(map, prefix + "MiddleLatency", this.MiddleLatency);
            this.SetParamSimple(map, prefix + "P90Latency", this.P90Latency);
        }
    }
}

