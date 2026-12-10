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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class QuestionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否输出每道题的知识点。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgePoints")]
        public bool? KnowledgePoints{ get; set; }

        /// <summary>
        /// 是否输出每道题的正确答案。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrueAnswer")]
        public bool? TrueAnswer{ get; set; }

        /// <summary>
        /// 是否启用步骤级批改。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepCorrection")]
        public bool? StepCorrection{ get; set; }

        /// <summary>
        /// 是否输出子题题干与子题插图坐标。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputSubQuestionsAndCoords")]
        public bool? OutputSubQuestionsAndCoords{ get; set; }

        /// <summary>
        /// 是否关闭答案解析输出。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableAnswerAnalysis")]
        public bool? DisableAnswerAnalysis{ get; set; }

        /// <summary>
        /// 是否启用坐标精调。默认为 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseCoordAssist")]
        public bool? UseCoordAssist{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KnowledgePoints", this.KnowledgePoints);
            this.SetParamSimple(map, prefix + "TrueAnswer", this.TrueAnswer);
            this.SetParamSimple(map, prefix + "StepCorrection", this.StepCorrection);
            this.SetParamSimple(map, prefix + "OutputSubQuestionsAndCoords", this.OutputSubQuestionsAndCoords);
            this.SetParamSimple(map, prefix + "DisableAnswerAnalysis", this.DisableAnswerAnalysis);
            this.SetParamSimple(map, prefix + "UseCoordAssist", this.UseCoordAssist);
        }
    }
}

