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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ServiceRefundDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>退款金额（元）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Refunds")]
        public float? Refunds{ get; set; }

        /// <summary>
        /// <p>价格计算详情（计费公式）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceDetail")]
        public string PriceDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "Refunds", this.Refunds);
            this.SetParamSimple(map, prefix + "PriceDetail", this.PriceDetail);
        }
    }
}

