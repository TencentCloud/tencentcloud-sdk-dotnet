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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class BandwidthPriceGradient : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 带宽范围。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthRange")]
        public long?[] BandwidthRange{ get; set; }

        /// <summary>
        /// 在对应带宽范围内的单宽单价，单位：元/Mbps/天。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthUnitPrice")]
        public float? BandwidthUnitPrice{ get; set; }

        /// <summary>
        /// 带宽折扣价，单位：元/Mbps/天。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountBandwidthUnitPrice")]
        public float? DiscountBandwidthUnitPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "BandwidthRange.", this.BandwidthRange);
            this.SetParamSimple(map, prefix + "BandwidthUnitPrice", this.BandwidthUnitPrice);
            this.SetParamSimple(map, prefix + "DiscountBandwidthUnitPrice", this.DiscountBandwidthUnitPrice);
        }
    }
}

