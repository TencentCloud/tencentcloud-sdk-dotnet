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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class Line : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 指标名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 指标中文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNameCN")]
        public string MetricNameCN{ get; set; }

        /// <summary>
        /// 时间序列
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSerial")]
        public long?[] TimeSerial{ get; set; }

        /// <summary>
        /// 数据序列
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSerial")]
        public float?[] DataSerial{ get; set; }

        /// <summary>
        /// 维度列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// 指标数据单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricUnit")]
        public string MetricUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "MetricNameCN", this.MetricNameCN);
            this.SetParamArraySimple(map, prefix + "TimeSerial.", this.TimeSerial);
            this.SetParamArraySimple(map, prefix + "DataSerial.", this.DataSerial);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "MetricUnit", this.MetricUnit);
        }
    }
}

