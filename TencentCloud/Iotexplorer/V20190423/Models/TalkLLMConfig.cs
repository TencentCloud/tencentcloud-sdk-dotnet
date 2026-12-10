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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class TalkLLMConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>LLM类型：default-平台默认；openai-OpenAI兼容模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>系统提示词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemPrompt")]
        public string SystemPrompt{ get; set; }

        /// <summary>
        /// <p>采样温度，建议范围0-2</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Temperature")]
        public float? Temperature{ get; set; }

        /// <summary>
        /// <p>上下文历史轮数，建议范围0-50</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("History")]
        public long? History{ get; set; }

        /// <summary>
        /// <p>超时时间，秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>OpenAI兼容模型的Base URL，Type=openai时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseUrl")]
        public string BaseUrl{ get; set; }

        /// <summary>
        /// <p>模型名称，Type=openai时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>模型API Key，Type=openai时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKey")]
        public string ApiKey{ get; set; }

        /// <summary>
        /// <p>额外模型请求体参数，JSON对象字符串，只允许JSON object，不允许普通字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraBody")]
        public string ExtraBody{ get; set; }

        /// <summary>
        /// <p>ADP 平台配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ADP")]
        public ADPConfig ADP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SystemPrompt", this.SystemPrompt);
            this.SetParamSimple(map, prefix + "Temperature", this.Temperature);
            this.SetParamSimple(map, prefix + "History", this.History);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "BaseUrl", this.BaseUrl);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "ApiKey", this.ApiKey);
            this.SetParamSimple(map, prefix + "ExtraBody", this.ExtraBody);
            this.SetParamObj(map, prefix + "ADP.", this.ADP);
        }
    }
}

