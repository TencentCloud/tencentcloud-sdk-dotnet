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

namespace TencentCloud.Svp.V20240125.Models
{
    using System.Collections.Generic;

    public class SavingPlanCoverageRate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>聚合时间维度，按天聚合格式为yyyy-MM-dd，按月聚合格式为yyyy-MM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatePoint")]
        public string DatePoint{ get; set; }

        /// <summary>
        /// <p>覆盖率结果，取值[0, 100]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rate")]
        public float? Rate{ get; set; }

        /// <summary>
        /// <p>节省计划覆盖金额（即节省计划支付金额）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpCoveredAmount")]
        public float? SpCoveredAmount{ get; set; }

        /// <summary>
        /// <p>节省计划未覆盖金额（即优惠后总价）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpUncoveredAmount")]
        public float? SpUncoveredAmount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatePoint", this.DatePoint);
            this.SetParamSimple(map, prefix + "Rate", this.Rate);
            this.SetParamSimple(map, prefix + "SpCoveredAmount", this.SpCoveredAmount);
            this.SetParamSimple(map, prefix + "SpUncoveredAmount", this.SpUncoveredAmount);
        }
    }
}

