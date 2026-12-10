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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class ChatMultimodalOCRRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型名称，当前仅支持 youtu-vl-ocr。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>对话消息数组。至少包含一条 Role=user 的消息，且 user 消息中必须包含一张图片（通过 Contents 中 Type=image_url 的元素传入）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Messages")]
        public Message[] Messages{ get; set; }

        /// <summary>
        /// <p>是否以流式 SSE 返回。</p><p>- false（默认）：同步返回 JSON；</p><p>- true：返回 text/event-stream 流，服务端每 15 秒发送一次心跳帧，核心计算完成后一次性下发结果帧与终止帧。</p><p>当 OCR 整链路耗时可能超过云网关同步超时（30 秒）时建议开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stream")]
        public bool? Stream{ get; set; }

        /// <summary>
        /// <p>采样温度，可选，默认 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Temperature")]
        public float? Temperature{ get; set; }

        /// <summary>
        /// <p>最大输出 Token 数，可选，默认 4096。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTokens")]
        public long? MaxTokens{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamArrayObj(map, prefix + "Messages.", this.Messages);
            this.SetParamSimple(map, prefix + "Stream", this.Stream);
            this.SetParamSimple(map, prefix + "Temperature", this.Temperature);
            this.SetParamSimple(map, prefix + "MaxTokens", this.MaxTokens);
        }
    }
}

