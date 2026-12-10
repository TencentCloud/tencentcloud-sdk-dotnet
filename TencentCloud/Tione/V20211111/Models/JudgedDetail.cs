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

    public class JudgedDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待评测模型的输入，JSON字符串。例如：
        /// ```json
        /// {
        ///       "messages":[
        ///            {"role":"system","content":"xxx"},
        ///            {"role":"user","content":"1+1=?"},
        ///            {"role":"assistant","content":"2"},
        ///            {"role":"user","content":"1+2=?"},
        ///            {"role":"assistant","content":"3"}],
        ///       "seed":123
        /// }
        /// ```
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Request")]
        public string Request{ get; set; }

        /// <summary>
        /// 裁判模型打分详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PipelineDetailedResults")]
        public PipelineDetailedResults PipelineDetailedResults{ get; set; }

        /// <summary>
        /// 待评测模型的回答，JSON字符串列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Responses")]
        public string[] Responses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Request", this.Request);
            this.SetParamObj(map, prefix + "PipelineDetailedResults.", this.PipelineDetailedResults);
            this.SetParamArraySimple(map, prefix + "Responses.", this.Responses);
        }
    }
}

