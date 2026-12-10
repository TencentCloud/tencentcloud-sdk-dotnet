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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class LLMDetectResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>仅输出侧：涉敏信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveResult")]
        public LLMSensitiveValueLevel[] SensitiveResult{ get; set; }

        /// <summary>
        /// <p>输入输出均检测：关键词库命中信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWordsResult")]
        public KeyWordInfo[] KeyWordsResult{ get; set; }

        /// <summary>
        /// <p>输入输出均检测：数据分类分级结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataCategoryResult")]
        public string[] DataCategoryResult{ get; set; }

        /// <summary>
        /// <p>仅输入侧检出：prompt检测的结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptInjectionResult")]
        public PromptDetectResult PromptInjectionResult{ get; set; }

        /// <summary>
        /// <p>命中的规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>命中的规则名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>规则动作</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// <p>攻击payload</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payload")]
        public string Payload{ get; set; }

        /// <summary>
        /// <p>脱敏后的内容。Action为mask时返回；如果未生成脱敏证据，则返回原文。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desensitization")]
        public string Desensitization{ get; set; }

        /// <summary>
        /// <p>图片检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageResult")]
        public ImageResult[] ImageResult{ get; set; }

        /// <summary>
        /// <p>要代答的消息id，此消息id用于作为GenerateLLMSecAnswer接口的入参</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgID")]
        public string MsgID{ get; set; }

        /// <summary>
        /// <p>toolcall的检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolCallResult")]
        public ToolCallResult ToolCallResult{ get; set; }

        /// <summary>
        /// <p>意图检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentDetectResult")]
        public IntentDetectResult IntentDetectResult{ get; set; }

        /// <summary>
        /// <p>恶意URL检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlDetectResult")]
        public UrlDetectResult UrlDetectResult{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "SensitiveResult.", this.SensitiveResult);
            this.SetParamArrayObj(map, prefix + "KeyWordsResult.", this.KeyWordsResult);
            this.SetParamArraySimple(map, prefix + "DataCategoryResult.", this.DataCategoryResult);
            this.SetParamObj(map, prefix + "PromptInjectionResult.", this.PromptInjectionResult);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Payload", this.Payload);
            this.SetParamSimple(map, prefix + "Desensitization", this.Desensitization);
            this.SetParamArrayObj(map, prefix + "ImageResult.", this.ImageResult);
            this.SetParamSimple(map, prefix + "MsgID", this.MsgID);
            this.SetParamObj(map, prefix + "ToolCallResult.", this.ToolCallResult);
            this.SetParamObj(map, prefix + "IntentDetectResult.", this.IntentDetectResult);
            this.SetParamObj(map, prefix + "UrlDetectResult.", this.UrlDetectResult);
        }
    }
}

