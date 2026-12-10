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

    public class PlatformMetricUsageItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指标名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// <p>原始资源类型</p><p>枚举值：</p><ul><li>COS： 对象存储</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalResourceType")]
        public string OriginalResourceType{ get; set; }

        /// <summary>
        /// <p>原始指标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalMetricName")]
        public string OriginalMetricName{ get; set; }

        /// <summary>
        /// <p>资源用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageValue")]
        public ulong? UsageValue{ get; set; }

        /// <summary>
        /// <p>资源用量单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageUnit")]
        public string UsageUnit{ get; set; }

        /// <summary>
        /// <p>资源点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Credits")]
        public ulong? Credits{ get; set; }

        /// <summary>
        /// <p>用量按日明细列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DailyUsageList")]
        public DailyUsageList[] DailyUsageList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "OriginalResourceType", this.OriginalResourceType);
            this.SetParamSimple(map, prefix + "OriginalMetricName", this.OriginalMetricName);
            this.SetParamSimple(map, prefix + "UsageValue", this.UsageValue);
            this.SetParamSimple(map, prefix + "UsageUnit", this.UsageUnit);
            this.SetParamSimple(map, prefix + "Credits", this.Credits);
            this.SetParamArrayObj(map, prefix + "DailyUsageList.", this.DailyUsageList);
        }
    }
}

