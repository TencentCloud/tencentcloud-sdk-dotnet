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

    public class DescribeComparisonResultsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// 指定用户选了哪些客观评测任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectiveEvaluationIds")]
        public string[] ObjectiveEvaluationIds{ get; set; }

        /// <summary>
        /// 指定用户选了哪些主观评测任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectiveEvaluationIds")]
        public string[] SubjectiveEvaluationIds{ get; set; }

        /// <summary>
        /// 指定客观评测选了哪些开源数据集
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSuites")]
        public string[] EvaluationSuites{ get; set; }

        /// <summary>
        /// 指定主观评测选了哪些评测集
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectiveDatasets")]
        public SimpleCFSConfig[] SubjectiveDatasets{ get; set; }

        /// <summary>
        /// 指定客观评测选了哪些模型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelsForObjevals")]
        public WhichModel[] ModelsForObjevals{ get; set; }

        /// <summary>
        /// 指定主观评测选了哪些模型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelsForSubevals")]
        public WhichModel[] ModelsForSubevals{ get; set; }

        /// <summary>
        /// 是否重置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reset")]
        public bool? Reset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamArraySimple(map, prefix + "ObjectiveEvaluationIds.", this.ObjectiveEvaluationIds);
            this.SetParamArraySimple(map, prefix + "SubjectiveEvaluationIds.", this.SubjectiveEvaluationIds);
            this.SetParamArraySimple(map, prefix + "EvaluationSuites.", this.EvaluationSuites);
            this.SetParamArrayObj(map, prefix + "SubjectiveDatasets.", this.SubjectiveDatasets);
            this.SetParamArrayObj(map, prefix + "ModelsForObjevals.", this.ModelsForObjevals);
            this.SetParamArrayObj(map, prefix + "ModelsForSubevals.", this.ModelsForSubevals);
            this.SetParamSimple(map, prefix + "Reset", this.Reset);
        }
    }
}

