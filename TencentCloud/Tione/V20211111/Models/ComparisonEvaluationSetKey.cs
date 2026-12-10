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

    public class ComparisonEvaluationSetKey : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测类别，QUALITY 为效果评测、EFFICIENCY 为性能评测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 评测项ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetId")]
        public string EvaluationSetId{ get; set; }

        /// <summary>
        /// 评测项名称，仅用于展示 同一评测项在不同历史基线中保存了不同名称时，取更新时间最新的基线中的名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetName")]
        public string EvaluationSetName{ get; set; }

        /// <summary>
        /// 压测配置名称，用于区分同一评测集下的不同压测配置 性能评测填写；效果评测恒为空。历史数据没有配置名称时为空，按空配置参与比较
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigName")]
        public string ConfigName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "EvaluationSetId", this.EvaluationSetId);
            this.SetParamSimple(map, prefix + "EvaluationSetName", this.EvaluationSetName);
            this.SetParamSimple(map, prefix + "ConfigName", this.ConfigName);
        }
    }
}

