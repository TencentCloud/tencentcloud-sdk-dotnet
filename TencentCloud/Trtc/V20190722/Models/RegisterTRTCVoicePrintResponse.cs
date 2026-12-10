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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class RegisterTRTCVoicePrintResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 本次注册生成的声纹 ID，后续 Update/Delete/Verify 均以此为准
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoicePrintId")]
        public string VoicePrintId{ get; set; }

        /// <summary>
        /// 回显的业务方 SpeakerId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerId")]
        public string SpeakerId{ get; set; }

        /// <summary>
        /// 本次注册音频中有效人声时长（秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveAudioDuration")]
        public float? EffectiveAudioDuration{ get; set; }

        /// <summary>
        /// 音频信噪比（dB），由声纹服务端评估给出
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SNR")]
        public float? SNR{ get; set; }

        /// <summary>
        /// 结果描述，成功时为 voiceprint enrolled successfully
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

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
            this.SetParamSimple(map, prefix + "VoicePrintId", this.VoicePrintId);
            this.SetParamSimple(map, prefix + "SpeakerId", this.SpeakerId);
            this.SetParamSimple(map, prefix + "EffectiveAudioDuration", this.EffectiveAudioDuration);
            this.SetParamSimple(map, prefix + "SNR", this.SNR);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

