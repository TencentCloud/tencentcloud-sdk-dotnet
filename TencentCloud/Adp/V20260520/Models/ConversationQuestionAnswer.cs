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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ConversationQuestionAnswer : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>问题内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>已选择的选项标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedLabelList")]
        public string[] SelectedLabelList{ get; set; }

        /// <summary>
        /// <p>已选择的选项标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedLabels")]
        public string[] SelectedLabels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamArraySimple(map, prefix + "SelectedLabelList.", this.SelectedLabelList);
            this.SetParamArraySimple(map, prefix + "SelectedLabels.", this.SelectedLabels);
        }
    }
}

