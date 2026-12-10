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

    public class ChatCompletionsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>聊天的返回信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatResponseMessage")]
        public string ChatResponseMessage{ get; set; }

        /// <summary>
        /// <p>聊天请求发送过程中的失败信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorInChat")]
        public string ErrorInChat{ get; set; }

        /// <summary>
        /// <p>Realtime 单轮调试返回的音频，内容为 PCM WAV 文件的纯 Base64 字符串，不带 data URL 前缀。</p><p>仅 RequestPath=/v1/realtime 且产生音频时返回；无音频或普通聊天请求时省略此字段。文本或转写内容通过 ChatResponseMessage 返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChatResponseAudio")]
        public string ChatResponseAudio{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChatResponseMessage", this.ChatResponseMessage);
            this.SetParamSimple(map, prefix + "ErrorInChat", this.ErrorInChat);
            this.SetParamSimple(map, prefix + "ChatResponseAudio", this.ChatResponseAudio);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

