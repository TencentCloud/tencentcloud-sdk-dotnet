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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class BaselineMetric : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 基线指标名，仅支持中英文、数字、下划线、短横，只能以中英文、数字开头，最大长度256
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 指标值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public float? Value{ get; set; }

        /// <summary>
        /// 上偏差
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpperDeviation")]
        public float? UpperDeviation{ get; set; }

        /// <summary>
        /// 下偏差
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowerDeviation")]
        public float? LowerDeviation{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "UpperDeviation", this.UpperDeviation);
            this.SetParamSimple(map, prefix + "LowerDeviation", this.LowerDeviation);
        }
    }
}

