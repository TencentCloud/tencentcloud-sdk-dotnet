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

    public class DescribeEvaluationJudgeAdjustmentScoreRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// 调试评测指标配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMetrics")]
        public EvaluationMetricConfig UserMetrics{ get; set; }

        /// <summary>
        /// 调试打分数据+推理结果组合的列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScoringInputs")]
        public ScoringInput[] ScoringInputs{ get; set; }

        /// <summary>
        /// 数据集详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dataset")]
        public SimpleCFSConfig Dataset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamObj(map, prefix + "UserMetrics.", this.UserMetrics);
            this.SetParamArrayObj(map, prefix + "ScoringInputs.", this.ScoringInputs);
            this.SetParamObj(map, prefix + "Dataset.", this.Dataset);
        }
    }
}

