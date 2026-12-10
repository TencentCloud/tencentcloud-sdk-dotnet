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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class QualityControlData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>为true时表示视频无音频轨。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoAudio")]
        public bool? NoAudio{ get; set; }

        /// <summary>
        /// <p>为true时表示视频无视频轨。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoVideo")]
        public bool? NoVideo{ get; set; }

        /// <summary>
        /// <p>视频无参考质量评分，百分制。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityEvaluationScore")]
        public long? QualityEvaluationScore{ get; set; }

        /// <summary>
        /// <p>视频无参考质量评分，MOS分数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityEvaluationMeanOpinionScore")]
        public float? QualityEvaluationMeanOpinionScore{ get; set; }

        /// <summary>
        /// <p>视频美学评分，范围：[0,100]。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AestheticEvaluationScore")]
        public long? AestheticEvaluationScore{ get; set; }

        /// <summary>
        /// <p>内容质检检出异常项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualityControlResultSet")]
        public QualityControlResult[] QualityControlResultSet{ get; set; }

        /// <summary>
        /// <p>格式诊断检出异常项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerDiagnoseResultSet")]
        public ContainerDiagnoseResultItem[] ContainerDiagnoseResultSet{ get; set; }

        /// <summary>
        /// <p>LLM大模型AIGC质量检测结果。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LLMDetectionReport")]
        public LLMDetectionReport LLMDetectionReport{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NoAudio", this.NoAudio);
            this.SetParamSimple(map, prefix + "NoVideo", this.NoVideo);
            this.SetParamSimple(map, prefix + "QualityEvaluationScore", this.QualityEvaluationScore);
            this.SetParamSimple(map, prefix + "QualityEvaluationMeanOpinionScore", this.QualityEvaluationMeanOpinionScore);
            this.SetParamSimple(map, prefix + "AestheticEvaluationScore", this.AestheticEvaluationScore);
            this.SetParamArrayObj(map, prefix + "QualityControlResultSet.", this.QualityControlResultSet);
            this.SetParamArrayObj(map, prefix + "ContainerDiagnoseResultSet.", this.ContainerDiagnoseResultSet);
            this.SetParamObj(map, prefix + "LLMDetectionReport.", this.LLMDetectionReport);
        }
    }
}

