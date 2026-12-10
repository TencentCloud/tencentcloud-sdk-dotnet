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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ChatCompletionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>virtual key，用于向代理网关鉴权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKey")]
        public string ApiKey{ get; set; }

        /// <summary>
        /// <p>多模态附件列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attachments")]
        public MultiModalityAttachments[] Attachments{ get; set; }

        /// <summary>
        /// <p>聊天内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatContent")]
        public string ChatContent{ get; set; }

        /// <summary>
        /// <p>模型名称，配置的模型标识</p><p>示例：gpt-4o、deepseek-chat</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>模型路由实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterId")]
        public string ModelRouterId{ get; set; }

        /// <summary>
        /// <p>请求路径</p><p>默认值：/v1/chat/completions</p><p>新增 /v1/realtime：通过实例 HTTPS 端点建立 WSS 连接完成单轮调试。此时需要提供 ModelRouterId、Model 和与实例关联的 ApiKey；ChatContent 与音频附件不能同时为空。最多一个 Type=audio 附件，Data 为 PCM WAV 纯 Base64（非 data URL），原始文件不超过 5 MiB，时长大于 0 且不超过 10 秒。返回文本/转写及可选 ChatResponseAudio。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestPath")]
        public string RequestPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKey", this.ApiKey);
            this.SetParamArrayObj(map, prefix + "Attachments.", this.Attachments);
            this.SetParamSimple(map, prefix + "ChatContent", this.ChatContent);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "ModelRouterId", this.ModelRouterId);
            this.SetParamSimple(map, prefix + "RequestPath", this.RequestPath);
        }
    }
}

