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

    public class CreateTWeTalkAgentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>语音识别配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("STTConfig")]
        public TalkSTTConfig STTConfig{ get; set; }

        /// <summary>
        /// <p>大模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LLMConfig")]
        public TalkLLMConfig LLMConfig{ get; set; }

        /// <summary>
        /// <p>语音合成配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTSConfig")]
        public TalkTTSConfig TTSConfig{ get; set; }

        /// <summary>
        /// <p>智能体名称；为空时使用默认智能体名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>智能体描述，最长1024字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>对话行为配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConversationConfig")]
        public TalkConversationConfig ConversationConfig{ get; set; }

        /// <summary>
        /// <p>长期记忆配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryConfig")]
        public TalkMemoryConfig MemoryConfig{ get; set; }

        /// <summary>
        /// <p>IoT工具配置列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IOTTools")]
        public TalkIOTTool[] IOTTools{ get; set; }

        /// <summary>
        /// <p>Webhook工具配置列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookTools")]
        public TalkWebhookTool[] WebhookTools{ get; set; }

        /// <summary>
        /// <p>元信息扩展JSON对象字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public string Metadata{ get; set; }

        /// <summary>
        /// <p>回调配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventCallbackConfig")]
        public TalkEventCallbackConfig EventCallbackConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "STTConfig.", this.STTConfig);
            this.SetParamObj(map, prefix + "LLMConfig.", this.LLMConfig);
            this.SetParamObj(map, prefix + "TTSConfig.", this.TTSConfig);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "ConversationConfig.", this.ConversationConfig);
            this.SetParamObj(map, prefix + "MemoryConfig.", this.MemoryConfig);
            this.SetParamArrayObj(map, prefix + "IOTTools.", this.IOTTools);
            this.SetParamArrayObj(map, prefix + "WebhookTools.", this.WebhookTools);
            this.SetParamSimple(map, prefix + "Metadata", this.Metadata);
            this.SetParamObj(map, prefix + "EventCallbackConfig.", this.EventCallbackConfig);
        }
    }
}

