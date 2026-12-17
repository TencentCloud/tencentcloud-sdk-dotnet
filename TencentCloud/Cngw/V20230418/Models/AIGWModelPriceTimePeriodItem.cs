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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWModelPriceTimePeriodItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>时段序号，取值范围 1～10；在同一 <code>TimePeriods</code> 数组内必须从 1 连续编号。</p><p>取值范围：[1, 10]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodIndex")]
        public ulong? PeriodIndex{ get; set; }

        /// <summary>
        /// <p>计费时段展示名称，允许不同时段使用相同名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodName")]
        public string PeriodName{ get; set; }

        /// <summary>
        /// <p>适用日：<code>Everyday</code>（每天）、<code>Weekday</code>（周一至周五）或 <code>Weekend</code>（周六、周日）。按请求时间戳和实例时区判定。</p><p>枚举值：</p><ul><li>Everyday： 每天</li><li>Weekday： 工作日</li><li>Weekend： 周末</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicableDay")]
        public string ApplicableDay{ get; set; }

        /// <summary>
        /// <p>网关实例所在时区的开始时间，严格使用 <code>HH:MM</code> 格式，取值范围 <code>00:00</code>～<code>23:59</code>，包含该边界。</p><p>参数格式：HH:MM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>网关实例所在时区的结束时间，严格使用 <code>HH:MM</code> 格式，取值范围 <code>00:00</code>～<code>23:59</code>，不包含该边界；<code>00:00</code>～<code>00:00</code> 表示全天，其他相同起止时间非法，早于开始时间表示跨零点。</p><p>参数格式：HH:MM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>模型输出单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>缓存命中模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PeriodIndex", this.PeriodIndex);
            this.SetParamSimple(map, prefix + "PeriodName", this.PeriodName);
            this.SetParamSimple(map, prefix + "ApplicableDay", this.ApplicableDay);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
        }
    }
}

