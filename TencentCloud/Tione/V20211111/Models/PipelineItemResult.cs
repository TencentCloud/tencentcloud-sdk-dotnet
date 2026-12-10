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

    public class PipelineItemResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Type 步骤类型
        /// - PREPROCESS： 前处理
        /// - JUDGE_MODEL：裁判模型打分
        /// - POSTPROCESS：后处理
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 前处理详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreProcessDetail")]
        public PreProcessDetail PreProcessDetail{ get; set; }

        /// <summary>
        /// 裁判模型打分详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgeModelDetail")]
        public JudgeModelDetail JudgeModelDetail{ get; set; }

        /// <summary>
        /// 后处理详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostProcessDetail")]
        public PostProcessDetail PostProcessDetail{ get; set; }

        /// <summary>
        /// 该结果是否是平台默认添加的步骤而产生的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "PreProcessDetail.", this.PreProcessDetail);
            this.SetParamObj(map, prefix + "JudgeModelDetail.", this.JudgeModelDetail);
            this.SetParamObj(map, prefix + "PostProcessDetail.", this.PostProcessDetail);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
        }
    }
}

