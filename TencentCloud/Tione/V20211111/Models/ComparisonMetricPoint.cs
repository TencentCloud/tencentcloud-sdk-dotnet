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

    public class ComparisonMetricPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 该指标点来自哪条基线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaselineId")]
        public string BaselineId{ get; set; }

        /// <summary>
        /// 该基线的模型身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ComparisonModelIdentity Model{ get; set; }

        /// <summary>
        /// 该指标点所属的评测项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSet")]
        public ComparisonEvaluationSetKey EvaluationSet{ get; set; }

        /// <summary>
        /// 指标名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// 指标值；IsInvalid 为 true 时是零值，不能当作真实值 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public float? Value{ get; set; }

        /// <summary>
        /// 指标单位，基线对比中恒为空，单位按既有约定包含在 MetricName 中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// 值是否缺失 true: 该基线在这个评测集下没有这个指标，Value 为零值，不能当作真实值 0 false: Value 是基线中保存的真实值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInvalid")]
        public bool? IsInvalid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BaselineId", this.BaselineId);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamObj(map, prefix + "EvaluationSet.", this.EvaluationSet);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "IsInvalid", this.IsInvalid);
        }
    }
}

