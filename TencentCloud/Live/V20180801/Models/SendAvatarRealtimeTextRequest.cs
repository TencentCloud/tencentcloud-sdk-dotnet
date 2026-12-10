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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class SendAvatarRealtimeTextRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通道ID，通常是实时会话直播流ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>如果EnableLLm为false，则数字人会口播该文本；如果EnableLLm为true，则数字人会根据文本内容进行回复</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>语音链接，会直接驱动数字人说话；与Text只用有一个有值，如果二者都有值，AudioUrl优先</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioUrl")]
        public string AudioUrl{ get; set; }

        /// <summary>
        /// <p>控制数字人的动作</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionText")]
        public string ActionText{ get; set; }

        /// <summary>
        /// <p>是否打断前面的对话</p><p>枚举值：</p><ul><li>ture： 打断</li><li>false： 不打断</li></ul><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interrupt")]
        public bool? Interrupt{ get; set; }

        /// <summary>
        /// <p>TTS 音色，必须传入 MiniMax 支持的VoiceId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Voice")]
        public string Voice{ get; set; }

        /// <summary>
        /// <p>语速</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Speed")]
        public string Speed{ get; set; }

        /// <summary>
        /// <p>是否使用大模型，如果不使用，则数字人会口播该文本；如果使用，则数字人会根据文本内容进行回复</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableLLM")]
        public bool? EnableLLM{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "AudioUrl", this.AudioUrl);
            this.SetParamSimple(map, prefix + "ActionText", this.ActionText);
            this.SetParamSimple(map, prefix + "Interrupt", this.Interrupt);
            this.SetParamSimple(map, prefix + "Voice", this.Voice);
            this.SetParamSimple(map, prefix + "Speed", this.Speed);
            this.SetParamSimple(map, prefix + "EnableLLM", this.EnableLLM);
        }
    }
}

