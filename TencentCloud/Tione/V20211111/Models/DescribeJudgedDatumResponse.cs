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

    public class DescribeJudgedDatumResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据类型</p><ul><li>BUILT_IN_OBJDS: 内置客观评测集：返回BuiltInEvaluationDatasetItem字段</li><li>USER: 用户评测集：返回Data字段</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>在框1的“数据预览”里，按需求展示成：role为user的列表元素<br><pre><code>    [role:user] 1+1=?    [role:user] 1+2=?</code></pre></p><p>在框2里，展示每个字段，并且messages不做过滤，格式类似框1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// <p>内置评测集数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuiltInEvaluationDatasetItem")]
        public BuiltInEvaluationDatasetItem BuiltInEvaluationDatasetItem{ get; set; }

        /// <summary>
        /// <p>本数据集最多包含多少条数据（后续传入的 DatumIndex 需要小于等于该值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public ulong? TotalCount{ get; set; }

        /// <summary>
        /// <p>失败条数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedCount")]
        public ulong? FailedCount{ get; set; }

        /// <summary>
        /// <p>该条数据实际为第几条数据，用于进一步请求打分详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatumIndex")]
        public ulong? DatumIndex{ get; set; }

        /// <summary>
        /// <p>评测指标分数范围筛选条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricScoreRangeList")]
        public MetricScoreRange[] MetricScoreRangeList{ get; set; }

        /// <summary>
        /// <p>分数范围过滤后的数据总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilteredTotalCount")]
        public ulong? FilteredTotalCount{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamObj(map, prefix + "BuiltInEvaluationDatasetItem.", this.BuiltInEvaluationDatasetItem);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "FailedCount", this.FailedCount);
            this.SetParamSimple(map, prefix + "DatumIndex", this.DatumIndex);
            this.SetParamArrayObj(map, prefix + "MetricScoreRangeList.", this.MetricScoreRangeList);
            this.SetParamSimple(map, prefix + "FilteredTotalCount", this.FilteredTotalCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

