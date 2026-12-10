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

    public class ConversationQuestionnaire : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>问卷标题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// <p>答案列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnswerList")]
        public ConversationQuestionAnswer[] AnswerList{ get; set; }

        /// <summary>
        /// <p>答案列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Answers")]
        public ConversationQuestionAnswer[] Answers{ get; set; }

        /// <summary>
        /// <p>问题列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionList")]
        public ConversationQuestion[] QuestionList{ get; set; }

        /// <summary>
        /// <p>问题列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Questions")]
        public ConversationQuestion[] Questions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamArrayObj(map, prefix + "AnswerList.", this.AnswerList);
            this.SetParamArrayObj(map, prefix + "Answers.", this.Answers);
            this.SetParamArrayObj(map, prefix + "QuestionList.", this.QuestionList);
            this.SetParamArrayObj(map, prefix + "Questions.", this.Questions);
        }
    }
}

