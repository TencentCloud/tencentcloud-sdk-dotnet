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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class RotationConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启轮转</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>轮转间隔单位</p><p>枚举值：</p><ul><li>Week： 周</li><li>Month： 月</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>轮转间隔，Week：1、2；Month：1、2、3</p><p>取值范围：[1, 3]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodInterval")]
        public long? PeriodInterval{ get; set; }

        /// <summary>
        /// <p>每周几轮转</p><p>取值范围：[1, 7]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public long? DayOfWeek{ get; set; }

        /// <summary>
        /// <p>每月几号轮转</p><p>取值范围：[1, 31]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public long? DayOfMonth{ get; set; }

        /// <summary>
        /// <p>轮转时间，取值：00:00～23:59</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public string Time{ get; set; }

        /// <summary>
        /// <p>旧凭证过期时间，取值0～720，并且不超过一个周期</p><p>取值范围：[0, 720]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldKeyRetentionPeriod")]
        public long? OldKeyRetentionPeriod{ get; set; }

        /// <summary>
        /// <p>下次轮转时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextRotationTime")]
        public string NextRotationTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "PeriodInterval", this.PeriodInterval);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "OldKeyRetentionPeriod", this.OldKeyRetentionPeriod);
            this.SetParamSimple(map, prefix + "NextRotationTime", this.NextRotationTime);
        }
    }
}

