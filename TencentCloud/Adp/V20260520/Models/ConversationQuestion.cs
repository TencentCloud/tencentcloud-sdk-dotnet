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

    public class ConversationQuestion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>问题序号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public ulong? Index{ get; set; }

        /// <summary>
        /// <p>问题内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>是否必答</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Required")]
        public bool? Required{ get; set; }

        /// <summary>
        /// <p>问题类型 枚举值: 0-QUESTION_TYPE_UNSPECIFIED(未指定), 1-QUESTION_TYPE_SINGLE(单选), 2-QUESTION_TYPE_MULTIPLE(多选)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>选项列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OptionList")]
        public ConversationQuestionOption[] OptionList{ get; set; }

        /// <summary>
        /// <p>选项列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Options")]
        public ConversationQuestionOption[] Options{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "Required", this.Required);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "OptionList.", this.OptionList);
            this.SetParamArrayObj(map, prefix + "Options.", this.Options);
        }
    }
}

