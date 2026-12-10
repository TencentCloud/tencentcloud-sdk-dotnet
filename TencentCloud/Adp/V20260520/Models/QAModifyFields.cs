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

    public class QAModifyFields : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>答案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Answer")]
        public string Answer{ get; set; }

        /// <summary>
        /// <p>分类 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public string CategoryId{ get; set; }

        /// <summary>
        /// <p>关联文档 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocId")]
        public string DocId{ get; set; }

        /// <summary>
        /// <p>知识生效作用域<table><tbody><tr><td>枚举项</td><td>枚举值</td><td>描述</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_UNKNOWN</td><td>0</td><td></td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_NONE</td><td>1</td><td>停用</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_DEV</td><td>2</td><td>仅开发域</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_RELEASE</td><td>3</td><td>仅发布域</td></tr><tr><td>KNOWLEDGE_EFFECTIVE_DOMAIN_ALL</td><td>4</td><td>全域</td></tr></tbody></table></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveDomain")]
        public long? EffectiveDomain{ get; set; }

        /// <summary>
        /// <p>过期策略（有效时间与超过有效时间后的行为）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationPolicy")]
        public ExpirationPolicy ExpirationPolicy{ get; set; }

        /// <summary>
        /// <p>是否采纳（校验通过）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAccepted")]
        public bool? IsAccepted{ get; set; }

        /// <summary>
        /// <p>适用范围（标签条件）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelRefList")]
        public LabelRefIdentity[] LabelRefList{ get; set; }

        /// <summary>
        /// <p>问题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// <p>问题描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionDescription")]
        public string QuestionDescription{ get; set; }

        /// <summary>
        /// <p>相似问修改列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimilarQuestionList")]
        public SimilarQuestionModifySpec[] SimilarQuestionList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Answer", this.Answer);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "DocId", this.DocId);
            this.SetParamSimple(map, prefix + "EffectiveDomain", this.EffectiveDomain);
            this.SetParamObj(map, prefix + "ExpirationPolicy.", this.ExpirationPolicy);
            this.SetParamSimple(map, prefix + "IsAccepted", this.IsAccepted);
            this.SetParamArrayObj(map, prefix + "LabelRefList.", this.LabelRefList);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "QuestionDescription", this.QuestionDescription);
            this.SetParamArrayObj(map, prefix + "SimilarQuestionList.", this.SimilarQuestionList);
        }
    }
}

