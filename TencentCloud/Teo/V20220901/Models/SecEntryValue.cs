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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class SecEntryValue : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 指标名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metric")]
        public string Metric{ get; set; }

        /// <summary>
        /// 时序数据详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public TimingDataItem[] Detail{ get; set; }

        /// <summary>
        /// 最大值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public long? Max{ get; set; }

        /// <summary>
        /// 平均值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avg")]
        public float? Avg{ get; set; }

        /// <summary>
        /// 数据总和。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sum")]
        public float? Sum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Metric", this.Metric);
            this.SetParamArrayObj(map, prefix + "Detail.", this.Detail);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Avg", this.Avg);
            this.SetParamSimple(map, prefix + "Sum", this.Sum);
        }
    }
}

