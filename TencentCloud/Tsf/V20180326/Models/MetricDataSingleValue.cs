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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class MetricDataSingleValue : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 统计方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricFunction")]
        public string MetricFunction{ get; set; }

        /// <summary>
        /// 指标值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricDataValue")]
        public string MetricDataValue{ get; set; }

        /// <summary>
        /// 日环比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DailyPercent")]
        public float? DailyPercent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "MetricFunction", this.MetricFunction);
            this.SetParamSimple(map, prefix + "MetricDataValue", this.MetricDataValue);
            this.SetParamSimple(map, prefix + "DailyPercent", this.DailyPercent);
        }
    }
}

