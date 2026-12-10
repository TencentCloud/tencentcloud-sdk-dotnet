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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class DosageBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 单次计量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingleMeasurement")]
        public string SingleMeasurement{ get; set; }

        /// <summary>
        /// 频次
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Frequency")]
        public string Frequency{ get; set; }

        /// <summary>
        /// 给药途径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrugDeliveryRoute")]
        public string DrugDeliveryRoute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "SingleMeasurement", this.SingleMeasurement);
            this.SetParamSimple(map, prefix + "Frequency", this.Frequency);
            this.SetParamSimple(map, prefix + "DrugDeliveryRoute", this.DrugDeliveryRoute);
        }
    }
}

