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

    public class EvaluationEventAttachment : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 附属信息类别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 客观评测指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectiveMetrics")]
        public ObjectiveMetric[] ObjectiveMetrics{ get; set; }

        /// <summary>
        /// 如果 Type == `JudgedMetrics`，则返回自动评测指标数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgedMetrics")]
        public JudgedMetric[] JudgedMetrics{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "ObjectiveMetrics.", this.ObjectiveMetrics);
            this.SetParamArrayObj(map, prefix + "JudgedMetrics.", this.JudgedMetrics);
        }
    }
}

