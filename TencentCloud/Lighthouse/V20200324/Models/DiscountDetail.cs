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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class DiscountDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>计费时长。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public long? TimeSpan{ get; set; }

        /// <summary>
        /// <p>时间单位。<br>取值为：</p><ul><li>m - 月</li><li>d - 日</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// <p>总价。</p><p>单位：元</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public float? TotalCost{ get; set; }

        /// <summary>
        /// <p>折后总价。</p><p>单位：元</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealTotalCost")]
        public float? RealTotalCost{ get; set; }

        /// <summary>
        /// <p>折扣。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Discount")]
        public float? Discount{ get; set; }

        /// <summary>
        /// <p>具体折扣详情。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyDetail")]
        public PolicyDetail PolicyDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "RealTotalCost", this.RealTotalCost);
            this.SetParamSimple(map, prefix + "Discount", this.Discount);
            this.SetParamObj(map, prefix + "PolicyDetail.", this.PolicyDetail);
        }
    }
}

