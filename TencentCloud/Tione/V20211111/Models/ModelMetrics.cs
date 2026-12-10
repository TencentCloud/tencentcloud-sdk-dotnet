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

    public class ModelMetrics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public ulong? ModelIndex{ get; set; }

        /// <summary>
        /// 该模型在所有数据集下的所有指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetScores")]
        public ModelDatasetMetrics[] DatasetScores{ get; set; }

        /// <summary>
        /// 模型的分数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelScore")]
        public float? ModelScore{ get; set; }

        /// <summary>
        /// 该分数是否**无效**
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsScoreInvalid")]
        public bool? IsScoreInvalid{ get; set; }

        /// <summary>
        /// 模型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 模型完成第一个评测集的时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstCompletionTime")]
        public string FirstCompletionTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
            this.SetParamArrayObj(map, prefix + "DatasetScores.", this.DatasetScores);
            this.SetParamSimple(map, prefix + "ModelScore", this.ModelScore);
            this.SetParamSimple(map, prefix + "IsScoreInvalid", this.IsScoreInvalid);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "FirstCompletionTime", this.FirstCompletionTime);
        }
    }
}

