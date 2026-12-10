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

    public class BaselineComparisonMetricOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 指标名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 指标单位，基线对比中恒为空：基线只保存指标名、值和上下偏差 性能指标的单位按既有约定包含在指标名中，例如 "TTFT(s)"，前端从指标名读取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// 恒为 true：可用指标即默认选中的指标，与所在评测集是否被默认选中无关 这样用户手工切到非共同评测集时前端仍有默认指标可用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultSelected")]
        public bool? DefaultSelected{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "DefaultSelected", this.DefaultSelected);
        }
    }
}

